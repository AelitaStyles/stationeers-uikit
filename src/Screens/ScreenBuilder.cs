// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using Assets.Scripts.Objects.Items;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Stationeers.UiKit;

/// <summary>
/// Builds WorldSpace screen roots, headers, framed panels, and row/column layouts
/// for <see cref="Assets.Scripts.Objects.Electrical.Computer"/>,
/// <see cref="Assets.Scripts.Objects.Electrical.Console"/>, and
/// <see cref="Assets.Scripts.Objects.Electrical.Laptop"/> devices.
/// </summary>
public static class ScreenBuilder {
	/// <summary>
	/// Creates a screen root, registers it in <paramref name="motherboard"/>'s <c>Screens</c> list,
	/// and mounts it immediately if the board is already inserted into a computer or console.
	/// </summary>
	public static (GameObject root, RectTransform content) Mount(
		Motherboard motherboard,
		string name,
		ScreenStyle style = ScreenStyle.Terminal,
		float referenceSize = 400f,
		ScreenScaleMode scaleMode = ScreenScaleMode.FitReference
	) => ScreenBuilderHelpers.Mount(motherboard, name, style, referenceSize, scaleMode);

	/// <summary>
	/// Creates a full-bleed WorldSpace screen root managed by a <see cref="ScreenViewportScaler"/>.
	/// Pass <see cref="ScreenScaleMode.PhysicalDensity"/> to gain proportionally more virtual layout space
	/// on physically larger screens (such as 2×2 or 3×3 LargeConsoleMod displays).
	/// </summary>
	public static (GameObject root, RectTransform content) Create(
		string name,
		ScreenStyle style = ScreenStyle.Terminal,
		float referenceSize = 400f,
		Transform parent = null,
		ScreenScaleMode scaleMode = ScreenScaleMode.FitReference
	) => ScreenBuilderHelpers.Create(name, style, referenceSize, parent, scaleMode);

	/// <summary>
	/// Updates the backdrop style of a screen root created by <see cref="Create"/> or <see cref="Mount"/>.
	/// </summary>
	public static void SetStyle(GameObject screenRoot, ScreenStyle style) =>
		SetBackdropColor(screenRoot, ScreenTheme.GetBackdrop(style));

	/// <summary>
	/// Updates the rounded surface backdrop colour of a screen root created by <see cref="Create"/> or <see cref="Mount"/>.
	/// </summary>
	public static void SetBackdropColor(GameObject screenRoot, Color color) {
		if (screenRoot == null) return;
		Transform backdropTransform = screenRoot.transform.Find("Viewport/Backdrop");
		if (backdropTransform != null && backdropTransform.TryGetComponent(out Image backdrop)) {
			backdrop.color = color;
		}
	}

	/// <summary>
	/// Creates a bezel-safe uppercase screen header row.
	/// When <paramref name="muted"/> is <c>true</c>, centres a subtle console label (live Console style);
	/// otherwise left-aligns a bold terminal title so tabs or badges can be added to <c>row</c>.
	/// </summary>
	public static (GameObject row, TextMeshProUGUI label) CreateHeader(
		Transform parent,
		string title,
		bool muted = false
	) {
		GameObject row = CreateRow(parent, "Header", height: 32f, spacing: 8f);

		Color textColor = muted ? ScreenTheme.TextMuted : ScreenTheme.TextPrimary;
		float maxFontSize = muted ? 18f : 22f;

		TextMeshProUGUI label = UiPrimitives.CreateLabel(
			row.transform, (title ?? string.Empty).ToUpperInvariant(), maxFontSize, textColor, FontStyles.Bold);
		label.characterSpacing = 1.5f;
		label.enableWordWrapping = false;
		label.enableAutoSizing = true;
		label.fontSizeMin = 12f;
		label.fontSizeMax = maxFontSize;
		label.overflowMode = TextOverflowModes.Ellipsis;
		label.alignment = muted ? TextAlignmentOptions.Center : TextAlignmentOptions.MidlineLeft;
		label.raycastTarget = false;

		LayoutElement layoutElement = label.gameObject.AddComponent<LayoutElement>();
		layoutElement.flexibleWidth = 1f;
		layoutElement.preferredHeight = 32f;
		layoutElement.flexibleHeight = 0f;

		return (row, label);
	}

