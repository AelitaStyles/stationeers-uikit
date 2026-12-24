// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Stationeers.UiKit;

/// <summary>
/// Controls how <see cref="ScreenViewportScaler"/> maps a physical WorldSpace screen to virtual UI units.
/// </summary>
public enum ScreenScaleMode {
	/// <summary>
	/// Normalises the shorter screen axis to <see cref="ScreenViewportScaler.ReferenceSize"/>.
	/// Oversized consoles magnify the same layout for long-range legibility.
	/// </summary>
	FitReference,

	/// <summary>
	/// Scales virtual size from physical world size (<see cref="ScreenViewportScaler.PixelsPerMeter"/>),
	/// floored at <see cref="ScreenViewportScaler.ReferenceSize"/> so small screens stay readable while
	/// larger screens (such as 2×2 or 3×3 LargeConsoleMod displays) get more layout space.
	/// </summary>
	PhysicalDensity
}

/// <summary>
/// Scales an inner screen viewport whenever its parent
/// <see cref="Assets.Scripts.Objects.Electrical.Computer"/>,
/// <see cref="Assets.Scripts.Objects.Electrical.Console"/>, or
/// <see cref="Assets.Scripts.Objects.Electrical.Laptop"/> <see cref="Canvas"/> resizes it,
/// including oversized or non-square screens from mods such as LargeConsoleMod and ModularConsolesReloaded.
/// </summary>
public sealed class ScreenViewportScaler : UIBehaviour {
	/// <summary>Inner layout root whose size and uniform scale are managed by this component.</summary>
	public RectTransform Viewport;

	/// <summary>Scaling strategy used to compute the virtual viewport dimensions.</summary>
	public ScreenScaleMode ScaleMode = ScreenScaleMode.FitReference;

	/// <summary>
	/// Virtual size in UI units for the shorter screen axis in <see cref="ScreenScaleMode.FitReference"/>,
	/// and the minimum floor for the shorter axis in <see cref="ScreenScaleMode.PhysicalDensity"/>.
	/// </summary>
	public float ReferenceSize = 400f;

	/// <summary>
	/// Target virtual UI units per world metre when <see cref="ScaleMode"/> is <see cref="ScreenScaleMode.PhysicalDensity"/>.
	/// Calibrated so a vanilla 1×1 Console (~0.47 m) maps to ~400×400 while a 3×3 LargeConsoleMod maps to ~1200×1200.
	/// </summary>
	public float PixelsPerMeter = 850f;

	/// <summary>Current virtual <c>(width, height)</c> of <see cref="Viewport"/> in UI units.</summary>
	public Vector2 VirtualSize { get; private set; }

	/// <summary>Measured physical <c>(width, height)</c> of the host screen in world metres.</summary>
	public Vector2 PhysicalSizeMeters { get; private set; }

	/// <summary>Measured bezel aperture bounds and corner radius for fitting a screen to a host computer face.</summary>
	private readonly struct ComputerApertureFit {
		public readonly float MinX;
		public readonly float MaxX;
		public readonly float MinY;
		public readonly float MaxY;
		public readonly float ScreenZ;
		public readonly float CornerRadius;

		public ComputerApertureFit(
			float minX,
			float maxX,
			float minY,
			float maxY,
			float screenZ,
			float cornerRadius
		) {
			MinX = minX;
			MaxX = maxX;
			MinY = minY;
			MaxY = maxY;
			ScreenZ = screenZ;
			CornerRadius = cornerRadius;
		}
	}

	private const float FlushClearanceCanvasUnits = 0.55f;

	private Vector2 _lastLossyScale;
	private bool _applyingApertureFit;
	private bool _apertureFitApplied;
	private float _computerConcentricRadiusCanvas;

	/// <summary>
	/// Invoked with the updated virtual <c>(width, height)</c> whenever the viewport scale changes,
	/// allowing screens to adapt layouts for wide, portrait, or large multi-tile consoles.
	/// </summary>
	public event Action<Vector2> OnViewportResized;

