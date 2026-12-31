// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Text;
using System.Text.RegularExpressions;

namespace Stationeers.UiKit;

public static partial class UiTextFormatter {
	private const string NoParseCloseTag = "</noparse>";
	private static readonly Regex RichTextTag = new("<.*?>", RegexOptions.Compiled, TimeSpan.FromMilliseconds(250));
	private static readonly Regex MultiWhitespace = new(@"\s+", RegexOptions.Compiled, TimeSpan.FromMilliseconds(250));

	/// <summary>Normalises CR/CRLF line endings and literal <c>\n</c> escapes to <c>\n</c>.</summary>
	public static string NormalizeNewlines(string text) {
		if (string.IsNullOrEmpty(text)) {
			return string.Empty;
		}
		return text.Replace("\r\n", "\n").Replace('\r', '\n').Replace("\\n", "\n");
	}

	/// <summary>Returns <c>true</c> if <paramref name="normalized"/> contains any Markdown heading line.</summary>
	public static bool HasMarkdownHeading(string normalized) {
		if (string.IsNullOrEmpty(normalized)) {
			return false;
		}
		string[] lines = normalized.Split('\n');
		for (int i = 0; i < lines.Length; i++) {
			if (IsHeadingLine(lines[i])) {
				return true;
			}
		}
		return false;
	}

	/// <summary>
	/// Returns <c>true</c> when <paramref name="raw"/> reads like a structured note or list
	/// (a heading with body lines beneath it, any bullet line, or three or more non-empty lines)
	/// and should left-align instead of centring.
	/// </summary>
	public static bool ShouldLeftAlignMarkdown(string raw) {
		string normalized = NormalizeNewlines(raw);
		if (string.IsNullOrEmpty(normalized)) {
			return false;
		}

		string[] lines = normalized.Split('\n');
		int nonEmpty = 0;
		bool hasHeading = false;
		bool hasBullet = false;

		for (int i = 0; i < lines.Length; i++) {
			string line = lines[i];
			if (string.IsNullOrWhiteSpace(line)) continue;
			nonEmpty++;
			if (IsHeadingLine(line)) {
				hasHeading = true;
			} else if (IsBulletLine(line)) {
				hasBullet = true;
			}
		}

		return hasBullet || nonEmpty >= 3 || (hasHeading && nonEmpty >= 2);
	}

	internal static bool IsHeadingLine(string line) =>
		line.StartsWith("# ", StringComparison.Ordinal)
		|| line.StartsWith("## ", StringComparison.Ordinal)
		|| line.StartsWith("### ", StringComparison.Ordinal);

	internal static bool IsBulletLine(string line) =>
		line.StartsWith("- ", StringComparison.Ordinal)
		|| line.StartsWith("* ", StringComparison.Ordinal);

	internal static bool NeedsHeadingTopGap(string[] rawLines, int index) =>
		index > 0
		&& index < rawLines.Length
		&& IsHeadingLine(rawLines[index])
		&& !string.IsNullOrWhiteSpace(rawLines[index - 1])
		&& !IsHeadingLine(rawLines[index - 1]);

	internal static bool NeedsHeadingBottomGap(string[] rawLines, int index) =>
		index >= 0
		&& index + 1 < rawLines.Length
		&& IsHeadingLine(rawLines[index])
		&& !string.IsNullOrWhiteSpace(rawLines[index + 1]);

	/// <summary>
	/// Strips Markdown syntax, rich-text tags, and newlines into a single-line plain summary
	/// optionally clamped to <paramref name="maxLength"/>.
	/// </summary>
	public static string StripMarkdown(string raw, int maxLength = 0) {
		string normalized = NormalizeNewlines(raw);
		if (string.IsNullOrEmpty(normalized)) {
			return string.Empty;
		}

		string noTags = RichTextTag.Replace(normalized, string.Empty);
		string[] lines = noTags.Split('\n');
		StringBuilder sb = new(noTags.Length);

		for (int i = 0; i < lines.Length; i++) {
			string line = StripMarkdownLinePrefix(lines[i].TrimStart()).Trim();
			if (line.Length == 0) continue;
			if (sb.Length > 0) sb.Append(' ');
			AppendStrippedMarkdownInline(sb, line);
		}

		string collapsed = MultiWhitespace.Replace(sb.ToString(), " ").Trim();
		if (maxLength > 0 && collapsed.Length > maxLength) {
			return collapsed.Substring(0, maxLength).TrimEnd();
		}
		return collapsed;
	}

