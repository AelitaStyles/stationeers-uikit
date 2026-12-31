// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;

namespace Stationeers.UiKit;

/// <summary>Single Markdown task-list entry parsed from a note or document.</summary>
public readonly struct MarkdownChecklistItem {
	/// <summary>Zero-based line index inside the source Markdown text.</summary>
	public int LineIndex { get; }

	/// <summary>Whether the checklist item is currently marked complete.</summary>
	public bool IsChecked { get; }

	/// <summary>Display text following the checkbox token.</summary>
	public string Text { get; }

	/// <summary>Creates a parsed checklist item.</summary>
	public MarkdownChecklistItem(int lineIndex, bool isChecked, string text) {
		LineIndex = lineIndex;
		IsChecked = isChecked;
		Text = text ?? string.Empty;
	}
}

public static partial class UiTextFormatter {
	/// <summary>Parses all Markdown checklist items (<c>- [ ]</c> / <c>- [x]</c>) from <paramref name="markdown"/>.</summary>
	public static List<MarkdownChecklistItem> ParseChecklistItems(string markdown) {
		List<MarkdownChecklistItem> items = new();
		if (string.IsNullOrEmpty(markdown)) {
			return items;
		}
		string[] lines = markdown.Split('\n');
		for (int i = 0; i < lines.Length; i++) {
			string trimmed = lines[i].TrimEnd('\r').TrimStart();
			if (TryParseChecklistToken(trimmed, out bool isChecked, out string text)) {
				items.Add(new MarkdownChecklistItem(i, isChecked, text));
			}
		}
		return items;
	}

	/// <summary>
	/// Flips the checkbox token on <paramref name="lineIndex"/> (<c>[ ]</c> to <c>[x]</c> or vice versa)
	/// and returns the updated Markdown text, or the original text if the line is not a checklist item.
	/// </summary>
	public static string ToggleChecklistLine(string markdown, int lineIndex) {
		if (string.IsNullOrEmpty(markdown) || lineIndex < 0) {
			return markdown ?? string.Empty;
		}
		string[] lines = markdown.Split('\n');
		if (lineIndex >= lines.Length) {
			return markdown;
		}
		string updated = FlipChecklistLine(lines[lineIndex]);
		if (string.Equals(updated, lines[lineIndex], StringComparison.Ordinal)) {
			return markdown;
		}
		lines[lineIndex] = updated;
		return string.Join("\n", lines);
	}

	private static bool TryParseChecklistToken(string trimmedLine, out bool isChecked, out string text) {
		isChecked = false;
		text = string.Empty;
		if (trimmedLine.Length < 6) {
			return false;
		}
		char bullet = trimmedLine[0];
		if ((bullet != '-' && bullet != '*')
			|| trimmedLine[1] != ' '
			|| trimmedLine[2] != '['
			|| trimmedLine[4] != ']'
			|| trimmedLine[5] != ' ') {
			return false;
		}
		char state = trimmedLine[3];
		if (state == ' ') {
			isChecked = false;
			text = trimmedLine.Substring(6);
			return true;
		}
		if (state == 'x' || state == 'X') {
			isChecked = true;
			text = trimmedLine.Substring(6);
			return true;
		}
		return false;
	}

	private static string FlipChecklistLine(string line) {
		int lead = 0;
		while (lead < line.Length && (line[lead] == ' ' || line[lead] == '\t')) {
			lead++;
		}
		string trimmed = line.Substring(lead).TrimEnd('\r');
		if (!TryParseChecklistToken(trimmed, out bool isChecked, out _)) {
			return line;
		}
		int stateIdx = lead + 3;
		char replacement = isChecked ? ' ' : 'x';
		return line.Substring(0, stateIdx) + replacement + line.Substring(stateIdx + 1);
	}
}
