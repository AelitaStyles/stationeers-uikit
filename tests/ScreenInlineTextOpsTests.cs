// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using Xunit;

namespace Stationeers.UiKit.Tests;

public class ScreenInlineTextOpsTests {
	[Theory]
	[InlineData("", 0, 0)]
	[InlineData("", -5, 0)]
	[InlineData("", 5, 0)]
	[InlineData("hello", 0, 0)]
	[InlineData("hello", 3, 0)]
	[InlineData("hello", 5, 0)]
	[InlineData("hello", -10, 0)]
	[InlineData("hello", 99, 0)]
	[InlineData("one\ntwo\nthree", 0, 0)]
	[InlineData("one\ntwo\nthree", 3, 0)]
	[InlineData("one\ntwo\nthree", 4, 4)]
	[InlineData("one\ntwo\nthree", 6, 4)]
	[InlineData("one\ntwo\nthree", 7, 4)]
	[InlineData("one\ntwo\nthree", 8, 8)]
	[InlineData("one\ntwo\nthree", 13, 8)]
	[InlineData("a\n\nb", 2, 2)]
	[InlineData("a\n\nb", 3, 3)]
	[InlineData("trailing\n", 9, 9)]
	public void FindLineStart_ReturnsExpectedIndex(string text, int pos, int expected) {
		Assert.Equal(expected, ScreenInlineTextOps.FindLineStart(text, pos));
	}

	[Theory]
	[InlineData("", 0, 0)]
	[InlineData("", -5, 0)]
	[InlineData("", 5, 0)]
	[InlineData("hello", 0, 5)]
	[InlineData("hello", 3, 5)]
	[InlineData("hello", 5, 5)]
	[InlineData("hello", -10, 5)]
	[InlineData("hello", 99, 5)]
	[InlineData("one\ntwo\nthree", 0, 3)]
	[InlineData("one\ntwo\nthree", 3, 3)]
	[InlineData("one\ntwo\nthree", 4, 7)]
	[InlineData("one\ntwo\nthree", 7, 7)]
	[InlineData("one\ntwo\nthree", 8, 13)]
	[InlineData("one\ntwo\nthree", 13, 13)]
	[InlineData("a\n\nb", 2, 2)]
	[InlineData("a\n\nb", 3, 4)]
	[InlineData("trailing\n", 9, 9)]
	public void FindLineEnd_ReturnsExpectedIndex(string text, int pos, int expected) {
		Assert.Equal(expected, ScreenInlineTextOps.FindLineEnd(text, pos));
	}

	[Theory]
	[InlineData("", 0, 0)]
	[InlineData("   ", 3, 0)]
	[InlineData("   ", 1, 0)]
	[InlineData("hello", 0, 0)]
	[InlineData("hello", 3, 0)]
	[InlineData("hello", 5, 0)]
	[InlineData("hello", -4, 0)]
	[InlineData("hello", 50, 0)]
	[InlineData("alpha beta gamma", 16, 11)]
	[InlineData("alpha beta gamma", 13, 11)]
	[InlineData("alpha beta gamma", 11, 6)]
	[InlineData("alpha beta gamma", 10, 6)]
	[InlineData("alpha beta gamma", 6, 0)]
	[InlineData("  alpha   beta  ", 16, 10)]
	[InlineData("  alpha   beta  ", 10, 2)]
	[InlineData("  alpha   beta  ", 2, 0)]
	[InlineData("line1\n\tline2", 12, 7)]
	[InlineData("line1\n\tline2", 7, 0)]
	public void FindPrevWordBoundary_ReturnsExpectedIndex(string text, int pos, int expected) {
		Assert.Equal(expected, ScreenInlineTextOps.FindPrevWordBoundary(text, pos));
	}

	[Theory]
	[InlineData("", 0, 0)]
	[InlineData("   ", 0, 3)]
	[InlineData("   ", 1, 3)]
	[InlineData("hello", 0, 5)]
	[InlineData("hello", 2, 5)]
	[InlineData("hello", 5, 5)]
	[InlineData("hello", -4, 5)]
	[InlineData("hello", 50, 5)]
	[InlineData("alpha beta gamma", 0, 6)]
	[InlineData("alpha beta gamma", 3, 6)]
	[InlineData("alpha beta gamma", 5, 6)]
	[InlineData("alpha beta gamma", 6, 11)]
	[InlineData("alpha beta gamma", 11, 16)]
	[InlineData("  alpha   beta  ", 0, 2)]
	[InlineData("  alpha   beta  ", 2, 10)]
	[InlineData("  alpha   beta  ", 10, 16)]
	[InlineData("line1\n\tline2", 0, 7)]
	[InlineData("line1\n\tline2", 7, 12)]
	public void FindNextWordBoundary_ReturnsExpectedIndex(string text, int pos, int expected) {
		Assert.Equal(expected, ScreenInlineTextOps.FindNextWordBoundary(text, pos));
	}

	[Fact]
	public void Sanitise_NullOrEmpty_ReturnsEmpty() {
		Assert.Equal(string.Empty, ScreenInlineTextOps.Sanitise(null, 0, allowNewlines: true));
		Assert.Equal(string.Empty, ScreenInlineTextOps.Sanitise(string.Empty, 10, allowNewlines: false));
	}

	[Fact]
	public void Sanitise_NormalisesLineEndings_WhenNewlinesAllowed() {
		string result = ScreenInlineTextOps.Sanitise("a\r\nb\rc\nd\r\n\r\ne", 0, allowNewlines: true);
		Assert.Equal("a\nb\nc\nd\n\ne", result);
	}

	[Fact]
	public void Sanitise_ReplacesLineEndingsWithSpaces_WhenNewlinesDisallowed() {
		string result = ScreenInlineTextOps.Sanitise("a\r\nb\rc\nd", 0, allowNewlines: false);
		Assert.Equal("a b c d", result);
	}

	[Fact]
	public void Sanitise_ExpandsTabsAccordingToNewlineMode() {
		Assert.Equal("a  b", ScreenInlineTextOps.Sanitise("a\tb", 0, allowNewlines: true));
		Assert.Equal("a b", ScreenInlineTextOps.Sanitise("a\tb", 0, allowNewlines: false));
	}

	[Fact]
	public void Sanitise_StripsControlCharsAndDel_PreservesPrintableAndUnicode() {
		string raw = "\0\x01\x07\x1bHello\x7f £42 — café\x1f!";
		Assert.Equal("Hello £42 — café!", ScreenInlineTextOps.Sanitise(raw, 0, allowNewlines: true));
	}

	[Fact]
	public void Sanitise_ClampsToMaxLen_IncludingExpandedTabs() {
		Assert.Equal("abc", ScreenInlineTextOps.Sanitise("abcdef", 3, allowNewlines: true));
		Assert.Equal("ab ", ScreenInlineTextOps.Sanitise("ab\tcd", 3, allowNewlines: true));
		Assert.Equal("abcdef", ScreenInlineTextOps.Sanitise("abcdef", 0, allowNewlines: true));
		Assert.Equal("abcdef", ScreenInlineTextOps.Sanitise("abcdef", -1, allowNewlines: false));
	}
}
