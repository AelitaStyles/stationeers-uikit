// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Stationeers.UiKit;

/// <summary>
/// Reusable UIKit confirmation and choice modal supporting 1–3 buttons, nested dialogue stacks,
/// optional Escape dismissal, and caller-defined lifecycle hooks.
/// </summary>
public sealed class ConfirmModal : ModalWindowBase {
	/// <summary>
	/// Payload describing a queued confirmation or choice dialogue.
	/// </summary>
	public struct Request {
		/// <summary>Modal header title (defaults to <c>"CONFIRM"</c> when blank).</summary>
		public string Title;

		/// <summary>Body message displayed above the action buttons.</summary>
		public string Message;

		/// <summary>Label for the first button.</summary>
		public string Button1Text;

		/// <summary>Callback invoked when the first button is clicked.</summary>
		public Action Button1Action;

		/// <summary>Visual style for the first button.</summary>
		public ButtonStyle Button1Style;

		/// <summary>Label for the optional second button.</summary>
		public string Button2Text;

		/// <summary>Callback invoked when the second button is clicked.</summary>
		public Action Button2Action;

		/// <summary>Visual style for the optional second button.</summary>
		public ButtonStyle Button2Style;

		/// <summary>Label for the optional third button.</summary>
		public string Button3Text;

		/// <summary>Callback invoked when the third button is clicked.</summary>
		public Action Button3Action;

		/// <summary>Visual style for the optional third button.</summary>
		public ButtonStyle Button3Style;

		/// <summary>Whether pressing Escape dismisses this dialogue.</summary>
		public bool CloseOnEscape;

		/// <summary>Optional callback invoked when this dialogue is dismissed via Escape.</summary>
		public Action OnEscape;

		/// <summary>Optional icon texture displayed to the left of the header title.</summary>
		public Texture HeaderIcon;

		/// <summary>Tint colour for <see cref="HeaderIcon"/> (defaults to <see cref="Color.white"/> when alpha is 0).</summary>
		public Color HeaderIconColor;

		/// <summary>Optional caller-defined tag exposed via <see cref="TopTag"/> and <see cref="DispatchingTag"/>.</summary>
		public string Tag;

		/// <summary>Optional callback invoked whenever this request becomes the active top dialogue.</summary>
		public Action OnShown;

		/// <summary>Optional callback invoked when this request is popped, dismissed, or cleared.</summary>
		public Action OnClosed;
	}

	private static ConfirmModal _instance;

	private readonly Stack<Request> _stack = new();
	private GameObject _modalRoot;
	private RectTransform _panelRect;
	private RawImage _headerIcon;
	private TextMeshProUGUI _titleLabel;
	private TextMeshProUGUI _messageLabel;
	private Transform _buttonRow;
	private bool _canCloseOnEscape = true;
	private bool _dispatchingCallback;
	private string _dispatchingTag;
	private int _pushVersion;

	/// <inheritdoc />
	protected override string InputStateKey => "StationeersUiKit_ConfirmModal";

	/// <inheritdoc />
	protected override bool CanCloseOnEscape => _canCloseOnEscape;

	/// <summary>
	/// <c>true</c> while at least one confirmation dialogue is active.
	/// </summary>
	public static bool IsOpen => _instance != null && _instance._stack.Count > 0;

	/// <summary>
	/// <see cref="Request.Tag"/> of the topmost active dialogue, or <c>null</c> when closed.
	/// </summary>
	public static string TopTag => _instance != null && _instance._stack.Count > 0 ? _instance._stack.Peek().Tag : null;

	/// <summary>
	/// <c>true</c> while a button callback is currently executing.
	/// </summary>
	public static bool IsDispatchingCallback => _instance != null && _instance._dispatchingCallback;

	/// <summary>
	/// <see cref="Request.Tag"/> of the dialogue whose button callback is currently executing, or <c>null</c>.
	/// </summary>
	public static string DispatchingTag => _instance != null && _instance._dispatchingCallback ? _instance._dispatchingTag : null;

	/// <summary>
	/// Pushes a confirmation request onto the modal stack and displays it.
	/// </summary>
	public static void Push(Request request) {
		if (UiPrimitives.IsHeadless) return;
		EnsureInstance();
		_instance._pushVersion++;
		_instance._stack.Push(request);
		_instance.ShowTop();
	}

