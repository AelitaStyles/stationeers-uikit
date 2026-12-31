// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Stationeers.UiKit;

/// <summary>
/// Builds a non-raycasted, restrained bottom-right HUD status banner styled with <see cref="UiTheme"/>.
/// </summary>
public static class CornerBannerBuilder {
	/// <summary>
	/// Creates a ScreenSpaceOverlay corner banner beneath <paramref name="parent"/>, initially hidden
	/// (<c>alpha = 0</c>), returning its <see cref="CanvasGroup"/> and right-aligned <see cref="TMP_Text"/>.
	/// </summary>
	public static (CanvasGroup Group, TMP_Text Label) Create(
		Transform parent,
		string name,
		float width = 360f,
		float height = 34f,
		int sortingOrder = 20
	) {
		if (UiPrimitives.IsHeadless) {
			return (null, null);
		}

		Canvas canvas = UiCanvasHelper.CreateOverlayCanvas(
			name,
			sortingOrder: sortingOrder,
			parent: parent,
			dontDestroyOnLoad: false,
			addScaler: false,
			addRaycaster: false
		);
		if (canvas == null) {
			return (null, null);
		}
		GameObject canvasGo = canvas.gameObject;

		CanvasGroup group = canvasGo.AddComponent<CanvasGroup>();
		group.interactable = false;
		group.blocksRaycasts = false;
		group.alpha = 0f;

		GameObject panelGo = new("BannerPanel", typeof(RectTransform), typeof(Image));
		panelGo.transform.SetParent(canvasGo.transform, worldPositionStays: false);
		RectTransform panelRt = panelGo.GetComponent<RectTransform>();
		panelRt.anchorMin = new Vector2(1f, 0f);
		panelRt.anchorMax = new Vector2(1f, 0f);
		panelRt.pivot = new Vector2(1f, 0f);
		panelRt.anchoredPosition = new Vector2(-24f, 24f);
		panelRt.sizeDelta = new Vector2(width, height);

		Image bg = panelGo.GetComponent<Image>();
		bg.color = UiTheme.PanelBottomRight;
		bg.raycastTarget = false;

		GameObject textGo = new("BannerText", typeof(RectTransform), typeof(TextMeshProUGUI));
		textGo.transform.SetParent(panelGo.transform, worldPositionStays: false);
		RectTransform textRt = textGo.GetComponent<RectTransform>();
		textRt.anchorMin = Vector2.zero;
		textRt.anchorMax = Vector2.one;
		textRt.offsetMin = new Vector2(10f, 4f);
		textRt.offsetMax = new Vector2(-10f, -4f);

		TextMeshProUGUI label = textGo.GetComponent<TextMeshProUGUI>();
		UiAssets.ApplyFont(label);
		label.fontSize = 15f;
		label.color = UiTheme.TextPrimary;
		label.alignment = TextAlignmentOptions.MidlineRight;
		label.raycastTarget = false;

		return (group, label);
	}
}
