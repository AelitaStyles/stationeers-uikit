// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Stationeers.UiKit;

/// <summary>
/// Internal table, gauge, and expandable-drawer builders backing <see cref="ScreenDisplayBuilder"/>.
/// </summary>
internal static class ScreenDisplayWidgetHelpers {
	internal static void CreateExpandableMetricRow(
		Transform parent,
		RectTransform layoutRoot,
		string label,
		string value,
		string detail,
		float metricHeight,
		float buttonHeight
	) {
		string safeLabel = label ?? string.Empty;
		if (string.IsNullOrWhiteSpace(detail)) {
			ScreenDisplayBuilder.CreateMetricRow(parent, safeLabel, value ?? string.Empty, height: metricHeight);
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

		drawer = ScreenDisplayBuilder.CreateInlineDrawer(parent, detail);
		drawer.SetActive(false);
	}

	internal static void CreateTable(Transform parent, IReadOnlyList<IReadOnlyList<string>> rows) {
		if (rows == null || rows.Count == 0) return;

		for (int r = 0; r < rows.Count; r++) {
			IReadOnlyList<string> cells = rows[r];
			if (cells == null || cells.Count == 0) continue;
			CreateTableRow(parent, r, cells);
		}
	}

	private static void CreateTableRow(Transform parent, int rowIndex, IReadOnlyList<string> cells) {
		bool isHeader = rowIndex == 0;
		GameObject rowObj = UiPrimitives.CreateChild(
			parent,
			$"TableRow_{rowIndex}",
			typeof(RectTransform),
			typeof(Image),
			typeof(HorizontalLayoutGroup),
			typeof(LayoutElement)
		);
		Color rowColor = GetTableRowColor(isHeader, rowIndex);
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
			CreateTableCell(rowObj.transform, cells[c], isHeader);
		}
	}

	private static Color GetTableRowColor(bool isHeader, int rowIndex) {
		if (isHeader) return ScreenTheme.PanelFill;
		return rowIndex % 2 == 0 ? ScreenTheme.RowFill : ScreenTheme.WellFill;
	}

	private static void CreateTableCell(Transform rowParent, string value, bool isHeader) {
		TextMeshProUGUI cellText = UiPrimitives.CreateLabel(
			rowParent,
			value ?? string.Empty,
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

	internal static ScreenGauge CreateGauge(
		Transform parent,
		float initialValue,
		ScreenVariant variant,
		bool vertical,
		float thickness,
		string initialLabel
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
}
