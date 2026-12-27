// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;
using System.Text;
using Assets.Scripts;
using Assets.Scripts.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Stationeers.UiKit;

/// <summary>One selectable row displayed in <see cref="MonochromeLcdListView"/>.</summary>
public readonly struct MonochromeLcdListItem {
	/// <summary>Opaque caller-defined item identifier.</summary>
	public readonly long Id;

	/// <summary>Primary left-aligned label.</summary>
	public readonly string Label;

	/// <summary>Optional right-aligned metadata text (e.g. distance or value).</summary>
	public readonly string RightText;

	/// <summary>Optional extra search text matched by the live filter.</summary>
	public readonly string SearchTag;

	/// <summary>Marks this item as currently active (prefixed with <c>* </c> and pre-selected on open).</summary>
	public readonly bool IsCurrent;

	/// <summary>Initialises a monochrome LCD list item.</summary>
	public MonochromeLcdListItem(long id, string label, string rightText = "", string searchTag = "", bool isCurrent = false) {
		Id = id;
		Label = label ?? string.Empty;
		RightText = rightText ?? string.Empty;
		SearchTag = searchTag ?? string.Empty;
		IsCurrent = isCurrent;
	}
}

/// <summary>Row widget references for <see cref="MonochromeLcdListView"/>.</summary>
internal readonly struct MonochromeLcdRowWidgets {
	public readonly GameObject Root;
	public readonly Image Background;
	public readonly TextMeshProUGUI LeftLabel;
	public readonly TextMeshProUGUI RightLabel;

	public MonochromeLcdRowWidgets(GameObject root, Image background, TextMeshProUGUI leftLabel, TextMeshProUGUI rightLabel) {
		Root = root;
		Background = background;
		LeftLabel = leftLabel;
		RightLabel = rightLabel;
	}
}

/// <summary>Built widget references for <see cref="MonochromeLcdListView"/>.</summary>
internal readonly struct MonochromeLcdListWidgets {
	public readonly GameObject Root;
	public readonly TextMeshProUGUI FilterLabel;
	public readonly MonochromeLcdRowWidgets[] Rows;
	public readonly GameObject ScrollTrack;
	public readonly RectTransform ScrollThumb;

	public MonochromeLcdListWidgets(
		GameObject root,
		TextMeshProUGUI filterLabel,
		MonochromeLcdRowWidgets[] rows,
		GameObject scrollTrack,
		RectTransform scrollThumb
	) {
		Root = root;
		FilterLabel = filterLabel;
		Rows = rows;
		ScrollTrack = scrollTrack;
		ScrollThumb = scrollThumb;
	}
}

