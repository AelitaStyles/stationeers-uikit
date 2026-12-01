// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using Assets.Scripts.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Stationeers.UiKit;

/// <summary>
/// Builds <see cref="TMP_InputField"/> controls by cloning Stationeers' live
/// <see cref="InputWindow"/> prefabs so caret rendering and clipboard paste work reliably.
/// </summary>
public static class InputFieldBuilder {
	private const float FontSize = 16f;

	/// <summary>
	/// Creates a single-line or multi-line text input cloned from <see cref="InputWindow.Instance"/>.
	/// </summary>
	/// <exception cref="InvalidOperationException">
	/// Thrown if <see cref="InputWindow.Instance"/> or the requested input prefab is not available.
	/// </exception>
	public static TMP_InputField Create(
		Transform parent,
		string placeholder,
		int characterLimit,
		float height = 40f,
		bool multiLine = false
	) {
		if (InputWindow.Instance == null) {
			throw new InvalidOperationException("Cannot create input field: InputWindow.Instance is not available.");
		}

		TMP_InputField source = multiLine
			? InputWindow.Instance._multiLineInputField
			: InputWindow.Instance._singleLineInputField;
		if (source == null) {
			string kind = multiLine ? "multi-line" : "single-line";
			throw new InvalidOperationException($"Cannot create input field: InputWindow.Instance has no {kind} prefab.");
		}

		GameObject clone = UnityEngine.Object.Instantiate(source.gameObject, parent, false);
		clone.name = multiLine ? "MultiLineInput" : "SingleLineInput";
		clone.SetActive(true);

		TMP_InputField input = clone.GetComponent<TMP_InputField>();
		ResetEvents(input);
		input.interactable = true;
		input.contentType = TMP_InputField.ContentType.Standard;
		input.text = string.Empty;

		// Disable inherited TranslucentImage/Image on the root so backdrop blur does not bleed through.
		foreach (Image existing in clone.GetComponentsInChildren<Image>(true)) {
			if (existing.gameObject == clone || existing == input.targetGraphic) {
				existing.enabled = false;
			}
		}

		Image background = UiPrimitives.CreateStretchedImage(
			clone.transform, "CleanInputBg", UiAssets.RecessedSurface, Color.white, raycastTarget: true);
		background.transform.SetAsFirstSibling();
		input.targetGraphic = background;

		ConfigureField(input, placeholder, characterLimit, multiLine);

		if (!clone.TryGetComponent(out LayoutElement layoutElement)) {
			layoutElement = clone.AddComponent<LayoutElement>();
		}
		UiPrimitives.SetFixedHeight(layoutElement, height, flexibleWidth: 1f);

		return input;
	}

	/// <summary>
	/// Updates the dim placeholder text on an existing <see cref="TMP_InputField"/>.
	/// </summary>
	public static void SetPlaceholder(TMP_InputField input, string placeholder) {
		if (input != null && input.placeholder is TMP_Text placeholderText && placeholderText != null) {
			placeholderText.text = placeholder ?? string.Empty;
		}
	}

	/// <summary>
	/// Attaches a monochrome magnifying-glass icon to the left side of a <see cref="TMP_InputField"/>
	/// and pads its text viewport so placeholder and typed text clear the icon cleanly.
	/// </summary>
	public static Image AttachSearchIcon(TMP_InputField input) {
		if (input == null) return null;

		if (input.textViewport != null) {
			Vector2 min = input.textViewport.offsetMin;
			input.textViewport.offsetMin = new Vector2(Mathf.Max(min.x, 30f), min.y);
		}

		return UiPrimitives.CreateAnchoredIcon(
			input.transform, "SearchIcon", anchorX: 0f, xOffset: 9f, size: 15f, UiAssets.SearchIcon, UiTheme.TextMuted);
	}

	/// <summary>
	/// Replaces inherited <see cref="InputWindow"/> UnityEvents with fresh instances so cloned inputs do not fire vanilla callbacks.
	/// </summary>
	private static void ResetEvents(TMP_InputField input) {
		input.onValueChanged = new TMP_InputField.OnChangeEvent();
		input.onEndEdit = new TMP_InputField.SubmitEvent();
		input.onSubmit = new TMP_InputField.SubmitEvent();
		input.onSelect = new TMP_InputField.SelectionEvent();
		input.onDeselect = new TMP_InputField.SelectionEvent();
	}

	/// <summary>
	/// Configures caret styling, viewport margins, text formatting, and placeholder on a cloned <see cref="TMP_InputField"/>.
	/// </summary>
	private static void ConfigureField(TMP_InputField input, string placeholder, int characterLimit, bool multiLine) {
		TextAlignmentOptions alignment = multiLine ? TextAlignmentOptions.TopLeft : TextAlignmentOptions.MidlineLeft;
		float verticalPadding = multiLine ? 6f : 2f;

		input.characterLimit = characterLimit;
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

	/// <summary>
	/// Returns the input's existing placeholder <see cref="TMP_Text"/>, creating one inside the text viewport if missing.
	/// </summary>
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

	/// <summary>
	/// Applies consistent typography, margins, and control-character parsing settings to input text and placeholder labels.
	/// </summary>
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
