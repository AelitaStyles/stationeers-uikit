// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using Assets.Scripts.Objects;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Stationeers.UiKit;

/// <summary>
/// Builder helpers for dark-ink-on-backlit-LCD WorldSpace displays (such as handheld tools,
/// pipe/cable analysers, and small industrial status screens) mounted directly onto a device's
/// own coloured LCD mesh face.
/// </summary>
public static class MonochromeLcdBuilder {
	/// <summary>
	/// Bright green backlight emission matching vanilla Stationeers' <c>ColorGreenEmissive</c>
	/// on-state material so dark monochrome LCD ink pops cleanly in darkness and shadow.
	/// </summary>
	public static readonly Color DefaultGreenBacklightEmission = new(0.286f, 1.3f, 0.0f, 1f);

	/// <summary>
	/// Creates a <see cref="DeviceScreenHost"/> pre-configured for a monochrome LCD display:
	/// dark backdrop and glass overlay disabled, and zeroed root layout padding so ink elements
	/// sit directly over the host device's physical LCD surface.
	/// </summary>
	public static DeviceScreenHost CreateHost(
		Transform parent,
		string name,
		float referenceHeight = 116f,
		float dynamicPixelsPerUnit = 10f,
		ScreenScaleMode scaleMode = ScreenScaleMode.FitReference,
		bool interactive = false
	) {
		DeviceScreenHost host = DeviceScreenHost.Create(
			parent,
			name: name,
			style: ScreenStyle.Terminal,
			referenceHeight: referenceHeight,
			dynamicPixelsPerUnit: dynamicPixelsPerUnit,
			scaleMode: scaleMode,
			interactive: interactive
		);
		if (host == null || !host.IsValid) {
			return host;
		}

		host.SetBackdropVisible(false);
		host.SetGlassOverlayVisible(false);
		if (host.Content.TryGetComponent(out VerticalLayoutGroup contentVlg)) {
			contentVlg.padding = new RectOffset(0, 0, 0, 0);
			contentVlg.spacing = 0f;
		}
		return host;
	}

	/// <summary>
	/// Creates a full-stretch vertical surface container inside a monochrome LCD canvas.
	/// </summary>
	public static GameObject CreateSurface(
		Transform parent,
		string name = "MonochromeLcd",
		RectOffset padding = null,
		float spacing = 2f,
		TextAnchor alignment = TextAnchor.UpperLeft
	) {
		GameObject root = UiPrimitives.CreateChild(
			parent, name, typeof(RectTransform), typeof(VerticalLayoutGroup));
		UiPrimitives.StretchFull(root.GetComponent<RectTransform>());
		UiPrimitives.ConfigureVerticalLayout(
			root.GetComponent<VerticalLayoutGroup>(),
			spacing: spacing,
			padding: padding ?? new RectOffset(5, 5, 4, 4),
			alignment: alignment
		);
		return root;
	}

	/// <summary>
	/// Creates a crisp single-line monochrome ink label styled in <see cref="ScreenTheme.LcdInk"/>
	/// (or <see cref="ScreenTheme.LcdInkMuted"/> when <paramref name="muted"/> is <c>true</c>).
	/// </summary>
	public static TextMeshProUGUI CreateLabel(
		Transform parent,
		string text,
		float size,
		bool muted = false,
		FontStyles style = FontStyles.Bold,
		TextAlignmentOptions alignment = TextAlignmentOptions.MidlineLeft,
		bool autoSize = false,
		float minFontSize = 10f
	) {
		Color ink = muted ? ScreenTheme.LcdInkMuted : ScreenTheme.LcdInk;
		TextMeshProUGUI lbl = UiPrimitives.CreateLabel(parent, text, size, ink, style);
		lbl.alignment = alignment;
		lbl.enableWordWrapping = false;
		lbl.overflowMode = TextOverflowModes.Ellipsis;
		lbl.richText = false;
		lbl.raycastTarget = false;
		if (autoSize) {
			lbl.enableAutoSizing = true;
			lbl.fontSizeMin = minFontSize;
			lbl.fontSizeMax = size;
		}
		return lbl;
	}

