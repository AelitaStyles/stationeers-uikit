// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System.Text;
using UnityEngine;

namespace Stationeers.UiKit;

/// <summary>
/// Pure text-navigation and input-sanitisation helpers shared by <see cref="ScreenInlineInput"/>.
/// </summary>
internal static class ScreenInlineTextOps {
	/// <summary>
	/// Returns the character index of the start of the line containing <paramref name="pos"/>.
	/// </summary>
	public static int FindLineStart(string text, int pos) {
		int i = Mathf.Clamp(pos, 0, text.Length);
		while (i > 0 && text[i - 1] != '\n') i--;
		return i;
	}

	/// <summary>
	/// Returns the character index of the end of the line containing <paramref name="pos"/>.
	/// </summary>
	public static int FindLineEnd(string text, int pos) {
		int i = Mathf.Clamp(pos, 0, text.Length);
		while (i < text.Length && text[i] != '\n') i++;
		return i;
	}

	/// <summary>
	/// Returns the index of the previous word boundary to the left of <paramref name="pos"/>.
	/// </summary>
	public static int FindPrevWordBoundary(string text, int pos) {
		int i = Mathf.Clamp(pos, 0, text.Length);
		while (i > 0 && char.IsWhiteSpace(text[i - 1])) i--;
		while (i > 0 && !char.IsWhiteSpace(text[i - 1])) i--;
		return i;
	}

	/// <summary>
	/// Returns the index of the next word boundary to the right of <paramref name="pos"/>.
	/// </summary>
	public static int FindNextWordBoundary(string text, int pos) {
		int i = Mathf.Clamp(pos, 0, text.Length);
		while (i < text.Length && !char.IsWhiteSpace(text[i])) i++;
		while (i < text.Length && char.IsWhiteSpace(text[i])) i++;
		return i;
	}

	/// <summary>
	/// Normalises line endings and tabs, strips non-printable control characters,
	/// and clamps the result to <paramref name="maxLen"/> when positive.
	/// </summary>
	public static string Sanitise(string raw, int maxLen, bool allowNewlines) {
		if (string.IsNullOrEmpty(raw)) return string.Empty;

		StringBuilder sb = new(raw.Length);
		for (int i = 0; i < raw.Length; i++) {
			char c = raw[i];
			if (c == '\r') {
				if (i + 1 < raw.Length && raw[i + 1] == '\n') {
					i++;
				}
				sb.Append(allowNewlines ? '\n' : ' ');
			} else if (c == '\n') {
				sb.Append(allowNewlines ? '\n' : ' ');
			} else if (c == '\t') {
				sb.Append(allowNewlines ? "  " : " ");
			} else if (c >= ' ' && c != '\x7f') {
				sb.Append(c);
			}

			if (maxLen > 0 && sb.Length >= maxLen) {
				if (sb.Length > maxLen) {
					sb.Length = maxLen;
				}
				break;
			}
		}

		return sb.ToString();
	}
}
