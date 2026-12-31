// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System.Collections.Generic;
using Xunit;

namespace Stationeers.UiKit.Tests;

public sealed class StatusAndChecklistTests {
	[Fact]
	public void TimedStatusMessage_ExpiresAndClearsCleanly() {
		var status = new TimedStatusMessage();
		Assert.False(status.TryGetActive(10f, out _, out _));

		status.Set("Saved", nowSeconds: 10f, durationSeconds: 3f, isError: false);
		Assert.True(status.TryGetActive(12.5f, out string msg, out bool isErr));
		Assert.Equal("Saved", msg);
		Assert.False(isErr);

		Assert.False(status.TryGetActive(13f, out _, out _));

		status.Set("Error!", nowSeconds: 20f, durationSeconds: 5f, isError: true);
		Assert.True(status.TryGetActive(21f, out msg, out isErr));
		Assert.Equal("Error!", msg);
		Assert.True(isErr);
		status.Clear();
		Assert.False(status.IsActive(21f));
	}

	[Fact]
	public void UiTextFormatter_ParsesAndTogglesMarkdownChecklists() {
		const string doc = "# Tasks\n- [ ] Buy tea\n  * [x] Brew pot\nPlain line";
		List<MarkdownChecklistItem> items = UiTextFormatter.ParseChecklistItems(doc);

		Assert.Equal(2, items.Count);
		Assert.Equal(1, items[0].LineIndex);
		Assert.False(items[0].IsChecked);
		Assert.Equal("Buy tea", items[0].Text);

		Assert.Equal(2, items[1].LineIndex);
		Assert.True(items[1].IsChecked);
		Assert.Equal("Brew pot", items[1].Text);

		string toggled = UiTextFormatter.ToggleChecklistLine(doc, 1);
		Assert.Contains("- [x] Buy tea", toggled);
		string toggledBack = UiTextFormatter.ToggleChecklistLine(toggled, 2);
		Assert.Contains("  * [ ] Brew pot", toggledBack);
	}
}
