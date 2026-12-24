// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Stationeers.UiKit;

/// <summary>
/// Internal visual refresh and single-line/multi-line caret and selection geometry renderer for
/// <see cref="ScreenInlineInput"/>.
/// </summary>
internal static class ScreenInlineInputGeometry {
	internal static void RefreshVisuals(ScreenInlineInput input) {
		if (input.ValueLabel == null) return;

		bool focused = input.IsFocused;
		bool multi = input.IsMultiLineMode;
		UpdateChromeAndViewport(input, focused, multi);
		ApplyLabelFormatting(input, focused, multi);
		UpdateCaretAndSelectionGeometry(input, focused, keepCaretInView: true);
	}

	internal static void UpdateCaretAndSelectionGeometry(ScreenInlineInput input, bool focused, bool keepCaretInView) {
		if (input.CaretRect == null || input.CaretImage == null || input.ValueLabel == null || input.TextViewport == null) {
			return;
		}

		if (input.IsMultiLineMode) {
			UpdateMultiLineGeometry(input, focused, keepCaretInView);
		} else {
			UpdateSingleLineGeometry(input, focused);
		}
	}

	internal static void ScrollMultiLineBy(ScreenInlineInput input, float deltaY) {
		if (input.TextViewport == null || input.ValueLabel == null) return;
		float viewportH = Mathf.Max(20f, input.TextViewport.rect.height);
		float contentH = Mathf.Max(viewportH, input.ValueLabel.preferredHeight + 8f);
		float maxScroll = Mathf.Max(0f, contentH - viewportH);
		input.ScrollOffsetYInternal = Mathf.Clamp(input.ScrollOffsetYInternal + deltaY, 0f, maxScroll);
		UpdateCaretAndSelectionGeometry(input, input.IsFocused, keepCaretInView: false);
	}

	private static void UpdateChromeAndViewport(ScreenInlineInput input, bool focused, bool multi) {
		if (input.FocusRing != null) {
			input.FocusRing.enabled = focused;
		}

		bool showClear = ShouldShowClearButton(input, focused, multi);
		if (input.ClearButtonObject != null) {
			input.ClearButtonObject.SetActive(showClear);
		}

		UpdateViewportInsets(input, multi, showClear);
	}

	private static bool ShouldShowClearButton(ScreenInlineInput input, bool focused, bool multi) =>
		!multi
		&& input.Value.Length > 0
		&& (input.AutoFocusOnPointerDown || focused || ScreenInputBuilder.PreferInlineInput);

	private static void UpdateViewportInsets(ScreenInlineInput input, bool multi, bool showClear) {
		if (input.TextViewport == null) return;
		float padY = multi ? 6f : 2f;
		bool hasScrollbar = multi && input.VerticalScrollbar != null && input.VerticalScrollbar.gameObject.activeSelf;
		float rightPad = ResolveViewportRightPadding(showClear, hasScrollbar);
		input.TextViewport.offsetMin = new Vector2(8f, padY);
		input.TextViewport.offsetMax = new Vector2(rightPad, -padY);
	}

	private static float ResolveViewportRightPadding(bool showClear, bool hasScrollbar) {
		if (showClear) return -24f;
		return hasScrollbar ? -16f : -8f;
	}

	private static void ApplyLabelFormatting(ScreenInlineInput input, bool focused, bool multi) {
		TextMeshProUGUI label = input.ValueLabel;
		label.parseCtrlCharacters = false;
		label.enableWordWrapping = multi && input.SyntaxHighlighter == null;
		label.alignment = multi ? TextAlignmentOptions.TopLeft : TextAlignmentOptions.MidlineLeft;
		if (multi) {
			label.lineSpacing = 12f;
		}

		if (input.Value.Length == 0 && !focused) {
			label.richText = false;
			label.text = input.Placeholder;
			label.color = ScreenTheme.TextMuted;
			label.fontStyle = FontStyles.Italic;
			return;
		}

		label.color = ScreenTheme.TextPrimary;
		label.fontStyle = FontStyles.Normal;
		if (multi) {
			ApplyMultiLineLabelText(input, label);
		} else {
			label.richText = false;
			label.text = input.Value;
		}
	}

