// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Stationeers.UiKit;

/// <summary>
/// Builds Stationeers Settings-style horizontal sliders with a recessed track,
/// orange active fill, vertical pill handle, and rounded value readout.
/// </summary>
public static class SliderBuilder {
	/// <summary>
	/// Creates a horizontal slider paired with a live numeric readout pill.
	/// </summary>
	public static (Slider slider, TextMeshProUGUI valueLabel) Create(
		Transform parent,
		float minValue,
		float maxValue,
		float initialValue,
		Action<float> onChanged,
		Func<float, string> formatValue = null,
		bool wholeNumbers = false,
		float height = 28f,
		float valuePillWidth = 58f
	) {
		GameObject container = UiPrimitives.CreateChild(
			parent, "SliderControl",
			typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
		UiPrimitives.ConfigureHorizontalLayout(container.GetComponent<HorizontalLayoutGroup>(), spacing: 10f);
		UiPrimitives.SetFixedHeight(container.GetComponent<LayoutElement>(), height, flexibleWidth: 1f);

		GameObject sliderRoot = UiPrimitives.CreateChild(
			container.transform, "Slider",
			typeof(RectTransform), typeof(Slider), typeof(LayoutElement));
		UiPrimitives.SetFixedHeight(sliderRoot.GetComponent<LayoutElement>(), height, flexibleWidth: 1f);

		var (fillRect, handleRect, handleImage) = SliderTrackBuilder.BuildTrackAndHandle(sliderRoot.transform);
		TextMeshProUGUI valueLabel = SliderTrackBuilder.BuildValuePill(container.transform, valuePillWidth);

		Func<float, string> formatter = formatValue ?? (v => wholeNumbers ? Mathf.RoundToInt(v).ToString() : $"{v:0.00}");
		float clampedInitial = float.IsNaN(initialValue) ? minValue : Mathf.Clamp(initialValue, minValue, maxValue);

		Slider slider = sliderRoot.GetComponent<Slider>();
		slider.navigation = UiPrimitives.NoNavigation;
		slider.direction = Slider.Direction.LeftToRight;
		slider.minValue = minValue;
		slider.maxValue = maxValue;
		slider.wholeNumbers = wholeNumbers;
		slider.fillRect = fillRect;
		slider.handleRect = handleRect;
		slider.targetGraphic = handleImage;
		slider.colors = UiTheme.SliderHandleColors;
		slider.SetValueWithoutNotify(clampedInitial);
		valueLabel.text = formatter(slider.value);

		slider.onValueChanged.AddListener(value => {
			UiAudio.PlaySliderTick();
			valueLabel.text = formatter(value);
			onChanged?.Invoke(value);
		});
		UiAudio.Attach(sliderRoot, playClick: false, playHover: true);

		return (slider, valueLabel);
	}
}
