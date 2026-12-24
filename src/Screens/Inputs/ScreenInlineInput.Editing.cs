// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using UnityEngine;

namespace Stationeers.UiKit;

/// <summary>
/// Keyboard input, shortcuts, caret navigation, scrolling, and text mutation logic for
/// <see cref="ScreenInlineInput"/>.
/// </summary>
public sealed partial class ScreenInlineInput {
	private void ProcessKeyboardInput() {
		bool ctrl = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
		bool ctrlShortcut = ctrl && !Input.GetKey(KeyCode.RightAlt);
		bool shift = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);

		if (ctrlShortcut && TryHandleCtrlShortcut(shift)) {
			return;
		}
		if (!ctrlShortcut && TryHandleTabKey(shift)) {
			return;
		}

		HandleHomeEndKeys(ctrlShortcut, shift);
		HandleNavAndDeleteKeys(ctrlShortcut, shift);
		HandleMultiLineEnterKey(ctrlShortcut);
		ProcessTypedCharacters(ctrlShortcut);
	}

	private bool TryHandleTabKey(bool shift) {
		if (!Input.GetKeyDown(KeyCode.Tab)) return false;
		if (CaptureTabKey && IsMultiLine) {
			HandleCodeIndent(unindent: shift);
			return true;
		}
		return TryFocusAdjacentField(shift);
	}

	private void HandleHomeEndKeys(bool ctrlShortcut, bool shift) {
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
	}

	private void HandleNavAndDeleteKeys(bool ctrlShortcut, bool shift) {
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
	}

	private void HandleMultiLineEnterKey(bool ctrlShortcut) {
		if (!IsMultiLine || ctrlShortcut) return;
		if (!Input.GetKeyDown(KeyCode.Return) && !Input.GetKeyDown(KeyCode.KeypadEnter)) return;
		RecordUndoSnapshot(force: true);
		if (InsertChar('\n')) {
			NotifyTextMutated();
		}
	}

	private void ProcessTypedCharacters(bool ctrlShortcut) {
		string typed = Input.inputString;
		if (string.IsNullOrEmpty(typed) || ctrlShortcut) return;

		bool mutated = false;
		for (int i = 0; i < typed.Length; i++) {
			char ch = typed[i];
			if (ch == '\b') {
				RecordUndoSnapshot(force: false);
				mutated |= DeleteBackwardChar();
			} else if (ch >= ' ' && ch != '\x7f') {
				RecordUndoSnapshot(force: false);
				mutated |= InsertChar(ch);
			}
		}

		if (mutated) {
			NotifyTextMutated();
		}
	}

	private bool TryHandleCtrlShortcut(bool shift) =>
		TryHandleSubmitOrSaveShortcut()
		|| TryHandleClipboardShortcut()
		|| TryHandleEditShortcut(shift);

	private bool TryHandleSubmitOrSaveShortcut() {
		if (IsMultiLine && (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))) {
			Blur(submit: true);
			return true;
		}
		if (Input.GetKeyDown(KeyCode.S) && OnSaveShortcut != null) {
			OnSaveShortcut.Invoke();
			return true;
		}
		return false;
	}

	private bool TryHandleClipboardShortcut() {
		if (Input.GetKeyDown(KeyCode.A)) {
			_selectionAnchor = _value.Length > 0 ? 0 : -1;
			_caretPos = _value.Length;
			_preferredCaretX = -1f;
			RefreshVisuals();
			return true;
		}
		if (Input.GetKeyDown(KeyCode.C)) {
			if (_value.Length > 0) {
				ScreenInlineInputHelpers.ClipboardText = GetSelectedOrDefaultCopyText();
			}
			return true;
		}
		if (Input.GetKeyDown(KeyCode.X)) {
			PerformCut();
			return true;
		}
		if (Input.GetKeyDown(KeyCode.V)) {
			string clip = ScreenInlineTextOps.Sanitise(ScreenInlineInputHelpers.ClipboardText, MaxLength, IsMultiLine);
			if (clip.Length > 0) {
				RecordUndoSnapshot(force: true);
				InsertText(clip);
			}
			return true;
		}
		return false;
	}

	private void PerformCut() {
		if (_value.Length == 0) return;
		RecordUndoSnapshot(force: true);
		if (HasSelection) {
			ScreenInlineInputHelpers.ClipboardText = _value.Substring(SelectionStart, SelectionEnd - SelectionStart);
			DeleteActiveSelection();
			NotifyTextMutated();
		} else if (IsMultiLine) {
			int ls = ScreenInlineTextOps.FindLineStart(_value, _caretPos);
			int le = ScreenInlineTextOps.FindLineEnd(_value, _caretPos);
			int cutEnd = le < _value.Length && _value[le] == '\n' ? le + 1 : le;
			ScreenInlineInputHelpers.ClipboardText = _value.Substring(ls, cutEnd - ls);
			_value = _value.Remove(ls, cutEnd - ls);
			_caretPos = ls;
			NotifyTextMutated();
		} else {
			ScreenInlineInputHelpers.ClipboardText = _value;
			_value = string.Empty;
			_caretPos = 0;
			_selectionAnchor = -1;
			ScrollOffsetXInternal = 0f;
			NotifyTextMutated();
		}
	}

	private bool TryHandleEditShortcut(bool shift) {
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
		ScreenInlineInputHelpers.ClipboardText = HasSelection ? _value.Substring(SelectionStart, SelectionEnd - SelectionStart) : _value;
	}

	/// <summary>Pastes sanitised clipboard text at the caret (or replaces the whole buffer when unfocused).</summary>
	public void PasteFromClipboard() {
		string clip = ScreenInlineTextOps.Sanitise(ScreenInlineInputHelpers.ClipboardText, MaxLength, IsMultiLine);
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
		if (!HasSelection && !unindent) {
			RecordUndoSnapshot(force: true);
			InsertText("  ");
			return;
		}

		int rangeStart = ScreenInlineTextOps.FindLineStart(_value, SelectionStart);
		int rangeEnd = ScreenInlineTextOps.FindLineEnd(_value, SelectionEnd);
		string slice = _value.Substring(rangeStart, rangeEnd - rangeStart);
		string[] lines = slice.Split('\n');
		for (int i = 0; i < lines.Length; i++) {
			lines[i] = TransformIndentedLine(lines[i], unindent);
		}

		ApplyLineBlockReplacement(rangeStart, rangeEnd, slice, string.Join("\n", lines), keepSelection: true);
	}

	private static string TransformIndentedLine(string line, bool unindent) {
		if (!unindent) return "  " + line;
		if (line.StartsWith("  ", StringComparison.Ordinal)) return line.Substring(2);
		if (line.StartsWith("\t", StringComparison.Ordinal) || line.StartsWith(" ", StringComparison.Ordinal)) return line.Substring(1);
		return line;
	}

	private void ToggleLineComments() {
		int rangeStart = ScreenInlineTextOps.FindLineStart(_value, SelectionStart);
		int rangeEnd = ScreenInlineTextOps.FindLineEnd(_value, SelectionEnd);
		string slice = _value.Substring(rangeStart, rangeEnd - rangeStart);
		string[] lines = slice.Split('\n');

		bool allCommented = AreAllNonEmptyLinesCommented(lines);
		for (int i = 0; i < lines.Length; i++) {
			lines[i] = TransformCommentedLine(lines[i], allCommented);
		}

		ApplyLineBlockReplacement(rangeStart, rangeEnd, slice, string.Join("\n", lines), keepSelection: HasSelection);
	}

	private static bool AreAllNonEmptyLinesCommented(string[] lines) {
		for (int i = 0; i < lines.Length; i++) {
			string trimmed = lines[i].TrimStart();
			if (trimmed.Length > 0 && !trimmed.StartsWith("#", StringComparison.Ordinal)) {
				return false;
			}
		}
		return true;
	}

	private static string TransformCommentedLine(string line, bool uncomment) {
		if (uncomment) {
			int hashIdx = line.IndexOf('#');
			if (hashIdx < 0) return line;
			int removeLen = (hashIdx + 1 < line.Length && line[hashIdx + 1] == ' ') ? 2 : 1;
			return line.Remove(hashIdx, removeLen);
		}
		return line.Length > 0 ? "# " + line : line;
	}

	private void ApplyLineBlockReplacement(int rangeStart, int rangeEnd, string slice, string replaced, bool keepSelection) {
		if (string.Equals(replaced, slice, StringComparison.Ordinal)) return;
		if (MaxLength > 0 && _value.Length - (rangeEnd - rangeStart) + replaced.Length > MaxLength) return;
		RecordUndoSnapshot(force: true);
		_value = _value.Substring(0, rangeStart) + replaced + _value.Substring(rangeEnd);
		_selectionAnchor = keepSelection ? rangeStart : -1;
		_caretPos = rangeStart + replaced.Length;
		NotifyTextMutated();
	}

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

	private void MoveCaretVertical(int lineDelta, bool extendSelection) {
		if (ValueLabel == null || _value.Length == 0) return;

		BeginOrClearSelection(extendSelection);
		if (ScreenInlineInputHelpers.TryMoveCaretVertical(
			ValueLabel, _value, _caretPos, lineDelta, ref _preferredCaretX, out int nextCaretPos)) {
			_caretPos = nextCaretPos;
			ResetCaretBlinkAndRefresh();
		}
	}

	private bool InsertChar(char ch) {
		DeleteActiveSelection();
		if (MaxLength > 0 && _value.Length >= MaxLength) return false;

		_value = _value.Insert(_caretPos, ch.ToString());
		_caretPos++;
		return true;
	}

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

	private bool DeleteBackwardChar() {
		if (HasSelection) {
			return DeleteActiveSelection();
		}
		if (_caretPos <= 0 || _value.Length == 0) return false;

		_value = _value.Remove(_caretPos - 1, 1);
		_caretPos--;
		return true;
	}

	private void DeleteForwardChar() {
		if (HasSelection) {
			RecordUndoSnapshot(force: true);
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

	private void DeleteNextWord() {
		if (HasSelection) {
			RecordUndoSnapshot(force: true);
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

	private bool TryFocusAdjacentField(bool reverse) {
		Transform scope = _focusTracker.ScreenBoundsRect != null ? _focusTracker.ScreenBoundsRect.transform : transform.root;
		if (scope == null) return false;

		ScreenInlineInput[] candidates = scope.GetComponentsInChildren<ScreenInlineInput>(includeInactive: false);
		int myIdx = FindIndexOfSelf(candidates);
		if (myIdx < 0 || candidates.Length <= 1) return false;

		int step = reverse ? -1 : 1;
		for (int offset = 1; offset < candidates.Length; offset++) {
			ScreenInlineInput candidate = candidates[(myIdx + offset * step + candidates.Length) % candidates.Length];
			if (!IsFocusableCandidate(candidate)) continue;
			candidate.Focus(selectAllOnFocus: !candidate.IsMultiLine);
			return true;
		}

		return false;
	}

	private int FindIndexOfSelf(ScreenInlineInput[] candidates) {
		if (candidates == null) return -1;
		for (int i = 0; i < candidates.Length; i++) {
			if (ReferenceEquals(candidates[i], this)) return i;
		}
		return -1;
	}

	private static bool IsFocusableCandidate(ScreenInlineInput candidate) =>
		candidate != null
		&& candidate.isActiveAndEnabled
		&& (candidate.AutoFocusOnPointerDown || ScreenInlineInputHelpers.PreferInlineInput);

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
			ScrollOffsetXInternal = 0f;
			ScrollOffsetYInternal = 0f;
		}
		return true;
	}

	private void ResetCaretBlinkAndRefresh() {
		_caretBlinkTimer = 0f;
		if (!UnlockCursor) {
			_focusTracker.RefreshOnNonMovementEdit(_rectTransform);
		}
		RefreshVisuals();
	}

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
