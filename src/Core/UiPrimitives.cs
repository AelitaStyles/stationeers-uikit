// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using Assets.Scripts;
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
	internal static bool IsHeadless => GameManager.IsBatchMode || Application.isBatchMode;

	/// <summary>
	/// Disabled uGUI <see cref="Navigation"/> preset so buttons, toggles, and scrollbars do not
	/// stay stuck in the Selected visual state after pointer clicks or drags.
	/// </summary>
	public static readonly Navigation NoNavigation = new() { mode = Navigation.Mode.None };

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
	public static void ClearChildren(Transform parent) {
		if (parent == null) return;
		for (int i = parent.childCount - 1; i >= 0; i--) {
			Transform child = parent.GetChild(i);
			// Deactivate and detach before deferred Destroy so same-frame repopulation never flashes doubled rows.
			child.gameObject.SetActive(false);
			child.SetParent(null, worldPositionStays: false);
			UnityEngine.Object.Destroy(child.gameObject);
		}
	}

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
	public static RectTransform CreateScrollViewport(Transform parent, Vector2 offsetMin, Vector2 offsetMax) {
		GameObject viewport = CreateChild(
			parent, "Viewport", typeof(RectTransform), typeof(RectMask2D), typeof(Image));
		viewport.GetComponent<Image>().color = Color.clear;
		return StretchFull(viewport.GetComponent<RectTransform>(), offsetMin, offsetMax);
	}

	/// <summary>
	/// Configures an <see cref="Image"/> as a 9-sliced sprite with the given tint and raycast setting.
	/// </summary>
	public static Image ConfigureSlicedImage(Image image, Sprite sprite, Color color, bool raycastTarget = true) {
		image.sprite = sprite;
		image.type = Image.Type.Sliced;
		image.color = color;
		image.raycastTarget = raycastTarget;
		return image;
	}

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
	) {
		GameObject child = ignoreLayout
			? CreateChild(parent, name, typeof(RectTransform), typeof(Image), typeof(LayoutElement))
			: CreateChild(parent, name, typeof(RectTransform), typeof(Image));

		if (ignoreLayout) {
			child.GetComponent<LayoutElement>().ignoreLayout = true;
		}

		StretchFull(child.GetComponent<RectTransform>(), offsetMin ?? Vector2.zero, offsetMax ?? Vector2.zero);
		Image image = child.GetComponent<Image>();
		image.sprite = sprite;
		if (sliced) {
			image.type = Image.Type.Sliced;
		}
		image.color = color;
		image.raycastTarget = raycastTarget;
		return image;
	}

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
	) {
		CreateStretchedImage(
			parent, shadowName, UiAssets.WindowShadow,
			new Color(1f, 1f, 1f, shadowAlpha),
			raycastTarget: false, sliced: true, ignoreLayout: ignoreLayout,
			offsetMin: shadowOffsetMin, offsetMax: shadowOffsetMax
		);

		return CreateStretchedImage(
			parent, backgroundName, backgroundSprite, Color.white,
			raycastTarget: true, sliced: true, ignoreLayout: ignoreLayout
		);
	}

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
	/// Assigns <paramref name="text"/> to <paramref name="label"/> only when it differs from the
	/// current value, avoiding unnecessary TMP mesh rebuilds on polled UI.
	/// </summary>
	public static void SetTextIfChanged(TMP_Text label, string text) {
		if (label == null) return;
		string next = text ?? string.Empty;
		if (!string.Equals(label.text, next, StringComparison.Ordinal)) {
			label.text = next;
		}
	}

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
	/// Creates a left-aligned <see cref="TextMeshProUGUI"/> label using Stationeers' active UI font.
	/// </summary>
	public static TextMeshProUGUI CreateLabel(
		Transform parent,
		string text,
		float fontSize,
		Color color,
		FontStyles style = FontStyles.Normal
	) {
		GameObject child = CreateChild(parent, "Label", typeof(RectTransform), typeof(TextMeshProUGUI));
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
	) {
		TextMeshProUGUI label = CreateLabel(parent, text, fontSize, color, style);
		label.characterSpacing = characterSpacing;
		label.alignment = TextAlignmentOptions.Center;
		label.raycastTarget = false;
		StretchFull(label.rectTransform, paddingX, paddingY);
		return label;
	}

	/// <summary>
	/// Wires a <see cref="Button"/> with disabled keyboard navigation, target graphic, state colours, and click handler.
	/// </summary>
	public static Button ConfigureButton(Button button, Graphic targetGraphic, ColorBlock colors, Action onClick) {
		button.navigation = NoNavigation;
		button.targetGraphic = targetGraphic;
		button.colors = colors;
		if (onClick != null) {
			button.onClick.AddListener(onClick.Invoke);
		}
		return button;
	}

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
	) {
		GameObject bar = CreateChild(parent, "Scrollbar", typeof(RectTransform), typeof(Image), typeof(Scrollbar));
		RectTransform rect = bar.GetComponent<RectTransform>();
		rect.anchorMin = new Vector2(1f, 0f);
		rect.anchorMax = new Vector2(1f, 1f);
		rect.pivot = new Vector2(1f, 0.5f);
		rect.offsetMin = new Vector2(-width - inset, inset);
		rect.offsetMax = new Vector2(-inset, -inset);

		ConfigureSlicedImage(bar.GetComponent<Image>(), trackSprite, trackColor, raycastTarget: true);

		GameObject slidingArea = CreateChild(bar.transform, "SlidingArea", typeof(RectTransform));
		StretchFull(slidingArea.GetComponent<RectTransform>());

		Image handle = CreateStretchedImage(
			slidingArea.transform, "Handle", handleSprite, Color.white, raycastTarget: true);

		Scrollbar scrollbar = bar.GetComponent<Scrollbar>();
		scrollbar.navigation = NoNavigation;
		scrollbar.direction = Scrollbar.Direction.BottomToTop;
		scrollbar.handleRect = handle.rectTransform;
		scrollbar.targetGraphic = handle;
		scrollbar.colors = handleColors;
		return scrollbar;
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
	internal static Image CreateColorSwatchCell(
		Transform parent,
		string name,
		Color swatchColor,
		Color borderColor,
		float height,
		float minWidth,
		Action onClick
	) {
		GameObject cell = CreateChild(
			parent, name, typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));

		LayoutElement layoutElement = cell.GetComponent<LayoutElement>();
		layoutElement.preferredHeight = height;
		layoutElement.minWidth = minWidth;
		layoutElement.flexibleWidth = 1f;

		Image border = cell.GetComponent<Image>();
		border.color = borderColor;

		CreateStretchedImage(
			cell.transform, "Fill", null, swatchColor,
			raycastTarget: false, sliced: false,
			offsetMin: new Vector2(2f, 2f), offsetMax: new Vector2(-2f, -2f));

		ConfigureButton(cell.GetComponent<Button>(), border, ColorBlock.defaultColorBlock, onClick);
		return border;
	}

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
	) {
		GameObject slotGo = CreateChild(parent, name + "Slot", typeof(RectTransform));
		RectTransform slot = slotGo.GetComponent<RectTransform>();
		slot.offsetMin = Vector2.zero;
		slot.offsetMax = Vector2.zero;

		GameObject imgGo = CreateChild(slotGo.transform, name, typeof(RectTransform), typeof(RawImage), typeof(AspectRatioFitter));
		RectTransform imgRect = imgGo.GetComponent<RectTransform>();
		StretchFull(imgRect);

		AspectRatioFitter arf = imgGo.GetComponent<AspectRatioFitter>();
		arf.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
		arf.aspectRatio = aspectRatio > 0.001f ? aspectRatio : 1f;

		RawImage img = imgGo.GetComponent<RawImage>();
		img.raycastTarget = false;
		return (slot, imgRect, img);
	}

	/// <summary>
	/// Applies Cover UV cropping to <paramref name="image"/> for a viewport of aspect ratio <paramref name="viewAspect"/>.
	/// </summary>
	public static void ApplyCoverUv(RawImage image, float viewAspect) {
		if (image == null || image.texture == null || image.texture.height <= 0) return;
		float texAspect = (float)image.texture.width / image.texture.height;
		var (x, y, w, h) = ScreenAspectClassifier.ComputeCoverUv(viewAspect, texAspect);
		image.uvRect = new Rect(x, y, w, h);
	}
}