	private static void ApplyMultiLineLabelText(ScreenInlineInput input, TextMeshProUGUI label) {
		if (input.Markdown) {
			label.richText = true;
			// Trailing zero-width space gives TMP a 1:1 characterInfo slot at index Value.Length even after '\n'.
			label.text = UiTextFormatter.FormatMarkdownInPlace(input.Value) + "\u200b";
			return;
		}
		if (input.SyntaxHighlighter != null) {
			label.richText = true;
			string highlighted = input.SyntaxHighlighter(input.Value);
			label.text = input.UseMonospaceSpacing ? $"<mspace=0.60em>{highlighted}</mspace>\u200b" : highlighted + "\u200b";
			return;
		}
		label.richText = input.UseMonospaceSpacing;
		label.text = input.UseMonospaceSpacing
			? $"<mspace=0.60em>{UiTextFormatter.EscapeRichText(input.Value)}</mspace>\u200b"
			: input.Value + "\u200b";
	}

	private static void UpdateSingleLineGeometry(ScreenInlineInput input, bool focused) {
		if (!focused) {
			input.CaretImage.enabled = false;
			if (input.SelectionRect != null) input.SelectionRect.gameObject.SetActive(false);
			input.ValueLabel.rectTransform.anchoredPosition = Vector2.zero;
			return;
		}

		input.ValueLabel.ForceMeshUpdate();
		TMP_TextInfo info = input.ValueLabel.textInfo;
		int charCount = Mathf.Min(input.Value.Length, info != null ? info.characterCount : 0);

		float caretX = ResolveSingleLineCaretX(info, input.CaretPosInternal, charCount);
		float totalAdvance = charCount > 0 ? info.characterInfo[charCount - 1].xAdvance : 0f;
		float viewportWidth = Mathf.Max(20f, input.TextViewport.rect.width);
		input.ScrollOffsetXInternal = ComputeSingleLineScrollX(input.ScrollOffsetXInternal, caretX, totalAdvance, viewportWidth);

		input.ValueLabel.rectTransform.anchoredPosition = new Vector2(-input.ScrollOffsetXInternal, 0f);
		input.CaretRect.anchorMin = new Vector2(0f, 0.18f);
		input.CaretRect.anchorMax = new Vector2(0f, 0.82f);
		input.CaretRect.pivot = new Vector2(0f, 0.5f);
		input.CaretRect.anchoredPosition = new Vector2(caretX - input.ScrollOffsetXInternal, 0f);
		input.CaretRect.sizeDelta = new Vector2(1.6f, 0f);
		input.CaretImage.enabled = !input.HasSelectionInternal;

		UpdateSingleLineSelection(input, info, charCount);
	}

	private static float ResolveSingleLineCaretX(TMP_TextInfo info, int caretPos, int charCount) {
		if (caretPos <= 0 || charCount <= 0) return 0f;
		int idx = Mathf.Clamp(caretPos - 1, 0, charCount - 1);
		return info.characterInfo[idx].xAdvance;
	}

	private static float ComputeSingleLineScrollX(float scrollX, float caretX, float totalAdvance, float viewportWidth) {
		if (totalAdvance <= viewportWidth) return 0f;
		if (caretX - scrollX > viewportWidth - 4f) {
			return caretX - (viewportWidth - 4f);
		}
		if (caretX - scrollX < 0f) {
			return Mathf.Max(0f, caretX - 8f);
		}
		return scrollX;
	}

