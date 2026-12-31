// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Stationeers.UiKit;

/// <summary>
/// Low-level uGUI helpers shared by control builders to cut down on repetitive
/// <see cref="RectTransform"/>, <see cref="Image"/>, and <see cref="LayoutElement"/> setup.
/// </summary>
public static class UiPrimitives {
	/// <summary>
	/// <c>true</c> when running on a headless/dedicated server where visuals, cameras, and input modals must not run.
	/// </summary>
	public static bool IsHeadless => UiPrimitiveWidgetHelpers.IsHeadless;

	/// <summary>
	/// Disabled uGUI <see cref="Navigation"/> preset so buttons, toggles, and scrollbars do not
	/// stay stuck in the Selected visual state after pointer clicks or drags.
	/// </summary>
	public static readonly Navigation NoNavigation = UiPrimitiveWidgetHelpers.NoNavigation;

	/// <summary>
	/// Creates a child <see cref="GameObject"/> parented to <paramref name="parent"/> in local space.
	/// </summary>
	public static GameObject CreateChild(Transform parent, string name, params Type[] components) {
		GameObject child = new(name, components);
		child.transform.SetParent(parent, false);
		return child;
	}

	/// <summary>
	/// Destroys all child <see cref="GameObject"/>s under <paramref name="parent"/>.
	/// </summary>
	public static void ClearChildren(Transform parent) => UiPrimitiveWidgetHelpers.ClearChildren(parent);

	/// <summary>
	/// Adds a flexible horizontal spacer inside a row layout.
	/// </summary>
	public static GameObject AddFlexSpacer(Transform parent, string name = "Spacer") {
		GameObject spacer = CreateChild(parent, name, typeof(RectTransform), typeof(LayoutElement));
		spacer.GetComponent<LayoutElement>().flexibleWidth = 1f;
		return spacer;
	}

	/// <summary>
	/// Stretches <paramref name="rectTransform"/> to fill its parent with zero inset.
	/// </summary>
	public static RectTransform StretchFull(RectTransform rectTransform) =>
		StretchFull(rectTransform, Vector2.zero, Vector2.zero);

	/// <summary>
	/// Stretches <paramref name="rectTransform"/> to fill its parent with symmetric padding.
	/// </summary>
	public static RectTransform StretchFull(RectTransform rectTransform, float paddingX, float paddingY) =>
		StretchFull(rectTransform, new Vector2(paddingX, paddingY), new Vector2(-paddingX, -paddingY));

	/// <summary>
	/// Stretches <paramref name="rectTransform"/> to fill its parent with explicit edge offsets.
	/// </summary>
	public static RectTransform StretchFull(RectTransform rectTransform, Vector2 offsetMin, Vector2 offsetMax) {
		rectTransform.anchorMin = Vector2.zero;
		rectTransform.anchorMax = Vector2.one;
		rectTransform.offsetMin = offsetMin;
		rectTransform.offsetMax = offsetMax;
		return rectTransform;
	}

	/// <summary>
	/// Anchors <paramref name="rectTransform"/> to the top edge of its parent, stretching horizontally.
	/// </summary>
	public static RectTransform AnchorTopStretch(RectTransform rectTransform, float height = 0f) {
		rectTransform.anchorMin = new Vector2(0f, 1f);
		rectTransform.anchorMax = new Vector2(1f, 1f);
		rectTransform.pivot = new Vector2(0.5f, 1f);
		rectTransform.anchoredPosition = Vector2.zero;
		rectTransform.sizeDelta = new Vector2(0f, height);
		return rectTransform;
	}

	/// <summary>
	/// Creates a <see cref="RectMask2D"/> viewport child stretched with the given offsets.
	/// </summary>
	public static RectTransform CreateScrollViewport(Transform parent, Vector2 offsetMin, Vector2 offsetMax) =>
		UiPrimitiveWidgetHelpers.CreateScrollViewport(parent, offsetMin, offsetMax);