	/// <summary>
	/// Creates a thin horizontal ink divider rule across a monochrome LCD column.
	/// </summary>
	public static GameObject CreateDivider(
		Transform parent,
		string name = "Divider",
		float height = 1.5f,
		Color? color = null
	) {
		GameObject divGo = UiPrimitives.CreateChild(
			parent, name, typeof(RectTransform), typeof(Image), typeof(LayoutElement));
		Image img = divGo.GetComponent<Image>();
		img.color = color ?? ScreenTheme.LcdInkMuted;
		img.raycastTarget = false;
		LayoutElement le = divGo.GetComponent<LayoutElement>();
		le.minHeight = height;
		le.preferredHeight = height;
		le.flexibleWidth = 1f;
		return divGo;
	}

	/// <summary>
	/// Creates a flat monochrome progress bar with a faint ghost track (<see cref="ScreenTheme.LcdInkTrack"/>)
	/// and solid dark ink fill (<see cref="ScreenTheme.LcdInk"/>). Set <c>fill.anchorMax = new Vector2(ratio, 1f)</c>
	/// to update the bar fill.
	/// </summary>
	public static RectTransform CreateBar(
		Transform parent,
		string name = "Bar",
		float height = 12f,
		Color? fillColor = null,
		Color? trackColor = null
	) {
		GameObject track = UiPrimitives.CreateChild(
			parent, name, typeof(RectTransform), typeof(Image), typeof(LayoutElement));
		Image trackImg = track.GetComponent<Image>();
		trackImg.color = trackColor ?? ScreenTheme.LcdInkTrack;
		trackImg.raycastTarget = false;
		LayoutElement trackLe = track.GetComponent<LayoutElement>();
		trackLe.preferredWidth = 0f;
		trackLe.flexibleWidth = 1f;
		trackLe.minHeight = height;
		trackLe.preferredHeight = height;

		GameObject fillGo = UiPrimitives.CreateChild(track.transform, "Fill", typeof(RectTransform), typeof(Image));
		RectTransform fillRt = fillGo.GetComponent<RectTransform>();
		fillRt.anchorMin = Vector2.zero;
		fillRt.anchorMax = new Vector2(0f, 1f);
		fillRt.offsetMin = Vector2.zero;
		fillRt.offsetMax = Vector2.zero;
		Image fillImg = fillGo.GetComponent<Image>();
		fillImg.color = fillColor ?? ScreenTheme.LcdInk;
		fillImg.raycastTarget = false;
		return fillRt;
	}

	/// <summary>
	/// Creates a fixed-size monochrome ink-tinted icon <see cref="Image"/> with aspect ratio preserved.
	/// </summary>
	public static Image CreateIcon(
		Transform parent,
		string name,
		Sprite sprite,
		float size,
		Color? tint = null
	) {
		GameObject go = UiPrimitives.CreateChild(
			parent, name, typeof(RectTransform), typeof(Image), typeof(LayoutElement));
		Image img = go.GetComponent<Image>();
		img.sprite = sprite;
		img.color = tint ?? ScreenTheme.LcdInk;
		img.preserveAspect = true;
		img.raycastTarget = false;

		LayoutElement le = go.GetComponent<LayoutElement>();
		le.minWidth = size;
		le.preferredWidth = size;
		le.minHeight = size;
		le.preferredHeight = size;
		le.flexibleWidth = 0f;
		return img;
	}

