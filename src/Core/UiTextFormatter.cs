// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Text;
using UnityEngine;

namespace Stationeers.UiKit;

/// <summary>
/// Converts lightweight markdown syntax (<c># Heading</c>, <c>## Subheading</c>, <c>- bullet</c>,
/// <c>**bold**</c>, and <c>*italic*</c>) into TextMeshPro rich text markup.
/// </summary>
public static partial class UiTextFormatter {
	private static readonly string SyntaxTag = $"<color=#{ColorUtility.ToHtmlStringRGB(UiTheme.MarkdownSyntax)}>";
	private static readonly string BulletTag = $"<color=#{ColorUtility.ToHtmlStringRGB(UiTheme.AccentOrange)}>";

	/// <summary>
	/// Formats plain or markdown-lite text into TextMeshPro rich text tags for display
	/// (strips markdown punctuation such as <c># </c> and <c>**</c>, and escapes raw <c>&lt;</c>).
	/// </summary>
	public static string FormatMarkdown(string input) {
		if (string.IsNullOrEmpty(input)) {
			return string.Empty;
		}

		string normalized = input.Replace("\r\n", "\n").Replace('\r', '\n');
		string[] lines = normalized.Split('\n');
		StringBuilder sb = new(normalized.Length + 32);

		for (int i = 0; i < lines.Length; i++) {
			if (i > 0) sb.Append('\n');
			string line = lines[i];

			if (line.StartsWith("### ")) {
				sb.Append("<size=108%><b>");
				AppendInline(sb, line.Substring(4), inPlace: false);
				sb.Append("</b></size>");
			} else if (line.StartsWith("## ")) {
				sb.Append("<size=118%><b>");
				AppendInline(sb, line.Substring(3), inPlace: false);
				sb.Append("</b></size>");
			} else if (line.StartsWith("# ")) {
				sb.Append("<size=135%><b>");
				AppendInline(sb, line.Substring(2), inPlace: false);
				sb.Append("</b></size>");
			} else if (line.StartsWith("- ") || line.StartsWith("* ")) {
				sb.Append("  \u2022 ");
				AppendInline(sb, line.Substring(2), inPlace: false);
			} else {
				AppendInline(sb, line, inPlace: false);
			}
		}

		return sb.ToString();
	}

	/// <summary>
	/// Formats markdown-lite text in-place for a live <see cref="TMPro.TMP_InputField"/>,
	/// preserving an exact 1-to-1 visible character count with <paramref name="input"/> so
	/// caret positioning, selection, and editing stay aligned with the formatted glyphs.
	/// </summary>
	public static string FormatMarkdownInPlace(string input) {
		if (string.IsNullOrEmpty(input)) {
			return string.Empty;
		}

		string[] lines = input.Split('\n');
		StringBuilder sb = new(input.Length + 64);

		for (int i = 0; i < lines.Length; i++) {
			if (i > 0) sb.Append('\n');
			string line = lines[i];
			bool hasCr = line.Length > 0 && line[line.Length - 1] == '\r';
			string content = hasCr ? line.Substring(0, line.Length - 1) : line;
			AppendLineInPlace(sb, content);
			if (hasCr) sb.Append('\r');
		}

		return sb.ToString();
	}

	private static void AppendLineInPlace(StringBuilder sb, string content) {
		if (content.StartsWith("### ")) {
			sb.Append("<size=112%><b>").Append(SyntaxTag).Append("###</color> ");
			AppendInline(sb, content.Substring(4), inPlace: true);
			sb.Append("</b></size>");
		} else if (content.StartsWith("## ")) {
			sb.Append("<size=125%><b>").Append(SyntaxTag).Append("##</color> ");
			AppendInline(sb, content.Substring(3), inPlace: true);
			sb.Append("</b></size>");
		} else if (content.StartsWith("# ")) {
			sb.Append("<size=145%><b>").Append(SyntaxTag).Append("#</color> ");
			AppendInline(sb, content.Substring(2), inPlace: true);
			sb.Append("</b></size>");
		} else if (content.StartsWith("- ") || content.StartsWith("* ")) {
			sb.Append(BulletTag).Append(content[0]).Append("</color> ");
			AppendInline(sb, content.Substring(2), inPlace: true);
		} else {
			AppendInline(sb, content, inPlace: true);
		}
	}

	/// <summary>
	/// Converts inline <c>**bold**</c> and <c>*italic*</c> spans into TMP tags, optionally retaining muted delimiters.
	/// </summary>
	private static void AppendInline(StringBuilder sb, string text, bool inPlace) {
		int len = text.Length;
		int pos = 0;
		while (pos < len) {
			if (TryAppendBold(sb, text, ref pos, inPlace) || TryAppendItalic(sb, text, ref pos, inPlace)) {
				continue;
			}
			AppendEscapedChar(sb, text[pos]);
			pos++;
		}
	}

	private static bool TryAppendBold(StringBuilder sb, string text, ref int pos, bool inPlace) {
		if (pos + 1 >= text.Length || text[pos] != '*' || text[pos + 1] != '*') {
			return false;
		}
		int close = text.IndexOf("**", pos + 2, StringComparison.Ordinal);
		if (close <= pos + 2) {
			return false;
		}
		if (inPlace) sb.Append(SyntaxTag).Append("**</color>");
		sb.Append("<b>");
		AppendEscaped(sb, text, pos + 2, close - (pos + 2));
		sb.Append("</b>");
		if (inPlace) sb.Append(SyntaxTag).Append("**</color>");
		pos = close + 2;
		return true;
	}

	private static bool TryAppendItalic(StringBuilder sb, string text, ref int pos, bool inPlace) {
		if (text[pos] != '*' || (pos + 1 < text.Length && text[pos + 1] == '*')) {
			return false;
		}
		int close = FindClosingSingleAsterisk(text, pos + 1);
		if (close <= pos + 1) {
			return false;
		}
		if (inPlace) sb.Append(SyntaxTag).Append("*</color>");
		sb.Append("<i>");
		AppendEscaped(sb, text, pos + 1, close - (pos + 1));
		sb.Append("</i>");
		if (inPlace) sb.Append(SyntaxTag).Append("*</color>");
		pos = close + 1;
		return true;
	}

	/// <summary>
	/// Finds the next standalone <c>*</c> delimiter (not part of <c>**</c>) starting at <paramref name="startIndex"/>.
	/// </summary>
	private static int FindClosingSingleAsterisk(string text, int startIndex) {
		int len = text.Length;
		for (int i = startIndex; i < len; i++) {
			if (text[i] != '*') continue;
			bool prevIsStar = i > startIndex && text[i - 1] == '*';
			bool nextIsStar = i + 1 < len && text[i + 1] == '*';
			if (!prevIsStar && !nextIsStar) {
				return i;
			}
		}
		return -1;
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
	private static void AppendEscaped(StringBuilder sb, string text, int start, int count) {
		for (int i = 0; i < count; i++) {
			AppendEscapedChar(sb, text[start + i]);
		}
	}

	/// <summary>
	/// Appends a single character, wrapping <c>&lt;</c> in <c>&lt;noparse&gt;</c> so user text cannot inject TMP tags.
	/// </summary>
	private static void AppendEscapedChar(StringBuilder sb, char c) {
		if (c == '<') {
			sb.Append("<noparse><</noparse>");
		} else {
			sb.Append(c);
		}
	}
}
