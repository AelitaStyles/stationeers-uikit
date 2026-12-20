// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;

namespace Stationeers.UiKit;

public static partial class UiTextFormatter {
	private const string NoParseCloseTag = "</noparse>";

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
}
