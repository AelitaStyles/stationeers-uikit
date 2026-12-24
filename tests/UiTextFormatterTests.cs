// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System.Text.RegularExpressions;
using Xunit;

namespace Stationeers.UiKit.Tests;

public class UiTextFormatterTests {
	private static readonly Regex TmpTagPattern = new(
		@"</?(?:b|i|size(?:=[^>]*)?|color(?:=[^>]*)?|noparse)>",
		RegexOptions.Compiled
	);

	private static string StripKnownTmpTags(string formatted) =>
		TmpTagPattern.Replace(formatted, string.Empty);

	[Fact]
	public void FormatMarkdown_NullOrEmpty_ReturnsEmpty() {
		Assert.Equal(string.Empty, UiTextFormatter.FormatMarkdown(null));
		Assert.Equal(string.Empty, UiTextFormatter.FormatMarkdown(string.Empty));
	}

	[Fact]
	public void FormatMarkdown_Headings_EmitExpectedSizeAndBoldTags() {
		Assert.Equal("<size=135%><b>Title</b></size>", UiTextFormatter.FormatMarkdown("# Title"));
		Assert.Equal("<size=118%><b>Section</b></size>", UiTextFormatter.FormatMarkdown("## Section"));
		Assert.Equal("<size=108%><b>Sub</b></size>", UiTextFormatter.FormatMarkdown("### Sub"));
	}

	[Theory]
	[InlineData("#NoSpace")]
	[InlineData("#### FourHashes")]
	[InlineData(" # Indented")]
	public void FormatMarkdown_NonHeadingPrefixes_RemainPlainText(string input) {
		Assert.Equal(input, UiTextFormatter.FormatMarkdown(input));
	}

	[Fact]
	public void FormatMarkdown_Bullets_ConvertDashAndStarToBulletGlyph() {
		Assert.Equal("  \u2022 First", UiTextFormatter.FormatMarkdown("- First"));
		Assert.Equal("  \u2022 Second", UiTextFormatter.FormatMarkdown("* Second"));
	}

	[Fact]
	public void FormatMarkdown_InlineBoldAndItalic_ConvertDelimiters() {
		Assert.Equal("Hello <b>world</b>!", UiTextFormatter.FormatMarkdown("Hello **world**!"));
		Assert.Equal("Hello <i>world</i>!", UiTextFormatter.FormatMarkdown("Hello *world*!"));
		Assert.Equal("<b>one</b> and <i>two</i>", UiTextFormatter.FormatMarkdown("**one** and *two*"));
	}

	[Fact]
	public void FormatMarkdown_EmptyOrUnclosedDelimiters_StayLiteral() {
		Assert.Equal("****", UiTextFormatter.FormatMarkdown("****"));
		Assert.Equal("**", UiTextFormatter.FormatMarkdown("**"));
		Assert.Equal("**unclosed", UiTextFormatter.FormatMarkdown("**unclosed"));
		Assert.Equal("*unclosed", UiTextFormatter.FormatMarkdown("*unclosed"));
		Assert.Equal("a * b", UiTextFormatter.FormatMarkdown("a * b"));
	}

	[Fact]
	public void FormatMarkdown_SingleItalic_SkipsDoubleAsterisksInsideSpan() {
		Assert.Equal("<i>a **b** c</i>", UiTextFormatter.FormatMarkdown("*a **b** c*"));
	}

	[Fact]
	public void FormatMarkdown_EscapesRawAngleBrackets_AgainstTmpInjection() {
		Assert.Equal(
			"<noparse><</noparse>color=red>alert<noparse><</noparse>/color>",
			UiTextFormatter.FormatMarkdown("<color=red>alert</color>")
		);
		Assert.Equal(
			"<b>x <noparse><</noparse> y</b>",
			UiTextFormatter.FormatMarkdown("**x < y**")
		);
		Assert.Equal(
			"<size=135%><b><noparse><</noparse>tag></b></size>",
			UiTextFormatter.FormatMarkdown("# <tag>")
		);
	}

