// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;
using Assets.Scripts.Objects;
using Assets.Scripts.UI;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Stationeers.UiKit;

/// <summary>
/// Resolved local-space mount pose and physical dimensions for a flush WorldSpace device screen.
/// </summary>
public readonly struct ScreenSurfacePose {
	/// <summary>Local position relative to the host device's root transform.</summary>
	public readonly Vector3 LocalPosition;

	/// <summary>Local rotation relative to the host device's root transform (Canvas +Z points into the screen).</summary>
	public readonly Quaternion LocalRotation;

	/// <summary>Physical screen width in metres.</summary>
	public readonly float WidthMeters;

	/// <summary>Physical screen height in metres.</summary>
	public readonly float HeightMeters;

	/// <summary><c>true</c> when a valid screen surface was resolved.</summary>
	public readonly bool IsValid;

	/// <summary>
	/// Initialises a resolved device screen surface pose.
	/// </summary>
	public ScreenSurfacePose(Vector3 localPosition, Quaternion localRotation, float widthMeters, float heightMeters) {
		LocalPosition = localPosition;
		LocalRotation = localRotation;
		WidthMeters = widthMeters;
		HeightMeters = heightMeters;
		IsValid = widthMeters > 0.02f && heightMeters > 0.02f;
	}
}

/// <summary>
/// Reusable WorldSpace UIKit screen host mounted flush onto an arbitrary device or structure's
/// physical display surface (such as a printer monitor, appliance panel, or handheld tool screen).
/// Manages <see cref="Canvas"/>, <see cref="CanvasScaler"/>, <see cref="GraphicRaycaster"/>,
/// surface-normal pose resolution, and physical scaling.
/// </summary>
public sealed partial class DeviceScreenHost {
	private static readonly Dictionary<Collider, DeviceScreenHost> ActiveHostsByCollider = new();

	/// <summary>
	/// Clears the static collider-to-host lookup table (typically on <c>WorldManager.ClearWorld</c>).
	/// </summary>
	public static void Reset() {
		ActiveHostsByCollider.Clear();
		DeviceScreenInputHooks.ClearRuntimeState();
	}

	private bool _isAlive = true;
	private Image _backdropImage;
	private Thing _lodOwner;
	private bool _lodRegistered;
	private bool _desiredActive = true;

	/// <summary>Plain non-UI pivot transform holding the resolved world-space mount pose so external <see cref="RectTransform"/> resets cannot displace the screen.</summary>
	public GameObject Pivot { get; private set; }

	/// <summary>Root GameObject carrying the WorldSpace <see cref="Canvas"/> under <see cref="Pivot"/>.</summary>
	public GameObject Root { get; private set; }

	/// <summary>Owning device or structure transform used to anchor <see cref="MyGraphicsRaycaster"/>.</summary>
	public Transform HostTransform { get; private set; }

	/// <summary>WorldSpace <see cref="Canvas"/> hosted inside <see cref="Root"/>.</summary>
	public Canvas Canvas { get; private set; }

	/// <summary><see cref="RectTransform"/> of <see cref="Canvas"/>.</summary>
	public RectTransform CanvasRect { get; private set; }

	/// <summary>Pointer raycaster (<see cref="MyGraphicsRaycaster"/>) for direct 3D crosshair clicks.</summary>
	public MyGraphicsRaycaster Raycaster { get; private set; }

	/// <summary>Thin surface collider paired with <see cref="InWorldUIScreen"/> so <see cref="Assets.Scripts.CursorManager"/> routes crosshair clicks onto this screen.</summary>
	public BoxCollider ScreenCollider { get; private set; }

	/// <summary>Inner layout container created by <see cref="ScreenBuilder.Create"/>.</summary>
	public RectTransform Content { get; private set; }

	/// <summary>Viewport scaler managing virtual density across small and large device panels.</summary>
	public ScreenViewportScaler Scaler { get; private set; }

	/// <summary>Virtual reference height in UI units.</summary>
	public float ReferenceHeight { get; private set; }

	/// <summary><c>true</c> while the host's pivot and root canvas GameObjects are alive.</summary>
	public bool IsValid => _isAlive && Pivot != null && Root != null;

	/// <summary><c>true</c> while this screen is registered with and actively managed by Interactive Screen LOD.</summary>
	public bool IsManagedByScreenLod => _lodRegistered && ScreenLodBridge.IsActive;

