// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using Assets.Scripts;
using Assets.Scripts.Inventory;
using Assets.Scripts.UI;
using HarmonyLib;
using UI;
using UnityEngine;

namespace Stationeers.UiKit;

/// <summary>
/// Base class for Stationeers modal windows.
/// Unlocks the cursor via <see cref="MouseModeController"/>, claims typing input in
/// <see cref="KeyManager"/>, blocks stray gameplay hotkeys while open, and handles
/// Cancel (Escape) and optional Submit (Enter) on key release to match vanilla modals.
/// </summary>
public abstract class ModalWindowBase : MonoBehaviour, IModal {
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
	protected bool IsTopModal => ModalInputCoordinator.IsTopModal(this);

	/// <summary>
	/// <c>true</c> while any UIKit modal or <see cref="ScreenInlineInput"/> currently holds input focus.
	/// </summary>
	public static bool IsAnyModalOpen => ModalInputCoordinator.IsAnyModalOpen;

	internal bool AllowsEscapeClose => CanCloseOnEscape;

	/// <summary>
	/// Returns <c>true</c> if any UIKit modal, vanilla modal or window, or non-Alt unlocked cursor is currently active.
	/// Useful for deferring startup popups until the player is not interacting with another window.
	/// </summary>
	public static bool IsAnyModalOrCursorActive() => ModalInputCoordinator.IsAnyModalOrCursorActive();

	/// <summary>
	/// Unlocks the cursor, claims typing input, and pushes this modal onto the open stack.
	/// Call when showing the modal.
	/// </summary>
	protected void AcquireModalInput() {
		if (UiPrimitives.IsHeadless) return;

		if (IsModalInputAcquired) {
			ModalInputCoordinator.PromoteModal(this);
			return;
		}
		IsModalInputAcquired = true;
		ModalInputCoordinator.Acquire(this, InputStateKey);
	}

	/// <summary>
	/// Restores cursor lock, releases typing input, and removes this modal from the open stack.
	/// Call when hiding the modal.
	/// </summary>
	protected void ReleaseModalInput() {
		if (!IsModalInputAcquired) return;
		IsModalInputAcquired = false;
		ModalInputCoordinator.Release(this, InputStateKey);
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
		ModalInputCoordinator.PollSubmit(this);
	}

	/// <summary>
	/// Dispatches any Cancel key release queued during <c>Update</c> and tracks open dropdowns.
	/// </summary>
	protected virtual void LateUpdate() {
		if (!IsModalInputAcquired || !IsTopModal) return;
		ModalInputCoordinator.PollLateUpdate(this);
	}

	/// <summary>Returns <c>true</c> while this modal holds modal input focus.</summary>
	public bool HasModalInput => IsModalInputAcquired;

	/// <summary>
	/// Closes this modal and releases its modal input lock. Override in subclasses that also hide a root GameObject.
	/// </summary>
	public virtual void CloseModal() {
		ReleaseModalInput();
	}

	/// <summary>
	/// Releases cursor lock and input state if the modal is destroyed while open.
	/// </summary>
	protected virtual void OnDestroy() {
		ReleaseModalInput();
	}

	/// <summary>
	/// Unsubscribes static scene-unload hooks, closes and destroys built-in singleton modals,
	/// destroys the persistent modal canvas, and restores player keys on plugin shutdown.
	/// </summary>
	public static void ShutdownStaticHooks() {
		ConfirmModal.Shutdown();
		TextPromptModal.Shutdown();
		ModalInputCoordinator.ShutdownStaticHooks();
		ModalBuilder.DestroyModalCanvas();
	}

	internal void InvokeEscapePressed() => OnEscapePressed();

	internal void InvokeSubmitPressed() => OnSubmitPressed();

	internal void InvokeSceneUnloaded() => OnSceneUnloaded();

	internal void ForceReleaseModalInput() => ReleaseModalInput();
}

/// <summary>
/// Reports open UIKit modals and <see cref="ScreenInlineInput"/> fields as active input windows so
/// vanilla <c>KeyWrap.InvokeEvent</c> and <c>InventoryManager</c> slot/seat hotkey polling
/// (<c>1</c>-<c>6</c>, <c>Shift+1</c> <c>!</c>, <c>[</c>/<c>]</c>, <c>V</c>) stay suppressed while typing,
/// even when <see cref="Cursor.visible"/> is <c>false</c> on stationary WorldSpace screens.
/// </summary>
[HarmonyPatch]
internal static class ModalInputWindowPatch {
	[HarmonyPatch(typeof(InputWindowBase), nameof(InputWindowBase.IsInputWindow), MethodType.Getter)]
	[HarmonyPostfix]
	private static void IsInputWindowPostfix(ref bool __result) {
		if (!__result && ModalWindowBase.IsAnyModalOpen) {
			__result = true;
		}
	}

	[HarmonyPatch(typeof(InventoryManager), "CheckDisplaySlotInput")]
	[HarmonyPrefix]
	private static bool CheckDisplaySlotInputPrefix() => !ModalWindowBase.IsAnyModalOpen;

	[HarmonyPatch(typeof(InventoryManager), "CheckSeatedInput")]
	[HarmonyPrefix]
	private static bool CheckSeatedInputPrefix() => !ModalWindowBase.IsAnyModalOpen;
}