	/// <summary>Classifies a virtual viewport width and height into Square, Wide (2x1), or Tall (1x2).</summary>
	public static ScreenAspectLayout ClassifyAspect(float width, float height) =>
		ScreenAspectClassifier.Classify(width, height);

	/// <summary>Classifies a virtual viewport size into Square, Wide (2x1), or Tall (1x2).</summary>
	public static ScreenAspectLayout ClassifyAspect(Vector2 virtualSize) =>
		ScreenAspectClassifier.Classify(virtualSize.x, virtualSize.y);

	/// <inheritdoc />
	protected override void OnEnable() {
		base.OnEnable();
		EnsureCanvasShaderChannels();
		UpdateViewportScale();
	}

	/// <inheritdoc />
	protected override void OnTransformParentChanged() {
		base.OnTransformParentChanged();
		EnsureCanvasShaderChannels();
		UpdateViewportScale();
	}

	/// <inheritdoc />
	protected override void OnRectTransformDimensionsChange() {
		base.OnRectTransformDimensionsChange();
		UpdateViewportScale();
	}

	private void LateUpdate() {
		if (UiPrimitives.IsHeadless) return;

		Vector3 lossy = transform.lossyScale;
		Vector2 xy = new(lossy.x, lossy.y);
		if (xy != _lastLossyScale) {
			UpdateViewportScale();
		}
	}

	/// <summary>
	/// Enables <see cref="AdditionalCanvasShaderChannels.TexCoord1"/> on the enclosing <see cref="Canvas"/> for TMP SDF shaders.
	/// </summary>
	private void EnsureCanvasShaderChannels() {
		Canvas canvas = GetComponentInParent<Canvas>();
		if (canvas != null) {
			canvas.additionalShaderChannels |= AdditionalCanvasShaderChannels.TexCoord1;
		}
	}

	/// <summary>
	/// Recomputes virtual viewport dimensions, uniform scale, and bezel overlays from the host screen bounds.
	/// </summary>
	internal void UpdateViewportScale() {
		if (_applyingApertureFit || Viewport == null || ReferenceSize <= 1f || transform is not RectTransform rootRect) {
			return;
		}

		ApplyHostComputerApertureFit(rootRect);

		Rect bounds = rootRect.rect;
		if (bounds.width <= 1f || bounds.height <= 1f) {
			return;
		}

		Vector3 lossy = rootRect.lossyScale;
		_lastLossyScale = new Vector2(lossy.x, lossy.y);
		PhysicalSizeMeters = new Vector2(
			bounds.width * Mathf.Abs(lossy.x),
			bounds.height * Mathf.Abs(lossy.y)
		);

		float targetShortAxis = ResolveTargetShortAxis();
		float shortBounds = Mathf.Min(bounds.width, bounds.height);
		float scale = shortBounds / targetShortAxis;
		Vector2 virtualSize = new(bounds.width / scale, bounds.height / scale);

		ApplyViewportTransform(scale, virtualSize);
		RefreshBezelSurfaces();
	}

	private float ResolveTargetShortAxis() {
		if (ScaleMode == ScreenScaleMode.PhysicalDensity && PixelsPerMeter > 1f) {
			float shortPhysical = Mathf.Min(PhysicalSizeMeters.x, PhysicalSizeMeters.y);
			return Mathf.Max(ReferenceSize, shortPhysical * PixelsPerMeter);
		}
		return ReferenceSize;
	}

	private void ApplyViewportTransform(float scale, Vector2 virtualSize) {
		Viewport.anchorMin = new Vector2(0.5f, 0.5f);
		Viewport.anchorMax = new Vector2(0.5f, 0.5f);
		Viewport.pivot = new Vector2(0.5f, 0.5f);
		Viewport.anchoredPosition = Vector2.zero;
		Viewport.localScale = new Vector3(scale, scale, 1f);
		Viewport.sizeDelta = virtualSize;

		if (virtualSize != VirtualSize) {
			VirtualSize = virtualSize;
			OnViewportResized?.Invoke(virtualSize);
		}
	}

