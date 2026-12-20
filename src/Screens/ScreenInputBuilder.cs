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
	) => ScreenDropdownBuilder.CreateDropdown(parent, options, onChanged, height, fontSize);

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
	) => ScreenInlineInputFactory.CreatePrompt(
		parent, promptTitle, placeholder, initialValue, onSubmitted,
		height, multiLine, markdown, onValueChanged, unlockCursorWhenFocused, focusValidator);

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
	) => ScreenInlineInputFactory.CreateInlineInput(
		parent, placeholder, initialValue, onValueChanged, onSubmitted,
		height, fontSize, unlockCursorWhenFocused, focusValidator, multiLine, markdown, showScrollbar);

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
	/// Closes any open <see cref="TMP_Dropdown"/> popups descended from <paramref name="root"/>.
	/// </summary>
	public static void DismissOpenDropdownsUnder(Transform root) =>
		ScreenDropdownBuilder.DismissOpenDropdownsUnder(root);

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
	) => ScreenInlineRenameFactory.CreateInlineRename(
		parent, onCommit, placeholder, titleFontSize, inputHeight, inputFontSize,
		maxLength, buttonWidth, buttonHeight, unlockCursorWhenFocused);
}
