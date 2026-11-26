// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System.Collections.Generic;
using Assets.Scripts;
using Assets.Scripts.Inventory;
using Assets.Scripts.UI;
using Assets.Scripts.Util;
using InputSystem;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

namespace Stationeers.UiKit;

/// <summary>
/// Base class for Stationeers modal windows.
/// Unlocks the cursor via <see cref="MouseModeController"/>, claims typing input in
/// <see cref="KeyManager"/>, blocks stray gameplay hotkeys while open, and handles
/// Cancel (Escape) and optional Submit (Enter) on key release to match vanilla modals.
/// </summary>
public abstract class ModalWindowBase : MonoBehaviour, IModal {
	private static readonly List<ModalWindowBase> _openModals = new();
	private static KeyWrap _boundCancelKey;
	private static bool _sceneUnloadHooked;
	private static bool _savedEnablePlayerKeys = true;
	private static bool _dropdownWasOpen;
	private static bool _swallowNextCancelUp;
	private static bool _swallowNextSubmitUp;
	private static bool _pendingCancelUp;
	private static int _lastSubmitFrame = -1;

	/// <summary>
	/// Tells <see cref="MouseModeController"/> to keep the mouse cursor unlocked while this modal is open.
	/// </summary>
	public virtual bool UnlockCursor => true;

	/// <summary>
	/// Unique key passed to <see cref="KeyManager"/> while this modal holds typing input.
	/// </summary>
	protected abstract string InputStateKey { get; }

	/// <summary>
	/// Whether pressing the Cancel key (Escape by default) calls <see cref="OnEscapePressed"/>.
	/// Defaults to <c>true</c>.
	/// </summary>
	protected virtual bool CanCloseOnEscape => true;

	/// <summary>
	/// <c>true</c> while this modal is registered with <see cref="MouseModeController"/> and <see cref="KeyManager"/>.
	/// </summary>
	protected bool IsModalInputAcquired { get; private set; }

	/// <summary>
	/// <c>true</c> when this modal is at the top of the open modal stack.
	/// </summary>
	protected bool IsTopModal => _openModals.Count > 0 && ReferenceEquals(_openModals[_openModals.Count - 1], this);

	private static bool IsAlertOpen =>
		AlertPanel.Instance != null && AlertPanel.Instance.AlertWindow != null && AlertPanel.Instance.AlertWindow.activeInHierarchy;

	private static bool IsPromptOpen =>
		PromptPanel.Instance != null && PromptPanel.Instance.PromptWindow != null && PromptPanel.Instance.PromptWindow.activeInHierarchy;

	private static bool IsConfirmationOpen =>
		Singleton<ConfirmationPanel>.Instance != null && Singleton<ConfirmationPanel>.Instance.gameObject.activeInHierarchy;

	/// <summary>
	/// Unlocks the cursor, claims typing input, and pushes this modal onto the open stack.
	/// Call when showing the modal.
	/// </summary>
	protected void AcquireModalInput() {
		if (IsModalInputAcquired) {
			PruneDestroyedModals();
			_openModals.Remove(this);
			_openModals.Add(this);
			return;
		}
		IsModalInputAcquired = true;

		PruneDestroyedModals();
		if (_openModals.Count == 0) {
			_savedEnablePlayerKeys = InventoryManager.EnablePlayerKeys;
			InventoryManager.EnablePlayerKeys = false;
			ResetTransientKeyState();
			EnsureCancelBindings();
			EnsureSceneUnloadHook();
		}

		_openModals.Remove(this);
		_openModals.Add(this);

		MouseModeController.AddModal(this);
		KeyManager.SetInputState(InputStateKey, KeyInputState.Typing);
	}

	/// <summary>
	/// Restores cursor lock, releases typing input, and removes this modal from the open stack.
	/// Call when hiding the modal.
	/// </summary>
	protected void ReleaseModalInput() {
		if (!IsModalInputAcquired) return;
		IsModalInputAcquired = false;

		bool wasTop = IsTopModal;
		_openModals.Remove(this);
		if (wasTop) {
			_dropdownWasOpen = false;
			_swallowNextCancelUp = false;
			_swallowNextSubmitUp = false;
		}
		MouseModeController.RemoveModal(this);
		KeyManager.RemoveInputState(InputStateKey);

		if (EventSystem.current != null) {
			EventSystem.current.SetSelectedGameObject(null);
		}

		RestorePlayerKeysIfEmpty();
	}

	/// <summary>
	/// Called when the user releases the Cancel key (Escape by default) while this modal is
	/// topmost and <see cref="CanCloseOnEscape"/> is <c>true</c>.
	/// </summary>
	protected abstract void OnEscapePressed();

	/// <summary>
	/// Called when a Unity scene unloads while this modal is open (for example on multiplayer
	/// disconnect, kick, or returning to the main menu). Defaults to <see cref="OnEscapePressed"/>.
	/// </summary>
	protected virtual void OnSceneUnloaded() => OnEscapePressed();

	/// <summary>
	/// Called when the user releases Return or KeypadEnter while this modal is topmost, no
	/// dropdown or higher vanilla popup is open, and no multi-line input field is focused.
	/// Override to handle Enter-to-submit.
	/// </summary>
	protected virtual void OnSubmitPressed() { }

