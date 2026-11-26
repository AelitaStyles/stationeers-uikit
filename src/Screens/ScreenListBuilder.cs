// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Stationeers.UiKit;

/// <summary>
/// Builds sunken vertical scroll lists with page-proportional <c>▲</c> / <c>▼</c> crosshair step buttons
/// and selectable high-contrast list rows for in-game screens.
/// </summary>
public static class ScreenListBuilder {
	/// <summary>
	/// Creates a scroll list with a flat scrollbar and right-hand <c>▲</c> / <c>▼</c>
	/// step buttons for easy 3D crosshair scrolling.
	/// Pass <paramref name="showFrame"/> = <c>false</c> for a frameless reading pane, and
	/// <paramref name="autoHideStepButtons"/> = <c>true</c> to hide the step buttons when content fits without scrolling.
	/// </summary>
	public static (ScrollRect scroll, RectTransform content, Button stepUpButton, Button stepDownButton) Create(
		Transform parent,
		float height = -1f,
		bool showFrame = true,
		bool autoHideStepButtons = false
	) {
		GameObject wrapper = ScreenBuilder.CreateRow(parent, "ScrollList", height, spacing: 6f);

		GameObject well = UiPrimitives.CreateChild(
			wrapper.transform, "Well", typeof(RectTransform), typeof(Image), typeof(ScrollRect), typeof(LayoutElement));
		Image wellBg = well.GetComponent<Image>();
		if (showFrame) {
			UiPrimitives.ConfigureSlicedImage(wellBg, ScreenAssets.FramedWell, Color.white);
		} else {
			wellBg.color = Color.clear;
			wellBg.raycastTarget = true;
		}
		LayoutElement wellLayout = well.GetComponent<LayoutElement>();
		wellLayout.flexibleWidth = 1f;
		wellLayout.flexibleHeight = 1f;

		float pad = showFrame ? 6f : 0f;
		float rightInset = showFrame ? -16f : (autoHideStepButtons ? 0f : -12f);
		RectTransform viewport = UiPrimitives.CreateScrollViewport(
			well.transform, new Vector2(pad, pad), new Vector2(rightInset, -pad));

		GameObject contentObject = UiPrimitives.CreateChild(
			viewport, "Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
		RectTransform content = UiPrimitives.AnchorTopStretch(contentObject.GetComponent<RectTransform>());

		UiPrimitives.ConfigureVerticalLayout(
			contentObject.GetComponent<VerticalLayoutGroup>(),
			spacing: 4f,
			padding: new RectOffset(0, 0, 0, 0)
		);

		ContentSizeFitter fitter = contentObject.GetComponent<ContentSizeFitter>();
		fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
		fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;

		Scrollbar scrollbar = CreateFlatScrollbar(well.transform, width: 6f, inset: 4f);
		ScrollRect scroll = UiPrimitives.ConfigureVerticalScrollRect(
			well.GetComponent<ScrollRect>(), viewport, content, scrollbar, sensitivity: 28f);

		GameObject sideColumn = ScreenBuilder.CreateColumn(wrapper.transform, "StepButtons", width: 38f, spacing: 6f);
		Button stepUp = ScreenButtonBuilder.CreateIconButton(
			sideColumn.transform, "StepUp", ScreenAssets.ChevronUp, () => StepScroll(scroll, 1f));
		Button stepDown = ScreenButtonBuilder.CreateIconButton(
			sideColumn.transform, "StepDown", ScreenAssets.ChevronDown, () => StepScroll(scroll, -1f));

		if (autoHideStepButtons) {
			ScreenScrollStepAutoHide autoHide = wrapper.AddComponent<ScreenScrollStepAutoHide>();
			autoHide.Scroll = scroll;
			autoHide.StepColumn = sideColumn;
			autoHide.CollapseScrollbarGutter = !showFrame;
			sideColumn.SetActive(false);
		}

		return (scroll, content, stepUp, stepDown);
	}

	/// <summary>
	/// Creates a selectable high-contrast row inside a <see cref="Create"/> list content container.
	/// </summary>
	public static Button CreateItem(
		Transform listContent,
		string text,
		Action onClick,
		bool selected = false,
		float height = 32f
	) => CreateItemCore(listContent, text, onClick, selected, height, reserveIconSlot: false, out _);

	/// <summary>
	/// Creates a selectable high-contrast row with a left-aligned <see cref="Texture"/> icon thumbnail
	/// (for example a <see cref="Texture2D"/> icon). When <paramref name="icon"/> is <c>null</c>,
	/// the icon column is still reserved so text stays aligned with sibling icon rows.
	/// </summary>
	public static Button CreateItem(
		Transform listContent,
		string text,
		Texture icon,
		Action onClick,
		bool selected = false,
		float height = 32f,
		Color? iconColor = null
	) {
		Button button = CreateItemCore(listContent, text, onClick, selected, height, reserveIconSlot: true, out float iconBox);
		if (icon != null) {
			float aspect = icon.height > 0 ? (float)icon.width / icon.height : 1f;
			Vector2 fitted = FitIconSize(iconBox, aspect);
			GameObject iconGo = UiPrimitives.CreateChild(button.transform, "Icon", typeof(RectTransform), typeof(RawImage));
			ConfigureIconRect(iconGo.GetComponent<RectTransform>(), iconBox, fitted);

			RawImage rawImage = iconGo.GetComponent<RawImage>();
			rawImage.texture = icon;
			rawImage.color = iconColor ?? ScreenTheme.TextPrimary;
			rawImage.raycastTarget = false;
		}
		return button;
	}

	/// <summary>
	/// Creates a selectable high-contrast row with a left-aligned <see cref="Sprite"/> icon thumbnail
	/// (for example a vanilla <c>Thing.Thumbnail</c> sprite). When <paramref name="icon"/> is <c>null</c>,
	/// the icon column is still reserved so text stays aligned with sibling icon rows.
	/// </summary>
	public static Button CreateItem(
		Transform listContent,
		string text,
		Sprite icon,
		Action onClick,
		bool selected = false,
		float height = 32f,
		Color? iconColor = null
	) {
		Button button = CreateItemCore(listContent, text, onClick, selected, height, reserveIconSlot: true, out float iconBox);
		if (icon != null) {
			Rect sr = icon.rect;
			float aspect = sr.height > 0f ? sr.width / sr.height : 1f;
			Vector2 fitted = FitIconSize(iconBox, aspect);
			GameObject iconGo = UiPrimitives.CreateChild(button.transform, "Icon", typeof(RectTransform), typeof(Image));
			ConfigureIconRect(iconGo.GetComponent<RectTransform>(), iconBox, fitted);

			Image image = iconGo.GetComponent<Image>();
			image.sprite = icon;
			image.preserveAspect = true;
			image.color = iconColor ?? ScreenTheme.TextPrimary;
			image.raycastTarget = false;
		}
		return button;
	}

	private static Button CreateItemCore(
		Transform listContent,
		string text,
		Action onClick,
		bool selected,
		float height,
		bool reserveIconSlot,
		out float iconBox
	) {
		GameObject row = UiPrimitives.CreateChild(
			listContent, $"Item_{text}", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));

		Image background = UiPrimitives.ConfigureSlicedImage(
			row.GetComponent<Image>(), ScreenAssets.FlatFill, Color.white);

		Button button = UiPrimitives.ConfigureButton(
			row.GetComponent<Button>(),
			background,
			selected ? ScreenTheme.InteractiveColors(ScreenVariant.Success) : ScreenTheme.RowColors,
			onClick
		);

		UiPrimitives.SetFixedHeight(row.GetComponent<LayoutElement>(), height, flexibleWidth: 1f);

		iconBox = Mathf.Max(14f, height - 8f);
		float leftPad = reserveIconSlot ? 8f + iconBox + 8f : 10f;

		TextMeshProUGUI label = UiPrimitives.CreateLabel(
			row.transform, text, fontSize: 15f, color: ScreenTheme.TextPrimary, style: FontStyles.Bold);
		label.enableWordWrapping = false;
		label.overflowMode = TextOverflowModes.Ellipsis;
		label.raycastTarget = false;
		UiPrimitives.StretchFull(label.rectTransform, new Vector2(leftPad, 2f), new Vector2(-10f, -2f));

		return button;
	}

