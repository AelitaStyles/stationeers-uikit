// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using UnityEngine;
using UnityEngine.UI;

namespace Stationeers.UiKit;

/// <summary>
/// Smoothly fades top and bottom edge overlays on a <see cref="UnityEngine.UI.ScrollRect"/>
/// whenever content overflows past the visible viewport.
/// </summary>
public sealed class ScrollEdgeCues : MonoBehaviour {
	private const float FadeSpeed = 8f;
	private const float OverflowThreshold = 3f;
	private const float VisibilityEpsilon = 0.005f;

	/// <summary>Target scroll container monitored for vertical overflow.</summary>
	public ScrollRect ScrollRect;

	/// <summary>Fade overlay shown along the top edge when scrolled below the top.</summary>
	public Image TopCueImage;

	/// <summary>Fade overlay shown along the bottom edge when more content lies below.</summary>
	public Image BottomCueImage;

	private float _topAlpha;
	private float _bottomAlpha;

	private void OnEnable() {
		_topAlpha = 0f;
		_bottomAlpha = 0f;
		if (TopCueImage != null) TopCueImage.enabled = false;
		if (BottomCueImage != null) BottomCueImage.enabled = false;
	}

	private void LateUpdate() {
		if (ScrollRect == null || ScrollRect.content == null || ScrollRect.viewport == null) {
			return;
		}

		float overflow = ScrollRect.content.rect.height - ScrollRect.viewport.rect.height;
		float targetTop = 0f;
		float targetBottom = 0f;

		if (overflow > OverflowThreshold) {
			float position = ScrollRect.verticalNormalizedPosition;
			targetTop = position < 0.99f ? 1f : 0f;
			targetBottom = position > 0.01f ? 1f : 0f;
		}

		float step = Time.unscaledDeltaTime * FadeSpeed;
		UpdateCue(TopCueImage, ref _topAlpha, targetTop, step);
		UpdateCue(BottomCueImage, ref _bottomAlpha, targetBottom, step);
	}

	/// <summary>
	/// Smoothly steps <paramref name="alpha"/> towards <paramref name="target"/> and toggles <paramref name="cue"/> visibility.
	/// </summary>
	private static void UpdateCue(Image cue, ref float alpha, float target, float step) {
		if (cue == null) return;
		float next = Mathf.MoveTowards(alpha, target, step);
		bool shouldEnable = next > VisibilityEpsilon;
		if (Mathf.Approximately(next, alpha) && cue.enabled == shouldEnable) {
			return;
		}
		alpha = next;
		if (cue.enabled != shouldEnable) {
			cue.enabled = shouldEnable;
		}
		if (shouldEnable) {
			cue.color = new Color(1f, 1f, 1f, alpha);
		}
	}
}