/// <summary>Builds the uGUI hierarchy for <see cref="MonochromeLcdListView"/>.</summary>
internal static class MonochromeLcdListLayout {
	internal static MonochromeLcdListWidgets Build(Transform parent, int visibleRowCount, Action<int> onRowClicked) {
		GameObject root = UiPrimitives.CreateChild(
			parent, "MonochromeLcdList", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
		UiPrimitives.ConfigureVerticalLayout(
			root.GetComponent<VerticalLayoutGroup>(), spacing: 2f, padding: new RectOffset(0, 0, 0, 0), alignment: TextAnchor.UpperLeft);
		LayoutElement rootLe = root.GetComponent<LayoutElement>();
		rootLe.flexibleWidth = 1f;
		rootLe.flexibleHeight = 1f;

		MonochromeLcdBuilder.CreateDivider(root.transform, "HeaderRule", height: 2f, color: ScreenTheme.LcdInk);

		TextMeshProUGUI filterLabel = MonochromeLcdBuilder.CreateLabel(root.transform, string.Empty, 15f);
		LayoutElement filterLe = filterLabel.gameObject.AddComponent<LayoutElement>();
		filterLe.minHeight = 18f;
		filterLe.preferredHeight = 18f;
		filterLe.flexibleWidth = 1f;
		filterLabel.gameObject.SetActive(false);

		GameObject bodyRow = UiPrimitives.CreateChild(
			root.transform, "ListBody", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
		UiPrimitives.ConfigureHorizontalLayout(
			bodyRow.GetComponent<HorizontalLayoutGroup>(), spacing: 4f, padding: new RectOffset(0, 0, 0, 0), alignment: TextAnchor.UpperLeft);
		LayoutElement bodyLe = bodyRow.GetComponent<LayoutElement>();
		bodyLe.flexibleWidth = 1f;
		bodyLe.flexibleHeight = 1f;

		MonochromeLcdRowWidgets[] rows = BuildRowsColumn(bodyRow.transform, visibleRowCount, onRowClicked);
		BuildScrollbar(bodyRow.transform, out GameObject scrollTrack, out RectTransform scrollThumb);

		root.SetActive(false);
		return new MonochromeLcdListWidgets(root, filterLabel, rows, scrollTrack, scrollThumb);
	}

	private static MonochromeLcdRowWidgets[] BuildRowsColumn(Transform parent, int visibleRowCount, Action<int> onRowClicked) {
		GameObject col = UiPrimitives.CreateChild(
			parent, "RowsColumn", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
		UiPrimitives.ConfigureVerticalLayout(
			col.GetComponent<VerticalLayoutGroup>(), spacing: 1f, padding: new RectOffset(0, 0, 0, 0), alignment: TextAnchor.UpperLeft);
		LayoutElement colLe = col.GetComponent<LayoutElement>();
		colLe.flexibleWidth = 1f;
		colLe.flexibleHeight = 1f;

		MonochromeLcdRowWidgets[] rows = new MonochromeLcdRowWidgets[visibleRowCount];
		for (int i = 0; i < visibleRowCount; i++) {
			rows[i] = BuildRow(col.transform, i, onRowClicked);
		}
		return rows;
	}

	private static MonochromeLcdRowWidgets BuildRow(Transform parent, int rowIdx, Action<int> onRowClicked) {
		GameObject rowGo = UiPrimitives.CreateChild(
			parent,
			$"Row_{rowIdx}",
			typeof(RectTransform),
			typeof(Image),
			typeof(Button),
			typeof(HorizontalLayoutGroup),
			typeof(LayoutElement)
		);
		Image bg = rowGo.GetComponent<Image>();
		bg.color = Color.clear;
		bg.raycastTarget = true;

		Button btn = rowGo.GetComponent<Button>();
		btn.transition = Selectable.Transition.None;
		int captured = rowIdx;
		btn.onClick.AddListener(() => onRowClicked(captured));

		UiPrimitives.ConfigureHorizontalLayout(
			rowGo.GetComponent<HorizontalLayoutGroup>(), spacing: 4f, padding: new RectOffset(5, 5, 0, 0), alignment: TextAnchor.MiddleLeft);

		LayoutElement rowLe = rowGo.GetComponent<LayoutElement>();
		rowLe.minHeight = 20f;
		rowLe.preferredHeight = 28f;
		rowLe.flexibleWidth = 1f;
		rowLe.flexibleHeight = 1f;

		TextMeshProUGUI leftLbl = MonochromeLcdBuilder.CreateLabel(rowGo.transform, string.Empty, 18.5f);
		LayoutElement leftLe = leftLbl.gameObject.AddComponent<LayoutElement>();
		leftLe.flexibleWidth = 1f;
		leftLe.preferredWidth = 0f;

		TextMeshProUGUI rightLbl = MonochromeLcdBuilder.CreateLabel(
			rowGo.transform, string.Empty, 16f, alignment: TextAlignmentOptions.MidlineRight);
		LayoutElement rightLe = rightLbl.gameObject.AddComponent<LayoutElement>();
		rightLe.minWidth = 52f;
		rightLe.preferredWidth = 58f;
		rightLe.flexibleWidth = 0f;

		return new MonochromeLcdRowWidgets(rowGo, bg, leftLbl, rightLbl);
	}

	private static void BuildScrollbar(Transform parent, out GameObject track, out RectTransform thumb) {
		track = UiPrimitives.CreateChild(parent, "ScrollTrack", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
		Image trackImg = track.GetComponent<Image>();
		trackImg.color = ScreenTheme.LcdInkTrack;
		trackImg.raycastTarget = false;

		LayoutElement trackLe = track.GetComponent<LayoutElement>();
		trackLe.minWidth = 4f;
		trackLe.preferredWidth = 4f;
		trackLe.flexibleWidth = 0f;
		trackLe.flexibleHeight = 1f;

		GameObject thumbGo = UiPrimitives.CreateChild(track.transform, "Thumb", typeof(RectTransform), typeof(Image));
		Image thumbImg = thumbGo.GetComponent<Image>();
		thumbImg.color = ScreenTheme.LcdInk;
		thumbImg.raycastTarget = false;

		thumb = thumbGo.GetComponent<RectTransform>();
		thumb.anchorMin = new Vector2(0f, 0.5f);
		thumb.anchorMax = new Vector2(1f, 1f);
		thumb.offsetMin = Vector2.zero;
		thumb.offsetMax = Vector2.zero;
	}
}

/// <summary>
/// Reusable scrollable, type-to-filter inverted-ink list for monochrome green WorldSpace LCDs.
/// </summary>
public sealed class MonochromeLcdListView {
	private const int MaxFilterLength = 24;
	private const float MinThumbFraction = 0.18f;

	private readonly int _visibleRowCount;
	private MonochromeLcdListWidgets _widgets;
	private bool _built;

	private string _headerTitle = "SELECT";
	private List<MonochromeLcdListItem> _allItems = new();
	private List<MonochromeLcdListItem> _filtered = new();
	private string _filter = string.Empty;
	private int _selectedIndex;
	private int _scrollOffset;
	private Action<long> _onRowConfirmed;

	/// <summary>Initialises a monochrome LCD list view showing <paramref name="visibleRowCount"/> rows at a time.</summary>
	public MonochromeLcdListView(int visibleRowCount = 3) {
		_visibleRowCount = Math.Max(1, visibleRowCount);
	}

	/// <summary><c>true</c> when at least one filtered item is currently highlighted.</summary>
	public bool HasSelection => _selectedIndex >= 0 && _selectedIndex < _filtered.Count;

	/// <summary>Opens the list inside <paramref name="parent"/> with the given items.</summary>
	public void Open(Transform parent, string headerTitle, List<MonochromeLcdListItem> items, Action<long> onRowConfirmed) {
		if (!_built && parent != null) {
			_widgets = MonochromeLcdListLayout.Build(parent, _visibleRowCount, OnRowClicked);
			_built = true;
		}
		_headerTitle = string.IsNullOrWhiteSpace(headerTitle) ? "SELECT" : headerTitle.Trim().ToUpperInvariant();
		_allItems = items ?? new List<MonochromeLcdListItem>();
		_onRowConfirmed = onRowConfirmed;
		_filter = string.Empty;
		RebuildFilteredList();
		if (_built && _widgets.Root != null) {
			_widgets.Root.SetActive(true);
		}
		Render();
	}

	/// <summary>Hides the list without destroying its cached UI hierarchy.</summary>
	public void Hide() {
		_onRowConfirmed = null;
		if (_built && _widgets.Root != null) {
			_widgets.Root.SetActive(false);
		}
	}

	/// <summary>Returns the currently highlighted item's <see cref="MonochromeLcdListItem.Id"/>, if any.</summary>
	public bool TryGetSelectedId(out long id) {
		if (!HasSelection) {
			id = 0L;
			return false;
		}
		id = _filtered[_selectedIndex].Id;
		return true;
	}

	/// <summary>Formats the status header with title and list position (e.g. <c>DEVICE 0  1/12</c>).</summary>
	public string FormatHeader() =>
		_filtered.Count == 0 ? $"{_headerTitle}  0/0" : $"{_headerTitle}  {_selectedIndex + 1}/{_filtered.Count}";

	/// <summary>Polls mouse wheel, arrow keys, and live filter typing while the list is open.</summary>
	public bool PollInput() {
		if (ConsoleWindow.IsOpen || Stationpedia.IsOpen) {
			return false;
		}
		bool navChanged = PollNavigationKeys();
		bool scrollChanged = PollScrollWheel();
		bool filterChanged = PollFilterTyping();
		bool changed = navChanged || scrollChanged || filterChanged;
		if (changed) {
			Render();
		}
		return changed;
	}

	private bool PollNavigationKeys() {
		if (Input.GetKeyDown(KeyCode.UpArrow)) return MoveSelection(-1);
		if (Input.GetKeyDown(KeyCode.DownArrow)) return MoveSelection(1);
		if (Input.GetKeyDown(KeyCode.PageUp)) return MoveSelection(-_visibleRowCount);
		if (Input.GetKeyDown(KeyCode.PageDown)) return MoveSelection(_visibleRowCount);
		return false;
	}

	private bool PollScrollWheel() {
		float wheel = Input.mouseScrollDelta.y;
		if (wheel > 0.01f) return MoveSelection(-1);
		if (wheel < -0.01f) return MoveSelection(1);
		return false;
	}

	private bool PollFilterTyping() {
		string typed = Input.inputString;
		if (string.IsNullOrEmpty(typed)) {
			return false;
		}

		StringBuilder sb = new(_filter, MaxFilterLength);
		bool changed = false;
		for (int i = 0; i < typed.Length; i++) {
			char ch = typed[i];
			if (ch == '\b') {
				changed |= HandleBackspace(sb);
			} else if (!char.IsControl(ch) && sb.Length < MaxFilterLength) {
				sb.Append(ch);
				changed = true;
			}
		}
		if (changed) {
			_filter = sb.ToString();
			RebuildFilteredList();
		}
		return changed;
	}

	private static bool HandleBackspace(StringBuilder sb) {
		if (sb.Length == 0) return false;
		bool ctrl = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
		if (ctrl) sb.Clear();
		else sb.Length--;
		return true;
	}

	private bool MoveSelection(int delta) {
		if (_filtered.Count == 0) return false;
		int next = Mathf.Clamp(_selectedIndex + delta, 0, _filtered.Count - 1);
		if (next == _selectedIndex) return false;
		_selectedIndex = next;
		ClampScrollOffset();
		return true;
	}

	private void RebuildFilteredList() {
		_filtered = FilterItems(_allItems, _filter);
		if (_filtered.Count == 0) {
			_selectedIndex = -1;
		} else {
			_selectedIndex = string.IsNullOrEmpty(_filter) ? FindCurrentIndex(_filtered) : 0;
		}
		_scrollOffset = 0;
		ClampScrollOffset();
	}

	private static int FindCurrentIndex(List<MonochromeLcdListItem> items) {
		for (int i = 0; i < items.Count; i++) {
			if (items[i].IsCurrent) return i;
		}
		return 0;
	}

	private static List<MonochromeLcdListItem> FilterItems(List<MonochromeLcdListItem> items, string query) {
		if (string.IsNullOrWhiteSpace(query)) {
			return new List<MonochromeLcdListItem>(items);
		}
		string[] tokens = query.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
		List<MonochromeLcdListItem> result = new();
		for (int i = 0; i < items.Count; i++) {
			if (MatchesAllTokens(items[i], tokens)) {
				result.Add(items[i]);
			}
		}
		return result;
	}

	private static bool MatchesAllTokens(MonochromeLcdListItem item, string[] tokens) {
		for (int t = 0; t < tokens.Length; t++) {
			string token = tokens[t];
			bool inLabel = item.Label.IndexOf(token, StringComparison.OrdinalIgnoreCase) >= 0;
			bool inTag = item.SearchTag.IndexOf(token, StringComparison.OrdinalIgnoreCase) >= 0;
			if (!inLabel && !inTag) return false;
		}
		return true;
	}

	private void ClampScrollOffset() {
		if (_filtered.Count <= _visibleRowCount || _selectedIndex < 0) {
			_scrollOffset = 0;
			return;
		}
		if (_selectedIndex < _scrollOffset) {
			_scrollOffset = _selectedIndex;
		} else if (_selectedIndex >= _scrollOffset + _visibleRowCount) {
			_scrollOffset = _selectedIndex - _visibleRowCount + 1;
		}
		_scrollOffset = Mathf.Clamp(_scrollOffset, 0, Math.Max(0, _filtered.Count - _visibleRowCount));
	}

	private void Render() {
		if (!_built || _widgets.Rows == null) return;

		bool hasFilter = _filter.Length > 0;
		if (_widgets.FilterLabel != null) {
			_widgets.FilterLabel.gameObject.SetActive(hasFilter);
			if (hasFilter) {
				_widgets.FilterLabel.text = $"> {_filter}_";
			}
		}

		for (int i = 0; i < _widgets.Rows.Length; i++) {
			RenderRow(_widgets.Rows[i], _scrollOffset + i);
		}
		RenderScrollbar();
	}

	private void RenderRow(MonochromeLcdRowWidgets row, int idx) {
		if (idx < 0 || idx >= _filtered.Count) {
			row.Root.SetActive(false);
			return;
		}
		row.Root.SetActive(true);
		MonochromeLcdListItem item = _filtered[idx];
		bool selected = idx == _selectedIndex;
		Color ink = selected ? ScreenTheme.LcdBacklightGreen : ScreenTheme.LcdInk;

		row.Background.color = selected ? ScreenTheme.LcdInk : Color.clear;
		row.LeftLabel.text = item.IsCurrent ? $"* {item.Label}" : item.Label;
		row.LeftLabel.color = ink;
		row.RightLabel.text = item.RightText;
		row.RightLabel.color = ink;
	}

	private void RenderScrollbar() {
		if (_widgets.ScrollTrack == null || _widgets.ScrollThumb == null) return;
		bool showScroll = _filtered.Count > _visibleRowCount;
		_widgets.ScrollTrack.SetActive(showScroll);
		if (!showScroll) return;

		int maxOffset = _filtered.Count - _visibleRowCount;
		float thumbHeight = Mathf.Max(MinThumbFraction, (float)_visibleRowCount / _filtered.Count);
		float scrollFrac = maxOffset > 0 ? (float)_scrollOffset / maxOffset : 0f;
		float top = 1f - scrollFrac * (1f - thumbHeight);
		float bottom = Mathf.Max(0f, top - thumbHeight);

		_widgets.ScrollThumb.anchorMin = new Vector2(0f, bottom);
		_widgets.ScrollThumb.anchorMax = new Vector2(1f, top);
	}

	private void OnRowClicked(int visibleRowIndex) {
		int idx = _scrollOffset + visibleRowIndex;
		if (idx < 0 || idx >= _filtered.Count) return;
		_selectedIndex = idx;
		_onRowConfirmed?.Invoke(_filtered[idx].Id);
	}
}
