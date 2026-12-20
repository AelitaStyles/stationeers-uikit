// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Stationeers.UiKit;

/// <summary>
/// Builds sunken vertical scroll lists with page-proportional <c>▲</c> / <c>▼</c> crosshair step buttons
/// and selectable high-contrast list rows for in-game screens.
/// </summary>
public static class ScreenListBuilder {
	/// <summary>
	/// Creates a scroll list with a flat scrollbar and optional right-hand <c>▲</c> / <c>▼</c>
	/// step buttons for 3D crosshair scrolling.
	/// Pass <paramref name="showFrame"/> = <c>false</c> for a frameless reading pane,
	/// <paramref name="autoHideStepButtons"/> = <c>true</c> to hide step buttons when content fits, or
	/// <paramref name="showStepButtons"/> = <c>false</c> on workstation screens that use mouse-wheel and scrollbar scrolling.
	/// </summary>
	public static (ScrollRect scroll, RectTransform content, Button stepUpButton, Button stepDownButton) Create(
		Transform parent,
		float height = -1f,
		bool showFrame = true,
		bool autoHideStepButtons = false,
		bool showStepButtons = true,
		float itemSpacing = 4f
	) => ScreenListScrollHelpers.Create(parent, height, showFrame, autoHideStepButtons, showStepButtons, itemSpacing);

	/// <summary>
	/// Populates <paramref name="listContent"/> with items paired into two equal-width columns per row,
	/// adding a trailing flexible spacer on odd item counts so the final cell stays half-width.
	/// </summary>
	public static void PopulateTwoColumn<T>(
		Transform listContent,
		IReadOnlyList<T> items,
		Action<Transform, T> populateItem,
		List<GameObject> createdRows = null,
		float rowHeight = 32f,
		float spacing = 6f,
		string rowPrefix = "PairRow"
	) => ScreenListGridHelpers.PopulateTwoColumn(listContent, items, populateItem, createdRows, rowHeight, spacing, rowPrefix);

	/// <summary>
	/// Creates a selectable high-contrast row inside a <see cref="Create"/> list content container.
	/// </summary>
	public static Button CreateItem(
		Transform listContent,
		string text,
		Action onClick,
		bool selected = false,
		float height = 32f
	) => ScreenListItemHelpers.CreateItemCore(listContent, text, onClick, selected, height, reserveIconSlot: false, out _);

	/// <summary>
	/// Creates a selectable high-contrast row with a left-aligned <see cref="Texture"/> icon thumbnail
	/// (for example a <see cref="Texture2D"/> icon). When <paramref name="icon"/> is <c>null</c>,
	/// the icon column is still reserved so text stays aligned with sibling icon rows.
	/// </summary>
	public static Button CreateItem(
		Transform listContent,
		string text,
		Texture icon,
		Action onClick,
		bool selected = false,
		float height = 32f,
		Color? iconColor = null
	) => ScreenListItemHelpers.CreateTextureItem(listContent, text, icon, onClick, selected, height, iconColor);

	/// <summary>
	/// Creates a selectable high-contrast row with a left-aligned <see cref="Sprite"/> icon thumbnail
	/// (for example a vanilla <c>Thing.Thumbnail</c> sprite). When <paramref name="icon"/> is <c>null</c>,
	/// the icon column is still reserved so text stays aligned with sibling icon rows.
	/// </summary>
	public static Button CreateItem(
		Transform listContent,
		string text,
		Sprite icon,
		Action onClick,
		bool selected = false,
		float height = 32f,
		Color? iconColor = null
	) => ScreenListItemHelpers.CreateSpriteItem(listContent, text, icon, onClick, selected, height, iconColor);

	/// <summary>
	/// Updates a list item row's selection state (dark slate when unselected, light off-white with dark text when selected).
	/// </summary>
	public static void SetItemSelected(Button item, bool selected) {
		if (item == null) return;
		item.colors = selected
			? ScreenTheme.InteractiveColors(ScreenVariant.Light)
			: ScreenTheme.RowColors;
		TextMeshProUGUI label = item.GetComponentInChildren<TextMeshProUGUI>();
		if (label != null) {
			label.color = selected ? ScreenTheme.TextDark : ScreenTheme.TextPrimary;
		}
	}

	/// <summary>
	/// Updates the <see cref="Sprite"/> icon on a list item row created with the <see cref="Sprite"/> overload of <see cref="CreateItem"/>.
	/// </summary>
	public static void SetItemIcon(Button item, Sprite icon) {
		ScreenButtonBuilder.SetIcon(item, icon);
	}