	/// <summary>
	/// Updates physical bezel margins, concentric corner radii, and glass overlays for all
	/// <see cref="ScreenBezelSurface"/> elements inside <see cref="Viewport"/> across 1×1, 2×2, and 3×3 consoles.
	/// </summary>
	public void RefreshBezelSurfaces() {
		if (Viewport == null) return;
		Vector2 virtualSize = Viewport.sizeDelta;
		if (virtualSize.x <= 1f || virtualSize.y <= 1f) return;

		Canvas canvas = GetComponentInParent<Canvas>();
		float ppuScale = canvas != null && canvas.referencePixelsPerUnit > 1f
			? canvas.referencePixelsPerUnit / 100f
			: 1f;

		bool isConsole = GetComponentInParent<Assets.Scripts.Objects.Electrical.Console>() != null;
		ComputeBezelMetrics(isConsole, virtualSize, out float insetX, out float insetY, out float targetRadius);
		ApplyBezelSurfaceComponents(insetX, insetY, (38f / targetRadius) * ppuScale);
		UpdateGlassOverlays(isConsole, canvas, virtualSize, insetX, insetY, targetRadius);
	}

	private void ComputeBezelMetrics(
		bool isConsole,
		Vector2 virtualSize,
		out float insetX,
		out float insetY,
		out float targetRadius
	) {
		insetX = 0f;
		insetY = 0f;
		targetRadius = 6f;

		if (isConsole) {
			float physW = Mathf.Max(0.25f, PhysicalSizeMeters.x > 0.01f ? PhysicalSizeMeters.x : 0.368f);
			float physH = Mathf.Max(0.25f, PhysicalSizeMeters.y > 0.01f ? PhysicalSizeMeters.y : 0.368f);
			float shortPhysical = Mathf.Min(physW, physH);
			float shortVirtual = Mathf.Min(virtualSize.x, virtualSize.y);

			GetConsoleBezelAddition(shortPhysical, out float addXMeters, out float addYMeters);
			insetX = (addXMeters / physW) * virtualSize.x;
			insetY = (addYMeters / physH) * virtualSize.y;

			const float concentricRadiusMeters = 0.0430f;
			targetRadius = Mathf.Clamp((concentricRadiusMeters / shortPhysical) * shortVirtual, 4f, 64f);
		} else if (_computerConcentricRadiusCanvas > 0.1f && transform is RectTransform selfRect && selfRect.rect.height > 1f) {
			targetRadius = Mathf.Clamp(_computerConcentricRadiusCanvas * (virtualSize.y / selfRect.rect.height), 4f, 64f);
		}
	}

	private static void GetConsoleBezelAddition(float shortPhysical, out float addXMeters, out float addYMeters) {
		// Calibrated directly from rendered 1x1, 2x2, and 3x3 glass-pocket geometry:
		// Recessed glass pocket has a ~53.0 mm corner arc; targeting a uniform ~10.0 mm glass
		// border on all 4 sides yields a concentric 43.0 mm (53.0 - 10.0 mm) screen corner arc.
		if (shortPhysical < 0.60f) {
			addXMeters = 0.0025f;
			addYMeters = 0.0015f;
		} else if (shortPhysical < 1.15f) {
			addXMeters = 0.0046f;
			addYMeters = 0.0046f;
		} else {
			addXMeters = 0.0076f;
			addYMeters = 0.0062f;
		}
	}

