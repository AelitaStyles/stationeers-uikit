// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using UnityEngine;
using UnityEngine.UI;

namespace Stationeers.UiKit;

/// <summary>
/// Internal implementation helpers backing <see cref="UiPrimitives"/> scroll, swatch, and media builders.
/// </summary>
internal static class UiPrimitiveMediaHelpers {
	internal static Image CreateColorSwatchCell(
		Transform parent,
		string name,
		Color swatchColor,
		Color borderColor,
		float height,
		float minWidth,
		Action onClick
	) {
		GameObject cell = UiPrimitives.CreateChild(
			parent, name, typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));

		LayoutElement layoutElement = cell.GetComponent<LayoutElement>();
		layoutElement.preferredHeight = height;
		layoutElement.minWidth = minWidth;
		layoutElement.flexibleWidth = 1f;

		Image border = cell.GetComponent<Image>();
		border.color = borderColor;

		UiPrimitives.CreateStretchedImage(
			cell.transform, "Fill", null, swatchColor,
			raycastTarget: false, sliced: false,
			offsetMin: new Vector2(2f, 2f), offsetMax: new Vector2(-2f, -2f));

		UiPrimitives.ConfigureButton(cell.GetComponent<Button>(), border, ColorBlock.defaultColorBlock, onClick);
		return border;
	}

	internal static (RectTransform slot, RectTransform imageRect, RawImage image) CreateAspectRawImageSlot(
		Transform parent,
		string name,
		float aspectRatio
	) {
		GameObject slotGo = UiPrimitives.CreateChild(parent, name + "Slot", typeof(RectTransform));
		RectTransform slot = slotGo.GetComponent<RectTransform>();
		slot.offsetMin = Vector2.zero;
		slot.offsetMax = Vector2.zero;

		GameObject imgGo = UiPrimitives.CreateChild(slotGo.transform, name, typeof(RectTransform), typeof(RawImage), typeof(AspectRatioFitter));
		RectTransform imgRect = imgGo.GetComponent<RectTransform>();
		UiPrimitives.StretchFull(imgRect);

		AspectRatioFitter arf = imgGo.GetComponent<AspectRatioFitter>();
		arf.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
		arf.aspectRatio = aspectRatio > 0.001f ? aspectRatio : 1f;

		RawImage img = imgGo.GetComponent<RawImage>();
		img.raycastTarget = false;
		return (slot, imgRect, img);
	}

	internal static void ApplyCoverUv(RawImage image, float viewAspect) {
		if (image == null || image.texture == null || image.texture.height <= 0) return;
		float texAspect = (float)image.texture.width / image.texture.height;
		var (x, y, w, h) = UiMediaLayout.ComputeCoverUv(viewAspect, texAspect);
		image.uvRect = new Rect(x, y, w, h);
	}
}

/// <summary>Internal vertical <see cref="ScrollRect"/> configuration helpers backing <see cref="UiPrimitives"/>.</summary>
internal static class UiPrimitiveScrollHelpers {
	internal static ScrollRect ConfigureVerticalScrollRect(
		ScrollRect scrollRect,
		RectTransform viewport,
		RectTransform content,
		Scrollbar scrollbar,
		float sensitivity,
		bool vertical
	) {
		scrollRect.viewport = viewport;
		scrollRect.content = content;
		scrollRect.horizontal = false;
		scrollRect.vertical = vertical;
		scrollRect.scrollSensitivity = sensitivity;
		scrollRect.movementType = ScrollRect.MovementType.Clamped;
		if (scrollbar != null) {
			scrollRect.verticalScrollbar = scrollbar;
			// AutoHideAndExpandViewport zeroes viewport offsets every frame and destroys padding.
			scrollRect.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
		}
		return scrollRect;
	}

	internal static float MeasurePreferredTextWidth(TMPro.TMP_Text label, string text, float padding, float fallbackCharFactor) {
		if (label == null) {
			return 0f;
		}
		string sample = text ?? label.text ?? string.Empty;
		if (sample.Length == 0) {
			return 0f;
		}
		float measured = label.font != null ? label.GetPreferredValues(sample).x : 0f;
		if (measured <= 0f) {
			measured = sample.Length * label.fontSize * fallbackCharFactor;
		}
		return Mathf.Ceil(measured) + padding;
	}

	internal static bool IsPointerOver(RectTransform rect) {
		if (rect == null || !rect.gameObject.activeInHierarchy) {
			return false;
		}
		Canvas canvas = rect.GetComponentInParent<Canvas>();
		Camera cam = null;
		if (canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay) {
			cam = canvas.worldCamera != null ? canvas.worldCamera : Camera.main;
		}
		return RectTransformUtility.RectangleContainsScreenPoint(rect, Input.mousePosition, cam);
	}

	internal static Scrollbar CreateVerticalScrollbar(
		Transform parent,
		float width,
		float inset,
		Sprite trackSprite,
		Color trackColor,
		Sprite handleSprite,
		ColorBlock handleColors
	) {
		GameObject bar = UiPrimitives.CreateChild(parent, "Scrollbar", typeof(RectTransform), typeof(Image), typeof(Scrollbar));
		RectTransform rect = bar.GetComponent<RectTransform>();
		rect.anchorMin = new Vector2(1f, 0f);
		rect.anchorMax = new Vector2(1f, 1f);
		rect.pivot = new Vector2(1f, 0.5f);
		rect.offsetMin = new Vector2(-width - inset, inset);
		rect.offsetMax = new Vector2(-inset, -inset);

		UiPrimitives.ConfigureSlicedImage(bar.GetComponent<Image>(), trackSprite, trackColor, raycastTarget: true);

		GameObject slidingArea = UiPrimitives.CreateChild(bar.transform, "SlidingArea", typeof(RectTransform));
		UiPrimitives.StretchFull(slidingArea.GetComponent<RectTransform>());

		Image handle = UiPrimitives.CreateStretchedImage(
			slidingArea.transform, "Handle", handleSprite, Color.white, raycastTarget: true);

		Scrollbar scrollbar = bar.GetComponent<Scrollbar>();
		scrollbar.navigation = UiPrimitives.NoNavigation;
		scrollbar.direction = Scrollbar.Direction.BottomToTop;
		scrollbar.handleRect = handle.rectTransform;
		scrollbar.targetGraphic = handle;
		scrollbar.colors = handleColors;
		return scrollbar;
	}
}
