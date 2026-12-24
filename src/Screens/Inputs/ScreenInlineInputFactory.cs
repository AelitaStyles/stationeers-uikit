// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Stationeers.UiKit;

/// <summary>
/// Internal prompt, inline-input, and inline-rename construction helpers backing <see cref="ScreenInputBuilder"/>.
/// </summary>
internal static class ScreenInlineInputFactory {
	internal static (Button promptButton, TextMeshProUGUI valueLabel) CreatePrompt(
		Transform parent,
		string promptTitle,
		string placeholder,
		string initialValue,
		Action<string> onSubmitted,
		float height,
		bool multiLine,
		bool markdown,
		Action<string> onValueChanged,
		bool unlockCursorWhenFocused,
		Func<bool> focusValidator
	) {
		bool isMulti = multiLine || markdown;
		float resolvedHeight = ResolveFieldHeight(height, isMulti);

		GameObject field = UiPrimitives.CreateChild(
			parent, "PromptField", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
		Image background = UiPrimitives.ConfigureSlicedImage(
			field.GetComponent<Image>(), ScreenAssets.FramedWell, Color.white);
		ConfigureInputFieldLayout(field.GetComponent<LayoutElement>(), isMulti, height, resolvedHeight);

		ScreenPromptField promptField = field.AddComponent<ScreenPromptField>();
		promptField.Placeholder = placeholder ?? string.Empty;

		Action<string> inlineChanged = BuildPromptChangeHandler(promptField, onValueChanged);
		Action<string> inlineSubmitted = BuildPromptSubmitHandler(promptField, onSubmitted);

		ScreenInlineInput inlineInput = ScreenInlineVisualFactory.AttachInlineElements(
			field,
			placeholder ?? string.Empty,
			initialValue,
			inlineChanged,
			inlineSubmitted,
			resolvedHeight,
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
			() => HandlePromptClick(promptField, inlineInput, promptTitle, placeholder, isMulti, markdown, onValueChanged, onSubmitted)
		);

		return (promptButton, valueLabel);
	}

	internal static ScreenInlineInput CreateInlineInput(
		Transform parent,
		string placeholder,
		string initialValue,
		Action<string> onValueChanged,
		Action<string> onSubmitted,
		float height,
		float fontSize,
		bool unlockCursorWhenFocused,
		Func<bool> focusValidator,
		bool multiLine,
		bool markdown,
		bool showScrollbar
	) {
		bool isMulti = multiLine || markdown;
		float resolvedHeight = ResolveFieldHeight(height, isMulti);

		GameObject field = UiPrimitives.CreateChild(
			parent, "InlineInputField", typeof(RectTransform), typeof(Image), typeof(Selectable), typeof(LayoutElement));
		Image background = UiPrimitives.ConfigureSlicedImage(
			field.GetComponent<Image>(), ScreenAssets.FramedWell, Color.white, raycastTarget: true);
		ConfigureInputFieldLayout(field.GetComponent<LayoutElement>(), isMulti, height, resolvedHeight);

		Selectable selectable = field.GetComponent<Selectable>();
		selectable.navigation = UiPrimitives.NoNavigation;
		selectable.targetGraphic = background;
		selectable.colors = ScreenTheme.WellControlColors;

		return ScreenInlineVisualFactory.AttachInlineElements(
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

	private static float ResolveFieldHeight(float height, bool isMulti) {
		if (height > 0f) return height;
		return isMulti ? 104f : 34f;
	}

	private static Action<string> BuildPromptChangeHandler(ScreenPromptField promptField, Action<string> onValueChanged) {
		if (onValueChanged == null) return null;
		return changed => {
			if (promptField == null || !promptField.isActiveAndEnabled) return;
			promptField.SyncFromInline(changed);
			onValueChanged(promptField.CurrentValue);
		};
	}

	private static Action<string> BuildPromptSubmitHandler(ScreenPromptField promptField, Action<string> onSubmitted) {
		return submitted => {
			if (promptField == null || !promptField.isActiveAndEnabled) return;
			promptField.SyncFromInline(submitted);
			onSubmitted?.Invoke(promptField.CurrentValue);
		};
	}

	private static void HandlePromptClick(
		ScreenPromptField promptField,
		ScreenInlineInput inlineInput,
		string promptTitle,
		string placeholder,
		bool isMulti,
		bool markdown,
		Action<string> onValueChanged,
		Action<string> onSubmitted
	) {
		if (promptField == null || !promptField.isActiveAndEnabled) return;
		if (ScreenInputBuilder.PreferInlineInput) {
			if (!inlineInput.IsFocused) {
				inlineInput.Focus(selectAllOnFocus: !isMulti);
			}
			return;
		}
		TextPromptModal.Show(
			promptTitle ?? "Enter Value",
			promptField.CurrentValue,
			submitted => ApplyPromptModalSubmission(promptField, submitted, onValueChanged, onSubmitted),
			placeholder: placeholder ?? "Enter text...",
			multiLine: isMulti,
			markdown: markdown,
			owner: promptField);
	}

	private static void ApplyPromptModalSubmission(
		ScreenPromptField promptField,
		string submitted,
		Action<string> onValueChanged,
		Action<string> onSubmitted
	) {
		if (promptField == null || !promptField.isActiveAndEnabled) return;
		promptField.SetValue(submitted);
		onValueChanged?.Invoke(promptField.CurrentValue);
		onSubmitted?.Invoke(promptField.CurrentValue);
	}

	private static void ConfigureInputFieldLayout(LayoutElement layout, bool isMulti, float height, float resolvedHeight) {
		if (isMulti && height < 0f) {
			layout.minHeight = 96f;
			layout.flexibleWidth = 1f;
			layout.flexibleHeight = 1f;
		} else {
			UiPrimitives.SetFixedHeight(layout, resolvedHeight, flexibleWidth: 1f);
		}
	}
}

/// <summary>
/// Internal inline-input visual element assembly backing <see cref="ScreenInlineInputFactory"/>.
/// </summary>
internal static class ScreenInlineVisualFactory {
	internal static ScreenInlineInput AttachInlineElements(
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
			field.transform, "FocusBorder", ScreenAssets.FocusBorder, UiTheme.AccentOrange,
			raycastTarget: false, sliced: true);
		focusRing.enabled = false;

		RectTransform textViewport = UiPrimitives.CreateScrollViewport(
			field.transform, new Vector2(8f, 2f), new Vector2(-8f, -2f));
		textViewport.GetComponent<Image>().raycastTarget = false;

		var (activeLineRect, activeLineImg) = CreateActiveLineVisual(textViewport);
		RectTransform selectionRect = CreateSelectionVisual(textViewport);
		TextMeshProUGUI valueLabel = CreateInlineValueLabel(textViewport, fontSize);
		var (caretRect, caretImg) = CreateCaretVisual(textViewport);
		var (clearGo, clearBg) = CreateClearButton(field.transform, height);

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
			AttachInlineScrollbar(field.transform, inlineInput);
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

	private static (RectTransform rect, Image img) CreateActiveLineVisual(Transform textViewport) {
		GameObject activeLineGo = UiPrimitives.CreateChild(
			textViewport, "ActiveLine", typeof(RectTransform), typeof(Image));
		Image activeLineImg = UiPrimitives.ConfigureSlicedImage(
			activeLineGo.GetComponent<Image>(), ScreenAssets.FlatFill,
			new Color(1f, 1f, 1f, 0.055f), raycastTarget: false);
		activeLineImg.enabled = false;
		return (activeLineGo.GetComponent<RectTransform>(), activeLineImg);
	}

	private static RectTransform CreateSelectionVisual(Transform textViewport) {
		GameObject selectionGo = UiPrimitives.CreateChild(
			textViewport, "Selection", typeof(RectTransform), typeof(Image));
		UiPrimitives.ConfigureSlicedImage(
			selectionGo.GetComponent<Image>(), ScreenAssets.FlatFill,
			UiTheme.WithAlpha(UiTheme.AccentOrange, 0.30f), raycastTarget: false);
		RectTransform selectionRect = selectionGo.GetComponent<RectTransform>();
		selectionRect.anchorMin = new Vector2(0f, 0.15f);
		selectionRect.anchorMax = new Vector2(0f, 0.85f);
		selectionRect.pivot = new Vector2(0f, 0.5f);
		selectionRect.anchoredPosition = Vector2.zero;
		selectionRect.sizeDelta = Vector2.zero;
		selectionGo.SetActive(false);
		return selectionRect;
	}

	private static TextMeshProUGUI CreateInlineValueLabel(Transform textViewport, float fontSize) {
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
		return valueLabel;
	}

	private static (RectTransform rect, Image img) CreateCaretVisual(Transform textViewport) {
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
		return (caretRect, caretImg);
	}

	private static (GameObject go, Image bg) CreateClearButton(Transform fieldParent, float height) {
		float clearBtnSize = Mathf.Clamp(height - 10f, 16f, 22f);
		GameObject clearGo = UiPrimitives.CreateChild(
			fieldParent, "ClearBtn", typeof(RectTransform), typeof(Image), typeof(Button));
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
		return (clearGo, clearBg);
	}

	private static void AttachInlineScrollbar(Transform fieldTransform, ScreenInlineInput inlineInput) {
		Scrollbar scrollbar = UiPrimitives.CreateVerticalScrollbar(
			fieldTransform,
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
}

/// <summary>
/// Internal inline-rename slot builder backing <see cref="ScreenInputBuilder"/>.
/// </summary>
internal static class ScreenInlineRenameFactory {
	internal static ScreenInlineRename CreateInlineRename(
		Transform parent,
		Action<string> onCommit,
		string placeholder,
		float titleFontSize,
		float inputHeight,
		float inputFontSize,
		int maxLength,
		float buttonWidth,
		float buttonHeight,
		bool unlockCursorWhenFocused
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
		ScreenInlineInput input = ScreenInlineInputFactory.CreateInlineInput(
			parent,
			placeholder: placeholder,
			initialValue: string.Empty,
			onValueChanged: null,
			onSubmitted: value => controller?.Commit(value),
			height: inputHeight,
			fontSize: inputFontSize,
			unlockCursorWhenFocused: unlockCursorWhenFocused,
			focusValidator: null,
			multiLine: false,
			markdown: false,
			showScrollbar: false
		);
		input.MaxLength = maxLength;
		input.SubmitOnBlur = true;
		input.OnBlurred = () => controller?.Cancel();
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
