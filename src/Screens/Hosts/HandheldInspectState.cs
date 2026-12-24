// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using Assets.Scripts;
using Assets.Scripts.GridSystem;
using Assets.Scripts.Inventory;
using Assets.Scripts.Objects;
using Assets.Scripts.Objects.Entities;
using Assets.Scripts.Objects.Items;
using Assets.Scripts.UI;
using UnityEngine;

namespace Stationeers.UiKit;

/// <summary>
/// Shared inspect-zoom state for handheld devices (tablets, cartridges, and tools).
/// Encapsulates crosshair hiding, edge-triggered multiplayer inspect callbacks, active-hand
/// checks, and <see cref="HandheldInspectIk"/> blending.
/// </summary>
public sealed class HandheldInspectState {
	private readonly Action<long, bool> _onLocalInspectChanged;
	private float _inspectBlend;
	private bool _remoteInspecting;
	private bool _lastSentInspectState;
	private bool _hidCrosshair;
	private long _cachedThingId;

	/// <summary>
	/// Creates a handheld inspect state tracker with an optional callback fired whenever the
	/// local player's inspect state toggles (for multiplayer sync).
	/// </summary>
	public HandheldInspectState(Action<long, bool> onLocalInspectChanged = null) {
		_onLocalInspectChanged = onLocalInspectChanged;
	}

	/// <summary>Current 0..1 linear inspect transition blend.</summary>
	public float Blend => _inspectBlend;

	/// <summary>Updates the inspect state received from a remote multiplayer peer.</summary>
	public void SetRemoteInspecting(bool inspecting) {
		_remoteInspecting = inspecting;
	}

	/// <summary>
	/// Returns <c>true</c> while the game is unpaused, Alt is held, and no modal text input has focus.
	/// </summary>
	public static bool IsLocalInspectInputActive() {
		return !WorldManager.IsGamePaused
			&& MouseModeController.AltKeyDown
			&& !InputWindowBase.IsInputWindow
			&& KeyManager.InputState != KeyInputState.Typing;
	}

	/// <summary>
	/// Returns <c>true</c> when <paramref name="cartridge"/> is the active cartridge in a powered
	/// <see cref="Tablet"/> (including multi-slot <see cref="AdvancedTablet"/>) held in the local
	/// player's active hand.
	/// </summary>
	public static bool IsLocalActiveHeldTablet(Cartridge cartridge) {
		if (cartridge == null) return false;
		Tablet tablet = cartridge.Tablet;
		if (!IsPoweredActiveTablet(tablet, cartridge)) return false;
		return IsLocalActiveHeldItem(tablet);
	}

	private static bool IsPoweredActiveTablet(Tablet tablet, Cartridge cartridge) =>
		tablet != null
		&& tablet.OnOff
		&& tablet.Powered
		&& !tablet.IsOccluded
		&& tablet.Cartridge == cartridge;

	/// <summary>
	/// Returns <c>true</c> when <paramref name="thing"/> is held in the local player's active hand.
	/// </summary>
	public static bool IsLocalActiveHeldItem(Thing thing) {
		if (thing == null || InventoryManager.Instance == null) {
			return false;
		}
		Human human = thing.RootParentHuman;
		if (human == null || human.State != EntityState.Alive || human != InventoryManager.ParentHuman || !human.HasAuthority) {
			return false;
		}
		return InventoryManager.ActiveHandSlot?.Get() == thing;
	}

	/// <summary>
	/// Fires the edge-triggered inspect callback when the local inspect state changes.
	/// Caches the reference ID so teardown can still notify peers if the <see cref="Thing"/> is being destroyed.
	/// </summary>
	public void SyncLocalInspect(Thing thing, bool wantInspect) {
		if (thing != null && thing.ReferenceId > 0) {
			_cachedThingId = thing.ReferenceId;
		}
		if (wantInspect == _lastSentInspectState) {
			return;
		}
		_lastSentInspectState = wantInspect;

		long targetId = ResolveTargetThingId(thing);
		if (GameManager.GameState == GameState.Running
			&& targetId > 0
			&& (!wantInspect || (thing != null && !thing.BeingDestroyed))) {
			_onLocalInspectChanged?.Invoke(targetId, wantInspect);
		}
	}