	/// <summary>Logical active state requested via <see cref="SetActive"/>.</summary>
	public bool IsDesiredActive => _desiredActive;

	/// <summary><c>true</c> while the unlocked Alt mouse cursor is actively targeting this screen.</summary>
	public bool IsFreeCursorActive { get; internal set; }

	/// <summary>
	/// Creates a new <see cref="DeviceScreenHost"/> parented under <paramref name="parent"/>,
	/// or returns <c>null</c> on headless server builds.
	/// Pass <paramref name="interactive"/> = <c>false</c> for read-only displays (such as analyser LCDs)
	/// so no <see cref="MyGraphicsRaycaster"/>, <see cref="BoxCollider"/>, or <see cref="InWorldUIScreen"/>
	/// is attached to intercept clicks on nearby switches or colliders.
	/// </summary>
	public static DeviceScreenHost Create(
		Transform parent,
		string name = "StationeersUiKit_DeviceScreen",
		ScreenStyle style = ScreenStyle.Terminal,
		float referenceHeight = 250f,
		float dynamicPixelsPerUnit = 4f,
		ScreenScaleMode scaleMode = ScreenScaleMode.PhysicalDensity,
		float pixelsPerMeter = 920f,
		bool interactive = true
	) {
		DeviceScreenHost host = DeviceScreenCanvasFactory.Create(
			parent, name, style, referenceHeight, dynamicPixelsPerUnit, scaleMode, pixelsPerMeter, interactive);
		if (host != null && host.ScreenCollider != null) {
			ActiveHostsByCollider[host.ScreenCollider] = host;
		}
		return host;
	}

	internal static DeviceScreenHost ConstructInternal(
		GameObject pivot,
		GameObject root,
		Transform hostTransform,
		Canvas canvas,
		RectTransform canvasRect,
		MyGraphicsRaycaster raycaster,
		BoxCollider screenCollider,
		RectTransform content,
		ScreenViewportScaler scaler,
		float referenceHeight,
		Image backdropImage
	) => new() {
		Pivot = pivot,
		Root = root,
		HostTransform = hostTransform,
		Canvas = canvas,
		CanvasRect = canvasRect,
		Raycaster = raycaster,
		ScreenCollider = screenCollider,
		Content = content,
		Scaler = scaler,
		ReferenceHeight = referenceHeight,
		_backdropImage = backdropImage
	};

	/// <summary>
	/// Positions and scales the WorldSpace canvas to sit flush inside <paramref name="pose"/>.
	/// Applies the mount pose to the plain <see cref="Pivot"/> transform while keeping
	/// <see cref="CanvasRect"/> centred at local origin so external <see cref="RectTransform"/>
	/// anchor/position resets cannot displace the screen.
	/// </summary>
	public void ApplyPose(ScreenSurfacePose pose, float minAspect = 0.75f, float maxAspect = 2.2f) {
		if (!IsValid || !pose.IsValid) return;

		Pivot.transform.localPosition = pose.LocalPosition;
		Pivot.transform.localRotation = pose.LocalRotation;
		Pivot.transform.localScale = Vector3.one;

		DeviceScreenCanvasFactory.ResetCanvasLocalPose(CanvasRect);

		float aspect = Mathf.Clamp(pose.WidthMeters / Mathf.Max(0.02f, pose.HeightMeters), minAspect, maxAspect);
		float virtualWidth = ReferenceHeight * aspect;
		CanvasRect.sizeDelta = new Vector2(virtualWidth, ReferenceHeight);

		float scale = pose.HeightMeters / Mathf.Max(1f, ReferenceHeight);
		CanvasRect.localScale = new Vector3(scale, scale, scale);
		if (ScreenCollider != null) {
			DeviceScreenCanvasFactory.ConfigureColliderDepth(ScreenCollider, virtualWidth, ReferenceHeight, scale);
		}
		if (Scaler != null) {
			Scaler.UpdateViewportScale();
		}
		DeviceScreenCanvasFactory.RebuildLayout(CanvasRect);
		NotifyScreenLodDirty();
	}

