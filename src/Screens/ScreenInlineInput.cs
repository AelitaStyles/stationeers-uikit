// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using Assets.Scripts;
using Assets.Scripts.Objects;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Stationeers.UiKit;

/// <summary>
/// Diegetic WorldSpace text input (single-line or multi-line, with optional in-place Markdown)
/// that captures keyboard typing directly on in-world Console, Computer, Laptop, or Tablet screens
/// without opening a HUD modal window. Automatically drops focus when the player looks away
/// (on stationary screens), steps out of range, right-clicks, clicks outside, or presses Escape
/// (or Enter in single-line / Ctrl+Enter in multi-line mode).
/// </summary>
[DefaultExecutionOrder(10500)]
public sealed partial class ScreenInlineInput : ModalWindowBase, IPointerDownHandler {
	private const float CaretBlinkInterval = 0.50f;
	private const float RepeatInitialDelay = 0.40f;
	private const float RepeatStepInterval = 0.045f;
	private const float WheelScrollSpeed = 28f;
	private const float DoubleClickThreshold = 0.35f;

	private static int _nextInstanceId;
	private static ScreenInlineInput _activeInput;

	private readonly ScreenInlineFocusTracker _focusTracker = new();
	private string _inputStateKey;
	private RectTransform _rectTransform;

	internal RectTransform TextViewport;
	internal TextMeshProUGUI ValueLabel;
	internal Image FocusRing;
	internal RectTransform CaretRect;
	internal Image CaretImage;
	internal RectTransform SelectionRect;
	internal GameObject ClearButtonObject;
	internal bool AutoFocusOnPointerDown = true;

	private string _value = string.Empty;
	private string _valueAtFocus = string.Empty;
	private string _placeholder = string.Empty;
	private int _caretPos;
	private bool _selectAll;
	private float _scrollOffsetX;
	private float _scrollOffsetY;
	private float _preferredCaretX = -1f;
	private float _caretBlinkTimer;
	private float _lastClickTime = -10f;
	private int _focusFrame = -1;
	private int _lastInsidePointerDownFrame = -1;
	private bool _pendingOutsideClickBlur;
	private bool _dirtySinceFocus;
	private bool _latchedHeldCursor;

	private KeyCode _heldNavKey;
	private float _nextNavRepeatTime;

	/// <summary>
	/// Whether this field accepts multiple wrapped lines (Enter inserts newlines; Ctrl+Enter submits).
	/// </summary>
	public bool MultiLine { get; set; }

	/// <summary>
	/// Whether live in-place Markdown formatting (<see cref="UiTextFormatter.FormatMarkdownInPlace"/>)
	/// is rendered while editing. Implies <see cref="MultiLine"/>.
	/// </summary>
	public bool Markdown { get; set; }

	/// <summary>
	/// Optional rich-text syntax highlighter invoked in multi-line mode when <see cref="Markdown"/> is <c>false</c>.
	/// Must preserve 1:1 visible character count (only wrapping tokens in TMP <c>&lt;color&gt;</c> tags) so caret
	/// positioning remains exact.
	/// </summary>
	public Func<string, string> SyntaxHighlighter { get; set; }

	/// <summary>Current vertical scroll offset in UI units (for syncing an external line-number gutter).</summary>
	public float ScrollOffsetY => _scrollOffsetY;

	/// <summary>Optional callback invoked whenever the vertical scroll offset changes in multi-line mode.</summary>
	public Action<float> OnScrollChanged { get; set; }

	/// <summary>
	/// Whether the mouse cursor should remain unlocked while this field is focused.
	/// Keep <c>false</c> for stationary WorldSpace screens (so camera free-look stays active and
	/// looking away auto-blurs), or <c>true</c> for handheld Tablets (latching free-cursor mode).
	/// </summary>
	public bool UnlockCursorWhenFocused { get; set; }

	/// <summary>
	/// Whether auto-blurring (looking away or clicking outside) also fires <see cref="OnSubmitted"/>
	/// when the text was modified during this focus session. Defaults to <c>false</c>.
	/// </summary>
	public bool SubmitOnBlur { get; set; }

