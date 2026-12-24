// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Stationeers.UiKit;

/// <summary>
/// Internal scroll-container and grid-layout helpers backing <see cref="ScreenListBuilder"/>.
/// </summary>
internal static class ScreenListScrollHelpers {
	internal static bool HandleScrollDelta(ScrollRect scroll, Vector2 scrollDelta, float stepPixels) {
		if (scroll == null || scrollDelta == Vector2.zero) {
			return false;
		}
		float contentHeight = scroll.content != null ? scroll.content.rect.height : 0f;
		float viewportHeight = scroll.viewport != null ? scroll.viewport.rect.height : 0f;
		float scrollable = contentHeight - viewportHeight;
		if (scrollable <= 1f) {
			return true;
		}
		scroll.verticalNormalizedPosition = Mathf.Clamp01(
			scroll.verticalNormalizedPosition + ((scrollDelta.y * stepPixels) / scrollable)
		);
		return true;
	}

	internal static (ScrollRect scroll, RectTransform content, Button stepUpButton, Button stepDownButton) Create(
		Transform parent,
		float height,
		bool showFrame,
		bool autoHideStepButtons,
		bool showStepButtons,
		float itemSpacing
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
		float expandedRight = showFrame ? -16f : -12f;
		RectTransform viewport = UiPrimitives.CreateScrollViewport(
			well.transform, new Vector2(pad, pad), new Vector2(-pad, -pad));

		GameObject contentObject = UiPrimitives.CreateChild(
			viewport, "Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
		RectTransform content = UiPrimitives.AnchorTopStretch(contentObject.GetComponent<RectTransform>());

		UiPrimitives.ConfigureVerticalLayout(
			contentObject.GetComponent<VerticalLayoutGroup>(),
			spacing: itemSpacing,
			padding: new RectOffset(0, 0, 0, 0)
		);

		ContentSizeFitter fitter = contentObject.GetComponent<ContentSizeFitter>();
		fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
		fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;

		Scrollbar scrollbar = CreateFlatScrollbar(well.transform, width: 6f, inset: 4f);
		ScrollRect scroll = UiPrimitives.ConfigureVerticalScrollRect(
			well.GetComponent<ScrollRect>(), viewport, content, scrollbar, sensitivity: 28f);

		Button stepUp = null;
		Button stepDown = null;
		GameObject sideColumn = null;
		if (showStepButtons) {
			sideColumn = ScreenBuilder.CreateColumn(wrapper.transform, "StepButtons", width: 38f, spacing: 6f);
			stepUp = ScreenButtonBuilder.CreateIconButton(
				sideColumn.transform, "StepUp", ScreenAssets.ChevronUp, () => StepScroll(scroll, 1f));
			stepDown = ScreenButtonBuilder.CreateIconButton(
				sideColumn.transform, "StepDown", ScreenAssets.ChevronDown, () => StepScroll(scroll, -1f));
		}

		ScrollGutterAutoLayout autoLayout = wrapper.AddComponent<ScrollGutterAutoLayout>();
		autoLayout.Scroll = scroll;
		autoLayout.CollapsedRightOffset = -pad;
		autoLayout.ExpandedRightOffset = expandedRight;
		if (showStepButtons && autoHideStepButtons) {
			autoLayout.StepColumn = sideColumn;
			sideColumn.SetActive(false);
		}

		return (scroll, content, stepUp, stepDown);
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
/// Internal multi-column grid layout helpers backing <see cref="ScreenListBuilder"/>.
/// </summary>
internal static class ScreenListGridHelpers {
	internal static void ScrollToChild(ScrollRect scroll, RectTransform target) {
		if (scroll == null || scroll.content == null || scroll.viewport == null || target == null || !target.gameObject.activeInHierarchy) {
			return;
		}

		float contentHeight = scroll.content.rect.height;
		float viewportHeight = scroll.viewport.rect.height;
		float scrollable = contentHeight - viewportHeight;
		if (scrollable <= 1f) {
			return;
		}

		Vector3 targetTopWorld = target.TransformPoint(new Vector3(0f, target.rect.yMax, 0f));
		Vector3 localPos = scroll.content.InverseTransformPoint(targetTopWorld);
		float distanceFromTop = scroll.content.rect.yMax - localPos.y;
		scroll.verticalNormalizedPosition = Mathf.Clamp01(1f - (distanceFromTop / scrollable));
	}

	internal static void PopulateTwoColumn<T>(
		Transform listContent,
		IReadOnlyList<T> items,
		Action<Transform, T> populateItem,
		List<GameObject> createdRows,
		float rowHeight,
		float spacing,
		string rowPrefix
	) {
		if (listContent == null || items == null || populateItem == null) {
			return;
		}
		for (int i = 0; i < items.Count; i += 2) {
			GameObject pairRow = ScreenBuilder.CreateRow(listContent, $"{rowPrefix}_{i}", height: rowHeight, spacing: spacing);
			createdRows?.Add(pairRow);
			populateItem(pairRow.transform, items[i]);
			if (i + 1 < items.Count) {
				populateItem(pairRow.transform, items[i + 1]);
			} else {
				GameObject spacer = UiPrimitives.CreateChild(pairRow.transform, "Spacer", typeof(RectTransform), typeof(LayoutElement));
				UiPrimitives.SetFixedHeight(spacer.GetComponent<LayoutElement>(), rowHeight, flexibleWidth: 1f);
			}
		}
	}

	internal static void CreateMultiColumnGrid<T>(
		Transform parent,
		IReadOnlyList<T> items,
		int columns,
		string rowPrefix,
		float rowHeight,
		float spacing,
		Action<Transform, T> renderCell,
		int maxItems,
		Predicate<T> isWide
	) {
		if (items == null || items.Count == 0 || renderCell == null) return;

		int cols = Math.Max(1, columns);
		int limit = Math.Min(items.Count, maxItems);
		if (isWide == null) {
			RenderGridRows(parent, items, limit, cols, rowPrefix, rowHeight, spacing, renderCell);
			return;
		}

		PartitionItems(items, limit, isWide, out List<T> compact, out List<T> wide);
		RenderGridRows(parent, compact, compact.Count, cols, rowPrefix, rowHeight, spacing, renderCell);
		for (int i = 0; i < wide.Count; i++) {
			GameObject row = ScreenBuilder.CreateRow(parent, $"{rowPrefix}_Wide_{i}", height: rowHeight, spacing: spacing);
			renderCell(row.transform, wide[i]);
		}
	}

	private static void RenderGridRows<T>(
		Transform parent,
		IReadOnlyList<T> items,
		int count,
		int cols,
		string rowPrefix,
		float rowHeight,
		float spacing,
		Action<Transform, T> renderCell
	) {
		for (int i = 0; i < count; i += cols) {
			GameObject row = ScreenBuilder.CreateRow(parent, $"{rowPrefix}_{i}", height: rowHeight, spacing: spacing);
			for (int c = 0; c < cols; c++) {
				if (i + c < count) {
					renderCell(row.transform, items[i + c]);
				} else {
					ScreenListBuilder.CreateGridSpacer(row.transform);
				}
			}
		}
	}

	private static void PartitionItems<T>(
		IReadOnlyList<T> items,
		int limit,
		Predicate<T> isWide,
		out List<T> compact,
		out List<T> wide
	) {
		compact = new List<T>(limit);
		wide = new List<T>();
		for (int i = 0; i < limit; i++) {
			T item = items[i];
			if (isWide(item)) {
				wide.Add(item);
			} else {
				compact.Add(item);
			}
		}
	}
}
