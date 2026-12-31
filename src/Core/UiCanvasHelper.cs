// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using UnityEngine;
using UnityEngine.UI;

namespace Stationeers.UiKit;

/// <summary>
/// Shared <see cref="RenderMode.ScreenSpaceOverlay"/> canvas and vertical scroll-content builders
/// reused across modals, HUD prompts, banners, and WorldSpace screen lists.
/// </summary>
public static class UiCanvasHelper {
	/// <summary>
	/// Creates a <see cref="RenderMode.ScreenSpaceOverlay"/> <see cref="Canvas"/> with optional
	/// <see cref="CanvasScaler"/> (1920x1080) and <see cref="GraphicRaycaster"/>.
	/// Returns <c>null</c> on headless servers.
	/// </summary>
	public static Canvas CreateOverlayCanvas(
		string name,
		int sortingOrder,
		Transform parent = null,
		bool dontDestroyOnLoad = false,
		bool addScaler = true,
		bool addRaycaster = false,
		bool enableTexCoord1 = false
	) {
		if (UiPrimitives.IsHeadless) {
			return null;
		}
		GameObject canvasGo = new(name, typeof(RectTransform), typeof(Canvas));
		if (parent != null) {
			canvasGo.transform.SetParent(parent, worldPositionStays: false);
		}
		if (dontDestroyOnLoad) {
			Object.DontDestroyOnLoad(canvasGo);
		}

		Canvas canvas = canvasGo.GetComponent<Canvas>();
		canvas.renderMode = RenderMode.ScreenSpaceOverlay;
		canvas.sortingOrder = sortingOrder;
		if (enableTexCoord1) {
			canvas.additionalShaderChannels |= AdditionalCanvasShaderChannels.TexCoord1;
		}

		if (addScaler) {
			CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
			scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
			scaler.referenceResolution = new Vector2(1920f, 1080f);
			scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
			scaler.matchWidthOrHeight = 0.5f;
		}
		if (addRaycaster) {
			canvasGo.AddComponent<GraphicRaycaster>();
		}
		return canvas;
	}

	/// <summary>
	/// Creates a top-stretched vertical scroll content container with <see cref="VerticalLayoutGroup"/>
	/// and preferred-height <see cref="ContentSizeFitter"/> inside <paramref name="viewport"/>.
	/// </summary>
	public static RectTransform CreateVerticalScrollContent(
		RectTransform viewport,
		float spacing = 8f,
		RectOffset padding = null
	) {
		GameObject contentObject = UiPrimitives.CreateChild(
			viewport, "Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
		RectTransform content = UiPrimitives.AnchorTopStretch(contentObject.GetComponent<RectTransform>());
		UiPrimitives.ConfigureVerticalLayout(
			contentObject.GetComponent<VerticalLayoutGroup>(),
			spacing: spacing,
			padding: padding ?? new RectOffset(0, 0, 0, 0)
		);
		ContentSizeFitter fitter = contentObject.GetComponent<ContentSizeFitter>();
		fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
		fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
		return content;
	}
}
