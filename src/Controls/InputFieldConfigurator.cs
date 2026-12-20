// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using TMPro;
using UnityEngine;

namespace Stationeers.UiKit;

/// <summary>
/// Internal typography, caret, and placeholder configurator backing <see cref="InputFieldBuilder"/>.
/// </summary>
internal static class InputFieldConfigurator {
	private const float FontSize = 16f;

	internal static void ResetEvents(TMP_InputField input) {
		input.onValueChanged = new TMP_InputField.OnChangeEvent();
		input.onEndEdit = new TMP_InputField.SubmitEvent();
		input.onSubmit = new TMP_InputField.SubmitEvent();
		input.onSelect = new TMP_InputField.SelectionEvent();
		input.onDeselect = new TMP_InputField.SelectionEvent();
	}

	internal static void ConfigureField(TMP_InputField input, string placeholder, int characterLimit, bool multiLine) {
		TextAlignmentOptions alignment = multiLine ? TextAlignmentOptions.TopLeft : TextAlignmentOptions.MidlineLeft;
		float verticalPadding = multiLine ? 6f : 2f;

		input.characterLimit = Mathf.Max(0, characterLimit);
		input.lineType = multiLine ? TMP_InputField.LineType.MultiLineNewline : TMP_InputField.LineType.SingleLine;
		input.pointSize = FontSize;
		input.customCaretColor = true;
		input.caretColor = UiTheme.AccentOrange;
		input.caretWidth = 3;
		input.caretBlinkRate = 0.85f;
		input.selectionColor = UiTheme.WithAlpha(UiTheme.AccentOrange, 0.30f);

		if (input.GetComponent<InputCaretSpacer>() == null) {
			input.gameObject.AddComponent<InputCaretSpacer>();
		}

		// Keep a 4 px unclipped buffer via text.margin inside textViewport so padded carets
		// and selection highlights are never clipped by RectMask2D at column 0 or line 0.
		if (input.textViewport != null) {
			UiPrimitives.StretchFull(input.textViewport, paddingX: 8f, paddingY: verticalPadding);
		}
		if (input.textComponent != null) {
			ConfigureText(input.textComponent, UiTheme.TextPrimary, multiLine, alignment);
		}

		TMP_Text placeholderText = EnsurePlaceholder(input);
		if (placeholderText != null) {
			Color dimColor = new(UiTheme.TextMuted.r, UiTheme.TextMuted.g, UiTheme.TextMuted.b, 0.45f);
			placeholderText.text = placeholder ?? string.Empty;
			placeholderText.raycastTarget = false;
			ConfigureText(placeholderText, dimColor, multiLine, alignment);
			if (placeholderText.rectTransform != null) {
				UiPrimitives.StretchFull(placeholderText.rectTransform, paddingX: 0f, paddingY: 0f);
			}
			placeholderText.gameObject.SetActive(true);
			placeholderText.enabled = true;
		}

		input.ForceLabelUpdate();
	}

	private static TMP_Text EnsurePlaceholder(TMP_InputField input) {
		if (input.placeholder is TMP_Text existing) {
			return existing;
		}

		Transform parent = input.textViewport != null ? input.textViewport : input.transform;
		GameObject go = UiPrimitives.CreateChild(parent, "Placeholder", typeof(RectTransform), typeof(TextMeshProUGUI));
		go.transform.SetAsFirstSibling();

		TextMeshProUGUI created = go.GetComponent<TextMeshProUGUI>();
		if (input.textComponent != null) {
			created.font = input.textComponent.font;
			created.fontSharedMaterial = input.textComponent.fontSharedMaterial;
		}
		input.placeholder = created;
		return created;
	}

	private static void ConfigureText(TMP_Text text, Color color, bool multiLine, TextAlignmentOptions alignment) {
		text.fontSize = FontSize;
		text.enableAutoSizing = false;
		text.parseCtrlCharacters = false;
		text.margin = new Vector4(4f, 4f, 4f, 4f);
		text.color = color;
		text.enableWordWrapping = multiLine;
		text.alignment = alignment;
		text.characterSpacing = 0.6f;
		text.lineSpacing = multiLine ? 34f : 0f;
	}
}