	[Fact]
	public void FormatMarkdown_NormalisesLineEndings() {
		string formatted = UiTextFormatter.FormatMarkdown("# Top\r\n- **Item**\rPlain");
		Assert.Equal("<size=135%><b>Top</b></size>\n  \u2022 <b>Item</b>\nPlain", formatted);
	}

	[Fact]
	public void FormatMarkdownInPlace_NullOrEmpty_ReturnsEmpty() {
		Assert.Equal(string.Empty, UiTextFormatter.FormatMarkdownInPlace(null));
		Assert.Equal(string.Empty, UiTextFormatter.FormatMarkdownInPlace(string.Empty));
	}

	[Fact]
	public void FormatMarkdownInPlace_UsesExpectedThemeColourTags() {
		Assert.Equal(
			"<size=145%><b><color=#8892A6>#</color> Heading</b></size>",
			UiTextFormatter.FormatMarkdownInPlace("# Heading")
		);
		Assert.Equal(
			"<color=#F65D18>-</color> Bullet",
			UiTextFormatter.FormatMarkdownInPlace("- Bullet")
		);
		Assert.Equal(
			"<color=#8892A6>**</color><b>bold</b><color=#8892A6>**</color>",
			UiTextFormatter.FormatMarkdownInPlace("**bold**")
		);
		Assert.Equal(
			"<color=#8892A6>*</color><i>ital</i><color=#8892A6>*</color>",
			UiTextFormatter.FormatMarkdownInPlace("*ital*")
		);
	}

	[Theory]
	[InlineData("Plain text")]
	[InlineData("# H1\n## H2\n### H3")]
	[InlineData("- item one\n* item two")]
	[InlineData("**bold** and *italic* and **unclosed")]
	[InlineData("# **Bold** <tag> *italic*")]
	[InlineData("Line 1\r\n# Line 2\r\n- **Line 3**\r\n")]
	[InlineData("2 < 3 && 4 > 1")]
	public void FormatMarkdownInPlace_PreservesExactOneToOneVisibleCharacters(string input) {
		string formatted = UiTextFormatter.FormatMarkdownInPlace(input);
		Assert.Equal(input, StripKnownTmpTags(formatted));
	}

	[Fact]
	public void EscapeRichText_NullEmptyOrSafe_ReturnsUnchanged() {
		Assert.Equal(string.Empty, UiTextFormatter.EscapeRichText(null));
		Assert.Equal(string.Empty, UiTextFormatter.EscapeRichText(string.Empty));
		Assert.Equal("plain text > 0", UiTextFormatter.EscapeRichText("plain text > 0"));
	}

	[Fact]
	public void EscapeRichText_EscapesAngleBracketsPreservingVisibleCharacters() {
		string input = "a < b && <color=red>alert</color>";
		string escaped = UiTextFormatter.EscapeRichText(input);
		Assert.Equal("a <noparse><</noparse> b && <noparse><</noparse>color=red>alert<noparse><</noparse>/color>", escaped);
		Assert.Equal(input, StripKnownTmpTags(escaped));
	}

	[Fact]
	public void StripNoParseCloseTags_HandlesCaseInsensitiveAndNestedPayloads() {
		Assert.Equal(string.Empty, UiTextFormatter.StripNoParseCloseTags(null));
		Assert.Equal("safe", UiTextFormatter.StripNoParseCloseTags("safe"));
		Assert.Equal("a  b", UiTextFormatter.StripNoParseCloseTags("a </NoParse> b"));
		Assert.Equal("x", UiTextFormatter.StripNoParseCloseTags("</no</noparse>parse>x"));
	}

	[Fact]
	public void SanitiseNoParseSegment_TrimsStripsAndTruncatesWithEllipsis() {
		Assert.Equal(string.Empty, UiTextFormatter.SanitiseNoParseSegment(null));
		Assert.Equal("hello", UiTextFormatter.SanitiseNoParseSegment("  hel</NOPARSE>lo  "));
		Assert.Equal("abc...", UiTextFormatter.SanitiseNoParseSegment("  abcdefghi  ", maxLength: 6));
	}
}
