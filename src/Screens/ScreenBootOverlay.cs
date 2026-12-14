// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Stationeers.UiKit;

/// <summary>
/// Compact BIOS/POST power-on overlay mounted inside a WorldSpace UIKit viewport.
/// Plays a staggered monochrome self-test on cold power-up, blocking accidental
/// clicks until the display finishes initialising.
/// </summary>
public sealed class ScreenBootOverlay : MonoBehaviour {
	private const float DefaultDuration = 1.45f;
	private const float PostLine1Fraction = 0.12f;
	private const float PostLine2Fraction = 0.28f;
	private const float PostLine3Fraction = 0.46f;
	private const float PostLine4Fraction = 0.66f;
	private const float BarStartFraction = 0.08f;
	private const float BarEndFraction = 0.82f;
	private const float FadeStartFraction = 0.88f;

	private static readonly Color DividerColor = UiTheme.Rgb(58, 62, 70);
	private static readonly Color BarTrackColor = UiTheme.Rgb(34, 37, 43);
	private static readonly Color BarFillColor = UiTheme.Rgb(208, 214, 222);

	private CanvasGroup _canvasGroup;
	private TextMeshProUGUI _deviceLabel;
	private TextMeshProUGUI _logLabel;
	private RectTransform _barFill;

	private string _busLine = "DATA BUS ....... OK";
	private float _duration = DefaultDuration;
	private float _elapsed;
	private bool _playing;
	private int _lastStage = -1;

	/// <summary>Whether the boot overlay is currently playing.</summary>
	public bool IsPlaying => _playing;

	/// <summary>
	/// Creates a <see cref="ScreenBootOverlay"/> covering <paramref name="viewport"/> inside its bezel inset.
	/// </summary>
	public static ScreenBootOverlay Attach(RectTransform viewport, Vector2? bezelInset = null) {
		Vector2 inset = bezelInset ?? new Vector2(6f, 1f);

		GameObject root = UiPrimitives.CreateChild(
			viewport,
			"UiKit_BootOverlay",
			typeof(RectTransform),
			typeof(Image),
			typeof(CanvasGroup),
			typeof(LayoutElement)
		);
		UiPrimitives.StretchFull(root.GetComponent<RectTransform>(), inset, -inset);
		UiPrimitives.ConfigureSlicedImage(
			root.GetComponent<Image>(), ScreenAssets.RoundedSurface, ScreenTheme.LcdBlack, raycastTarget: true);

		LayoutElement le = root.GetComponent<LayoutElement>();
		le.ignoreLayout = true;

		ScreenBootOverlay overlay = root.AddComponent<ScreenBootOverlay>();
		overlay.BuildUi(root);
		root.SetActive(false);
		return overlay;
	}