	/// <summary>
	/// Configures an <see cref="Image"/> as a 9-sliced sprite with the given tint and raycast setting.
	/// </summary>
	public static Image ConfigureSlicedImage(Image image, Sprite sprite, Color color, bool raycastTarget = true) =>
		UiPrimitiveWidgetHelpers.ConfigureSlicedImage(image, sprite, color, raycastTarget);

	/// <summary>
	/// Creates a child <see cref="Image"/> stretched across <paramref name="parent"/>.
	/// </summary>
	public static Image CreateStretchedImage(
		Transform parent,
		string name,
		Sprite sprite,
		Color color,
		bool raycastTarget = false,
		bool sliced = true,
		bool ignoreLayout = false,
		Vector2? offsetMin = null,
		Vector2? offsetMax = null
	) => UiPrimitiveWidgetHelpers.CreateStretchedImage(
		parent, name, sprite, color, raycastTarget, sliced, ignoreLayout, offsetMin, offsetMax);

	/// <summary>
	/// Adds a soft drop shadow (sibling 0) and 9-sliced background (sibling 1) to a parent that
	/// intentionally has no <see cref="Image"/>, keeping the shadow behind the panel in uGUI draw order.
	/// </summary>
	public static Image AddFramedSurface(
		Transform parent,
		string shadowName,
		string backgroundName,
		Sprite backgroundSprite,
		Vector2 shadowOffsetMin,
		Vector2 shadowOffsetMax,
		float shadowAlpha,
		bool ignoreLayout
	) => UiPrimitiveWidgetHelpers.AddFramedSurface(
		parent, shadowName, backgroundName, backgroundSprite,
		shadowOffsetMin, shadowOffsetMax, shadowAlpha, ignoreLayout);

	/// <summary>
	/// Locks a <see cref="LayoutElement"/> to a fixed width with optional flexible height.
	/// </summary>
	public static LayoutElement SetFixedWidth(LayoutElement layoutElement, float width, float? flexibleHeight = null) {
		layoutElement.preferredWidth = width;
		layoutElement.minWidth = width;
		layoutElement.flexibleWidth = 0f;
		if (flexibleHeight.HasValue) {
			layoutElement.flexibleHeight = flexibleHeight.Value;
		}
		return layoutElement;
	}

	/// <summary>
	/// Locks a <see cref="GameObject"/>'s <see cref="LayoutElement"/> (adding one if missing) to a fixed width.
	/// </summary>
	public static LayoutElement SetFixedWidth(GameObject target, float width, float? flexibleHeight = null) =>
		SetFixedWidth(GetOrAddLayoutElement(target), width, flexibleHeight);

	/// <summary>
	/// Locks a <see cref="TMP_Text"/>'s <see cref="LayoutElement"/> (adding one if missing) to a fixed width.
	/// </summary>
	public static LayoutElement SetFixedWidth(TMP_Text target, float width, float? flexibleHeight = null) =>
		SetFixedWidth(GetOrAddLayoutElement(target.gameObject), width, flexibleHeight);

	/// <summary>
	/// Locks a <see cref="LayoutElement"/> to a fixed height with optional flexible width.
	/// </summary>
	public static LayoutElement SetFixedHeight(LayoutElement layoutElement, float height, float? flexibleWidth = null) {
		layoutElement.preferredHeight = height;
		layoutElement.minHeight = height;
		layoutElement.flexibleHeight = 0f;
		if (flexibleWidth.HasValue) {
			layoutElement.flexibleWidth = flexibleWidth.Value;
		}
		return layoutElement;
	}

	/// <summary>
	/// Locks a <see cref="GameObject"/>'s <see cref="LayoutElement"/> (adding one if missing) to a fixed height.
	/// </summary>
	public static LayoutElement SetFixedHeight(GameObject target, float height, float? flexibleWidth = null) =>
		SetFixedHeight(GetOrAddLayoutElement(target), height, flexibleWidth);

