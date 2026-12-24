// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;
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
public sealed partial class ScreenInlineInput : ModalWindowBase, IPointerDownHandler, IDragHandler, IScrollHandler {
	private const float CaretBlinkInterval = 0.50f;
	private const float RepeatInitialDelay = 0.40f;
	private const float RepeatStepInterval = 0.045f;
	private const float WheelScrollSpeed = 28f;
	private const float DoubleClickThreshold = 0.35f;
	private const int MaxUndoHistory = 64;
	private const float UndoCoalesceSeconds = 0.65f;

	/// <summary>Captured text value and caret position for inline undo/redo history.</summary>
	private readonly struct UndoSnapshot {
		public readonly string Value;
		public readonly int Caret;
		public UndoSnapshot(string value, int caret) {
			Value = value;
			Caret = caret;
		}
	}

	private static int _nextInstanceId;
	private static ScreenInlineInput _activeInput;

	private readonly ScreenInlineFocusTracker _focusTracker = new();
	private readonly List<UndoSnapshot> _undoStack = new();
	private readonly List<UndoSnapshot> _redoStack = new();
	private readonly List<RectTransform> _multiSelectionRects = new();
	private string _inputStateKey;
	private RectTransform _rectTransform;

	internal RectTransform TextViewport;
	internal TextMeshProUGUI ValueLabel;
	internal Image FocusRing;
	internal RectTransform CaretRect;
	internal Image CaretImage;
	internal RectTransform SelectionRect;
	internal RectTransform ActiveLineRect;
	internal Image ActiveLineImage;
	internal Scrollbar VerticalScrollbar;
	internal GameObject ClearButtonObject;
	internal bool AutoFocusOnPointerDown = true;

	private string _value = string.Empty;
	private string _valueAtFocus = string.Empty;
	private string _placeholder = string.Empty;
	private int _caretPos;
	private int _selectionAnchor = -1;
	private int _lastReportedCaretLine = -2;
	private float _lastReportedScrollY = float.NaN;
	private float _preferredCaretX = -1f;
	private float _caretBlinkTimer;
	private float _lastClickTime = -10f;
	private float _lastUndoPushTime = -10f;
	private int _focusFrame = -1;
	private int _lastInsidePointerDownFrame = -1;
	private bool _pendingOutsideClickBlur;
	private bool _dirtySinceFocus;
	private bool _latchedHeldCursor;

	private KeyCode _heldNavKey;
	private float _nextNavRepeatTime;

	private bool HasSelection => _selectionAnchor >= 0 && _selectionAnchor != _caretPos;
	private int SelectionStart => HasSelection ? Mathf.Min(_selectionAnchor, _caretPos) : _caretPos;
	private int SelectionEnd => HasSelection ? Mathf.Max(_selectionAnchor, _caretPos) : _caretPos;

	internal bool IsMultiLineMode => IsMultiLine;
	internal bool HasSelectionInternal => HasSelection;
	internal int SelectionStartInternal => SelectionStart;
	internal int SelectionEndInternal => SelectionEnd;
	internal int CaretPosInternal => _caretPos;
	internal float ScrollOffsetXInternal { get; set; }
	internal float ScrollOffsetYInternal { get; set; }
	internal float LastMaxScrollYInternal { get; set; }
	internal bool SuppressScrollbarCallbackInternal { get; set; }
	internal List<RectTransform> MultiSelectionRectsInternal => _multiSelectionRects;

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
	public float ScrollOffsetY => ScrollOffsetYInternal;

	/// <summary>Optional callback invoked whenever the vertical scroll offset changes in multi-line mode.</summary>
	public Action<float> OnScrollChanged { get; set; }

	/// <summary>Zero-based logical line index of the caret while focused in multi-line mode, or <c>-1</c> when unfocused.</summary>
	public int CurrentLineIndex => IsModalInputAcquired && IsMultiLine ? ComputeCaretLineIndexInternal() : -1;

