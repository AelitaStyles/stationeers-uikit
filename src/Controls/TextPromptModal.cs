// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Stationeers.UiKit;

/// <summary>
/// Reusable UIKit text entry modal supporting single-line input, multi-line input,
/// and in-place live Markdown editing with a formatting toolbar.
/// </summary>
public sealed class TextPromptModal : ModalWindowBase {
	private const float SingleLineWidth = 540f;
	private const float MultiLineWidth = 620f;

	private static TextPromptModal _instance;

	private GameObject _modalRoot;
	private RectTransform _panelRect;
	private TextMeshProUGUI _titleLabel;

	private TMP_InputField _singleInput;
	private GameObject _multiContainer;
	private GameObject _markdownToolbar;
	private TMP_InputField _multiInput;
	private MarkdownLiveInput _liveMarkdown;

	private bool _isMultiLine;
	private bool _isMarkdown;
	private Action<string> _onConfirm;
	private Component _owner;
	private bool _hasOwner;

	/// <inheritdoc />
	protected override string InputStateKey => "StationeersUiKit_TextPrompt";

	/// <inheritdoc />
	protected override void OnEscapePressed() => Close();

	/// <inheritdoc />
	protected override void OnSubmitPressed() {
		if (!_isMultiLine) {
			ConfirmAndClose();
		}
	}

	/// <inheritdoc />
	protected override void Update() {
		if (IsModalInputAcquired && _hasOwner && (_owner == null || !_owner.gameObject.activeInHierarchy)) {
			Close();
			return;
		}
		base.Update();
	}

	/// <inheritdoc />
	protected override void OnDestroy() {
		base.OnDestroy();
		if (_modalRoot != null) {
			Destroy(_modalRoot);
			_modalRoot = null;
		}
		if (ReferenceEquals(_instance, this)) {
			_instance = null;
		}
	}

	/// <summary>
	/// Opens the text prompt modal. Pass <paramref name="owner"/> to automatically close the modal
	/// if the owning world object or screen is disabled or destroyed.
	/// </summary>
	public static void Show(
		string title,
		string initialValue,
		Action<string> onConfirm,
		string placeholder = "Enter text...",
		bool multiLine = false,
		bool markdown = false,
		int characterLimit = 0,
		Component owner = null
	) {
		EnsureInstance();
		_instance.OpenInternal(title, initialValue, onConfirm, placeholder, multiLine, markdown, characterLimit, owner);
	}

	/// <summary>
	/// Closes the prompt modal if currently open.
	/// </summary>
	public static void Close() {
		if (_instance == null) return;
		_instance._onConfirm = null;
		_instance._owner = null;
		_instance._hasOwner = false;
		if (_instance._modalRoot != null) {
			_instance._modalRoot.SetActive(false);
		}
		_instance.ReleaseModalInput();
	}

	/// <summary>
	/// Closes the prompt modal if it is currently open and owned by <paramref name="owner"/>.
	/// </summary>
	public static void CloseIfOwner(Component owner) {
		if (_instance == null || owner == null) return;
		if (_instance._hasOwner && ReferenceEquals(_instance._owner, owner)) {
			Close();
		}
	}

	private static void EnsureInstance() {
		if (_instance != null) {
			if (_instance._modalRoot == null) {
				_instance.BuildUi();
			}
			return;
		}
		GameObject host = new("StationeersUiKit_TextPromptHost");
		UnityEngine.Object.DontDestroyOnLoad(host);
		_instance = host.AddComponent<TextPromptModal>();
		_instance.BuildUi();
	}

	private void BuildUi() {
		var (root, panel) = ModalBuilder.Create("StationeersUiKit_TextPromptModal", SingleLineWidth, 200f, autoFitHeight: true);
		_modalRoot = root;
		_panelRect = panel;

		_titleLabel = ModalBuilder.CreateHeader(panel, "ENTER TEXT");

		// Single-line input
		_singleInput = InputFieldBuilder.Create(panel, "Enter text...", characterLimit: 0, height: 40f, multiLine: false);

		// Multi-line container (with optional live Markdown toolbar + in-place rendering)
		_multiContainer = ModalBuilder.CreateSection(panel, "MultiLineContainer", spacing: 8f);

		_markdownToolbar = ModalBuilder.CreateRow(_multiContainer.transform, "MarkdownToolbar", height: 28f, spacing: 6f);
		ButtonBuilder.Create(_markdownToolbar.transform, "H1", () => InsertLinePrefix("# "), height: 26f, width: 46f);
		ButtonBuilder.Create(_markdownToolbar.transform, "H2", () => InsertLinePrefix("## "), height: 26f, width: 46f);
		ButtonBuilder.Create(_markdownToolbar.transform, "Bold", () => WrapSelection("**", "**"), height: 26f, width: 64f);
		ButtonBuilder.Create(_markdownToolbar.transform, "Italic", () => WrapSelection("*", "*"), height: 26f, width: 64f);
		ButtonBuilder.Create(_markdownToolbar.transform, "Bullet", () => InsertLinePrefix("- "), height: 26f, width: 70f);
		UiPrimitives.AddFlexSpacer(_markdownToolbar.transform);

		_multiInput = InputFieldBuilder.Create(_multiContainer.transform, "Enter text...", characterLimit: 0, height: 260f, multiLine: true);
		_liveMarkdown = _multiInput.gameObject.AddComponent<MarkdownLiveInput>();
		_liveMarkdown.IsEnabled = false;

		ModalBuilder.CreateCancelConfirmFooter(panel, Close, ConfirmAndClose);
		_modalRoot.SetActive(false);
	}

