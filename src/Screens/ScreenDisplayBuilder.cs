// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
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
			container.GetComponent<VerticalLayoutGroup>(), spacing: 2f, alignment: TextAnchor.MiddleCenter);

		ScreenBuilder.ConfigureFlexibleHeight(container.GetComponent<LayoutElement>(), height);

		TextMeshProUGUI titleLabel = CreateReadoutLine(
			container.transform, "Title", (title ?? string.Empty).ToUpperInvariant(),
			minSize: 14f, maxSize: 22f, ScreenTheme.TextPrimary, preferredHeight: 28f, flexibleHeight: 0f);
		titleLabel.characterSpacing = 1f;

		TextMeshProUGUI valueLabel = CreateReadoutLine(
			container.transform, "Value", initialValue ?? "-",
			minSize: 24f, maxSize: 68f, ScreenTheme.TextPrimary, preferredHeight: 80f, flexibleHeight: 0f);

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
	/// Creates a word-wrapped text label that expands vertically inside a <see cref="VerticalLayoutGroup"/>.
	/// </summary>
	public static TextMeshProUGUI CreateWrappedText(Transform parent, string text, Color color, float fontSize = 13f) {
		TextMeshProUGUI label = UiPrimitives.CreateLabel(parent, text ?? string.Empty, fontSize, color);
		label.alignment = TextAlignmentOptions.TopLeft;
		label.enableWordWrapping = true;
		label.overflowMode = TextOverflowModes.Overflow;
		label.lineSpacing = 18f;
		label.raycastTarget = false;
		LayoutElement le = label.gameObject.AddComponent<LayoutElement>();
		le.flexibleWidth = 1f;
		return label;
	}

	/// <summary>
	/// Creates a recessed inline detail panel displaying wrapped metadata text.
	/// </summary>
	public static GameObject CreateInlineDrawer(Transform parent, string detail, float fontSize = 12f) {
		GameObject drawer = UiPrimitives.CreateChild(
			parent,
			"InlineDrawer",
			typeof(RectTransform),
			typeof(Image),
			typeof(VerticalLayoutGroup),
			typeof(LayoutElement)
		);
		UiPrimitives.ConfigureSlicedImage(
			drawer.GetComponent<Image>(), ScreenAssets.FlatFill, ScreenTheme.WellFill, raycastTarget: false);
		UiPrimitives.ConfigureVerticalLayout(
			drawer.GetComponent<VerticalLayoutGroup>(),
			spacing: 2f,
			padding: new RectOffset(10, 8, 5, 5)
		);
		CreateWrappedText(drawer.transform, detail, ScreenTheme.TextMuted, fontSize: fontSize);
		return drawer;
	}

	/// <summary>
	/// Adds a metric row, or a tap-to-expand button with an inline detail drawer when <paramref name="detail"/> is present.
	/// </summary>
	public static void CreateExpandableMetricRow(
		Transform parent,
		RectTransform layoutRoot,
		string label,
		string value,
		string detail,
		float metricHeight = 22f,
		float buttonHeight = 26f
	) {
		string safeLabel = label ?? string.Empty;
		if (string.IsNullOrWhiteSpace(detail)) {
			CreateMetricRow(parent, safeLabel, value ?? string.Empty, height: metricHeight);
			return;
		}

		GameObject drawer = null;
		bool open = false;
		string rowText = string.IsNullOrWhiteSpace(value) ? safeLabel : $"{safeLabel}  [{value}]";
		Button btn = null;
		btn = ScreenListBuilder.CreateItem(
			parent,
			rowText,
			ScreenAssets.ChevronRight,
			() => ScreenListBuilder.SetItemIcon(btn, ScreenBuilder.ToggleCollapsibleBody(drawer, layoutRoot, ref open)),
			height: buttonHeight,
			iconColor: ScreenTheme.TextMuted
		);
		TextMeshProUGUI btnLbl = btn.GetComponentInChildren<TextMeshProUGUI>();
		if (btnLbl != null) btnLbl.fontSize = 13f;

		drawer = CreateInlineDrawer(parent, detail);
		drawer.SetActive(false);
	}

	/// <summary>
	/// Renders a striped multi-column table with a styled header row and equal-width columns.
	/// </summary>
	public static void CreateTable(Transform parent, IReadOnlyList<IReadOnlyList<string>> rows) {
		if (rows == null || rows.Count == 0) return;

		for (int r = 0; r < rows.Count; r++) {
			IReadOnlyList<string> cells = rows[r];
			if (cells == null || cells.Count == 0) continue;

			bool isHeader = r == 0;
			GameObject rowObj = UiPrimitives.CreateChild(
				parent,
				$"TableRow_{r}",
				typeof(RectTransform),
				typeof(Image),
				typeof(HorizontalLayoutGroup),
				typeof(LayoutElement)
			);
			Color rowColor = isHeader ? ScreenTheme.PanelFill : (r % 2 == 0 ? ScreenTheme.RowFill : ScreenTheme.WellFill);
			UiPrimitives.ConfigureSlicedImage(rowObj.GetComponent<Image>(), ScreenAssets.FlatFill, rowColor, raycastTarget: false);

			UiPrimitives.ConfigureHorizontalLayout(
				rowObj.GetComponent<HorizontalLayoutGroup>(),
				spacing: 6f,
				padding: new RectOffset(6, 6, 4, 4),
				expandWidth: true,
				expandHeight: false,
				alignment: TextAnchor.UpperLeft
			);

			LayoutElement rowLayout = rowObj.GetComponent<LayoutElement>();
			rowLayout.flexibleWidth = 1f;
			rowLayout.minHeight = 22f;

			for (int c = 0; c < cells.Count; c++) {
				TextMeshProUGUI cellText = UiPrimitives.CreateLabel(
					rowObj.transform,
					cells[c] ?? string.Empty,
					isHeader ? 12f : 11f,
					isHeader ? ScreenTheme.TextPrimary : ScreenTheme.TextMuted,
					isHeader ? FontStyles.Bold : FontStyles.Normal
				);
				cellText.alignment = TextAlignmentOptions.TopLeft;
				cellText.enableWordWrapping = true;
				cellText.raycastTarget = false;
				LayoutElement le = cellText.gameObject.AddComponent<LayoutElement>();
				le.minWidth = 0f;
				le.preferredWidth = 0f;
				le.flexibleWidth = 1f;
				le.minHeight = 16f;
			}
		}
	}

	/// <summary>
	/// Enables direct pointer clicking on TMP <c>&lt;link="Id"&gt;</c> spans inside a WorldSpace
	/// <see cref="TextMeshProUGUI"/> label.
	/// </summary>
	public static void AttachLinkHandler(
		TextMeshProUGUI label,
		Action<string> onLinkClick,
		Action onNonLinkClick = null
	) {
		if (label == null || onLinkClick == null) return;
		label.raycastTarget = true;
		if (!label.TryGetComponent(out ScreenTmpLinkHandler handler)) {
			handler = label.gameObject.AddComponent<ScreenTmpLinkHandler>();
		}
		handler.Label = label;
		handler.OnLinkClick = onLinkClick;
		handler.OnNonLinkClick = onNonLinkClick;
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
			track.GetComponent<Image>(), ScreenAssets.PillFill, ScreenTheme.GaugeTrack, raycastTarget: false);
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

	/// <summary>
	/// Creates a compact vertical stat tile (muted caption above a bold auto-sizing value)
	/// suitable for horizontal stat strips on console displays.
	/// </summary>
	public static (TextMeshProUGUI caption, TextMeshProUGUI value) CreateStatTile(
		Transform parent,
		string name,
		string captionText,
		string initialValue = "-",
		TextAlignmentOptions alignment = TextAlignmentOptions.Left,
		float captionSize = 12f,
		float valueMinSize = 12f,
		float valueMaxSize = 19f,
		float captionHeight = 16f,
		float valueHeight = 26f
	) {
		GameObject cell = UiPrimitives.CreateChild(
			parent, name, typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
		UiPrimitives.ConfigureVerticalLayout(cell.GetComponent<VerticalLayoutGroup>(), spacing: 2f);
		LayoutElement le = cell.GetComponent<LayoutElement>();
		le.flexibleWidth = 1f;
		le.flexibleHeight = 1f;

		TextMeshProUGUI caption = UiPrimitives.CreateLabel(cell.transform, captionText, captionSize, ScreenTheme.TextMuted);
		caption.alignment = alignment;
		caption.enableWordWrapping = false;
		caption.raycastTarget = false;
		UiPrimitives.SetFixedHeight(caption.gameObject.AddComponent<LayoutElement>(), captionHeight, flexibleWidth: 1f);

		TextMeshProUGUI value = UiPrimitives.CreateLabel(cell.transform, initialValue, valueMaxSize, ScreenTheme.TextPrimary, FontStyles.Bold);
		value.alignment = alignment;
		value.enableWordWrapping = false;
		value.enableAutoSizing = true;
		value.fontSizeMin = valueMinSize;
		value.fontSizeMax = valueMaxSize;
		value.raycastTarget = false;
		UiPrimitives.SetFixedHeight(value.gameObject.AddComponent<LayoutElement>(), valueHeight, flexibleWidth: 1f);

		return (caption, value);
	}

	/// <summary>
	/// Creates a compact framed stat card (muted caption above a bold auto-sized value) suitable for
	/// tablet and compact terminal readouts.
	/// </summary>
	public static TextMeshProUGUI CreateStatCard(
		Transform parent,
		string caption,
		string initialValue = "-",
		float height = 42f,
		TextAlignmentOptions alignment = TextAlignmentOptions.Left
	) => CreateLabeledStatCard(parent, caption, initialValue, height, alignment).Value;

	/// <summary>
	/// Creates a compact framed stat card returning its root <see cref="GameObject"/>, caption label,
	/// and value label so callers can hide or relabel cards dynamically (e.g. species-specific views).
	/// </summary>
	public static (GameObject Card, TextMeshProUGUI Caption, TextMeshProUGUI Value) CreateLabeledStatCard(
		Transform parent,
		string caption,
		string initialValue = "-",
		float height = 42f,
		TextAlignmentOptions alignment = TextAlignmentOptions.Left
	) {
		GameObject card = UiPrimitives.CreateChild(
			parent, $"Stat_{caption}", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));
		UiPrimitives.ConfigureSlicedImage(card.GetComponent<Image>(), ScreenAssets.FlatFill, ScreenTheme.RowFill, raycastTarget: false);
		UiPrimitives.ConfigureVerticalLayout(
			card.GetComponent<VerticalLayoutGroup>(), spacing: 1f, padding: new RectOffset(7, 7, 4, 4), alignment: TextAnchor.MiddleLeft);
		LayoutElement le = card.GetComponent<LayoutElement>();
		le.flexibleWidth = 1f;
		le.minHeight = height;
		le.preferredHeight = height;

		TextMeshProUGUI capLbl = UiPrimitives.CreateLabel(card.transform, caption, 10f, ScreenTheme.TextMuted, FontStyles.Bold);
		capLbl.alignment = alignment;
		capLbl.enableWordWrapping = false;
		capLbl.overflowMode = TextOverflowModes.Ellipsis;
		capLbl.raycastTarget = false;
		UiPrimitives.SetFixedHeight(capLbl.gameObject.AddComponent<LayoutElement>(), 13f, flexibleWidth: 1f);

		TextMeshProUGUI valLbl = UiPrimitives.CreateLabel(card.transform, initialValue, 14f, ScreenTheme.TextPrimary, FontStyles.Bold);
		valLbl.alignment = alignment;
		valLbl.enableWordWrapping = false;
		valLbl.enableAutoSizing = true;
		valLbl.fontSizeMin = 10f;
		valLbl.fontSizeMax = 15f;
		valLbl.overflowMode = TextOverflowModes.Ellipsis;
		valLbl.raycastTarget = false;
		UiPrimitives.SetFixedHeight(valLbl.gameObject.AddComponent<LayoutElement>(), 19f, flexibleWidth: 1f);

		return (card, capLbl, valLbl);
	}

	/// <summary>
	/// Creates an auto-sizing centred text row used for readout titles, values, and units.
	/// </summary>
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