	/// <summary>Optional callback invoked whenever the focused caret moves to a different logical line (or <c>-1</c> on blur).</summary>
	public Action<int> OnCaretLineChanged { get; set; }

	/// <summary>
	/// Whether the mouse cursor should remain unlocked while this field is focused.
	/// Keep <c>false</c> for stationary WorldSpace screens (so camera free-look stays active and
	/// looking away auto-blurs), or <c>true</c> for handheld Tablets (latching free-cursor mode).
	/// </summary>
	public bool UnlockCursorWhenFocused { get; set; }

	internal void NotifyScrollOffsetIfChangedInternal(float offsetY) {
		if (float.IsNaN(_lastReportedScrollY) || Mathf.Abs(_lastReportedScrollY - offsetY) > 0.001f) {
			_lastReportedScrollY = offsetY;
			OnScrollChanged?.Invoke(offsetY);
		}
	}

	/// <summary>
	/// Whether pressing <c>Escape</c> reverts edits made during the current focus session when
	/// <see cref="SubmitOnBlur"/> is enabled. Defaults to <c>true</c> for short prompts; set to
	/// <c>false</c> on code editors so Escape commits cleanly.
	/// </summary>
	public bool RevertOnEscape { get; set; } = true;

	/// <summary>
	/// Whether <c>Tab</c> / <c>Shift+Tab</c> and <c>Ctrl+/</c> edit indentation and comments instead of cycling field focus.
	/// </summary>
	public bool CaptureTabKey { get; set; }

	/// <summary>
	/// Whether to render text with fixed-width monospace glyph advance (<c>&lt;mspace&gt;</c>) for aligned code columns.
	/// </summary>
	public bool UseMonospaceSpacing { get; set; }

	/// <summary>
	/// Optional callback invoked when the user presses <c>Ctrl+S</c> while this field is focused.
	/// </summary>
	public Action OnSaveShortcut { get; set; }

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
	/// Fired when focus is released without submitting (for example via Escape, right-click, or clicking outside without edits).
	/// </summary>
	public Action OnBlurred { get; set; }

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

	internal void RefreshVisuals() => ScreenInlineInputGeometry.RefreshVisuals(this);

	internal int ComputeCaretLineIndexInternal() {
		int limit = Mathf.Clamp(_caretPos, 0, _value.Length);
		int line = 0;
		for (int i = 0; i < limit; i++) {
			if (_value[i] == '\n') line++;
		}
		return line;
	}

	internal void NotifyCaretLineChangedInternal(int lineIndex) {
		if (_lastReportedCaretLine == lineIndex) return;
		_lastReportedCaretLine = lineIndex;
		OnCaretLineChanged?.Invoke(lineIndex);
	}

	private void Awake() {
		_rectTransform = GetComponent<RectTransform>();
	}

	/// <inheritdoc />
	protected override void OnDestroy() {
		ClearActiveInputIfCurrent(this);
		base.OnDestroy();
	}

	private void OnDisable() {
		if (IsModalInputAcquired) {
			Blur(submit: false, silent: true);
		}
	}

	/// <summary>Updates the editor font size and refreshes layout geometry.</summary>
	public void SetFontSize(float fontSize) {
		if (ValueLabel == null) return;
		float clamped = Mathf.Clamp(fontSize, 9f, 28f);
		if (Mathf.Abs(ValueLabel.fontSize - clamped) < 0.05f) return;
		ValueLabel.fontSize = clamped;
		RefreshVisuals();
	}

	/// <summary>Scrolls a multi-line input to a normalised position (<c>0</c> = top, <c>1</c> = bottom).</summary>
	public void SetScrollNormalized(float normalizedTopToBottom) {
		if (!IsMultiLine || SuppressScrollbarCallbackInternal) return;
		ScrollOffsetYInternal = Mathf.Clamp01(normalizedTopToBottom) * LastMaxScrollYInternal;
		ScreenInlineInputGeometry.UpdateCaretAndSelectionGeometry(this, IsModalInputAcquired, keepCaretInView: false);
	}