	private void OpenInternal(
		string title,
		string initialValue,
		Action<string> onConfirm,
		string placeholder,
		bool multiLine,
		bool markdown,
		int characterLimit,
		Component owner
	) {
		_isMultiLine = multiLine || markdown;
		_isMarkdown = markdown;
		_onConfirm = onConfirm;
		_owner = owner;
		_hasOwner = owner != null;

		_titleLabel.text = (title ?? "ENTER TEXT").ToUpperInvariant();

		float targetWidth = _isMultiLine ? MultiLineWidth : SingleLineWidth;
		_panelRect.sizeDelta = new Vector2(targetWidth, _panelRect.sizeDelta.y);

		_singleInput.gameObject.SetActive(!_isMultiLine);
		_multiContainer.SetActive(_isMultiLine);
		_markdownToolbar.SetActive(_isMarkdown);

		if (_liveMarkdown != null) {
			_liveMarkdown.IsEnabled = _isMarkdown;
		}

		string startText = initialValue ?? string.Empty;
		TMP_InputField activeField = _isMultiLine ? _multiInput : _singleInput;
		activeField.characterLimit = Mathf.Max(0, characterLimit);
		InputFieldBuilder.SetPlaceholder(activeField, placeholder ?? "Enter text...");
		activeField.SetTextWithoutNotify(startText);

		_modalRoot.SetActive(true);
		_modalRoot.transform.SetAsLastSibling();
		LayoutRebuilder.ForceRebuildLayoutImmediate(_panelRect);

		if (_isMarkdown && _liveMarkdown != null) {
			_liveMarkdown.ApplyFormatting();
		}

		AcquireModalInput();
		SetCaret(activeField, activeField.text.Length);
	}

	private void WrapSelection(string prefix, string suffix) {
		if (_multiInput == null) return;
		string text = _multiInput.text ?? string.Empty;
		int a = Mathf.Clamp(_multiInput.selectionStringAnchorPosition, 0, text.Length);
		int b = Mathf.Clamp(_multiInput.selectionStringFocusPosition, 0, text.Length);
		int start = Mathf.Min(a, b);
		int end = Mathf.Max(a, b);

		string selected = text.Substring(start, end - start);
		string replacement = prefix + selected + suffix;
		string updated = text.Substring(0, start) + replacement + text.Substring(end);
		if (_multiInput.characterLimit > 0 && updated.Length > _multiInput.characterLimit) {
			_multiInput.ActivateInputField();
			return;
		}
		_multiInput.text = updated;

		int newCaret = selected.Length > 0 ? start + replacement.Length : start + prefix.Length;
		SetCaret(_multiInput, Mathf.Clamp(newCaret, 0, _multiInput.text.Length));
	}

	private void InsertLinePrefix(string prefix) {
		if (_multiInput == null) return;
		string text = _multiInput.text ?? string.Empty;
		int caret = Mathf.Clamp(_multiInput.stringPosition, 0, text.Length);
		int lineStart = caret > 0 ? text.LastIndexOf('\n', caret - 1) + 1 : 0;

		string updated = text.Insert(lineStart, prefix);
		if (_multiInput.characterLimit > 0 && updated.Length > _multiInput.characterLimit) {
			_multiInput.ActivateInputField();
			return;
		}
		_multiInput.text = updated;
		SetCaret(_multiInput, Mathf.Clamp(caret + prefix.Length, 0, _multiInput.text.Length));
	}

	private static void SetCaret(TMP_InputField field, int position) {
		field.ActivateInputField();
		field.stringPosition = position;
		field.selectionStringAnchorPosition = position;
		field.selectionStringFocusPosition = position;
	}

	private void ConfirmAndClose() {
		if (_hasOwner && (_owner == null || !_owner.gameObject.activeInHierarchy)) {
			Close();
			return;
		}

		TMP_InputField activeField = _isMultiLine ? _multiInput : _singleInput;
		string value = (activeField != null ? activeField.text : string.Empty) ?? string.Empty;
		value = value.TrimEnd('\u200b');

		Action<string> callback = _onConfirm;
		Close();
		callback?.Invoke(value);
	}
}