	private void ApplyBezelSurfaceComponents(float insetX, float insetY, float multiplier) {
		Sprite rounded = UiPrimitives.IsHeadless ? null : ScreenAssets.RoundedSurface;
		ScreenBezelSurface[] surfaces = Viewport.GetComponentsInChildren<ScreenBezelSurface>(includeInactive: true);
		for (int i = 0; i < surfaces.Length; i++) {
			if (surfaces[i].transform is RectTransform rect) {
				rect.offsetMin = new Vector2(insetX, insetY);
				rect.offsetMax = new Vector2(-insetX, -insetY);
			}
			if (rounded != null && surfaces[i].TryGetComponent(out Image image) && image.sprite == rounded) {
				image.pixelsPerUnitMultiplier = multiplier;
			}
		}
	}

	private void UpdateGlassOverlays(
		bool isConsole,
		Canvas canvas,
		Vector2 virtualSize,
		float insetX,
		float insetY,
		float targetRadius
	) {
		bool showGlass = ShouldShowGlassOverlay(isConsole, canvas);
		float glassW = Mathf.Max(1f, virtualSize.x - 2f * insetX);
		float glassH = Mathf.Max(1f, virtualSize.y - 2f * insetY);
		ScreenGlassOverlay[] glassOverlays = Viewport.GetComponentsInChildren<ScreenGlassOverlay>(includeInactive: true);
		for (int i = 0; i < glassOverlays.Length; i++) {
			glassOverlays[i].SetVisible(showGlass);
			if (showGlass) {
				glassOverlays[i].UpdateGeometry(glassW, glassH, targetRadius);
			}
		}
	}

	private bool ShouldShowGlassOverlay(bool isConsole, Canvas canvas) =>
		isConsole
		&& !UiPrimitives.IsHeadless
		&& canvas != null
		&& canvas.renderMode == RenderMode.WorldSpace
		&& PhysicalSizeMeters.x > 0.02f && PhysicalSizeMeters.x < 10f
		&& PhysicalSizeMeters.y > 0.02f && PhysicalSizeMeters.y < 10f;

	/// <summary>
	/// Aligns <paramref name="rootRect"/> flush with the physical recessed LCD plane and inner bezel
	/// aperture when mounted inside a non-Console <c>Computer</c> or <c>Laptop</c> (whose vanilla
	/// <c>862.08 x 584.42</c> Canvas and <c>ZOffset = -2</c> otherwise hover 5-10 mm in front of the
	/// screen and overhang or undershoot the physical bezel).
	/// </summary>
	private void ApplyHostComputerApertureFit(RectTransform rootRect) {
		_computerConcentricRadiusCanvas = 0f;
		if (!TryResolveHostApertureFit(rootRect, out Canvas canvas, out RectTransform parentRect, out ComputerApertureFit fit)) {
			return;
		}

		Rect parentBounds = parentRect.rect;
		if (parentBounds.width <= 10f || parentBounds.height <= 10f) {
			return;
		}

		_computerConcentricRadiusCanvas = Mathf.Max(4f, fit.CornerRadius);
		Vector2 targetMin = new(fit.MinX - parentBounds.xMin, fit.MinY - parentBounds.yMin);
		Vector2 targetMax = new(fit.MaxX - parentBounds.xMax, fit.MaxY - parentBounds.yMax);
		float parentZInCanvas = canvas.transform.InverseTransformPoint(parentRect.position).z;
		float targetLocalZ = (fit.ScreenZ - FlushClearanceCanvasUnits) - parentZInCanvas;

		ApplyApertureRectOffsets(rootRect, targetMin, targetMax, targetLocalZ);
	}

	private bool TryResolveHostApertureFit(
		RectTransform rootRect,
		out Canvas canvas,
		out RectTransform parentRect,
		out ComputerApertureFit fit
	) {
		fit = default;
		canvas = null;
		parentRect = rootRect.parent as RectTransform;
		if (parentRect == null) return false;

		canvas = GetComponentInParent<Canvas>();
		if (canvas == null || GetComponentInParent<Assets.Scripts.Objects.Electrical.Console>() != null) {
			ResetApertureOffsetsIfNeeded(rootRect);
			return false;
		}

		Assets.Scripts.Objects.Thing computer = GetComponentInParent<Assets.Scripts.Objects.Electrical.Computer>();
		Assets.Scripts.Objects.Thing hostThing = computer != null
			? computer
			: GetComponentInParent<Assets.Scripts.Objects.Electrical.Laptop>();
		if (hostThing == null || !TryGetComputerApertureFit(hostThing.PrefabName, out fit)) {
			ResetApertureOffsetsIfNeeded(rootRect);
			return false;
		}
		return true;
	}

