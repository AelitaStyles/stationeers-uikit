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

	private static readonly SingletonModalHost<TextPromptModal> Host = new("StationeersUiKit_TextPromptHost");
	private static TextPromptModal Instance => Host.Current;

	private GameObject _modalRoot;
	private RectTransform _panelRect;
	private TextMeshProUGUI _titleLabel;

	private TMP_InputField _singleInput;
	private GameObject _multiContainer;
	private GameObject _markdownToolbar;
	private TMP_InputField _multiInput;
	private MarkdownLiveInput _liveMarkdown;

	private bool _isMultiLine;
	private Action<string> _onConfirm;
	private Action _onCancel;
	private Action<string> _onValueChanged;
	private Component _owner;
	private bool _hasOwner;

	/// <inheritdoc />
	protected override string InputStateKey => "StationeersUiKit_TextPrompt";

	/// <summary>
	/// <c>true</c> while the text prompt modal is currently open.
	/// </summary>
	public static bool IsOpen => Host.IsOpen;

	/// <inheritdoc />
	protected override void OnEscapePressed() => CancelAndClose();

	/// <inheritdoc />
	public override void CloseModal() => Close();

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
		Host.NotifyDestroyed(this);
	}

	/// <summary>Options object for <see cref="Show(Request)"/>.</summary>
	public sealed class Request {
		/// <summary>Modal title heading.</summary>
		public string Title { get; set; }
		/// <summary>Initial text value.</summary>
		public string InitialValue { get; set; }
		/// <summary>Callback invoked with the confirmed text.</summary>
		public Action<string> OnConfirm { get; set; }
		/// <summary>Placeholder text shown when empty.</summary>
		public string Placeholder { get; set; } = "Enter text...";
		/// <summary>Whether multi-line editing is enabled.</summary>
		public bool MultiLine { get; set; }
		/// <summary>Whether live Markdown editing is enabled.</summary>
		public bool Markdown { get; set; }
		/// <summary>Maximum character count (0 = unlimited).</summary>
		public int CharacterLimit { get; set; }
		/// <summary>Owning world component whose disable/destroy auto-closes this modal.</summary>
		public Component Owner { get; set; }
		/// <summary>TMP input content type.</summary>
		public TMP_InputField.ContentType ContentType { get; set; } = TMP_InputField.ContentType.Standard;
		/// <summary>Optional cancel callback.</summary>
		public Action OnCancel { get; set; }
		/// <summary>Optional live change callback.</summary>
		public Action<string> OnValueChanged { get; set; }
		/// <summary>Whether to select all initial text on open.</summary>
		public bool SelectAll { get; set; }
	}

	/// <summary>Opens the text prompt modal using a <see cref="Request"/> options object.</summary>
	public static void Show(Request request) {
		if (request == null) return;
		Show(
			request.Title,
			request.InitialValue,
			request.OnConfirm,
			request.Placeholder,
			request.MultiLine,
			request.Markdown,
			request.CharacterLimit,
			request.Owner,
			request.ContentType,
			request.OnCancel,
			request.OnValueChanged,
			request.SelectAll
		);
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
		Component owner = null,
		TMP_InputField.ContentType contentType = TMP_InputField.ContentType.Standard,
		Action onCancel = null,
		Action<string> onValueChanged = null,
		bool selectAll = false
	) {
		TextPromptModal modal = EnsureInstance();
		if (modal == null) return;
		modal.OpenInternal(
			title,
			initialValue,
			onConfirm,
			placeholder,
			multiLine,
			markdown,
			characterLimit,
			owner,
			contentType,
			onCancel,
			onValueChanged,
			selectAll
		);
	}

	/// <summary>
	/// Closes the prompt modal silently without invoking cancel or confirm callbacks.
	/// </summary>
	public static void Close() {
		TextPromptModal modal = Instance;
		if (modal == null) return;
		modal._onConfirm = null;
		modal._onCancel = null;
		modal._onValueChanged = null;
		modal._owner = null;
		modal._hasOwner = false;
		if (modal._modalRoot != null) {
			modal._modalRoot.SetActive(false);
		}
		modal.ReleaseModalInput();
	}

	/// <summary>
	/// Cancels and closes the prompt modal if open, invoking any registered cancel callback.
	/// </summary>
	public static void Cancel() {
		TextPromptModal modal = Instance;
		if (modal == null || !modal.IsModalInputAcquired) return;
		modal.CancelAndClose();
	}

	/// <summary>
	/// Closes the prompt modal if it is currently open and owned by <paramref name="owner"/>.
	/// </summary>
	public static void CloseIfOwner(Component owner) {
		TextPromptModal modal = Instance;
		if (modal == null || owner == null) return;
		if (modal._hasOwner && ReferenceEquals(modal._owner, owner)) {
			Close();
		}
	}

	/// <summary>
	/// Closes any open prompt and destroys the persistent modal host on plugin unload.
	/// </summary>
	public static void Shutdown() => Host.Reset();

	/// <summary>
	/// Lazily creates the persistent singleton modal host and rebuilds its UI if destroyed.
	/// </summary>
	private static TextPromptModal EnsureInstance() {
		TextPromptModal modal = Host.GetOrCreate();
		if (modal != null && modal._modalRoot == null) {
			modal.BuildUi();
		}
		return modal;
	}

	/// <summary>
	/// Constructs the modal window hierarchy with single-line, multi-line, and Markdown toolbar controls.
	/// </summary>
	private void BuildUi() {
		var (root, panel) = ModalBuilder.Create("StationeersUiKit_TextPromptModal", SingleLineWidth, 200f, autoFitHeight: true);
		_modalRoot = root;
		_panelRect = panel;

		_titleLabel = ModalBuilder.CreateHeader(panel, "ENTER TEXT");

		// Single-line input
		_singleInput = InputFieldBuilder.Create(panel, "Enter text...", characterLimit: 0, height: 40f, multiLine: false);
		_singleInput.onValueChanged.AddListener(HandleValueChanged);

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
		_multiInput.onValueChanged.AddListener(HandleValueChanged);
		_liveMarkdown = _multiInput.gameObject.AddComponent<MarkdownLiveInput>();
		_liveMarkdown.IsEnabled = false;

		ModalBuilder.CreateCancelConfirmFooter(panel, CancelAndClose, ConfirmAndClose);
		_modalRoot.SetActive(false);
	}

	/// <summary>
	/// Configures mode, width, placeholder, content type, and initial value, then displays and focuses the modal.
	/// </summary>
	private void OpenInternal(
		string title,
		string initialValue,
		Action<string> onConfirm,
		string placeholder,
		bool multiLine,
		bool markdown,
		int characterLimit,
		Component owner,
		TMP_InputField.ContentType contentType,
		Action onCancel,
		Action<string> onValueChanged,
		bool selectAll
	) {
		_isMultiLine = multiLine || markdown;
		_onConfirm = onConfirm;
		_onCancel = onCancel;
		_onValueChanged = onValueChanged;
		_owner = owner;
		_hasOwner = owner != null;

		_titleLabel.text = (string.IsNullOrWhiteSpace(title) ? "ENTER TEXT" : title).ToUpperInvariant();
		ConfigureFieldMode(markdown);

		TMP_InputField activeField = ConfigureActiveField(initialValue, placeholder, characterLimit, contentType);
		ShowAndFocusField(activeField, markdown, selectAll);
	}

	private void ConfigureFieldMode(bool markdown) {
		float targetWidth = _isMultiLine ? MultiLineWidth : SingleLineWidth;
		_panelRect.sizeDelta = new Vector2(targetWidth, _panelRect.sizeDelta.y);

		_singleInput.gameObject.SetActive(!_isMultiLine);
		_multiContainer.SetActive(_isMultiLine);
		_markdownToolbar.SetActive(markdown);

		if (_liveMarkdown != null) {
			_liveMarkdown.IsEnabled = markdown;
		}
	}

	private TMP_InputField ConfigureActiveField(
		string initialValue,
		string placeholder,
		int characterLimit,
		TMP_InputField.ContentType contentType
	) {
		TMP_InputField activeField = _isMultiLine ? _multiInput : _singleInput;
		activeField.contentType = _isMultiLine ? TMP_InputField.ContentType.Standard : contentType;
		activeField.characterLimit = Mathf.Max(0, characterLimit);
		InputFieldBuilder.SetPlaceholder(activeField, placeholder ?? "Enter text...");
		activeField.SetTextWithoutNotify(initialValue ?? string.Empty);
		return activeField;
	}

	private void ShowAndFocusField(TMP_InputField activeField, bool markdown, bool selectAll) {
		_modalRoot.SetActive(true);
		_modalRoot.transform.SetAsLastSibling();
		LayoutRebuilder.ForceRebuildLayoutImmediate(_panelRect);

		if (markdown && _liveMarkdown != null) {
			_liveMarkdown.ApplyFormatting();
		}

		AcquireModalInput();
		if (selectAll && activeField.text.Length > 0) {
			activeField.ActivateInputField();
			activeField.Select();
			activeField.stringPosition = activeField.text.Length;
			activeField.selectionStringAnchorPosition = 0;
			activeField.selectionStringFocusPosition = activeField.text.Length;
		} else {
			SetCaret(activeField, activeField.text.Length);
		}
	}

	/// <summary>
	/// Forwards live input changes to the caller's optional value-changed callback.
	/// </summary>
	private void HandleValueChanged(string value) {
		_onValueChanged?.Invoke(value);
	}

	/// <summary>
	/// Wraps the current selection (or inserts delimiters at the caret) in the multi-line Markdown field.
	/// </summary>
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

	/// <summary>
	/// Prepends <paramref name="prefix"/> to the line containing the caret in the multi-line Markdown field.
	/// </summary>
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

	/// <summary>
	/// Focuses <paramref name="field"/> and places both caret and selection anchors at <paramref name="position"/>.
	/// </summary>
	private static void SetCaret(TMP_InputField field, int position) {
		field.ActivateInputField();
		field.stringPosition = position;
		field.selectionStringAnchorPosition = position;
		field.selectionStringFocusPosition = position;
	}

	/// <summary>
	/// Closes the modal and invokes any registered cancel callback.
	/// </summary>
	private void CancelAndClose() {
		Action callback = _onCancel;
		Close();
		callback?.Invoke();
	}

	/// <summary>
	/// Strips trailing zero-width spaces, closes the modal, and invokes the confirm callback.
	/// </summary>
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
