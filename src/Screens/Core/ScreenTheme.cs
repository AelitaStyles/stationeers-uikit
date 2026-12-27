// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using UnityEngine;
using UnityEngine.UI;

namespace Stationeers.UiKit;

/// <summary>
/// Backdrop presets for in-game <see cref="Assets.Scripts.Objects.Electrical.Computer"/>,
/// <see cref="Assets.Scripts.Objects.Electrical.Console"/>, and
/// <see cref="Assets.Scripts.Objects.Electrical.Laptop"/> screens.
/// </summary>
public enum ScreenStyle {
	/// <summary>Matte dark charcoal backdrop matching Comms Terminal.</summary>
	Terminal,

	/// <summary>Transparent backdrop that lets the host Wall Console's lit glass show through.</summary>
	Console
}

/// <summary>
/// Colour styles for console action pads, terminal buttons, status badges, and gauges.
/// </summary>
public enum ScreenVariant {
	/// <summary>Muted dark-slate fill.</summary>
	Neutral,

	/// <summary>Stationeers Orange accent fill for primary call-to-action buttons.</summary>
	Accent,

	/// <summary>Bright off-white fill with dark text for high-visibility console buttons.</summary>
	Light,

	/// <summary>Stationeers steel-blue fill for info or active-link states.</summary>
	Info,

	/// <summary>Green fill for powered, ready, or linked states.</summary>
	Success,

	/// <summary>Amber fill for caution or cycling states.</summary>
	Warning,

	/// <summary>Red fill for error, locked, or alert states.</summary>
	Danger
}

/// <summary>
/// Flat, high-contrast colour palette and shared <see cref="ColorBlock"/> presets
/// for in-game Computer, Console, and Laptop screens.
/// </summary>
public static class ScreenTheme {
	/// <summary>Matte dark charcoal backdrop for Computer terminal screens.</summary>
	public static readonly Color TerminalBackdrop = UiTheme.Rgb(26, 26, 28);

	/// <summary>Transparent backdrop for live Wall Console displays so the host Console's real glass shows through.</summary>
	public static readonly Color ConsoleBackdrop  = Color.clear;

	/// <summary>Subtle backlit neutral charcoal surface for active LCD-style Console displays.</summary>
	public static readonly Color LcdBlack         = UiTheme.Rgb(16, 16, 17);

	/// <summary>Dark ink colour for backlit monochrome green LCD displays (Labeller, Analysers).</summary>
	public static readonly Color LcdInk           = UiTheme.Rgb(6, 14, 5);

	/// <summary>Opaque secondary ink colour for backlit monochrome green LCD captions and dividers (avoids HDR backlight bleed).</summary>
	public static readonly Color LcdInkMuted      = UiTheme.Rgb(24, 62, 16);

	/// <summary>Faint ghost-segment / bar-track ink colour for backlit monochrome green LCDs.</summary>
	public static readonly Color LcdInkTrack      = new(0.05f, 0.14f, 0.04f, 0.32f);

	/// <summary>Bright lit green LCD colour for inverted monochrome selection glyphs.</summary>
	public static readonly Color LcdBacklightGreen = UiTheme.Rgb(155, 255, 115);

	/// <summary>Comms-style framed panel fill colour.</summary>
	public static readonly Color PanelFill        = UiTheme.Rgb(62, 64, 68);

	/// <summary>Crisp 2 px steel-grey border used on framed terminal panels and dividers.</summary>
	public static readonly Color PanelBorder      = UiTheme.Rgb(158, 162, 168);

	/// <summary>Sunken list, gauge track, and prompt field background colour.</summary>
	public static readonly Color WellFill          = UiTheme.Rgb(38, 39, 41);

	/// <summary>Floating dropdown popup background colour on WorldSpace screens.</summary>
	public static readonly Color DropdownPopupFill = UiTheme.Rgb(24, 24, 26);

	/// <summary>Gauge track colour, darker than <see cref="WellFill"/> so an empty gauge is visible inside a well.</summary>
	public static readonly Color GaugeTrack = UiTheme.Rgb(18, 19, 22);

	/// <summary>Flat vertical scrollbar track colour.</summary>
	public static readonly Color ScrollbarTrack    = UiTheme.Rgb(24, 25, 28);

	/// <summary>Unselected list row background colour.</summary>
	public static readonly Color RowFill          = UiTheme.Rgb(54, 56, 62);

	/// <summary>Hovered list row background colour.</summary>
	public static readonly Color RowHoverFill     = UiTheme.Rgb(76, 80, 88);

	/// <summary>Active block-tab fill colour matching Comms Terminal.</summary>
	public static readonly Color TabActiveFill    = UiTheme.Rgb(158, 162, 168);

	/// <summary>Hovered inactive tab fill colour.</summary>
	public static readonly Color TabHoverFill     = UiTheme.Rgb(52, 54, 60);

	/// <summary>Primary bright foreground text colour.</summary>
	public static readonly Color TextPrimary      = UiTheme.Rgb(242, 244, 247);

	/// <summary>Muted secondary text colour for console titles, timestamps, and field labels.</summary>
	public static readonly Color TextMuted        = UiTheme.Rgb(148, 152, 160);

	/// <summary>High-contrast dark text used on bright light, steel, and amber surfaces.</summary>
	public static readonly Color TextDark         = UiTheme.Rgb(16, 18, 22);

