// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Stationeers.UiKit;

/// <summary>
/// Internal visual-track, handle, and readout pill builder backing <see cref="SliderBuilder"/>.
/// </summary>
internal static class SliderTrackBuilder {
	private const float HandleWidth = 10f;
	private const float HandleHeight = 20f;

	internal static (RectTransform fillRect, RectTransform handleRect, Image handleImage) BuildTrackAndHandle(Transform sliderRoot) {
		GameObject track = UiPrimitives.CreateChild(sliderRoot, "Background", typeof(RectTransform), typeof(Image));
		RectTransform trackRect = track.GetComponent<RectTransform>();
		trackRect.anchorMin = new Vector2(0f, 0.5f);
		trackRect.anchorMax = new Vector2(1f, 0.5f);
		trackRect.pivot = new Vector2(0.5f, 0.5f);
		trackRect.sizeDelta = new Vector2(0f, 6f);
		trackRect.anchoredPosition = Vector2.zero;
		UiPrimitives.ConfigureSlicedImage(track.GetComponent<Image>(), UiAssets.SliderTrack, Color.white, raycastTarget: true);

		GameObject fillArea = UiPrimitives.CreateChild(sliderRoot, "FillArea", typeof(RectTransform));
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
		GameObject handleArea = UiPrimitives.CreateChild(sliderRoot, "HandleSlideArea", typeof(RectTransform));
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

		return (fillRect, handleRect, handleImage);
	}

	internal static TextMeshProUGUI BuildValuePill(Transform container, float valuePillWidth) {
		GameObject valuePill = UiPrimitives.CreateChild(
			container, "ValuePill",
			typeof(RectTransform), typeof(Image), typeof(LayoutElement));
		UiPrimitives.ConfigureSlicedImage(valuePill.GetComponent<Image>(), UiAssets.SliderValuePill, Color.white, raycastTarget: false);
		UiPrimitives.SetFixedSize(valuePill.GetComponent<LayoutElement>(), valuePillWidth, 24f);

		TextMeshProUGUI valueLabel = UiPrimitives.CreateLabel(valuePill.transform, string.Empty, 13f, UiTheme.TextPrimary);
		valueLabel.alignment = TextAlignmentOptions.Center;
		valueLabel.enableWordWrapping = false;
		valueLabel.raycastTarget = false;
		UiPrimitives.StretchFull(valueLabel.rectTransform, paddingX: 4f, paddingY: 0f);
		return valueLabel;
	}
}