	private static Vector2 FitIconSize(float boxSize, float aspect) {
		if (aspect <= 0.001f || float.IsNaN(aspect) || float.IsInfinity(aspect)) {
			return new Vector2(boxSize, boxSize);
		}
		return aspect >= 1f
			? new Vector2(boxSize, boxSize / aspect)
			: new Vector2(boxSize * aspect, boxSize);
	}

	private static void ConfigureIconRect(RectTransform rect, float boxSize, Vector2 fittedSize) {
		rect.anchorMin = new Vector2(0f, 0.5f);
		rect.anchorMax = new Vector2(0f, 0.5f);
		rect.pivot = new Vector2(0.5f, 0.5f);
		rect.anchoredPosition = new Vector2(8f + boxSize * 0.5f, 0f);
		rect.sizeDelta = fittedSize;
	}

	/// <summary>
	/// Updates a list item row's selection state (slate when unselected, bright green when selected).
	/// </summary>
	public static void SetItemSelected(Button item, bool selected) {
		if (item == null) return;
		item.colors = selected
			? ScreenTheme.InteractiveColors(ScreenVariant.Success)
			: ScreenTheme.RowColors;
	}

	internal static Scrollbar CreateFlatScrollbar(Transform parent, float width, float inset) =>
		UiPrimitives.CreateVerticalScrollbar(
			parent, width, inset,
			ScreenAssets.FlatFill, ScreenTheme.ScrollbarTrack,
			ScreenAssets.FlatFill, ScreenTheme.ScrollbarHandleColors
		);

