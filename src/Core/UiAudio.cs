// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using UnityEngine;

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

	/// <summary>Plays a 2D UI click sound (<c>ClickMedium</c> when <paramref name="medium"/> is <c>true</c>, otherwise <c>ClickLight</c>).</summary>
	public static void PlayClick(bool medium = false) {
		if (UiPrimitives.IsHeadless) return;
		SuppressHoverAfterAction();
		UIAudioManager.Play(medium ? UIAudioManager.ClickMediumHash : UIAudioManager.ClickLightHash);
	}

	/// <summary>Plays a throttled 2D UI hover tick (<c>HoverLight</c>).</summary>
	public static void PlayHover() {
		if (UiPrimitives.IsHeadless) return;
		float now = Time.unscaledTime;
		if (now < _suppressHoverUntil || now - _lastHoverSoundTime < HoverCooldownSeconds) return;
		_lastHoverSoundTime = now;
		UIAudioManager.Play(UIAudioManager.HoverLightHash);
	}

	/// <summary>Plays the vanilla checkbox on/off sound for a toggle state change.</summary>
	public static void PlayToggle(bool isOn) {
		if (UiPrimitives.IsHeadless) return;
		SuppressHoverAfterAction();
		UIAudioManager.Play(isOn ? UIAudioComponent.CheckBoxOnHash : UIAudioComponent.CheckBoxOffHash);
	}

	/// <summary>Plays a throttled slider tick (<c>SliderClick</c>) while dragging or stepping a slider.</summary>
	public static void PlaySliderTick() {
		if (UiPrimitives.IsHeadless) return;
		float now = Time.unscaledTime;
		if (now - _lastSliderSoundTime < SliderCooldownSeconds) return;
		_lastSliderSoundTime = now;
		UIAudioManager.Play(UIAudioManager.SliderClickHash);
	}

	private static void SuppressHoverAfterAction() {
		_suppressHoverUntil = Time.unscaledTime + PostClickHoverSuppressSeconds;
	}
}

/// <summary>
/// Lightweight pointer listener attached to screen-space modal controls by <see cref="UiAudio.Attach"/>.
/// </summary>
internal sealed class UiControlAudio : ControlAudioListener {
	/// <summary>Whether clicks use <c>ClickMedium</c> instead of <c>ClickLight</c>.</summary>
	public bool AccentClick;

	/// <inheritdoc />
	protected override void HandleHover() => UiAudio.PlayHover();

	/// <inheritdoc />
	protected override void HandleClick(bool canPlay, bool wasPressedWhileInteractable) {
		if (canPlay) {
			UiAudio.PlayClick(AccentClick);
		}
	}
}
