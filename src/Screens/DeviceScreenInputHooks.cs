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
/// Opt-in Harmony hooks that route direct 3D crosshair clicks (<see cref="MyGraphicsRaycaster"/>)
/// and suppress build/deconstruct passive tooltips for active <see cref="DeviceScreenHost"/> screens
/// mounted on non-<see cref="IComputer"/> structures.
/// </summary>
public static class DeviceScreenInputHooks {
	private static bool _patched;

	/// <summary>
	/// Installs <see cref="CursorManager"/> and <see cref="Structure.GetPassiveTooltip"/> hooks on
	/// <paramref name="harmony"/> so active <see cref="DeviceScreenHost"/> instances accept direct 3D clicks.
	/// Safe to call repeatedly; patches are applied once per assembly.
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
	/// Resets the local patched flag on plugin unload (after <see cref="Harmony.UnpatchSelf"/>).
	/// </summary>
	public static void Reset() {
		_patched = false;
	}

	private static void CursorManagerSetCursorTargetPostfix(CursorManager __instance) {
		if (UiPrimitives.IsHeadless || __instance == null) return;
		if (!DeviceScreenHost.TryGetActiveHost(__instance.CursorTargetCollider, out DeviceScreenHost host)) return;
		if (MyGraphicsRaycaster.CameraInfo.CameraTransform != null && host.HostTransform != null) {
			MyGraphicsRaycaster.CameraInfo.CameraTransform.SetParent(host.HostTransform);
			MyGraphicsRaycaster.ShouldCast = true;
		}
	}

	private static void CursorManagerUpdatePostfix(CursorManager __instance) {
		if (UiPrimitives.IsHeadless || __instance == null) return;
		if (GameManager.GameState != GameState.Running || WorldManager.IsGamePaused) return;
		if (!DeviceScreenHost.TryGetActiveHost(__instance.CursorTargetCollider, out _)) return;
		if (Camera.main != null && MyGraphicsRaycaster.CameraInfo.CameraTransform != null) {
			MyGraphicsRaycaster.CameraInfo.CameraTransform.SetPositionAndRotation(
				Camera.main.transform.position,
				Camera.main.transform.rotation
			);
			__instance.InputModule?.UpdateModule();
		}
	}

	private static bool StructureGetPassiveTooltipPrefix(ref PassiveTooltip __result) {
		if (UiPrimitives.IsHeadless) return true;
		Collider target = CursorManager.Instance != null ? CursorManager.Instance.CursorTargetCollider : null;
		if (!DeviceScreenHost.TryGetActiveHost(target, out _)) return true;
		if (InventoryManager.ActiveHandSlot?.Get() is Tool) return true;

		__result = new PassiveTooltip(true);
		return false;
	}
}