	/// <summary>Muted slate fill for <see cref="ScreenVariant.Neutral"/>.</summary>
	public static readonly Color VariantNeutral   = UiTheme.Rgb(78, 81, 88);

	/// <summary>Stationeers Orange fill for <see cref="ScreenVariant.Accent"/>.</summary>
	public static readonly Color VariantAccent    = UiTheme.AccentOrange;

	/// <summary>High-visibility off-white fill for <see cref="ScreenVariant.Light"/>.</summary>
	public static readonly Color VariantLight     = UiTheme.Rgb(238, 240, 244);

	/// <summary>Stationeers steel-blue fill for <see cref="ScreenVariant.Info"/>.</summary>
	public static readonly Color VariantInfo      = UiTheme.Rgb(16, 82, 142);

	/// <summary>Industrial green fill for <see cref="ScreenVariant.Success"/>.</summary>
	public static readonly Color VariantSuccess   = UiTheme.Rgb(26, 152, 36);

	/// <summary>Industrial amber fill for <see cref="ScreenVariant.Warning"/>.</summary>
	public static readonly Color VariantWarning   = UiTheme.Rgb(226, 154, 20);

	/// <summary>Alert crimson fill for <see cref="ScreenVariant.Danger"/>.</summary>
	public static readonly Color VariantDanger    = UiTheme.Rgb(204, 38, 38);

	/// <summary>Unselected colour swatch outer border colour on WorldSpace screens.</summary>
	public static readonly Color SwatchBorder     = UiTheme.Rgb(38, 43, 54);

	/// <summary>State colours for unselected list rows and terminal toggle rows.</summary>
	public static readonly ColorBlock RowColors = UiTheme.CreateColorBlock(
		normal: RowFill,
		highlighted: RowHoverFill,
		pressed: PanelBorder,
		disabled: UiTheme.WithAlpha(RowFill, 0.40f)
	);

	/// <summary>Tint multipliers for framed sunken controls (dropdown triggers and input prompts).</summary>
	public static readonly ColorBlock WellControlColors = UiTheme.CreateColorBlock(
		normal: Color.white,
		highlighted: new(1.22f, 1.22f, 1.28f, 1f),
		pressed: new(0.85f, 0.85f, 0.90f, 1f),
		disabled: new(1f, 1f, 1f, 0.40f)
	);

	/// <summary>State colours for flat vertical scrollbar thumbs on in-game screens.</summary>
	public static readonly ColorBlock ScrollbarHandleColors = UiTheme.CreateColorBlock(
		normal: PanelBorder,
		highlighted: Color.white,
		pressed: UiTheme.AccentOrange,
		disabled: UiTheme.WithAlpha(PanelBorder, 0.35f)
	);

	/// <summary>
	/// Returns the screen backdrop colour for the given <paramref name="style"/>.
	/// </summary>
	public static Color GetBackdrop(ScreenStyle style) => style switch {
		ScreenStyle.Console => ConsoleBackdrop,
		_                   => TerminalBackdrop
	};

	/// <summary>
	/// Returns high-contrast ink (<see cref="TextDark"/> on bright backgrounds, <see cref="Color.white"/> on dark)
	/// for text or monochrome icons placed over user-chosen colours.
	/// </summary>
	public static Color GetContrastTextColor(Color background) {
		float luminance = 0.2126f * background.r + 0.7152f * background.g + 0.0722f * background.b;
		return luminance > 0.52f ? TextDark : Color.white;
	}

	/// <summary>
	/// Returns the matched background fill and foreground text colours for <paramref name="variant"/>.
	/// </summary>
	public static (Color fill, Color text) GetVariantColors(ScreenVariant variant) => variant switch {
		ScreenVariant.Accent  => (VariantAccent, TextPrimary),
		ScreenVariant.Light   => (VariantLight, TextDark),
		ScreenVariant.Info    => (VariantInfo, TextPrimary),
		ScreenVariant.Success => (VariantSuccess, TextPrimary),
		ScreenVariant.Warning => (VariantWarning, TextDark),
		ScreenVariant.Danger  => (VariantDanger, TextPrimary),
		_                     => (VariantNeutral, TextPrimary)
	};

	/// <summary>
	/// Returns state colours for a Comms-style tab in its active or inactive state.
	/// </summary>
	public static ColorBlock TabColors(bool active) => active
		? UiTheme.CreateColorBlock(
			normal: TabActiveFill,
			highlighted: Color.white,
			pressed: TabActiveFill,
			disabled: UiTheme.WithAlpha(TabActiveFill, 0.40f))
		: UiTheme.CreateColorBlock(
			normal: Color.clear,
			highlighted: TabHoverFill,
			pressed: TabActiveFill,
			disabled: Color.clear);

	/// <summary>
	/// Builds a snappy flat <see cref="ColorBlock"/> for interactive pads and buttons of the given <paramref name="variant"/>.
	/// </summary>
	public static ColorBlock InteractiveColors(ScreenVariant variant) {
		Color normal = GetVariantColors(variant).fill;
		Color highlighted = variant == ScreenVariant.Light
			? Color.white
			: Color.Lerp(normal, Color.white, 0.22f);
		Color pressed = Color.Lerp(normal, Color.black, 0.20f);
		Color disabled = UiTheme.WithAlpha(normal, 0.40f);

		return UiTheme.CreateColorBlock(
			normal: normal,
			highlighted: highlighted,
			pressed: pressed,
			disabled: disabled
		);
	}
}
