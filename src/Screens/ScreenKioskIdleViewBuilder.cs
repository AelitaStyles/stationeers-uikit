// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Stationeers.UiKit;

/// <summary>
/// Internal hierarchy builders backing <see cref="ScreenKioskIdleView"/>.
/// </summary>
internal static class ScreenKioskIdleViewBuilder {
	internal static (
		GameObject root,
		RectTransform badgeSlot,
		RectTransform badgeStage,
		RectTransform textCol,
		Image pingRingA,
		Image pingRingB,
		TextMeshProUGUI titleLabel,
		TextMeshProUGUI hintLabel
	) BuildElements(
		RectTransform stage,
		string title,
		Action onTap,
		Sprite badgeSprite,
		string hint
	) {
		GameObject root = UiPrimitives.CreateChild(stage, "IdleView", typeof(RectTransform), typeof(Image), typeof(Button));
		UiPrimitives.StretchFull(root.GetComponent<RectTransform>());

		Image clickOverlay = root.GetComponent<Image>();
		clickOverlay.color = Color.clear;

		Button tapBtn = root.GetComponent<Button>();
		tapBtn.navigation = UiPrimitives.NoNavigation;
		tapBtn.targetGraphic = clickOverlay;
		tapBtn.transition = Selectable.Transition.None;
		if (onTap != null) {
			tapBtn.onClick.AddListener(() => onTap());
		}
		ScreenAudio.Attach(root, playClick: true, playHover: false);

		var (badgeSlot, badgeStage, pingRingA, pingRingB) = ScreenKioskBadgeBuilder.CreateBadgeHierarchy(root.transform, badgeSprite);
		var (textCol, titleLabel, hintLabel) = ScreenKioskTextBuilder.CreateTextColumn(root.transform, title, hint);
		return (root, badgeSlot, badgeStage, textCol, pingRingA, pingRingB, titleLabel, hintLabel);
	}
}

/// <summary>
/// Internal title and hint text-column builder backing <see cref="ScreenKioskIdleViewBuilder"/>.
/// </summary>
internal static class ScreenKioskTextBuilder {
	internal static (RectTransform textCol, TextMeshProUGUI titleLabel, TextMeshProUGUI hintLabel) CreateTextColumn(
		Transform parent,
		string title,
		string hint
	) {
		GameObject textColGo = UiPrimitives.CreateChild(parent, "IdleTextCol", typeof(RectTransform), typeof(VerticalLayoutGroup));
		RectTransform textCol = textColGo.GetComponent<RectTransform>();
		textCol.offsetMin = Vector2.zero;
		textCol.offsetMax = Vector2.zero;
		VerticalLayoutGroup textLayout = textColGo.GetComponent<VerticalLayoutGroup>();
		textLayout.spacing = 8f;
		textLayout.childAlignment = TextAnchor.MiddleCenter;
		textLayout.childControlWidth = true;
		textLayout.childControlHeight = true;
		textLayout.childForceExpandWidth = true;
		textLayout.childForceExpandHeight = false;

		TextMeshProUGUI titleLabel = UiPrimitives.CreateLabel(
			textCol, (title ?? string.Empty).ToUpperInvariant(), 24f, ScreenTheme.TextPrimary, FontStyles.Bold);
		titleLabel.alignment = TextAlignmentOptions.Center;
		titleLabel.enableWordWrapping = false;
		titleLabel.overflowMode = TextOverflowModes.Ellipsis;
		titleLabel.raycastTarget = false;
		UiPrimitives.SetFixedHeight(titleLabel.gameObject.AddComponent<LayoutElement>(), 32f, flexibleWidth: 1f);

		TextMeshProUGUI hintLabel = UiPrimitives.CreateLabel(
			textCol, hint ?? string.Empty, 13f, ScreenTheme.TextMuted, FontStyles.Bold);
		hintLabel.alignment = TextAlignmentOptions.Center;
		hintLabel.characterSpacing = 1.8f;
		hintLabel.raycastTarget = false;
		UiPrimitives.SetFixedHeight(hintLabel.gameObject.AddComponent<LayoutElement>(), 22f, flexibleWidth: 1f);

		return (textCol, titleLabel, hintLabel);
	}
}

