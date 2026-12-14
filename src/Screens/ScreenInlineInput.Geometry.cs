// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using TMPro;
using UnityEngine;

namespace Stationeers.UiKit;

/// <summary>
/// Visual refresh and single-line/multi-line caret and selection geometry for
/// <see cref="ScreenInlineInput"/>.
/// </summary>
public sealed partial class ScreenInlineInput {
	/// <summary>
	/// Resets the caret blink phase so it stays visible after navigation and refreshes geometry.
	/// </summary>
	private void ResetCaretBlinkAndRefresh() {
		_caretBlinkTimer = 0f;
		if (!UnlockCursor) {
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
		ValueLabel.enableWordWrapping = multi && SyntaxHighlighter == null;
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
		} else if (multi && SyntaxHighlighter != null) {
			ValueLabel.richText = true;
			ValueLabel.text = SyntaxHighlighter(_value) + "\u200b";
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
		OnScrollChanged?.Invoke(_scrollOffsetY);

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
