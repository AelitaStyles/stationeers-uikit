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
			bool hasScrollbar = multi && VerticalScrollbar != null && VerticalScrollbar.gameObject.activeSelf;
			float rightPad = showClear ? -24f : hasScrollbar ? -16f : -8f;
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
			string highlighted = SyntaxHighlighter(_value);
			ValueLabel.text = UseMonospaceSpacing
				? $"<mspace=0.60em>{highlighted}</mspace>\u200b"
				: highlighted + "\u200b";
			ValueLabel.color = ScreenTheme.TextPrimary;
			ValueLabel.fontStyle = FontStyles.Normal;
		} else if (multi) {
			ValueLabel.richText = UseMonospaceSpacing;
			ValueLabel.text = UseMonospaceSpacing
				? $"<mspace=0.60em>{_value}</mspace>\u200b"
				: _value + "\u200b";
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
		CaretImage.enabled = !HasSelection;

		if (SelectionRect != null) {
			bool showSel = HasSelection && charCount > 0;
			SelectionRect.gameObject.SetActive(showSel);
			if (showSel) {
				int s0 = Mathf.Clamp(SelectionStart, 0, charCount);
				int s1 = Mathf.Clamp(SelectionEnd, s0, charCount);
				float x0 = s0 > 0 ? info.characterInfo[s0 - 1].xAdvance : 0f;
				float x1 = s1 > 0 ? info.characterInfo[s1 - 1].xAdvance : 0f;
				SelectionRect.anchorMin = new Vector2(0f, 0.15f);
				SelectionRect.anchorMax = new Vector2(0f, 0.85f);
				SelectionRect.pivot = new Vector2(0f, 0.5f);
				SelectionRect.anchoredPosition = new Vector2(x0 - _scrollOffsetX, 0f);
				SelectionRect.sizeDelta = new Vector2(Mathf.Max(2f, x1 - x0), 0f);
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
		_lastMaxScrollY = maxScroll;

		if (!focused) {
			_scrollOffsetY = Mathf.Clamp(_scrollOffsetY, 0f, maxScroll);
			labelRt.anchoredPosition = new Vector2(0f, _scrollOffsetY);
			OnScrollChanged?.Invoke(_scrollOffsetY);
			SyncVerticalScrollbar(viewportH, contentH, maxScroll);
			CaretImage.enabled = false;
			if (ActiveLineImage != null) ActiveLineImage.enabled = false;
			if (SelectionRect != null) SelectionRect.gameObject.SetActive(false);
			HideMultiSelectionRects(0);
			NotifyCaretLineChanged(-1);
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
		SyncVerticalScrollbar(viewportH, contentH, maxScroll);

		if (ActiveLineRect != null && ActiveLineImage != null) {
			ActiveLineImage.enabled = true;
			ActiveLineRect.anchorMin = new Vector2(0f, 1f);
			ActiveLineRect.anchorMax = new Vector2(1f, 1f);
			ActiveLineRect.pivot = new Vector2(0f, 1f);
			ActiveLineRect.anchoredPosition = new Vector2(0f, caretTopY + _scrollOffsetY);
			ActiveLineRect.sizeDelta = new Vector2(0f, caretHeight);
		}

		CaretRect.anchorMin = new Vector2(0f, 1f);
		CaretRect.anchorMax = new Vector2(0f, 1f);
		CaretRect.pivot = new Vector2(0f, 1f);
		CaretRect.anchoredPosition = new Vector2(caretX, caretTopY + _scrollOffsetY);
		CaretRect.sizeDelta = new Vector2(1.6f, caretHeight);
		CaretImage.enabled = !HasSelection;

		if (SelectionRect != null) SelectionRect.gameObject.SetActive(false);
		UpdateMultiLineSelectionHighlights(info);
		NotifyCaretLineChanged(ComputeCaretLineIndex());
	}

	private int ComputeCaretLineIndex() {
		int limit = Mathf.Clamp(_caretPos, 0, _value.Length);
		int line = 0;
		for (int i = 0; i < limit; i++) {
			if (_value[i] == '\n') line++;
		}
		return line;
	}

	private void NotifyCaretLineChanged(int lineIndex) {
		if (_lastReportedCaretLine == lineIndex) return;
		_lastReportedCaretLine = lineIndex;
		OnCaretLineChanged?.Invoke(lineIndex);
	}

	private void SyncVerticalScrollbar(float viewportH, float contentH, float maxScroll) {
		if (VerticalScrollbar == null) return;
		bool show = maxScroll > 1f;
		if (VerticalScrollbar.gameObject.activeSelf != show) {
			VerticalScrollbar.gameObject.SetActive(show);
			if (TextViewport != null) {
				TextViewport.offsetMax = new Vector2(show ? -16f : -8f, -6f);
			}
		}
		if (!show) return;
		_suppressScrollbarCallback = true;
		VerticalScrollbar.size = Mathf.Clamp(viewportH / Mathf.Max(1f, contentH), 0.08f, 1f);
		VerticalScrollbar.value = Mathf.Clamp01(1f - (_scrollOffsetY / maxScroll));
		_suppressScrollbarCallback = false;
	}

	private void UpdateMultiLineSelectionHighlights(TMP_TextInfo info) {
		if (!HasSelection || info == null || info.characterCount == 0 || info.lineCount == 0) {
			HideMultiSelectionRects(0);
			return;
		}

		int sStart = Mathf.Clamp(SelectionStart, 0, info.characterCount - 1);
		int sEnd = Mathf.Clamp(SelectionEnd, sStart, info.characterCount - 1);
		int firstLine = Mathf.Clamp(info.characterInfo[sStart].lineNumber, 0, info.lineCount - 1);
		int lastLine = Mathf.Clamp(info.characterInfo[sEnd].lineNumber, firstLine, info.lineCount - 1);
		float vpW = Mathf.Max(20f, TextViewport.rect.width);

		int used = 0;
		for (int lineIdx = firstLine; lineIdx <= lastLine; lineIdx++) {
			TMP_LineInfo line = info.lineInfo[lineIdx];
			float x0 = lineIdx == firstLine ? info.characterInfo[sStart].origin : 0f;
			float x1;
			if (lineIdx == lastLine) {
				x1 = sEnd < info.characterCount ? info.characterInfo[sEnd].origin : vpW;
				if (x1 <= x0 && sEnd > line.firstCharacterIndex) {
					x1 = info.characterInfo[Mathf.Clamp(sEnd - 1, 0, info.characterCount - 1)].xAdvance;
				}
			} else {
				x1 = vpW;
			}
			float w = Mathf.Max(4f, x1 - x0);
			float h = Mathf.Max(line.ascender - line.descender, ValueLabel.fontSize);

			RectTransform rt = GetOrCreateMultiSelectionRect(used++);
			rt.gameObject.SetActive(true);
			rt.anchorMin = new Vector2(0f, 1f);
			rt.anchorMax = new Vector2(0f, 1f);
			rt.pivot = new Vector2(0f, 1f);
			rt.anchoredPosition = new Vector2(x0, line.ascender + _scrollOffsetY);
			rt.sizeDelta = new Vector2(w, h);
		}
		HideMultiSelectionRects(used);
	}

	private RectTransform GetOrCreateMultiSelectionRect(int index) {
		while (_multiSelectionRects.Count <= index) {
			GameObject go = UiPrimitives.CreateChild(TextViewport, $"SelLine_{_multiSelectionRects.Count}", typeof(RectTransform), typeof(UnityEngine.UI.Image));
			UiPrimitives.ConfigureSlicedImage(
				go.GetComponent<UnityEngine.UI.Image>(),
				ScreenAssets.FlatFill,
				UiTheme.WithAlpha(UiTheme.AccentOrange, 0.28f),
				raycastTarget: false
			);
			if (ValueLabel != null) {
				go.transform.SetSiblingIndex(ValueLabel.transform.GetSiblingIndex());
			}
			_multiSelectionRects.Add(go.GetComponent<RectTransform>());
		}
		return _multiSelectionRects[index];
	}

	private void HideMultiSelectionRects(int fromIndex) {
		for (int i = fromIndex; i < _multiSelectionRects.Count; i++) {
			if (_multiSelectionRects[i] != null && _multiSelectionRects[i].gameObject.activeSelf) {
				_multiSelectionRects[i].gameObject.SetActive(false);
			}
		}
	}
}