	/// <summary>
	/// Registers this screen host with Interactive Screen LOD via <see cref="ScreenLodBridge"/>.
	/// Safely no-ops and returns <c>false</c> when Interactive Screen LOD is not installed.
	/// </summary>
	public bool RegisterWithScreenLod(
		Thing owner,
		int profileKind = ScreenLodBridge.ProfileSmallDevice,
		bool eventDriven = false,
		Func<bool> canRender = null,
		Func<bool> isPinnedLive = null,
		bool aimGateRaycaster = true
	) {
		if (!IsValid || owner == null) {
			return false;
		}
		_lodOwner = owner;
		Func<bool> combinedCanRender = () => _isAlive && _desiredActive && (canRender == null || canRender());
		Func<bool> combinedPinnedLive = () => IsFreeCursorActive || (isPinnedLive != null && isPinnedLive());
		_lodRegistered = ScreenLodBridge.RegisterCustomScreen(
			owner,
			Root,
			aimGateRaycaster ? Raycaster : null,
			profileKind,
			eventDriven,
			combinedCanRender,
			combinedPinnedLive
		);
		return _lodRegistered;
	}

	/// <summary>
	/// Notifies Interactive Screen LOD that this screen's contents, pose, or visibility changed.
	/// </summary>
	public void NotifyScreenLodDirty() {
		if (_lodRegistered && _lodOwner != null) {
			ScreenLodBridge.NotifyDirty(_lodOwner);
		}
	}

	/// <summary>
	/// Shows or hides the screen root, disabling raycasting when hidden.
	/// When managed by Interactive Screen LOD, updates logical visibility and lets Screen LOD
	/// control live canvas vs proxy quad activation.
	/// </summary>
	public void SetActive(bool active) {
		if (!IsValid) return;
		bool changed = _desiredActive != active;
		_desiredActive = active;

		if (IsManagedByScreenLod) {
			UpdateLodColliderAndRaycaster(active);
			if (changed) NotifyScreenLodDirty();
			return;
		}

		if (Root.activeSelf != active) {
			Root.SetActive(active);
		}
		SetInteractive(active);
	}

	private void UpdateLodColliderAndRaycaster(bool active) {
		if (ScreenCollider != null) {
			ScreenCollider.enabled = active;
			if (active) {
				ActiveHostsByCollider[ScreenCollider] = this;
			} else {
				ActiveHostsByCollider.Remove(ScreenCollider);
			}
		}
		if (!active && Raycaster != null && Raycaster.enabled) {
			Raycaster.enabled = false;
		}
	}

	/// <summary>
	/// Looks up an active, visible <see cref="DeviceScreenHost"/> owning <paramref name="collider"/>.
	/// </summary>
	public static bool TryGetActiveHost(Collider collider, out DeviceScreenHost host) {
		if (collider != null && ActiveHostsByCollider.TryGetValue(collider, out DeviceScreenHost found)) {
			if (found.IsValid && found.Root.activeInHierarchy && found.ScreenCollider != null && found.ScreenCollider.enabled) {
				host = found;
				return true;
			}
			if (!found.IsValid) {
				ActiveHostsByCollider.Remove(collider);
			}
		}
		host = null;
		return false;
	}

	/// <summary>
	/// Sets the tint colour of the built-in Console backdrop behind <see cref="Content"/>.
	/// Pass <see cref="Color.clear"/> on monitors whose physical 3D bezel already forms the dark recess.
	/// </summary>
	public void SetBackdropColor(Color color) {
		if (!IsValid || _backdropImage == null) return;
		_backdropImage.color = color;
	}

	/// <summary>
	/// Shows or hides the built-in Console backdrop behind <see cref="Content"/>.
	/// </summary>
	public void SetBackdropVisible(bool visible) {
		if (!IsValid || _backdropImage == null) return;
		if (_backdropImage.enabled != visible) {
			_backdropImage.enabled = visible;
		}
	}

	/// <summary>
	/// Shows or hides the built-in <see cref="ScreenGlassOverlay"/> pane in front of <see cref="Content"/>.
	/// Disable on read-only monochrome LCDs mounted over a vanilla mesh face to avoid a mismatched glass quad.
	/// </summary>
	public void SetGlassOverlayVisible(bool visible) {
		if (!IsValid || Content == null) return;
		Transform glassTf = Content.Find("LcdGlassOverlay");
		if (glassTf != null && glassTf.gameObject.activeSelf != visible) {
			glassTf.gameObject.SetActive(visible);
		}
	}

	/// <summary>
	/// Enables or disables direct 3D crosshair raycasting on this screen.
	/// </summary>
	public void SetInteractive(bool interactive) {
		if (!IsValid) return;

		if (Raycaster != null) {
			Raycaster.enabled = interactive;
		}
		if (ScreenCollider != null) {
			ScreenCollider.enabled = interactive;
			if (interactive) {
				ActiveHostsByCollider[ScreenCollider] = this;
			} else {
				ActiveHostsByCollider.Remove(ScreenCollider);
			}
		}
	}

