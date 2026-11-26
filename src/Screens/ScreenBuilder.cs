// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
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
	private static readonly Vector2 DefaultBezelInset = new(6f, 1f);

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
	) {
		if (motherboard == null) {
			throw new ArgumentNullException(nameof(motherboard));
		}

		var (root, content) = Create(name, style, referenceSize, motherboard.ThingTransform, scaleMode);
		motherboard.Screens.Add(root);

		if (motherboard.ParentComputer != null && motherboard.ParentComputer.Screen != null) {
			root.transform.SetParent(motherboard.ParentComputer.Screen.transform, worldPositionStays: false);
			root.transform.localRotation = Quaternion.identity;
			root.transform.localPosition = new Vector3(0f, 0f, motherboard.ParentComputer.ZOffset());
			root.transform.localScale = Vector3.one;
			RectTransform rootRect = root.GetComponent<RectTransform>();
			rootRect.offsetMin = Vector2.zero;
			rootRect.offsetMax = Vector2.zero;
			// Match Computer.OnChildEnterInventory: only the primary screen starts active when late-mounting.
			root.SetActive(motherboard.Screens.Count == 1);
		}

		return (root, content);
	}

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
	) {
		GameObject root = new(name ?? "Screen", typeof(RectTransform), typeof(Image), typeof(ScreenViewportScaler));
		if (parent != null) {
			root.transform.SetParent(parent, worldPositionStays: false);
		}

		// Stretch anchors (0..1) are required because Computer.OnChildEnterInventory zeroes offsetMin/offsetMax.
		UiPrimitives.StretchFull(root.GetComponent<RectTransform>());

		// Keep the outer root transparent (raycast-only) so the host Console's real lit 3D glass
		// shows cleanly around the rounded inner backdrop instead of painting an unlit black box over it.
		Image rootBackdrop = root.GetComponent<Image>();
		rootBackdrop.color = Color.clear;
		rootBackdrop.raycastTarget = true;

		GameObject viewport = UiPrimitives.CreateChild(
			root.transform, "Viewport", typeof(RectTransform), typeof(VerticalLayoutGroup));
		RectTransform viewportRect = viewport.GetComponent<RectTransform>();
		viewportRect.sizeDelta = new Vector2(referenceSize, referenceSize);

		// Rounded inner backdrop managed by ScreenViewportScaler so Terminal, Setup, and coloured Console
		// screens maintain a constant physical bezel margin and concentric corner arc on every console size.
		Image surfaceBackdrop = UiPrimitives.CreateStretchedImage(
			viewport.transform, "Backdrop", ScreenAssets.RoundedSurface, ScreenTheme.GetBackdrop(style),
			raycastTarget: false, sliced: true, ignoreLayout: true,
			offsetMin: DefaultBezelInset, offsetMax: -DefaultBezelInset);
		surfaceBackdrop.gameObject.AddComponent<ScreenBezelSurface>();
		surfaceBackdrop.transform.SetAsFirstSibling();

		// Real 3D PBR matte LCD glass pane positioned slightly in front of the WorldSpace UI so
		// scene lighting and reflections create a soft anti-glare sheen across the display.
		if (!Application.isBatchMode) {
			GameObject glassGo = UiPrimitives.CreateChild(viewport.transform, "LcdGlassOverlay", typeof(RectTransform));
			LayoutElement glassLayout = glassGo.AddComponent<LayoutElement>();
			glassLayout.ignoreLayout = true;
			glassGo.AddComponent<ScreenGlassOverlay>();
		}

		UiPrimitives.ConfigureVerticalLayout(
			viewport.GetComponent<VerticalLayoutGroup>(),
			spacing: style == ScreenStyle.Terminal ? 8f : 10f,
			padding: style == ScreenStyle.Terminal
				? new RectOffset(22, 22, 18, 18)
				: new RectOffset(20, 20, 18, 18)
		);

		ScreenViewportScaler scaler = root.GetComponent<ScreenViewportScaler>();
		scaler.ScaleMode = scaleMode;
		scaler.ReferenceSize = referenceSize;
		scaler.Viewport = viewportRect;
		scaler.UpdateViewportScale();

		return (root, viewportRect);
	}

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
	/// Creates a full-face rounded surface inside <paramref name="viewport"/> whose margin and corner
	/// radius automatically match the physical bezel geometry across 1×1, 2×2, and 3×3 consoles.
	/// </summary>
	public static (RectTransform surface, Image background) CreateRoundedSurface(
		RectTransform viewport,
		Color fillColor,
		string name = "Surface"
	) {
		if (viewport == null) {
			throw new ArgumentNullException(nameof(viewport));
		}

		if (viewport.TryGetComponent(out VerticalLayoutGroup layout)) {
			layout.padding = new RectOffset(0, 0, 0, 0);
		}

		GameObject slot = UiPrimitives.CreateChild(
			viewport, $"{name}_Slot", typeof(RectTransform), typeof(LayoutElement));
		LayoutElement slotLayout = slot.GetComponent<LayoutElement>();
		slotLayout.flexibleWidth = 1f;
		slotLayout.flexibleHeight = 1f;

		GameObject surface = UiPrimitives.CreateChild(
			slot.transform, name, typeof(RectTransform), typeof(Image), typeof(ScreenBezelSurface));
		RectTransform surfaceRect = UiPrimitives.StretchFull(
			surface.GetComponent<RectTransform>(), DefaultBezelInset, -DefaultBezelInset);

		Image background = UiPrimitives.ConfigureSlicedImage(
			surface.GetComponent<Image>(), ScreenAssets.RoundedSurface, fillColor, raycastTarget: false);

		// Trigger an immediate pass if a ScreenViewportScaler is already mounted above viewport.
		ScreenViewportScaler scaler = viewport.GetComponentInParent<ScreenViewportScaler>();
		if (scaler != null) {
			scaler.RefreshBezelSurfaces();
		}

		return (surfaceRect, background);
	}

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
