// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;
using Assets.Scripts.UI;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Stationeers.UiKit;

/// <summary>
/// Builds WorldSpace-safe selection and text-entry controls (dropdowns wired with
/// <see cref="MyGraphicsRaycaster"/>, inline-capable prompt fields backed by
/// <see cref="TextPromptModal"/> or <see cref="ScreenInlineInput"/>, and colour swatch strips).
/// </summary>
public static class ScreenInputBuilder {
	private const string PreferInlineInputDomainKey = "Stationeers.UiKit.PreferInlineInput";

	/// <summary>
	/// Process-wide opt-in controlling whether <see cref="CreatePrompt"/> fields capture
	/// keyboard input inline on the 3D screen instead of opening <see cref="TextPromptModal"/>.
	/// Defaults to <c>false</c> (standard modal popups). Stored in <see cref="AppDomain.CurrentDomain"/>
	/// so mods compiled against UIKit share the preference without cross-mod dependencies.
	/// </summary>
	public static bool PreferInlineInput {
		get => AppDomain.CurrentDomain.GetData(PreferInlineInputDomainKey) is true;
		set => AppDomain.CurrentDomain.SetData(PreferInlineInputDomainKey, value);
	}

	/// <summary>
	/// Creates a WorldSpace-safe <see cref="TMP_Dropdown"/> pre-wired with Stationeers'
	/// <see cref="MyGraphicsRaycaster"/> so 3D crosshair clicks work reliably on popup items.
	/// </summary>
	public static TMP_Dropdown CreateDropdown(
		Transform parent,
		IReadOnlyList<string> options,
		Action<int> onChanged,
		float height = 34f,
		float fontSize = 15f
	) {
		options ??= Array.Empty<string>();

		GameObject root = new("ScreenDropdown", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
		root.SetActive(false);
		root.transform.SetParent(parent, false);

		Image background = UiPrimitives.ConfigureSlicedImage(
			root.GetComponent<Image>(), ScreenAssets.FramedWell, Color.white);
		UiPrimitives.SetFixedHeight(root.GetComponent<LayoutElement>(), height, flexibleWidth: 1f);

		bool compact = fontSize <= 12.5f;
		TextMeshProUGUI caption = UiPrimitives.CreateLabel(root.transform, string.Empty, fontSize, ScreenTheme.TextPrimary);
		caption.enableWordWrapping = false;
		caption.overflowMode = TextOverflowModes.Ellipsis;
		caption.raycastTarget = false;
		UiPrimitives.StretchFull(
			caption.rectTransform,
			compact ? new Vector2(6f, 1f) : new Vector2(10f, 2f),
			compact ? new Vector2(-20f, -1f) : new Vector2(-28f, -2f)
		);

		UiPrimitives.CreateAnchoredIcon(
			root.transform, "Chevron", anchorX: 1f, xOffset: compact ? -8f : -10f, size: compact ? 8f : 10f, ScreenAssets.ChevronDown, ScreenTheme.TextMuted);

		var (templateRect, itemLabel) = CreateDropdownTemplate(root.transform, options.Count);
		if (itemLabel != null) {
			itemLabel.fontSize = fontSize;
		}

		ScreenDropdown dropdown = root.AddComponent<ScreenDropdown>();
		dropdown.navigation = UiPrimitives.NoNavigation;
		dropdown.alphaFadeSpeed = 0f;
		dropdown.targetGraphic = background;
		dropdown.colors = ScreenTheme.WellControlColors;
		dropdown.captionText = caption;
		dropdown.itemText = itemLabel;
		dropdown.template = templateRect;
		dropdown.MinPopupWidth = fontSize <= 12.5f ? 130f : 0f;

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
		ScreenAudio.Attach(root);
		return dropdown;
	}

	/// <summary>
	/// Creates a 3D-screen text field button (single-line, multi-line, or Markdown).
	/// By default opens <see cref="TextPromptModal"/> when clicked; automatically switches to
	/// inline typing on the 3D screen when <see cref="PreferInlineInput"/> is <c>true</c>.
	/// Pass <paramref name="height"/> = <c>0</c> for the default height (34 px single-line, 104 px multi-line),
	/// &lt; <c>0</c> for a flexible-height multi-line field, or &gt; <c>0</c> for an explicit fixed height.
	/// </summary>
	public static (Button promptButton, TextMeshProUGUI valueLabel) CreatePrompt(
		Transform parent,
		string promptTitle,
		string placeholder,
		string initialValue,
		Action<string> onSubmitted,
		float height = 0f,
		bool multiLine = false,
		bool markdown = false,
		Action<string> onValueChanged = null,
		bool unlockCursorWhenFocused = false,
		Func<bool> focusValidator = null
	) {
		bool isMulti = multiLine || markdown;
		float resolvedHeight = height > 0f ? height : (isMulti ? 104f : 34f);

		GameObject field = UiPrimitives.CreateChild(
			parent, "PromptField", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
		Image background = UiPrimitives.ConfigureSlicedImage(
			field.GetComponent<Image>(), ScreenAssets.FramedWell, Color.white);
		ConfigureInputFieldLayout(field.GetComponent<LayoutElement>(), isMulti, height, resolvedHeight);

		ScreenPromptField promptField = field.AddComponent<ScreenPromptField>();
		promptField.Placeholder = placeholder ?? string.Empty;

		ScreenInlineInput inlineInput = AttachInlineElements(
			field,
			placeholder ?? string.Empty,
			initialValue,
			onValueChanged: onValueChanged != null ? changed => {
				if (promptField == null || !promptField.isActiveAndEnabled) return;
				promptField.SyncFromInline(changed);
				onValueChanged(promptField.CurrentValue);
			} : null,
			onSubmitted: submitted => {
				if (promptField == null || !promptField.isActiveAndEnabled) return;
				promptField.SyncFromInline(submitted);
				onSubmitted?.Invoke(promptField.CurrentValue);
			},
			height: resolvedHeight,
			fontSize: 15f,
			multiLine: isMulti,
			markdown: markdown,
			unlockCursorWhenFocused: unlockCursorWhenFocused,
			focusValidator: focusValidator,
			autoFocusOnPointerDown: false
		);
		inlineInput.SubmitOnBlur = onValueChanged == null;
		TextMeshProUGUI valueLabel = inlineInput.ValueLabel;
		promptField.InlineInput = inlineInput;
		promptField.ValueLabel = valueLabel;
		promptField.SetValue(initialValue);

		Button promptButton = UiPrimitives.ConfigureButton(
			field.GetComponent<Button>(),
			background,
			ScreenTheme.WellControlColors,
			() => {
				if (promptField == null || !promptField.isActiveAndEnabled) return;
				if (PreferInlineInput) {
					if (!inlineInput.IsFocused) {
						inlineInput.Focus(selectAllOnFocus: !isMulti);
					}
					return;
				}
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
	/// Creates an inline WorldSpace text input directly on a 3D screen (single-line, multi-line, or Markdown).
	/// Pass <paramref name="unlockCursorWhenFocused"/> = <c>false</c> for stationary Consoles / Computers
	/// (keeps camera free-look active and auto-blurs when looking away), or <c>true</c> for handheld
	/// Tablets (latches free-cursor typing mode until Enter, Escape, right-click, or clicking outside).
	/// </summary>
	public static ScreenInlineInput CreateInlineInput(
		Transform parent,
		string placeholder = "Search...",
		string initialValue = "",
		Action<string> onValueChanged = null,
		Action<string> onSubmitted = null,
		float height = 34f,
		float fontSize = 14f,
		bool unlockCursorWhenFocused = false,
		Func<bool> focusValidator = null,
		bool multiLine = false,
		bool markdown = false,
		bool showScrollbar = false
	) {
		bool isMulti = multiLine || markdown;
		float resolvedHeight = height > 0f ? height : (isMulti ? 104f : 34f);

		GameObject field = UiPrimitives.CreateChild(
			parent, "InlineInputField", typeof(RectTransform), typeof(Image), typeof(Selectable), typeof(LayoutElement));
		Image background = UiPrimitives.ConfigureSlicedImage(
			field.GetComponent<Image>(), ScreenAssets.FramedWell, Color.white, raycastTarget: true);
		ConfigureInputFieldLayout(field.GetComponent<LayoutElement>(), isMulti, height, resolvedHeight);

		Selectable selectable = field.GetComponent<Selectable>();
		selectable.navigation = UiPrimitives.NoNavigation;
		selectable.targetGraphic = background;
		selectable.colors = ScreenTheme.WellControlColors;

		return AttachInlineElements(
			field,
			placeholder ?? string.Empty,
			initialValue,
			onValueChanged,
			onSubmitted,
			resolvedHeight,
			fontSize,
			multiLine: isMulti,
			markdown: markdown,
			unlockCursorWhenFocused: unlockCursorWhenFocused,
			focusValidator: focusValidator,
			autoFocusOnPointerDown: true,
			showScrollbar: showScrollbar && isMulti
		);
	}

	/// <summary>
	/// Sizes an input field's <see cref="LayoutElement"/> for either a flexible multi-line box or a fixed height.
	/// </summary>
	private static void ConfigureInputFieldLayout(LayoutElement layout, bool isMulti, float height, float resolvedHeight) {
		if (isMulti && height < 0f) {
			layout.minHeight = 96f;
			layout.flexibleWidth = 1f;
			layout.flexibleHeight = 1f;
		} else {
			UiPrimitives.SetFixedHeight(layout, resolvedHeight, flexibleWidth: 1f);
		}
	}

	/// <summary>
	/// Attaches focus border, viewport, selection highlight, label, caret, clear button, and
	/// <see cref="ScreenInlineInput"/> behaviour to an existing field container.
	/// </summary>
	private static ScreenInlineInput AttachInlineElements(
		GameObject field,
		string placeholder,
		string initialValue,
		Action<string> onValueChanged,
		Action<string> onSubmitted,
		float height,
		float fontSize,
		bool multiLine,
		bool markdown,
		bool unlockCursorWhenFocused,
		Func<bool> focusValidator,
		bool autoFocusOnPointerDown,
		bool showScrollbar = false
	) {
		bool isMulti = multiLine || markdown;
		Image focusRing = UiPrimitives.CreateStretchedImage(
			field.transform,
			"FocusBorder",
			ScreenAssets.FocusBorder,
			UiTheme.AccentOrange,
			raycastTarget: false,
			sliced: true
		);
		focusRing.enabled = false;

		RectTransform textViewport = UiPrimitives.CreateScrollViewport(
			field.transform, new Vector2(8f, 2f), new Vector2(-8f, -2f));
		textViewport.GetComponent<Image>().raycastTarget = false;

		GameObject activeLineGo = UiPrimitives.CreateChild(
			textViewport, "ActiveLine", typeof(RectTransform), typeof(Image));
		Image activeLineImg = UiPrimitives.ConfigureSlicedImage(
			activeLineGo.GetComponent<Image>(),
			ScreenAssets.FlatFill,
			UiTheme.WithAlpha(ScreenTheme.PanelBorder, 0.22f),
			raycastTarget: false
		);
		activeLineImg.enabled = false;
		RectTransform activeLineRect = activeLineGo.GetComponent<RectTransform>();

		GameObject selectionGo = UiPrimitives.CreateChild(
			textViewport, "Selection", typeof(RectTransform), typeof(Image));
		UiPrimitives.ConfigureSlicedImage(
			selectionGo.GetComponent<Image>(),
			ScreenAssets.FlatFill,
			UiTheme.WithAlpha(UiTheme.AccentOrange, 0.30f),
			raycastTarget: false
		);
		RectTransform selectionRect = selectionGo.GetComponent<RectTransform>();
		selectionRect.anchorMin = new Vector2(0f, 0.15f);
		selectionRect.anchorMax = new Vector2(0f, 0.85f);
		selectionRect.pivot = new Vector2(0f, 0.5f);
		selectionRect.anchoredPosition = Vector2.zero;
		selectionRect.sizeDelta = Vector2.zero;
		selectionGo.SetActive(false);

		TextMeshProUGUI valueLabel = UiPrimitives.CreateLabel(
			textViewport, string.Empty, fontSize, ScreenTheme.TextPrimary);
		valueLabel.enableWordWrapping = false;
		valueLabel.overflowMode = TextOverflowModes.Overflow;
		valueLabel.raycastTarget = false;
		RectTransform labelRect = valueLabel.rectTransform;
		labelRect.anchorMin = new Vector2(0f, 0f);
		labelRect.anchorMax = new Vector2(1f, 1f);
		labelRect.pivot = new Vector2(0f, 0.5f);
		labelRect.offsetMin = Vector2.zero;
		labelRect.offsetMax = Vector2.zero;

		GameObject caretGo = UiPrimitives.CreateChild(
			textViewport, "Caret", typeof(RectTransform), typeof(Image));
		Image caretImg = UiPrimitives.ConfigureSlicedImage(
			caretGo.GetComponent<Image>(), ScreenAssets.FlatFill, UiTheme.AccentOrange, raycastTarget: false);
		caretImg.enabled = false;
		RectTransform caretRect = caretGo.GetComponent<RectTransform>();
		caretRect.anchorMin = new Vector2(0f, 0.18f);
		caretRect.anchorMax = new Vector2(0f, 0.82f);
		caretRect.pivot = new Vector2(0f, 0.5f);
		caretRect.anchoredPosition = Vector2.zero;
		caretRect.sizeDelta = new Vector2(1.6f, 0f);

		float clearBtnSize = Mathf.Clamp(height - 10f, 16f, 22f);
		GameObject clearGo = UiPrimitives.CreateChild(
			field.transform, "ClearBtn", typeof(RectTransform), typeof(Image), typeof(Button));
		RectTransform clearRect = clearGo.GetComponent<RectTransform>();
		clearRect.anchorMin = new Vector2(1f, 0.5f);
		clearRect.anchorMax = new Vector2(1f, 0.5f);
		clearRect.pivot = new Vector2(1f, 0.5f);
		clearRect.anchoredPosition = new Vector2(-5f, 0f);
		clearRect.sizeDelta = new Vector2(clearBtnSize, clearBtnSize);

		Image clearBg = UiPrimitives.ConfigureSlicedImage(
			clearGo.GetComponent<Image>(), ScreenAssets.FlatFill, Color.clear, raycastTarget: true);
		Image clearIcon = UiPrimitives.CreateStretchedImage(
			clearGo.transform, "Icon", ScreenAssets.ClearCross, ScreenTheme.TextMuted,
			raycastTarget: false, sliced: false,
			offsetMin: new Vector2(4f, 4f), offsetMax: new Vector2(-4f, -4f));
		clearIcon.preserveAspect = true;

		ScreenInlineInput inlineInput = field.AddComponent<ScreenInlineInput>();
		inlineInput.TextViewport = textViewport;
		inlineInput.ValueLabel = valueLabel;
		inlineInput.FocusRing = focusRing;
		inlineInput.CaretRect = caretRect;
		inlineInput.CaretImage = caretImg;
		inlineInput.SelectionRect = selectionRect;
		inlineInput.ActiveLineRect = activeLineRect;
		inlineInput.ActiveLineImage = activeLineImg;
		inlineInput.ClearButtonObject = clearGo;

		if (showScrollbar) {
			Scrollbar scrollbar = UiPrimitives.CreateVerticalScrollbar(
				field.transform,
				width: 6f,
				inset: 4f,
				trackSprite: ScreenAssets.FlatFill,
				trackColor: ScreenTheme.ScrollbarTrack,
				handleSprite: ScreenAssets.FlatFill,
				handleColors: ScreenTheme.ScrollbarHandleColors
			);
			scrollbar.gameObject.SetActive(false);
			scrollbar.onValueChanged.AddListener(v => inlineInput.SetScrollNormalized(1f - v));
			inlineInput.VerticalScrollbar = scrollbar;
		}
		inlineInput.AutoFocusOnPointerDown = autoFocusOnPointerDown;
		inlineInput.MultiLine = isMulti;
		inlineInput.Markdown = markdown;
		inlineInput.MaxLength = isMulti ? 2048 : 120;
		inlineInput.UnlockCursorWhenFocused = unlockCursorWhenFocused;
		inlineInput.FocusValidator = focusValidator;
		inlineInput.OnValueChanged = onValueChanged;
		inlineInput.OnSubmitted = onSubmitted;
		inlineInput.Placeholder = placeholder ?? string.Empty;
		inlineInput.SetValue(initialValue, notify: false);

		UiPrimitives.ConfigureButton(
			clearGo.GetComponent<Button>(),
			clearBg,
			UiTheme.CreateColorBlock(
				normal: Color.clear,
				highlighted: UiTheme.WithAlpha(ScreenTheme.RowHoverFill, 0.65f),
				pressed: ScreenTheme.RowFill,
				disabled: Color.clear),
			inlineInput.ClearInteractive
		);
		ScreenAudio.Attach(clearGo);
		ScreenAudio.Attach(field, playClick: false, playHover: true);

		return inlineInput;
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
			ScreenAudio.Attach(borderImage.gameObject);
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

	/// <summary>
	/// Builds the hidden popup template pre-wired with <see cref="MyGraphicsRaycaster"/> for WorldSpace dropdowns.
	/// </summary>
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
		ScreenAudio.Attach(item);

		Scrollbar scrollbar = needsScroll
			? ScreenListBuilder.CreateFlatScrollbar(template.transform, width: 6f, inset: 5f)
			: null;
		UiPrimitives.ConfigureVerticalScrollRect(
			template.GetComponent<ScrollRect>(), viewport, contentRect, scrollbar, sensitivity: 24f, vertical: needsScroll);

		template.SetActive(false);
		return (templateRect, itemLabel);
	}

	/// <summary>
	/// Closes any open <see cref="TMP_Dropdown"/> popups descended from <paramref name="root"/>.
	/// </summary>
	public static void DismissOpenDropdownsUnder(Transform root) {
		if (root == null) return;
		ScreenDropdown[] dropdowns = root.GetComponentsInChildren<ScreenDropdown>(includeInactive: false);
		for (int i = 0; i < dropdowns.Length; i++) {
			ScreenDropdown dd = dropdowns[i];
			if (dd != null && dd.IsExpanded) {
				dd.Hide();
			}
		}
	}

	/// <summary>
	/// Creates an inline-editable title slot (<see cref="TextMeshProUGUI"/> swapped with a
	/// <see cref="ScreenInlineInput"/> when editing) paired with a <c>RENAME</c> / <c>SAVE</c> toggle button.
	/// </summary>
	public static ScreenInlineRename CreateInlineRename(
		Transform parent,
		Action<string> onCommit,
		string placeholder = "Name...",
		float titleFontSize = 15f,
		float inputHeight = 28f,
		float inputFontSize = 13f,
		int maxLength = 32,
		float buttonWidth = 68f,
		float buttonHeight = 26f,
		bool unlockCursorWhenFocused = false
	) {
		TextMeshProUGUI label = UiPrimitives.CreateLabel(
			parent, "-", titleFontSize, ScreenTheme.TextPrimary, FontStyles.Bold);
		label.enableWordWrapping = false;
		label.overflowMode = TextOverflowModes.Ellipsis;
		label.raycastTarget = false;
		LayoutElement labelLe = label.gameObject.AddComponent<LayoutElement>();
		labelLe.preferredWidth = 0f;
		labelLe.flexibleWidth = 1f;

		ScreenInlineRename controller = null;
		ScreenInlineInput input = CreateInlineInput(
			parent,
			placeholder: placeholder,
			initialValue: string.Empty,
			onSubmitted: value => controller?.Commit(value),
			height: inputHeight,
			fontSize: inputFontSize,
			unlockCursorWhenFocused: unlockCursorWhenFocused
		);
		input.MaxLength = maxLength;
		input.SubmitOnBlur = true;
		LayoutElement inputLe = input.GetComponent<LayoutElement>();
		inputLe.preferredWidth = 0f;
		inputLe.flexibleWidth = 1f;
		input.gameObject.SetActive(false);

		Button button = ScreenButtonBuilder.CreateCompactButton(
			parent, "RENAME", () => controller?.Toggle(), width: buttonWidth, height: buttonHeight);

		controller = new ScreenInlineRename(label, input, button, onCommit);
		return controller;
	}
}

