// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Stationeers.UiKit;

/// <summary>
/// Internal popup template and option-row builder backing <see cref="DropdownBuilder"/>.
/// </summary>
internal static class DropdownTemplateBuilder {
	private const float ItemHeight = 30f;
	private const int MaxUnscrolledItems = 6;
	private const float ScrolledPopupHeight = 244f;

	internal static (GameObject root, Image background, Image captionIcon, TextMeshProUGUI caption) CreateChrome(
		Transform parent,
		float height,
		bool hasAnyIcon
	) {
		GameObject root = new("Dropdown", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
		root.SetActive(false);
		root.transform.SetParent(parent, false);

		Image background = UiPrimitives.ConfigureSlicedImage(
			root.GetComponent<Image>(), UiAssets.ButtonSurface, Color.white);
		UiPrimitives.SetFixedHeight(root.GetComponent<LayoutElement>(), height, flexibleWidth: 1f);

		Image captionIcon = hasAnyIcon
			? UiPrimitives.CreateAnchoredIcon(root.transform, "CaptionIcon", anchorX: 0f, xOffset: 10f, size: 18f, sprite: null, UiTheme.TextPrimary)
			: null;

		TextMeshProUGUI caption = UiPrimitives.CreateLabel(root.transform, string.Empty, 14f, UiTheme.TextPrimary);
		caption.raycastTarget = false;
		UiPrimitives.StretchFull(
			caption.rectTransform,
			new Vector2(hasAnyIcon ? 36f : 12f, 2f),
			new Vector2(-28f, -2f)
		);

		UiPrimitives.CreateAnchoredIcon(root.transform, "Chevron", anchorX: 1f, xOffset: -10f, size: 10f, UiAssets.ChevronDown, UiTheme.TextPrimary);
		return (root, background, captionIcon, caption);
	}

	internal static (RectTransform template, TextMeshProUGUI itemLabel, Image itemIcon) CreateTemplate(
		Transform parent,
		int optionCount,
		bool hasAnyIcon
	) {
		bool needsScroll = optionCount > MaxUnscrolledItems;
		float popupHeight = needsScroll ? ScrolledPopupHeight : (Mathf.Max(1, optionCount) * ItemHeight + 24f);

		GameObject template = UiPrimitives.CreateChild(parent, "Template", typeof(RectTransform), typeof(ScrollRect));
		RectTransform templateRect = template.GetComponent<RectTransform>();
		templateRect.anchorMin = new Vector2(0f, 0f);
		templateRect.anchorMax = new Vector2(1f, 0f);
		templateRect.pivot = new Vector2(0.5f, 1f);
		templateRect.anchoredPosition = new Vector2(0f, -3f);
		templateRect.sizeDelta = new Vector2(0f, popupHeight);

		UiPrimitives.AddFramedSurface(
			template.transform,
			shadowName: "PopupShadow",
			backgroundName: "PopupBg",
			backgroundSprite: UiAssets.DropdownPopupSurface,
			shadowOffsetMin: new Vector2(-12f, -16f),
			shadowOffsetMax: new Vector2(12f, 8f),
			shadowAlpha: 0.80f,
			ignoreLayout: false
		);

		RectTransform viewport = UiPrimitives.CreateScrollViewport(
			template.transform,
			new Vector2(6f, 8f),
			new Vector2(needsScroll ? -22f : -6f, -8f)
		);

		GameObject content = UiPrimitives.CreateChild(viewport, "Content", typeof(RectTransform));
		RectTransform contentRect = UiPrimitives.AnchorTopStretch(content.GetComponent<RectTransform>(), ItemHeight);

		var (itemLabel, itemIcon) = CreateItemTemplate(content.transform, hasAnyIcon);

		Scrollbar scrollbar = needsScroll
			? ScrollAreaBuilder.CreateVerticalScrollbar(template.transform, width: 8f, inset: 7f)
			: null;
		UiPrimitives.ConfigureVerticalScrollRect(
			template.GetComponent<ScrollRect>(), viewport, contentRect, scrollbar, sensitivity: 28f, vertical: needsScroll);

		template.SetActive(false);
		return (templateRect, itemLabel, itemIcon);
	}

	private static (TextMeshProUGUI label, Image icon) CreateItemTemplate(Transform contentParent, bool hasAnyIcon) {
		GameObject item = UiPrimitives.CreateChild(
			contentParent, "Item", typeof(RectTransform), typeof(Toggle), typeof(DropdownItemHover));
		RectTransform itemRect = item.GetComponent<RectTransform>();
		itemRect.anchorMin = new Vector2(0f, 0.5f);
		itemRect.anchorMax = new Vector2(1f, 0.5f);
		itemRect.sizeDelta = new Vector2(0f, ItemHeight);

		Vector2 paddingMin = new(4f, 1.5f);
		Vector2 paddingMax = new(-4f, -1.5f);

		Image itemBackground = UiPrimitives.CreateStretchedImage(
			item.transform, "ItemBg", UiAssets.ControlFill, Color.clear,
			raycastTarget: true, offsetMin: paddingMin, offsetMax: paddingMax);

		DropdownItemHover hover = item.GetComponent<DropdownItemHover>();
		hover.Background = itemBackground;
		hover.NormalColor = Color.clear;
		hover.HoverColor = UiTheme.DropdownItemHover;

		Image itemHighlight = UiPrimitives.CreateStretchedImage(
			item.transform, "ItemCheck", UiAssets.ControlFill, UiTheme.AccentOrange,
			raycastTarget: false, offsetMin: paddingMin, offsetMax: paddingMax);

		Image itemIcon = hasAnyIcon
			? UiPrimitives.CreateAnchoredIcon(item.transform, "ItemIcon", anchorX: 0f, xOffset: 14f, size: 17f, sprite: null, UiTheme.TextPrimary)
			: null;

		TextMeshProUGUI itemLabel = UiPrimitives.CreateLabel(item.transform, "Option", 14f, UiTheme.TextPrimary);
		itemLabel.raycastTarget = false;
		UiPrimitives.StretchFull(
			itemLabel.rectTransform,
			new Vector2(hasAnyIcon ? 38f : 14f, 2f),
			new Vector2(-10f, -2f)
		);

		Toggle toggle = item.GetComponent<Toggle>();
		toggle.transition = Selectable.Transition.None;
		toggle.targetGraphic = itemBackground;
		toggle.graphic = itemHighlight;
		UiAudio.Attach(item);

		return (itemLabel, itemIcon);
	}
}
