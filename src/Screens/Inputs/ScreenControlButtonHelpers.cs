// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Stationeers.UiKit;

/// <summary>
/// Internal toggle, checkbox, and tab-bar builders backing <see cref="ScreenButtonBuilder"/>.
/// </summary>
internal static class ScreenControlButtonHelpers {
	internal static Toggle CreateToggle(
		Transform parent,
		string label,
		bool initialValue,
		Action<bool> onChanged,
		float height
	) {
		GameObject row = UiPrimitives.CreateChild(
			parent, $"Toggle_{label}",
			typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup), typeof(Toggle), typeof(LayoutElement));

		Image rowBackground = UiPrimitives.ConfigureSlicedImage(
			row.GetComponent<Image>(), ScreenAssets.FlatFill, Color.white);

		UiPrimitives.ConfigureHorizontalLayout(
			row.GetComponent<HorizontalLayoutGroup>(),
			spacing: 10f,
			padding: new RectOffset(10, 6, 4, 4),
			expandHeight: true
		);

		UiPrimitives.SetFixedHeight(row.GetComponent<LayoutElement>(), height, flexibleWidth: 1f);

		TextMeshProUGUI textLabel = UiPrimitives.CreateLabel(row.transform, label, 15f, ScreenTheme.TextPrimary);
		textLabel.enableWordWrapping = false;
		textLabel.overflowMode = TextOverflowModes.Ellipsis;
		textLabel.raycastTarget = false;
		textLabel.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

		var (pillBg, pillText) = ScreenDisplayBuilder.CreateStatusBadge(
			row.transform, initialValue ? "ON" : "OFF",
			initialValue ? ScreenVariant.Success : ScreenVariant.Neutral,
			height: height - 8f, width: 64f);

		ScreenToggleBadge badge = row.AddComponent<ScreenToggleBadge>();
		badge.PillBg = pillBg;
		badge.PillText = pillText;

		Toggle toggle = row.GetComponent<Toggle>();
		toggle.navigation = UiPrimitives.NoNavigation;
		toggle.targetGraphic = rowBackground;
		toggle.colors = ScreenTheme.RowColors;
		toggle.SetIsOnWithoutNotify(initialValue);

		toggle.onValueChanged.AddListener(isOn => {
			badge.UpdateVisual(isOn);
			onChanged?.Invoke(isOn);
		});
		ScreenAudio.Attach(row);

		return toggle;
	}

	internal static void SetToggleState(Toggle toggle, bool isOn) {
		if (toggle == null) return;
		toggle.SetIsOnWithoutNotify(isOn);
		if (toggle.TryGetComponent(out ScreenToggleBadge badge)) {
			badge.UpdateVisual(isOn);
		}
	}
}

/// <summary>
/// Internal labelled stepper row builder backing <see cref="ScreenButtonBuilder"/>.
/// </summary>
internal static class ScreenStepperHelpers {
	internal static TextMeshProUGUI CreateStepperRow(
		Transform parent,
		string title,
		string initialValue,
		Action<int> onStep,
		float height,
		float buttonWidth,
		float spacing
	) {
		if (!string.IsNullOrEmpty(title)) {
			TextMeshProUGUI header = UiPrimitives.CreateLabel(parent, title, 11f, ScreenTheme.TextMuted, FontStyles.Bold);
			header.alignment = TextAlignmentOptions.MidlineLeft;
			header.enableWordWrapping = false;
			header.raycastTarget = false;
			UiPrimitives.SetFixedHeight(header.gameObject.AddComponent<LayoutElement>(), 16f, flexibleWidth: 1f);
		}

		string rowName = string.IsNullOrEmpty(title) ? "StepperRow" : $"{title}Row";
		GameObject row = ScreenBuilder.CreateRow(parent, rowName, height: height, spacing: spacing);
		ScreenButtonBuilder.Create(row.transform, "<", () => onStep?.Invoke(-1), height: height, width: buttonWidth, variant: ScreenVariant.Neutral);

		TextMeshProUGUI value = UiPrimitives.CreateLabel(row.transform, initialValue ?? string.Empty, 13f, ScreenTheme.TextPrimary, FontStyles.Bold);
		value.alignment = TextAlignmentOptions.Center;
		value.enableWordWrapping = false;
		value.enableAutoSizing = true;
		value.fontSizeMin = 10f;
		value.fontSizeMax = 13f;
		value.overflowMode = TextOverflowModes.Ellipsis;
		value.raycastTarget = false;
		UiPrimitives.SetFixedHeight(value.gameObject.AddComponent<LayoutElement>(), height, flexibleWidth: 1f);

		ScreenButtonBuilder.Create(row.transform, ">", () => onStep?.Invoke(1), height: height, width: buttonWidth, variant: ScreenVariant.Neutral);
		return value;
	}
}