	/// <summary>
	/// Maximum world distance in metres before stationary-screen focus automatically drops.
	/// </summary>
	public float MaxFocusDistance { get; set; } = 3.0f;

	/// <summary>
	/// Maximum character count accepted by this field.
	/// </summary>
	public int MaxLength { get; set; } = 120;

	/// <summary>
	/// Optional predicate evaluated each frame while focused; returning <c>false</c> blurs immediately.
	/// </summary>
	public Func<bool> FocusValidator { get; set; }

	/// <summary>
	/// Fired whenever the user edits or clears the text interactively.
	/// </summary>
	public Action<string> OnValueChanged { get; set; }

	/// <summary>
	/// Fired when the user submits (Enter in single-line, Ctrl+Enter in multi-line, or blur when <see cref="SubmitOnBlur"/> is <c>true</c>).
	/// </summary>
	public Action<string> OnSubmitted { get; set; }

	/// <summary>
	/// <c>true</c> while this field actively holds keyboard typing focus.
	/// </summary>
	public bool IsFocused => IsModalInputAcquired;

	/// <summary>
	/// Current raw text value stored in this field.
	/// </summary>
	public string Value => _value;

	/// <summary>
	/// Placeholder caption shown when <see cref="Value"/> is empty and unfocused.
	/// </summary>
	public string Placeholder {
		get => _placeholder;
		set {
			_placeholder = value ?? string.Empty;
			RefreshVisuals();
		}
	}

	/// <summary>
	/// Returns <c>true</c> if any <see cref="ScreenInlineInput"/> descended from <paramref name="root"/> currently holds focus.
	/// </summary>
	public static bool IsAnyFocusedUnder(Transform root) {
		return root != null
			&& _activeInput != null
			&& _activeInput.IsFocused
			&& _activeInput.transform != null
			&& _activeInput.transform.IsChildOf(root);
	}

	/// <inheritdoc />
	public override bool UnlockCursor => UnlockCursorWhenFocused || _latchedHeldCursor;

	/// <inheritdoc />
	protected override string InputStateKey =>
		_inputStateKey ??= $"StationeersUiKit.InlineInput.{++_nextInstanceId}";

	private bool IsMultiLine => MultiLine || Markdown;

	private void Awake() {
		_rectTransform = GetComponent<RectTransform>();
	}

	/// <inheritdoc />
	protected override void OnDestroy() {
		if (ReferenceEquals(_activeInput, this)) {
			_activeInput = null;
		}
		base.OnDestroy();
	}

	private void OnDisable() {
		if (IsModalInputAcquired) {
			Blur(submit: false, silent: true);
		}
	}

	/// <summary>
	/// Updates the field's text value programmatically without firing <see cref="OnValueChanged"/>
	/// unless <paramref name="notify"/> is <c>true</c>.
	/// </summary>
	public void SetValue(string value, bool notify = false) {
		string clamped = ScreenInlineTextOps.Sanitise(value, MaxLength, IsMultiLine);
		bool changed = !string.Equals(_value, clamped, StringComparison.Ordinal);
		_value = clamped;
		_caretPos = Mathf.Clamp(_caretPos, 0, _value.Length);
		_selectAll = false;
		_preferredCaretX = -1f;
		if (_value.Length == 0) {
			_scrollOffsetX = 0f;
			_scrollOffsetY = 0f;
		}
		RefreshVisuals();
		if (notify && changed) {
			_dirtySinceFocus = true;
			OnValueChanged?.Invoke(_value);
		}
	}

	/// <summary>
	/// Clears the field interactively and notifies listeners.
	/// </summary>
	public void ClearInteractive() {
		if (_value.Length == 0) return;
		_value = string.Empty;
		_caretPos = 0;
		_selectAll = false;
		_scrollOffsetX = 0f;
		_scrollOffsetY = 0f;
		_preferredCaretX = -1f;
		_caretBlinkTimer = 0f;
		_dirtySinceFocus = true;
		RefreshVisuals();
		OnValueChanged?.Invoke(_value);
		if (!IsFocused) {
			OnSubmitted?.Invoke(_value);
		}
	}

