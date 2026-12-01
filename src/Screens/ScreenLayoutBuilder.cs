// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Stationeers.UiKit;

/// <summary>
/// Shared WorldSpace screen layout and composite widget helpers for in-game consoles, computers, and tablets.
/// </summary>
public static class ScreenLayoutBuilder {
	private static readonly Regex MultiNewlineRegex = new(@"\r?\n(\s*\r?\n)+", RegexOptions.Compiled);

	/// <summary>
	/// Creates a rounded, masked screen surface with a vertical layout group.
	/// </summary>
	public static RectTransform CreateMaskedSurface(
		RectTransform viewport,
		Color backgroundColor,
		string name,
		RectOffset padding,
		float spacing
	) {
		var (surface, _) = ScreenBuilder.CreateRoundedSurface(viewport, backgroundColor, name);
		UnityEngine.UI.Mask mask = surface.gameObject.AddComponent<UnityEngine.UI.Mask>();
		mask.showMaskGraphic = true;
		UiPrimitives.ConfigureVerticalLayout(surface.gameObject.AddComponent<VerticalLayoutGroup>(), spacing, padding);
		return surface;
	}

	/// <summary>
	/// Creates a full-stretch vertical view container inside a parent stage.
	/// </summary>
	public static GameObject CreateVerticalView(RectTransform parent, string name, RectOffset padding, float spacing) {
		GameObject view = UiPrimitives.CreateChild(parent, name, typeof(RectTransform), typeof(VerticalLayoutGroup));
		UiPrimitives.StretchFull(view.GetComponent<RectTransform>());
		UiPrimitives.ConfigureVerticalLayout(view.GetComponent<VerticalLayoutGroup>(), spacing, padding);
		return view;
	}

	/// <summary>
	/// Creates a sub-page header row with a "&lt; Back" button and a bold title label.
	/// </summary>
	public static TextMeshProUGUI CreateSubPageHeader(
		Transform parent,
		string title,
		Action onBack,
		string rowName = "SubPageHeader",
		bool ellipsis = false
	) {
		GameObject header = ScreenBuilder.CreateRow(parent, rowName, height: 32f, spacing: 8f);
		ScreenButtonBuilder.Create(header.transform, "< Back", onBack, height: 30f, width: 78f, ScreenVariant.Neutral);
		TextMeshProUGUI label = UiPrimitives.CreateLabel(header.transform, title, 18f, ScreenTheme.TextPrimary, FontStyles.Bold);
		label.alignment = TextAlignmentOptions.MidlineLeft;
		if (ellipsis) {
			label.overflowMode = TextOverflowModes.Ellipsis;
		}
		label.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
		return label;
	}

	/// <summary>
	/// Creates a framed 28x28 clickable colour chip aligned with configuration list row buttons.
	/// </summary>
	public static void CreateFramedColorChip(Transform parent, Color color, bool dimmed, Action onClick) {
		GameObject frame = UiPrimitives.CreateChild(
			parent, "SwatchFrame", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
		UiPrimitives.SetFixedSize(frame.GetComponent<LayoutElement>(), 28f, 28f);
		Image frameImg = UiPrimitives.ConfigureSlicedImage(
			frame.GetComponent<Image>(), ScreenAssets.FlatFill, ScreenTheme.PanelBorder);

		Button btn = frame.GetComponent<Button>();
		btn.navigation = UiPrimitives.NoNavigation;
		btn.targetGraphic = frameImg;
		btn.onClick.AddListener(() => onClick?.Invoke());
		ScreenAudio.Attach(frame);

		Color fillColor = dimmed ? new Color(color.r, color.g, color.b, 0.35f) : color;
		UiPrimitives.CreateStretchedImage(
			frame.transform, "Fill", ScreenAssets.FlatFill, fillColor,
			raycastTarget: false, sliced: true, offsetMin: new Vector2(2f, 2f), offsetMax: new Vector2(-2f, -2f));
	}

	/// <summary>
	/// Creates a list row with an ON/OFF toggle button, a 28x28 colour chip, and a selectable label button.
	/// </summary>
	public static void CreateColoredToggleRow(
		Transform parent,
		string rowName,
		bool isOn,
		Color chipColor,
		string label,
		Action onToggle,
		Action onSelect
	) {
		GameObject row = ScreenBuilder.CreateRow(parent, rowName, height: 30f, spacing: 5f);
		ScreenButtonBuilder.Create(
			row.transform, isOn ? "ON" : "OFF", onToggle,
			height: 28f, width: 46f, isOn ? ScreenVariant.Success : ScreenVariant.Neutral);
		CreateFramedColorChip(row.transform, chipColor, dimmed: !isOn, onSelect);
		ScreenButtonBuilder.Create(row.transform, label, onSelect, height: 28f, width: -1f, ScreenVariant.Neutral);
	}

	/// <summary>
	/// Adds a word-wrapped rich-text block with normalised paragraph breaks, comfortable line/paragraph spacing,
	/// and optional inline TMP <c>&lt;link="Id"&gt;</c> click handling. Returns <c>null</c> if <paramref name="text"/> is blank.
	/// </summary>
	public static TextMeshProUGUI AddRichBlock(
		Transform parent,
		string text,
		Action<string> onLinkClick = null,
		Color? color = null,
		float fontSize = 13f,
		float lineSpacing = 22f,
		float paragraphSpacing = 85f
	) {
		if (string.IsNullOrWhiteSpace(text)) {
			return null;
		}

		// Normalise single and double newlines so TMP paragraphSpacing (in 0.01em units) applies uniformly.
		string normalised = MultiNewlineRegex.Replace(text, "\n").Replace("\r\n", "\n");
		TextMeshProUGUI label = ScreenDisplayBuilder.CreateWrappedText(
			parent, normalised, color ?? ScreenTheme.TextPrimary, fontSize: fontSize);
		label.lineSpacing = lineSpacing;
		label.paragraphSpacing = paragraphSpacing;
		label.margin = new Vector4(0f, 2f, 0f, 2f);

		if (onLinkClick != null && normalised.IndexOf("<link=", StringComparison.OrdinalIgnoreCase) >= 0) {
			ScreenDisplayBuilder.AttachLinkHandler(label, onLinkClick);
		}

		return label;
	}

	/// <summary>
	/// Renders a list of keyed labels as a wrapping 2-column grid of clickable navigation chips.
	/// </summary>
	public static void AddLinkChips(
		Transform parent,
		IReadOnlyList<(string key, string label)> links,
		Action<string> onSelect,
		int maxItems = 12,
		float rowHeight = 26f,
		float spacing = 5f,
		string rowPrefix = "LinkRow",
		Sprite icon = null,
		Color? iconColor = null
	) {
		if (links == null || links.Count == 0) {
			return;
		}

		Sprite resolvedIcon = icon != null ? icon : ScreenAssets.ChevronRight;
		Color resolvedIconColor = iconColor ?? ScreenTheme.TextMuted;

		ScreenListBuilder.CreateTwoColumnGrid(
			parent,
			links,
			rowPrefix,
			rowHeight: rowHeight,
			spacing: spacing,
			(row, link) => {
				string key = link.key;
				Action click = onSelect != null ? () => onSelect(key) : null;
				ScreenListBuilder.CreateGridCard(
					row, link.label, resolvedIcon, click, height: rowHeight, iconColor: resolvedIconColor);
			},
			maxItems: maxItems
		);
	}
}