	/// <summary>
	/// Creates a hollow retro segmented battery glyph (outline frame, positive terminal nub, and
	/// discrete ink segments) styled for monochrome LCD headers.
	/// </summary>
	public static (GameObject Root, Image[] Segments) CreateSegmentedBattery(
		Transform parent,
		int segmentCount = 4,
		float bodyWidth = 34f,
		float bodyHeight = 17f
	) {
		int count = Mathf.Max(1, segmentCount);
		const float nubWidth = 3.5f;

		GameObject iconWrap = UiPrimitives.CreateChild(
			parent, "BatteryGlyph", typeof(RectTransform), typeof(LayoutElement));
		LayoutElement iconLe = iconWrap.GetComponent<LayoutElement>();
		iconLe.minWidth = bodyWidth + nubWidth + 0.5f;
		iconLe.preferredWidth = bodyWidth + nubWidth + 0.5f;
		iconLe.preferredHeight = bodyHeight;

		GameObject frameGo = UiPrimitives.CreateChild(iconWrap.transform, "Frame", typeof(RectTransform), typeof(Image));
		RectTransform frameRt = frameGo.GetComponent<RectTransform>();
		frameRt.anchorMin = new Vector2(0f, 0.5f);
		frameRt.anchorMax = new Vector2(0f, 0.5f);
		frameRt.pivot = new Vector2(0f, 0.5f);
		frameRt.anchoredPosition = Vector2.zero;
		frameRt.sizeDelta = new Vector2(bodyWidth, bodyHeight);
		Image frameImg = UiPrimitives.ConfigureSlicedImage(
			frameGo.GetComponent<Image>(), ScreenAssets.FocusBorder, ScreenTheme.LcdInk);
		frameImg.raycastTarget = false;

		GameObject nubGo = UiPrimitives.CreateChild(iconWrap.transform, "Nub", typeof(RectTransform), typeof(Image));
		RectTransform nubRt = nubGo.GetComponent<RectTransform>();
		nubRt.anchorMin = new Vector2(0f, 0.5f);
		nubRt.anchorMax = new Vector2(0f, 0.5f);
		nubRt.pivot = new Vector2(0f, 0.5f);
		nubRt.anchoredPosition = new Vector2(bodyWidth, 0f);
		nubRt.sizeDelta = new Vector2(nubWidth, bodyHeight * 0.53f);
		Image nubImg = nubGo.GetComponent<Image>();
		nubImg.color = ScreenTheme.LcdInk;
		nubImg.raycastTarget = false;

		const float insetX = 3.5f;
		const float gap = 1.5f;
		float usableWidth = Mathf.Max(4f, bodyWidth - insetX * 2f - gap * (count - 1));
		float segWidth = usableWidth / count;
		float segHeight = Mathf.Max(4f, bodyHeight - 7.5f);

		Image[] segments = new Image[count];
		for (int i = 0; i < count; i++) {
			GameObject segGo = UiPrimitives.CreateChild(frameGo.transform, $"Seg{i}", typeof(RectTransform), typeof(Image));
			RectTransform segRt = segGo.GetComponent<RectTransform>();
			segRt.anchorMin = new Vector2(0f, 0.5f);
			segRt.anchorMax = new Vector2(0f, 0.5f);
			segRt.pivot = new Vector2(0f, 0.5f);
			segRt.anchoredPosition = new Vector2(insetX + i * (segWidth + gap), 0f);
			segRt.sizeDelta = new Vector2(segWidth, segHeight);
			Image segImg = segGo.GetComponent<Image>();
			segImg.color = ScreenTheme.LcdInk;
			segImg.raycastTarget = false;
			segments[i] = segImg;
		}

		return (iconWrap, segments);
	}

	/// <summary>
	/// Updates a segmented battery glyph created by <see cref="CreateSegmentedBattery"/>,
	/// switching each segment between <see cref="ScreenTheme.LcdInk"/> and <see cref="ScreenTheme.LcdInkTrack"/>.
	/// </summary>
	public static void UpdateSegmentedBattery(Image[] segments, float chargeRatio, bool hasBattery = true) {
		if (segments == null || segments.Length == 0) return;

		int litSegments = hasBattery && chargeRatio > 0.02f
			? Mathf.Clamp(Mathf.CeilToInt(Mathf.Clamp01(chargeRatio) * segments.Length), 1, segments.Length)
			: 0;
		for (int i = 0; i < segments.Length; i++) {
			if (segments[i] != null) {
				segments[i].color = i < litSegments ? ScreenTheme.LcdInk : ScreenTheme.LcdInkTrack;
			}
		}
	}
}

/// <summary>
/// Clones a device's LCD submesh material to drive a subtle sub-HDR backlight emission that keeps
/// monochrome dark ink legible in shadows and darkness, restoring the original shared material on
/// <see cref="Dispose"/>.
/// </summary>
public sealed class MonochromeLcdBacklight : IDisposable {
	private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

