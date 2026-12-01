// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using Assets.Scripts;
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
public sealed class ScreenInlineInput : ModalWindowBase, IPointerDownHandler {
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

	/// <inheritdoc />
	public override bool UnlockCursor => UnlockCursorWhenFocused;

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
			|| (FocusValidator != null && !FocusValidator())
			|| Input.GetMouseButtonDown(1)) {
			Blur(submit: false);
			return;
		}

		if (!UnlockCursorWhenFocused) {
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

	/// <summary>
	/// Processes keyboard shortcuts, caret navigation, deletion, and typed characters for the current frame.
	/// </summary>
	private void ProcessKeyboardInput() {
		bool ctrl = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
		bool ctrlShortcut = ctrl && !Input.GetKey(KeyCode.RightAlt);

		if (ctrlShortcut && TryHandleCtrlShortcut()) {
			return;
		}

		if (!ctrlShortcut && Input.GetKeyDown(KeyCode.Tab)) {
			bool reverse = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
			if (TryFocusAdjacentField(reverse)) {
				return;
			}
		}

		if (Input.GetKeyDown(KeyCode.Home)) {
			_selectAll = false;
			_preferredCaretX = -1f;
			_caretPos = (IsMultiLine && !ctrlShortcut) ? ScreenInlineTextOps.FindLineStart(_value, _caretPos) : 0;
			ResetCaretBlinkAndRefresh();
		} else if (Input.GetKeyDown(KeyCode.End)) {
			_selectAll = false;
			_preferredCaretX = -1f;
			_caretPos = (IsMultiLine && !ctrlShortcut) ? ScreenInlineTextOps.FindLineEnd(_value, _caretPos) : _value.Length;
			ResetCaretBlinkAndRefresh();
		}

		HandleRepeatableNavKey(KeyCode.LeftArrow, () => MoveCaretHorizontal(-1, ctrlShortcut));
		HandleRepeatableNavKey(KeyCode.RightArrow, () => MoveCaretHorizontal(1, ctrlShortcut));
		if (IsMultiLine) {
			HandleRepeatableNavKey(KeyCode.UpArrow, () => MoveCaretVertical(-1));
			HandleRepeatableNavKey(KeyCode.DownArrow, () => MoveCaretVertical(1));
		}
		HandleRepeatableNavKey(KeyCode.Delete, () => {
			if (ctrlShortcut) {
				DeleteNextWord();
			} else {
				DeleteForwardChar();
			}
		});

		if (IsMultiLine && !ctrlShortcut && (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))) {
			if (InsertChar('\n')) {
				NotifyTextMutated();
			}
		}

		string typed = Input.inputString;
		if (string.IsNullOrEmpty(typed)) return;

		bool mutated = false;
		for (int i = 0; i < typed.Length; i++) {
			char ch = typed[i];
			if (ch == '\b') {
				if (!ctrlShortcut) {
					mutated |= DeleteBackwardChar();
				}
			} else if (ch == '\r' || ch == '\n' || ch == '\t' || ch == '\x1b' || ch == '\x7f' || ch < ' ') {
				continue;
			} else if (!ctrlShortcut) {
				mutated |= InsertChar(ch);
			}
		}

		if (mutated) {
			NotifyTextMutated();
		}
	}

	/// <summary>
	/// Handles Ctrl+Enter, Ctrl+A/C/X/V, and Ctrl+Backspace shortcuts; returns <c>true</c> if one fired.
	/// </summary>
	private bool TryHandleCtrlShortcut() {
		if (IsMultiLine && (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))) {
			Blur(submit: true);
			return true;
		}
		if (Input.GetKeyDown(KeyCode.A)) {
			_selectAll = _value.Length > 0;
			_caretPos = _value.Length;
			_preferredCaretX = -1f;
			RefreshVisuals();
			return true;
		}
		if (Input.GetKeyDown(KeyCode.C)) {
			if (_value.Length > 0) {
				GUIUtility.systemCopyBuffer = _value;
			}
			return true;
		}
		if (Input.GetKeyDown(KeyCode.X)) {
			if (_value.Length > 0) {
				GUIUtility.systemCopyBuffer = _value;
				SetValue(string.Empty, notify: true);
			}
			return true;
		}
		if (Input.GetKeyDown(KeyCode.V)) {
			string clip = ScreenInlineTextOps.Sanitise(GUIUtility.systemCopyBuffer, MaxLength, IsMultiLine);
			if (clip.Length > 0) {
				InsertText(clip);
			}
			return true;
		}
		if (Input.GetKeyDown(KeyCode.Backspace)) {
			DeletePreviousWord();
			return true;
		}
		if (Input.GetKeyDown(KeyCode.Z)) {
			if (!string.Equals(_value, _valueAtFocus, StringComparison.Ordinal)) {
				_value = _valueAtFocus;
				_caretPos = _value.Length;
				_selectAll = false;
				_preferredCaretX = -1f;
				_scrollOffsetX = 0f;
				if (!IsMultiLine) {
					_scrollOffsetY = 0f;
				}
				_dirtySinceFocus = false;
				_caretBlinkTimer = 0f;
				RefreshVisuals();
				OnValueChanged?.Invoke(_value);
			}
			return true;
		}
		return false;
	}

	/// <summary>
	/// Invokes <paramref name="stepAction"/> on key-down and repeats it while <paramref name="key"/> is held.
	/// </summary>
	private void HandleRepeatableNavKey(KeyCode key, Action stepAction) {
		if (Input.GetKeyDown(key)) {
			_heldNavKey = key;
			_nextNavRepeatTime = Time.unscaledTime + RepeatInitialDelay;
			stepAction();
		} else if (_heldNavKey == key && Input.GetKey(key)) {
			if (Time.unscaledTime >= _nextNavRepeatTime) {
				_nextNavRepeatTime = Time.unscaledTime + RepeatStepInterval;
				stepAction();
			}
		} else if (_heldNavKey == key && !Input.GetKey(key)) {
			_heldNavKey = KeyCode.None;
		}
	}

	/// <summary>
	/// Moves the caret left or right by one character or word boundary.
	/// </summary>
	private void MoveCaretHorizontal(int dir, bool byWord) {
		_preferredCaretX = -1f;
		if (_selectAll) {
			_selectAll = false;
			_caretPos = dir < 0 ? 0 : _value.Length;
			ResetCaretBlinkAndRefresh();
			return;
		}

		if (dir < 0) {
			_caretPos = byWord ? ScreenInlineTextOps.FindPrevWordBoundary(_value, _caretPos) : Mathf.Max(0, _caretPos - 1);
		} else {
			_caretPos = byWord ? ScreenInlineTextOps.FindNextWordBoundary(_value, _caretPos) : Mathf.Min(_value.Length, _caretPos + 1);
		}
		ResetCaretBlinkAndRefresh();
	}

	/// <summary>
	/// Moves the caret up or down one visual TMP line while preserving the preferred horizontal column.
	/// </summary>
	private void MoveCaretVertical(int lineDelta) {
		if (ValueLabel == null || _value.Length == 0) return;

		_selectAll = false;
		ValueLabel.ForceMeshUpdate();
		TMP_TextInfo info = ValueLabel.textInfo;
		if (info == null || info.lineCount <= 1 || info.characterCount == 0) return;

		int clampedIdx = Mathf.Clamp(_caretPos, 0, info.characterCount - 1);
		int currentLine = info.characterInfo[clampedIdx].lineNumber;
		if (_preferredCaretX < 0f) {
			_preferredCaretX = info.characterInfo[clampedIdx].origin;
		}

		int targetLine = currentLine + lineDelta;
		if (targetLine < 0) {
			_caretPos = 0;
			ResetCaretBlinkAndRefresh();
			return;
		}
		if (targetLine >= info.lineCount) {
			_caretPos = _value.Length;
			ResetCaretBlinkAndRefresh();
			return;
		}

		TMP_LineInfo line = info.lineInfo[targetLine];
		int first = Mathf.Clamp(line.firstCharacterIndex, 0, info.characterCount - 1);
		int last = Mathf.Clamp(line.lastCharacterIndex, first, info.characterCount - 1);

		int bestIdx = first;
		float bestDist = float.MaxValue;
		for (int i = first; i <= last; i++) {
			float dist = Mathf.Abs(info.characterInfo[i].origin - _preferredCaretX);
			if (dist < bestDist) {
				bestDist = dist;
				bestIdx = i;
			}
		}

		// If the target X is past the last character on the line, land after the line's last non-newline char.
		if (last < _value.Length && _value[last] != '\n') {
			float endX = info.characterInfo[last].xAdvance;
			if (Mathf.Abs(endX - _preferredCaretX) < bestDist) {
				bestIdx = Mathf.Min(last + 1, _value.Length);
			}
		}

		_caretPos = Mathf.Clamp(bestIdx, 0, _value.Length);
		ResetCaretBlinkAndRefresh();
	}

	/// <summary>
	/// Scrolls a multi-line input vertically by <paramref name="deltaY"/> UI units without moving the caret.
	/// </summary>
	private void ScrollMultiLineBy(float deltaY) {
		if (TextViewport == null || ValueLabel == null) return;
		float viewportH = Mathf.Max(20f, TextViewport.rect.height);
		float contentH = Mathf.Max(viewportH, ValueLabel.preferredHeight + 8f);
		float maxScroll = Mathf.Max(0f, contentH - viewportH);
		_scrollOffsetY = Mathf.Clamp(_scrollOffsetY + deltaY, 0f, maxScroll);
		UpdateCaretAndSelectionGeometry(IsModalInputAcquired, keepCaretInView: false);
	}

	/// <summary>
	/// Inserts a single character at the caret, replacing all text if select-all is active.
	/// </summary>
	private bool InsertChar(char ch) {
		ClearSelectionIfAllSelected();
		if (MaxLength > 0 && _value.Length >= MaxLength) return false;

		_value = _value.Insert(_caretPos, ch.ToString());
		_caretPos++;
		return true;
	}

	/// <summary>
	/// Inserts a sanitised string at the caret (clamped to remaining <see cref="MaxLength"/>) and notifies listeners.
	/// </summary>
	private void InsertText(string text) {
		ClearSelectionIfAllSelected();
		if (MaxLength > 0) {
			int room = MaxLength - _value.Length;
			if (room <= 0) return;
			if (text.Length > room) {
				text = text.Substring(0, room);
			}
		}
		_value = _value.Insert(_caretPos, text);
		_caretPos += text.Length;
		NotifyTextMutated();
	}

	/// <summary>
	/// Deletes the character immediately before the caret, or clears all text when select-all is active.
	/// </summary>
	private bool DeleteBackwardChar() {
		if (_selectAll) {
			return ClearSelectionIfAllSelected();
		}
		if (_caretPos <= 0 || _value.Length == 0) return false;

		_value = _value.Remove(_caretPos - 1, 1);
		_caretPos--;
		return true;
	}

	/// <summary>
	/// Deletes the character at the caret (or clears all text when select-all is active) and notifies listeners.
	/// </summary>
	private void DeleteForwardChar() {
		if (_selectAll) {
			if (ClearSelectionIfAllSelected()) {
				NotifyTextMutated();
			}
			return;
		}
		if (_caretPos >= _value.Length) return;

		_value = _value.Remove(_caretPos, 1);
		NotifyTextMutated();
	}

	/// <summary>
	/// Deletes back to the previous word boundary (<c>Ctrl+Backspace</c>) and notifies listeners.
	/// </summary>
	private void DeletePreviousWord() {
		if (_selectAll) {
			if (ClearSelectionIfAllSelected()) {
				NotifyTextMutated();
			}
			return;
		}
		if (_caretPos <= 0) return;
		int prev = ScreenInlineTextOps.FindPrevWordBoundary(_value, _caretPos);
		if (prev < _caretPos) {
			_value = _value.Remove(prev, _caretPos - prev);
			_caretPos = prev;
			NotifyTextMutated();
		}
	}

	/// <summary>
	/// Deletes forward to the next word boundary (<c>Ctrl+Delete</c>) and notifies listeners.
	/// </summary>
	private void DeleteNextWord() {
		if (_selectAll) {
			if (ClearSelectionIfAllSelected()) {
				NotifyTextMutated();
			}
			return;
		}
		if (_caretPos >= _value.Length) return;
		int next = ScreenInlineTextOps.FindNextWordBoundary(_value, _caretPos);
		if (next > _caretPos) {
			_value = _value.Remove(_caretPos, next - _caretPos);
			NotifyTextMutated();
		}
	}

	/// <summary>
	/// Moves keyboard focus to the next or previous active inline input on the same screen (<c>Tab</c> / <c>Shift+Tab</c>).
	/// </summary>
	private bool TryFocusAdjacentField(bool reverse) {
		Transform scope = _focusTracker.ScreenBoundsRect != null ? _focusTracker.ScreenBoundsRect.transform : transform.root;
		if (scope == null) return false;

		ScreenInlineInput[] candidates = scope.GetComponentsInChildren<ScreenInlineInput>(includeInactive: false);
		if (candidates == null || candidates.Length <= 1) return false;

		int myIdx = -1;
		for (int i = 0; i < candidates.Length; i++) {
			if (ReferenceEquals(candidates[i], this)) {
				myIdx = i;
				break;
			}
		}
		if (myIdx < 0) return false;

		int step = reverse ? -1 : 1;
		for (int offset = 1; offset < candidates.Length; offset++) {
			ScreenInlineInput candidate = candidates[(myIdx + offset * step + candidates.Length) % candidates.Length];
			if (candidate == null || !candidate.isActiveAndEnabled) continue;
			if (!candidate.AutoFocusOnPointerDown && !ScreenInputBuilder.PreferInlineInput) continue;

			candidate.Focus(selectAllOnFocus: !candidate.IsMultiLine);
			return true;
		}

		return false;
	}

	/// <summary>
	/// Clears all text and resets the caret when select-all is active; returns <c>true</c> if any text was removed.
	/// </summary>
	private bool ClearSelectionIfAllSelected() {
		if (!_selectAll) return false;
		_selectAll = false;
		if (_value.Length == 0) return false;
		_value = string.Empty;
		_caretPos = 0;
		_scrollOffsetX = 0f;
		_scrollOffsetY = 0f;
		return true;
	}

	/// <summary>
	/// Marks the field dirty, resets caret blink and vertical column memory, refreshes visuals, and fires <see cref="OnValueChanged"/>.
	/// </summary>
	private void NotifyTextMutated() {
		_dirtySinceFocus = true;
		_preferredCaretX = -1f;
		_caretBlinkTimer = 0f;
		if (!UnlockCursorWhenFocused) {
			_focusTracker.RefreshOnNonMovementEdit(_rectTransform);
		}
		RefreshVisuals();
		OnValueChanged?.Invoke(_value);
	}

	/// <summary>
	/// Resets the caret blink phase so it stays visible after navigation and refreshes geometry.
	/// </summary>
	private void ResetCaretBlinkAndRefresh() {
		_caretBlinkTimer = 0f;
		if (!UnlockCursorWhenFocused) {
			_focusTracker.RefreshOnNonMovementEdit(_rectTransform);
		}
		RefreshVisuals();
	}

	/// <summary>
	/// Synchronises label text, placeholder styling, focus border, clear button, and caret/selection layout.
	/// </summary>
	internal void RefreshVisuals() {
		if (ValueLabel == null) return;

		bool focused = IsModalInputAcquired;
		bool showPlaceholder = _value.Length == 0 && !focused;
		bool multi = IsMultiLine;

		if (FocusRing != null) {
			FocusRing.enabled = focused;
		}

		bool showClear = !multi && _value.Length > 0 && (AutoFocusOnPointerDown || focused || ScreenInputBuilder.PreferInlineInput);
		if (ClearButtonObject != null) {
			ClearButtonObject.SetActive(showClear);
		}

		if (TextViewport != null) {
			float padY = multi ? 6f : 2f;
			float rightPad = showClear ? -24f : -8f;
			TextViewport.offsetMin = new Vector2(8f, padY);
			TextViewport.offsetMax = new Vector2(rightPad, -padY);
		}

		ValueLabel.parseCtrlCharacters = false;
		ValueLabel.enableWordWrapping = multi;
		ValueLabel.alignment = multi ? TextAlignmentOptions.TopLeft : TextAlignmentOptions.MidlineLeft;
		if (multi) {
			ValueLabel.lineSpacing = 12f;
		}

		if (showPlaceholder) {
			ValueLabel.richText = false;
			ValueLabel.text = _placeholder;
			ValueLabel.color = ScreenTheme.TextMuted;
			ValueLabel.fontStyle = FontStyles.Italic;
		} else if (Markdown) {
			ValueLabel.richText = true;
			// Trailing zero-width space gives TMP a 1:1 characterInfo slot at index _value.Length even after '\n'.
			ValueLabel.text = UiTextFormatter.FormatMarkdownInPlace(_value) + "\u200b";
			ValueLabel.color = ScreenTheme.TextPrimary;
			ValueLabel.fontStyle = FontStyles.Normal;
		} else if (multi) {
			ValueLabel.richText = false;
			ValueLabel.text = _value + "\u200b";
			ValueLabel.color = ScreenTheme.TextPrimary;
			ValueLabel.fontStyle = FontStyles.Normal;
		} else {
			ValueLabel.richText = false;
			ValueLabel.text = _value;
			ValueLabel.color = ScreenTheme.TextPrimary;
			ValueLabel.fontStyle = FontStyles.Normal;
		}

		UpdateCaretAndSelectionGeometry(focused, keepCaretInView: true);
	}

	/// <summary>
	/// Updates caret position, selection overlay, and scroll offsets for single-line or multi-line mode.
	/// </summary>
	private void UpdateCaretAndSelectionGeometry(bool focused, bool keepCaretInView) {
		if (CaretRect == null || CaretImage == null || ValueLabel == null || TextViewport == null) {
			return;
		}

		if (IsMultiLine) {
			UpdateMultiLineGeometry(focused, keepCaretInView);
		} else {
			UpdateSingleLineGeometry(focused);
		}
	}

	/// <summary>
	/// Positions the horizontal scroll offset, caret, and select-all highlight for single-line input.
	/// </summary>
	private void UpdateSingleLineGeometry(bool focused) {
		if (!focused) {
			CaretImage.enabled = false;
			if (SelectionRect != null) SelectionRect.gameObject.SetActive(false);
			ValueLabel.rectTransform.anchoredPosition = Vector2.zero;
			return;
		}

		ValueLabel.ForceMeshUpdate();
		TMP_TextInfo info = ValueLabel.textInfo;
		int charCount = Mathf.Min(_value.Length, info != null ? info.characterCount : 0);

		float caretX = 0f;
		if (_caretPos > 0 && charCount > 0) {
			int idx = Mathf.Clamp(_caretPos - 1, 0, charCount - 1);
			caretX = info.characterInfo[idx].xAdvance;
		}

		float totalAdvance = charCount > 0 ? info.characterInfo[charCount - 1].xAdvance : 0f;
		float viewportWidth = Mathf.Max(20f, TextViewport.rect.width);

		if (caretX - _scrollOffsetX > viewportWidth - 4f) {
			_scrollOffsetX = caretX - (viewportWidth - 4f);
		} else if (caretX - _scrollOffsetX < 0f) {
			_scrollOffsetX = Mathf.Max(0f, caretX - 8f);
		}
		if (totalAdvance <= viewportWidth) {
			_scrollOffsetX = 0f;
		}

		ValueLabel.rectTransform.anchoredPosition = new Vector2(-_scrollOffsetX, 0f);
		CaretRect.anchorMin = new Vector2(0f, 0.18f);
		CaretRect.anchorMax = new Vector2(0f, 0.82f);
		CaretRect.pivot = new Vector2(0f, 0.5f);
		CaretRect.anchoredPosition = new Vector2(caretX - _scrollOffsetX, 0f);
		CaretRect.sizeDelta = new Vector2(1.6f, 0f);
		CaretImage.enabled = !_selectAll;

		if (SelectionRect != null) {
			bool showSel = _selectAll && totalAdvance > 0.5f;
			SelectionRect.gameObject.SetActive(showSel);
			if (showSel) {
				SelectionRect.anchorMin = new Vector2(0f, 0.15f);
				SelectionRect.anchorMax = new Vector2(0f, 0.85f);
				SelectionRect.pivot = new Vector2(0f, 0.5f);
				SelectionRect.anchoredPosition = new Vector2(-_scrollOffsetX, 0f);
				SelectionRect.sizeDelta = new Vector2(totalAdvance, 0f);
			}
		}
	}

	/// <summary>
	/// Positions the vertical scroll offset, caret, and select-all highlight for multi-line input.
	/// </summary>
	private void UpdateMultiLineGeometry(bool focused, bool keepCaretInView) {
		float viewportH = Mathf.Max(20f, TextViewport.rect.height);
		RectTransform labelRt = ValueLabel.rectTransform;
		labelRt.anchorMin = new Vector2(0f, 1f);
		labelRt.anchorMax = new Vector2(1f, 1f);
		labelRt.pivot = new Vector2(0f, 1f);
		labelRt.offsetMin = new Vector2(0f, labelRt.offsetMin.y);
		labelRt.offsetMax = new Vector2(0f, labelRt.offsetMax.y);

		ValueLabel.ForceMeshUpdate();
		float contentH = Mathf.Max(viewportH, ValueLabel.preferredHeight + 8f);
		labelRt.sizeDelta = new Vector2(0f, contentH);
		float maxScroll = Mathf.Max(0f, contentH - viewportH);

		if (!focused) {
			_scrollOffsetY = Mathf.Clamp(_scrollOffsetY, 0f, maxScroll);
			labelRt.anchoredPosition = new Vector2(0f, _scrollOffsetY);
			CaretImage.enabled = false;
			if (SelectionRect != null) SelectionRect.gameObject.SetActive(false);
			return;
		}

		TMP_TextInfo info = ValueLabel.textInfo;
		float caretX = 0f;
		float caretTopY = 0f;
		float caretHeight = ValueLabel.fontSize * 1.15f;

		if (info != null && info.characterCount > 0 && info.lineCount > 0) {
			int idx = Mathf.Clamp(_caretPos, 0, info.characterCount - 1);
			TMP_CharacterInfo ci = info.characterInfo[idx];
			int lineIdx = Mathf.Clamp(ci.lineNumber, 0, info.lineCount - 1);
			TMP_LineInfo line = info.lineInfo[lineIdx];

			caretX = ci.origin;
			caretTopY = line.ascender;
			caretHeight = Mathf.Max(line.ascender - line.descender, ValueLabel.fontSize);
		}

		// In top-left coordinates, caretTopY is <= 0; distance down from top is -caretTopY.
		float distFromTop = Mathf.Max(0f, -caretTopY);
		if (keepCaretInView) {
			if (distFromTop < _scrollOffsetY) {
				_scrollOffsetY = distFromTop;
			} else if (distFromTop + caretHeight > _scrollOffsetY + viewportH - 4f) {
				_scrollOffsetY = distFromTop + caretHeight - (viewportH - 4f);
			}
		}
		_scrollOffsetY = Mathf.Clamp(_scrollOffsetY, 0f, maxScroll);

		labelRt.anchoredPosition = new Vector2(0f, _scrollOffsetY);

		CaretRect.anchorMin = new Vector2(0f, 1f);
		CaretRect.anchorMax = new Vector2(0f, 1f);
		CaretRect.pivot = new Vector2(0f, 1f);
		CaretRect.anchoredPosition = new Vector2(caretX, caretTopY + _scrollOffsetY);
		CaretRect.sizeDelta = new Vector2(1.6f, caretHeight);
		CaretImage.enabled = !_selectAll;

		if (SelectionRect != null) {
			bool showSel = _selectAll && _value.Length > 0;
			SelectionRect.gameObject.SetActive(showSel);
			if (showSel) {
				SelectionRect.anchorMin = new Vector2(0f, 0f);
				SelectionRect.anchorMax = new Vector2(1f, 1f);
				SelectionRect.pivot = new Vector2(0.5f, 0.5f);
				SelectionRect.offsetMin = Vector2.zero;
				SelectionRect.offsetMax = Vector2.zero;
			}
		}
	}
}
