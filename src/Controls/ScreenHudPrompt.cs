// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using TMPro;
using UnityEngine;

namespace Stationeers.UiKit;

/// <summary>
/// Reusable bottom-centre <see cref="RenderMode.ScreenSpaceOverlay"/> HUD text prompt
/// (e.g. hold-to-act cues) with lazy canvas creation and automatic resource disposal.
/// </summary>
public sealed class ScreenHudPrompt {
	private readonly OwnedUnityResourceBag _resources = new();
	private readonly string _canvasName;
	private readonly float _fontSize;
	private readonly int _sortingOrder;

	private GameObject _root;
	private TextMeshProUGUI _label;

	/// <summary>Creates a lazy HUD prompt handle with the given overlay canvas name and style.</summary>
	public ScreenHudPrompt(string canvasName, float fontSize = 18f, int sortingOrder = 50) {
		_canvasName = string.IsNullOrEmpty(canvasName) ? "UiKit_HudPromptCanvas" : canvasName;
		_fontSize = fontSize;
		_sortingOrder = sortingOrder;
	}

	/// <summary>Displays <paramref name="text"/> at the bottom centre of the screen.</summary>
	public void Show(string text) {
		if (UiPrimitives.IsHeadless) {
			return;
		}
		EnsureBuilt();
		if (_root != null) {
			if (!_root.activeSelf) {
				_root.SetActive(true);
			}
			_label.text = text ?? string.Empty;
		}
	}

	/// <summary>Hides the prompt if currently visible.</summary>
	public void Hide() {
		if (_root != null && _root.activeSelf) {
			_root.SetActive(false);
		}
	}

	/// <summary>Destroys the prompt canvas on teardown.</summary>
	public void Destroy() {
		_resources.DestroyAll();
		_root = null;
		_label = null;
	}

	private void EnsureBuilt() {
		if (_root != null || UiPrimitives.IsHeadless) {
			return;
		}
		Canvas canvas = UiCanvasHelper.CreateOverlayCanvas(
			_canvasName,
			sortingOrder: _sortingOrder,
			parent: null,
			dontDestroyOnLoad: true,
			addScaler: true,
			addRaycaster: false
		);
		if (canvas == null) {
			return;
		}
		GameObject canvasGo = canvas.gameObject;
		_resources.Track(canvasGo);

		_label = UiPrimitives.CreateLabel(canvasGo.transform, string.Empty, _fontSize, UiTheme.TextPrimary, FontStyles.Bold);
		_label.alignment = TextAlignmentOptions.Center;
		_label.raycastTarget = false;

		RectTransform rt = _label.rectTransform;
		rt.anchorMin = new Vector2(0.35f, 0.12f);
		rt.anchorMax = new Vector2(0.65f, 0.17f);
		rt.offsetMin = Vector2.zero;
		rt.offsetMax = Vector2.zero;

		_root = canvasGo;
	}
}
