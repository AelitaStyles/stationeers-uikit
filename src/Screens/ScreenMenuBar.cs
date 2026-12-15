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
	private sealed class BlockerClickHandler : MonoBehaviour, IPointerDownHandler {
		public Action OnClicked;
		public void OnPointerDown(PointerEventData eventData) => OnClicked?.Invoke();
	}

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

		// Transparent full-screen blocker behind the popup to close on any outside click.
		_blockerGo = UiPrimitives.CreateChild(_overlayHost, "MenuBlocker", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
		_blockerGo.GetComponent<LayoutElement>().ignoreLayout = true;
		UiPrimitives.StretchFull(_blockerGo.GetComponent<RectTransform>());
		Image blockImg = _blockerGo.GetComponent<Image>();
		blockImg.color = Color.clear;
		blockImg.raycastTarget = true;
		BlockerClickHandler handler = _blockerGo.AddComponent<BlockerClickHandler>();
		handler.OnClicked = CloseMenu;

		// Floating dropdown popup aligned below the trigger button's bottom-left corner.
		_popupGo = UiPrimitives.CreateChild(
			_overlayHost, $"MenuPopup_{menu.Title}", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter), typeof(LayoutElement));
		_popupGo.GetComponent<LayoutElement>().ignoreLayout = true;
		UiPrimitives.ConfigureSlicedImage(_popupGo.GetComponent<Image>(), ScreenAssets.DropdownPopup, Color.white, raycastTarget: true);
		UiPrimitives.ConfigureVerticalLayout(
			_popupGo.GetComponent<VerticalLayoutGroup>(),
			spacing: 2f,
			padding: new RectOffset(4, 4, 4, 4)
		);
		ContentSizeFitter fitter = _popupGo.GetComponent<ContentSizeFitter>();
		fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
		fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;

		RectTransform popRt = _popupGo.GetComponent<RectTransform>();
		popRt.anchorMin = new Vector2(0.5f, 0.5f);
		popRt.anchorMax = new Vector2(0.5f, 0.5f);
		popRt.pivot = new Vector2(0f, 1f);
		popRt.sizeDelta = new Vector2(178f, 0f);

		RectTransform triggerRt = menu.TriggerButton.GetComponent<RectTransform>();
		Vector3[] corners = new Vector3[4];
		triggerRt.GetWorldCorners(corners); // 0 = bottom-left
		Vector3 localPos = _overlayHost.InverseTransformPoint(corners[0]);
		popRt.anchoredPosition = new Vector2(localPos.x, localPos.y - 2f);

		bool hasCheckable = false;
		for (int i = 0; i < menu.Items.Count; i++) {
			if (!menu.Items[i].IsDivider && menu.Items[i].IsChecked != null) {
				hasCheckable = true;
				break;
			}
		}

		for (int i = 0; i < menu.Items.Count; i++) {
			ScreenMenuItem item = menu.Items[i];
			if (item.IsDivider) {
				ScreenBuilder.CreateDivider(_popupGo.transform);
				continue;
			}

			bool enabled = item.IsEnabled == null || item.IsEnabled();
			bool isChecked = item.IsChecked != null && item.IsChecked();

			GameObject rowGo = UiPrimitives.CreateChild(
				_popupGo.transform, $"MenuItem_{i}", typeof(RectTransform), typeof(Image), typeof(Button), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
			UiPrimitives.SetFixedHeight(rowGo.GetComponent<LayoutElement>(), 24f, flexibleWidth: 1f);
			Image rowBg = UiPrimitives.ConfigureSlicedImage(rowGo.GetComponent<Image>(), ScreenAssets.FlatFill, Color.white, raycastTarget: true);
			UiPrimitives.ConfigureHorizontalLayout(
				rowGo.GetComponent<HorizontalLayoutGroup>(),
				spacing: 6f,
				padding: new RectOffset(8, 8, 0, 0),
				alignment: TextAnchor.MiddleLeft,
				expandHeight: false
			);

			ColorBlock colors = UiTheme.CreateColorBlock(
				normal: Color.clear,
				highlighted: ScreenTheme.RowHoverFill,
				pressed: ScreenTheme.PanelBorder,
				disabled: Color.clear
			);

			ScreenMenuItem captured = item;
			Button rowBtn = UiPrimitives.ConfigureButton(rowGo.GetComponent<Button>(), rowBg, colors, () => {
				CloseMenu();
				captured.OnClick?.Invoke();
			});
			rowBtn.interactable = enabled;
			ScreenAudio.Attach(rowGo);

			Color txtCol = enabled ? ScreenTheme.TextPrimary : ScreenTheme.TextMuted;
			if (hasCheckable) {
				GameObject checkSlot = UiPrimitives.CreateChild(rowGo.transform, "Check", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
				UiPrimitives.SetFixedSize(checkSlot.GetComponent<LayoutElement>(), 10f, 10f);
				Image checkImg = checkSlot.GetComponent<Image>();
				checkImg.sprite = UiAssets.Checkmark;
				checkImg.preserveAspect = true;
				checkImg.raycastTarget = false;
				checkImg.color = isChecked ? txtCol : Color.clear;
			}

			TextMeshProUGUI lbl = UiPrimitives.CreateLabel(rowGo.transform, item.Label, 11.5f, txtCol, FontStyles.Normal);
			lbl.enableWordWrapping = false;
			lbl.overflowMode = TextOverflowModes.Ellipsis;
			lbl.raycastTarget = false;
			LayoutElement lLe = lbl.gameObject.AddComponent<LayoutElement>();
			lLe.preferredWidth = 0f;
			lLe.flexibleWidth = 1f;
			lLe.preferredHeight = 22f;

			if (!string.IsNullOrEmpty(item.Shortcut)) {
				TextMeshProUGUI sc = UiPrimitives.CreateLabel(rowGo.transform, item.Shortcut, 10f, ScreenTheme.TextMuted, FontStyles.Normal);
				sc.alignment = TextAlignmentOptions.MidlineRight;
				sc.enableWordWrapping = false;
				sc.raycastTarget = false;
				UiPrimitives.SetFixedSize(sc.gameObject.AddComponent<LayoutElement>(), 46f, 22f);
			}
		}

		_blockerGo.transform.SetAsLastSibling();
		_popupGo.transform.SetAsLastSibling();
	}
}