	private long ResolveTargetThingId(Thing thing) =>
		thing != null && thing.ReferenceId > 0 ? thing.ReferenceId : _cachedThingId;

	/// <summary>Shows or hides the local HUD crosshair while inspecting.</summary>
	public void SetCrosshairHidden(bool hidden) {
		TabletScreenHost.SetCrosshairHidden(hidden, ref _hidCrosshair);
	}

	/// <summary>Resets transient inspect blend, remote flag, crosshair, and network state.</summary>
	public void Reset(Thing thing) {
		SyncLocalInspect(thing, false);
		SetCrosshairHidden(false);
		_inspectBlend = 0f;
		_remoteInspecting = false;
	}

	/// <summary>
	/// Smoothly blends and applies <see cref="HandheldInspectIk"/> for a held item's screen transform.
	/// </summary>
	public void ApplyHeldItemIk(
		Thing heldItem,
		Transform screenTransform,
		bool wantLocalInspect,
		float transitionSpeed,
		float firstPersonDistance = 0.205f,
		float firstPersonVerticalOffset = -0.008f,
		float thirdPersonForwardDistance = HandheldInspectIk.DefaultThirdPersonForwardDistance,
		float thirdPersonVerticalOffset = HandheldInspectIk.DefaultThirdPersonVerticalOffset
	) {
		if (!TryResolveHeldHuman(heldItem, screenTransform, out Human human, out bool inLeft)) {
			return;
		}

		bool isLocalHuman = IsLocalAuthorityHuman(human);
		bool wantInspect = isLocalHuman
			? (InventoryManager.ActiveHandSlot?.Get() == heldItem && wantLocalInspect)
			: _remoteInspecting;

		if (!StepInspectBlend(wantInspect, transitionSpeed)) {
			return;
		}

		float smooth = Mathf.SmoothStep(0f, 1f, _inspectBlend);
		bool useFirstPerson = isLocalHuman && !CameraController.IsThirdPerson;

		HandheldInspectIk.Apply(
			human, screenTransform, inLeft, useFirstPerson, smooth,
			firstPersonDistance: firstPersonDistance,
			firstPersonVerticalOffset: firstPersonVerticalOffset,
			thirdPersonForwardDistance: thirdPersonForwardDistance,
			thirdPersonVerticalOffset: thirdPersonVerticalOffset
		);
	}

	private bool TryResolveHeldHuman(Thing heldItem, Transform screenTransform, out Human human, out bool inLeft) {
		human = null;
		inLeft = false;
		if (heldItem == null || screenTransform == null) {
			ResetBlendAndRemote();
			return false;
		}

		human = heldItem.RootParentHuman;
		if (!IsAliveAndVisibleHuman(human)) {
			return false;
		}

		inLeft = human.LeftHandSlot?.Get() == heldItem;
		bool inRight = !inLeft && human.RightHandSlot?.Get() == heldItem;
		if (!inLeft && !inRight) {
			ResetBlendAndRemote();
			return false;
		}
		return true;
	}

	private bool IsAliveAndVisibleHuman(Human human) {
		if (human == null || human.State != EntityState.Alive) {
			ResetBlendAndRemote();
			return false;
		}
		if (human.IsOccluded || human.Animator == null) {
			_inspectBlend = 0f;
			return false;
		}
		return true;
	}

	private void ResetBlendAndRemote() {
		_inspectBlend = 0f;
		_remoteInspecting = false;
	}

	private static bool IsLocalAuthorityHuman(Human human) =>
		InventoryManager.Instance != null && human == InventoryManager.ParentHuman && human.HasAuthority;

	private bool StepInspectBlend(bool wantInspect, float transitionSpeed) {
		float targetBlend = wantInspect ? 1f : 0f;
		if (_inspectBlend <= 0.0001f && targetBlend <= 0f) {
			return false;
		}

		_inspectBlend = Mathf.MoveTowards(_inspectBlend, targetBlend, Time.unscaledDeltaTime * transitionSpeed);
		if (_inspectBlend <= 0.0001f) {
			_inspectBlend = 0f;
			return false;
		}
		return true;
	}
}
