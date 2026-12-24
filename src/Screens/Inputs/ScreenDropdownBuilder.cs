// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;
using Assets.Scripts.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Stationeers.UiKit;

/// <summary>
/// Internal WorldSpace dropdown construction helpers backing <see cref="ScreenInputBuilder"/>.
/// </summary>
internal static class ScreenDropdownBuilder {
	internal static TMP_Dropdown CreateDropdown(
		Transform parent,
		IReadOnlyList<string> options,
		Action<int> onChanged,
		float height,
		float fontSize
	) {
		options ??= Array.Empty<string>();

		GameObject root = new("ScreenDropdown", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
		root.SetActive(false);
		root.transform.SetParent(parent, false);

		Image background = UiPrimitives.ConfigureSlicedImage(
			root.GetComponent<Image>(), ScreenAssets.FramedWell, Color.white);
		UiPrimitives.SetFixedHeight(root.GetComponent<LayoutElement>(), height, flexibleWidth: 1f);

		bool compact = fontSize <= 12.5f;
		TextMeshProUGUI caption = ScreenDropdownTemplateBuilder.CreateDropdownCaption(root.transform, fontSize, compact);
		UiPrimitives.CreateAnchoredIcon(
			root.transform, "Chevron", anchorX: 1f, xOffset: compact ? -8f : -10f, size: compact ? 8f : 10f,
			ScreenAssets.ChevronDown, ScreenTheme.TextMuted);

		var (templateRect, itemLabel) = ScreenDropdownTemplateBuilder.CreateDropdownTemplate(root.transform, options.Count);
		if (itemLabel != null) {
			itemLabel.fontSize = fontSize;
		}

		ScreenDropdown dropdown = ConfigureDropdownComponent(root, background, caption, itemLabel, templateRect, compact);
		PopulateDropdownOptions(dropdown, options, onChanged);

		root.SetActive(true);
		dropdown.RefreshShownValue();
		ScreenAudio.Attach(root);
		return dropdown;
	}

	internal static void DismissOpenDropdownsUnder(Transform root) {
		if (root == null) return;
		ScreenDropdown[] dropdowns = root.GetComponentsInChildren<ScreenDropdown>(includeInactive: false);
		for (int i = 0; i < dropdowns.Length; i++) {
			ScreenDropdown dd = dropdowns[i];
			if (dd != null && dd.IsExpanded) {
				dd.Hide();
			}
		}
	}

	private static ScreenDropdown ConfigureDropdownComponent(
		GameObject root,
		Image background,
		TextMeshProUGUI caption,
		TextMeshProUGUI itemLabel,
		RectTransform templateRect,
		bool compact
	) {
		ScreenDropdown dropdown = root.AddComponent<ScreenDropdown>();
		dropdown.navigation = UiPrimitives.NoNavigation;
		dropdown.alphaFadeSpeed = 0f;
		dropdown.targetGraphic = background;
		dropdown.colors = ScreenTheme.WellControlColors;
		dropdown.captionText = caption;
		dropdown.itemText = itemLabel;
		dropdown.template = templateRect;
		dropdown.MinPopupWidth = compact ? 130f : 0f;
		return dropdown;
	}

	private static void PopulateDropdownOptions(
		ScreenDropdown dropdown,
		IReadOnlyList<string> options,
		Action<int> onChanged
	) {
		List<TMP_Dropdown.OptionData> optionData = new(options.Count);
		for (int i = 0; i < options.Count; i++) {
			optionData.Add(new TMP_Dropdown.OptionData(options[i] ?? string.Empty));
		}
		dropdown.options = optionData;

		if (onChanged != null) {
			dropdown.onValueChanged.AddListener(onChanged.Invoke);
		}
	}
}

/// <summary>
/// Internal popup template and option-row builder backing <see cref="ScreenDropdownBuilder"/>.
/// </summary>
internal static class ScreenDropdownTemplateBuilder {
	internal static TextMeshProUGUI CreateDropdownCaption(Transform parent, float fontSize, bool compact) {
		TextMeshProUGUI caption = UiPrimitives.CreateLabel(parent, string.Empty, fontSize, ScreenTheme.TextPrimary);
		caption.enableWordWrapping = false;
		caption.overflowMode = TextOverflowModes.Ellipsis;
		caption.raycastTarget = false;
		UiPrimitives.StretchFull(
			caption.rectTransform,
			compact ? new Vector2(6f, 1f) : new Vector2(10f, 2f),
			compact ? new Vector2(-20f, -1f) : new Vector2(-28f, -2f)
		);
		return caption;
	}

