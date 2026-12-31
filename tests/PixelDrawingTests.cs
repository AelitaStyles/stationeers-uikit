// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using UnityEngine;
using Xunit;

namespace Stationeers.UiKit.Tests;

public class PixelDrawingTests {
	[Fact]
	public void Fill_PreservesAlphaChannelAcrossEntireBuffer() {
		Color32[] pixels = new Color32[16];
		Color semi = new(1f, 0.5f, 0f, 0.25f);
		PixelDrawing.Fill(pixels, semi);

		Color32 expected = semi;
		foreach (Color32 px in pixels) {
			Assert.Equal(expected, px);
		}

		PixelDrawing.Fill(pixels, Color.clear);
		foreach (Color32 px in pixels) {
			Assert.Equal(new Color32(0, 0, 0, 0), px);
		}
	}

	[Fact]
	public void FillRect_FillsClampedRegionWithOpaqueAlpha() {
		const int w = 6;
		const int h = 5;
		Color32[] pixels = new Color32[w * h];
		Color32 bg = new(10, 20, 30, 128);
		for (int i = 0; i < pixels.Length; i++) pixels[i] = bg;

		// Partially out-of-bounds rectangle should clamp cleanly without throwing.
		PixelDrawing.FillRect(pixels, w, h, -1, 1, 3, 3, new Color(1f, 0f, 0f, 0.2f));

		Color32 expectedFill = new(255, 0, 0, 255);
		for (int y = 0; y < h; y++) {
			for (int x = 0; x < w; x++) {
				bool inside = x >= 0 && x < 2 && y >= 1 && y < 4;
				Assert.Equal(inside ? expectedFill : bg, pixels[y * w + x]);
			}
		}
	}

	[Fact]
	public void FillRect_ZeroOrNegativeDimensions_LeavesBufferUntouched() {
		Color32[] pixels = new Color32[16];
		PixelDrawing.FillRect(pixels, 4, 4, 1, 1, 0, 2, Color.white);
		PixelDrawing.FillRect(pixels, 4, 4, 1, 1, 2, -3, Color.white);

		foreach (Color32 px in pixels) {
			Assert.Equal(new Color32(0, 0, 0, 0), px);
		}
	}

	[Fact]
	public void DrawGrid_NonPositiveStep_IsNoOp() {
		Color32[] pixels = new Color32[16];
		PixelDrawing.DrawGrid(pixels, 4, 4, 0, 0, 0, Color.white);
		PixelDrawing.DrawGrid(pixels, 4, 4, 0, 0, -2, Color.white);

		foreach (Color32 px in pixels) {
			Assert.Equal(new Color32(0, 0, 0, 0), px);
		}
	}

	[Fact]
	public void DrawGrid_AlignsToPositiveAndNegativeOrigins() {
		const int w = 6;
		const int h = 6;
		Color32[] pixels = new Color32[w * h];
		Color32 line = Color.white;

		// originX = -1, step = 3 => startX = 2 (columns 2, 5)
		// originY = 4, step = 3 => startY = 1 (rows 1, 4)
		PixelDrawing.DrawGrid(pixels, w, h, -1, 4, 3, Color.white);

		for (int y = 0; y < h; y++) {
			for (int x = 0; x < w; x++) {
				bool onGrid = (x == 2 || x == 5) || (y == 1 || y == 4);
				Assert.Equal(onGrid ? line : new Color32(0, 0, 0, 0), pixels[y * w + x]);
			}
		}
	}

	[Fact]
	public void BlendPixel_OpaqueDestination_LerpsRgbAndKeepsOpaqueAlpha() {
		Color32[] pixels = [new Color32(100, 0, 200, 255)];
		PixelDrawing.BlendPixel(pixels, 0, new Color(1f, 1f, 0f, 1f), 0.5f);

		// r = round(100*0.5 + 255*0.5) = round(177.5) = 178 (banker's rounding)
		// g = round(0 + 255*0.5) = round(127.5) = 128
		// b = round(200*0.5 + 0) = 100
		Assert.Equal(new Color32(178, 128, 100, 255), pixels[0]);
	}