	/// <summary>
	/// Locks a <see cref="TMP_Text"/>'s <see cref="LayoutElement"/> (adding one if missing) to a fixed height.
	/// </summary>
	public static LayoutElement SetFixedHeight(TMP_Text target, float height, float? flexibleWidth = null) =>
		SetFixedHeight(GetOrAddLayoutElement(target.gameObject), height, flexibleWidth);

	/// <summary>
	/// Configures a <see cref="LayoutElement"/> with flexible width and optional minimum and preferred widths.
	/// </summary>
	public static LayoutElement SetFlexibleWidth(
		LayoutElement layoutElement,
		float flexibleWidth = 1f,
		float? minWidth = null,
		float? preferredWidth = null
	) {
		layoutElement.flexibleWidth = flexibleWidth;
		if (minWidth.HasValue) {
			layoutElement.minWidth = minWidth.Value;
		}
		if (preferredWidth.HasValue) {
			layoutElement.preferredWidth = preferredWidth.Value;
		}
		return layoutElement;
	}

	/// <summary>
	/// Configures a <see cref="GameObject"/>'s <see cref="LayoutElement"/> (adding one if missing) with flexible width.
	/// </summary>
	public static LayoutElement SetFlexibleWidth(
		GameObject target,
		float flexibleWidth = 1f,
		float? minWidth = null,
		float? preferredWidth = null
	) => SetFlexibleWidth(GetOrAddLayoutElement(target), flexibleWidth, minWidth, preferredWidth);

	/// <summary>
	/// Configures a <see cref="TMP_Text"/>'s <see cref="LayoutElement"/> (adding one if missing) with flexible width.
	/// </summary>
	public static LayoutElement SetFlexibleWidth(
		TMP_Text target,
		float flexibleWidth = 1f,
		float? minWidth = null,
		float? preferredWidth = null
	) => SetFlexibleWidth(GetOrAddLayoutElement(target.gameObject), flexibleWidth, minWidth, preferredWidth);

	/// <summary>
	/// Measures the rendered preferred width of <paramref name="label"/> (or <paramref name="text"/> when supplied)
	/// plus <paramref name="padding"/>, falling back to a character-count estimate if no font is bound.
	/// </summary>
	public static float MeasurePreferredTextWidth(
		TMP_Text label,
		string text = null,
		float padding = 4f,
		float fallbackCharFactor = 0.85f
	) => UiPrimitiveScrollHelpers.MeasurePreferredTextWidth(label, text, padding, fallbackCharFactor);

	/// <summary>
	/// Returns <c>true</c> when the mouse pointer currently lies inside <paramref name="rect"/> on its parent canvas.
	/// </summary>
	public static bool IsPointerOver(RectTransform rect) =>
		UiPrimitiveScrollHelpers.IsPointerOver(rect);

	/// <summary>
	/// Assigns <paramref name="text"/> to <paramref name="label"/> only when it differs from the
	/// current value, avoiding unnecessary TMP mesh rebuilds on polled UI.
	/// </summary>
	public static void SetTextIfChanged(TMP_Text label, string text) =>
		UiPrimitiveWidgetHelpers.SetTextIfChanged(label, text);

	/// <summary>
	/// Locks a <see cref="LayoutElement"/> to a fixed height and either a fixed width (when positive)
	/// or flexible width (when zero or negative).
	/// </summary>
	public static LayoutElement SetFixedSize(LayoutElement layoutElement, float width, float height) {
		SetFixedHeight(layoutElement, height);
		if (width > 0f) {
			layoutElement.preferredWidth = width;
			layoutElement.minWidth = width;
			layoutElement.flexibleWidth = 0f;
		} else {
			layoutElement.flexibleWidth = 1f;
		}
		return layoutElement;
	}

	/// <summary>
	/// Locks a <see cref="GameObject"/>'s <see cref="LayoutElement"/> (adding one if missing) to a fixed size.
	/// </summary>
	public static LayoutElement SetFixedSize(GameObject target, float width, float height) =>
		SetFixedSize(GetOrAddLayoutElement(target), width, height);