	private void ApplyApertureRectOffsets(RectTransform rootRect, Vector2 targetMin, Vector2 targetMax, float targetLocalZ) {
		_apertureFitApplied = true;
		bool offsetsChanged = (rootRect.offsetMin - targetMin).sqrMagnitude > 0.001f
			|| (rootRect.offsetMax - targetMax).sqrMagnitude > 0.001f;
		bool zChanged = Mathf.Abs(rootRect.localPosition.z - targetLocalZ) > 0.001f;
		if (!offsetsChanged && !zChanged) return;

		_applyingApertureFit = true;
		try {
			if (offsetsChanged) {
				rootRect.offsetMin = targetMin;
				rootRect.offsetMax = targetMax;
			}
			if (zChanged) {
				Vector3 updated = rootRect.localPosition;
				updated.z = targetLocalZ;
				rootRect.localPosition = updated;
			}
		} finally {
			_applyingApertureFit = false;
		}
	}

	private void ResetApertureOffsetsIfNeeded(RectTransform rootRect) {
		if (!_apertureFitApplied) {
			return;
		}
		_apertureFitApplied = false;

		Assets.Scripts.Objects.Electrical.Computer hostComputer = GetComponentInParent<Assets.Scripts.Objects.Electrical.Computer>();
		float defaultZ = hostComputer != null ? hostComputer.ZOffset() : 0f;
		Vector3 lp = rootRect.localPosition;
		bool hasOffset = rootRect.offsetMin.sqrMagnitude > 0.001f
			|| rootRect.offsetMax.sqrMagnitude > 0.001f
			|| Mathf.Abs(lp.z - defaultZ) > 0.001f;
		if (!hasOffset) {
			return;
		}

		_applyingApertureFit = true;
		try {
			rootRect.offsetMin = Vector2.zero;
			rootRect.offsetMax = Vector2.zero;
			lp.z = defaultZ;
			rootRect.localPosition = lp;
		} finally {
			_applyingApertureFit = false;
		}
	}

	/// <summary>
	/// Physical inner bezel aperture bounds and recessed screen depth in Canvas local units,
	/// measured directly from Stationeers' 3D prefab meshes.
	/// </summary>
	private static bool TryGetComputerApertureFit(string prefabName, out ComputerApertureFit fit) {
		switch (prefabName) {
			case "StructureComputer":
				fit = new ComputerApertureFit(-439.0f, 441.5f, -304.8f, 298.8f, screenZ: 9.6f, cornerRadius: 38.0f);
				return true;
			case "StructureComputerUpright":
				fit = new ComputerApertureFit(-462.1f, 464.6f, -319.5f, 315.9f, screenZ: 6.0f, cornerRadius: 40.0f);
				return true;
			case "StructureComputerBigScreen":
				fit = new ComputerApertureFit(-445.1f, 445.1f, -304.2f, 305.7f, screenZ: 2.0f, cornerRadius: 39.0f);
				return true;
			case "StructureComputerBigScreenWallMounted":
				fit = new ComputerApertureFit(-445.1f, 445.1f, -304.9f, 304.9f, screenZ: 4.3f, cornerRadius: 39.0f);
				return true;
			case "ItemLaptop":
				fit = new ComputerApertureFit(-412.3f, 412.3f, -284.0f, 281.2f, screenZ: 8.5f, cornerRadius: 35.5f);
				return true;
			default:
				fit = default;
				return false;
		}
	}
}
