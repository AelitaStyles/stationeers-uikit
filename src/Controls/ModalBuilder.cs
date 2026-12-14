// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Stationeers.UiKit;

/// <summary>
/// Builds modal windows, headers, section labels, and horizontal layout rows.
/// </summary>
public static class ModalBuilder {
	private static Canvas _modalCanvas;

	/// <summary>
	/// The dedicated modal <see cref="Canvas"/>, or <c>null</c> if no modal has been created yet.
	/// </summary>
	public static Canvas ModalCanvas => _modalCanvas;

	/// <summary>
	/// Returns a dedicated, always-active <see cref="RenderMode.ScreenSpaceOverlay"/> <see cref="Canvas"/>
	/// for UIKit modals so they never accidentally parent under an inactive sub-canvas, zero-alpha
	/// <see cref="CanvasGroup"/>, or 3D world-space console screen.
	/// </summary>
	public static Transform ResolveCanvasParent() {
		if (UiPrimitives.IsHeadless) {
			return null;
		}
		if (_modalCanvas != null) {
			return _modalCanvas.transform;
		}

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

		_modalCanvas = canvas;
		return canvas.transform;
	}

	/// <summary>
	/// Creates a centred modal window over a dimmed full-screen backdrop.
	/// Returns the backdrop <c>root</c> (toggle this to show or hide the modal) and the
	/// vertical-layout <c>content</c> panel to add child controls to.
	/// </summary>
	public static (GameObject root, RectTransform content) Create(
		string name,
		float width,
		float height,
		bool autoFitHeight = false
	) {
		Transform canvasParent = ResolveCanvasParent();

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

	/// <summary>
	/// Creates an uppercase bold modal title row.
	/// </summary>
	public static TextMeshProUGUI CreateHeader(Transform parent, string title) {
		GameObject row = CreateRow(parent, "Header", 30f, 8f);
		TextMeshProUGUI titleLabel = UiPrimitives.CreateLabel(
			row.transform, (title ?? string.Empty).ToUpperInvariant(), 20f, UiTheme.TextPrimary, FontStyles.Bold);
		UiPrimitives.SetFixedHeight(titleLabel.gameObject.AddComponent<LayoutElement>(), 30f, flexibleWidth: 1f);
		titleLabel.characterSpacing = 2f;
		titleLabel.alignment = TextAlignmentOptions.MidlineLeft;
		return titleLabel;
	}

	/// <summary>
	/// Creates a fixed-height horizontal layout row for grouping buttons or inline controls.
	/// </summary>
	public static GameObject CreateRow(Transform parent, string name, float height, float spacing = 8f) {
		GameObject row = UiPrimitives.CreateChild(
			parent, name, typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
		UiPrimitives.ConfigureHorizontalLayout(row.GetComponent<HorizontalLayoutGroup>(), spacing: spacing);
		UiPrimitives.SetFixedHeight(row.GetComponent<LayoutElement>(), height);
		return row;
	}

	/// <summary>
	/// Creates a muted uppercase section heading label.
	/// </summary>
	public static TextMeshProUGUI CreateSectionHeader(Transform parent, string text) {
		TextMeshProUGUI label = UiPrimitives.CreateLabel(
			parent, (text ?? string.Empty).ToUpperInvariant(), 12f, UiTheme.TextMuted, FontStyles.Bold);
		label.characterSpacing = 1f;
		UiPrimitives.SetFixedHeight(label.gameObject.AddComponent<LayoutElement>(), 18f);
		return label;
	}

	/// <summary>
	/// Creates a non-expanding vertical section container with consistent spacing.
	/// </summary>
	public static GameObject CreateSection(Transform parent, string name, float spacing = 5f) {
		GameObject section = CreateVerticalContainer(parent, name, spacing);
		section.GetComponent<LayoutElement>().flexibleHeight = 0f;
		return section;
	}

	/// <summary>
	/// Creates a flexible vertical pane that fills remaining modal height.
	/// </summary>
	public static GameObject CreateFlexPane(Transform parent, string name, float spacing = 8f) {
		GameObject pane = CreateVerticalContainer(parent, name, spacing);
		LayoutElement layoutElement = pane.GetComponent<LayoutElement>();
		layoutElement.flexibleHeight = 1f;
		layoutElement.flexibleWidth = 1f;
		return pane;
	}

	/// <summary>
	/// Creates a recessed dark panel using <see cref="UiAssets.RecessedSurface"/>.
	/// </summary>
	public static GameObject CreateRecessedBox(Transform parent, string name, float minHeight, bool flexibleHeight = false) {
		GameObject box = UiPrimitives.CreateChild(
			parent, name, typeof(RectTransform), typeof(Image), typeof(LayoutElement));
		UiPrimitives.ConfigureSlicedImage(box.GetComponent<Image>(), UiAssets.RecessedSurface, Color.white);

		LayoutElement layoutElement = box.GetComponent<LayoutElement>();
		if (flexibleHeight) {
			layoutElement.minHeight = minHeight;
			layoutElement.flexibleHeight = 1f;
			layoutElement.flexibleWidth = 1f;
		} else {
			UiPrimitives.SetFixedHeight(layoutElement, minHeight);
		}
		return box;
	}

	/// <summary>
	/// Creates a centred, non-raycasted muted status or empty-state label stretched across <paramref name="parent"/>.
	/// </summary>
	public static TextMeshProUGUI CreateOverlayLabel(Transform parent, string text, float paddingX = 20f, float paddingY = 12f) =>
		UiPrimitives.CreateCenteredLabel(parent, text, 13f, UiTheme.TextMuted, paddingX: paddingX, paddingY: paddingY);

	/// <summary>
	/// Creates a standard Cancel / Confirm modal footer row and returns the Confirm button.
	/// </summary>
	public static Button CreateCancelConfirmFooter(Transform parent, Action onCancel, Action onConfirm) {
		GameObject footer = CreateRow(parent, "Footer", 38f, 12f);
		ButtonBuilder.Create(footer.transform, "Cancel", onCancel, height: 36f, width: 150f);
		UiPrimitives.AddFlexSpacer(footer.transform, "FooterSpacer");
		return ButtonBuilder.Create(footer.transform, "Confirm", onConfirm, height: 36f, width: 150f);
	}

	/// <summary>
	/// Creates a child container with a <see cref="VerticalLayoutGroup"/> and <see cref="LayoutElement"/>.
	/// </summary>
	private static GameObject CreateVerticalContainer(Transform parent, string name, float spacing) {
		GameObject container = UiPrimitives.CreateChild(
			parent, name, typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
		UiPrimitives.ConfigureVerticalLayout(container.GetComponent<VerticalLayoutGroup>(), spacing: spacing);
		return container;
	}
}