	/// <summary>
	/// Destroys the mounted pivot, WorldSpace canvas, and clears references.
	/// </summary>
	public void Destroy() {
		GameObject pivot = Pivot;
		GameObject root = Root;
		ReleaseRegistrations();
		ClearReferences();
		if (pivot != null) {
			Object.Destroy(pivot);
		} else if (root != null) {
			Object.Destroy(root);
		}
	}

	internal void OnRootDestroyed() {
		if (!_isAlive) return;
		GameObject pivot = Pivot;
		ReleaseRegistrations();
		ClearReferences();
		if (pivot != null) {
			Object.Destroy(pivot);
		}
	}

	private void ReleaseRegistrations() {
		_isAlive = false;
		IsFreeCursorActive = false;
		if (_lodRegistered && !ReferenceEquals(_lodOwner, null)) {
			ScreenLodBridge.Unregister(_lodOwner);
		}
		_lodRegistered = false;
		_lodOwner = null;
		if (!ReferenceEquals(ScreenCollider, null)) {
			ActiveHostsByCollider.Remove(ScreenCollider);
		}
	}

	private void ClearReferences() {
		_backdropImage = null;
		HostTransform = null;
		Pivot = null;
		Root = null;
		Canvas = null;
		CanvasRect = null;
		Raycaster = null;
		ScreenCollider = null;
		Content = null;
		Scaler = null;
	}
}

/// <summary>
/// Attached to <see cref="DeviceScreenHost.Root"/> so static collider and Screen LOD registrations
/// are cleaned up automatically even if the host GameObject is destroyed without calling <see cref="DeviceScreenHost.Destroy"/>.
/// </summary>
internal sealed class DeviceScreenHostLifetime : MonoBehaviour {
	internal DeviceScreenHost Owner;

	private void OnDestroy() {
		Owner?.OnRootDestroyed();
		Owner = null;
	}
}

/// <summary>
/// Internal WorldSpace canvas and collider factory backing <see cref="DeviceScreenHost"/>.
/// </summary>
internal static class DeviceScreenCanvasFactory {
	private const float ColliderForwardMeters = 0.036f;
	private const float ColliderBackMeters = 0.008f;

	internal static DeviceScreenHost Create(
		Transform parent,
		string name,
		ScreenStyle style,
		float referenceHeight,
		float dynamicPixelsPerUnit,
		ScreenScaleMode scaleMode,
		float pixelsPerMeter,
		bool interactive
	) {
		if (UiPrimitives.IsHeadless) return null;
		if (parent == null) {
			throw new ArgumentNullException(nameof(parent));
		}

		GameObject pivot = CreatePivot(parent, name);
		GameObject canvasRoot = CreateCanvasRoot(pivot, name, interactive, out RectTransform canvasRect);
		Canvas canvas = ConfigureWorldSpaceCanvas(canvasRoot, dynamicPixelsPerUnit);

		float unitScale = 1f / Mathf.Max(1f, referenceHeight);
		ConfigureInteractiveComponents(canvasRoot, interactive, referenceHeight, unitScale, out MyGraphicsRaycaster raycaster, out BoxCollider screenCollider);

		ResetCanvasLocalPose(canvasRect);
		canvasRect.sizeDelta = new Vector2(referenceHeight, referenceHeight);
		canvasRect.localScale = new Vector3(unitScale, unitScale, unitScale);

		var (screenRoot, content) = ScreenBuilder.Create(
			"DeviceTerminal", style, referenceSize: referenceHeight, parent: canvasRoot.transform, scaleMode: scaleMode);
		ScreenViewportScaler viewportScaler = ConfigureViewportScaler(screenRoot, pixelsPerMeter);
		canvasRoot.SetActive(true);

		Thing ownerThing = parent.GetComponentInParent<Thing>();
		Transform hostTransform = ownerThing != null ? ownerThing.ThingTransform : parent;
		Transform backdropTf = content != null ? content.Find("Backdrop") : null;
		Image backdropImage = backdropTf != null ? backdropTf.GetComponent<Image>() : null;

		DeviceScreenHost host = DeviceScreenHost.ConstructInternal(
			pivot, canvasRoot, hostTransform, canvas, canvasRect, raycaster,
			screenCollider, content, viewportScaler, referenceHeight, backdropImage);
		canvasRoot.AddComponent<DeviceScreenHostLifetime>().Owner = host;
		return host;
	}

