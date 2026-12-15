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
		bool shift = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);

		if (ctrlShortcut && TryHandleCtrlShortcut(shift)) {
			return;
		}

		if (!ctrlShortcut && Input.GetKeyDown(KeyCode.Tab)) {
			if (CaptureTabKey && IsMultiLine) {
				HandleCodeIndent(unindent: shift);
				return;
			}
			if (TryFocusAdjacentField(shift)) {
				return;
			}
		}

		if (Input.GetKeyDown(KeyCode.Home)) {
			BeginOrClearSelection(shift);
			_preferredCaretX = -1f;
			_caretPos = (IsMultiLine && !ctrlShortcut) ? ScreenInlineTextOps.FindLineStart(_value, _caretPos) : 0;
			ResetCaretBlinkAndRefresh();
		} else if (Input.GetKeyDown(KeyCode.End)) {
			BeginOrClearSelection(shift);
			_preferredCaretX = -1f;
			_caretPos = (IsMultiLine && !ctrlShortcut) ? ScreenInlineTextOps.FindLineEnd(_value, _caretPos) : _value.Length;
			ResetCaretBlinkAndRefresh();
		}

		HandleRepeatableNavKey(KeyCode.LeftArrow, () => MoveCaretHorizontal(-1, ctrlShortcut, shift));
		HandleRepeatableNavKey(KeyCode.RightArrow, () => MoveCaretHorizontal(1, ctrlShortcut, shift));
		if (IsMultiLine) {
			HandleRepeatableNavKey(KeyCode.UpArrow, () => MoveCaretVertical(-1, shift));
			HandleRepeatableNavKey(KeyCode.DownArrow, () => MoveCaretVertical(1, shift));
			HandleRepeatableNavKey(KeyCode.PageUp, () => MoveCaretVertical(-12, shift));
			HandleRepeatableNavKey(KeyCode.PageDown, () => MoveCaretVertical(12, shift));
		}
		HandleRepeatableNavKey(KeyCode.Delete, () => {
			if (ctrlShortcut) {
				DeleteNextWord();
			} else {
				DeleteForwardChar();
			}
		});

		if (IsMultiLine && !ctrlShortcut && (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))) {
			RecordUndoSnapshot(force: true);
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
					RecordUndoSnapshot(force: false);
					mutated |= DeleteBackwardChar();
				}
			} else if (ch == '\r' || ch == '\n' || ch == '\t' || ch == '\x1b' || ch == '\x7f' || ch < ' ') {
				continue;
			} else if (!ctrlShortcut) {
				RecordUndoSnapshot(force: false);
				mutated |= InsertChar(ch);
			}
		}

		if (mutated) {
			NotifyTextMutated();
		}
	}

	/// <summary>
	/// Handles Ctrl+Enter, Ctrl+A/C/X/V/S/Z/Y, Ctrl+/, and Ctrl+Backspace shortcuts; returns <c>true</c> if one fired.
	/// </summary>
	private bool TryHandleCtrlShortcut(bool shift) {
		if (IsMultiLine && (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))) {
			Blur(submit: true);
			return true;
		}
		if (Input.GetKeyDown(KeyCode.S)) {
			if (OnSaveShortcut != null) {
				OnSaveShortcut.Invoke();
				return true;
			}
			return false;
		}
		if (Input.GetKeyDown(KeyCode.A)) {
			_selectionAnchor = _value.Length > 0 ? 0 : -1;
			_caretPos = _value.Length;
			_preferredCaretX = -1f;
			RefreshVisuals();
			return true;
		}
		if (Input.GetKeyDown(KeyCode.C)) {
			if (_value.Length > 0) {
				GUIUtility.systemCopyBuffer = GetSelectedOrDefaultCopyText();
			}
			return true;
		}
		if (Input.GetKeyDown(KeyCode.X)) {
			if (_value.Length > 0) {
				RecordUndoSnapshot(force: true);
				if (HasSelection) {
					GUIUtility.systemCopyBuffer = _value.Substring(SelectionStart, SelectionEnd - SelectionStart);
					DeleteActiveSelection();
					NotifyTextMutated();
				} else if (IsMultiLine) {
					int ls = ScreenInlineTextOps.FindLineStart(_value, _caretPos);
					int le = ScreenInlineTextOps.FindLineEnd(_value, _caretPos);
					int cutEnd = le < _value.Length && _value[le] == '\n' ? le + 1 : le;
					GUIUtility.systemCopyBuffer = _value.Substring(ls, cutEnd - ls);
					_value = _value.Remove(ls, cutEnd - ls);
					_caretPos = ls;
					NotifyTextMutated();
				} else {
					GUIUtility.systemCopyBuffer = _value;
					SetValue(string.Empty, notify: true);
				}
			}
			return true;
		}
		if (Input.GetKeyDown(KeyCode.V)) {
			string clip = ScreenInlineTextOps.Sanitise(GUIUtility.systemCopyBuffer, MaxLength, IsMultiLine);
			if (clip.Length > 0) {
				RecordUndoSnapshot(force: true);
				InsertText(clip);
			}
			return true;
		}
		if (Input.GetKeyDown(KeyCode.Backspace)) {
			RecordUndoSnapshot(force: true);
			DeletePreviousWord();
			return true;
		}
		if (Input.GetKeyDown(KeyCode.Z)) {
			if (shift) {
				PerformRedo();
			} else {
				PerformUndo();
			}
			return true;
		}
		if (Input.GetKeyDown(KeyCode.Y)) {
			PerformRedo();
			return true;
		}
		if (CaptureTabKey && IsMultiLine && Input.GetKeyDown(KeyCode.Slash)) {
			ToggleLineComments();
			return true;
		}
		return false;
	}

	private string GetSelectedOrDefaultCopyText() {
		if (HasSelection) {
			return _value.Substring(SelectionStart, SelectionEnd - SelectionStart);
		}
		if (IsMultiLine) {
			int ls = ScreenInlineTextOps.FindLineStart(_value, _caretPos);
			int le = ScreenInlineTextOps.FindLineEnd(_value, _caretPos);
			return _value.Substring(ls, le - ls);
		}
		return _value;
	}

	private void BeginOrClearSelection(bool shift) {
		if (shift) {
			if (_selectionAnchor < 0) _selectionAnchor = _caretPos;
		} else {
			_selectionAnchor = -1;
		}
	}

	private void RecordUndoSnapshot(bool force) {
		float now = Time.unscaledTime;
		if (!force && (now - _lastUndoPushTime) < UndoCoalesceSeconds && _undoStack.Count > 0) {
			return;
		}
		_lastUndoPushTime = now;
		if (_undoStack.Count > 0 && string.Equals(_undoStack[_undoStack.Count - 1].Value, _value, StringComparison.Ordinal)) {
			return;
		}
		_undoStack.Add(new UndoSnapshot(_value, _caretPos));
		if (_undoStack.Count > MaxUndoHistory) {
			_undoStack.RemoveAt(0);
		}
		_redoStack.Clear();
	}

	/// <summary>Whether at least one undo step is available.</summary>
	public bool CanUndo => _undoStack.Count > 0 || !string.Equals(_value, _valueAtFocus, StringComparison.Ordinal);

	/// <summary>Whether at least one redo step is available.</summary>
	public bool CanRedo => _redoStack.Count > 0;

	/// <summary>Reverts the most recent edit step.</summary>
	public void Undo() => PerformUndo();

	/// <summary>Reapplies the most recently undone edit step.</summary>
	public void Redo() => PerformRedo();

	/// <summary>Copies the selected range (or entire buffer when unfocused) to the system clipboard.</summary>
	public void CopyToClipboard() {
		if (_value.Length == 0) return;
		GUIUtility.systemCopyBuffer = HasSelection ? _value.Substring(SelectionStart, SelectionEnd - SelectionStart) : _value;
	}

	/// <summary>Pastes sanitised clipboard text at the caret (or replaces the whole buffer when unfocused).</summary>
	public void PasteFromClipboard() {
		string clip = ScreenInlineTextOps.Sanitise(GUIUtility.systemCopyBuffer, MaxLength, IsMultiLine);
		if (clip.Length == 0) return;
		RecordUndoSnapshot(force: true);
		if (IsFocused) {
			InsertText(clip);
		} else {
			_value = clip;
			_caretPos = _value.Length;
			_selectionAnchor = -1;
			NotifyTextMutated();
		}
	}

	/// <summary>Toggles <c># </c> comments on the current or selected lines.</summary>
	public void ToggleComments() {
		if (!IsMultiLine) return;
		ToggleLineComments();
	}

	private void PerformUndo() {
		if (_undoStack.Count > 0) {
			_redoStack.Add(new UndoSnapshot(_value, _caretPos));
			UndoSnapshot snap = _undoStack[_undoStack.Count - 1];
			_undoStack.RemoveAt(_undoStack.Count - 1);
			ApplyUndoSnapshot(snap);
		} else if (!string.Equals(_value, _valueAtFocus, StringComparison.Ordinal)) {
			_redoStack.Add(new UndoSnapshot(_value, _caretPos));
			ApplyUndoSnapshot(new UndoSnapshot(_valueAtFocus, _valueAtFocus.Length));
		}
	}

	private void PerformRedo() {
		if (_redoStack.Count == 0) return;
		_undoStack.Add(new UndoSnapshot(_value, _caretPos));
		UndoSnapshot snap = _redoStack[_redoStack.Count - 1];
		_redoStack.RemoveAt(_redoStack.Count - 1);
		ApplyUndoSnapshot(snap);
	}

	private void ApplyUndoSnapshot(UndoSnapshot snap) {
		_value = snap.Value ?? string.Empty;
		_caretPos = Mathf.Clamp(snap.Caret, 0, _value.Length);
		_selectionAnchor = -1;
		_preferredCaretX = -1f;
		_caretBlinkTimer = 0f;
		_dirtySinceFocus = !string.Equals(_value, _valueAtFocus, StringComparison.Ordinal);
		RefreshVisuals();
		OnValueChanged?.Invoke(_value);
	}

	private void HandleCodeIndent(bool unindent) {
		RecordUndoSnapshot(force: true);
		int rangeStart = ScreenInlineTextOps.FindLineStart(_value, SelectionStart);
		int rangeEnd = ScreenInlineTextOps.FindLineEnd(_value, SelectionEnd);
		if (!HasSelection && !unindent) {
			InsertText("  ");
			return;
		}

		string slice = _value.Substring(rangeStart, rangeEnd - rangeStart);
		string[] lines = slice.Split('\n');
		for (int i = 0; i < lines.Length; i++) {
			if (unindent) {
				if (lines[i].StartsWith("  ", StringComparison.Ordinal)) lines[i] = lines[i].Substring(2);
				else if (lines[i].StartsWith("\t", StringComparison.Ordinal) || lines[i].StartsWith(" ", StringComparison.Ordinal)) lines[i] = lines[i].Substring(1);
			} else {
				lines[i] = "  " + lines[i];
			}
		}

		string replaced = string.Join("\n", lines);
		if (MaxLength > 0 && _value.Length - (rangeEnd - rangeStart) + replaced.Length > MaxLength) return;
		_value = _value.Substring(0, rangeStart) + replaced + _value.Substring(rangeEnd);
		_selectionAnchor = rangeStart;
		_caretPos = rangeStart + replaced.Length;
		NotifyTextMutated();
	}

	private void ToggleLineComments() {
		RecordUndoSnapshot(force: true);
		int rangeStart = ScreenInlineTextOps.FindLineStart(_value, SelectionStart);
		int rangeEnd = ScreenInlineTextOps.FindLineEnd(_value, SelectionEnd);
		string slice = _value.Substring(rangeStart, rangeEnd - rangeStart);
		string[] lines = slice.Split('\n');

		bool allCommented = true;
		for (int i = 0; i < lines.Length; i++) {
			string trimmed = lines[i].TrimStart();
			if (trimmed.Length > 0 && !trimmed.StartsWith("#", StringComparison.Ordinal)) {
				allCommented = false;
				break;
			}
		}

		for (int i = 0; i < lines.Length; i++) {
			if (allCommented) {
				int hashIdx = lines[i].IndexOf('#');
				if (hashIdx >= 0) {
					int removeLen = (hashIdx + 1 < lines[i].Length && lines[i][hashIdx + 1] == ' ') ? 2 : 1;
					lines[i] = lines[i].Remove(hashIdx, removeLen);
				}
			} else if (lines[i].Length > 0) {
				lines[i] = "# " + lines[i];
			}
		}

		string replaced = string.Join("\n", lines);
		if (MaxLength > 0 && _value.Length - (rangeEnd - rangeStart) + replaced.Length > MaxLength) return;
		_value = _value.Substring(0, rangeStart) + replaced + _value.Substring(rangeEnd);
		_selectionAnchor = HasSelection ? rangeStart : -1;
		_caretPos = rangeStart + replaced.Length;
		NotifyTextMutated();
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
	/// Moves the caret left or right by one character or word boundary, optionally extending selection.
	/// </summary>
	private void MoveCaretHorizontal(int dir, bool byWord, bool extendSelection) {
		_preferredCaretX = -1f;
		if (!extendSelection && HasSelection) {
			_caretPos = dir < 0 ? SelectionStart : SelectionEnd;
			_selectionAnchor = -1;
			ResetCaretBlinkAndRefresh();
			return;
		}
		BeginOrClearSelection(extendSelection);

		if (dir < 0) {
			_caretPos = byWord ? ScreenInlineTextOps.FindPrevWordBoundary(_value, _caretPos) : Mathf.Max(0, _caretPos - 1);
		} else {
			_caretPos = byWord ? ScreenInlineTextOps.FindNextWordBoundary(_value, _caretPos) : Mathf.Min(_value.Length, _caretPos + 1);
		}
		ResetCaretBlinkAndRefresh();
	}

	/// <summary>
	/// Moves the caret up or down by <paramref name="lineDelta"/> visual TMP lines while preserving preferred X.
	/// </summary>
	private void MoveCaretVertical(int lineDelta, bool extendSelection) {
		if (ValueLabel == null || _value.Length == 0) return;

		BeginOrClearSelection(extendSelection);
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
		DeleteActiveSelection();
		if (MaxLength > 0 && _value.Length >= MaxLength) return false;

		_value = _value.Insert(_caretPos, ch.ToString());
		_caretPos++;
		return true;
	}

	/// <summary>
	/// Inserts a sanitised string at the caret (clamped to remaining <see cref="MaxLength"/>) and notifies listeners.
	/// </summary>
	private void InsertText(string text) {
		DeleteActiveSelection();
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
	/// Deletes the character immediately before the caret, or removes the active selection.
	/// </summary>
	private bool DeleteBackwardChar() {
		if (HasSelection) {
			return DeleteActiveSelection();
		}
		if (_caretPos <= 0 || _value.Length == 0) return false;

		_value = _value.Remove(_caretPos - 1, 1);
		_caretPos--;
		return true;
	}

	/// <summary>
	/// Deletes the character at the caret (or removes the active selection) and notifies listeners.
	/// </summary>
	private void DeleteForwardChar() {
		if (HasSelection) {
			if (DeleteActiveSelection()) {
				NotifyTextMutated();
			}
			return;
		}
		if (_caretPos >= _value.Length) return;

		RecordUndoSnapshot(force: false);
		_value = _value.Remove(_caretPos, 1);
		NotifyTextMutated();
	}

	/// <summary>
	/// Deletes back to the previous word boundary (<c>Ctrl+Backspace</c>) and notifies listeners.
	/// </summary>
	private void DeletePreviousWord() {
		if (HasSelection) {
			if (DeleteActiveSelection()) {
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
		if (HasSelection) {
			if (DeleteActiveSelection()) {
				NotifyTextMutated();
			}
			return;
		}
		if (_caretPos >= _value.Length) return;
		RecordUndoSnapshot(force: true);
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
	/// Deletes the currently selected character range and moves the caret to its start.
	/// </summary>
	private bool DeleteActiveSelection() {
		if (!HasSelection) return false;
		int start = SelectionStart;
		int len = SelectionEnd - start;
		_selectionAnchor = -1;
		if (len <= 0 || start >= _value.Length) return false;
		len = Mathf.Min(len, _value.Length - start);
		_value = _value.Remove(start, len);
		_caretPos = start;
		if (_value.Length == 0) {
			_scrollOffsetX = 0f;
			_scrollOffsetY = 0f;
		}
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