	private static void UpdateSingleLineSelection(ScreenInlineInput input, TMP_TextInfo info, int charCount) {
		if (input.SelectionRect == null) return;
		bool showSel = input.HasSelectionInternal && charCount > 0;
		input.SelectionRect.gameObject.SetActive(showSel);
		if (!showSel) return;

		int s0 = Mathf.Clamp(input.SelectionStartInternal, 0, charCount);
		int s1 = Mathf.Clamp(input.SelectionEndInternal, s0, charCount);
		float x0 = s0 > 0 ? info.characterInfo[s0 - 1].xAdvance : 0f;
		float x1 = s1 > 0 ? info.characterInfo[s1 - 1].xAdvance : 0f;
		input.SelectionRect.anchorMin = new Vector2(0f, 0.15f);
		input.SelectionRect.anchorMax = new Vector2(0f, 0.85f);
		input.SelectionRect.pivot = new Vector2(0f, 0.5f);
		input.SelectionRect.anchoredPosition = new Vector2(x0 - input.ScrollOffsetXInternal, 0f);
		input.SelectionRect.sizeDelta = new Vector2(Mathf.Max(2f, x1 - x0), 0f);
	}

	private static void UpdateMultiLineGeometry(ScreenInlineInput input, bool focused, bool keepCaretInView) {
		float viewportH = Mathf.Max(20f, input.TextViewport.rect.height);
		RectTransform labelRt = PrepareMultiLineLabelRect(input.ValueLabel, viewportH, out float contentH, out float maxScroll);
		input.LastMaxScrollYInternal = maxScroll;

		if (!focused) {
			ApplyUnfocusedMultiLineState(input, labelRt, viewportH, contentH, maxScroll);
			return;
		}

		TMP_TextInfo info = input.ValueLabel.textInfo;
		SampleMultiLineCaret(info, input.CaretPosInternal, input.ValueLabel.fontSize, out float caretX, out float caretTopY, out float caretHeight);

		// In top-left coordinates, caretTopY is <= 0; distance down from top is -caretTopY.
		float distFromTop = Mathf.Max(0f, -caretTopY);
		if (keepCaretInView) {
			input.ScrollOffsetYInternal = KeepMultiLineCaretInView(input.ScrollOffsetYInternal, distFromTop, caretHeight, viewportH);
		}
		input.ScrollOffsetYInternal = Mathf.Clamp(input.ScrollOffsetYInternal, 0f, maxScroll);

		labelRt.anchoredPosition = new Vector2(0f, input.ScrollOffsetYInternal);
		input.NotifyScrollOffsetIfChangedInternal(input.ScrollOffsetYInternal);
		SyncVerticalScrollbar(input, viewportH, contentH, maxScroll);
		PositionActiveLineAndCaret(input, caretX, caretTopY, caretHeight);

		if (input.SelectionRect != null) input.SelectionRect.gameObject.SetActive(false);
		UpdateMultiLineSelectionHighlights(input, info);
		input.NotifyCaretLineChangedInternal(input.ComputeCaretLineIndexInternal());
	}

	private static RectTransform PrepareMultiLineLabelRect(
		TextMeshProUGUI valueLabel,
		float viewportH,
		out float contentH,
		out float maxScroll
	) {
		RectTransform labelRt = valueLabel.rectTransform;
		labelRt.anchorMin = new Vector2(0f, 1f);
		labelRt.anchorMax = new Vector2(1f, 1f);
		labelRt.pivot = new Vector2(0f, 1f);
		labelRt.offsetMin = new Vector2(0f, labelRt.offsetMin.y);
		labelRt.offsetMax = new Vector2(0f, labelRt.offsetMax.y);

		valueLabel.ForceMeshUpdate();
		contentH = Mathf.Max(viewportH, valueLabel.preferredHeight + 8f);
		labelRt.sizeDelta = new Vector2(0f, contentH);
		maxScroll = Mathf.Max(0f, contentH - viewportH);
		return labelRt;
	}

