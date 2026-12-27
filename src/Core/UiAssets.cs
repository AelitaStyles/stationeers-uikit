// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using Assets.Scripts;
using TMPro;
using UnityEngine;

namespace Stationeers.UiKit;

/// <summary>
/// Lazy-loaded procedural sprite and font registry shared by all controls.
/// </summary>
public static class UiAssets {
	private static bool _loaded;

	private static Sprite _windowShadow;
	private static Sprite _panelSurface;
	private static Sprite _buttonSurface;
	private static Sprite _primaryButtonSurface;
	private static Sprite _recessedSurface;
	private static Sprite _dropdownPopupSurface;
	private static Sprite _tabFill;
	private static Sprite _controlFill;
	private static Sprite _accentOutline;
	private static Sprite _selectionOutline;
	private static Sprite _tileRim;
	private static Sprite _roundedMask;
	private static Sprite _topScrollCue;
	private static Sprite _bottomScrollCue;
	private static Sprite _scrollbarTrack;
	private static Sprite _scrollbarHandle;
	private static Sprite _sliderTrack;
	private static Sprite _sliderFill;
	private static Sprite _sliderHandle;
	private static Sprite _sliderValuePill;
	private static Sprite _checkmark;
	private static Sprite _chevronDown;
	private static Sprite _searchIcon;
	private static TMP_FontAsset _cleanFontSource;
	private static Material _cleanFontMaterial;

	/// <summary>Active Stationeers UI font from <see cref="Localization.CurrentFont"/>.</summary>
	public static TMP_FontAsset Font => Localization.CurrentFont;

	/// <summary>Feathered drop shadow sized for modal panels and floating popups.</summary>
	public static Sprite WindowShadow         { get { EnsureLoaded(); return _windowShadow; } }

	/// <summary>9-sliced diagonal gradient surface for modal windows.</summary>
	public static Sprite PanelSurface         { get { EnsureLoaded(); return _panelSurface; } }

	/// <summary>9-sliced diagonal gradient surface for raised buttons, dropdowns, and icon tiles.</summary>
	public static Sprite ButtonSurface        { get { EnsureLoaded(); return _buttonSurface; } }

	/// <summary>9-sliced Stationeers orange diagonal gradient surface for primary action buttons.</summary>
	public static Sprite PrimaryButtonSurface  { get { EnsureLoaded(); return _primaryButtonSurface; } }

	/// <summary>9-sliced recessed well surface for scroll areas and text inputs.</summary>
	public static Sprite RecessedSurface      { get { EnsureLoaded(); return _recessedSurface; } }

	/// <summary>9-sliced dark slate surface for floating dropdown lists.</summary>
	public static Sprite DropdownPopupSurface { get { EnsureLoaded(); return _dropdownPopupSurface; } }

	/// <summary>White rounded fill sprite tinted by tab button colour blocks.</summary>
	public static Sprite TabFill              { get { EnsureLoaded(); return _tabFill; } }

	/// <summary>White rounded box sprite shared by checkboxes and dropdown option rows.</summary>
	public static Sprite ControlFill          { get { EnsureLoaded(); return _controlFill; } }

	/// <summary>1 px white hollow border tinted for accented buttons.</summary>
	public static Sprite AccentOutline        { get { EnsureLoaded(); return _accentOutline; } }

	/// <summary>2 px white hollow border tinted for selected tile highlights.</summary>
	public static Sprite SelectionOutline     { get { EnsureLoaded(); return _selectionOutline; } }

	/// <summary>1 px slate border overlaid on rounded picture tiles.</summary>
	public static Sprite TileRim              { get { EnsureLoaded(); return _tileRim; } }

	/// <summary>Rounded rectangle mask sprite for clipping picture tile previews.</summary>
	public static Sprite RoundedMask          { get { EnsureLoaded(); return _roundedMask; } }

	/// <summary>Top overflow fade overlay for scroll areas.</summary>
	public static Sprite TopScrollCue         { get { EnsureLoaded(); return _topScrollCue; } }

	/// <summary>Bottom overflow fade overlay for scroll areas.</summary>
	public static Sprite BottomScrollCue      { get { EnsureLoaded(); return _bottomScrollCue; } }

	/// <summary>Sunken track sprite for vertical scrollbars.</summary>
	public static Sprite ScrollbarTrack       { get { EnsureLoaded(); return _scrollbarTrack; } }

	/// <summary>Vertical gradient thumb sprite for vertical scrollbars.</summary>
	public static Sprite ScrollbarHandle      { get { EnsureLoaded(); return _scrollbarHandle; } }

	/// <summary>Recessed track sprite for horizontal sliders.</summary>
	public static Sprite SliderTrack          { get { EnsureLoaded(); return _sliderTrack; } }