	/// <summary>
	/// Polls for Enter-to-submit on key release.
	/// </summary>
	protected virtual void Update() {
		if (!IsModalInputAcquired || !IsTopModal) return;

		if ((Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
			&& (_dropdownWasOpen || HasOpenDropdown() || IsHigherVanillaModalOpen())) {
			_swallowNextSubmitUp = true;
		}

		if (Input.GetKeyUp(KeyCode.Return) || Input.GetKeyUp(KeyCode.KeypadEnter)) {
			if (_swallowNextSubmitUp) {
				_swallowNextSubmitUp = false;
				return;
			}
			if (_lastSubmitFrame != Time.frameCount
				&& !IsHigherVanillaModalOpen()
				&& !_dropdownWasOpen
				&& !IsFocusedInputMultiLine()) {
				_lastSubmitFrame = Time.frameCount;
				OnSubmitPressed();
			}
		}
	}

	/// <summary>
	/// Dispatches any Cancel key release queued during <c>Update</c> and tracks open dropdowns.
	/// </summary>
	protected virtual void LateUpdate() {
		if (!IsModalInputAcquired || !IsTopModal) return;

		if (_pendingCancelUp) {
			_pendingCancelUp = false;
			DispatchCancelKeyUp();
			if (!IsModalInputAcquired || !IsTopModal) return;
		}

		_dropdownWasOpen = HasOpenDropdown();
	}

	/// <summary>
	/// Releases cursor lock and input state if the modal is destroyed while open.
	/// </summary>
	protected virtual void OnDestroy() {
		ReleaseModalInput();
	}

	private static void EnsureCancelBindings() {
		KeyWrap cancelKey = KeyMap._Cancel;
		if (cancelKey == null || ReferenceEquals(_boundCancelKey, cancelKey)) return;
		cancelKey.Bind(InputPhase.Down, OnCancelKeyDown, KeyInputState.Typing);
		cancelKey.Bind(InputPhase.Up, OnCancelKeyUp, KeyInputState.Typing);
		_boundCancelKey = cancelKey;
	}

	private static void EnsureSceneUnloadHook() {
		if (_sceneUnloadHooked) return;
		SceneManager.sceneUnloaded += OnAnySceneUnloaded;
		_sceneUnloadHooked = true;
	}

	private static void OnAnySceneUnloaded(Scene scene) {
		if (_openModals.Count == 0) return;

		List<ModalWindowBase> snapshot = new(_openModals);
		for (int i = snapshot.Count - 1; i >= 0; i--) {
			ModalWindowBase modal = snapshot[i];
			if (modal == null) continue;
			modal.OnSceneUnloaded();
			if (modal != null && modal.IsModalInputAcquired) {
				modal.ReleaseModalInput();
			}
		}

		PruneDestroyedModals();
		RestorePlayerKeysIfEmpty();
	}

	private static void OnCancelKeyDown() {
		if (_openModals.Count == 0) return;

		// EventSystem closes expanded TMP_Dropdowns on KeyDown; swallow the matching KeyUp
		// so Escape dismisses only the dropdown and not the whole modal.
		if (_dropdownWasOpen) {
			_swallowNextCancelUp = true;
			_dropdownWasOpen = false;
		}
	}

	private static void OnCancelKeyUp() {
		if (_openModals.Count == 0) return;

		// Defer closing to LateUpdate so KeyInputState.Typing stays active for the entire
		// KeyWrapBindings dispatch loop and vanilla CancelKeyActions cannot open the pause menu.
		_pendingCancelUp = true;
	}

	private static void DispatchCancelKeyUp() {
		PruneDestroyedModals();
		if (_openModals.Count == 0) {
			RestorePlayerKeysIfEmpty();
			return;
		}

		if (_swallowNextCancelUp) {
			_swallowNextCancelUp = false;
			return;
		}

		if (TryCancelHigherVanillaModal()) return;

		ModalWindowBase top = _openModals[_openModals.Count - 1];
		if (top != null && top.CanCloseOnEscape) {
			top.OnEscapePressed();
		}
	}

	// Mirrors InventoryManager.CancelKeyActions priority for vanilla modals opened over ours.
	private static bool TryCancelHigherVanillaModal() {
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
		if (InputWindowBase.IsInputWindow) {
			InputWindowBase.Cancel();
			return true;
		}
		return InventoryManager.ShowMenu || ConsoleWindow.IsOpen;
	}

	private static bool IsHigherVanillaModalOpen() =>
		ConsoleWindow.IsOpen
		|| Stationpedia.IsOpen
		|| InputWindowBase.IsInputWindow
		|| InventoryManager.ShowMenu
		|| IsAlertOpen
		|| IsPromptOpen
		|| IsConfirmationOpen;

	private static void PruneDestroyedModals() {
		for (int i = _openModals.Count - 1; i >= 0; i--) {
			if (_openModals[i] == null) {
				_openModals.RemoveAt(i);
			}
		}
	}

	private static void RestorePlayerKeysIfEmpty() {
		if (_openModals.Count > 0) return;
		InventoryManager.EnablePlayerKeys = _savedEnablePlayerKeys;
		ResetTransientKeyState();
	}

	private static void ResetTransientKeyState() {
		_dropdownWasOpen = false;
		_swallowNextCancelUp = false;
		_swallowNextSubmitUp = false;
		_pendingCancelUp = false;
	}

	private static bool HasOpenDropdown() {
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

	private static bool IsFocusedInputMultiLine() {
		if (EventSystem.current == null) return false;
		GameObject selected = EventSystem.current.currentSelectedGameObject;
		if (selected == null) return false;
		TMP_InputField inputField = selected.GetComponent<TMP_InputField>();
		return inputField != null && inputField.lineType != TMP_InputField.LineType.SingleLine;
	}
}