	private MeshRenderer _renderer;
	private ThingRenderer _thingRenderer;
	private int _submeshIndex = -1;
	private Material _originalMaterial;
	private Material _clonedMaterial;
	private Color _emissionOn;
	private bool _isLit;

	/// <summary><c>true</c> while the backlight is currently lit.</summary>
	public bool IsLit => _isLit;

	/// <summary>
	/// Heuristic matching Stationeers' standard green LCD face materials (such as <c>ColorGreen</c>
	/// or a green-dominant albedo).
	/// </summary>
	public static bool IsGreenScreenMaterial(Material mat) {
		if (mat == null) return false;
		if (!string.IsNullOrEmpty(mat.name) &&
			mat.name.IndexOf("Green", StringComparison.OrdinalIgnoreCase) >= 0) {
			return true;
		}
		if (mat.HasProperty("_Color")) {
			Color c = mat.color;
			if (c.g > 0.35f && c.g > c.r * 1.4f && c.g > c.b * 1.4f) {
				return true;
			}
		}
		return false;
	}

	/// <summary>
	/// Finds the first <see cref="MeshRenderer"/> submesh under <paramref name="root"/> matching
	/// <paramref name="materialPredicate"/> (defaults to <see cref="IsGreenScreenMaterial"/>),
	/// clones its material, and applies <paramref name="emissionOn"/>.
	/// Returns <c>null</c> on headless servers or if no matching submesh is found.
	/// </summary>
	public static MonochromeLcdBacklight TryAttach(
		Transform root,
		Func<Material, bool> materialPredicate = null,
		Color? emissionOn = null,
		bool startLit = true
	) {
		if (UiPrimitives.IsHeadless || root == null) {
			return null;
		}

		Func<Material, bool> predicate = materialPredicate ?? IsGreenScreenMaterial;
		Color litColor = emissionOn ?? MonochromeLcdBuilder.DefaultGreenBacklightEmission;
		MeshRenderer[] renderers = root.GetComponentsInChildren<MeshRenderer>(includeInactive: true);
		for (int r = 0; r < renderers.Length; r++) {
			MonochromeLcdBacklight attached = TryAttachToRenderer(root, renderers[r], predicate, litColor, startLit);
			if (attached != null) return attached;
		}

		return null;
	}

	private static MonochromeLcdBacklight TryAttachToRenderer(
		Transform root,
		MeshRenderer mr,
		Func<Material, bool> predicate,
		Color litColor,
		bool startLit
	) {
		if (mr == null) return null;
		Material[] mats = mr.sharedMaterials;
		if (mats == null) return null;

		for (int s = 0; s < mats.Length; s++) {
			if (!predicate(mats[s])) continue;

			Material clone = new(mats[s]) {
				name = $"{mats[s].name}_UiKitBacklit"
			};
			ApplyEmission(clone, startLit ? litColor : Color.black);

			ThingRenderer thingRenderer = FindThingRenderer(root, mr);
			MonochromeLcdBacklight backlight = new() {
				_renderer = mr,
				_thingRenderer = thingRenderer,
				_submeshIndex = s,
				_originalMaterial = mats[s],
				_clonedMaterial = clone,
				_emissionOn = litColor,
				_isLit = startLit
			};

			mats[s] = clone;
			ApplyMaterials(mr, thingRenderer, mats);
			return backlight;
		}
		return null;
	}

	/// <summary>Switches the backlight emission on or off and keeps <see cref="ThingRenderer"/> synced.</summary>
	public void SetLit(bool lit) {
		if (_clonedMaterial == null) return;

		bool stateChanged = _isLit != lit;
		if (stateChanged) {
			_isLit = lit;
			ApplyEmission(_clonedMaterial, lit ? _emissionOn : Color.black);
		}

		if (_thingRenderer == null && _renderer != null) {
			_thingRenderer = FindThingRenderer(_renderer.transform, _renderer);
		}

		// Re-bind if Stationeers' ThingRenderer/RocketRenderer was swapped or reset (e.g. after paint or load).
		bool needsRebind = NeedsMaterialRebind();
		if (needsRebind || stateChanged) {
			RebindMaterialSlot(needsRebind);
		}
	}

