// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Reflection;
using Assets.Scripts;
using Assets.Scripts.GridSystem;
using Assets.Scripts.Inventory;
using Assets.Scripts.Objects;
using Assets.Scripts.Objects.Items;
using Assets.Scripts.UI;
using HarmonyLib;
using UnityEngine;

namespace Stationeers.UiKit;

/// <summary>
/// Opt-in Harmony hooks that route direct 3D crosshair and Alt free-cursor clicks (<see cref="MyGraphicsRaycaster"/>)
/// and suppress build/deconstruct passive tooltips for active <see cref="DeviceScreenHost"/> screens
/// mounted on non-<see cref="IComputer"/> structures.
/// </summary>
public static class DeviceScreenInputHooks {
	private static bool _patched;

	/// <summary>
	/// Installs <see cref="CursorManager"/> and <see cref="Structure.GetPassiveTooltip"/> hooks on
	/// <paramref name="harmony"/> so active <see cref="DeviceScreenHost"/> instances accept direct 3D
	/// crosshair and Alt free-cursor clicks. Safe to call repeatedly; patches are applied once per assembly.
	/// </summary>
	public static void Patch(Harmony harmony) {
		if (harmony == null || _patched || UiPrimitives.IsHeadless) return;

		MethodInfo setCursorTarget = AccessTools.Method(typeof(CursorManager), nameof(CursorManager.SetCursorTarget));
		MethodInfo managerUpdate = AccessTools.Method(typeof(CursorManager), nameof(CursorManager.ManagerUpdate));
		MethodInfo passiveTooltip = AccessTools.Method(typeof(Structure), nameof(Structure.GetPassiveTooltip));

		if (setCursorTarget != null) {
			HarmonyMethod postfix = new(typeof(DeviceScreenInputHooks), nameof(CursorManagerSetCursorTargetPostfix)) {
				priority = Priority.Last
			};
			harmony.Patch(setCursorTarget, postfix: postfix);
		}

		if (managerUpdate != null) {
			HarmonyMethod postfix = new(typeof(DeviceScreenInputHooks), nameof(CursorManagerUpdatePostfix)) {
				priority = Priority.Last
			};
			harmony.Patch(managerUpdate, postfix: postfix);
		}

		if (passiveTooltip != null) {
			HarmonyMethod prefix = new(typeof(DeviceScreenInputHooks), nameof(StructureGetPassiveTooltipPrefix));
			harmony.Patch(passiveTooltip, prefix: prefix);
		}

		_patched = true;
	}

	/// <summary>
	/// Resets the local patched flag and runtime hover state on plugin unload (after <see cref="Harmony.UnpatchSelf"/>).
	/// </summary>
	public static void Reset() {
		DeviceScreenFreeCursorController.ClearRuntimeState();
		_patched = false;
	}

	/// <summary>
	/// Clears cached free-cursor hover state on world teardown.
	/// </summary>
	internal static void ClearRuntimeState() => DeviceScreenFreeCursorController.ClearRuntimeState();

	private static void CursorManagerSetCursorTargetPostfix(CursorManager __instance) {
		if (UiPrimitives.IsHeadless || __instance == null) return;
		DeviceScreenFreeCursorController.OnCursorTargetUpdated(__instance);
	}

	private static void CursorManagerUpdatePostfix(CursorManager __instance) {
		if (UiPrimitives.IsHeadless || __instance == null) return;
		if (GameManager.GameState != GameState.Running || WorldManager.IsGamePaused) return;
		DeviceScreenFreeCursorController.OnCursorManagerUpdate(__instance);
	}

	private static bool StructureGetPassiveTooltipPrefix(Collider hitCollider, ref PassiveTooltip __result) {
		if (UiPrimitives.IsHeadless) return true;

		Collider target = hitCollider;
		if (target == null && CursorManager.Instance != null) {
			target = CursorManager.Instance.CursorTargetCollider;
		}
		if (!DeviceScreenHost.TryGetActiveHost(target, out _)) return true;
		if (InventoryManager.ActiveHandSlot?.Get() is Tool) return true;

		__result = new PassiveTooltip(true);
		return false;
	}
}

/// <summary>
/// Manages WorldSpace crosshair and unlocked Alt free-cursor raycast routing for active
/// <see cref="DeviceScreenHost"/> instances, keeping <see cref="DeviceScreenInputHooks"/> class coupling low.
/// </summary>
internal static class DeviceScreenFreeCursorController {
	private static DeviceScreenHost _freeCursorHost;
	private static DeviceScreenHost _forcedRaycasterHost;

	/// <summary>Clears cached free-cursor hover state on world teardown or unload.</summary>
	internal static void ClearRuntimeState() {
		if (_freeCursorHost != null) {
			_freeCursorHost.IsFreeCursorActive = false;
			_freeCursorHost = null;
		}
		_forcedRaycasterHost = null;
	}

