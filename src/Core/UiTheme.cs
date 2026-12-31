// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using UnityEngine;
using UnityEngine.UI;

namespace Stationeers.UiKit;

/// <summary>
/// Visual style variants for modal buttons built with <see cref="ButtonBuilder.Create"/>.
/// </summary>
public enum ButtonStyle {
	/// <summary>Standard raised dark-slate button.</summary>
	Default,

	/// <summary>Stationeers orange primary action button.</summary>
	Primary
}

/// <summary>
/// Vanilla Stationeers UI colour palette and shared <see cref="ColorBlock"/> presets.
/// </summary>
public static class UiTheme {
	/// <summary>
	/// Creates a <see cref="Color"/> from 0-255 RGB channels and an optional 0-1 alpha.
	/// </summary>
	public static Color Rgb(byte r, byte g, byte b, float alpha = 1f) =>
		new(r / 255f, g / 255f, b / 255f, alpha);

	/// <summary>
	/// Returns a copy of <paramref name="color"/> with a different alpha channel.
	/// </summary>
	public static Color WithAlpha(Color color, float alpha) =>
		new(color.r, color.g, color.b, alpha);

	/// <summary>Full-screen dimming backdrop behind modal windows.</summary>
	public static readonly Color ModalScrim        = Rgb(5, 6, 9, 0.42f);

	/// <summary>Primary Stationeers accent orange (#F65D18).</summary>
	public static readonly Color AccentOrange      = Rgb(246, 93, 24);

	/// <summary>Brighter accent orange used on hover.</summary>
	public static readonly Color AccentOrangeHover = Rgb(255, 115, 41);

	/// <summary>Primary foreground text colour.</summary>
	public static readonly Color TextPrimary       = Rgb(240, 242, 245);

	/// <summary>Secondary text colour for placeholders and section headings.</summary>
	public static readonly Color TextMuted         = Rgb(166, 172, 184);

	/// <summary>High-contrast dark text used on bright surfaces.</summary>
	public static readonly Color TextDark          = Rgb(16, 18, 22);

	/// <summary>
	/// Returns high-contrast ink (<see cref="TextDark"/> on bright backgrounds, <see cref="Color.white"/> on dark)
	/// for text or monochrome icons placed over user-chosen colours.
	/// </summary>
	public static Color GetContrastTextColor(Color background) {
		float luminance = 0.2126f * background.r + 0.7152f * background.g + 0.0722f * background.b;
		return luminance > 0.52f ? TextDark : Color.white;
	}

	/// <summary>Semantic status text colour for positive / nominal states.</summary>
	public static readonly Color TextSuccess       = Rgb(115, 224, 140);

	/// <summary>Semantic status text colour for caution / warning states.</summary>
	public static readonly Color TextWarning       = Rgb(242, 166, 64);

	/// <summary>Semantic status text colour for error / danger states.</summary>
	public static readonly Color TextDanger        = Rgb(242, 89, 77);

	/// <summary>Dim slate-grey tint for visible Markdown punctuation in live inputs.</summary>
	public static readonly Color MarkdownSyntax    = Rgb(136, 146, 166);

	/// <summary>Inactive tab fill colour.</summary>
	public static readonly Color TabNormal         = Rgb(28, 30, 35, 0.92f);

	/// <summary>Hovered inactive tab fill colour.</summary>
	public static readonly Color TabHover          = Rgb(84, 87, 98, 0.98f);

	/// <summary>Pressed inactive tab fill colour.</summary>
	public static readonly Color TabPressed        = AccentOrange;

	/// <summary>Modal panel gradient top-left colour.</summary>
	public static readonly Color PanelTopLeft      = Rgb(56, 56, 66, 0.99f);

	/// <summary>Modal panel gradient bottom-right colour.</summary>
	public static readonly Color PanelBottomRight  = Rgb(35, 35, 42, 0.99f);

	/// <summary>Modal panel 1 px outer rim colour.</summary>
	public static readonly Color PanelRim          = Rgb(90, 90, 105, 0.85f);

	/// <summary>Raised button and tile gradient top-left colour.</summary>
	public static readonly Color ButtonTopLeft     = Rgb(62, 62, 73, 0.99f);

	/// <summary>Raised button and tile gradient bottom-right colour.</summary>
	public static readonly Color ButtonBottomRight = Rgb(34, 34, 40, 0.99f);

	/// <summary>Raised button 1 px outer rim colour.</summary>
	public static readonly Color ButtonRim         = Rgb(94, 94, 110, 0.90f);

	/// <summary>Primary orange button gradient top-left colour.</summary>
	public static readonly Color PrimaryButtonTopLeft      = Rgb(255, 110, 26, 0.99f);

	/// <summary>Primary orange button gradient bottom-right colour.</summary>
	public static readonly Color PrimaryButtonBottomRight  = Rgb(240, 82, 8, 0.99f);

	/// <summary>Primary orange button 1 px outer rim colour.</summary>
	public static readonly Color PrimaryButtonRim          = Rgb(255, 182, 138, 0.92f);

	/// <summary>Recessed well gradient top-left colour.</summary>
	public static readonly Color RecessedTopLeft     = Rgb(38, 38, 45, 0.99f);

	/// <summary>Recessed well gradient bottom-right colour.</summary>
	public static readonly Color RecessedBottomRight = Rgb(33, 33, 39, 0.99f);

	/// <summary>Recessed well top/left rim colour.</summary>
	public static readonly Color RecessedTopRim      = Rgb(74, 74, 86, 0.92f);

	/// <summary>Recessed well bottom/right rim colour.</summary>
	public static readonly Color RecessedBottomRim   = Rgb(88, 88, 102, 0.92f);

	/// <summary>Floating dropdown list background colour.</summary>
	public static readonly Color DropdownPopupFill = Rgb(23, 23, 28, 0.99f);

