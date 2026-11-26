// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Stationeers.UiKit;

/// <summary>
/// Handle for a horizontal or vertical pill gauge created by <see cref="ScreenDisplayBuilder.CreateGauge"/>.
/// Updates fill level and colour in-place.
/// </summary>
public sealed class ScreenGauge : MonoBehaviour {
	/// <summary>Fill graphic resized along the gauge axis.</summary>
	public Image Fill;

	/// <summary>Optional text overlay inside the gauge track.</summary>
	public TextMeshProUGUI Label;

	/// <summary>When <c>true</c>, fills bottom-to-top; otherwise fills left-to-right.</summary>
	public bool IsVertical;

	/// <summary>
	/// Updates the gauge fill to a clamped 0–1 value.
	/// </summary>
	public void SetValue(float normalizedValue) {
		if (Fill == null) return;
		float clamped = float.IsNaN(normalizedValue) ? 0f : Mathf.Clamp01(normalizedValue);
		RectTransform rect = Fill.rectTransform;

		rect.anchorMin = Vector2.zero;
		rect.anchorMax = IsVertical ? new Vector2(1f, clamped) : new Vector2(clamped, 1f);
		rect.offsetMin = Vector2.zero;
		rect.offsetMax = Vector2.zero;
		Fill.enabled = clamped > 0.001f;
	}

	/// <summary>
	/// Updates the gauge fill colour to match <paramref name="variant"/>.
	/// </summary>
	public void SetVariant(ScreenVariant variant) {
		if (Fill != null) {
			Fill.color = ScreenTheme.GetVariantColors(variant).fill;
		}
	}
}