	/// <summary>
	/// Attaches a right-aligned uppercase tag label (such as a status or category badge) to a list item
	/// created by <see cref="CreateItem(Transform, string, Action, bool, float)"/> and trims the primary
	/// label's right edge so the two never overlap.
	/// </summary>
	public static TextMeshProUGUI AttachRightTag(
		Button item,
		string tagText,
		bool selected,
		float tagWidth = 76f,
		Color? color = null
	) {
		if (item == null || string.IsNullOrEmpty(tagText)) {
			return null;
		}
		TextMeshProUGUI primary = item.GetComponentInChildren<TextMeshProUGUI>();
		if (primary != null) {
			primary.rectTransform.offsetMax = new Vector2(-(tagWidth + 2f), primary.rectTransform.offsetMax.y);
		}
		TextMeshProUGUI tag = UiPrimitives.CreateLabel(
			item.transform,
			tagText,
			11f,
			color ?? (selected ? ScreenTheme.TextDark : ScreenTheme.TextMuted),
			FontStyles.Bold
		);
		tag.alignment = TextAlignmentOptions.MidlineRight;
		tag.enableWordWrapping = false;
		tag.raycastTarget = false;
		RectTransform rt = tag.rectTransform;
		rt.anchorMin = new Vector2(1f, 0f);
		rt.anchorMax = new Vector2(1f, 1f);
		rt.offsetMin = new Vector2(-tagWidth, 2f);
		rt.offsetMax = new Vector2(-8f, -2f);
		return tag;
	}

	/// <summary>
	/// Lays out <paramref name="items"/> in balanced 2-column rows, adding a trailing spacer when the last row has a single item.
	/// When <paramref name="isWide"/> is provided, compact items are paired in 2 columns up top and any wide items
	/// are rendered cleanly as full-width single-column rows underneath.
	/// </summary>
	public static void CreateTwoColumnGrid<T>(
		Transform parent,
		IReadOnlyList<T> items,
		string rowPrefix,
		float rowHeight,
		float spacing,
		Action<Transform, T> renderCell,
		int maxItems = int.MaxValue,
		Predicate<T> isWide = null
	) => CreateMultiColumnGrid(parent, items, columns: 2, rowPrefix, rowHeight, spacing, renderCell, maxItems, isWide);

	/// <summary>
	/// Lays out <paramref name="items"/> in balanced <paramref name="columns"/>-wide rows, padding incomplete trailing rows
	/// with flexible spacers so every cell maintains equal column width. When <paramref name="isWide"/> is provided,
	/// wide items are placed underneath as full-width single-column rows.
	/// </summary>
	public static void CreateMultiColumnGrid<T>(
		Transform parent,
		IReadOnlyList<T> items,
		int columns,
		string rowPrefix,
		float rowHeight,
		float spacing,
		Action<Transform, T> renderCell,
		int maxItems = int.MaxValue,
		Predicate<T> isWide = null
	) => ScreenListGridHelpers.CreateMultiColumnGrid(
		parent, items, columns, rowPrefix, rowHeight, spacing, renderCell, maxItems, isWide);

	/// <summary>
	/// Creates a flexible-width clickable card suitable for a 2-column grid row.
	/// </summary>
	public static Button CreateGridCard(
		Transform rowParent,
		string title,
		Sprite icon,
		Action onClick,
		float height = 30f,
		float fontSize = 13f,
		Color? iconColor = null
	) {
		Button btn = icon != null
			? CreateItem(rowParent, title, icon, onClick, height: height, iconColor: iconColor)
			: CreateItem(rowParent, title, onClick, height: height);

		btn.interactable = onClick != null;
		TextMeshProUGUI lbl = btn.GetComponentInChildren<TextMeshProUGUI>();
		if (lbl != null) {
			lbl.fontSize = fontSize;
		}
		LayoutElement le = btn.GetComponent<LayoutElement>();
		if (le != null) {
			le.minWidth = 0f;
			le.preferredWidth = 0f;
			le.flexibleWidth = 1f;
		}
		return btn;
	}

	/// <summary>
	/// Adds an invisible flexible spacer cell to balance an odd-length 2-column row.
	/// </summary>
	public static void CreateGridSpacer(Transform rowParent) {
		GameObject spacer = UiPrimitives.AddFlexSpacer(rowParent);
		LayoutElement le = spacer.GetComponent<LayoutElement>();
		le.minWidth = 0f;
		le.preferredWidth = 0f;
	}

	/// <summary>
	/// Scrolls <paramref name="scroll"/> vertically so the top edge of <paramref name="target"/>
	/// (including children nested inside sub-containers) sits flush with the top of the viewport.
	/// </summary>
	public static void ScrollToChild(ScrollRect scroll, RectTransform target) =>
		ScreenListGridHelpers.ScrollToChild(scroll, target);

