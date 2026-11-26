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
/// Builds WorldSpace-safe selection and text-entry controls (dropdowns wired with
/// <see cref="MyGraphicsRaycaster"/>, prompt fields backed by <see cref="TextPromptModal"/>,
/// and colour swatch strips).
/// </summary>
public static class ScreenInputBuilder {
	/// <summary>
	/// Creates a WorldSpace-safe <see cref="TMP_Dropdown"/> pre-wired with Stationeers'
	/// <see cref="MyGraphicsRaycaster"/> so 3D crosshair clicks work reliably on popup items.
	/// </summary>
	public static TMP_Dropdown CreateDropdown(
		Transform parent,
		IReadOnlyList<string> options,
		Action<int> onChanged,
		float height = 34f
	) {
		options ??= Array.Empty<string>();

		GameObject root = new("ScreenDropdown", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
		root.SetActive(false);
		root.transform.SetParent(parent, false);

		Image background = UiPrimitives.ConfigureSlicedImage(
			root.GetComponent<Image>(), ScreenAssets.FramedWell, Color.white);
		UiPrimitives.SetFixedHeight(root.GetComponent<LayoutElement>(), height, flexibleWidth: 1f);

		TextMeshProUGUI caption = UiPrimitives.CreateLabel(root.transform, string.Empty, 15f, ScreenTheme.TextPrimary);
		caption.enableWordWrapping = false;
		caption.overflowMode = TextOverflowModes.Ellipsis;
		caption.raycastTarget = false;
		UiPrimitives.StretchFull(caption.rectTransform, new Vector2(10f, 2f), new Vector2(-28f, -2f));

		UiPrimitives.CreateAnchoredIcon(
			root.transform, "Chevron", anchorX: 1f, xOffset: -10f, size: 10f, ScreenAssets.ChevronDown, ScreenTheme.TextMuted);

		var (templateRect, itemLabel) = CreateDropdownTemplate(root.transform, options.Count);

		TMP_Dropdown dropdown = root.AddComponent<TMP_Dropdown>();
		dropdown.navigation = UiPrimitives.NoNavigation;
		dropdown.alphaFadeSpeed = 0f;
		dropdown.targetGraphic = background;
		dropdown.colors = ScreenTheme.WellControlColors;
		dropdown.captionText = caption;
		dropdown.itemText = itemLabel;
		dropdown.template = templateRect;

		List<TMP_Dropdown.OptionData> optionData = new(options.Count);
		for (int i = 0; i < options.Count; i++) {
			optionData.Add(new TMP_Dropdown.OptionData(options[i] ?? string.Empty));
		}
		dropdown.options = optionData;

		if (onChanged != null) {
			dropdown.onValueChanged.AddListener(onChanged.Invoke);
		}

		root.SetActive(true);
		dropdown.RefreshShownValue();
		return dropdown;
	}

	/// <summary>
	/// Creates a 3D-screen text field button that opens <see cref="TextPromptModal"/> when clicked,
	/// avoiding camera-ray loss while typing in first-person crosshair mode.
	/// Pass <paramref name="height"/> = <c>0</c> for the default height (34 px single-line, 104 px multi-line),
	/// &lt; <c>0</c> for a flexible-height multi-line field, or &gt; <c>0</c> for an explicit fixed height.
	/// Pass <paramref name="multiLine"/> = <c>true</c> for a wrapped multi-line field, and
	/// <paramref name="markdown"/> = <c>true</c> to enable in-place live Markdown editing.
	/// </summary>
	public static (Button promptButton, TextMeshProUGUI valueLabel) CreatePrompt(
		Transform parent,
		string promptTitle,
		string placeholder,
		string initialValue,
		Action<string> onSubmitted,
		float height = 0f,
		bool multiLine = false,
		bool markdown = false
	) {
		bool isMulti = multiLine || markdown;
		float resolvedHeight = height > 0f ? height : (isMulti ? 104f : 34f);

		GameObject field = UiPrimitives.CreateChild(
			parent, "PromptField", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
		Image background = UiPrimitives.ConfigureSlicedImage(
			field.GetComponent<Image>(), ScreenAssets.FramedWell, Color.white);
		LayoutElement fieldLayout = field.GetComponent<LayoutElement>();
		if (isMulti && height < 0f) {
			fieldLayout.minHeight = 96f;
			fieldLayout.flexibleWidth = 1f;
			fieldLayout.flexibleHeight = 1f;
		} else {
			UiPrimitives.SetFixedHeight(fieldLayout, resolvedHeight, flexibleWidth: 1f);
		}

		TextMeshProUGUI valueLabel = UiPrimitives.CreateLabel(field.transform, string.Empty, 15f, ScreenTheme.TextPrimary);
		valueLabel.enableWordWrapping = isMulti;
		valueLabel.alignment = isMulti ? TextAlignmentOptions.TopLeft : TextAlignmentOptions.MidlineLeft;
		valueLabel.overflowMode = TextOverflowModes.Ellipsis;
		valueLabel.raycastTarget = false;
		UiPrimitives.StretchFull(valueLabel.rectTransform, paddingX: 10f, paddingY: isMulti ? 8f : 2f);

		ScreenPromptField promptField = field.AddComponent<ScreenPromptField>();
		promptField.ValueLabel = valueLabel;
		promptField.Placeholder = placeholder ?? string.Empty;
		promptField.SetValue(initialValue);

		Button promptButton = UiPrimitives.ConfigureButton(
			field.GetComponent<Button>(),
			background,
			ScreenTheme.WellControlColors,
			() => {
				if (promptField == null || !promptField.isActiveAndEnabled) return;
				TextPromptModal.Show(
					promptTitle ?? "Enter Value",
					promptField.CurrentValue,
					submitted => {
						if (promptField == null || !promptField.isActiveAndEnabled) return;
						promptField.SetValue(submitted);
						onSubmitted?.Invoke(promptField.CurrentValue);
					},
					placeholder: placeholder ?? "Enter text...",
					multiLine: isMulti,
					markdown: markdown,
					owner: promptField);
			}
		);

		return (promptButton, valueLabel);
	}

	/// <summary>
	/// Updates the stored value and display styling of a prompt field created by <see cref="CreatePrompt"/>
	/// without triggering its submit callback (safe for applying network state updates).
	/// </summary>
	public static void SetPromptValue(Button promptButton, string value) {
		if (promptButton == null) return;
		if (promptButton.TryGetComponent(out ScreenPromptField promptField)) {
			promptField.SetValue(value);
		}
	}

	/// <summary>
	/// Returns the current stored value of a prompt field created by <see cref="CreatePrompt"/>.
	/// </summary>
	public static string GetPromptValue(Button promptButton) {
		if (promptButton != null && promptButton.TryGetComponent(out ScreenPromptField promptField)) {
			return promptField.CurrentValue;
		}
		return string.Empty;
	}

	/// <summary>
	/// Builds a compact horizontal row of clickable colour swatch buttons for WorldSpace screens.
	/// Returns the outer border <see cref="Image"/> list so selection can be updated externally via
	/// <see cref="SetColorSwatchSelected"/>.
	/// </summary>
	public static List<Image> CreateColorSwatchStrip(
		Transform parent,
		IReadOnlyList<Color> colors,
		int selectedIndex,
		Action<int> onSelected,
		float height = 26f
	) {
		colors ??= Array.Empty<Color>();
		GameObject row = ScreenBuilder.CreateRow(parent, "ColorSwatches", height, spacing: 3f);
		List<Image> borders = new(colors.Count);

		for (int i = 0; i < colors.Count; i++) {
			int idx = i;
			Color borderColor = idx == selectedIndex ? Color.white : ScreenTheme.SwatchBorder;
			Image borderImage = UiPrimitives.CreateColorSwatchCell(
				row.transform, $"Swatch_{i}", colors[i], borderColor, height, minWidth: 14f,
				onClick: () => {
					SetColorSwatchSelected(borders, idx);
					onSelected?.Invoke(idx);
				});
			borders.Add(borderImage);
		}

		return borders;
	}

	/// <summary>
	/// Updates the active selection border on a colour swatch strip created by <see cref="CreateColorSwatchStrip"/>.
	/// </summary>
	public static void SetColorSwatchSelected(IReadOnlyList<Image> borders, int selectedIndex) {
		if (borders == null) return;
		for (int i = 0; i < borders.Count; i++) {
			if (borders[i] != null) {
				borders[i].color = i == selectedIndex ? Color.white : ScreenTheme.SwatchBorder;
			}
		}
	}

	private static (RectTransform template, TextMeshProUGUI itemLabel) CreateDropdownTemplate(Transform parent, int optionCount) {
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

		GameObject item = UiPrimitives.CreateChild(
			content.transform, "Item", typeof(RectTransform), typeof(Toggle), typeof(DropdownItemHover));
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

		Scrollbar scrollbar = needsScroll
			? ScreenListBuilder.CreateFlatScrollbar(template.transform, width: 6f, inset: 5f)
			: null;
		UiPrimitives.ConfigureVerticalScrollRect(
			template.GetComponent<ScrollRect>(), viewport, contentRect, scrollbar, sensitivity: 24f, vertical: needsScroll);

		template.SetActive(false);
		return (templateRect, itemLabel);
	}
}

/// <summary>
/// Holds live value state for a <see cref="ScreenInputBuilder.CreatePrompt"/> control so
/// network updates stay in sync and open modals auto-close if the screen is disabled or destroyed.
/// </summary>
internal sealed class ScreenPromptField : MonoBehaviour {
	public TextMeshProUGUI ValueLabel;
	public string CurrentValue = string.Empty;
	public string Placeholder = string.Empty;

	public void SetValue(string value) {
		CurrentValue = value ?? string.Empty;
		RefreshDisplay();
	}

	public void RefreshDisplay() {
		if (ValueLabel == null) return;
		bool hasText = !string.IsNullOrEmpty(CurrentValue);
		ValueLabel.text = hasText ? CurrentValue : Placeholder;
		ValueLabel.color = hasText ? ScreenTheme.TextPrimary : ScreenTheme.TextMuted;
		ValueLabel.fontStyle = hasText ? FontStyles.Normal : FontStyles.Italic;
	}

	private void OnDisable() => TextPromptModal.CloseIfOwner(this);

	private void OnDestroy() => TextPromptModal.CloseIfOwner(this);
}

/// <summary>
/// Flips a WorldSpace dropdown item's label ink between <see cref="ScreenTheme.TextDark"/> (selected
/// on white highlight) and <see cref="ScreenTheme.TextPrimary"/> (unselected on dark slate).
/// </summary>
internal sealed class ScreenDropdownItemContrast : MonoBehaviour {
	public TextMeshProUGUI Label;

	private Toggle _toggle;

	private void Awake() {
		_toggle = GetComponent<Toggle>();
		if (_toggle != null) {
			_toggle.onValueChanged.AddListener(Apply);
		}
	}

	private void OnEnable() {
		if (_toggle != null) {
			Apply(_toggle.isOn);
		}
	}

	private void OnDestroy() {
		if (_toggle != null) {
			_toggle.onValueChanged.RemoveListener(Apply);
		}
	}

	private void Apply(bool selected) {
		if (Label != null) {
			Label.color = selected ? ScreenTheme.TextDark : ScreenTheme.TextPrimary;
		}
	}
}