/// <summary>
/// Internal badge-stage and pulse-ring builder backing <see cref="ScreenKioskIdleViewBuilder"/>.
/// </summary>
internal static class ScreenKioskBadgeBuilder {
	internal static (RectTransform badgeSlot, RectTransform badgeStage, Image pingRingA, Image pingRingB) CreateBadgeHierarchy(
		Transform rootTransform,
		Sprite badgeSprite
	) {
		GameObject badgeSlotGo = UiPrimitives.CreateChild(rootTransform, "BadgeSlot", typeof(RectTransform));
		RectTransform badgeSlot = badgeSlotGo.GetComponent<RectTransform>();
		badgeSlot.offsetMin = Vector2.zero;
		badgeSlot.offsetMax = Vector2.zero;

		GameObject badgeStageGo = UiPrimitives.CreateChild(badgeSlot, "BadgeStage", typeof(RectTransform));
		RectTransform badgeStage = badgeStageGo.GetComponent<RectTransform>();
		UiPrimitives.StretchFull(badgeStage);
		AspectRatioFitter stageArf = badgeStageGo.AddComponent<AspectRatioFitter>();
		stageArf.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
		stageArf.aspectRatio = 1f;

		Image pingRingA = CreatePingRing(badgeStage, "PingRingA");
		Image pingRingB = CreatePingRing(badgeStage, "PingRingB");

		if (badgeSprite != null) {
			CreateBadgeLogo(badgeStage, badgeSprite);
		}
		return (badgeSlot, badgeStage, pingRingA, pingRingB);
	}

	internal static (RectTransform fill, Image fillImage) CreateTimeoutBar(
		Transform parent,
		Color? accentColor,
		float height
	) {
		GameObject barTrack = UiPrimitives.CreateChild(
			parent, "TimeoutTrack", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
		Image trackImg = barTrack.GetComponent<Image>();
		trackImg.color = ScreenTheme.GaugeTrack;
		trackImg.raycastTarget = false;
		UiPrimitives.SetFixedHeight(barTrack.GetComponent<LayoutElement>(), height, flexibleWidth: 1f);

		GameObject barFill = UiPrimitives.CreateChild(barTrack.transform, "TimeoutFill", typeof(RectTransform), typeof(Image));
		RectTransform fillRt = barFill.GetComponent<RectTransform>();
		fillRt.anchorMin = Vector2.zero;
		fillRt.anchorMax = Vector2.one;
		fillRt.offsetMin = Vector2.zero;
		fillRt.offsetMax = Vector2.zero;
		Image fillImg = barFill.GetComponent<Image>();
		fillImg.color = accentColor ?? ScreenTheme.VariantAccent;
		fillImg.raycastTarget = false;
		return (fillRt, fillImg);
	}

	private static void CreateBadgeLogo(Transform badgeStage, Sprite badgeSprite) {
		GameObject logoGo = UiPrimitives.CreateChild(badgeStage, "BadgeLogo", typeof(RectTransform), typeof(Image));
		RectTransform logoRt = logoGo.GetComponent<RectTransform>();
		logoRt.anchorMin = new Vector2(0.14f, 0.14f);
		logoRt.anchorMax = new Vector2(0.86f, 0.86f);
		logoRt.offsetMin = Vector2.zero;
		logoRt.offsetMax = Vector2.zero;
		Image logoImg = logoGo.GetComponent<Image>();
		logoImg.sprite = badgeSprite;
		logoImg.color = Color.white;
		logoImg.preserveAspect = true;
		logoImg.raycastTarget = false;
	}

	private static Image CreatePingRing(Transform parent, string name) {
		GameObject ringGo = UiPrimitives.CreateChild(parent, name, typeof(RectTransform), typeof(Image));
		RectTransform rt = ringGo.GetComponent<RectTransform>();
		rt.anchorMin = new Vector2(0.14f, 0.14f);
		rt.anchorMax = new Vector2(0.86f, 0.86f);
		rt.offsetMin = Vector2.zero;
		rt.offsetMax = Vector2.zero;
		Image img = ringGo.GetComponent<Image>();
		img.sprite = ScreenAssets.CircleRing;
		img.preserveAspect = true;
		img.color = Color.clear;
		img.raycastTarget = false;
		return img;
	}
}
