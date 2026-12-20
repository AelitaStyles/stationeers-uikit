// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using Xunit;

namespace Stationeers.UiKit.Tests;

/// <summary>
/// Unit tests for <see cref="ScreenAspectClassifier"/> aspect-ratio bucketing and cover UV computation.
/// </summary>
public sealed class ScreenAspectClassifierTests {
	[Theory]
	[InlineData(400f, 400f, ScreenAspectLayout.Square)]
	[InlineData(800f, 400f, ScreenAspectLayout.Wide)]
	[InlineData(400f, 800f, ScreenAspectLayout.Tall)]
	[InlineData(540f, 400f, ScreenAspectLayout.Wide)]
	[InlineData(296f, 400f, ScreenAspectLayout.Tall)]
	[InlineData(0f, 400f, ScreenAspectLayout.Square)]
	[InlineData(float.NaN, 400f, ScreenAspectLayout.Square)]
	[InlineData(400f, float.PositiveInfinity, ScreenAspectLayout.Square)]
	public void Classify_BucketsDimensionsCorrectly(float width, float height, ScreenAspectLayout expected) {
		Assert.Equal(expected, ScreenAspectClassifier.Classify(width, height));
	}

	[Fact]
	public void ComputeCoverUv_MatchingAspect_ReturnsFullRect() {
		var (x, y, w, h) = ScreenAspectClassifier.ComputeCoverUv(1f, 1f);
		Assert.Equal(0f, x, precision: 5);
		Assert.Equal(0f, y, precision: 5);
		Assert.Equal(1f, w, precision: 5);
		Assert.Equal(1f, h, precision: 5);
	}

	[Fact]
	public void ComputeCoverUv_WiderTexture_CropsHorizontalEdgesSymmetrically() {
		var (x, y, w, h) = ScreenAspectClassifier.ComputeCoverUv(viewAspect: 1f, texAspect: 2f);
		Assert.Equal(0.25f, x, precision: 5);
		Assert.Equal(0f, y, precision: 5);
		Assert.Equal(0.5f, w, precision: 5);
		Assert.Equal(1f, h, precision: 5);
	}

	[Fact]
	public void ComputeCoverUv_TallerTexture_CropsVerticalEdgesSymmetrically() {
		var (x, y, w, h) = ScreenAspectClassifier.ComputeCoverUv(viewAspect: 2f, texAspect: 1f);
		Assert.Equal(0f, x, precision: 5);
		Assert.Equal(0.25f, y, precision: 5);
		Assert.Equal(1f, w, precision: 5);
		Assert.Equal(0.5f, h, precision: 5);
	}

	[Theory]
	[InlineData(0f, 1f)]
	[InlineData(1f, 0f)]
	[InlineData(float.NaN, 1f)]
	[InlineData(1f, float.PositiveInfinity)]
	public void ComputeCoverUv_InvalidInputs_ReturnsIdentityRect(float viewAspect, float texAspect) {
		Assert.Equal((0f, 0f, 1f, 1f), ScreenAspectClassifier.ComputeCoverUv(viewAspect, texAspect));
	}
}