	/// <summary>
	/// Pops the current dialogue, showing the next stacked request or closing the modal if empty.
	/// </summary>
	public static void PopCurrent() {
		if (_instance == null || _instance._stack.Count == 0) return;
		_instance.PopCurrentInternal(refreshUi: true);
	}

	/// <summary>
	/// Closes all stacked dialogues and invokes each request's <see cref="Request.OnClosed"/> hook.
	/// </summary>
	public static void CloseAll() {
		if (_instance == null) return;
		_instance.ClearStack();
		_instance.HideInternal();
	}

	/// <summary>
	/// Closes any active dialogues and destroys the persistent modal host on plugin unload.
	/// </summary>
	public static void Shutdown() {
		if (_instance == null) return;
		CloseAll();
		Destroy(_instance.gameObject);
		_instance = null;
	}

	/// <inheritdoc />
	protected override void OnEscapePressed() {
		if (!_canCloseOnEscape || _stack.Count == 0) return;
		PopAndDispatch(_stack.Peek().OnEscape);
	}

	/// <inheritdoc />
	protected override void OnSceneUnloaded() => CloseAll();

	/// <inheritdoc />
	protected override void OnDestroy() {
		ClearStack();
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
	/// Lazily creates the persistent confirmation modal host and rebuilds its UI if destroyed.
	/// </summary>
	private static void EnsureInstance() {
		if (_instance != null) {
			if (_instance._modalRoot == null) {
				_instance.BuildUi();
			}
			return;
		}

		GameObject host = new("StationeersUiKit_ConfirmModalHost");
		DontDestroyOnLoad(host);
		_instance = host.AddComponent<ConfirmModal>();
		_instance.BuildUi();
	}

	/// <summary>
	/// Constructs the modal panel, header, message label, and button row.
	/// </summary>
	private void BuildUi() {
		var (root, content) = ModalBuilder.Create("StationeersUiKit_ConfirmModal", 520f, 220f, autoFitHeight: true);
		_modalRoot = root;
		_panelRect = content;

		VerticalLayoutGroup panelLayout = content.GetComponent<VerticalLayoutGroup>();
		if (panelLayout != null) {
			panelLayout.spacing = 14f;
			panelLayout.padding = new RectOffset(24, 24, 20, 20);
		}

		GameObject headerRow = ModalBuilder.CreateRow(content, "Header", 30f, 10f);
		GameObject iconGo = UiPrimitives.CreateChild(headerRow.transform, "HeaderIcon", typeof(RectTransform), typeof(RawImage), typeof(LayoutElement));
		UiPrimitives.SetFixedSize(iconGo.GetComponent<LayoutElement>(), 24f, 24f);
		_headerIcon = iconGo.GetComponent<RawImage>();
		_headerIcon.raycastTarget = false;
		iconGo.SetActive(false);

		_titleLabel = UiPrimitives.CreateLabel(headerRow.transform, "CONFIRM", 20f, UiTheme.TextPrimary, FontStyles.Bold);
		UiPrimitives.SetFixedHeight(_titleLabel.gameObject.AddComponent<LayoutElement>(), 30f, flexibleWidth: 1f);
		_titleLabel.characterSpacing = 2f;
		_titleLabel.alignment = TextAlignmentOptions.MidlineLeft;

		_messageLabel = UiPrimitives.CreateLabel(content, string.Empty, 15f, UiTheme.TextPrimary);
		_messageLabel.alignment = TextAlignmentOptions.TopLeft;
		_messageLabel.enableWordWrapping = true;
		_messageLabel.overflowMode = TextOverflowModes.Overflow;
		_messageLabel.lineSpacing = 26f;
		_messageLabel.raycastTarget = false;
		LayoutElement msgLe = _messageLabel.gameObject.AddComponent<LayoutElement>();
		msgLe.flexibleWidth = 1f;
		msgLe.minHeight = 40f;

		GameObject spacer = UiPrimitives.CreateChild(content, "ButtonSpacer", typeof(RectTransform), typeof(LayoutElement));
		UiPrimitives.SetFixedHeight(spacer.GetComponent<LayoutElement>(), 4f, flexibleWidth: 1f);

		GameObject btnRowObj = ModalBuilder.CreateRow(content, "Buttons", 36f, 10f);
		_buttonRow = btnRowObj.transform;

		_modalRoot.SetActive(false);
	}

	/// <summary>
	/// Populates and displays the request currently at the top of the stack.
	/// </summary>
	private void ShowTop() {
		if (_stack.Count == 0) {
			HideInternal();
			return;
		}

		Request req = _stack.Peek();
		_canCloseOnEscape = req.CloseOnEscape;
		req.OnShown?.Invoke();

		if (_headerIcon != null) {
			bool hasIcon = req.HeaderIcon != null;
			_headerIcon.gameObject.SetActive(hasIcon);
			if (hasIcon) {
				_headerIcon.texture = req.HeaderIcon;
				_headerIcon.color = req.HeaderIconColor.a > 0f ? req.HeaderIconColor : Color.white;
			}
		}

		_titleLabel.text = string.IsNullOrWhiteSpace(req.Title) ? "CONFIRM" : req.Title.ToUpperInvariant();
		_messageLabel.text = req.Message ?? string.Empty;

		UiPrimitives.ClearChildren(_buttonRow);

		bool addedAny = false;
		if (!string.IsNullOrEmpty(req.Button1Text)) {
			AddActionButton(req.Button1Text, req.Button1Action, req.Button1Style);
			addedAny = true;
		}
		if (!string.IsNullOrEmpty(req.Button2Text)) {
			AddActionButton(req.Button2Text, req.Button2Action, req.Button2Style);
			addedAny = true;
		}
		if (!string.IsNullOrEmpty(req.Button3Text)) {
			AddActionButton(req.Button3Text, req.Button3Action, req.Button3Style);
			addedAny = true;
		}
		if (!addedAny) {
			AddActionButton("OK", null, ButtonStyle.Default);
		}

		_modalRoot.SetActive(true);
		_modalRoot.transform.SetAsLastSibling();
		LayoutRebuilder.ForceRebuildLayoutImmediate(_panelRect);
		AcquireModalInput();
	}

	/// <summary>
	/// Adds a button that pops the current dialogue, runs <paramref name="action"/>, and reveals any remaining stacked dialogue.
	/// </summary>
	private void AddActionButton(string label, Action action, ButtonStyle style) {
		ButtonBuilder.Create(_buttonRow, label, () => PopAndDispatch(action), height: 36f, style: style);
	}

	/// <summary>
	/// Pops the top dialogue, invokes <paramref name="action"/> with re-entrancy guards active,
	/// and refreshes or closes the modal unless the callback pushed a new request.
	/// </summary>
	private void PopAndDispatch(Action action) {
		int versionBefore = _pushVersion;
		Request popped = PopCurrentInternal(refreshUi: false);

		_dispatchingCallback = true;
		_dispatchingTag = popped.Tag;
		try {
			action?.Invoke();
		} finally {
			_dispatchingCallback = false;
			_dispatchingTag = null;
		}

		if (_pushVersion != versionBefore) {
			return;
		}
		if (_stack.Count > 0) {
			ShowTop();
		} else {
			HideInternal();
		}
	}

	/// <summary>
	/// Pops the top request, invokes its <see cref="Request.OnClosed"/> hook, and optionally refreshes the UI.
	/// </summary>
	private Request PopCurrentInternal(bool refreshUi) {
		if (_stack.Count == 0) return default;
		Request popped = _stack.Pop();
		popped.OnClosed?.Invoke();

		if (refreshUi) {
			if (_stack.Count > 0) {
				ShowTop();
			} else {
				HideInternal();
			}
		}
		return popped;
	}

	/// <summary>
	/// Empties the request stack and invokes each queued request's <see cref="Request.OnClosed"/> hook.
	/// </summary>
	private void ClearStack() {
		while (_stack.Count > 0) {
			Request popped = _stack.Pop();
			popped.OnClosed?.Invoke();
		}
	}

	/// <summary>
	/// Hides the modal panel and releases modal input focus.
	/// </summary>
	private void HideInternal() {
		if (_modalRoot != null) {
			_modalRoot.SetActive(false);
		}
		ReleaseModalInput();
	}
}