	/// <summary>
	/// Creates a Comms-style dark panel with a 2 px steel border.
	/// Pass <paramref name="height"/> &lt;= 0 to fill the remaining height.
	/// </summary>
	public static RectTransform CreateFramedPanel(
		Transform parent,
		string name = "Panel",
		float height = -1f,
		int padding = 12,
		float spacing = 8f
	) {
		GameObject panel = UiPrimitives.CreateChild(
			parent, name, typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));

		UiPrimitives.ConfigureSlicedImage(panel.GetComponent<Image>(), ScreenAssets.FramedPanel, Color.white);

		UiPrimitives.ConfigureVerticalLayout(
			panel.GetComponent<VerticalLayoutGroup>(),
			spacing: spacing,
			padding: new RectOffset(padding, padding, padding, padding)
		);

		ConfigureFlexibleHeight(panel.GetComponent<LayoutElement>(), height);
		return panel.GetComponent<RectTransform>();
	}

	/// <summary>
	/// Creates a horizontal layout row. Pass <paramref name="height"/> &lt;= 0 to stretch vertically.
	/// </summary>
	public static GameObject CreateRow(Transform parent, string name, float height = -1f, float spacing = 8f) {
		GameObject row = UiPrimitives.CreateChild(
			parent, name, typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));

		UiPrimitives.ConfigureHorizontalLayout(
			row.GetComponent<HorizontalLayoutGroup>(), spacing: spacing, expandHeight: height <= 0f);

		ConfigureFlexibleHeight(row.GetComponent<LayoutElement>(), height);
		return row;
	}

	/// <summary>
	/// Creates a vertical layout column. Pass <paramref name="width"/> &lt;= 0 to stretch across a row.
	/// </summary>
	public static GameObject CreateColumn(Transform parent, string name, float width = -1f, float spacing = 8f) {
		GameObject column = UiPrimitives.CreateChild(
			parent, name, typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));

		UiPrimitives.ConfigureVerticalLayout(column.GetComponent<VerticalLayoutGroup>(), spacing: spacing);

		LayoutElement layoutElement = column.GetComponent<LayoutElement>();
		layoutElement.flexibleHeight = 1f;
		if (width > 0f) {
			layoutElement.preferredWidth = width;
			layoutElement.minWidth = width;
			layoutElement.flexibleWidth = 0f;
		} else {
			layoutElement.flexibleWidth = 1f;
		}

		return column;
	}

	/// <summary>
	/// Creates a flexible vertical page container inside a screen viewport for multi-page
	/// screens (toggle <see cref="GameObject.SetActive"/> to switch pages).
	/// </summary>
	public static GameObject CreatePage(Transform parent, string name, float spacing = 8f) =>
		CreateColumn(parent, name, width: -1f, spacing: spacing);

	/// <summary>
	/// Creates a 2 px horizontal steel divider line.
	/// </summary>
	public static Image CreateDivider(Transform parent) {
		GameObject divider = UiPrimitives.CreateChild(
			parent, "Divider", typeof(RectTransform), typeof(Image), typeof(LayoutElement));

		Image image = divider.GetComponent<Image>();
		image.color = ScreenTheme.PanelBorder;
		image.raycastTarget = false;

		UiPrimitives.SetFixedHeight(divider.GetComponent<LayoutElement>(), 2f, flexibleWidth: 1f);
		return image;
	}

	/// <summary>
	/// Creates a muted uppercase section caption label for WorldSpace config and terminal screens.
	/// </summary>
	public static TextMeshProUGUI CreateSectionHeader(Transform parent, string text) {
		TextMeshProUGUI label = UiPrimitives.CreateLabel(
			parent, (text ?? string.Empty).ToUpperInvariant(), 12f, ScreenTheme.TextMuted, FontStyles.Bold);
		label.characterSpacing = 1f;
		label.enableWordWrapping = false;
		label.raycastTarget = false;
		UiPrimitives.SetFixedHeight(label.gameObject.AddComponent<LayoutElement>(), 18f, flexibleWidth: 1f);
		return label;
	}

	/// <summary>
	/// Creates a coloured section sub-heading label with configurable font size and height.
	/// </summary>
	public static TextMeshProUGUI CreateSectionHeader(
		Transform parent,
		string text,
		Color color,
		float fontSize = 13f,
		float height = 20f
	) {
		TextMeshProUGUI label = UiPrimitives.CreateLabel(parent, text ?? string.Empty, fontSize, color, FontStyles.Bold);
		label.characterSpacing = 0.6f;
		label.enableWordWrapping = false;
		label.overflowMode = TextOverflowModes.Ellipsis;
		label.raycastTarget = false;
		UiPrimitives.SetFixedHeight(label.gameObject.AddComponent<LayoutElement>(), height, flexibleWidth: 1f);
		return label;
	}

	/// <summary>
	/// Creates a collapsible section header with a chevron toggle button and returns its vertical body container.
	/// </summary>
	public static Transform CreateCollapsibleSection(
		Transform parent,
		RectTransform layoutRoot,
		string title,
		bool defaultExpanded = true,
		float headerHeight = 24f
	) => ScreenCollapsibleBuilder.CreateCollapsibleSection(parent, layoutRoot, title, defaultExpanded, headerHeight);

	/// <summary>
	/// Creates a self-contained collapsible pane with a full-width clickable header bar and right-aligned chevron.
	/// Top-level panes (<paramref name="nested"/> = <c>false</c>) sit inside a bordered well card; nested panes
	/// (<paramref name="nested"/> = <c>true</c>) render a compact header bar with a vertical left guide rail on the body.
	/// </summary>
	public static (RectTransform header, Transform body) CreateCollapsiblePane(
		Transform parent,
		RectTransform layoutRoot,
		string title,
		bool defaultExpanded = true,
		bool nested = false
	) => ScreenCollapsiblePaneBuilder.CreateCollapsiblePane(parent, layoutRoot, title, defaultExpanded, nested);

	/// <summary>
	/// Flips <paramref name="expanded"/>, toggles <paramref name="body"/>, rebuilds layouts,
	/// and returns the matching chevron sprite.
	/// </summary>
	internal static Sprite ToggleCollapsibleBody(GameObject body, RectTransform layoutRoot, ref bool expanded) =>
		ScreenCollapsibleBuilder.ToggleCollapsibleBody(body, layoutRoot, ref expanded);

	/// <summary>
	/// Adds an invisible fixed-height spacer inside a vertical layout container.
	/// </summary>
	public static GameObject CreateSpacer(Transform parent, float height) {
		GameObject spacer = UiPrimitives.CreateChild(parent, "Spacer", typeof(RectTransform), typeof(LayoutElement));
		UiPrimitives.SetFixedHeight(spacer.GetComponent<LayoutElement>(), height, flexibleWidth: 1f);
		return spacer;
	}

	/// <summary>
	/// Creates a full-face rounded surface inside <paramref name="viewport"/> whose margin and corner
	/// radius automatically match the physical bezel geometry across 1×1, 2×2, and 3×3 consoles.
	/// </summary>
	public static (RectTransform surface, Image background) CreateRoundedSurface(
		RectTransform viewport,
		Color fillColor,
		string name = "Surface"
	) => ScreenBuilderSurfaceHelpers.CreateRoundedSurface(viewport, fillColor, name);

	/// <summary>
	/// Returns <paramref name="thing"/>'s custom name in uppercase when explicitly renamed with a Labeller,
	/// or <c>null</c> when blank or still matching the source prefab's default <see cref="Thing.CustomName"/>
	/// or <see cref="Thing.DisplayName"/> (such as modded consoles baked with "Console 1x2").
	/// </summary>
	public static string GetCustomThingTitle(Assets.Scripts.Objects.Thing thing) =>
		ScreenBuilderSurfaceHelpers.GetCustomThingTitle(thing);

	/// <summary>
	/// Sets a fixed height when <paramref name="height"/> is positive, or stretches flexibly otherwise.
	/// </summary>
	internal static void ConfigureFlexibleHeight(LayoutElement layoutElement, float height) {
		layoutElement.flexibleWidth = 1f;
		if (height > 0f) {
			UiPrimitives.SetFixedHeight(layoutElement, height);
		} else {
			layoutElement.minHeight = 0f;
			layoutElement.preferredHeight = -1f;
			layoutElement.flexibleHeight = 1f;
		}
	}
}
