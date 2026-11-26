// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Stationeers.UiKit;

/// <summary>
/// Builds display widgets (readouts, metric rows, status badges, and gauges) that can be
/// updated in-place on in-game Consoles, Computers, and Laptops.
/// </summary>
public static class ScreenDisplayBuilder {
	/// <summary>
	/// Creates a centred readout (title, large value, and unit) and returns the text handles for live updates.
	/// </summary>
	public static (TextMeshProUGUI titleLabel, TextMeshProUGUI valueLabel, TextMeshProUGUI unitLabel) CreateReadout(
		Transform parent,
		string title,
		string initialValue = "-",
		string unit = null,
		float height = -1f
	) {
		GameObject container = UiPrimitives.CreateChild(
			parent, "Readout", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));

		UiPrimitives.ConfigureVerticalLayout(
			container.GetComponent<VerticalLayoutGroup>(), spacing: 4f, alignment: TextAnchor.MiddleCenter);

		ScreenBuilder.ConfigureFlexibleHeight(container.GetComponent<LayoutElement>(), height);

		TextMeshProUGUI titleLabel = CreateReadoutLine(
			container.transform, "Title", (title ?? string.Empty).ToUpperInvariant(),
			minSize: 14f, maxSize: 22f, ScreenTheme.TextPrimary, preferredHeight: 28f, flexibleHeight: 0f);
		titleLabel.characterSpacing = 1f;

		TextMeshProUGUI valueLabel = CreateReadoutLine(
			container.transform, "Value", initialValue ?? "-",
			minSize: 24f, maxSize: 68f, ScreenTheme.TextPrimary, preferredHeight: -1f, flexibleHeight: 1f);

		TextMeshProUGUI unitLabel = CreateReadoutLine(
			container.transform, "Unit", unit ?? string.Empty,
			minSize: 14f, maxSize: 22f, ScreenTheme.TextPrimary, preferredHeight: 28f, flexibleHeight: 0f);
		unitLabel.gameObject.SetActive(!string.IsNullOrEmpty(unit));