	/// <summary>Routes <see cref="MyGraphicsRaycaster"/> to the free-cursor or crosshair <see cref="DeviceScreenHost"/>.</summary>
	internal static void OnCursorTargetUpdated(CursorManager manager) {
		if (TryResolveFreeCursorHost(manager, out DeviceScreenHost freeHost)) {
			SetFreeCursorHost(freeHost);
			ActivateRaycaster(freeHost);
			return;
		}

		ClearFreeCursorHost(manager.CursorTargetCollider);
		if (DeviceScreenHost.TryGetActiveHost(manager.CursorTargetCollider, out DeviceScreenHost centerHost)) {
			ActivateRaycaster(centerHost);
		}
	}

	/// <summary>Syncs the raycast camera pose and FOV and updates the UI input module while a device screen is targeted.</summary>
	internal static void OnCursorManagerUpdate(CursorManager manager) {
		if (!IsAnyDeviceScreenActive(manager)) return;

		Camera mainCam = ResolveActiveCamera();
		Transform raycastTf = MyGraphicsRaycaster.CameraInfo.CameraTransform;
		if (mainCam == null || raycastTf == null) return;

		raycastTf.SetPositionAndRotation(mainCam.transform.position, mainCam.transform.rotation);
		Camera raycastCam = MyGraphicsRaycaster.CameraInfo.GraphicRaycastCamera;
		if (raycastCam != null && !Mathf.Approximately(raycastCam.fieldOfView, mainCam.fieldOfView)) {
			raycastCam.fieldOfView = mainCam.fieldOfView;
		}
		if (manager.InputModule != null) {
			manager.InputModule.UpdateModule();
		}
	}

	private static bool TryResolveFreeCursorHost(CursorManager manager, out DeviceScreenHost host) {
		host = null;
		if (!InputMouse.IsMouseControl || ConsoleWindow.IsOpen || Stationpedia.IsOpenAndLocked || manager.BlockCursorRaycast) {
			return false;
		}

		Camera cam = ResolveActiveCamera();
		if (cam == null) return false;

		Ray mouseRay = cam.ScreenPointToRay(Input.mousePosition);
		return Physics.Raycast(mouseRay, out RaycastHit hit, CursorManager.MaxInteractDistance, manager.CursorHitMask)
			&& DeviceScreenHost.TryGetActiveHost(hit.collider, out host);
	}

	private static void SetFreeCursorHost(DeviceScreenHost host) {
		if (!ReferenceEquals(_freeCursorHost, host)) {
			if (_freeCursorHost != null) {
				_freeCursorHost.IsFreeCursorActive = false;
			}
			ReleaseForcedRaycaster(nextHost: host, centerCollider: null);
			_freeCursorHost = host;
		}

		host.IsFreeCursorActive = true;
		if (host.Raycaster != null && !host.Raycaster.enabled) {
			host.Raycaster.enabled = true;
			_forcedRaycasterHost = host;
		}
	}

	private static void ClearFreeCursorHost(Collider centerCollider) {
		if (_freeCursorHost != null) {
			_freeCursorHost.IsFreeCursorActive = false;
			_freeCursorHost = null;
		}
		ReleaseForcedRaycaster(nextHost: null, centerCollider: centerCollider);
	}

	private static void ReleaseForcedRaycaster(DeviceScreenHost nextHost, Collider centerCollider) {
		if (_forcedRaycasterHost == null || ReferenceEquals(_forcedRaycasterHost, nextHost)) return;

		DeviceScreenHost prev = _forcedRaycasterHost;
		_forcedRaycasterHost = null;
		if (prev.IsValid && prev.IsManagedByScreenLod && prev.Raycaster != null && !ReferenceEquals(prev.ScreenCollider, centerCollider)) {
			prev.Raycaster.enabled = false;
		}
	}

	private static void ActivateRaycaster(DeviceScreenHost host) {
		if (MyGraphicsRaycaster.CameraInfo.CameraTransform != null && host.HostTransform != null) {
			MyGraphicsRaycaster.CameraInfo.CameraTransform.SetParent(host.HostTransform);
			MyGraphicsRaycaster.ShouldCast = true;
		}
	}

	private static bool IsAnyDeviceScreenActive(CursorManager manager) =>
		(_freeCursorHost != null && _freeCursorHost.IsValid && _freeCursorHost.Root.activeInHierarchy)
		|| DeviceScreenHost.TryGetActiveHost(manager.CursorTargetCollider, out _);

	private static Camera ResolveActiveCamera() =>
		CameraController.CurrentCamera != null ? CameraController.CurrentCamera : Camera.main;
}
