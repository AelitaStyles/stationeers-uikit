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
/// Internal dropdown popup and menu-item row builder backing <see cref="ScreenMenuBar"/>.
/// </summary>
internal static class ScreenMenuPopupBuilder {
	/// <summary>Full-screen transparent pointer catcher dismissing an open menu when clicked outside.</summary>
	private sealed class BlockerClickHandler : MonoBehaviour, IPointerDownHandler {
		public Action OnClicked;

		/// <inheritdoc />
		public void OnPointerDown(PointerEventData eventData) => OnClicked?.Invoke();
	}

	internal static (GameObject blocker, GameObject popup) BuildPopup(
		RectTransform overlayHost,
		string title,
		Button triggerButton,
		IReadOnlyList<ScreenMenuItem> items,
		Action closeMenu
	) {
		GameObject blockerGo = CreateBlocker(overlayHost, closeMenu);
		GameObject popupGo = CreatePopupContainer(overlayHost, title, triggerButton);

		bool hasCheckable = HasCheckableItem(items);
		for (int i = 0; i < items.Count; i++) {
			ScreenMenuRowBuilder.AddMenuEntry(popupGo.transform, items[i], i, hasCheckable, closeMenu);
		}

		blockerGo.transform.SetAsLastSibling();
		popupGo.transform.SetAsLastSibling();
		return (blockerGo, popupGo);
	}

	private static GameObject CreateBlocker(RectTransform overlayHost, Action closeMenu) {
		GameObject blockerGo = UiPrimitives.CreateChild(
			overlayHost, "MenuBlocker", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
		blockerGo.GetComponent<LayoutElement>().ignoreLayout = true;
		UiPrimitives.StretchFull(blockerGo.GetComponent<RectTransform>());
		Image blockImg = blockerGo.GetComponent<Image>();
		blockImg.color = Color.clear;
		blockImg.raycastTarget = true;
		BlockerClickHandler handler = blockerGo.AddComponent<BlockerClickHandler>();
		handler.OnClicked = closeMenu;
		return blockerGo;
	}

	private static GameObject CreatePopupContainer(RectTransform overlayHost, string title, Button triggerButton) {
		GameObject popupGo = UiPrimitives.CreateChild(
			overlayHost, $"MenuPopup_{title}",
			typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter), typeof(LayoutElement));
		popupGo.GetComponent<LayoutElement>().ignoreLayout = true;
		UiPrimitives.ConfigureSlicedImage(popupGo.GetComponent<Image>(), ScreenAssets.DropdownPopup, Color.white, raycastTarget: true);
		UiPrimitives.ConfigureVerticalLayout(
			popupGo.GetComponent<VerticalLayoutGroup>(),
			spacing: 2f,
			padding: new RectOffset(4, 4, 4, 4)
		);
		ContentSizeFitter fitter = popupGo.GetComponent<ContentSizeFitter>();
		fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
		fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;

		PositionPopup(popupGo.GetComponent<RectTransform>(), overlayHost, triggerButton);
		return popupGo;
	}

	private static void PositionPopup(RectTransform popRt, RectTransform overlayHost, Button triggerButton) {
		const float popupWidth = 178f;
		const float edgeMargin = 4f;
		popRt.anchorMin = new Vector2(0.5f, 0.5f);
		popRt.anchorMax = new Vector2(0.5f, 0.5f);
		popRt.pivot = new Vector2(0f, 1f);
		popRt.sizeDelta = new Vector2(popupWidth, 0f);

		RectTransform triggerRt = triggerButton.GetComponent<RectTransform>();
		Vector3[] corners = new Vector3[4];
		triggerRt.GetWorldCorners(corners); // 0 = bottom-left
		Vector3 localPos = overlayHost.InverseTransformPoint(corners[0]);
		Rect hostRect = overlayHost.rect;
		float minLeft = hostRect.xMin + edgeMargin;
		float maxLeft = hostRect.xMax - edgeMargin - popupWidth;
		float clampedX = maxLeft < minLeft ? minLeft : Mathf.Clamp(localPos.x, minLeft, maxLeft);
		popRt.anchoredPosition = new Vector2(clampedX, localPos.y - 2f);
	}

	private static bool HasCheckableItem(IReadOnlyList<ScreenMenuItem> items) {
		for (int i = 0; i < items.Count; i++) {
			if (!items[i].IsDivider && items[i].IsChecked != null) {
				return true;
			}
		}
		return false;
	}
}

/// <summary>
/// Internal menu-item row builder backing <see cref="ScreenMenuPopupBuilder"/>.
/// </summary>
internal static class ScreenMenuRowBuilder {
	internal static void AddMenuEntry(
		Transform popupTransform,
		ScreenMenuItem item,
		int index,
		bool hasCheckable,
		Action closeMenu
	) {
		if (item.IsDivider) {
			ScreenBuilder.CreateDivider(popupTransform);
			return;
		}

		bool enabled = item.IsEnabled == null || item.IsEnabled();
		bool isChecked = item.IsChecked != null && item.IsChecked();

		GameObject rowGo = UiPrimitives.CreateChild(
			popupTransform, $"MenuItem_{index}",
			typeof(RectTransform), typeof(Image), typeof(Button), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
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

		Button rowBtn = UiPrimitives.ConfigureButton(rowGo.GetComponent<Button>(), rowBg, colors, () => {
			closeMenu();
			item.OnClick?.Invoke();
		});
		rowBtn.interactable = enabled;
		ScreenAudio.Attach(rowGo);

		Color txtCol = enabled ? ScreenTheme.TextPrimary : ScreenTheme.TextMuted;
		if (hasCheckable) {
			AddCheckSlot(rowGo.transform, isChecked ? txtCol : Color.clear);
		}
		AddRowLabels(rowGo.transform, item, txtCol);
	}

	private static void AddCheckSlot(Transform rowTransform, Color color) {
		GameObject checkSlot = UiPrimitives.CreateChild(rowTransform, "Check", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
		UiPrimitives.SetFixedSize(checkSlot.GetComponent<LayoutElement>(), 10f, 10f);
		Image checkImg = checkSlot.GetComponent<Image>();
		checkImg.sprite = UiAssets.Checkmark;
		checkImg.preserveAspect = true;
		checkImg.raycastTarget = false;
		checkImg.color = color;
	}

	private static void AddRowLabels(Transform rowTransform, ScreenMenuItem item, Color txtCol) {
		TextMeshProUGUI lbl = UiPrimitives.CreateLabel(rowTransform, item.Label, 11.5f, txtCol, FontStyles.Normal);
		lbl.enableWordWrapping = false;
		lbl.overflowMode = TextOverflowModes.Ellipsis;
		lbl.raycastTarget = false;
		LayoutElement lLe = lbl.gameObject.AddComponent<LayoutElement>();
		lLe.preferredWidth = 0f;
		lLe.flexibleWidth = 1f;
		lLe.preferredHeight = 22f;

		if (!string.IsNullOrEmpty(item.Shortcut)) {
			TextMeshProUGUI sc = UiPrimitives.CreateLabel(rowTransform, item.Shortcut, 10f, ScreenTheme.TextMuted, FontStyles.Normal);
			sc.alignment = TextAlignmentOptions.MidlineRight;
			sc.enableWordWrapping = false;
			sc.raycastTarget = false;
			UiPrimitives.SetFixedSize(sc.gameObject.AddComponent<LayoutElement>(), 46f, 22f);
		}
	}
}
