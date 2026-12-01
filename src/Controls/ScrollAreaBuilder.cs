// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using UnityEngine;
using UnityEngine.UI;

namespace Stationeers.UiKit;

/// <summary>
/// Builds recessed vertical <see cref="ScrollRect"/> containers with sunken scrollbars
/// and animated top/bottom overflow fade cues.
/// </summary>
public static class ScrollAreaBuilder {
	/// <summary>
	/// Creates a recessed vertical scroll area using either a <see cref="VerticalLayoutGroup"/>
	/// or a fixed-column <see cref="GridLayoutGroup"/>.
	/// </summary>
	public static (ScrollRect scroll, RectTransform content, RectTransform viewport) Create(
		Transform parent,
		float height,
		bool useGrid = false,
		Vector2 cellSize = default,
		int columns = 6,
		bool flexibleHeight = false
	) {
		GameObject frame = UiPrimitives.CreateChild(
			parent, "ScrollArea",
			typeof(RectTransform), typeof(Image), typeof(ScrollRect), typeof(LayoutElement));

		UiPrimitives.ConfigureSlicedImage(frame.GetComponent<Image>(), UiAssets.RecessedSurface, Color.white);

		LayoutElement layoutElement = frame.GetComponent<LayoutElement>();
		if (flexibleHeight) {
			layoutElement.minHeight = 140f;
			layoutElement.preferredHeight = height;
			layoutElement.flexibleHeight = 1f;
		} else {
			UiPrimitives.SetFixedHeight(layoutElement, height);
		}
		layoutElement.flexibleWidth = 1f;

		RectTransform viewport = UiPrimitives.CreateScrollViewport(
			frame.transform, new Vector2(12f, 12f), new Vector2(-12f, -12f));

		GameObject contentObject = UiPrimitives.CreateChild(
			viewport, "Content", typeof(RectTransform), typeof(ContentSizeFitter));
		RectTransform content = UiPrimitives.AnchorTopStretch(contentObject.GetComponent<RectTransform>());

		if (useGrid) {
			GridLayoutGroup grid = contentObject.AddComponent<GridLayoutGroup>();
			grid.cellSize = cellSize == default ? new Vector2(73f, 54f) : cellSize;
			grid.spacing = new Vector2(8f, 8f);
			grid.padding = new RectOffset(0, 0, 0, 0);
			grid.childAlignment = TextAnchor.UpperCenter;
			grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
			grid.constraintCount = Mathf.Max(1, columns);
		} else {
			UiPrimitives.ConfigureVerticalLayout(
				contentObject.AddComponent<VerticalLayoutGroup>(),
				spacing: 8f,
				padding: new RectOffset(2, 2, 2, 2)
			);
		}

		ContentSizeFitter fitter = contentObject.GetComponent<ContentSizeFitter>();
		fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
		fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;

		Image topCue = CreateScrollCue(frame.transform, "TopScrollCue", UiAssets.TopScrollCue, isTop: true);
		Image bottomCue = CreateScrollCue(frame.transform, "BottomScrollCue", UiAssets.BottomScrollCue, isTop: false);

		Scrollbar scrollbar = CreateVerticalScrollbar(frame.transform, width: 8f, inset: 8f);
		ScrollRect scrollRect = UiPrimitives.ConfigureVerticalScrollRect(
			frame.GetComponent<ScrollRect>(), viewport, content, scrollbar, sensitivity: 32f);

		ScrollEdgeCues cues = frame.AddComponent<ScrollEdgeCues>();
		cues.ScrollRect = scrollRect;
		cues.TopCueImage = topCue;
		cues.BottomCueImage = bottomCue;

		ScrollGutterAutoLayout autoLayout = frame.AddComponent<ScrollGutterAutoLayout>();
		autoLayout.Scroll = scrollRect;
		autoLayout.CollapsedRightOffset = -12f;
		autoLayout.ExpandedRightOffset = -26f;

		return (scrollRect, content, viewport);
	}

	/// <summary>
	/// Creates a right-anchored vertical scrollbar styled with the modal scroll theme.
	/// </summary>
	internal static Scrollbar CreateVerticalScrollbar(Transform parent, float width, float inset) =>
		UiPrimitives.CreateVerticalScrollbar(
			parent, width, inset,
			UiAssets.ScrollbarTrack, Color.white,
			UiAssets.ScrollbarHandle, UiTheme.ScrollbarHandleColors
		);

	/// <summary>
	/// Creates an edge-anchored overflow fade overlay at the top or bottom of a scroll frame.
	/// </summary>
	private static Image CreateScrollCue(Transform parent, string name, Sprite sprite, bool isTop) {
		GameObject child = UiPrimitives.CreateChild(
			parent, name, typeof(RectTransform), typeof(Image), typeof(LayoutElement));
		child.GetComponent<LayoutElement>().ignoreLayout = true;

		RectTransform rect = child.GetComponent<RectTransform>();
		float anchorY = isTop ? 1f : 0f;
		rect.anchorMin = new Vector2(0f, anchorY);
		rect.anchorMax = new Vector2(1f, anchorY);
		rect.pivot = new Vector2(0.5f, anchorY);
		rect.offsetMin = isTop ? new Vector2(1f, -43f) : new Vector2(1f, 1f);
		rect.offsetMax = isTop ? new Vector2(-1f, -1f) : new Vector2(-1f, 43f);

		Image image = UiPrimitives.ConfigureSlicedImage(child.GetComponent<Image>(), sprite, Color.white, raycastTarget: false);
		image.enabled = false;
		return image;
	}
}
