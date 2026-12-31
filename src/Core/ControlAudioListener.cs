// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Stationeers.UiKit;

/// <summary>
/// Shared pointer-audio listener base handling hover/press/click gating against sibling
/// <see cref="Selectable"/> interactability for both 2D modal and 3D WorldSpace UI controls.
/// </summary>
public abstract class ControlAudioListener : MonoBehaviour, IPointerEnterHandler, IPointerDownHandler, IPointerClickHandler {
	/// <summary>Whether left-clicking this control plays a click sound.</summary>
	public bool PlayClick = true;

	/// <summary>Whether hovering this control plays a hover sound.</summary>
	public bool PlayHover = true;

	private Selectable _selectable;
	private bool _pressedWhileInteractable;

	/// <summary>Returns <c>true</c> if the control has no <see cref="Selectable"/> or is currently interactable.</summary>
	protected bool IsControlInteractable() => _selectable == null || _selectable.IsInteractable();

	/// <summary>Returns whether the control was interactable when pointer-down occurred.</summary>
	protected bool WasPressedWhileInteractable => _pressedWhileInteractable;

	private void Awake() => _selectable = GetComponent<Selectable>();

	/// <inheritdoc />
	public void OnPointerEnter(PointerEventData eventData) {
		if (!PlayHover || !IsControlInteractable()) {
			return;
		}
		HandleHover();
	}

	/// <inheritdoc />
	public void OnPointerDown(PointerEventData eventData) {
		if (!PlayClick || eventData == null || eventData.button != PointerEventData.InputButton.Left) {
			return;
		}
		_pressedWhileInteractable = IsControlInteractable();
		if (_pressedWhileInteractable) {
			OnInteractablePointerDown();
		}
	}

	/// <inheritdoc />
	public void OnPointerClick(PointerEventData eventData) {
		if (!PlayClick || eventData == null || eventData.button != PointerEventData.InputButton.Left) {
			return;
		}
		bool canPlay = _pressedWhileInteractable || IsControlInteractable();
		bool wasPressed = _pressedWhileInteractable;
		_pressedWhileInteractable = false;
		HandleClick(canPlay, wasPressed);
	}

	/// <summary>Hook invoked on pointer-down while the control is interactable.</summary>
	protected virtual void OnInteractablePointerDown() { }

	/// <summary>Plays the hover sound for this listener.</summary>
	protected abstract void HandleHover();

	/// <summary>Handles a left-click event once interactability has been evaluated.</summary>
	protected abstract void HandleClick(bool canPlay, bool wasPressedWhileInteractable);
}