/// <summary>
/// Internal checkbox builder backing <see cref="ScreenButtonBuilder"/>.
/// </summary>
internal static class ScreenCheckboxHelpers {
	internal static Toggle CreateCheckbox(
		Transform parent,
		string label,
		bool initialValue,
		Action<bool> onChanged,
		float width,
		float height,
		float fontSize
	) {
		GameObject row = UiPrimitives.CreateChild(
			parent, $"Chk_{label}", typeof(RectTransform), typeof(Image), typeof(Toggle), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
		UiPrimitives.SetFixedSize(row.GetComponent<LayoutElement>(), width, height);

		Image hitBg = row.GetComponent<Image>();
		hitBg.color = Color.clear;
		hitBg.raycastTarget = true;

		UiPrimitives.ConfigureHorizontalLayout(
			row.GetComponent<HorizontalLayoutGroup>(),
			spacing: 5f,
			padding: new RectOffset(3, 4, 0, 0),
			expandHeight: false,
			alignment: TextAnchor.MiddleLeft
		);

		float boxSize = Mathf.Clamp(height - 8f, 13f, 18f);
		GameObject box = UiPrimitives.CreateChild(row.transform, "Box", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
		UiPrimitives.SetFixedSize(box.GetComponent<LayoutElement>(), boxSize, boxSize);
		Image boxBg = UiPrimitives.ConfigureSlicedImage(box.GetComponent<Image>(), ScreenAssets.FramedWell, Color.white, raycastTarget: false);

		Image check = UiPrimitives.CreateStretchedImage(
			box.transform, "Checkmark", UiAssets.Checkmark, ScreenTheme.TextPrimary,
			raycastTarget: false, sliced: false,
			offsetMin: new Vector2(2f, 2f), offsetMax: new Vector2(-2f, -2f));
		check.preserveAspect = true;

		TextMeshProUGUI textLbl = UiPrimitives.CreateLabel(row.transform, label, fontSize, ScreenTheme.TextPrimary, FontStyles.Bold);
		textLbl.enableWordWrapping = false;
		textLbl.raycastTarget = false;
		textLbl.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

		Toggle toggle = row.GetComponent<Toggle>();
		toggle.navigation = UiPrimitives.NoNavigation;
		toggle.targetGraphic = boxBg;
		toggle.graphic = check;
		toggle.colors = ScreenTheme.WellControlColors;
		toggle.SetIsOnWithoutNotify(initialValue);
		toggle.onValueChanged.AddListener(v => onChanged?.Invoke(v));
		ScreenAudio.Attach(row);

		return toggle;
	}
}

/// <summary>
/// Internal tab-bar and action-pad helpers backing <see cref="ScreenButtonBuilder"/>.
/// </summary>
internal static class ScreenTabAndPadHelpers {
	private const string TitleLabelName = "TitleLabel";
	private const string SubtitleLabelName = "SubtitleLabel";
	private const string TabUnderlineName = "Underline";

	internal static Button CreateActionPad(
		Transform parent,
		string title,
		Action onClick,
		ScreenVariant variant,
		string subtitle,
		float height,
		float width
	) {
		GameObject pad = UiPrimitives.CreateChild(
			parent, $"Pad_{title}", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));

		Image background = UiPrimitives.ConfigureSlicedImage(
			pad.GetComponent<Image>(), ScreenAssets.PadFill, Color.white);

		Button button = UiPrimitives.ConfigureButton(
			pad.GetComponent<Button>(), background, ScreenTheme.InteractiveColors(variant), onClick);
		ScreenAudio.Attach(pad);

		LayoutElement layoutElement = pad.GetComponent<LayoutElement>();
		if (width > 0f) {
			layoutElement.preferredWidth = width;
			layoutElement.minWidth = width;
			layoutElement.flexibleWidth = 0f;
		} else {
			layoutElement.flexibleWidth = 1f;
		}
		if (height > 0f) {
			UiPrimitives.SetFixedHeight(layoutElement, height);
		} else {
			layoutElement.flexibleHeight = 1f;
		}

		Color textColor = ScreenTheme.GetVariantColors(variant).text;
		if (subtitle == null) {
			TextMeshProUGUI titleLabel = UiPrimitives.CreateCenteredLabel(
				pad.transform, (title ?? string.Empty).ToUpperInvariant(),
				fontSize: 38f, color: textColor, paddingX: 12f, paddingY: 8f, style: FontStyles.Bold);
			titleLabel.gameObject.name = TitleLabelName;
			titleLabel.enableAutoSizing = true;
			titleLabel.fontSizeMin = 14f;
			titleLabel.fontSizeMax = 38f;
		} else {
			UiPrimitives.ConfigureVerticalLayout(
				pad.AddComponent<VerticalLayoutGroup>(),
				spacing: 2f,
				padding: new RectOffset(10, 10, 6, 6),
				expandHeight: true,
				alignment: TextAnchor.MiddleCenter
			);
			TextMeshProUGUI titleLabel = CreatePadStackLine(pad.transform, TitleLabelName, title, 15f, FontStyles.Normal, textColor);
			titleLabel.alpha = 0.85f;
			CreatePadStackLine(pad.transform, SubtitleLabelName, subtitle, 18f, FontStyles.Bold, textColor);
		}

		return button;
	}

	internal static GameObject CreateTabBar(Transform parent, string name, float height) {
		GameObject bar = UiPrimitives.CreateChild(
			parent, name, typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));

		UiPrimitives.ConfigureHorizontalLayout(
			bar.GetComponent<HorizontalLayoutGroup>(),
			spacing: 4f,
			expandHeight: true,
			alignment: TextAnchor.MiddleRight
		);

		UiPrimitives.SetFixedHeight(bar.GetComponent<LayoutElement>(), height, flexibleWidth: 0f);
		return bar;
	}

