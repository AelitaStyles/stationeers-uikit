// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Stationeers.UiKit;

/// <summary>
/// Builds <see cref="TMP_Dropdown"/> controls with optional per-option icons,
/// soft-shadowed popups, and pointer-driven item hover highlights.
/// </summary>
public static class DropdownBuilder {
	private const float ItemHeight = 30f;
	private const int MaxUnscrolledItems = 6;
	private const float ScrolledPopupHeight = 244f;

	/// <summary>
	/// Creates a dropdown control populated with the given <paramref name="options"/>.
	/// Icons are optional per entry; if none are provided, caption and row icon slots are omitted.
	/// </summary>
	public static TMP_Dropdown Create(
		Transform parent,
		IReadOnlyList<(string label, Sprite icon)> options,
		Action<int> onChanged,
		float height = 34f
	) {
		options ??= Array.Empty<(string, Sprite)>();

		GameObject root = new("Dropdown", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
		root.SetActive(false);
		root.transform.SetParent(parent, false);

		Image background = UiPrimitives.ConfigureSlicedImage(
			root.GetComponent<Image>(), UiAssets.ButtonSurface, Color.white);
		UiPrimitives.SetFixedHeight(root.GetComponent<LayoutElement>(), height, flexibleWidth: 1f);

		bool hasAnyIcon = HasAnyIcon(options);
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

		var (templateRect, itemLabel, itemIcon) = CreateTemplate(root.transform, options.Count, hasAnyIcon);

		TMP_Dropdown dropdown = root.AddComponent<TMP_Dropdown>();
		dropdown.navigation = UiPrimitives.NoNavigation;
		dropdown.targetGraphic = background;
		dropdown.colors = UiTheme.RaisedControlColors;
		dropdown.captionText = caption;
		dropdown.captionImage = captionIcon;
		dropdown.itemText = itemLabel;
		dropdown.itemImage = itemIcon;
		dropdown.template = templateRect;

		List<TMP_Dropdown.OptionData> optionData = new(options.Count);
		foreach (var (optionLabel, optionIcon) in options) {
			optionData.Add(new TMP_Dropdown.OptionData(optionLabel ?? string.Empty, optionIcon));
		}
		dropdown.options = optionData;

		dropdown.onValueChanged.AddListener(index => {
			SyncCaptionIcon(dropdown);
			onChanged?.Invoke(index);
		});

		UiAudio.Attach(root);
		root.SetActive(true);
		dropdown.RefreshShownValue();
		SyncCaptionIcon(dropdown);
		return dropdown;
	}

	/// <summary>
	/// Shows or hides the dropdown's caption icon based on whether the selected option has a sprite.
	/// Call this after updating <see cref="TMP_Dropdown.value"/> via <c>SetValueWithoutNotify</c>.
	/// </summary>
	public static void SyncCaptionIcon(TMP_Dropdown dropdown) {
		if (dropdown == null || dropdown.captionImage == null) return;
		bool hasSprite = dropdown.options != null
			&& dropdown.value >= 0
			&& dropdown.value < dropdown.options.Count
			&& dropdown.options[dropdown.value].image != null;
		dropdown.captionImage.enabled = hasSprite;
	}

	/// <summary>
	/// Builds the hidden floating popup template (scroll view, frame, and item row prototype) for the dropdown.
	/// </summary>
	private static (RectTransform template, TextMeshProUGUI itemLabel, Image itemIcon) CreateTemplate(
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

	/// <summary>
	/// Builds the option row prototype cloned by <see cref="TMP_Dropdown"/> when the popup opens.
	/// </summary>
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

	/// <summary>
	/// Returns <c>true</c> if at least one option carries a non-null icon sprite.
	/// </summary>
	private static bool HasAnyIcon(IReadOnlyList<(string label, Sprite icon)> options) {
		for (int i = 0; i < options.Count; i++) {
			if (options[i].icon != null) return true;
		}
		return false;
	}
}
