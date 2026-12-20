// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Stationeers.UiKit;

/// <summary>
/// Manages a WorldSpace title label that toggles in place into a <see cref="ScreenInlineInput"/>
/// for diegetic renaming without 2D modal popups.
/// </summary>
public sealed class ScreenInlineRename {
	private readonly TextMeshProUGUI _label;
	private readonly ScreenInlineInput _input;
	private readonly Button _button;
	private readonly Action<string> _onCommit;
	private string _currentText = string.Empty;
	private bool _editing;

	/// <summary>Read-only title label shown while not editing.</summary>
	public TextMeshProUGUI Label => _label;

	/// <summary>Inline text field shown while editing.</summary>
	public ScreenInlineInput Input => _input;

	/// <summary><c>RENAME</c> / <c>SAVE</c> toggle button.</summary>
	public Button Button => _button;

	/// <summary><c>true</c> while the inline input is active.</summary>
	public bool IsEditing => _editing;

	/// <summary><c>true</c> while the inline input holds keyboard focus.</summary>
	public bool IsFocused => _editing && _input != null && _input.IsFocused;

	internal ScreenInlineRename(TextMeshProUGUI label, ScreenInlineInput input, Button button, Action<string> onCommit) {
		_label = label;
		_input = input;
		_button = button;
		_onCommit = onCommit;
	}

	/// <summary>Updates the displayed title text when not actively editing.</summary>
	public void SetText(string text) {
		_currentText = text ?? string.Empty;
		if (!_editing && _label != null && _label.text != _currentText) {
			_label.text = _currentText;
		}
	}

	/// <summary>Begins editing, or commits the current input text if already editing.</summary>
	public void Toggle() {
		if (_editing) {
			Commit(_input != null ? _input.Value : _currentText);
		} else {
			Begin();
		}
	}

	/// <summary>Enters inline rename mode and focuses the input with all text selected.</summary>
	public void Begin() {
		if (_editing || _input == null) return;
		_editing = true;
		if (_label != null) {
			_label.gameObject.SetActive(false);
		}
		_input.gameObject.SetActive(true);
		_input.SetValue(_currentText, notify: false);
		_input.Focus(selectAllOnFocus: true);
		if (_button != null) {
			ScreenButtonBuilder.SetLabel(_button, "SAVE");
		}
	}

	/// <summary>Exits inline rename mode without committing and releases keyboard focus.</summary>
	public void Cancel() {
		_editing = false;
		if (_input != null) {
			_input.Blur();
			_input.gameObject.SetActive(false);
		}
		if (_label != null) {
			_label.gameObject.SetActive(true);
		}
		if (_button != null) {
			ScreenButtonBuilder.SetLabel(_button, "RENAME");
		}
	}

	internal void Commit(string value) {
		if (!_editing) return;
		Cancel();
		_onCommit?.Invoke(value);
	}
}

/// <summary>
/// Holds live value state for a <see cref="ScreenInputBuilder.CreatePrompt"/> control so
/// network updates stay in sync and open modals auto-close if the screen is disabled or destroyed.
/// </summary>
internal sealed class ScreenPromptField : MonoBehaviour {
	/// <summary>Visible value/placeholder label inside the prompt button.</summary>
	public TextMeshProUGUI ValueLabel;

	/// <summary>Optional backing inline input used when <see cref="ScreenInputBuilder.PreferInlineInput"/> is enabled.</summary>
	public ScreenInlineInput InlineInput;

	/// <summary>Current stored raw string value.</summary>
	public string CurrentValue = string.Empty;

	/// <summary>Placeholder text displayed when <see cref="CurrentValue"/> is empty.</summary>
	public string Placeholder = string.Empty;

	/// <summary>
	/// Updates the stored value and refreshes the backing inline input or fallback label.
	/// </summary>
	public void SetValue(string value) {
		CurrentValue = value ?? string.Empty;
		if (InlineInput != null) {
			InlineInput.SetValue(CurrentValue, notify: false);
			return;
		}
		RefreshDisplay();
	}

	/// <summary>
	/// Synchronises <see cref="CurrentValue"/> from an inline submit without re-entering <see cref="ScreenInlineInput"/>.
	/// </summary>
	public void SyncFromInline(string value) {
		CurrentValue = value ?? string.Empty;
	}

	/// <summary>
	/// Updates <see cref="ValueLabel"/> directly when no <see cref="InlineInput"/> is attached.
	/// </summary>
	public void RefreshDisplay() {
		if (ValueLabel == null) return;
		bool hasText = !string.IsNullOrEmpty(CurrentValue);
		ValueLabel.text = hasText ? CurrentValue : Placeholder;
		ValueLabel.color = hasText ? ScreenTheme.TextPrimary : ScreenTheme.TextMuted;
		ValueLabel.fontStyle = hasText ? FontStyles.Normal : FontStyles.Italic;
	}

	private void OnDisable() => TextPromptModal.CloseIfOwner(this);

	private void OnDestroy() => TextPromptModal.CloseIfOwner(this);
}
