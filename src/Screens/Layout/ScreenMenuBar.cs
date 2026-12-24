// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Stationeers.UiKit;

/// <summary>
/// Single command or divider entry inside a <see cref="ScreenMenuBar"/> dropdown menu.
/// </summary>
public sealed class ScreenMenuItem {
	/// <summary>Display label shown on the left of the menu row.</summary>
	public string Label { get; set; } = string.Empty;

	/// <summary>Optional keyboard shortcut hint shown right-aligned in muted text (e.g. <c>Ctrl+S</c>).</summary>
	public string Shortcut { get; set; } = string.Empty;

	/// <summary>Action invoked when the user clicks this item.</summary>
	public Action OnClick { get; set; }

	/// <summary>Optional predicate evaluated when the menu opens to determine if the item is enabled.</summary>
	public Func<bool> IsEnabled { get; set; }

	/// <summary>Optional predicate evaluated when the menu opens to show a check prefix.</summary>
	public Func<bool> IsChecked { get; set; }

	/// <summary>When <c>true</c>, renders a thin horizontal separator instead of a clickable row.</summary>
	public bool IsDivider { get; set; }

	/// <summary>Creates a clickable menu command item.</summary>
	public static ScreenMenuItem Command(
		string label,
		Action onClick,
		string shortcut = null,
		Func<bool> isEnabled = null,
		Func<bool> isChecked = null
	) => new() {
		Label = label ?? string.Empty,
		Shortcut = shortcut ?? string.Empty,
		OnClick = onClick,
		IsEnabled = isEnabled,
		IsChecked = isChecked
	};

	/// <summary>Creates a horizontal divider item.</summary>
	public static ScreenMenuItem Divider() => new() { IsDivider = true };
}

/// <summary>
/// Classic workstation dropdown menu bar (<c>File</c>, <c>Edit</c>, <c>View</c>, etc.) for
/// 3D WorldSpace <see cref="ScreenStyle.Terminal"/> screens. Popups mount inside the screen's
/// top-level overlay container so they render above sibling content and share the host
/// <c>MyGraphicsRaycaster</c> without spawning extra canvases.
/// </summary>
public sealed class ScreenMenuBar : MonoBehaviour {
	/// <summary>Stored trigger button and item list for one top-level menu in the bar.</summary>
	private sealed class MenuEntry {
		public string Title;
		public Button TriggerButton;
		public List<ScreenMenuItem> Items;
	}

	private readonly List<MenuEntry> _menus = new();
	private RectTransform _overlayHost;
	private GameObject _blockerGo;
	private GameObject _popupGo;
	private int _openIndex = -1;

	/// <summary>Whether any dropdown menu in this bar is currently open.</summary>
	public bool IsMenuOpen => _openIndex >= 0;

	/// <summary>
	/// Creates a menu bar controller attached to <paramref name="barRow"/>, mounting floating
	/// dropdown popups inside <paramref name="overlayHost"/> (typically the screen's root content rect).
	/// </summary>
	public static ScreenMenuBar Create(Transform barRow, RectTransform overlayHost) {
		ScreenMenuBar bar = barRow.gameObject.AddComponent<ScreenMenuBar>();
		bar._overlayHost = overlayHost;
		return bar;
	}

	/// <summary>Adds a top-level menu trigger button (e.g. <c>File</c>) with its dropdown items.</summary>
	public Button AddMenu(string title, IReadOnlyList<ScreenMenuItem> items, float width = 46f, float height = 22f) {
		int index = _menus.Count;
		Button btn = ScreenButtonBuilder.CreateCompactButton(
			transform, title, () => ToggleMenu(index), width: width, height: height, fontSize: 11f);
		_menus.Add(new MenuEntry {
			Title = title ?? string.Empty,
			TriggerButton = btn,
			Items = items != null ? new List<ScreenMenuItem>(items) : new List<ScreenMenuItem>()
		});
		return btn;
	}

	/// <summary>Closes any open dropdown menu and destroys its overlay.</summary>
	public void CloseMenu() {
		if (_openIndex >= 0 && _openIndex < _menus.Count) {
			ScreenButtonBuilder.SetVariant(_menus[_openIndex].TriggerButton, ScreenVariant.Neutral);
		}
		_openIndex = -1;
		if (_popupGo != null) {
			Destroy(_popupGo);
			_popupGo = null;
		}
		if (_blockerGo != null) {
			Destroy(_blockerGo);
			_blockerGo = null;
		}
	}

	private void OnDisable() {
		CloseMenu();
	}

	private void OnDestroy() {
		CloseMenu();
	}

	private void ToggleMenu(int index) {
		if (index < 0 || index >= _menus.Count) return;
		if (_openIndex == index) {
			CloseMenu();
			return;
		}
		OpenMenu(index);
	}

	private void OpenMenu(int index) {
		CloseMenu();
		if (_overlayHost == null) return;

		MenuEntry menu = _menus[index];
		_openIndex = index;
		ScreenButtonBuilder.SetVariant(menu.TriggerButton, ScreenVariant.Light);
		(_blockerGo, _popupGo) = ScreenMenuPopupBuilder.BuildPopup(
			_overlayHost, menu.Title, menu.TriggerButton, menu.Items, CloseMenu);
	}
}