/// <summary>
/// Handles pointer clicks on WorldSpace TMP <c>&lt;link&gt;</c> tags and dispatches the link ID.
/// </summary>
internal sealed class ScreenTmpLinkHandler : MonoBehaviour, IPointerClickHandler {
	/// <summary>Target TMP label inspected for <c>&lt;link&gt;</c> intersections.</summary>
	public TextMeshProUGUI Label;

	/// <summary>Invoked with the clicked link ID when the pointer hits a <c>&lt;link&gt;</c> span.</summary>
	public Action<string> OnLinkClick;

	/// <summary>Optional fallback invoked when the label is clicked outside any link span.</summary>
	public Action OnNonLinkClick;

	/// <inheritdoc />
	public void OnPointerClick(PointerEventData eventData) {
		if (Label == null || eventData == null) return;
		Camera cam = eventData.pressEventCamera != null ? eventData.pressEventCamera : Camera.main;
		int linkIndex = TMP_TextUtilities.FindIntersectingLink(Label, eventData.position, cam);
		if (Label.textInfo != null && linkIndex >= 0 && linkIndex < Label.textInfo.linkCount) {
			string linkId = Label.textInfo.linkInfo[linkIndex].GetLinkID();
			if (!string.IsNullOrWhiteSpace(linkId)) {
				OnLinkClick?.Invoke(linkId);
				return;
			}
		}
		OnNonLinkClick?.Invoke();
	}
}
