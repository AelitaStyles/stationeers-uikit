// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Stationeers.UiKit;

/// <summary>
/// Compact horizontal tab strip for WorldSpace terminal screens, highlighting the active tab with
/// <see cref="ScreenVariant.Light"/> and toggling optional bound content panels automatically.
/// </summary>
public sealed class ScreenTabBar {
	private readonly List<Button> _buttons = new();
	private readonly List<GameObject> _panels = new();
	private readonly Action<int> _onSelected;
	private int _selectedIndex = -1;

	/// <summary>Root GameObject containing the horizontal tab buttons.</summary>
	public GameObject Root { get; }

	/// <summary>Currently active zero-based tab index.</summary>
	public int SelectedIndex => _selectedIndex;

	/// <summary>Number of tabs in this strip.</summary>
	public int Count => _buttons.Count;

	private ScreenTabBar(GameObject root, Action<int> onSelected) {
		Root = root;
		_onSelected = onSelected;
	}

	/// <summary>
	/// Creates a horizontal tab bar with the given <paramref name="labels"/> inside <paramref name="parent"/>.
	/// </summary>
	public static ScreenTabBar Create(
		Transform parent,
		IReadOnlyList<string> labels,
		Action<int> onSelected = null,
		float height = 26f,
		float tabWidth = 76f,
		float spacing = 4f,
		int initialIndex = 0
	) {
		labels ??= Array.Empty<string>();
		GameObject row = UiPrimitives.CreateChild(
			parent, "ScreenTabBar", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
		HorizontalLayoutGroup layout = row.GetComponent<HorizontalLayoutGroup>();
		UiPrimitives.ConfigureHorizontalLayout(layout, spacing: spacing, alignment: TextAnchor.MiddleRight);
		layout.childForceExpandWidth = false;
		layout.childForceExpandHeight = false;

		LayoutElement le = row.GetComponent<LayoutElement>();
		le.preferredHeight = height;
		le.minHeight = height;
		le.flexibleWidth = 0f;

		ScreenTabBar bar = new(row, onSelected);
		for (int i = 0; i < labels.Count; i++) {
			int idx = i;
			Button btn = ScreenButtonBuilder.CreateCompactButton(
				row.transform,
				labels[i] ?? string.Empty,
				() => bar.Select(idx, notify: true),
				width: tabWidth,
				height: height
			);
			bar._buttons.Add(btn);
		}

		if (bar._buttons.Count > 0) {
			bar.Select(Mathf.Clamp(initialIndex, 0, bar._buttons.Count - 1), notify: false);
		}
		return bar;
	}

	/// <summary>
	/// Binds content panels corresponding to each tab index so selecting a tab automatically toggles visibility.
	/// </summary>
	public void BindPanels(params GameObject[] panels) {
		_panels.Clear();
		if (panels != null) {
			for (int i = 0; i < panels.Length; i++) {
				_panels.Add(panels[i]);
			}
		}
		ApplyVisualState();
	}

	/// <summary>
	/// Selects the tab at <paramref name="index"/>, updating button variants and bound panel visibility.
	/// </summary>
	public void Select(int index, bool notify = true) {
		if (_buttons.Count == 0) return;
		int clamped = Mathf.Clamp(index, 0, _buttons.Count - 1);
		bool changed = clamped != _selectedIndex;
		_selectedIndex = clamped;
		ApplyVisualState();
		if (notify && changed) {
			_onSelected?.Invoke(_selectedIndex);
		}
	}

	private void ApplyVisualState() {
		for (int i = 0; i < _buttons.Count; i++) {
			if (_buttons[i] != null) {
				ScreenButtonBuilder.SetVariant(
					_buttons[i],
					i == _selectedIndex ? ScreenVariant.Light : ScreenVariant.Neutral
				);
			}
		}
		for (int i = 0; i < _panels.Count; i++) {
			if (_panels[i] != null) {
				_panels[i].SetActive(i == _selectedIndex);
			}
		}
	}
}
