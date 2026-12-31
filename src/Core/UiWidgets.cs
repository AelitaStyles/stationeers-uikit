// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Stationeers.UiKit;

/// <summary>
/// Cohesive low-allocation uGUI polling helpers and single-line label builders.
/// </summary>
public static class UiWidgets {
	/// <summary>Assigns <paramref name="color"/> to <paramref name="graphic"/> only when it differs.</summary>
	public static void SetColorIfChanged(Graphic graphic, Color color) {
		if (graphic != null && graphic.color != color) {
			graphic.color = color;
		}
	}

	/// <summary>Toggles <paramref name="target"/> active state only when it differs.</summary>
	public static void SetActiveIfChanged(GameObject target, bool active) {
		if (target != null && target.activeSelf != active) {
			target.SetActive(active);
		}
	}

	/// <summary>Toggles <paramref name="target"/>'s GameObject active state only when it differs.</summary>
	public static void SetActiveIfChanged(Component target, bool active) {
		if (target != null) {
			SetActiveIfChanged(target.gameObject, active);
		}
	}

	/// <summary>Creates a single-line non-wrapping ellipsis label with explicit alignment.</summary>
	public static TextMeshProUGUI CreateSingleLineLabel(
		Transform parent,
		string text,
		float fontSize,
		Color color,
		FontStyles style = FontStyles.Normal,
		TextAlignmentOptions alignment = TextAlignmentOptions.MidlineLeft
	) {
		TextMeshProUGUI label = UiPrimitives.CreateLabel(parent, text, fontSize, color, style);
		label.alignment = alignment;
		label.enableWordWrapping = false;
		label.overflowMode = TextOverflowModes.Ellipsis;
		return label;
	}
}