	/// <summary>
	/// Moves the caret to the start of the given 1-based line number, focuses the field, and scrolls it into view.
	/// </summary>
	public void JumpToLine(int oneBasedLine) {
		int targetLine = Mathf.Max(1, oneBasedLine);
		int currentLine = 1;
		int pos = 0;
		for (int i = 0; i < _value.Length && currentLine < targetLine; i++) {
			if (_value[i] == '\n') {
				currentLine++;
				pos = i + 1;
			}
		}
		_caretPos = Mathf.Clamp(pos, 0, _value.Length);
		_selectAll = false;
		_preferredCaretX = -1f;
		Focus(selectAllOnFocus: false);
		RefreshVisuals();
	}

	/// <summary>
	/// Acquires keyboard typing focus on this field.
	/// </summary>
	public void Focus(bool selectAllOnFocus = false) {
		if (UiPrimitives.IsHeadless || !isActiveAndEnabled) return;

		// Blur any previously focused inline field so focus rings and modal stack entries never pile up.
		if (_activeInput != null && !ReferenceEquals(_activeInput, this)) {
			ScreenInlineInput previous = _activeInput;
			if (previous.IsFocused) {
				previous.Blur(submit: previous.SubmitOnBlur && previous._dirtySinceFocus, silent: true);
			}
		}

		_focusFrame = Time.frameCount;
		_pendingOutsideClickBlur = false;
		_caretBlinkTimer = 0f;
		_heldNavKey = KeyCode.None;
		_preferredCaretX = -1f;
		_focusTracker.Capture(this, _rectTransform);

		if (!IsModalInputAcquired) {
			_latchedHeldCursor = !UnlockCursorWhenFocused && IsHostedInHeldItem();
			AcquireModalInput();
			_valueAtFocus = _value;
			_dirtySinceFocus = false;
			_caretPos = _value.Length;
			_selectAll = selectAllOnFocus && !IsMultiLine && _value.Length > 0;
			ScreenAudio.PlayFocus(transform);
		}
		_activeInput = this;
		RefreshVisuals();
	}

	/// <summary>
	/// Releases keyboard typing focus and optionally fires <see cref="OnSubmitted"/>.
	/// </summary>
	public void Blur(bool submit = false, bool silent = false) {
		if (ReferenceEquals(_activeInput, this)) {
			_activeInput = null;
		}
		if (!IsModalInputAcquired) return;

		_selectAll = false;
		_pendingOutsideClickBlur = false;
		_heldNavKey = KeyCode.None;
		_focusTracker.Reset();
		_preferredCaretX = -1f;
		_scrollOffsetX = 0f;
		if (!IsMultiLine) {
			_scrollOffsetY = 0f;
		}
		ReleaseModalInput();
		_latchedHeldCursor = false;
		RefreshVisuals();

		if (!silent) {
			if (submit) {
				ScreenAudio.PlaySubmit(transform);
			} else {
				ScreenAudio.PlayBlur(transform);
			}
		}

		if (submit) {
			OnSubmitted?.Invoke(_value);
		}
	}

	/// <summary>
	/// Focuses the field on pointer down and positions the caret near the clicked character
	/// (or selects all text on a rapid double-click).
	/// </summary>
	public void OnPointerDown(PointerEventData eventData) {
		if (!isActiveAndEnabled || eventData == null || eventData.button != PointerEventData.InputButton.Left) {
			return;
		}
		_lastInsidePointerDownFrame = Time.frameCount;
		_pendingOutsideClickBlur = false;

		if (!AutoFocusOnPointerDown && !ScreenInputBuilder.PreferInlineInput && !IsFocused) {
			return;
		}

		// Ignore clicks directly on the Clear button child so ClearInteractive handles them cleanly.
		if (ClearButtonObject != null
			&& eventData.pointerEnter != null
			&& (eventData.pointerEnter == ClearButtonObject || eventData.pointerEnter.transform.IsChildOf(ClearButtonObject.transform))) {
			return;
		}

		bool wasFocused = IsFocused;
		float now = Time.unscaledTime;
		bool isDoubleClick = wasFocused && (now - _lastClickTime) <= DoubleClickThreshold;
		_lastClickTime = now;

		Focus(selectAllOnFocus: !wasFocused);

		if (wasFocused && ValueLabel != null && _value.Length > 0) {
			_preferredCaretX = -1f;
			if (isDoubleClick) {
				_selectAll = true;
				_caretPos = _value.Length;
			} else {
				_selectAll = false;
				Camera cam = eventData.pressEventCamera != null ? eventData.pressEventCamera : Camera.main;
				int idx = TMP_TextUtilities.GetCursorIndexFromPosition(ValueLabel, eventData.position, cam);
				if (idx >= 0) {
					_caretPos = Mathf.Clamp(idx, 0, _value.Length);
				} else {
					_caretPos = _value.Length;
				}
			}
			_caretBlinkTimer = 0f;
			RefreshVisuals();
		}
	}