	internal static void ResetCanvasLocalPose(RectTransform canvasRect) {
		canvasRect.anchorMin = new Vector2(0.5f, 0.5f);
		canvasRect.anchorMax = new Vector2(0.5f, 0.5f);
		canvasRect.pivot = new Vector2(0.5f, 0.5f);
		canvasRect.localPosition = Vector3.zero;
		canvasRect.localRotation = Quaternion.identity;
	}

	internal static void ConfigureColliderDepth(BoxCollider collider, float virtualWidth, float virtualHeight, float scale) {
		float safeScale = Mathf.Max(0.0001f, scale);
		float depthUnits = (ColliderForwardMeters + ColliderBackMeters) / safeScale;
		float centerZ = -(ColliderForwardMeters - ColliderBackMeters) * 0.5f / safeScale;
		collider.center = new Vector3(0f, 0f, centerZ);
		collider.size = new Vector3(virtualWidth, virtualHeight, depthUnits);
	}

	internal static void RebuildLayout(RectTransform rect) => LayoutRebuilder.ForceRebuildLayoutImmediate(rect);

	private static GameObject CreatePivot(Transform parent, string name) {
		string resolvedName = name ?? "StationeersUiKit_DeviceScreen";
		GameObject pivot = new($"{resolvedName}_Pivot");
		pivot.layer = parent.gameObject.layer;
		pivot.transform.SetParent(parent, worldPositionStays: false);
		pivot.transform.localPosition = Vector3.zero;
		pivot.transform.localRotation = Quaternion.identity;
		pivot.transform.localScale = Vector3.one;
		return pivot;
	}

	private static GameObject CreateCanvasRoot(
		GameObject pivot,
		string name,
		bool interactive,
		out RectTransform canvasRect
	) {
		string resolvedName = name ?? "StationeersUiKit_DeviceScreen";
		GameObject canvasRoot = new(resolvedName);
		canvasRoot.SetActive(false);
		canvasRoot.layer = pivot.layer;
		canvasRect = canvasRoot.AddComponent<RectTransform>();
		canvasRect.SetParent(pivot.transform, worldPositionStays: false);
		canvasRoot.AddComponent<Canvas>();
		canvasRoot.AddComponent<CanvasScaler>();
		if (interactive) {
			canvasRoot.AddComponent<MyGraphicsRaycaster>();
			canvasRoot.AddComponent<BoxCollider>();
			canvasRoot.AddComponent<InWorldUIScreen>();
		}
		return canvasRoot;
	}

	private static Canvas ConfigureWorldSpaceCanvas(GameObject canvasRoot, float dynamicPixelsPerUnit) {
		Canvas canvas = canvasRoot.GetComponent<Canvas>();
		canvas.renderMode = RenderMode.WorldSpace;
		canvas.additionalShaderChannels |= AdditionalCanvasShaderChannels.TexCoord1;

		CanvasScaler scaler = canvasRoot.GetComponent<CanvasScaler>();
		scaler.dynamicPixelsPerUnit = dynamicPixelsPerUnit;
		return canvas;
	}

	private static void ConfigureInteractiveComponents(
		GameObject canvasRoot,
		bool interactive,
		float referenceHeight,
		float unitScale,
		out MyGraphicsRaycaster raycaster,
		out BoxCollider screenCollider
	) {
		if (!interactive) {
			raycaster = null;
			screenCollider = null;
			return;
		}
		raycaster = canvasRoot.GetComponent<MyGraphicsRaycaster>();
		raycaster.enabled = true;
		screenCollider = canvasRoot.GetComponent<BoxCollider>();
		screenCollider.isTrigger = true;
		ConfigureColliderDepth(screenCollider, referenceHeight, referenceHeight, unitScale);
	}

	private static ScreenViewportScaler ConfigureViewportScaler(GameObject screenRoot, float pixelsPerMeter) {
		ScreenViewportScaler viewportScaler = screenRoot.GetComponent<ScreenViewportScaler>();
		if (viewportScaler != null && pixelsPerMeter > 1f) {
			viewportScaler.PixelsPerMeter = pixelsPerMeter;
			viewportScaler.UpdateViewportScale();
		}
		return viewportScaler;
	}
}
