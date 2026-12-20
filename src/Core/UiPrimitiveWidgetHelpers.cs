// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using Assets.Scripts;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Stationeers.UiKit;

/// <summary>
/// Internal implementation helpers backing <see cref="UiPrimitives"/> widget, scroll, and media factories.
/// </summary>
internal static class UiPrimitiveWidgetHelpers {
	internal static bool IsHeadless => GameManager.IsBatchMode || Application.isBatchMode;

	internal static readonly Navigation NoNavigation = new() { mode = Navigation.Mode.None };

	internal static void ClearChildren(Transform parent) {
		if (parent == null) return;
		for (int i = parent.childCount - 1; i >= 0; i--) {
			Transform child = parent.GetChild(i);
			// Deactivate and detach before deferred Destroy so same-frame repopulation never flashes doubled rows.
			child.gameObject.SetActive(false);
			child.SetParent(null, worldPositionStays: false);
			UnityEngine.Object.Destroy(child.gameObject);
		}
	}

	internal static RectTransform CreateScrollViewport(Transform parent, Vector2 offsetMin, Vector2 offsetMax) {
		GameObject viewport = UiPrimitives.CreateChild(
			parent, "Viewport", typeof(RectTransform), typeof(RectMask2D), typeof(Image));
		viewport.GetComponent<Image>().color = Color.clear;
		return UiPrimitives.StretchFull(viewport.GetComponent<RectTransform>(), offsetMin, offsetMax);
	}

	internal static Image ConfigureSlicedImage(Image image, Sprite sprite, Color color, bool raycastTarget) {
		image.sprite = sprite;
		image.type = Image.Type.Sliced;
		image.color = color;
		image.raycastTarget = raycastTarget;
		return image;
	}

	internal static Image CreateStretchedImage(
		Transform parent,
		string name,
		Sprite sprite,
		Color color,
		bool raycastTarget,
		bool sliced,
		bool ignoreLayout,
		Vector2? offsetMin,
		Vector2? offsetMax
	) {
		GameObject child = ignoreLayout
			? UiPrimitives.CreateChild(parent, name, typeof(RectTransform), typeof(Image), typeof(LayoutElement))
			: UiPrimitives.CreateChild(parent, name, typeof(RectTransform), typeof(Image));

		if (ignoreLayout) {
			child.GetComponent<LayoutElement>().ignoreLayout = true;
		}

		UiPrimitives.StretchFull(child.GetComponent<RectTransform>(), offsetMin ?? Vector2.zero, offsetMax ?? Vector2.zero);
		Image image = child.GetComponent<Image>();
		image.sprite = sprite;
		if (sliced) {
			image.type = Image.Type.Sliced;
		}
		image.color = color;
		image.raycastTarget = raycastTarget;
		return image;
	}

	internal static Image AddFramedSurface(
		Transform parent,
		string shadowName,
		string backgroundName,
		Sprite backgroundSprite,
		Vector2 shadowOffsetMin,
		Vector2 shadowOffsetMax,
		float shadowAlpha,
		bool ignoreLayout
	) {
		CreateStretchedImage(
			parent, shadowName, UiAssets.WindowShadow,
			new Color(1f, 1f, 1f, shadowAlpha),
			raycastTarget: false, sliced: true, ignoreLayout: ignoreLayout,
			offsetMin: shadowOffsetMin, offsetMax: shadowOffsetMax
		);

		return CreateStretchedImage(
			parent, backgroundName, backgroundSprite, Color.white,
			raycastTarget: true, sliced: true, ignoreLayout: ignoreLayout,
			offsetMin: null, offsetMax: null
		);
	}

	internal static void SetTextIfChanged(TMP_Text label, string text) {
		if (label == null) return;
		string next = text ?? string.Empty;
		if (!string.Equals(label.text, next, StringComparison.Ordinal)) {
			label.text = next;
		}
	}

	internal static TextMeshProUGUI CreateLabel(
		Transform parent,
		string text,
		float fontSize,
		Color color,
		FontStyles style
	) {
		GameObject child = UiPrimitives.CreateChild(parent, "Label", typeof(RectTransform), typeof(TextMeshProUGUI));
		TextMeshProUGUI label = child.GetComponent<TextMeshProUGUI>();
		UiAssets.ApplyFont(label);
		label.text = text ?? string.Empty;
		label.fontSize = fontSize;
		label.color = color;
		label.fontStyle = style;
		label.alignment = TextAlignmentOptions.MidlineLeft;
		label.enableWordWrapping = true;
		return label;
	}

	internal static TextMeshProUGUI CreateCenteredLabel(
		Transform parent,
		string text,
		float fontSize,
		Color color,
		float paddingX,
		float paddingY,
		FontStyles style,
		float characterSpacing
	) {
		TextMeshProUGUI label = CreateLabel(parent, text, fontSize, color, style);
		label.characterSpacing = characterSpacing;
		label.alignment = TextAlignmentOptions.Center;
		label.raycastTarget = false;
		UiPrimitives.StretchFull(label.rectTransform, paddingX, paddingY);
		return label;
	}

	internal static Button ConfigureButton(Button button, Graphic targetGraphic, ColorBlock colors, Action onClick) {
		button.navigation = UiPrimitives.NoNavigation;
		button.targetGraphic = targetGraphic;
		button.colors = colors;
		if (onClick != null) {
			button.onClick.AddListener(onClick.Invoke);
		}
		return button;
	}
}