	/// <inheritdoc />
	protected override void OnEscapePressed() {
		if (SubmitOnBlur && _dirtySinceFocus) {
			_value = _valueAtFocus;
			_caretPos = _value.Length;
			_dirtySinceFocus = false;
			_scrollOffsetX = 0f;
			if (!IsMultiLine) {
				_scrollOffsetY = 0f;
			}
		}
		Blur(submit: false);
	}

	/// <inheritdoc />
	protected override void OnSubmitPressed() {
		// In multi-line mode plain Enter inserts a newline; Ctrl+Enter commits in TryHandleCtrlShortcut.
		if (IsMultiLine) return;
		Blur(submit: true);
	}

	/// <inheritdoc />
	protected override void Update() {
		base.Update();
		if (!IsModalInputAcquired) return;

		if (WorldManager.IsGamePaused
			|| (_latchedHeldCursor && !IsHostedInHeldItem())
			|| (FocusValidator != null && !FocusValidator())
			|| Input.GetMouseButtonDown(1)) {
			Blur(submit: false);
			return;
		}

		if (!UnlockCursor) {
			_focusTracker.UpdateMovementKeyHold(_value, _caretPos, _dirtySinceFocus);
			if (_focusTracker.HasLookedAwayOrLeftRange(_rectTransform, _focusFrame, MaxFocusDistance, IsMultiLine)) {
				if (_focusTracker.TryConsumeMovementRollback(out string prevValue, out int prevCaret, out bool prevDirty)) {
					bool changed = !string.Equals(_value, prevValue, StringComparison.Ordinal);
					_value = prevValue;
					_caretPos = Mathf.Clamp(prevCaret, 0, _value.Length);
					_dirtySinceFocus = prevDirty;
					if (changed && !SubmitOnBlur) {
						OnValueChanged?.Invoke(_value);
					}
				}
				Blur(submit: SubmitOnBlur && _dirtySinceFocus);
				return;
			}
		}

		if (!IsTopModal) return;

		if (Input.GetMouseButtonDown(0) && _lastInsidePointerDownFrame != Time.frameCount && _focusFrame != Time.frameCount) {
			_pendingOutsideClickBlur = true;
		}

		if (IsMultiLine && Mathf.Abs(Input.mouseScrollDelta.y) > 0.01f) {
			ScrollMultiLineBy(-Input.mouseScrollDelta.y * WheelScrollSpeed);
		}

		ProcessKeyboardInput();

		_caretBlinkTimer += Time.unscaledDeltaTime;
		if (CaretImage != null) {
			bool showCaret = !_selectAll && (Mathf.FloorToInt(_caretBlinkTimer / CaretBlinkInterval) % 2 == 0);
			if (CaretImage.enabled != showCaret) {
				CaretImage.enabled = showCaret;
			}
		}
	}

	/// <inheritdoc />
	protected override void LateUpdate() {
		base.LateUpdate();
		if (!IsModalInputAcquired) return;

		// Blur on mouse-up only when the press began outside this field, so any clicked button
		// (e.g. a live search result) receives its EventSystem OnPointerClick before focus drops.
		if (_pendingOutsideClickBlur && Input.GetMouseButtonUp(0)) {
			_pendingOutsideClickBlur = false;
			Blur(submit: SubmitOnBlur && _dirtySinceFocus);
		}
	}
}