	private static string StripMarkdownLinePrefix(string line) {
		if (line.StartsWith("### ", StringComparison.Ordinal)) return line.Substring(4);
		if (line.StartsWith("## ", StringComparison.Ordinal)) return line.Substring(3);
		if (line.StartsWith("# ", StringComparison.Ordinal)) return line.Substring(2);
		if (line.StartsWith("- ", StringComparison.Ordinal) || line.StartsWith("* ", StringComparison.Ordinal)) {
			return line.Substring(2);
		}
		return line;
	}

	private static void AppendStrippedMarkdownInline(StringBuilder sb, string text) {
		int len = text.Length;
		int pos = 0;
		while (pos < len) {
			if (TryStripBold(sb, text, ref pos) || TryStripItalic(sb, text, ref pos)) {
				continue;
			}
			sb.Append(text[pos]);
			pos++;
		}
	}

	private static bool TryStripBold(StringBuilder sb, string text, ref int pos) {
		if (pos + 1 >= text.Length || text[pos] != '*' || text[pos + 1] != '*') {
			return false;
		}
		int close = text.IndexOf("**", pos + 2, StringComparison.Ordinal);
		if (close <= pos + 2) {
			return false;
		}
		sb.Append(text, pos + 2, close - (pos + 2));
		pos = close + 2;
		return true;
	}

	private static bool TryStripItalic(StringBuilder sb, string text, ref int pos) {
		if (text[pos] != '*' || (pos + 1 < text.Length && text[pos + 1] == '*')) {
			return false;
		}
		int close = FindClosingAsterisk(text, pos + 1);
		if (close <= pos + 1) {
			return false;
		}
		sb.Append(text, pos + 1, close - (pos + 1));
		pos = close + 1;
		return true;
	}

	private static int FindClosingAsterisk(string text, int start) {
		for (int i = start; i < text.Length; i++) {
			if (text[i] != '*') continue;
			bool prevStar = i > start && text[i - 1] == '*';
			bool nextStar = i + 1 < text.Length && text[i + 1] == '*';
			if (!prevStar && !nextStar) {
				return i;
			}
		}
		return -1;
	}

	/// <summary>
	/// Strips all <c>&lt;/noparse&gt;</c> closing tags case-insensitively and iteratively so
	/// untrusted text cannot break out of a <c>&lt;noparse&gt;</c> span even via nested payloads.
	/// </summary>
	public static string StripNoParseCloseTags(string input) {
		if (string.IsNullOrEmpty(input)) {
			return string.Empty;
		}

		string current = input;
		while (true) {
			int idx = current.IndexOf(NoParseCloseTag, StringComparison.OrdinalIgnoreCase);
			if (idx < 0) {
				return current;
			}
			current = current.Remove(idx, NoParseCloseTag.Length);
		}
	}

	/// <summary>
	/// Trims, strips <c>&lt;/noparse&gt;</c> tags, and optionally truncates <paramref name="input"/>
	/// to <paramref name="maxLength"/> characters (including a trailing <c>...</c> ellipsis).
	/// </summary>
	public static string SanitiseNoParseSegment(string input, int maxLength = 0) {
		if (string.IsNullOrEmpty(input)) {
			return string.Empty;
		}

		string clean = StripNoParseCloseTags(input.Trim());
		if (maxLength >= 4 && clean.Length > maxLength) {
			clean = clean.Substring(0, maxLength - 3) + "...";
		}
		return clean;
	}

	/// <summary>
	/// Escapes literal <c>&lt;</c> characters in <paramref name="input"/> using <c>&lt;noparse&gt;</c>
	/// so user text renders safely inside rich-text TMP labels while preserving a 1-to-1 visible character count.
	/// </summary>
	public static string EscapeRichText(string input) {
		if (string.IsNullOrEmpty(input) || input.IndexOf('<') < 0) {
			return input ?? string.Empty;
		}

		StringBuilder sb = new(input.Length + 32);
		AppendEscaped(sb, input, 0, input.Length);
		return sb.ToString();
	}

	/// <summary>
	/// Appends a slice of <paramref name="text"/> while escaping literal <c>&lt;</c> characters for TMP.
	/// </summary>
	public static void AppendEscaped(StringBuilder sb, string text, int start, int count) {
		for (int i = 0; i < count; i++) {
			AppendEscapedChar(sb, text[start + i]);
		}
	}

	/// <summary>
	/// Appends a single character, wrapping <c>&lt;</c> in <c>&lt;noparse&gt;</c> so user text cannot inject TMP tags.
	/// </summary>
	public static void AppendEscapedChar(StringBuilder sb, char c) {
		if (c == '<') {
			sb.Append("<noparse><</noparse>");
		} else {
			sb.Append(c);
		}
	}
}