	private static void ApplyUnfocusedMultiLineState(
		ScreenInlineInput input,
		RectTransform labelRt,
		float viewportH,
		float contentH,
		float maxScroll
	) {
		input.ScrollOffsetYInternal = Mathf.Clamp(input.ScrollOffsetYInternal, 0f, maxScroll);
		labelRt.anchoredPosition = new Vector2(0f, input.ScrollOffsetYInternal);
		input.NotifyScrollOffsetIfChangedInternal(input.ScrollOffsetYInternal);
		SyncVerticalScrollbar(input, viewportH, contentH, maxScroll);
		input.CaretImage.enabled = false;
		if (input.ActiveLineImage != null) input.ActiveLineImage.enabled = false;
		if (input.SelectionRect != null) input.SelectionRect.gameObject.SetActive(false);
		HideMultiSelectionRects(input.MultiSelectionRectsInternal, 0);
		input.NotifyCaretLineChangedInternal(-1);
	}

	private static void SampleMultiLineCaret(
		TMP_TextInfo info,
		int caretPos,
		float fontSize,
		out float caretX,
		out float caretTopY,
		out float caretHeight
	) {
		caretX = 0f;
		caretTopY = 0f;
		caretHeight = fontSize * 1.15f;
		if (info == null || info.characterCount == 0 || info.lineCount == 0) return;

		int idx = Mathf.Clamp(caretPos, 0, info.characterCount - 1);
		TMP_CharacterInfo ci = info.characterInfo[idx];
		int lineIdx = Mathf.Clamp(ci.lineNumber, 0, info.lineCount - 1);
		TMP_LineInfo line = info.lineInfo[lineIdx];

		caretX = ci.origin;
		caretTopY = line.ascender;
		caretHeight = Mathf.Max(line.ascender - line.descender, fontSize);
	}

	private static float KeepMultiLineCaretInView(float scrollY, float distFromTop, float caretHeight, float viewportH) {
		if (distFromTop < scrollY) {
			return distFromTop;
		}
		if (distFromTop + caretHeight > scrollY + viewportH - 4f) {
			return distFromTop + caretHeight - (viewportH - 4f);
		}
		return scrollY;
	}

	private static void PositionActiveLineAndCaret(ScreenInlineInput input, float caretX, float caretTopY, float caretHeight) {
		float scrollY = input.ScrollOffsetYInternal;
		if (input.ActiveLineRect != null && input.ActiveLineImage != null) {
			input.ActiveLineImage.enabled = true;
			input.ActiveLineRect.anchorMin = new Vector2(0f, 1f);
			input.ActiveLineRect.anchorMax = new Vector2(1f, 1f);
			input.ActiveLineRect.pivot = new Vector2(0f, 1f);
			input.ActiveLineRect.anchoredPosition = new Vector2(0f, caretTopY + scrollY);
			input.ActiveLineRect.sizeDelta = new Vector2(0f, caretHeight);
		}

		input.CaretRect.anchorMin = new Vector2(0f, 1f);
		input.CaretRect.anchorMax = new Vector2(0f, 1f);
		input.CaretRect.pivot = new Vector2(0f, 1f);
		input.CaretRect.anchoredPosition = new Vector2(caretX, caretTopY + scrollY);
		input.CaretRect.sizeDelta = new Vector2(1.6f, caretHeight);
		input.CaretImage.enabled = !input.HasSelectionInternal;
	}

	private static void SyncVerticalScrollbar(ScreenInlineInput input, float viewportH, float contentH, float maxScroll) {
		if (input.VerticalScrollbar == null) return;
		bool show = maxScroll > 1f;
		if (input.VerticalScrollbar.gameObject.activeSelf != show) {
			input.VerticalScrollbar.gameObject.SetActive(show);
			if (input.TextViewport != null) {
				input.TextViewport.offsetMax = new Vector2(show ? -16f : -8f, -6f);
			}
		}
		if (!show) return;
		input.SuppressScrollbarCallbackInternal = true;
		input.VerticalScrollbar.size = Mathf.Clamp(viewportH / Mathf.Max(1f, contentH), 0.08f, 1f);
		input.VerticalScrollbar.value = Mathf.Clamp01(1f - (input.ScrollOffsetYInternal / maxScroll));
		input.SuppressScrollbarCallbackInternal = false;
	}