	[Fact]
	public void BlendPixel_TransparentDestination_WritesSourceRgbAndScaledAlpha() {
		Color32[] pixels = [new Color32(0, 0, 0, 0)];
		PixelDrawing.BlendPixel(pixels, 0, new Color(0.2f, 0.4f, 0.8f, 0.5f), 1f);

		Assert.Equal(new Color32(51, 102, 204, 128), pixels[0]);
	}

	[Fact]
	public void BlendPixel_SemiTransparentDestination_AppliesPorterDuffSourceOver() {
		Color32[] pixels = [new Color32(0, 0, 255, 128)];
		// srcA = 0.5, dstA = 128/255 ≈ 0.50196
		// outA = 0.5 + dstA * 0.5 ≈ 0.75098 => byte 192 (or 191 depending on rounding: 0.75098*255 = 191.5 -> 192)
		PixelDrawing.BlendPixel(pixels, 0, new Color(1f, 0f, 0f, 1f), 0.5f);

		Assert.Equal(192, pixels[0].a);
		Assert.InRange(pixels[0].r, (byte)169, (byte)171);
		Assert.Equal(0, pixels[0].g);
		Assert.InRange(pixels[0].b, (byte)84, (byte)86);
	}

	[Fact]
	public void BlendPixel_NegligibleAlpha_LeavesDestinationUnchanged() {
		Color32 initial = new(42, 84, 126, 200);
		Color32[] pixels = [initial];
		PixelDrawing.BlendPixel(pixels, 0, new Color(1f, 1f, 1f, 0.001f), 1f);
		PixelDrawing.BlendPixel(pixels, 0, new Color(1f, 1f, 1f, 1f), 0f);

		Assert.Equal(initial, pixels[0]);
	}

	[Fact]
	public void DrawDisc_PaintsCentreAntiAliasedEdgeAndClampsBounds() {
		const int w = 16;
		const int h = 16;
		Color32[] pixels = new Color32[w * h];

		PixelDrawing.DrawDisc(pixels, w, h, 8f, 8f, 3f, Color.red);

		// Centre pixel (8,8) has dist = sqrt(0.5^2 + 0.5^2) ≈ 0.707 < 3.75 => full coverage
		Assert.Equal(new Color32(255, 0, 0, 255), pixels[8 * w + 8]);
		// Distant corner (0,0) untouched
		Assert.Equal(new Color32(0, 0, 0, 0), pixels[0]);

		// Edge pixel (11,8): dx = 3.5, dy = 0.5, dist ≈ 3.5355, cov ≈ 3.75 - 3.5355 ≈ 0.2145
		Color32 edge = pixels[8 * w + 11];
		Assert.InRange(edge.a, (byte)45, (byte)65);

		// Out-of-bounds disc should not throw
		PixelDrawing.DrawDisc(pixels, w, h, -1f, -1f, 2f, Color.blue);
		Assert.Equal(255, pixels[0].b);
	}

	[Fact]
	public void EraseDisc_PunchesTransparentHolePreservingRgbOnEdge() {
		const int w = 16;
		const int h = 16;
		Color32[] pixels = new Color32[w * h];
		PixelDrawing.Fill(pixels, new Color(0.2f, 0.6f, 0.8f, 1f));

		PixelDrawing.EraseDisc(pixels, w, h, 8f, 8f, 3f);

		// Centre fully erased
		Assert.Equal(new Color32(0, 0, 0, 0), pixels[8 * w + 8]);
		// Corner untouched
		Assert.Equal(new Color32(51, 153, 204, 255), pixels[0]);
		// Anti-aliased edge retains RGB with reduced alpha
		Color32 edge = pixels[8 * w + 11];
		Assert.Equal(51, edge.r);
		Assert.Equal(153, edge.g);
		Assert.Equal(204, edge.b);
		Assert.InRange(edge.a, (byte)190, (byte)215);
	}