	/// <summary>
	/// Creates a flat right-anchored vertical scrollbar styled for in-game screens.
	/// </summary>
	internal static Scrollbar CreateFlatScrollbar(Transform parent, float width, float inset) =>
		ScreenListScrollHelpers.CreateFlatScrollbar(parent, width, inset);
}

internal static class ScreenListItemHelpers {
	internal static Button CreateTextureItem(
		Transform listContent,
		string text,
		Texture icon,
		Action onClick,
		bool selected,
		float height,
		Color? iconColor
	) {
		Button button = CreateItemCore(listContent, text, onClick, selected, height, reserveIconSlot: true, out float iconBox);
		if (icon != null) {
			float aspect = icon.height > 0 ? (float)icon.width / icon.height : 1f;
			Vector2 fitted = FitIconSize(iconBox, aspect);
			GameObject iconGo = UiPrimitives.CreateChild(button.transform, "Icon", typeof(RectTransform), typeof(RawImage));
			ConfigureIconRect(iconGo.GetComponent<RectTransform>(), iconBox, fitted);

			RawImage rawImage = iconGo.GetComponent<RawImage>();
			rawImage.texture = icon;
			rawImage.color = iconColor ?? ScreenTheme.TextPrimary;
			rawImage.raycastTarget = false;
		}
		return button;
	}

	internal static Button CreateSpriteItem(
		Transform listContent,
		string text,
		Sprite icon,
		Action onClick,
		bool selected,
		float height,
		Color? iconColor
	) {
		Button button = CreateItemCore(listContent, text, onClick, selected, height, reserveIconSlot: true, out float iconBox);
		GameObject iconGo = UiPrimitives.CreateChild(button.transform, "Icon", typeof(RectTransform), typeof(Image));
		ConfigureIconRect(iconGo.GetComponent<RectTransform>(), iconBox, new Vector2(iconBox, iconBox));

		Image image = iconGo.GetComponent<Image>();
		image.sprite = icon;
		image.preserveAspect = true;
		image.color = iconColor ?? ScreenTheme.TextPrimary;
		image.raycastTarget = false;
		image.enabled = icon != null;
		return button;
	}

	internal static Button CreateItemCore(
		Transform listContent,
		string text,
		Action onClick,
		bool selected,
		float height,
		bool reserveIconSlot,
		out float iconBox
	) {
		GameObject row = UiPrimitives.CreateChild(
			listContent, $"Item_{text}", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));

		Image background = UiPrimitives.ConfigureSlicedImage(
			row.GetComponent<Image>(), ScreenAssets.FlatFill, Color.white);

		Button button = UiPrimitives.ConfigureButton(
			row.GetComponent<Button>(),
			background,
			selected ? ScreenTheme.InteractiveColors(ScreenVariant.Light) : ScreenTheme.RowColors,
			onClick
		);
		ScreenAudio.Attach(row);

		UiPrimitives.SetFixedHeight(row.GetComponent<LayoutElement>(), height, flexibleWidth: 1f);

		iconBox = Mathf.Max(14f, height - 8f);
		float leftPad = reserveIconSlot ? 8f + iconBox + 8f : 10f;

		TextMeshProUGUI label = UiPrimitives.CreateLabel(
			row.transform,
			text,
			fontSize: 15f,
			color: selected ? ScreenTheme.TextDark : ScreenTheme.TextPrimary,
			style: FontStyles.Bold
		);
		label.enableWordWrapping = false;
		label.overflowMode = TextOverflowModes.Ellipsis;
		label.raycastTarget = false;
		UiPrimitives.StretchFull(label.rectTransform, new Vector2(leftPad, 2f), new Vector2(-10f, -2f));

		return button;
	}

	private static Vector2 FitIconSize(float boxSize, float aspect) {
		if (aspect <= 0.001f || float.IsNaN(aspect) || float.IsInfinity(aspect)) {
			return new Vector2(boxSize, boxSize);
		}
		return aspect >= 1f
			? new Vector2(boxSize, boxSize / aspect)
			: new Vector2(boxSize * aspect, boxSize);
	}

	private static void ConfigureIconRect(RectTransform rect, float boxSize, Vector2 fittedSize) {
		rect.anchorMin = new Vector2(0f, 0.5f);
		rect.anchorMax = new Vector2(0f, 0.5f);
		rect.pivot = new Vector2(0.5f, 0.5f);
		rect.anchoredPosition = new Vector2(8f + boxSize * 0.5f, 0f);
		rect.sizeDelta = fittedSize;
	}
}