	private static void UpdateMultiLineSelectionHighlights(ScreenInlineInput input, TMP_TextInfo info) {
		List<RectTransform> rects = input.MultiSelectionRectsInternal;
		if (!input.HasSelectionInternal || info == null || info.characterCount == 0 || info.lineCount == 0) {
			HideMultiSelectionRects(rects, 0);
			return;
		}

		int sStart = Mathf.Clamp(input.SelectionStartInternal, 0, info.characterCount - 1);
		int sEnd = Mathf.Clamp(input.SelectionEndInternal, sStart, info.characterCount - 1);
		int firstLine = Mathf.Clamp(info.characterInfo[sStart].lineNumber, 0, info.lineCount - 1);
		int lastLine = Mathf.Clamp(info.characterInfo[sEnd].lineNumber, firstLine, info.lineCount - 1);
		float vpW = Mathf.Max(20f, input.TextViewport.rect.width);

		int used = 0;
		for (int lineIdx = firstLine; lineIdx <= lastLine; lineIdx++) {
			TMP_LineInfo line = info.lineInfo[lineIdx];
			float x0 = lineIdx == firstLine ? info.characterInfo[sStart].origin : 0f;
			float x1 = ComputeSelectionLineEndX(info, line, lineIdx == lastLine, sEnd, x0, vpW);
			float w = Mathf.Max(4f, x1 - x0);
			float h = Mathf.Max(line.ascender - line.descender, input.ValueLabel.fontSize);

			RectTransform rt = GetOrCreateMultiSelectionRect(input, used++);
			rt.gameObject.SetActive(true);
			rt.anchorMin = new Vector2(0f, 1f);
			rt.anchorMax = new Vector2(0f, 1f);
			rt.pivot = new Vector2(0f, 1f);
			rt.anchoredPosition = new Vector2(x0, line.ascender + input.ScrollOffsetYInternal);
			rt.sizeDelta = new Vector2(w, h);
		}
		HideMultiSelectionRects(rects, used);
	}

	private static float ComputeSelectionLineEndX(
		TMP_TextInfo info,
		TMP_LineInfo line,
		bool isLastLine,
		int sEnd,
		float x0,
		float vpW
	) {
		if (!isLastLine) return vpW;
		float x1 = sEnd < info.characterCount ? info.characterInfo[sEnd].origin : vpW;
		if (x1 <= x0 && sEnd > line.firstCharacterIndex) {
			x1 = info.characterInfo[Mathf.Clamp(sEnd - 1, 0, info.characterCount - 1)].xAdvance;
		}
		return x1;
	}

	private static RectTransform GetOrCreateMultiSelectionRect(ScreenInlineInput input, int index) {
		List<RectTransform> rects = input.MultiSelectionRectsInternal;
		while (rects.Count <= index) {
			GameObject go = UiPrimitives.CreateChild(input.TextViewport, $"SelLine_{rects.Count}", typeof(RectTransform), typeof(Image));
			UiPrimitives.ConfigureSlicedImage(
				go.GetComponent<Image>(),
				ScreenAssets.FlatFill,
				UiTheme.WithAlpha(UiTheme.AccentOrange, 0.28f),
				raycastTarget: false
			);
			if (input.ValueLabel != null) {
				go.transform.SetSiblingIndex(input.ValueLabel.transform.GetSiblingIndex());
			}
			rects.Add(go.GetComponent<RectTransform>());
		}
		return rects[index];
	}

	private static void HideMultiSelectionRects(List<RectTransform> rects, int fromIndex) {
		for (int i = fromIndex; i < rects.Count; i++) {
			if (rects[i] != null && rects[i].gameObject.activeSelf) {
				rects[i].gameObject.SetActive(false);
			}
		}
	}
}
