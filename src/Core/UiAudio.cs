// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Stationeers.UiKit;

/// <summary>
/// Plays 2D non-positional vanilla Stationeers UI audio (<c>ClickLight</c>, <c>ClickMedium</c>,
/// <c>HoverLight</c>, <c>SFX_UI_Checkbox</c>, <c>SFX_UI_CheckboxOff</c>, <c>SliderClick</c>)
/// for screen-space modal controls via <see cref="UIAudioManager.Play"/>.
/// </summary>
public static class UiAudio {
	private const float HoverCooldownSeconds = 0.055f;
	private const float PostClickHoverSuppressSeconds = 0.16f;
	private const float SliderCooldownSeconds = 0.05f;

	private static float _lastHoverSoundTime = -1f;
	private static float _suppressHoverUntil = -1f;
	private static float _lastSliderSoundTime = -1f;

	/// <summary>
	/// Attaches 2D hover and click audio feedback to an interactive modal control.
	/// Safe to call on headless servers (no-op when <see cref="UiPrimitives.IsHeadless"/> is <c>true</c>).
	/// </summary>
	public static void Attach(GameObject target, bool playClick = true, bool playHover = true, bool accentClick = false) {
		if (UiPrimitives.IsHeadless || target == null || (!playClick && !playHover)) return;

		UiControlAudio audio = target.GetComponent<UiControlAudio>();
		if (audio == null) {
			audio = target.AddComponent<UiControlAudio>();
		}
		audio.PlayClick = playClick;
		audio.PlayHover = playHover;
		audio.AccentClick = accentClick;
	}

	/// <summary>
	/// Plays a 2D UI click sound (<c>ClickMedium</c> when <paramref name="medium"/> is <c>true</c>,
	/// otherwise <c>ClickLight</c>).
	/// </summary>
	public static void PlayClick(bool medium = false) {
		if (UiPrimitives.IsHeadless) return;
		SuppressHoverAfterAction();
		UIAudioManager.Play(medium ? UIAudioManager.ClickMediumHash : UIAudioManager.ClickLightHash);
	}

	/// <summary>
	/// Plays a throttled 2D UI hover tick (<c>HoverLight</c>).
	/// </summary>
	public static void PlayHover() {
		if (UiPrimitives.IsHeadless) return;
		float now = Time.unscaledTime;
		if (now < _suppressHoverUntil || now - _lastHoverSoundTime < HoverCooldownSeconds) return;
		_lastHoverSoundTime = now;
		UIAudioManager.Play(UIAudioManager.HoverLightHash);
	}

	/// <summary>
	/// Plays the vanilla checkbox on/off sound for a toggle state change.
	/// </summary>
	public static void PlayToggle(bool isOn) {
		if (UiPrimitives.IsHeadless) return;
		SuppressHoverAfterAction();
		UIAudioManager.Play(isOn ? UIAudioComponent.CheckBoxOnHash : UIAudioComponent.CheckBoxOffHash);
	}

	/// <summary>
	/// Plays a throttled slider tick (<c>SliderClick</c>) while dragging or stepping a slider.
	/// </summary>
	public static void PlaySliderTick() {
		if (UiPrimitives.IsHeadless) return;
		float now = Time.unscaledTime;
		if (now - _lastSliderSoundTime < SliderCooldownSeconds) return;
		_lastSliderSoundTime = now;
		UIAudioManager.Play(UIAudioManager.SliderClickHash);
	}

	/// <summary>
	/// Briefly suppresses hover ticks after a click or toggle to avoid double audio on pointer release.
	/// </summary>
	private static void SuppressHoverAfterAction() {
		_suppressHoverUntil = Time.unscaledTime + PostClickHoverSuppressSeconds;
	}
}

/// <summary>
/// Lightweight pointer listener attached to screen-space modal controls by <see cref="UiAudio.Attach"/>.
/// </summary>
internal sealed class UiControlAudio : MonoBehaviour, IPointerEnterHandler, IPointerDownHandler, IPointerClickHandler {
	/// <summary>Whether left-clicking this control plays a click sound.</summary>
	public bool PlayClick = true;

	/// <summary>Whether hovering this control plays a hover sound.</summary>
	public bool PlayHover = true;

	/// <summary>Whether clicks use <c>ClickMedium</c> instead of <c>ClickLight</c>.</summary>
	public bool AccentClick;

	private Selectable _selectable;
	private bool _pressedWhileInteractable;

	/// <summary>
	/// Caches any sibling <see cref="Selectable"/> so audio respects interactable state.
	/// </summary>
	private void Awake() {
		_selectable = GetComponent<Selectable>();
	}

	/// <inheritdoc />
	public void OnPointerEnter(PointerEventData eventData) {
		if (!PlayHover || !IsControlInteractable()) return;
		UiAudio.PlayHover();
	}

	/// <inheritdoc />
	public void OnPointerDown(PointerEventData eventData) {
		if (!PlayClick || eventData == null || eventData.button != PointerEventData.InputButton.Left) return;
		_pressedWhileInteractable = IsControlInteractable();
	}

	/// <inheritdoc />
	public void OnPointerClick(PointerEventData eventData) {
		if (!PlayClick || eventData == null || eventData.button != PointerEventData.InputButton.Left) return;
		bool canPlay = _pressedWhileInteractable || IsControlInteractable();
		_pressedWhileInteractable = false;
		if (!canPlay) return;
		UiAudio.PlayClick(AccentClick);
	}

	/// <summary>
	/// Returns <c>true</c> if the control has no <see cref="Selectable"/> or is currently interactable.
	/// </summary>
	private bool IsControlInteractable() => _selectable == null || _selectable.IsInteractable();
}
