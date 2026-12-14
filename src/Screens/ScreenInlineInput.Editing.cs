// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using Assets.Scripts;
using Assets.Scripts.Objects;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Stationeers.UiKit;

/// <summary>
/// Keyboard input, shortcuts, caret navigation, scrolling, and text mutation logic for
/// <see cref="ScreenInlineInput"/>.
/// </summary>
public sealed partial class ScreenInlineInput {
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

	private bool IsHostedInHeldItem() {
		for (Transform current = transform; current != null; current = current.parent) {
			if (current.TryGetComponent(out Thing thing) && HandheldInspectState.IsLocalActiveHeldItem(thing)) {
				return true;
			}
		}
		return false;
	}

	/// <summary>
	/// Marks the field dirty, resets caret blink and vertical column memory, refreshes visuals, and fires <see cref="OnValueChanged"/>.
	/// </summary>
	private void NotifyTextMutated() {
		_dirtySinceFocus = true;
		_preferredCaretX = -1f;
		_caretBlinkTimer = 0f;
		if (!UnlockCursor) {
			_focusTracker.RefreshOnNonMovementEdit(_rectTransform);
		}
		RefreshVisuals();
		OnValueChanged?.Invoke(_value);
	}
}