	private void BuildUi(GameObject root) {
		_canvasGroup = root.GetComponent<CanvasGroup>();
		_canvasGroup.alpha = 1f;
		_canvasGroup.interactable = false;
		_canvasGroup.blocksRaycasts = true;

		GameObject body = UiPrimitives.CreateChild(
			root.transform, "BootBody", typeof(RectTransform), typeof(VerticalLayoutGroup));
		UiPrimitives.StretchFull(body.GetComponent<RectTransform>());
		UiPrimitives.ConfigureVerticalLayout(
			body.GetComponent<VerticalLayoutGroup>(),
			spacing: 6f,
			padding: new RectOffset(20, 20, 18, 18)
		);

		_deviceLabel = UiPrimitives.CreateLabel(
			body.transform, "TERMINAL", 14f, ScreenTheme.TextPrimary, FontStyles.Bold);
		_deviceLabel.enableWordWrapping = false;
		_deviceLabel.overflowMode = TextOverflowModes.Ellipsis;
		_deviceLabel.raycastTarget = false;
		LayoutElement devLe = _deviceLabel.gameObject.AddComponent<LayoutElement>();
		devLe.flexibleWidth = 1f;
		devLe.preferredHeight = 20f;

		GameObject divider = UiPrimitives.CreateChild(
			body.transform, "Divider", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
		Image divImg = divider.GetComponent<Image>();
		divImg.color = DividerColor;
		divImg.raycastTarget = false;
		UiPrimitives.SetFixedHeight(divider.GetComponent<LayoutElement>(), 1f, flexibleWidth: 1f);

		_logLabel = UiPrimitives.CreateLabel(
			body.transform, string.Empty, 12f, ScreenTheme.TextMuted);
		_logLabel.alignment = TextAlignmentOptions.TopLeft;
		_logLabel.enableWordWrapping = true;
		_logLabel.lineSpacing = 18f;
		_logLabel.raycastTarget = false;
		LayoutElement logLe = _logLabel.gameObject.AddComponent<LayoutElement>();
		logLe.flexibleWidth = 1f;
		logLe.flexibleHeight = 1f;

		GameObject track = UiPrimitives.CreateChild(
			body.transform, "BootBarTrack", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
		Image trackImg = track.GetComponent<Image>();
		trackImg.color = BarTrackColor;
		trackImg.raycastTarget = false;
		UiPrimitives.SetFixedHeight(track.GetComponent<LayoutElement>(), 4f, flexibleWidth: 1f);

		GameObject fill = UiPrimitives.CreateChild(
			track.transform, "BootBarFill", typeof(RectTransform), typeof(Image));
		_barFill = fill.GetComponent<RectTransform>();
		_barFill.anchorMin = Vector2.zero;
		_barFill.anchorMax = new Vector2(0f, 1f);
		_barFill.offsetMin = Vector2.zero;
		_barFill.offsetMax = Vector2.zero;
		Image fillImg = fill.GetComponent<Image>();
		fillImg.color = BarFillColor;
		fillImg.raycastTarget = false;
	}

	/// <summary>
	/// Starts the BIOS boot screen for <paramref name="deviceName"/>.
	/// </summary>
	public void Play(string deviceName, string busName = "DATA BUS", float duration = DefaultDuration) {
		string title = string.IsNullOrWhiteSpace(deviceName)
			? "TERMINAL"
			: deviceName.Trim().ToUpperInvariant();
		_deviceLabel.text = title;
		_busLine = string.IsNullOrWhiteSpace(busName)
			? "DATA BUS ....... OK"
			: $"{busName.Trim().ToUpperInvariant()} ... OK";

		_duration = Mathf.Max(0.5f, duration);
		_elapsed = 0f;
		_lastStage = -1;
		_playing = true;
		_canvasGroup.alpha = 1f;
		_barFill.anchorMax = new Vector2(0f, 1f);
		_logLabel.text = "_";

		transform.SetAsLastSibling();
		gameObject.SetActive(true);
	}

	/// <summary>Immediately stops and hides the boot overlay.</summary>
	public void Cancel() {
		_playing = false;
		_elapsed = _duration;
		_lastStage = -1;
		if (gameObject != null && gameObject.activeSelf) {
			gameObject.SetActive(false);
		}
	}

	private void Update() {
		if (!_playing) {
			return;
		}

		_elapsed += Time.unscaledDeltaTime;
		if (_elapsed >= _duration) {
			Cancel();
			return;
		}

		float progress = _elapsed / _duration;
		int stage = progress switch {
			>= PostLine4Fraction => 4,
			>= PostLine3Fraction => 3,
			>= PostLine2Fraction => 2,
			>= PostLine1Fraction => 1,
			_ => 0
		};

		if (stage != _lastStage) {
			_lastStage = stage;
			_logLabel.text = stage switch {
				0 => "_",
				1 => "POST ........... OK\n_",
				2 => "POST ........... OK\nMEM 64K ........ OK\n_",
				3 => $"POST ........... OK\nMEM 64K ........ OK\n{_busLine}\n_",
				_ => $"POST ........... OK\nMEM 64K ........ OK\n{_busLine}\nI/O READY"
			};
		}

		float barProgress = Mathf.Clamp01((progress - BarStartFraction) / (BarEndFraction - BarStartFraction));
		_barFill.anchorMax = new Vector2(barProgress, 1f);

		if (progress >= FadeStartFraction) {
			float fadeT = Mathf.Clamp01((progress - FadeStartFraction) / (1f - FadeStartFraction));
			_canvasGroup.alpha = 1f - fadeT;
		} else {
			_canvasGroup.alpha = 1f;
		}
	}
}