	internal static Button CreateTab(Transform tabBar, string label, Action onClick, float width) {
		GameObject tab = UiPrimitives.CreateChild(
			tabBar, $"Tab_{label}", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));

		Image background = UiPrimitives.ConfigureSlicedImage(
			tab.GetComponent<Image>(), ScreenAssets.FlatFill, Color.white);

		Button button = UiPrimitives.ConfigureButton(
			tab.GetComponent<Button>(), background, ScreenTheme.TabColors(active: false), onClick);
		ScreenAudio.Attach(tab);

		LayoutElement layoutElement = tab.GetComponent<LayoutElement>();
		layoutElement.preferredWidth = width;
		layoutElement.minWidth = width;
		layoutElement.flexibleWidth = 0f;
		layoutElement.flexibleHeight = 1f;

		GameObject underline = UiPrimitives.CreateChild(tab.transform, TabUnderlineName, typeof(RectTransform), typeof(Image));
		RectTransform underlineRect = underline.GetComponent<RectTransform>();
		underlineRect.anchorMin = new Vector2(0f, 0f);
		underlineRect.anchorMax = new Vector2(1f, 0f);
		underlineRect.pivot = new Vector2(0.5f, 0f);
		underlineRect.offsetMin = Vector2.zero;
		underlineRect.offsetMax = new Vector2(0f, 2f);
		Image underlineImage = underline.GetComponent<Image>();
		underlineImage.color = ScreenTheme.PanelBorder;
		underlineImage.raycastTarget = false;

		TextMeshProUGUI textLabel = UiPrimitives.CreateCenteredLabel(
			tab.transform, (label ?? string.Empty).ToUpperInvariant(),
			fontSize: 13f, color: ScreenTheme.TextPrimary,
			paddingX: 6f, paddingY: 2f, style: FontStyles.Bold, characterSpacing: 1.2f);
		textLabel.gameObject.name = TitleLabelName;
		textLabel.enableWordWrapping = false;

		ScreenButtonBuilder.SetTabActive(button, false);
		return button;
	}

	private static TextMeshProUGUI CreatePadStackLine(
		Transform parent,
		string name,
		string text,
		float maxSize,
		FontStyles style,
		Color color
	) {
		TextMeshProUGUI label = UiPrimitives.CreateLabel(parent, text, maxSize, color, style);
		label.gameObject.name = name;
		label.alignment = TextAlignmentOptions.Center;
		label.enableWordWrapping = false;
		label.enableAutoSizing = true;
		label.fontSizeMin = 10f;
		label.fontSizeMax = maxSize;
		label.raycastTarget = false;
		return label;
	}
}
