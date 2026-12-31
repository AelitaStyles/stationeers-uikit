// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using UnityEngine;
using UnityEngine.UI;

namespace Stationeers.UiKit;

/// <summary>
/// Collapses a <see cref="ScrollRect"/> viewport's right scrollbar gutter whenever content fits
/// without scrolling, and optionally shows/hides an associated step-button column.
/// </summary>
internal sealed class ScrollGutterAutoLayout : MonoBehaviour {
	/// <summary>Scroll container monitored for vertical overflow.</summary>
	public ScrollRect Scroll { get; set; }

	/// <summary>Optional step-button column shown only while content overflows the viewport.</summary>
	public GameObject StepColumn { get; set; }

	/// <summary>Viewport right offset applied when no scrollbar is visible.</summary>
	public float CollapsedRightOffset { get; set; }

	/// <summary>Viewport right offset applied while scrolling or a scrollbar is active.</summary>
	public float ExpandedRightOffset { get; set; } = -12f;

	private float _lastContentHeight = -1f;
	private float _lastViewportHeight = -1f;
	private bool _lastScrollbarVisible;

	private void OnEnable() {
		_lastContentHeight = -1f;
		_lastViewportHeight = -1f;
		_lastScrollbarVisible = false;
	}

	private void LateUpdate() {
		if (Scroll == null || Scroll.content == null || Scroll.viewport == null) return;

		float contentH = Scroll.content.rect.height;
		float viewportH = Scroll.viewport.rect.height;
		bool scrollbarVisible = Scroll.verticalScrollbar != null && Scroll.verticalScrollbar.gameObject.activeSelf;
		if (!HasLayoutChanged(contentH, viewportH, scrollbarVisible)) {
			return;
		}
		_lastContentHeight = contentH;
		_lastViewportHeight = viewportH;
		_lastScrollbarVisible = scrollbarVisible;

		ApplyGutterLayout(contentH, viewportH, scrollbarVisible);
	}

	private bool HasLayoutChanged(float contentH, float viewportH, bool scrollbarVisible) =>
		!Mathf.Approximately(contentH, _lastContentHeight)
		|| !Mathf.Approximately(viewportH, _lastViewportHeight)
		|| scrollbarVisible != _lastScrollbarVisible;

	private void ApplyGutterLayout(float contentH, float viewportH, bool scrollbarVisible) {
		bool needsScroll = viewportH > 1f && contentH > viewportH + 4f;
		if (StepColumn != null && StepColumn.activeSelf != needsScroll) {
			StepColumn.SetActive(needsScroll);
		}

		float targetRight = (needsScroll || scrollbarVisible) ? ExpandedRightOffset : CollapsedRightOffset;
		Vector2 max = Scroll.viewport.offsetMax;
		if (!Mathf.Approximately(max.x, targetRight)) {
			Scroll.viewport.offsetMax = new Vector2(targetRight, max.y);
		}
	}
}
