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

	private float _lastValue = float.NaN;
	private bool _hasVariant;
	private ScreenVariant _lastVariant;

	/// <summary>
	/// Updates the gauge fill to a clamped 0-1 value, skipping layout writes when unchanged.
	/// </summary>
	public void SetValue(float normalizedValue) {
		if (Fill == null) return;
		float clamped = float.IsNaN(normalizedValue) ? 0f : Mathf.Clamp01(normalizedValue);
		if (!float.IsNaN(_lastValue) && Mathf.Abs(clamped - _lastValue) < 0.0005f) {
			return;
		}
		_lastValue = clamped;

		RectTransform rect = Fill.rectTransform;
		rect.anchorMin = Vector2.zero;
		rect.anchorMax = IsVertical ? new Vector2(1f, clamped) : new Vector2(clamped, 1f);
		rect.offsetMin = Vector2.zero;
		rect.offsetMax = Vector2.zero;
		Fill.enabled = clamped > 0.001f;
	}

	/// <summary>
	/// Updates the gauge fill colour to match <paramref name="variant"/>, skipping writes when unchanged.
	/// </summary>
	public void SetVariant(ScreenVariant variant) {
		if (Fill == null || (_hasVariant && _lastVariant == variant)) {
			return;
		}
		_hasVariant = true;
		_lastVariant = variant;
		Fill.color = ScreenTheme.GetVariantColors(variant).fill;
	}
}
