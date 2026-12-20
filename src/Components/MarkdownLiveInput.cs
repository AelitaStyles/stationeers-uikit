// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Reflection;
using HarmonyLib;
using TMPro;
using UnityEngine;

namespace Stationeers.UiKit;

/// <summary>
/// Renders lightweight Markdown in-place inside a <see cref="TMP_InputField"/> (e.g. typing
/// <c># Heading</c> enlarges and bolds that line directly in the input) while keeping
/// <see cref="TMP_InputField.text"/> pure Markdown and remapping <c>characterInfo.index</c>
/// 1-to-1 so caret placement, selection, and arrow-key navigation remain accurate.
/// </summary>
[DefaultExecutionOrder(1000)]
public sealed class MarkdownLiveInput : MonoBehaviour {
	private static readonly FieldInfo PreventCallbackField = AccessTools.Field(typeof(TMP_InputField), "m_PreventCallback");

	private TMP_InputField _input;
	private TMP_Text _subscribedText;
	private bool _enabled = true;
	private string _lastRaw;
	private string _lastFormatted;

	/// <summary>
	/// Enables or disables live in-place Markdown formatting on this input field.
	/// </summary>
	public bool IsEnabled {
		get => _enabled;
		set {
			if (_enabled == value) return;
			_enabled = value;
			_lastRaw = null;
			_lastFormatted = null;
			if (_input == null) {
				_input = GetComponent<TMP_InputField>();
			}
			if (_input != null) {
				_input.richText = _enabled;
				if (_input.textComponent != null) {
					_input.textComponent.richText = _enabled;
				}
				if (!_enabled) {
					_input.ForceLabelUpdate();
				} else {
					ApplyFormatting();
				}
			}
		}
	}

	private void Awake() {
		_input = GetComponent<TMP_InputField>();
		EnsureTextSubscription();
	}

	private void OnEnable() {
		EnsureTextSubscription();
		ApplyFormatting();
	}

	private void OnDisable() {
		UnsubscribeText();
		_lastRaw = null;
		_lastFormatted = null;
	}

	private void OnDestroy() {
		UnsubscribeText();
	}

	// Runs after TMP_InputField.LateUpdate() and before CanvasUpdateRegistry.PerformUpdate()
	// renders the frame and rebuilds the caret/selection mesh.
	private void LateUpdate() {
		if (_enabled) {
			ApplyFormatting();
		}
	}

	/// <summary>
	/// Re-applies in-place Markdown formatting to <see cref="TMP_InputField.textComponent"/>
	/// and remaps <c>characterInfo.index</c> to match raw character offsets.
	/// </summary>
	public void ApplyFormatting() {
		if (!CanFormatNow()) return;

		EnsureTextSubscription();
		TMP_Text textComponent = _input.textComponent;
		EnsureRichTextFlags(textComponent);
		RefreshFormattedCache();

		if (textComponent.text == _lastFormatted) {
			return;
		}

		// TMP_InputField registers UpdateLabel on textComponent.RegisterDirtyVerticesCallback,
		// which would synchronously overwrite textComponent.text back to raw text unless
		// m_PreventCallback is held during our assignment.
		PreventCallbackField?.SetValue(_input, true);
		try {
			textComponent.text = _lastFormatted;
			textComponent.ForceMeshUpdate(ignoreActiveState: false, forceTextReparsing: true);
			RemapCharacterIndices(textComponent.textInfo);
		} finally {
			PreventCallbackField?.SetValue(_input, false);
		}
	}

	private bool CanFormatNow() {
		if (_input == null) {
			_input = GetComponent<TMP_InputField>();
		}
		if (!_enabled || _input == null || _input.textComponent == null || !isActiveAndEnabled) {
			return false;
		}
		return !_input.isFocused || string.IsNullOrEmpty(Input.compositionString);
	}

	private void EnsureRichTextFlags(TMP_Text textComponent) {
		if (!_input.richText) {
			_input.richText = true;
		}
		if (!textComponent.richText) {
			textComponent.richText = true;
		}
		if (textComponent.parseCtrlCharacters) {
			textComponent.parseCtrlCharacters = false;
		}
	}

	private void RefreshFormattedCache() {
		string raw = _input.text ?? string.Empty;
		if (!string.Equals(raw, _lastRaw, StringComparison.Ordinal)) {
			_lastRaw = raw;
			_lastFormatted = UiTextFormatter.FormatMarkdownInPlace(raw) + "\u200b";
		}
	}

	/// <summary>
	/// Subscribes to <see cref="TMP_Text.OnPreRenderText"/> on the active text component so character indices are remapped before render.
	/// </summary>
	private void EnsureTextSubscription() {
		TMP_Text current = _input != null ? _input.textComponent : null;
		if (_subscribedText == current) return;
		UnsubscribeText();
		if (current != null) {
			current.OnPreRenderText += RemapCharacterIndices;
			_subscribedText = current;
		}
	}

	/// <summary>
	/// Unsubscribes from the currently tracked <see cref="TMP_Text.OnPreRenderText"/> callback.
	/// </summary>
	private void UnsubscribeText() {
		if (_subscribedText != null) {
			_subscribedText.OnPreRenderText -= RemapCharacterIndices;
			_subscribedText = null;
		}
	}

	/// <summary>
	/// Remaps every rendered glyph's <c>characterInfo.index</c> 1-to-1 with raw text positions so caret and selection stay aligned.
	/// </summary>
	private void RemapCharacterIndices(TMP_TextInfo info) {
		if (!_enabled || info == null || info.characterInfo == null) {
			return;
		}

		int count = Mathf.Min(info.characterCount, info.characterInfo.Length);
		for (int i = 0; i < count; i++) {
			info.characterInfo[i].index = i;
			info.characterInfo[i].stringLength = 1;
		}
	}
}