	/// <summary>White fill bar sprite tinted orange for slider progress.</summary>
	public static Sprite SliderFill           { get { EnsureLoaded(); return _sliderFill; } }

	/// <summary>Vertical pill thumb sprite for horizontal sliders.</summary>
	public static Sprite SliderHandle         { get { EnsureLoaded(); return _sliderHandle; } }

	/// <summary>Dark rounded pill sprite for slider value readouts.</summary>
	public static Sprite SliderValuePill      { get { EnsureLoaded(); return _sliderValuePill; } }

	/// <summary>Anti-aliased white checkmark icon for checkboxes.</summary>
	public static Sprite Checkmark            { get { EnsureLoaded(); return _checkmark; } }

	/// <summary>Downward triangle icon for dropdown triggers.</summary>
	public static Sprite ChevronDown          { get { EnsureLoaded(); return _chevronDown; } }

	/// <summary>Anti-aliased white magnifying-glass icon for search inputs.</summary>
	public static Sprite SearchIcon           { get { EnsureLoaded(); return _searchIcon; } }

	/// <summary>
	/// Applies Stationeers' active font and default SDF material to <paramref name="text"/>.
	/// </summary>
	public static void ApplyFont(TextMeshProUGUI text) {
		if (text == null) return;
		TMP_FontAsset font = Font;
		if (font == null) return;
		text.font = font;
		// Always use the font's default SDF material, never InputWindow.TitleText's dilated headline material.
		if (font.material != null) {
			text.fontSharedMaterial = font.material;
		}
	}

	/// <summary>
	/// Applies the active font with a cached shadow-free SDF material (underlay, outline,
	/// bevel, and glow disabled) for monochrome LCDs and clean flat text displays.
	/// </summary>
	public static void ApplyCleanFont(TMP_Text text) {
		if (text == null) return;
		TMP_FontAsset font = Font;
		if (font == null) return;
		text.font = font;
		Material clean = GetCleanFontMaterial(font);
		if (clean != null) {
			text.fontSharedMaterial = clean;
		}
	}

	/// <summary>
	/// Creates a new shadow-free SDF material cloned from <paramref name="font"/> with underlay,
	/// outline, bevel, and glow keywords disabled. Caller owns and must destroy the returned material.
	/// </summary>
	public static Material CreateCleanFontMaterial(TMP_FontAsset font) {
		if (UiPrimitives.IsHeadless || font == null || font.material == null) {
			return null;
		}
		Material mat = new(font.material) { hideFlags = HideFlags.HideAndDontSave };
		mat.DisableKeyword("UNDERLAY_ON");
		mat.DisableKeyword("UNDERLAY_INNER");
		mat.DisableKeyword("OUTLINE_ON");
		mat.DisableKeyword("GLOW_ON");
		mat.DisableKeyword("BEVEL_ON");
		return mat;
	}

	private static Material GetCleanFontMaterial(TMP_FontAsset font) {
		if (UiPrimitives.IsHeadless || font == null || font.material == null) {
			return null;
		}
		if (_cleanFontMaterial != null && _cleanFontSource == font) {
			return _cleanFontMaterial;
		}
		DestroyCleanFontMaterial();
		Material mat = CreateCleanFontMaterial(font);
		if (mat == null) {
			return null;
		}
		_cleanFontSource = font;
		_cleanFontMaterial = mat;
		return mat;
	}

	private static void DestroyCleanFontMaterial() {
		if (_cleanFontMaterial != null) {
			Object.Destroy(_cleanFontMaterial);
			_cleanFontMaterial = null;
		}
		_cleanFontSource = null;
	}

