// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using Assets.Scripts;
using Assets.Scripts.Inventory;
using Assets.Scripts.UI;
using Assets.Scripts.Util;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Stationeers.UiKit;

/// <summary>
/// Queries and cancels higher-priority vanilla Stationeers modals, popups, and expanded dropdowns.
/// </summary>
internal static class VanillaModalProbe {
	private static bool IsVanillaInputWindowOpen =>
		InputSourceCode.InputState == InputPanelState.Waiting
		|| InputWindow.InputState == InputPanelState.Waiting
		|| InputPrefabs.InputState == InputPanelState.Waiting;

	private static bool IsAlertOpen =>
		AlertPanel.Instance != null && AlertPanel.Instance.AlertWindow != null && AlertPanel.Instance.AlertWindow.activeInHierarchy;

	private static bool IsPromptOpen =>
		PromptPanel.Instance != null && PromptPanel.Instance.PromptWindow != null && PromptPanel.Instance.PromptWindow.activeInHierarchy;

	private static bool IsConfirmationOpen =>
		Singleton<ConfirmationPanel>.Instance != null && Singleton<ConfirmationPanel>.Instance.gameObject.activeInHierarchy;

	internal static bool IsAnyVanillaModalOrCursorActive() =>
		InputWindowBase.IsInputWindow
		|| Stationpedia.IsOpen
		|| ConsoleWindow.IsOpen
		|| (Cursor.visible && !MouseModeController.AltKeyDown)
		|| IsAlertOpen
		|| IsPromptOpen
		|| IsConfirmationOpen;

	internal static bool IsHigherVanillaModalOpen() =>
		ConsoleWindow.IsOpen
		|| Stationpedia.IsOpen
		|| IsVanillaInputWindowOpen
		|| InventoryManager.ShowMenu
		|| IsAlertOpen
		|| IsPromptOpen
		|| IsConfirmationOpen;

	internal static bool TryCancelHigherVanillaModal() {
		if (IsAlertOpen) {
			AlertPanel.Instance.DisableAlertPanel();
			return true;
		}
		if (IsPromptOpen) {
			if (PromptPanel.Instance.IsEscapable && PromptPanel.Instance.CancelButton != null) {
				PromptPanel.Instance.CancelButton.onClick.Invoke();
			}
			return true;
		}
		if (IsConfirmationOpen) {
			Singleton<ConfirmationPanel>.Instance.OnEscapePressed();
			return true;
		}
		if (Stationpedia.IsOpen) {
			Stationpedia.Cancel();
			return true;
		}
		if (IsVanillaInputWindowOpen) {
			InputWindowBase.Cancel();
			return true;
		}
		return InventoryManager.ShowMenu || ConsoleWindow.IsOpen;
	}

	internal static bool HasOpenDropdown() {
		Canvas modalCanvas = ModalBuilder.ModalCanvas;
		if (modalCanvas == null) return false;

		Transform canvasTransform = modalCanvas.transform;
		for (int i = canvasTransform.childCount - 1; i >= 0; i--) {
			Transform child = canvasTransform.GetChild(i);
			if (child.gameObject.activeInHierarchy && child.name == "Blocker") {
				return true;
			}
		}
		return false;
	}

	internal static bool IsFocusedInputMultiLine() {
		if (EventSystem.current == null) return false;
		GameObject selected = EventSystem.current.currentSelectedGameObject;
		if (selected == null) return false;
		TMP_InputField inputField = selected.GetComponent<TMP_InputField>();
		return inputField != null && inputField.lineType != TMP_InputField.LineType.SingleLine;
	}

	internal static void ClearEventSystemSelection() {
		if (EventSystem.current != null) {
			EventSystem.current.SetSelectedGameObject(null);
		}
	}
}
