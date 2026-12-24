// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System.Collections.Generic;
using Assets.Scripts;
using Assets.Scripts.Inventory;
using Assets.Scripts.UI;
using InputSystem;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Stationeers.UiKit;

/// <summary>
/// Manages the shared UIKit modal stack, Cancel/Submit key latching, and scene-unload teardown.
/// </summary>
internal static class ModalInputCoordinator {
	private static readonly List<ModalWindowBase> _openModals = new();
	private static KeyWrap _boundCancelKey;
	private static bool _sceneUnloadHooked;
	private static bool _savedEnablePlayerKeys = true;
	private static bool _dropdownWasOpen;
	private static bool _swallowNextCancelUp;
	private static bool _swallowNextSubmitUp;
	private static bool _pendingCancelUp;
	private static int _lastSubmitFrame = -1;

	internal static bool IsTopModal(ModalWindowBase modal) =>
		_openModals.Count > 0 && ReferenceEquals(_openModals[_openModals.Count - 1], modal);

	internal static bool IsAnyModalOpen {
		get {
			PruneDestroyedModals();
			return _openModals.Count > 0;
		}
	}

	internal static bool IsAnyModalOrCursorActive() {
		PruneDestroyedModals();
		return _openModals.Count > 0 || VanillaModalProbe.IsAnyVanillaModalOrCursorActive();
	}

	internal static void PromoteModal(ModalWindowBase modal) {
		PruneDestroyedModals();
		_openModals.Remove(modal);
		_openModals.Add(modal);
	}

	internal static void Acquire(ModalWindowBase modal, string inputStateKey) {
		PruneDestroyedModals();
		if (_openModals.Count == 0) {
			_savedEnablePlayerKeys = InventoryManager.EnablePlayerKeys;
			InventoryManager.EnablePlayerKeys = false;
			ResetTransientKeyState();
			EnsureCancelBindings();
			EnsureSceneUnloadHook();
		}

		_openModals.Remove(modal);
		_openModals.Add(modal);

		MouseModeController.AddModal(modal);
		KeyManager.SetInputState(inputStateKey, KeyInputState.Typing);
	}

	internal static void Release(ModalWindowBase modal, string inputStateKey) {
		bool wasTop = IsTopModal(modal);
		_openModals.Remove(modal);
		if (wasTop) {
			_dropdownWasOpen = false;
			_swallowNextCancelUp = false;
			_swallowNextSubmitUp = false;
		}
		MouseModeController.RemoveModal(modal);
		KeyManager.RemoveInputState(inputStateKey);
		VanillaModalProbe.ClearEventSystemSelection();

		PruneDestroyedModals();
		RestorePlayerKeysIfEmpty();
	}

	internal static void PollSubmit(ModalWindowBase modal) {
		if (IsSubmitKeyDown() && ShouldSwallowSubmit()) {
			_swallowNextSubmitUp = true;
		}
		if (!IsSubmitKeyUp()) return;

		if (_swallowNextSubmitUp) {
			_swallowNextSubmitUp = false;
			return;
		}
		if (CanDispatchSubmit()) {
			_lastSubmitFrame = Time.frameCount;
			modal.InvokeSubmitPressed();
		}
	}

	internal static void PollLateUpdate(ModalWindowBase modal) {
		if (_pendingCancelUp) {
			_pendingCancelUp = false;
			DispatchCancelKeyUp();
			if (!modal.HasModalInput || !IsTopModal(modal)) return;
		}
		_dropdownWasOpen = VanillaModalProbe.HasOpenDropdown();
	}

	internal static void ShutdownStaticHooks() {
		if (_sceneUnloadHooked) {
			SceneManager.sceneUnloaded -= OnAnySceneUnloaded;
			_sceneUnloadHooked = false;
		}
		if (_openModals.Count > 0) {
			List<ModalWindowBase> snapshot = new(_openModals);
			for (int i = snapshot.Count - 1; i >= 0; i--) {
				ModalWindowBase modal = snapshot[i];
				if (modal != null && modal.HasModalInput) {
					modal.ForceReleaseModalInput();
				}
			}
			_openModals.Clear();
			RestorePlayerKeysIfEmpty();
		}
		if (_boundCancelKey != null) {
			if (KeyWrapBindings._bindingsMap != null
				&& KeyWrapBindings._bindingsMap.TryGetValue(_boundCancelKey, out HashSet<KeyWrapBindings.Binding> bindings)) {
				bindings.Remove(new KeyWrapBindings.Binding(InputPhase.Down, OnCancelKeyDown, KeyInputState.Typing));
				bindings.Remove(new KeyWrapBindings.Binding(InputPhase.Up, OnCancelKeyUp, KeyInputState.Typing));
				KeyWrapBindings.CleanUp(_boundCancelKey);
			}
			_boundCancelKey = null;
		}
	}

	private static bool IsSubmitKeyDown() => Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter);

	private static bool IsSubmitKeyUp() => Input.GetKeyUp(KeyCode.Return) || Input.GetKeyUp(KeyCode.KeypadEnter);

	private static bool ShouldSwallowSubmit() =>
		_dropdownWasOpen || VanillaModalProbe.HasOpenDropdown() || VanillaModalProbe.IsHigherVanillaModalOpen();

	private static bool CanDispatchSubmit() =>
		_lastSubmitFrame != Time.frameCount
		&& !VanillaModalProbe.IsHigherVanillaModalOpen()
		&& !_dropdownWasOpen
		&& !VanillaModalProbe.IsFocusedInputMultiLine();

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
		try {
			for (int i = snapshot.Count - 1; i >= 0; i--) {
				ModalWindowBase modal = snapshot[i];
				if (modal == null) continue;
				modal.InvokeSceneUnloaded();
				if (modal != null && modal.HasModalInput) {
					modal.ForceReleaseModalInput();
				}
			}
		} finally {
			PruneDestroyedModals();
			RestorePlayerKeysIfEmpty();
		}
	}

	private static void OnCancelKeyDown() {
		if (_openModals.Count == 0) return;

		// EventSystem closes expanded TMP_Dropdowns on KeyDown; swallow the matching KeyUp
		// so Escape dismisses only the dropdown and not the whole modal.
		if (_dropdownWasOpen || VanillaModalProbe.HasOpenDropdown()) {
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

		if (VanillaModalProbe.TryCancelHigherVanillaModal()) return;

		ModalWindowBase top = _openModals[_openModals.Count - 1];
		if (top != null && top.AllowsEscapeClose) {
			top.InvokeEscapePressed();
		}
	}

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
}
