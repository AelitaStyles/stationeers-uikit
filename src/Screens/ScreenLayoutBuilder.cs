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
		Color? iconColor = null,
		int columns = 2
	) {
		if (links == null || links.Count == 0) {
			return;
		}

		Sprite resolvedIcon = icon != null ? icon : ScreenAssets.ChevronRight;
		Color resolvedIconColor = iconColor ?? ScreenTheme.TextMuted;

		ScreenListBuilder.CreateMultiColumnGrid(
			parent,
			links,
			columns: columns,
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

	/// <summary>
	/// Creates a single-row screen header with an ellipsised left-aligned title and a right-aligned status badge.
	/// </summary>
	public static (TextMeshProUGUI title, TextMeshProUGUI badge) CreateBadgedHeader(
		Transform parent,
		string defaultTitle,
		string defaultBadge,
		float height = 28f,
		float titleSize = 16f,
		float badgeSize = 12f,
		Color? badgeColor = null,
		string rowName = "Header"
	) {
		GameObject header = ScreenBuilder.CreateRow(parent, rowName, height: height, spacing: 6f);

		TextMeshProUGUI title = UiPrimitives.CreateLabel(
			header.transform, defaultTitle, titleSize, ScreenTheme.TextPrimary, FontStyles.Bold);
		title.enableWordWrapping = false;
		title.overflowMode = TextOverflowModes.Ellipsis;
		title.raycastTarget = false;
		LayoutElement titleLe = title.gameObject.AddComponent<LayoutElement>();
		titleLe.flexibleWidth = 1f;
		titleLe.preferredHeight = height;

		TextMeshProUGUI badge = UiPrimitives.CreateLabel(
			header.transform, defaultBadge, badgeSize, badgeColor ?? ScreenTheme.TextMuted, FontStyles.Bold);
		badge.alignment = TextAlignmentOptions.MidlineRight;
		badge.enableWordWrapping = false;
		badge.raycastTarget = false;
		LayoutElement badgeLe = badge.gameObject.AddComponent<LayoutElement>();
		badgeLe.preferredHeight = height;

		return (title, badge);
	}

	/// <summary>
	/// Creates a flexible recessed framed well that expands to fill remaining horizontal and vertical space.
	/// </summary>
	public static GameObject CreateWell(
		Transform parent,
		string name,
		bool verticalLayout = false,
		int padding = 14,
		float spacing = 4f
	) {
		GameObject well = verticalLayout
			? UiPrimitives.CreateChild(
				parent, name, typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement))
			: UiPrimitives.CreateChild(
				parent, name, typeof(RectTransform), typeof(Image), typeof(LayoutElement));

		UiPrimitives.ConfigureSlicedImage(
			well.GetComponent<Image>(), ScreenAssets.FramedWell, Color.white, raycastTarget: false);

		if (verticalLayout) {
			UiPrimitives.ConfigureVerticalLayout(
				well.GetComponent<VerticalLayoutGroup>(),
				spacing: spacing,
				padding: new RectOffset(padding, padding, padding, padding),
				alignment: TextAnchor.MiddleCenter
			);
		}

		LayoutElement wellLe = well.GetComponent<LayoutElement>();
		wellLe.flexibleWidth = 1f;
		wellLe.flexibleHeight = 1f;
		return well;
	}

	/// <summary>
	/// Creates a centred, single-line ellipsised footer or caption label.
	/// </summary>
	public static TextMeshProUGUI CreateFooterLabel(
		Transform parent,
		string initialText,
		float fontSize = 13f,
		float height = 22f,
		Color? color = null,
		FontStyles style = FontStyles.Normal
	) {
		TextMeshProUGUI label = UiPrimitives.CreateLabel(
			parent, initialText, fontSize, color ?? ScreenTheme.TextMuted, style);
		label.alignment = TextAlignmentOptions.Center;
		label.enableWordWrapping = false;
		label.overflowMode = TextOverflowModes.Ellipsis;
		label.raycastTarget = false;
		LayoutElement le = label.gameObject.AddComponent<LayoutElement>();
		le.flexibleWidth = 1f;
		le.preferredHeight = height;
		return label;
	}

	/// <summary>
	/// Creates a framed horizontal well locked to <paramref name="height"/> for side-by-side
	/// <see cref="ScreenDisplayBuilder.CreateStatTile"/> readouts.
	/// </summary>
	public static GameObject CreateStatStrip(
		Transform parent,
		string name,
		float height = 68f,
		float spacing = 8f,
		int paddingX = 14,
		int paddingY = 8
	) {
		GameObject strip = UiPrimitives.CreateChild(
			parent, name, typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
		UiPrimitives.ConfigureSlicedImage(strip.GetComponent<Image>(), ScreenAssets.FramedWell, Color.white, raycastTarget: false);
		UiPrimitives.ConfigureHorizontalLayout(
			strip.GetComponent<HorizontalLayoutGroup>(), spacing: spacing, padding: new RectOffset(paddingX, paddingX, paddingY, paddingY));
		UiPrimitives.SetFixedHeight(strip.GetComponent<LayoutElement>(), height, flexibleWidth: 1f);
		return strip;
	}

	/// <summary>
	/// Creates a flexible two-panel framed split layout (left list pane + right detail pane)
	/// for wide Console and Computer terminal screens.
	/// </summary>
	public static (RectTransform Left, RectTransform Right) CreateSplitPane(
		Transform parent,
		string name = "SplitBody",
		float leftWeight = 0.35f,
		float leftMinWidth = 160f,
		float leftPreferredWidth = 200f,
		float rightMinWidth = 260f,
		float rightPreferredWidth = 380f,
		int panePadding = 8,
		float paneSpacing = 6f,
		float gap = 8f
	) {
		GameObject splitRow = ScreenBuilder.CreateRow(parent, name, height: -1f, spacing: gap);
		LayoutElement splitLe = splitRow.GetComponent<LayoutElement>();
		splitLe.flexibleHeight = 1f;
		splitLe.flexibleWidth = 1f;

		float clampedLeft = Mathf.Clamp(leftWeight, 0.15f, 0.85f);

		RectTransform leftPanel = ScreenBuilder.CreateFramedPanel(
			splitRow.transform, "LeftPane", padding: panePadding, spacing: paneSpacing);
		LayoutElement leftLe = leftPanel.gameObject.AddComponent<LayoutElement>();
		leftLe.minWidth = leftMinWidth;
		leftLe.preferredWidth = leftPreferredWidth;
		leftLe.flexibleWidth = clampedLeft;
		leftLe.flexibleHeight = 1f;

		RectTransform rightPanel = ScreenBuilder.CreateFramedPanel(
			splitRow.transform, "RightPane", padding: panePadding, spacing: paneSpacing);
		LayoutElement rightLe = rightPanel.gameObject.AddComponent<LayoutElement>();
		rightLe.minWidth = rightMinWidth;
		rightLe.preferredWidth = rightPreferredWidth;
		rightLe.flexibleWidth = 1f - clampedLeft;
		rightLe.flexibleHeight = 1f;

		return (leftPanel, rightPanel);
	}

	/// <summary>
	/// Creates a flexible horizontal container used to arrange two-column layouts on wide (2x1) screens.
	/// </summary>
	public static GameObject CreateWideRow(Transform parent, string name, float spacing = 10f) {
		GameObject row = UiPrimitives.CreateChild(
			parent, name, typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
		UiPrimitives.ConfigureHorizontalLayout(row.GetComponent<HorizontalLayoutGroup>(), spacing: spacing);
		LayoutElement le = row.GetComponent<LayoutElement>();
		le.flexibleWidth = 1f;
		le.flexibleHeight = 1f;
		row.SetActive(false);
		return row;
	}

	/// <summary>
	/// Creates a flexible vertical column inside a multi-column layout container.
	/// </summary>
	public static GameObject CreateFlexColumn(Transform parent, string name, float flexibleWidth = 1f, float spacing = 8f) {
		GameObject column = UiPrimitives.CreateChild(
			parent, name, typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
		UiPrimitives.ConfigureVerticalLayout(column.GetComponent<VerticalLayoutGroup>(), spacing: spacing);
		LayoutElement le = column.GetComponent<LayoutElement>();
		le.flexibleWidth = flexibleWidth;
		le.flexibleHeight = 1f;
		return column;
	}

	/// <summary>
	/// Clears fixed height constraints on <paramref name="layoutElement"/> so it expands flexibly in both axes.
	/// </summary>
	public static void SetFlexibleLayout(LayoutElement layoutElement, float flexibleWidth = 1f, float flexibleHeight = 1f) {
		if (layoutElement == null) {
			return;
		}
		layoutElement.minHeight = 0f;
		layoutElement.preferredHeight = -1f;
		layoutElement.flexibleWidth = flexibleWidth;
		layoutElement.flexibleHeight = flexibleHeight;
	}

	/// <summary>
	/// Moves each non-null child under <paramref name="parent"/> and sets contiguous sibling indices starting at
	/// <paramref name="startSiblingIndex"/>.
	/// </summary>
	public static void ReparentInOrder(Transform parent, int startSiblingIndex, params Transform[] children) {
		if (parent == null || children == null) {
			return;
		}
		int siblingIndex = startSiblingIndex;
		for (int i = 0; i < children.Length; i++) {
			Transform child = children[i];
			if (child == null) {
				continue;
			}
			child.SetParent(parent, worldPositionStays: false);
			child.SetSiblingIndex(siblingIndex++);
		}
	}
}
