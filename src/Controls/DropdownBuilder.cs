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

		bool hasAnyIcon = HasAnyIcon(options);
		var (root, background, captionIcon, caption) = DropdownTemplateBuilder.CreateChrome(parent, height, hasAnyIcon);
		var (templateRect, itemLabel, itemIcon) = DropdownTemplateBuilder.CreateTemplate(root.transform, options.Count, hasAnyIcon);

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
	/// Returns <c>true</c> if at least one option carries a non-null icon sprite.
	/// </summary>
	private static bool HasAnyIcon(IReadOnlyList<(string label, Sprite icon)> options) {
		for (int i = 0; i < options.Count; i++) {
			if (options[i].icon != null) return true;
		}
		return false;
	}
}