	[Fact]
	public void DrawThickLine_PaintsSegmentAndZeroLengthCapSafely() {
		const int w = 16;
		const int h = 16;
		Color32[] pixels = new Color32[w * h];

		PixelDrawing.DrawThickLine(pixels, w, h, new Vector2(2f, 8f), new Vector2(13f, 8f), 1.5f, Color.green);

		Assert.Equal(new Color32(0, 255, 0, 255), pixels[8 * w + 2]);
		Assert.Equal(new Color32(0, 255, 0, 255), pixels[8 * w + 7]);
		Assert.Equal(new Color32(0, 255, 0, 255), pixels[8 * w + 13]);
		Assert.Equal(new Color32(0, 0, 0, 0), pixels[0]);

		// Degenerate zero-length segment (round cap) + out-of-bounds coordinates
		PixelDrawing.DrawThickLine(pixels, w, h, new Vector2(1f, 1f), new Vector2(1f, 1f), 1.5f, Color.blue);
		Assert.Equal(new Color32(0, 0, 255, 255), pixels[1 * w + 1]);
	}

	[Fact]
	public void RotateSquare90CW_MapsKnownCoordinatesWithoutMutatingSource() {
		// 2x2 bottom-up grid:
		// row 1 (top):    [C, D]
		// row 0 (bottom): [A, B]
		// 90 deg CW rotation:
		// row 1 (top):    [A, C]
		// row 0 (bottom): [B, D]
		Color32 a = new(1, 0, 0, 255);
		Color32 b = new(2, 0, 0, 255);
		Color32 c = new(3, 0, 0, 255);
		Color32 d = new(4, 0, 0, 255);
		Color32[] src = [a, b, c, d];
		Color32[] snapshot = (Color32[])src.Clone();

		Color32[] rotated = PixelDrawing.RotateSquare90CW(src, 2);

		Assert.Equal([b, d, a, c], rotated);
		Assert.Equal(snapshot, src);
	}

	[Theory]
	[InlineData(1)]
	[InlineData(2)]
	[InlineData(4)]
	[InlineData(5)]
	public void RotateSquare90CW_FourRotationsReturnOriginalBuffer(int size) {
		Color32[] original = new Color32[size * size];
		for (int i = 0; i < original.Length; i++) {
			original[i] = new Color32((byte)(i * 7 % 256), (byte)(i * 13 % 256), (byte)(i * 29 % 256), 255);
		}

		Color32[] current = original;
		for (int step = 0; step < 4; step++) {
			current = PixelDrawing.RotateSquare90CW(current, size);
		}

		Assert.Equal(original, current);
	}

	[Fact]
	public void DistanceToSegment_ComputesPerpendicularEndpointsAndDegenerateSegment() {
		Vector2 a = new(0f, 0f);
		Vector2 b = new(10f, 0f);

		Assert.Equal(3f, PixelDrawing.DistanceToSegment(new Vector2(5f, 3f), a, b), precision: 4);
		Assert.Equal(5f, PixelDrawing.DistanceToSegment(new Vector2(-3f, 4f), a, b), precision: 4);
		Assert.Equal(5f, PixelDrawing.DistanceToSegment(new Vector2(13f, -4f), a, b), precision: 4);
		Assert.Equal(5f, PixelDrawing.DistanceToSegment(new Vector2(3f, 4f), a, a), precision: 4);
	}

	[Fact]
	public void DrawRectOutline_DrawsOnlyBorderPixels() {
		Color32[] pixels = new Color32[16];
		PixelDrawing.DrawRectOutline(pixels, 4, 4, 0, 0, 4, 4, Color.white, thickness: 1);

		Assert.Equal(255, pixels[0].a);
		Assert.Equal(255, pixels[3].a);
		Assert.Equal(255, pixels[12].a);
		Assert.Equal(255, pixels[15].a);
		Assert.Equal(0, pixels[5].a);
		Assert.Equal(0, pixels[6].a);
		Assert.Equal(0, pixels[9].a);
		Assert.Equal(0, pixels[10].a);
	}
}