	internal static (RectTransform template, TextMeshProUGUI itemLabel) CreateDropdownTemplate(Transform parent, int optionCount) {
		const float itemHeight = 30f;
		const int maxVisibleItems = 5;

		bool needsScroll = optionCount > maxVisibleItems;
		float popupHeight = needsScroll
			? maxVisibleItems * itemHeight + 24f
			: Mathf.Max(1, optionCount) * itemHeight + 24f;

		// Pre-attach Canvas + MyGraphicsRaycaster so 3D crosshair clicks work even if created before computer insertion.
		GameObject template = UiPrimitives.CreateChild(
			parent, "Template",
			typeof(RectTransform), typeof(Canvas), typeof(MyGraphicsRaycaster), typeof(CanvasGroup), typeof(Image), typeof(ScrollRect));

		Canvas popupCanvas = template.GetComponent<Canvas>();
		popupCanvas.overrideSorting = true;
		popupCanvas.sortingOrder = 30000;

		RectTransform templateRect = template.GetComponent<RectTransform>();
		templateRect.anchorMin = new Vector2(0f, 0f);
		templateRect.anchorMax = new Vector2(1f, 0f);
		templateRect.pivot = new Vector2(0.5f, 1f);
		templateRect.anchoredPosition = new Vector2(0f, -3f);
		templateRect.sizeDelta = new Vector2(0f, popupHeight);

		UiPrimitives.ConfigureSlicedImage(
			template.GetComponent<Image>(), ScreenAssets.DropdownPopup, Color.white, raycastTarget: true);

		RectTransform viewport = UiPrimitives.CreateScrollViewport(
			template.transform,
			new Vector2(6f, 6f),
			new Vector2(needsScroll ? -18f : -6f, -6f)
		);

		GameObject content = UiPrimitives.CreateChild(viewport, "Content", typeof(RectTransform));
		RectTransform contentRect = UiPrimitives.AnchorTopStretch(content.GetComponent<RectTransform>(), itemHeight);
		TextMeshProUGUI itemLabel = CreateDropdownItemTemplate(content.transform, itemHeight);

		Scrollbar scrollbar = needsScroll
			? ScreenListBuilder.CreateFlatScrollbar(template.transform, width: 6f, inset: 5f)
			: null;
		UiPrimitives.ConfigureVerticalScrollRect(
			template.GetComponent<ScrollRect>(), viewport, contentRect, scrollbar, sensitivity: 24f, vertical: needsScroll);

		template.SetActive(false);
		return (templateRect, itemLabel);
	}

	private static TextMeshProUGUI CreateDropdownItemTemplate(Transform contentParent, float itemHeight) {
		GameObject item = UiPrimitives.CreateChild(
			contentParent, "Item", typeof(RectTransform), typeof(Toggle), typeof(DropdownItemHover));
		RectTransform itemRect = item.GetComponent<RectTransform>();
		itemRect.anchorMin = new Vector2(0f, 0.5f);
		itemRect.anchorMax = new Vector2(1f, 0.5f);
		itemRect.sizeDelta = new Vector2(0f, itemHeight);

		Vector2 padMin = new(3f, 1.5f);
		Vector2 padMax = new(-3f, -1.5f);

		Image itemBg = UiPrimitives.CreateStretchedImage(
			item.transform, "ItemBg", ScreenAssets.FlatFill, Color.clear,
			raycastTarget: true, offsetMin: padMin, offsetMax: padMax);

		DropdownItemHover hover = item.GetComponent<DropdownItemHover>();
		hover.Background = itemBg;
		hover.NormalColor = Color.clear;
		hover.HoverColor = ScreenTheme.RowHoverFill;

		Image itemCheck = UiPrimitives.CreateStretchedImage(
			item.transform, "ItemCheck", ScreenAssets.FlatFill, ScreenTheme.VariantLight,
			raycastTarget: false, offsetMin: padMin, offsetMax: padMax);

		TextMeshProUGUI itemLabel = UiPrimitives.CreateLabel(
			item.transform, "Option", 14f, ScreenTheme.TextPrimary);
		itemLabel.enableWordWrapping = false;
		itemLabel.overflowMode = TextOverflowModes.Ellipsis;
		itemLabel.raycastTarget = false;
		UiPrimitives.StretchFull(itemLabel.rectTransform, new Vector2(10f, 2f), new Vector2(-8f, -2f));

		Toggle itemToggle = item.GetComponent<Toggle>();
		itemToggle.transition = Selectable.Transition.None;
		itemToggle.targetGraphic = itemBg;
		itemToggle.graphic = itemCheck;

		ScreenDropdownItemContrast contrast = item.AddComponent<ScreenDropdownItemContrast>();
		contrast.Label = itemLabel;
		ScreenAudio.Attach(item);
		return itemLabel;
	}
}
