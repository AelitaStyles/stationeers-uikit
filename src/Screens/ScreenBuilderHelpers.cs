// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using Assets.Scripts.Objects.Items;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Stationeers.UiKit;

/// <summary>
/// Internal root-mounting, bezel-surface, and collapsible-section builders backing <see cref="ScreenBuilder"/>.
/// </summary>
internal static class ScreenBuilderHelpers {
	private static readonly Vector2 DefaultBezelInset = new(6f, 1f);

	internal static (GameObject root, RectTransform content) Mount(
		Motherboard motherboard,
		string name,
		ScreenStyle style,
		float referenceSize,
		ScreenScaleMode scaleMode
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

	internal static (GameObject root, RectTransform content) Create(
		string name,
		ScreenStyle style,
		float referenceSize,
		Transform parent,
		ScreenScaleMode scaleMode
	) {
		GameObject root = new(name ?? "Screen", typeof(RectTransform), typeof(Image), typeof(ScreenViewportScaler));
		if (parent != null) {
			root.transform.SetParent(parent, worldPositionStays: false);
		}

		UiPrimitives.StretchFull(root.GetComponent<RectTransform>());

		Image rootBackdrop = root.GetComponent<Image>();
		rootBackdrop.color = Color.clear;
		rootBackdrop.raycastTarget = true;

		GameObject viewport = UiPrimitives.CreateChild(
			root.transform, "Viewport", typeof(RectTransform), typeof(VerticalLayoutGroup));
		RectTransform viewportRect = viewport.GetComponent<RectTransform>();
		viewportRect.sizeDelta = new Vector2(referenceSize, referenceSize);

		Image surfaceBackdrop = UiPrimitives.CreateStretchedImage(
			viewport.transform, "Backdrop", ScreenAssets.RoundedSurface, ScreenTheme.GetBackdrop(style),
			raycastTarget: false, sliced: true, ignoreLayout: true,
			offsetMin: DefaultBezelInset, offsetMax: -DefaultBezelInset);
		surfaceBackdrop.gameObject.AddComponent<ScreenBezelSurface>();
		surfaceBackdrop.transform.SetAsFirstSibling();

		if (!UiPrimitives.IsHeadless) {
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
}

/// <summary>
/// Internal rounded-surface and labeller-title helpers backing <see cref="ScreenBuilder"/>.
/// </summary>
internal static class ScreenBuilderSurfaceHelpers {
	private static readonly Vector2 DefaultBezelInset = new(6f, 1f);

	internal static (RectTransform surface, Image background) CreateRoundedSurface(
		RectTransform viewport,
		Color fillColor,
		string name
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

		ScreenViewportScaler scaler = viewport.GetComponentInParent<ScreenViewportScaler>();
		if (scaler != null) {
			scaler.RefreshBezelSurfaces();
		}

		return (surfaceRect, background);
	}

	internal static string GetCustomThingTitle(Assets.Scripts.Objects.Thing thing) {
		if (thing == null || string.IsNullOrWhiteSpace(thing.CustomName)) {
			return null;
		}
		string trimmed = thing.CustomName.Trim();
		Assets.Scripts.Objects.Thing sourcePrefab = Assets.Scripts.Objects.Prefab.Find(thing.PrefabHash);
		if (sourcePrefab != null) {
			if (!string.IsNullOrWhiteSpace(sourcePrefab.CustomName)
				&& string.Equals(trimmed, sourcePrefab.CustomName.Trim(), StringComparison.OrdinalIgnoreCase)) {
				return null;
			}
			if (!string.IsNullOrWhiteSpace(sourcePrefab.DisplayName)
				&& string.Equals(trimmed, sourcePrefab.DisplayName.Trim(), StringComparison.OrdinalIgnoreCase)) {
				return null;
			}
		}
		return trimmed.ToUpperInvariant();
	}
}

/// <summary>
/// Internal collapsible section builder backing <see cref="ScreenBuilder"/>.
/// </summary>
internal static class ScreenCollapsibleBuilder {
	internal static Transform CreateCollapsibleSection(
		Transform parent,
		RectTransform layoutRoot,
		string title,
		bool defaultExpanded,
		float headerHeight
	) {
		string safeTitle = title ?? string.Empty;
		GameObject headerRow = ScreenBuilder.CreateRow(parent, $"Sec_{safeTitle}", height: headerHeight, spacing: 6f);

		TextMeshProUGUI hdr = UiPrimitives.CreateLabel(headerRow.transform, safeTitle, 13f, ScreenTheme.TextPrimary, FontStyles.Bold);
		hdr.characterSpacing = 0.5f;
		hdr.enableWordWrapping = false;
		hdr.overflowMode = TextOverflowModes.Ellipsis;
		hdr.raycastTarget = false;
		UiPrimitives.SetFixedHeight(hdr.gameObject.AddComponent<LayoutElement>(), headerHeight, flexibleWidth: 1f);

		GameObject body = null;
		bool expanded = defaultExpanded;
		Button toggleBtn = null;
		toggleBtn = ScreenButtonBuilder.CreateIconButton(
			headerRow.transform,
			"Toggle",
			expanded ? ScreenAssets.ChevronDown : ScreenAssets.ChevronRight,
			() => ScreenButtonBuilder.SetIcon(toggleBtn, ToggleCollapsibleBody(body, layoutRoot, ref expanded)),
			size: Mathf.Max(18f, headerHeight - 2f)
		);

		body = CreateCollapsibleBody(parent, $"SecBody_{safeTitle}", new RectOffset(0, 0, 6, 10), expanded);
		return body.transform;
	}

	internal static Sprite ToggleCollapsibleBody(GameObject body, RectTransform layoutRoot, ref bool expanded) {
		expanded = !expanded;
		if (body != null) {
			body.SetActive(expanded);
			if (expanded && body.TryGetComponent(out RectTransform bodyRect)) {
				LayoutRebuilder.ForceRebuildLayoutImmediate(bodyRect);
			}
		}
		if (layoutRoot != null) {
			LayoutRebuilder.ForceRebuildLayoutImmediate(layoutRoot);
		}
		return expanded ? ScreenAssets.ChevronDown : ScreenAssets.ChevronRight;
	}

	internal static GameObject CreateCollapsibleBody(Transform parent, string name, RectOffset padding, bool expanded) {
		GameObject body = UiPrimitives.CreateChild(
			parent, name, typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
		UiPrimitives.ConfigureVerticalLayout(body.GetComponent<VerticalLayoutGroup>(), spacing: 8f, padding: padding);
		body.SetActive(expanded);
		return body;
	}
}

/// <summary>
/// Internal collapsible pane builder backing <see cref="ScreenBuilder"/>.
/// </summary>
internal static class ScreenCollapsiblePaneBuilder {
	internal static (RectTransform header, Transform body) CreateCollapsiblePane(
		Transform parent,
		RectTransform layoutRoot,
		string title,
		bool defaultExpanded,
		bool nested
	) {
		string safeTitle = title ?? string.Empty;
		GameObject pane = CreatePaneContainer(parent, safeTitle, nested);

		float headerHeight = nested ? 26f : 28f;
		float chevronSize = nested ? 11f : 12f;
		float titleSize = nested ? 12f : 13f;

		GameObject headerGo = UiPrimitives.CreateChild(
			pane.transform, "Header",
			typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
		Image headerBg = UiPrimitives.ConfigureSlicedImage(headerGo.GetComponent<Image>(), ScreenAssets.FlatFill, Color.white);
		UiPrimitives.SetFixedHeight(headerGo.GetComponent<LayoutElement>(), headerHeight, flexibleWidth: 1f);

		TextMeshProUGUI titleLbl = UiPrimitives.CreateLabel(
			headerGo.transform, safeTitle, titleSize, ScreenTheme.TextPrimary, FontStyles.Bold);
		titleLbl.enableWordWrapping = false;
		titleLbl.overflowMode = TextOverflowModes.Ellipsis;
		titleLbl.raycastTarget = false;
		UiPrimitives.StretchFull(titleLbl.rectTransform, new Vector2(10f, 2f), new Vector2(-28f, -2f));

		bool expanded = defaultExpanded;
		Image chevronImg = UiPrimitives.CreateAnchoredIcon(
			headerGo.transform, "Icon", anchorX: 1f, xOffset: -9f, size: chevronSize,
			expanded ? ScreenAssets.ChevronDown : ScreenAssets.ChevronRight, ScreenTheme.TextMuted);

		GameObject bodyGo = ScreenCollapsibleBuilder.CreateCollapsibleBody(
			pane.transform, "Body",
			nested ? new RectOffset(14, 6, 8, 10) : new RectOffset(12, 12, 10, 12), expanded);
		bodyGo.GetComponent<LayoutElement>().flexibleWidth = 1f;

		if (nested) {
			AddGuideRail(bodyGo.transform);
		}

		UiPrimitives.ConfigureButton(
			headerGo.GetComponent<Button>(), headerBg, ScreenTheme.RowColors,
			() => {
				Sprite chevron = ScreenCollapsibleBuilder.ToggleCollapsibleBody(bodyGo, layoutRoot, ref expanded);
				if (chevronImg != null) chevronImg.sprite = chevron;
			});
		ScreenAudio.Attach(headerGo);

		return (pane.GetComponent<RectTransform>(), bodyGo.transform);
	}

	private static GameObject CreatePaneContainer(Transform parent, string safeTitle, bool nested) {
		GameObject pane;
		if (!nested) {
			pane = UiPrimitives.CreateChild(
				parent, $"Pane_{safeTitle}",
				typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));
			UiPrimitives.ConfigureSlicedImage(pane.GetComponent<Image>(), ScreenAssets.FramedWell, Color.white, raycastTarget: false);
			UiPrimitives.ConfigureVerticalLayout(pane.GetComponent<VerticalLayoutGroup>(), spacing: 0f, padding: new RectOffset(1, 1, 1, 1));
		} else {
			pane = UiPrimitives.CreateChild(
				parent, $"SubPane_{safeTitle}",
				typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
			UiPrimitives.ConfigureVerticalLayout(pane.GetComponent<VerticalLayoutGroup>(), spacing: 0f);
		}
		pane.GetComponent<LayoutElement>().flexibleWidth = 1f;
		return pane;
	}

	private static void AddGuideRail(Transform bodyTransform) {
		GameObject rail = UiPrimitives.CreateChild(bodyTransform, "GuideRail", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
		rail.GetComponent<LayoutElement>().ignoreLayout = true;
		UiPrimitives.ConfigureSlicedImage(
			rail.GetComponent<Image>(), ScreenAssets.FlatFill,
			UiTheme.WithAlpha(ScreenTheme.PanelBorder, 0.45f), raycastTarget: false);
		RectTransform railRect = rail.GetComponent<RectTransform>();
		railRect.anchorMin = new Vector2(0f, 0f);
		railRect.anchorMax = new Vector2(0f, 1f);
		railRect.pivot = new Vector2(0f, 0.5f);
		railRect.offsetMin = new Vector2(3f, 4f);
		railRect.offsetMax = new Vector2(5f, -4f);
	}
}