	/// <summary>
	/// Locks a <see cref="TMP_Text"/>'s <see cref="LayoutElement"/> (adding one if missing) to a fixed size.
	/// </summary>
	public static LayoutElement SetFixedSize(TMP_Text target, float width, float height) =>
		SetFixedSize(GetOrAddLayoutElement(target.gameObject), width, height);

	private static LayoutElement GetOrAddLayoutElement(GameObject target) {
		LayoutElement existing = target.GetComponent<LayoutElement>();
		return existing != null ? existing : target.AddComponent<LayoutElement>();
	}

	/// <summary>
	/// Creates a left-aligned <see cref="TextMeshProUGUI"/> label using Stationeers' active UI font.
	/// </summary>
	public static TextMeshProUGUI CreateLabel(
		Transform parent,
		string text,
		float fontSize,
		Color color,
		FontStyles style = FontStyles.Normal
	) => UiPrimitiveWidgetHelpers.CreateLabel(parent, text, fontSize, color, style);

	/// <summary>
	/// Creates a non-raycasted, centred <see cref="TextMeshProUGUI"/> label stretched inside its parent.
	/// </summary>
	public static TextMeshProUGUI CreateCenteredLabel(
		Transform parent,
		string text,
		float fontSize,
		Color color,
		float paddingX = 0f,
		float paddingY = 0f,
		FontStyles style = FontStyles.Normal,
		float characterSpacing = 0f
	) => UiPrimitiveWidgetHelpers.CreateCenteredLabel(
		parent, text, fontSize, color, paddingX, paddingY, style, characterSpacing);

	/// <summary>
	/// Wires a <see cref="Button"/> with disabled keyboard navigation, target graphic, state colours, and click handler.
	/// </summary>
	public static Button ConfigureButton(Button button, Graphic targetGraphic, ColorBlock colors, Action onClick) =>
		UiPrimitiveWidgetHelpers.ConfigureButton(button, targetGraphic, colors, onClick);

	/// <summary>
	/// Configures a <see cref="VerticalLayoutGroup"/> with child width/height control enabled.
	/// </summary>
	public static VerticalLayoutGroup ConfigureVerticalLayout(
		VerticalLayoutGroup layout,
		float spacing = 8f,
		RectOffset padding = null,
		bool expandHeight = false,
		TextAnchor alignment = TextAnchor.UpperLeft
	) {
		layout.spacing = spacing;
		if (padding != null) {
			layout.padding = padding;
		}
		layout.childControlWidth = true;
		layout.childControlHeight = true;
		layout.childForceExpandWidth = true;
		layout.childForceExpandHeight = expandHeight;
		layout.childAlignment = alignment;
		return layout;
	}

	/// <summary>
	/// Configures a <see cref="HorizontalLayoutGroup"/> with child width/height control enabled.
	/// </summary>
	public static HorizontalLayoutGroup ConfigureHorizontalLayout(
		HorizontalLayoutGroup layout,
		float spacing = 8f,
		RectOffset padding = null,
		bool expandWidth = false,
		bool expandHeight = false,
		TextAnchor alignment = TextAnchor.MiddleLeft
	) {
		layout.spacing = spacing;
		if (padding != null) {
			layout.padding = padding;
		}
		layout.childControlWidth = true;
		layout.childControlHeight = true;
		layout.childForceExpandWidth = expandWidth;
		layout.childForceExpandHeight = expandHeight;
		layout.childAlignment = alignment;
		return layout;
	}

	/// <summary>
	/// Configures a clamped vertical <see cref="ScrollRect"/> using <see cref="ScrollRect.ScrollbarVisibility.AutoHide"/>
	/// so viewport padding offsets are preserved.
	/// </summary>
	public static ScrollRect ConfigureVerticalScrollRect(
		ScrollRect scrollRect,
		RectTransform viewport,
		RectTransform content,
		Scrollbar scrollbar = null,
		float sensitivity = 32f,
		bool vertical = true
	) => UiPrimitiveScrollHelpers.ConfigureVerticalScrollRect(
		scrollRect, viewport, content, scrollbar, sensitivity, vertical);