	/// <summary>
	/// Updates the field's text value programmatically without firing <see cref="OnValueChanged"/>
	/// unless <paramref name="notify"/> is <c>true</c>.
	/// </summary>
	public void SetValue(string value, bool notify = false) {
		string clamped = ScreenInlineTextOps.Sanitise(value, MaxLength, IsMultiLine);
		bool changed = !string.Equals(_value, clamped, StringComparison.Ordinal);
		_value = clamped;
		if (!IsFocused) {
			_valueAtFocus = _value;
			ScrollOffsetXInternal = 0f;
			ScrollOffsetYInternal = 0f;
		}
		_caretPos = Mathf.Clamp(_caretPos, 0, _value.Length);
		_selectionAnchor = -1;
		_undoStack.Clear();
		_redoStack.Clear();
		_preferredCaretX = -1f;
		if (_value.Length == 0) {
			ScrollOffsetXInternal = 0f;
			ScrollOffsetYInternal = 0f;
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
		RecordUndoSnapshot(force: true);
		_value = string.Empty;
		_caretPos = 0;
		_selectionAnchor = -1;
		ScrollOffsetXInternal = 0f;
		ScrollOffsetYInternal = 0f;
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
		Focus(selectAllOnFocus: false, refreshVisuals: false);
		_caretPos = Mathf.Clamp(pos, 0, _value.Length);
		_selectionAnchor = -1;
		_preferredCaretX = -1f;
		RefreshVisuals();
	}

	/// <summary>
	/// Acquires keyboard typing focus on this field.
	/// </summary>
	public void Focus(bool selectAllOnFocus = false) => Focus(selectAllOnFocus, refreshVisuals: true);

	private void Focus(bool selectAllOnFocus, bool refreshVisuals) {
		if (ScreenInlineInputHelpers.IsHeadless || !isActiveAndEnabled) return;

		BlurPreviousActiveInput(this);
		_focusFrame = Time.frameCount;
		_pendingOutsideClickBlur = false;
		_caretBlinkTimer = 0f;
		_heldNavKey = KeyCode.None;
		_preferredCaretX = -1f;
		_focusTracker.Capture(this, _rectTransform);

		if (!IsModalInputAcquired) {
			AcquireFocusSession(selectAllOnFocus);
		}
		SetActiveInput(this);
		if (refreshVisuals) {
			RefreshVisuals();
		}
	}

	private void AcquireFocusSession(bool selectAllOnFocus) {
		_latchedHeldCursor = !UnlockCursorWhenFocused && ScreenInlineInputHelpers.IsHostedInHeldItem(transform);
		AcquireModalInput();
		_valueAtFocus = _value;
		_dirtySinceFocus = false;
		_caretPos = _value.Length;
		_selectionAnchor = (selectAllOnFocus && !IsMultiLine && _value.Length > 0) ? 0 : -1;
		ScreenInlineInputHelpers.PlayFocusAudio(transform);
	}

	private static void BlurPreviousActiveInput(ScreenInlineInput next) {
		if (_activeInput == null || ReferenceEquals(_activeInput, next)) return;
		ScreenInlineInput previous = _activeInput;
		if (previous.IsFocused) {
			previous.Blur(submit: previous.SubmitOnBlur && previous._dirtySinceFocus, silent: true);
		}
	}

	private static void SetActiveInput(ScreenInlineInput input) => _activeInput = input;

	private static void ClearActiveInputIfCurrent(ScreenInlineInput input) {
		if (ReferenceEquals(_activeInput, input)) {
			_activeInput = null;
		}
	}

	/// <summary>
	/// Releases keyboard typing focus and optionally fires <see cref="OnSubmitted"/>.
	/// </summary>
	public void Blur(bool submit = false, bool silent = false) {
		ClearActiveInputIfCurrent(this);
		if (!IsModalInputAcquired) return;

		_selectionAnchor = -1;
		_pendingOutsideClickBlur = false;
		_heldNavKey = KeyCode.None;
		_focusTracker.Reset();
		_preferredCaretX = -1f;
		ScrollOffsetXInternal = 0f;
		if (!IsMultiLine) {
			ScrollOffsetYInternal = 0f;
		}
		ReleaseModalInput();
		_latchedHeldCursor = false;
		RefreshVisuals();

		if (!silent) {
			if (submit) {
				ScreenInlineInputHelpers.PlaySubmitAudio(transform);
			} else {
				ScreenInlineInputHelpers.PlayBlurAudio(transform);
			}
		}

		if (submit) {
			OnSubmitted?.Invoke(_value);
		} else {
			OnBlurred?.Invoke();
		}
	}

	/// <summary>
	/// Focuses the field on pointer down and positions the caret near the clicked character
	/// (or selects the word / all text on a rapid double-click).
	/// </summary>
	public void OnPointerDown(PointerEventData eventData) {
		if (!isActiveAndEnabled || !ScreenInlineInputHelpers.IsLeftButton(eventData)) {
			return;
		}
		_lastInsidePointerDownFrame = Time.frameCount;
		_pendingOutsideClickBlur = false;

		if (ShouldIgnorePointerDown(eventData)) return;

		bool wasFocused = IsFocused;
		float now = Time.unscaledTime;
		bool isDoubleClick = wasFocused && (now - _lastClickTime) <= DoubleClickThreshold;
		_lastClickTime = now;

		// Resolve the clicked character index BEFORE Focus() so a scrolled multi-line view
		// never snaps back to the previous caret position prior to hit-testing the pointer.
		int clickedIdx = (ValueLabel != null && _value.Length > 0)
			? ScreenInlineInputHelpers.GetCursorIndexAtPointer(ValueLabel, _value.Length, eventData)
			: _value.Length;

		Focus(selectAllOnFocus: !wasFocused, refreshVisuals: false);
		ApplyPointerDownCaret(clickedIdx, wasFocused, isDoubleClick);
		RefreshVisuals();
	}

	private bool ShouldIgnorePointerDown(PointerEventData eventData) {
		if (!AutoFocusOnPointerDown && !ScreenInlineInputHelpers.PreferInlineInput && !IsFocused) {
			return true;
		}
		// Ignore clicks directly on the Clear button or vertical Scrollbar so they handle events cleanly.
		return ScreenInlineInputHelpers.IsEventOverChild(eventData, ClearButtonObject)
			|| (VerticalScrollbar != null && ScreenInlineInputHelpers.IsEventOverChild(eventData, VerticalScrollbar.gameObject));
	}

	private void ApplyPointerDownCaret(int clickedIdx, bool wasFocused, bool isDoubleClick) {
		if (ValueLabel == null || _value.Length == 0) return;
		_preferredCaretX = -1f;
		if (isDoubleClick) {
			ApplyDoubleClickSelection(clickedIdx);
		} else if (wasFocused || IsMultiLine) {
			bool shift = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
			if (shift) {
				if (_selectionAnchor < 0) _selectionAnchor = _caretPos;
			} else {
				_selectionAnchor = clickedIdx;
			}
			_caretPos = clickedIdx;
		}
		_caretBlinkTimer = 0f;
	}

	private void ApplyDoubleClickSelection(int clickedIdx) {
		if (IsMultiLine) {
			_selectionAnchor = ScreenInlineTextOps.FindPrevWordBoundary(_value, clickedIdx);
			_caretPos = ScreenInlineTextOps.FindNextWordBoundary(_value, clickedIdx);
		} else {
			_selectionAnchor = 0;
			_caretPos = _value.Length;
		}
	}

	/// <summary>Extends range selection while dragging the pointer across text.</summary>
	public void OnDrag(PointerEventData eventData) {
		if (!CanHandleDrag(eventData)) return;

		int idx = ScreenInlineInputHelpers.GetCursorIndexAtPointer(ValueLabel, _value.Length, eventData);
		if (_selectionAnchor < 0) {
			_selectionAnchor = _caretPos;
		}
		if (idx != _caretPos) {
			_caretPos = idx;
			_preferredCaretX = -1f;
			_caretBlinkTimer = 0f;
			RefreshVisuals();
		}
	}

	private bool CanHandleDrag(PointerEventData eventData) {
		if (!isActiveAndEnabled || !IsFocused || !ScreenInlineInputHelpers.IsLeftButton(eventData)) {
			return false;
		}
		if (VerticalScrollbar != null && ScreenInlineInputHelpers.IsEventOverChild(eventData, VerticalScrollbar.gameObject)) {
			return false;
		}
		return ValueLabel != null && _value.Length > 0;
	}

	/// <summary>Scrolls multi-line text with the mouse wheel while unfocused (focused scroll is polled in <see cref="Update"/>).</summary>
	public void OnScroll(PointerEventData eventData) {
		if (!isActiveAndEnabled || !IsMultiLine || IsFocused || eventData == null) return;
		if (Mathf.Abs(eventData.scrollDelta.y) < 0.01f) return;
		ScreenInlineInputGeometry.ScrollMultiLineBy(this, -eventData.scrollDelta.y * WheelScrollSpeed);
	}

	/// <inheritdoc />
	protected override void OnEscapePressed() {
		if (RevertOnEscape && SubmitOnBlur && _dirtySinceFocus) {
			_value = _valueAtFocus;
			_caretPos = _value.Length;
			_selectionAnchor = -1;
			_dirtySinceFocus = false;
			ScrollOffsetXInternal = 0f;
			if (!IsMultiLine) {
				ScrollOffsetYInternal = 0f;
			}
			Blur(submit: false);
			return;
		}
		Blur(submit: SubmitOnBlur && _dirtySinceFocus);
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

		if (ShouldBlurImmediately()) {
			Blur(submit: false);
			return;
		}
		if (!UnlockCursor && CheckStationaryFocusBlur()) {
			return;
		}
		if (!IsTopModal) return;

		PollOutsideClickAndScroll();
		ProcessKeyboardInput();
		UpdateCaretBlink();
	}

	private void PollOutsideClickAndScroll() {
		if (Input.GetMouseButtonDown(0) && _lastInsidePointerDownFrame != Time.frameCount && _focusFrame != Time.frameCount) {
			_pendingOutsideClickBlur = true;
		}
		if (IsMultiLine && Mathf.Abs(Input.mouseScrollDelta.y) > 0.01f) {
			ScreenInlineInputGeometry.ScrollMultiLineBy(this, -Input.mouseScrollDelta.y * WheelScrollSpeed);
		}
	}

	private bool ShouldBlurImmediately() =>
		ScreenInlineInputHelpers.IsGamePaused
		|| (_latchedHeldCursor && !ScreenInlineInputHelpers.IsHostedInHeldItem(transform))
		|| (FocusValidator != null && !FocusValidator())
		|| Input.GetMouseButtonDown(1);

	private bool CheckStationaryFocusBlur() {
		_focusTracker.UpdateMovementKeyHold(_value, _caretPos, _dirtySinceFocus);
		if (!_focusTracker.HasLookedAwayOrLeftRange(_rectTransform, _focusFrame, MaxFocusDistance, IsMultiLine)) {
			return false;
		}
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
		return true;
	}

	private void UpdateCaretBlink() {
		_caretBlinkTimer += Time.unscaledDeltaTime;
		if (CaretImage == null) return;
		bool showCaret = !HasSelection && (Mathf.FloorToInt(_caretBlinkTimer / CaretBlinkInterval) % 2 == 0);
		if (CaretImage.enabled != showCaret) {
			CaretImage.enabled = showCaret;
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