	/// <summary>Floating dropdown list 1 px border colour.</summary>
	public static readonly Color DropdownPopupRim  = Rgb(88, 88, 102, 0.90f);

	/// <summary>Hovered dropdown option background colour.</summary>
	public static readonly Color DropdownItemHover = Rgb(76, 80, 96, 0.96f);

	/// <summary>Picture tile 1 px border colour.</summary>
	public static readonly Color TileRim               = Rgb(94, 94, 110, 0.85f);

	/// <summary>Unselected colour swatch outer border colour.</summary>
	public static readonly Color SwatchBorder          = Rgb(56, 64, 77);

	/// <summary>Sunken scrollbar track colour.</summary>
	public static readonly Color ScrollbarTrack        = Rgb(18, 19, 23, 0.90f);

	/// <summary>Scrollbar thumb gradient top colour.</summary>
	public static readonly Color ScrollbarHandleTop    = Rgb(82, 87, 99, 0.98f);

	/// <summary>Scrollbar thumb gradient bottom colour.</summary>
	public static readonly Color ScrollbarHandleBottom = Rgb(56, 60, 70, 0.98f);

	/// <summary>Scrollbar thumb 1 px border colour.</summary>
	public static readonly Color ScrollbarHandleRim    = Rgb(125, 131, 148, 0.70f);

	/// <summary>Slider track background colour.</summary>
	public static readonly Color SliderTrack           = Rgb(20, 21, 26, 0.96f);

	/// <summary>Slider handle 1 px border colour.</summary>
	public static readonly Color SliderHandleRim       = Rgb(18, 20, 25, 0.92f);

	/// <summary>Slider numeric readout pill fill colour.</summary>
	public static readonly Color SliderValueFill       = Rgb(26, 27, 33, 0.98f);

	/// <summary>Tint multipliers for raised buttons and dropdown triggers.</summary>
	public static readonly ColorBlock RaisedControlColors = CreateColorBlock(
		normal: new(0.95f, 0.96f, 1.00f, 1f),
		highlighted: new(1.18f, 1.20f, 1.25f, 1f),
		pressed: new(0.80f, 0.82f, 0.86f, 1f),
		disabled: new(0.65f, 0.65f, 0.68f, 0.50f),
		fadeDuration: 0.04f
	);

	/// <summary>State colours for checkbox boxes.</summary>
	public static readonly ColorBlock CheckboxColors = CreateColorBlock(
		normal: Rgb(22, 23, 28, 0.98f),
		highlighted: Rgb(76, 80, 92, 1.00f),
		pressed: AccentOrange,
		disabled: Rgb(22, 23, 28, 0.40f),
		fadeDuration: 0.04f
	);

	/// <summary>State tints for vertical scrollbar thumbs.</summary>
	public static readonly ColorBlock ScrollbarHandleColors = CreateColorBlock(
		normal: new(0.78f, 0.80f, 0.85f, 1f),
		highlighted: Color.white,
		pressed: Color.white,
		disabled: new(0.55f, 0.55f, 0.60f, 0.35f),
		fadeDuration: 0.04f
	);

	/// <summary>State tints for slider thumbs.</summary>
	public static readonly ColorBlock SliderHandleColors = CreateColorBlock(
		normal: new(0.96f, 0.97f, 0.99f, 1f),
		highlighted: Color.white,
		pressed: AccentOrange,
		disabled: new(0.60f, 0.62f, 0.66f, 0.45f),
		fadeDuration: 0.04f
	);

	/// <summary>State tints for cover-fill picture tiles.</summary>
	public static readonly ColorBlock PictureTileColors = CreateColorBlock(
		normal: new(0.96f, 0.96f, 0.98f, 1f),
		highlighted: new(1.12f, 1.12f, 1.15f, 1f),
		pressed: new(0.84f, 0.84f, 0.88f, 1f),
		disabled: new(0.65f, 0.65f, 0.68f, 0.50f),
		fadeDuration: 0.04f,
		selected: Color.white
	);

	/// <summary>
	/// Returns state colours for a tab button in its active or inactive state.
	/// </summary>
	public static ColorBlock TabColors(bool active) {
		Color baseColor = active ? AccentOrange : TabNormal;
		return CreateColorBlock(
			normal: baseColor,
			highlighted: active ? AccentOrangeHover : TabHover,
			pressed: active ? AccentOrange : TabPressed,
			disabled: baseColor,
			fadeDuration: 0.04f
		);
	}

	/// <summary>
	/// Returns state tints for an icon tile in its selected or unselected state.
	/// </summary>
	public static ColorBlock TileColors(bool selected) {
		Color normal = selected ? new(0.98f, 1.00f, 1.04f, 1f) : new(0.88f, 0.90f, 0.94f, 1f);
		return CreateColorBlock(
			normal: normal,
			highlighted: new(1.16f, 1.18f, 1.24f, 1f),
			pressed: new(0.76f, 0.78f, 0.84f, 1f),
			disabled: selected ? normal : new(0.65f, 0.65f, 0.68f, 0.50f),
			fadeDuration: 0.04f
		);
	}

	/// <summary>
	/// Builds a <see cref="ColorBlock"/> with a colour multiplier of 1 and an optional selected colour.
	/// </summary>
	public static ColorBlock CreateColorBlock(
		Color normal,
		Color highlighted,
		Color pressed,
		Color disabled,
		float fadeDuration = 0.04f,
		Color? selected = null
	) => new() {
		normalColor = normal,
		highlightedColor = highlighted,
		pressedColor = pressed,
		selectedColor = selected ?? normal,
		disabledColor = disabled,
		colorMultiplier = 1f,
		fadeDuration = fadeDuration
	};
}
