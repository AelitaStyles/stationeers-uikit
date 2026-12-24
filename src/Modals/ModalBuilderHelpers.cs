// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using UnityEngine;
using UnityEngine.UI;

namespace Stationeers.UiKit;

/// <summary>
/// Internal canvas and framed-panel construction helpers backing <see cref="ModalBuilder"/>.
/// </summary>
internal static class ModalBuilderHelpers {
	internal static Canvas CreateModalCanvas() {
		GameObject canvasGo = new(
			"StationeersUiKit_ModalCanvas",
			typeof(RectTransform),
			typeof(Canvas),
			typeof(CanvasScaler),
			typeof(GraphicRaycaster)
		);
		UnityEngine.Object.DontDestroyOnLoad(canvasGo);

		Canvas canvas = canvasGo.GetComponent<Canvas>();
		canvas.renderMode = RenderMode.ScreenSpaceOverlay;
		canvas.sortingOrder = 500;
		canvas.additionalShaderChannels |= AdditionalCanvasShaderChannels.TexCoord1;

		CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
		scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
		scaler.referenceResolution = new Vector2(1920f, 1080f);
		scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
		scaler.matchWidthOrHeight = 0.5f;
		return canvas;
	}

	internal static (GameObject root, RectTransform content) CreateModalPanel(
		Transform canvasParent,
		string name,
		float width,
		float height,
		bool autoFitHeight
	) {
		GameObject root = UiPrimitives.CreateChild(canvasParent, name, typeof(RectTransform), typeof(Image));
		UiPrimitives.StretchFull(root.GetComponent<RectTransform>());
		root.GetComponent<Image>().color = UiTheme.ModalScrim;

		GameObject panel = UiPrimitives.CreateChild(root.transform, "Panel", typeof(RectTransform), typeof(VerticalLayoutGroup));
		RectTransform panelRect = panel.GetComponent<RectTransform>();
		panelRect.anchorMin = new Vector2(0.5f, 0.5f);
		panelRect.anchorMax = new Vector2(0.5f, 0.5f);
		panelRect.pivot = new Vector2(0.5f, 0.5f);
		panelRect.sizeDelta = new Vector2(width, height);

		UiPrimitives.AddFramedSurface(
			panel.transform,
			shadowName: "WindowShadow",
			backgroundName: "DialogBg",
			backgroundSprite: UiAssets.PanelSurface,
			shadowOffsetMin: new Vector2(-14f, -18f),
			shadowOffsetMax: new Vector2(14f, 10f),
			shadowAlpha: 0.84f,
			ignoreLayout: true
		);

		UiPrimitives.ConfigureVerticalLayout(
			panel.GetComponent<VerticalLayoutGroup>(),
			spacing: 10f,
			padding: new RectOffset(20, 20, 18, 18)
		);

		if (autoFitHeight) {
			ContentSizeFitter fitter = panel.AddComponent<ContentSizeFitter>();
			fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
			fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
		}

		return (root, panelRect);
	}
}