	/// <summary>
	/// Generates all procedural sprites if they have not been created yet.
	/// Called automatically on first access to any sprite property.
	/// </summary>
	public static void EnsureLoaded() {
		if (UiPrimitives.IsHeadless || (_loaded && _panelSurface != null)) {
			return;
		}
		if (_loaded) {
			Reset();
		}

		// 3-tier luminance surfaces: modal panel, raised buttons/tiles, and recessed wells.
		_panelSurface = ProceduralSprites.CreateDiagonalGradient(
			96, 96, 9, 1, UiTheme.PanelTopLeft, UiTheme.PanelBottomRight, UiTheme.PanelRim);
		_buttonSurface = ProceduralSprites.CreateDiagonalGradient(
			64, 64, 6, 1, UiTheme.ButtonTopLeft, UiTheme.ButtonBottomRight, UiTheme.ButtonRim);
		_primaryButtonSurface = ProceduralSprites.CreateDiagonalGradient(
			64, 64, 6, 1, UiTheme.PrimaryButtonTopLeft, UiTheme.PrimaryButtonBottomRight, UiTheme.PrimaryButtonRim);
		_recessedSurface = ProceduralSprites.CreateRecessedSurface(
			64, 64, 6, UiTheme.RecessedTopLeft, UiTheme.RecessedBottomRight);
		_dropdownPopupSurface = ProceduralSprites.CreateRounded(
			48, 48, 6, 1, UiTheme.DropdownPopupFill, UiTheme.DropdownPopupRim);

		_windowShadow = ProceduralSprites.CreateSoftShadow(80, 80, innerRadius: 9, feather: 14);
		_tabFill = ProceduralSprites.CreateRounded(24, 24, 5, 0, Color.white, Color.white);
		_controlFill = ProceduralSprites.CreateRounded(32, 32, 4, 0, Color.white, Color.clear);
		_accentOutline = ProceduralSprites.CreateHollowBorder(24, 24, 5, 1, Color.white);
		_selectionOutline = ProceduralSprites.CreateHollowBorder(32, 32, 6, 2, Color.white);
		_tileRim = ProceduralSprites.CreateHollowBorder(32, 32, 6, 1, UiTheme.TileRim);
		_roundedMask = ProceduralSprites.CreateRounded(32, 32, 6, 0, Color.white, Color.white);

		_topScrollCue = ProceduralSprites.CreateVerticalFade(48, 42, radius: 5, maxAlpha: 0.85f, darkAtTop: true);
		_bottomScrollCue = ProceduralSprites.CreateVerticalFade(48, 42, radius: 5, maxAlpha: 0.85f, darkAtTop: false);

		_scrollbarTrack = ProceduralSprites.CreateRounded(16, 16, 4, 0, UiTheme.ScrollbarTrack, Color.clear);
		_scrollbarHandle = ProceduralSprites.CreateVerticalGradient(
			16, 32, 4, 1, UiTheme.ScrollbarHandleTop, UiTheme.ScrollbarHandleBottom, UiTheme.ScrollbarHandleRim);

		_sliderTrack = ProceduralSprites.CreateRounded(24, 12, 3, 0, UiTheme.SliderTrack, Color.clear);
		_sliderFill = ProceduralSprites.CreateRounded(24, 12, 3, 0, Color.white, Color.clear);
		_sliderHandle = ProceduralSprites.CreateRounded(16, 32, 4, 1, Color.white, UiTheme.SliderHandleRim);
		_sliderValuePill = ProceduralSprites.CreateRounded(32, 32, 5, 0, UiTheme.SliderValueFill, Color.clear);

		_checkmark = ProceduralSprites.CreateCheckmark(48);
		_chevronDown = ProceduralSprites.CreateTriangleDown(16);
		_searchIcon = ProceduralSprites.CreateSearchIcon(32);

		_loaded = true;
	}

	/// <summary>
	/// Destroys all procedurally generated UI sprites and textures so they are rebuilt cleanly on next use.
	/// </summary>
	public static void Reset() {
		UiPrimitives.DestroySprite(ref _panelSurface);
		UiPrimitives.DestroySprite(ref _buttonSurface);
		UiPrimitives.DestroySprite(ref _primaryButtonSurface);
		UiPrimitives.DestroySprite(ref _recessedSurface);
		UiPrimitives.DestroySprite(ref _dropdownPopupSurface);
		UiPrimitives.DestroySprite(ref _windowShadow);
		UiPrimitives.DestroySprite(ref _tabFill);
		UiPrimitives.DestroySprite(ref _controlFill);
		UiPrimitives.DestroySprite(ref _accentOutline);
		UiPrimitives.DestroySprite(ref _selectionOutline);
		UiPrimitives.DestroySprite(ref _tileRim);
		UiPrimitives.DestroySprite(ref _roundedMask);
		UiPrimitives.DestroySprite(ref _topScrollCue);
		UiPrimitives.DestroySprite(ref _bottomScrollCue);
		UiPrimitives.DestroySprite(ref _scrollbarTrack);
		UiPrimitives.DestroySprite(ref _scrollbarHandle);
		UiPrimitives.DestroySprite(ref _sliderTrack);
		UiPrimitives.DestroySprite(ref _sliderFill);
		UiPrimitives.DestroySprite(ref _sliderHandle);
		UiPrimitives.DestroySprite(ref _sliderValuePill);
		UiPrimitives.DestroySprite(ref _checkmark);
		UiPrimitives.DestroySprite(ref _chevronDown);
		UiPrimitives.DestroySprite(ref _searchIcon);
		DestroyCleanFontMaterial();
		_loaded = false;
	}
}
