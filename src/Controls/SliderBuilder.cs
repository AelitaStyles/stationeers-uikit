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
	private const float HandleWidth = 10f;
	private const float HandleHeight = 20f;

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

		GameObject track = UiPrimitives.CreateChild(sliderRoot.transform, "Background", typeof(RectTransform), typeof(Image));
		RectTransform trackRect = track.GetComponent<RectTransform>();
		trackRect.anchorMin = new Vector2(0f, 0.5f);
		trackRect.anchorMax = new Vector2(1f, 0.5f);
		trackRect.pivot = new Vector2(0.5f, 0.5f);
		trackRect.sizeDelta = new Vector2(0f, 6f);
		trackRect.anchoredPosition = Vector2.zero;
		UiPrimitives.ConfigureSlicedImage(track.GetComponent<Image>(), UiAssets.SliderTrack, Color.white, raycastTarget: true);

		GameObject fillArea = UiPrimitives.CreateChild(sliderRoot.transform, "FillArea", typeof(RectTransform));
		RectTransform fillAreaRect = fillArea.GetComponent<RectTransform>();
		fillAreaRect.anchorMin = new Vector2(0f, 0.5f);
		fillAreaRect.anchorMax = new Vector2(1f, 0.5f);
		fillAreaRect.pivot = new Vector2(0.5f, 0.5f);
		fillAreaRect.offsetMin = new Vector2(0f, -3f);
		fillAreaRect.offsetMax = new Vector2(0f, 3f);

		GameObject fill = UiPrimitives.CreateChild(fillArea.transform, "Fill", typeof(RectTransform), typeof(Image));
		RectTransform fillRect = fill.GetComponent<RectTransform>();
		fillRect.anchorMin = new Vector2(0f, 0f);
		fillRect.anchorMax = new Vector2(0f, 1f);
		fillRect.offsetMin = Vector2.zero;
		fillRect.offsetMax = Vector2.zero;
		UiPrimitives.ConfigureSlicedImage(fill.GetComponent<Image>(), UiAssets.SliderFill, UiTheme.AccentOrange, raycastTarget: false);

		// Inset the slide area by half the handle width so the pill stays flush at both ends,
		// and lock its height to HandleHeight since Slider.UpdateVisuals stretches handleRect vertically.
		GameObject handleArea = UiPrimitives.CreateChild(sliderRoot.transform, "HandleSlideArea", typeof(RectTransform));
		RectTransform handleAreaRect = handleArea.GetComponent<RectTransform>();
		handleAreaRect.anchorMin = new Vector2(0f, 0.5f);
		handleAreaRect.anchorMax = new Vector2(1f, 0.5f);
		handleAreaRect.pivot = new Vector2(0.5f, 0.5f);
		handleAreaRect.offsetMin = new Vector2(HandleWidth * 0.5f, -HandleHeight * 0.5f);
		handleAreaRect.offsetMax = new Vector2(-HandleWidth * 0.5f, HandleHeight * 0.5f);

		GameObject handle = UiPrimitives.CreateChild(handleArea.transform, "Handle", typeof(RectTransform), typeof(Image));
		RectTransform handleRect = handle.GetComponent<RectTransform>();
		handleRect.anchorMin = new Vector2(0f, 0f);
		handleRect.anchorMax = new Vector2(0f, 1f);
		handleRect.pivot = new Vector2(0.5f, 0.5f);
		handleRect.sizeDelta = new Vector2(HandleWidth, 0f);
		handleRect.anchoredPosition = Vector2.zero;
		Image handleImage = UiPrimitives.ConfigureSlicedImage(
			handle.GetComponent<Image>(), UiAssets.SliderHandle, Color.white, raycastTarget: true);

		GameObject valuePill = UiPrimitives.CreateChild(
			container.transform, "ValuePill",
			typeof(RectTransform), typeof(Image), typeof(LayoutElement));
		UiPrimitives.ConfigureSlicedImage(valuePill.GetComponent<Image>(), UiAssets.SliderValuePill, Color.white, raycastTarget: false);
		UiPrimitives.SetFixedSize(valuePill.GetComponent<LayoutElement>(), valuePillWidth, 24f);

		Func<float, string> formatter = formatValue ?? (v => wholeNumbers ? Mathf.RoundToInt(v).ToString() : $"{v:0.00}");
		float clampedInitial = float.IsNaN(initialValue) ? minValue : Mathf.Clamp(initialValue, minValue, maxValue);
		TextMeshProUGUI valueLabel = UiPrimitives.CreateLabel(valuePill.transform, string.Empty, 13f, UiTheme.TextPrimary);
		valueLabel.alignment = TextAlignmentOptions.Center;
		valueLabel.enableWordWrapping = false;
		valueLabel.raycastTarget = false;
		UiPrimitives.StretchFull(valueLabel.rectTransform, paddingX: 4f, paddingY: 0f);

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
