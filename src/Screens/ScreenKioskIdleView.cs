// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Stationeers.UiKit;

/// <summary>
/// Reusable kiosk idle screen with a full-surface tap target, dual animated pulse rings,
/// centred badge slot, title, and "TOUCH TO ACCESS" prompt that adapts between stacked (1x1/1x2)
/// and side-by-side (2x1 wide) console layouts.
/// </summary>
public sealed class ScreenKioskIdleView {
	private const float DefaultPingPeriodSeconds = 2.6f;

	/// <summary>Root GameObject of the idle screen.</summary>
	public GameObject Root { get; }

	/// <summary>Square 1:1 badge stage inside the idle view (holds pulse rings and badge graphic).</summary>
	public RectTransform BadgeStage { get; }

	/// <summary>Primary uppercase title label.</summary>
	public TextMeshProUGUI TitleLabel { get; }

	/// <summary>Secondary "TOUCH TO ACCESS" hint label.</summary>
	public TextMeshProUGUI HintLabel { get; }

	private readonly RectTransform _badgeSlot;
	private readonly RectTransform _textCol;
	private readonly Image _pingRingA;
	private readonly Image _pingRingB;
	private Color _accentColor;

	private ScreenKioskIdleView(
		GameObject root,
		RectTransform badgeSlot,
		RectTransform badgeStage,
		RectTransform textCol,
		Image pingRingA,
		Image pingRingB,
		TextMeshProUGUI titleLabel,
		TextMeshProUGUI hintLabel,
		Color accentColor
	) {
		Root = root;
		_badgeSlot = badgeSlot;
		BadgeStage = badgeStage;
		_textCol = textCol;
		_pingRingA = pingRingA;
		_pingRingB = pingRingB;
		TitleLabel = titleLabel;
		HintLabel = hintLabel;
		_accentColor = accentColor;
	}

	/// <summary>
	/// Creates a kiosk idle screen inside <paramref name="stage"/> with optional direct <paramref name="badgeSprite"/>.
	/// Callers that need a custom badge (such as a tinted circle + RawImage icon) can pass <c>null</c>
	/// and add children directly to <see cref="BadgeStage"/>.
	/// </summary>
	public static ScreenKioskIdleView Create(
		RectTransform stage,
		string title,
		Action onTap,
		Color? accentColor = null,
		Sprite badgeSprite = null,
		string hint = "TOUCH TO ACCESS"
	) {
		Color accent = accentColor ?? ScreenTheme.VariantAccent;
		var (root, badgeSlot, badgeStage, textCol, pingRingA, pingRingB, titleLabel, hintLabel) =
			ScreenKioskIdleViewBuilder.BuildElements(stage, title, onTap, badgeSprite, hint);

		ScreenKioskIdleView view = new(
			root, badgeSlot, badgeStage, textCol, pingRingA, pingRingB, titleLabel, hintLabel, accent);
		view.ApplyLayout(isWide: false);
		return view;
	}

	/// <summary>Updates the accent colour used for the animated pulse rings.</summary>
	public void SetAccentColor(Color accentColor) {
		_accentColor = accentColor;
	}

	/// <summary>Updates the idle screen title text.</summary>
	public void SetTitle(string title) {
		if (TitleLabel != null) {
			UiPrimitives.SetTextIfChanged(TitleLabel, (title ?? string.Empty).ToUpperInvariant());
		}
	}

	/// <summary>Positions the badge and title stack for wide (2x1) or stacked (1x1) viewports.</summary>
	public void ApplyLayout(bool isWide) =>
		ApplyLayout(isWide ? ScreenAspectLayout.Wide : ScreenAspectLayout.Square);

	/// <summary>Positions the badge and title stack for Square (1x1), Wide (2x1), or Tall (1x2) viewports.</summary>
	public void ApplyLayout(ScreenAspectLayout layout) {
		if (layout == ScreenAspectLayout.Wide) {
			_badgeSlot.anchorMin = new Vector2(0.06f, 0.14f);
			_badgeSlot.anchorMax = new Vector2(0.40f, 0.86f);
			_textCol.anchorMin = new Vector2(0.42f, 0.22f);
			_textCol.anchorMax = new Vector2(0.94f, 0.78f);
			if (TitleLabel != null) {
				TitleLabel.alignment = TextAlignmentOptions.Left;
				TitleLabel.fontSize = 28f;
			}
			if (HintLabel != null) {
				HintLabel.alignment = TextAlignmentOptions.Left;
			}
		} else if (layout == ScreenAspectLayout.Tall) {
			_badgeSlot.anchorMin = new Vector2(0.10f, 0.42f);
			_badgeSlot.anchorMax = new Vector2(0.90f, 0.82f);
			_textCol.anchorMin = new Vector2(0.06f, 0.22f);
			_textCol.anchorMax = new Vector2(0.94f, 0.40f);
			if (TitleLabel != null) {
				TitleLabel.alignment = TextAlignmentOptions.Center;
				TitleLabel.fontSize = 26f;
			}
			if (HintLabel != null) {
				HintLabel.alignment = TextAlignmentOptions.Center;
			}
		} else {
			_badgeSlot.anchorMin = new Vector2(0.14f, 0.36f);
			_badgeSlot.anchorMax = new Vector2(0.86f, 0.88f);
			_textCol.anchorMin = new Vector2(0.06f, 0.08f);
			_textCol.anchorMax = new Vector2(0.94f, 0.34f);
			if (TitleLabel != null) {
				TitleLabel.alignment = TextAlignmentOptions.Center;
				TitleLabel.fontSize = 24f;
			}
			if (HintLabel != null) {
				HintLabel.alignment = TextAlignmentOptions.Center;
			}
		}
	}

	/// <summary>Advances the dual expanding pulse rings using <see cref="Time.unscaledTime"/>.</summary>
	public void AnimatePingRings(float periodSeconds = DefaultPingPeriodSeconds) {
		float t = Time.unscaledTime / Mathf.Max(0.25f, periodSeconds);
		UpdatePingRing(_pingRingA, Mathf.Repeat(t, 1f));
		UpdatePingRing(_pingRingB, Mathf.Repeat(t + 0.5f, 1f));
	}

	/// <summary>
	/// Creates a thin auto-return timeout bar along the bottom of an active kiosk view,
	/// returning the fill <see cref="RectTransform"/> and its <see cref="Image"/>.
	/// </summary>
	public static (RectTransform fill, Image fillImage) CreateTimeoutBar(
		Transform parent,
		Color? accentColor = null,
		float height = 3f
	) => ScreenKioskBadgeBuilder.CreateTimeoutBar(parent, accentColor, height);

	private void UpdatePingRing(Image ring, float phase) {
		if (ring == null) {
			return;
		}
		float eased = 1f - (1f - phase) * (1f - phase);
		float scale = Mathf.Lerp(0.95f, 1.42f, eased);
		ring.rectTransform.localScale = new Vector3(scale, scale, 1f);
		float fadeIn = Mathf.Clamp01(phase / 0.12f);
		float fadeOut = 1f - eased;
		Color c = _accentColor;
		c.a = fadeIn * fadeOut * 0.65f;
		ring.color = c;
	}
}