		return (titleLabel, valueLabel, unitLabel);
	}

	/// <summary>
	/// Creates a compact key-value metric row with a muted left label and bold right-aligned value.
	/// </summary>
	public static (TextMeshProUGUI labelText, TextMeshProUGUI valueText) CreateMetricRow(
		Transform parent,
		string label,
		string initialValue = "",
		float height = 26f
	) {
		GameObject row = ScreenBuilder.CreateRow(parent, "MetricRow", height, spacing: 8f);

		TextMeshProUGUI labelText = UiPrimitives.CreateLabel(row.transform, label, 15f, ScreenTheme.TextMuted);
		labelText.enableWordWrapping = false;
		labelText.overflowMode = TextOverflowModes.Ellipsis;
		labelText.raycastTarget = false;
		LayoutElement labelLayout = labelText.gameObject.AddComponent<LayoutElement>();
		labelLayout.flexibleWidth = 1f;
		labelLayout.preferredHeight = height;

		TextMeshProUGUI valueText = UiPrimitives.CreateLabel(
			row.transform, initialValue, 15f, ScreenTheme.TextPrimary, FontStyles.Bold);
		valueText.alignment = TextAlignmentOptions.MidlineRight;
		valueText.enableWordWrapping = false;
		valueText.raycastTarget = false;
		LayoutElement valueLayout = valueText.gameObject.AddComponent<LayoutElement>();
		valueLayout.flexibleWidth = 0f;
		valueLayout.preferredHeight = height;

		return (labelText, valueText);
	}

	/// <summary>
	/// Creates a flat coloured status badge (e.g. <c>ONLINE</c>, <c>OFFLINE</c>, <c>PRESSURISING</c>).
	/// </summary>
	public static (Image background, TextMeshProUGUI label) CreateStatusBadge(
		Transform parent,
		string text,
		ScreenVariant variant = ScreenVariant.Neutral,
		float height = 30f,
		float width = -1f
	) {
		GameObject badge = UiPrimitives.CreateChild(
			parent, "StatusBadge", typeof(RectTransform), typeof(Image), typeof(LayoutElement));

		var (fillColor, textColor) = ScreenTheme.GetVariantColors(variant);
		Image background = UiPrimitives.ConfigureSlicedImage(
			badge.GetComponent<Image>(), ScreenAssets.FlatFill, fillColor, raycastTarget: false);

		UiPrimitives.SetFixedSize(badge.GetComponent<LayoutElement>(), width, height);

		TextMeshProUGUI label = UiPrimitives.CreateCenteredLabel(
			badge.transform, (text ?? string.Empty).ToUpperInvariant(),
			fontSize: 15f, color: textColor, paddingX: 8f, paddingY: 2f,
			style: FontStyles.Bold, characterSpacing: 1f);
		label.enableWordWrapping = false;
		label.enableAutoSizing = true;
		label.fontSizeMin = 11f;
		label.fontSizeMax = 15f;

		return (background, label);
	}

	/// <summary>
	/// Updates a status badge's text and colour in-place.
	/// </summary>
	public static void SetStatusBadge(Image background, TextMeshProUGUI label, string text, ScreenVariant variant) {
		var (fillColor, textColor) = ScreenTheme.GetVariantColors(variant);
		if (background != null) {
			background.color = fillColor;
		}
		if (label != null) {
			if (text != null) {
				label.text = text.ToUpperInvariant();
			}
			label.color = textColor;
		}
	}

	/// <summary>
	/// Creates a horizontal pill bar or vertical column gauge with an optional text readout overlay.
	/// Update the fill level via <see cref="ScreenGauge.SetValue"/>.
	/// </summary>
	public static ScreenGauge CreateGauge(
		Transform parent,
		float initialValue = 0f,
		ScreenVariant variant = ScreenVariant.Success,
		bool vertical = false,
		float thickness = 24f,
		string initialLabel = null
	) {
		GameObject track = UiPrimitives.CreateChild(
			parent, "Gauge",
			typeof(RectTransform), typeof(Image), typeof(UnityEngine.UI.Mask), typeof(LayoutElement), typeof(ScreenGauge));

		UiPrimitives.ConfigureSlicedImage(
			track.GetComponent<Image>(), ScreenAssets.PillFill, ScreenTheme.WellFill, raycastTarget: false);
		track.GetComponent<UnityEngine.UI.Mask>().showMaskGraphic = true;

		LayoutElement layoutElement = track.GetComponent<LayoutElement>();
		if (vertical) {
			layoutElement.preferredWidth = thickness;
			layoutElement.minWidth = thickness;
			layoutElement.flexibleWidth = 0f;
			layoutElement.flexibleHeight = 1f;
		} else {
			UiPrimitives.SetFixedHeight(layoutElement, thickness, flexibleWidth: 1f);
		}

		Color fillColor = ScreenTheme.GetVariantColors(variant).fill;
		Image fill = UiPrimitives.CreateStretchedImage(
			track.transform, "Fill", ScreenAssets.PillFill, fillColor, raycastTarget: false);

		TextMeshProUGUI label = null;
		if (initialLabel != null) {
			label = UiPrimitives.CreateCenteredLabel(
				track.transform, initialLabel, fontSize: 13f, color: ScreenTheme.TextPrimary,
				paddingX: 4f, paddingY: 2f, style: FontStyles.Bold);
			label.enableWordWrapping = false;
			if (vertical) {
				label.alignment = TextAlignmentOptions.Bottom;
				UiPrimitives.StretchFull(label.rectTransform, paddingX: 2f, paddingY: 6f);
			}
		}

		ScreenGauge gauge = track.GetComponent<ScreenGauge>();
		gauge.Fill = fill;
		gauge.Label = label;
		gauge.IsVertical = vertical;
		gauge.SetValue(initialValue);

		return gauge;
	}

	private static TextMeshProUGUI CreateReadoutLine(
		Transform parent,
		string name,
		string text,
		float minSize,
		float maxSize,
		Color color,
		float preferredHeight,
		float flexibleHeight
	) {
		TextMeshProUGUI label = UiPrimitives.CreateLabel(parent, text, maxSize, color, FontStyles.Bold);
		label.gameObject.name = name;
		label.alignment = TextAlignmentOptions.Center;
		label.enableWordWrapping = false;
		label.enableAutoSizing = true;
		label.fontSizeMin = minSize;
		label.fontSizeMax = maxSize;
		label.raycastTarget = false;

		LayoutElement layoutElement = label.gameObject.AddComponent<LayoutElement>();
		layoutElement.flexibleWidth = 1f;
		layoutElement.flexibleHeight = flexibleHeight;
		if (preferredHeight > 0f) {
			layoutElement.preferredHeight = preferredHeight;
			layoutElement.minHeight = preferredHeight;
		}

		return label;
	}
}