	private static void StepScroll(ScrollRect scroll, float direction) {
		if (scroll == null || scroll.content == null || scroll.viewport == null) return;
		float overflow = scroll.content.rect.height - scroll.viewport.rect.height;
		if (overflow <= 1f) return;

		float pageStep = Mathf.Clamp(scroll.viewport.rect.height * 0.75f / overflow, 0.05f, 1f);
		scroll.verticalNormalizedPosition = Mathf.Clamp01(scroll.verticalNormalizedPosition + direction * pageStep);
	}
}

/// <summary>
/// Shows or hides a <see cref="ScreenListBuilder"/> step-button column based on whether the scroll content overflows.
/// </summary>
internal sealed class ScreenScrollStepAutoHide : MonoBehaviour {
	public ScrollRect Scroll;
	public GameObject StepColumn;
	public bool CollapseScrollbarGutter;

	private float _lastContentHeight = -1f;
	private float _lastViewportHeight = -1f;
	private bool _lastScrollbarVisible;

	private void OnEnable() {
		_lastContentHeight = -1f;
		_lastViewportHeight = -1f;
		_lastScrollbarVisible = false;
	}

	private void LateUpdate() {
		if (Scroll == null || StepColumn == null || Scroll.content == null || Scroll.viewport == null) return;
		float contentH = Scroll.content.rect.height;
		float viewportH = Scroll.viewport.rect.height;
		bool scrollbarVisible = Scroll.verticalScrollbar != null && Scroll.verticalScrollbar.gameObject.activeSelf;
		if (Mathf.Approximately(contentH, _lastContentHeight)
			&& Mathf.Approximately(viewportH, _lastViewportHeight)
			&& scrollbarVisible == _lastScrollbarVisible) {
			return;
		}
		_lastContentHeight = contentH;
		_lastViewportHeight = viewportH;
		_lastScrollbarVisible = scrollbarVisible;

		bool needsScroll = viewportH > 1f && contentH > viewportH + 4f;
		if (StepColumn.activeSelf != needsScroll) {
			StepColumn.SetActive(needsScroll);
		}
		if (CollapseScrollbarGutter) {
			float targetRight = (needsScroll || scrollbarVisible) ? -12f : 0f;
			Vector2 max = Scroll.viewport.offsetMax;
			if (!Mathf.Approximately(max.x, targetRight)) {
				Scroll.viewport.offsetMax = new Vector2(targetRight, max.y);
			}
		}
	}
}