	private void RebindMaterialSlot(bool updateOriginal) {
		if (_renderer == null || _submeshIndex < 0) return;
		Material[] mats = _renderer.sharedMaterials;
		if (mats == null || _submeshIndex >= mats.Length) return;

		if (updateOriginal && mats[_submeshIndex] != _clonedMaterial) {
			_originalMaterial = mats[_submeshIndex];
		}
		mats[_submeshIndex] = _clonedMaterial;
		ApplyMaterials(_renderer, _thingRenderer, mats);
	}

	/// <summary>Restores the host renderer's original shared material and destroys the cloned material.</summary>
	public void Dispose() {
		if (_renderer != null && _originalMaterial != null && _submeshIndex >= 0) {
			Material[] mats = _renderer.sharedMaterials;
			if (mats != null && _submeshIndex < mats.Length && mats[_submeshIndex] == _clonedMaterial) {
				mats[_submeshIndex] = _originalMaterial;
				ApplyMaterials(_renderer, _thingRenderer, mats);
			}
		}
		if (_clonedMaterial != null) {
			Object.Destroy(_clonedMaterial);
		}
		_clonedMaterial = null;
		_originalMaterial = null;
		_thingRenderer = null;
		_renderer = null;
		_submeshIndex = -1;
		_isLit = false;
	}

	/// <summary>Finds the owning <see cref="ThingRenderer"/> for <paramref name="mr"/> on the parent <see cref="Thing"/>.</summary>
	private static ThingRenderer FindThingRenderer(Transform root, MeshRenderer mr) {
		if (root == null || mr == null) return null;
		Thing thing = root.GetComponentInParent<Thing>();
		if (thing == null || thing.Renderers == null) return null;
		for (int i = 0; i < thing.Renderers.Count; i++) {
			ThingRenderer tr = thing.Renderers[i];
			if (tr != null && ReferenceEquals(tr.UnityRenderer, mr)) {
				return tr;
			}
		}
		return null;
	}

	/// <summary>
	/// Returns <c>true</c> if the Unity renderer or its <see cref="ThingRenderer.RocketRenderer"/> no longer
	/// references <see cref="_clonedMaterial"/> at <see cref="_submeshIndex"/>.
	/// </summary>
	private bool NeedsMaterialRebind() {
		if (_renderer == null || _submeshIndex < 0) return false;
		if (SlotMismatchesClonedMaterial(_renderer.sharedMaterials)) {
			return true;
		}
		return _thingRenderer?.RocketRenderer != null
			&& SlotMismatchesClonedMaterial(_thingRenderer.RocketRenderer.Materials);
	}

	private bool SlotMismatchesClonedMaterial(Material[] mats) =>
		mats != null && _submeshIndex < mats.Length && !ReferenceEquals(mats[_submeshIndex], _clonedMaterial);

	/// <summary>Applies <paramref name="mats"/> to both Unity's <see cref="MeshRenderer"/> and Stationeers' <see cref="ThingRenderer"/>.</summary>
	private static void ApplyMaterials(MeshRenderer mr, ThingRenderer tr, Material[] mats) {
		if (tr != null) {
			tr.sharedMaterials = mats;
		} else if (mr != null) {
			mr.sharedMaterials = mats;
		}
	}

	/// <summary>Toggles the shader emission keyword and writes <paramref name="emission"/> to <c>_EmissionColor</c>.</summary>
	private static void ApplyEmission(Material mat, Color emission) {
		if (mat == null) return;
		bool lit = emission.r > 0.0001f || emission.g > 0.0001f || emission.b > 0.0001f;
		if (lit) {
			mat.EnableKeyword("_EMISSION");
		} else {
			mat.DisableKeyword("_EMISSION");
		}
		if (mat.HasProperty(EmissionColorId)) {
			mat.SetColor(EmissionColorId, emission);
		}
	}
}
