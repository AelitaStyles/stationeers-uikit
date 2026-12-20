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
		InputFieldConfigurator.ResetEvents(input);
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

		InputFieldConfigurator.ConfigureField(input, placeholder, characterLimit, multiLine);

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
}