	/// <summary>
	/// Creates a right-anchored vertical <see cref="Scrollbar"/> with the given track and thumb sprites.
	/// </summary>
	public static Scrollbar CreateVerticalScrollbar(
		Transform parent,
		float width,
		float inset,
		Sprite trackSprite,
		Color trackColor,
		Sprite handleSprite,
		ColorBlock handleColors
	) => UiPrimitiveScrollHelpers.CreateVerticalScrollbar(
		parent, width, inset, trackSprite, trackColor, handleSprite, handleColors);

	/// <summary>
	/// Creates a fixed-size, non-raycasted square icon participating in a layout group.
	/// </summary>
	public static Image CreateInlineIcon(
		Transform parent,
		string name,
		Sprite sprite,
		float size,
		Color color
	) {
		GameObject go = CreateChild(parent, name, typeof(RectTransform), typeof(Image), typeof(LayoutElement));
		SetFixedSize(go.GetComponent<LayoutElement>(), size, size);
		Image img = go.GetComponent<Image>();
		img.sprite = sprite;
		img.color = color;
		img.preserveAspect = true;
		img.raycastTarget = false;
		return img;
	}

	/// <summary>
	/// Creates a vertically centred, non-raycasted square icon anchored along the left (<c>0</c>)
	/// or right (<c>1</c>) edge of <paramref name="parent"/>.
	/// </summary>
	public static Image CreateAnchoredIcon(
		Transform parent,
		string name,
		float anchorX,
		float xOffset,
		float size,
		Sprite sprite,
		Color color
	) {
		GameObject child = CreateChild(parent, name, typeof(RectTransform), typeof(Image));
		RectTransform rect = child.GetComponent<RectTransform>();
		rect.anchorMin = new Vector2(anchorX, 0.5f);
		rect.anchorMax = new Vector2(anchorX, 0.5f);
		rect.pivot = new Vector2(anchorX, 0.5f);
		rect.anchoredPosition = new Vector2(xOffset, 0f);
		rect.sizeDelta = new Vector2(size, size);

		Image image = child.GetComponent<Image>();
		if (sprite != null) {
			image.sprite = sprite;
		}
		image.preserveAspect = true;
		image.color = color;
		image.raycastTarget = false;
		return image;
	}

	/// <summary>
	/// Creates a clickable colour swatch cell with a 2 px border frame and inset solid fill.
	/// </summary>
	public static Image CreateColorSwatchCell(
		Transform parent,
		string name,
		Color swatchColor,
		Color borderColor,
		float height,
		float minWidth,
		Action onClick
	) => UiPrimitiveMediaHelpers.CreateColorSwatchCell(
		parent, name, swatchColor, borderColor, height, minWidth, onClick);

	/// <summary>
	/// Creates a container slot with a child <see cref="RawImage"/> locked to <paramref name="aspectRatio"/>
	/// via <see cref="AspectRatioFitter"/> (<see cref="AspectRatioFitter.AspectMode.FitInParent"/>).
	/// Separating the slot from the image keeps icons undistorted on wide/tall consoles while
	/// allowing <c>localScale</c> animations on <c>imageRect</c> without fighting the fitter.
	/// </summary>
	public static (RectTransform slot, RectTransform imageRect, RawImage image) CreateAspectRawImageSlot(
		Transform parent,
		string name,
		float aspectRatio = 1f
	) => UiPrimitiveMediaHelpers.CreateAspectRawImageSlot(parent, name, aspectRatio);

	/// <summary>
	/// Applies Cover UV cropping to <paramref name="image"/> for a viewport of aspect ratio <paramref name="viewAspect"/>.
	/// </summary>
	public static void ApplyCoverUv(RawImage image, float viewAspect) =>
		UiPrimitiveMediaHelpers.ApplyCoverUv(image, viewAspect);
}
