// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using UnityEngine;

namespace Stationeers.UiKit;

/// <summary>
/// Generates 9-sliced panel, shadow, scroll-fade, and icon sprites procedurally at runtime.
/// </summary>
public static class ProceduralSprites {
	/// <summary>
	/// Creates a 9-sliced rounded rectangle with a flat fill and optional border.
	/// </summary>
	public static Sprite CreateRounded(int width, int height, int radius, int borderWidth, Color fill, Color border) =>
		CreateRoundedRect(width, height, radius, borderWidth, (_, _, _, _) => fill, (_, _, _, _) => border);

	/// <summary>
	/// Creates a 9-sliced transparent rounded rectangle with only an outer border.
	/// </summary>
	public static Sprite CreateHollowBorder(int width, int height, int radius, int thickness, Color border) =>
		CreateRounded(width, height, radius, thickness, Color.clear, border);

	/// <summary>
	/// Creates a 9-sliced rounded rectangle with a top-to-bottom linear gradient.
	/// </summary>
	public static Sprite CreateVerticalGradient(
		int width,
		int height,
		int radius,
		int borderWidth,
		Color topFill,
		Color bottomFill,
		Color border
	) => CreateRoundedRect(
		width, height, radius, borderWidth,
		(_, _, _, ny) => Color.Lerp(topFill, bottomFill, ny),
		(_, _, _, _) => border
	);

	/// <summary>
	/// Creates a 9-sliced rounded rectangle with Stationeers' top-left to bottom-right gradient (80% horizontal, 20% vertical).
	/// </summary>
	public static Sprite CreateDiagonalGradient(
		int width,
		int height,
		int radius,
		int borderWidth,
		Color topLeftFill,
		Color bottomRightFill,
		Color border
	) => CreateRoundedRect(
		width, height, radius, borderWidth,
		(_, _, nx, ny) => Color.Lerp(topLeftFill, bottomRightFill, Mathf.Clamp01(nx * 0.80f + ny * 0.20f)),
		(_, _, _, _) => border
	);

	/// <summary>
	/// Creates a 9-sliced recessed well with a subtle top-left inner shadow and bevelled rim.
	/// </summary>
	public static Sprite CreateRecessedSurface(
		int width,
		int height,
		int radius,
		Color topLeftFill,
		Color bottomRightFill
	) => CreateRoundedRect(
		width, height, radius, borderWidth: 1,
		fillAt: (x, y, nx, ny) => {
			Color fill = Color.Lerp(topLeftFill, bottomRightFill, Mathf.Clamp01(nx * 0.70f + ny * 0.30f));
			int distFromTop = (height - 1) - y;
			float topShadow = Mathf.Clamp01(1f - (distFromTop - 1f) / 3.5f) * 0.16f;
			float leftShadow = Mathf.Clamp01(1f - (x - 1f) / 3.0f) * 0.12f;
			float shade = Mathf.Clamp01(1f - Mathf.Max(topShadow, leftShadow));
			return new Color(fill.r * shade, fill.g * shade, fill.b * shade, fill.a);
		},
		borderAt: (_, _, nx, ny) =>
			Color.Lerp(UiTheme.RecessedTopRim, UiTheme.RecessedBottomRim, Mathf.Clamp01(nx * 0.45f + ny * 0.55f)),
		sliceOverride: Vector4.one * Mathf.Max(radius + 4, 2)
	);

	/// <summary>
	/// Creates a 9-sliced feathered black drop shadow whose inner corner radius matches a panel.
	/// </summary>
	public static Sprite CreateSoftShadow(int width, int height, int innerRadius, int feather) {
		ValidateDimensions(width, height);
		Color[] pixels = new Color[width * height];
		float totalRadius = innerRadius + feather;
		float safeFeather = Mathf.Max(1, feather);

		for (int y = 0; y < height; y++) {
			for (int x = 0; x < width; x++) {
				float distFromInner = RoundedCornerDistance(x, y, width, height, totalRadius);
				float distOutside = Mathf.Max(0f, distFromInner - innerRadius);
				float falloff = Mathf.Clamp01(1f - distOutside / safeFeather);
				pixels[y * width + x] = new Color(0f, 0f, 0f, falloff * falloff);
			}
		}

		int slice = innerRadius + feather + 1;
		return BakeSprite(width, height, pixels, new Vector4(slice, slice, slice, slice));
	}

	/// <summary>
	/// Creates a vertical edge-fade overlay used to hint at hidden scroll content.
	/// </summary>
	public static Sprite CreateVerticalFade(int width, int height, int radius, float maxAlpha, bool darkAtTop) {
		ValidateDimensions(width, height);
		Color[] pixels = new Color[width * height];
		float cornerRadius = radius;
		float invHeight = 1f / Mathf.Max(1, height - 1);

		for (int y = 0; y < height; y++) {
			float normY = y * invHeight;
			float edgeT = darkAtTop ? normY : (1f - normY);
			float alpha = Mathf.SmoothStep(0f, 1f, edgeT) * maxAlpha;
			float dy = darkAtTop
				? Mathf.Max(0f, y + 0.5f - (height - cornerRadius))
				: Mathf.Max(0f, cornerRadius - y - 0.5f);

			for (int x = 0; x < width; x++) {
				float dx = Mathf.Max(0f, Mathf.Max(cornerRadius - x - 0.5f, x + 0.5f - (width - cornerRadius)));
				float dist = Mathf.Sqrt(dx * dx + dy * dy);
				pixels[y * width + x] = dist > cornerRadius ? Color.clear : new Color(0.05f, 0.055f, 0.07f, alpha);
			}
		}

		int slice = radius + 2;
		return BakeSprite(width, height, pixels, new Vector4(slice, 0, slice, 0));
	}

	/// <summary>
	/// Creates an anti-aliased white checkmark icon sprite.
	/// </summary>
	public static Sprite CreateCheckmark(int size) {
		ValidateDimensions(size, size);
		Color[] pixels = new Color[size * size];
		Vector2 start = new(size * 0.20f, size * 0.44f);
		Vector2 corner = new(size * 0.42f, size * 0.20f);
		Vector2 end = new(size * 0.80f, size * 0.80f);
		float halfWidth = size * 0.095f;

		for (int y = 0; y < size; y++) {
			for (int x = 0; x < size; x++) {
				Vector2 point = new(x + 0.5f, y + 0.5f);
				float dist = Mathf.Min(DistanceToSegment(point, start, corner), DistanceToSegment(point, corner, end));
				float alpha = Mathf.Clamp01(1f - (dist - halfWidth) * 1.2f);
				pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
			}
		}

		return BakeSprite(size, size, pixels);
	}

	/// <summary>
	/// Creates an upward-pointing white triangle icon for step-scroll controls.
	/// </summary>
	public static Sprite CreateTriangleUp(int size) => CreateTriangle(size, vertical: true, pointPositive: true);

	/// <summary>
	/// Creates a downward-pointing white triangle icon for dropdown triggers and step-scroll controls.
	/// </summary>
	public static Sprite CreateTriangleDown(int size) => CreateTriangle(size, vertical: true, pointPositive: false);

	/// <summary>
	/// Creates a left-pointing white triangle icon for navigation back buttons.
	/// </summary>
	public static Sprite CreateTriangleLeft(int size) => CreateTriangle(size, vertical: false, pointPositive: false);

	/// <summary>
	/// Creates a right-pointing white triangle icon for navigation forward buttons.
	/// </summary>
	public static Sprite CreateTriangleRight(int size) => CreateTriangle(size, vertical: false, pointPositive: true);

	/// <summary>
	/// Creates a crisp white house silhouette icon for Home navigation buttons.
	/// </summary>
	public static Sprite CreateHome(int size) {
		ValidateDimensions(size, size);
		Color[] pixels = new Color[size * size];
		for (int y = 0; y < size; y++) {
			float ny = (y + 0.5f) / size;
			for (int x = 0; x < size; x++) {
				float nx = (x + 0.5f) / size;
				bool inRoof = ny >= 0.50f && ny <= 0.86f && Mathf.Abs(nx - 0.5f) <= (0.875f - ny) * 1.12f;
				bool inWalls = ny >= 0.16f && ny <= 0.52f && nx >= 0.22f && nx <= 0.78f;
				bool inDoor = ny >= 0.16f && ny <= 0.39f && nx >= 0.41f && nx <= 0.59f;
				pixels[y * size + x] = (inRoof || inWalls) && !inDoor ? Color.white : Color.clear;
			}
		}

		return BakeSprite(size, size, pixels);
	}

	/// <summary>
	/// Creates an anti-aliased white diagonal cross icon for clear and close buttons.
	/// </summary>
	public static Sprite CreateCross(int size) {
		ValidateDimensions(size, size);
		Color[] pixels = new Color[size * size];
		Vector2 a1 = new(size * 0.24f, size * 0.24f);
		Vector2 b1 = new(size * 0.76f, size * 0.76f);
		Vector2 a2 = new(size * 0.24f, size * 0.76f);
		Vector2 b2 = new(size * 0.76f, size * 0.24f);
		float halfWidth = size * 0.085f;

		for (int y = 0; y < size; y++) {
			for (int x = 0; x < size; x++) {
				Vector2 point = new(x + 0.5f, y + 0.5f);
				float dist = Mathf.Min(DistanceToSegment(point, a1, b1), DistanceToSegment(point, a2, b2));
				float alpha = Mathf.Clamp01(1f - (dist - halfWidth) * 1.2f);
				pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
			}
		}

		return BakeSprite(size, size, pixels);
	}

	/// <summary>
	/// Creates an anti-aliased white magnifying-glass icon for search inputs.
	/// </summary>
	public static Sprite CreateSearchIcon(int size = 32) {
		ValidateDimensions(size, size);
		Color[] pixels = new Color[size * size];
		float scale = size / 32f;
		Vector2 center = new(13f * scale, 19f * scale);
		float ringRadius = 7.5f * scale;
		float halfStroke = 1.45f * scale;
		Vector2 handleStart = new(18.5f * scale, 13.5f * scale);
		Vector2 handleEnd = new(26.8f * scale, 5.2f * scale);

		for (int y = 0; y < size; y++) {
			for (int x = 0; x < size; x++) {
				Vector2 point = new(x + 0.5f, y + 0.5f);
				float ringDist = Mathf.Abs(Vector2.Distance(point, center) - ringRadius);
				float handleDist = DistanceToSegment(point, handleStart, handleEnd);
				float dist = Mathf.Min(ringDist, handleDist);
				float alpha = Mathf.Clamp01(halfStroke + 0.7f - dist);
				pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
			}
		}

		return BakeSprite(size, size, pixels);
	}

	/// <summary>
	/// Creates an anti-aliased solid white circle sprite for badges and status indicators.
	/// </summary>
	public static Sprite CreateCircle(int size = 64) {
		ValidateDimensions(size, size);
		Color[] pixels = new Color[size * size];
		float half = size * 0.5f;
		float radius = half - 1f;

		for (int y = 0; y < size; y++) {
			float dy = (y + 0.5f) - half;
			for (int x = 0; x < size; x++) {
				float dx = (x + 0.5f) - half;
				float dist = Mathf.Sqrt(dx * dx + dy * dy);
				float alpha = Mathf.Clamp01(radius + 0.5f - dist);
				pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
			}
		}

		return BakeSprite(size, size, pixels);
	}

	/// <summary>
	/// Creates an anti-aliased hollow white circle ring sprite for pulsing pings and map markers.
	/// </summary>
	public static Sprite CreateCircleRing(int size = 96, float thickness = 4f) {
		ValidateDimensions(size, size);
		Color[] pixels = new Color[size * size];
		float half = size * 0.5f;
		float outerR = half - 1f;
		float innerR = Mathf.Max(0f, outerR - Mathf.Max(1f, thickness));

		for (int y = 0; y < size; y++) {
			float dy = (y + 0.5f) - half;
			for (int x = 0; x < size; x++) {
				float dx = (x + 0.5f) - half;
				float dist = Mathf.Sqrt(dx * dx + dy * dy);
				float outerCov = Mathf.Clamp01(outerR + 0.5f - dist);
				float innerCov = Mathf.Clamp01(dist - innerR + 0.5f);
				float alpha = Mathf.Min(outerCov, innerCov);
				pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
			}
		}

		return BakeSprite(size, size, pixels);
	}

	/// <summary>
	/// Creates a white trash-can icon sprite for delete buttons.
	/// </summary>
	public static Sprite CreateTrashCan(int size = 28) {
		ValidateDimensions(size, size);
		Color[] pixels = new Color[size * size];

		for (int y = 0; y < size; y++) {
			float ny = (y + 0.5f) / size; // 0 = bottom, 1 = top
			for (int x = 0; x < size; x++) {
				float nx = (x + 0.5f) / size;
				bool solid = false;

				// Top handle
				if (ny >= 0.80f && ny <= 0.88f && nx >= 0.38f && nx <= 0.62f) {
					solid = true;
				}
				// Lid bar
				if (ny >= 0.72f && ny <= 0.80f && nx >= 0.20f && nx <= 0.80f) {
					solid = true;
				}
				// Bin body (slightly tapered towards bottom)
				if (ny >= 0.14f && ny <= 0.67f) {
					float t = (ny - 0.14f) / (0.67f - 0.14f);
					float halfW = Mathf.Lerp(0.22f, 0.27f, t);
					float dx = Mathf.Abs(nx - 0.5f);
					if (dx <= halfW) {
						solid = true;
						// Two vertical interior cutouts for crisp readability
						bool inSlotY = ny >= 0.23f && ny <= 0.58f;
						bool inSlotX = (Mathf.Abs(nx - 0.41f) <= 0.032f) || (Mathf.Abs(nx - 0.59f) <= 0.032f);
						if (inSlotY && inSlotX) {
							solid = false;
						}
					}
				}

				pixels[y * size + x] = solid ? Color.white : Color.clear;
			}
		}

		return BakeSprite(size, size, pixels);
	}

	/// <summary>
	/// Creates a white desktop folder icon sprite, optionally with a centred plus cutout for "New Folder".
	/// </summary>
	public static Sprite CreateFolder(int size = 28, bool withPlus = false) {
		ValidateDimensions(size, size);
		Color[] pixels = new Color[size * size];

		for (int y = 0; y < size; y++) {
			float ny = (y + 0.5f) / size;
			for (int x = 0; x < size; x++) {
				float nx = (x + 0.5f) / size;
				bool solid = false;

				// Main folder pocket
				if (nx >= 0.11f && nx <= 0.89f && ny >= 0.17f && ny <= 0.69f) {
					solid = true;
				}
				// Top-left sloped tab
				float tabRight = 0.45f - (ny - 0.69f) * 0.60f;
				if (ny > 0.69f && ny <= 0.83f && nx >= 0.11f && nx <= tabRight) {
					solid = true;
				}
				// Subtle horizontal crease separating back flap from front pocket
				if (solid && ny >= 0.62f && ny <= 0.665f && nx >= 0.15f && nx <= 0.85f) {
					solid = false;
				}
				// Optional New Folder '+' cutout
				if (solid && withPlus) {
					bool vBar = Mathf.Abs(nx - 0.50f) <= 0.045f && ny >= 0.27f && ny <= 0.53f;
					bool hBar = Mathf.Abs(ny - 0.40f) <= 0.045f && nx >= 0.37f && nx <= 0.63f;
					if (vBar || hBar) {
						solid = false;
					}
				}

				pixels[y * size + x] = solid ? Color.white : Color.clear;
			}
		}

		return BakeSprite(size, size, pixels);
	}

	/// <summary>
	/// Creates a white document/script page icon sprite with a folded top-right corner and text-line cutouts.
	/// </summary>
	public static Sprite CreateDocument(int size = 28) {
		ValidateDimensions(size, size);
		Color[] pixels = new Color[size * size];

		for (int y = 0; y < size; y++) {
			float ny = (y + 0.5f) / size;
			for (int x = 0; x < size; x++) {
				float nx = (x + 0.5f) / size;
				bool solid = nx >= 0.20f && nx <= 0.80f && ny >= 0.12f && ny <= 0.88f;

				// Dog-ear diagonal cut on top-right
				if (solid && (nx - 0.58f) + (ny - 0.66f) > 0.22f) {
					solid = false;
				}
				// Dog-ear fold crease cutout
				if (solid && nx >= 0.55f && ny >= 0.63f) {
					bool creaseV = nx <= 0.60f;
					bool creaseH = ny <= 0.68f;
					if (creaseV || creaseH) {
						solid = false;
					}
				}
				// Two horizontal code-line cutouts
				if (solid && ny >= 0.44f && ny <= 0.50f && nx >= 0.30f && nx <= 0.70f) {
					solid = false;
				}
				if (solid && ny >= 0.28f && ny <= 0.34f && nx >= 0.30f && nx <= 0.58f) {
					solid = false;
				}

				pixels[y * size + x] = solid ? Color.white : Color.clear;
			}
		}

		return BakeSprite(size, size, pixels);
	}

	/// <summary>
	/// Creates an anti-aliased white upward arrow icon sprite for parent-folder navigation.
	/// </summary>
	public static Sprite CreateArrowUp(int size = 28) {
		ValidateDimensions(size, size);
		Color[] pixels = new Color[size * size];
		Vector2 tip = new(size * 0.50f, size * 0.82f);
		Vector2 basePt = new(size * 0.50f, size * 0.18f);
		Vector2 wingL = new(size * 0.24f, size * 0.55f);
		Vector2 wingR = new(size * 0.76f, size * 0.55f);
		float stroke = Mathf.Max(1.1f, size * 0.068f);

		for (int y = 0; y < size; y++) {
			for (int x = 0; x < size; x++) {
				Vector2 p = new(x + 0.5f, y + 0.5f);
				float d = Mathf.Min(
					DistanceToSegment(p, basePt, tip),
					Mathf.Min(DistanceToSegment(p, tip, wingL), DistanceToSegment(p, tip, wingR))
				);
				float alpha = Mathf.Clamp01(stroke - d + 0.6f);
				pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
			}
		}

		return BakeSprite(size, size, pixels);
	}

	/// <summary>
	/// Creates an anti-aliased white clock-face icon sprite for backup and history entries.
	/// </summary>
	public static Sprite CreateHistoryClock(int size = 28) {
		ValidateDimensions(size, size);
		Color[] pixels = new Color[size * size];
		Vector2 centre = new(size * 0.5f, size * 0.5f);
		Vector2 minHand = new(size * 0.5f, size * 0.72f);
		Vector2 hrHand = new(size * 0.66f, size * 0.40f);
		float ringR = size * 0.36f;
		float stroke = Mathf.Max(1.0f, size * 0.055f);

		for (int y = 0; y < size; y++) {
			for (int x = 0; x < size; x++) {
				Vector2 p = new(x + 0.5f, y + 0.5f);
				float dRing = Mathf.Abs(Vector2.Distance(p, centre) - ringR);
				float dHands = Mathf.Min(DistanceToSegment(p, centre, minHand), DistanceToSegment(p, centre, hrHand));
				float d = Mathf.Min(dRing, dHands);
				float alpha = Mathf.Clamp01(stroke - d + 0.6f);
				pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
			}
		}

		return BakeSprite(size, size, pixels);
	}

	/// <summary>
	/// Creates an anti-aliased white settings gear icon sprite for WorldSpace and modal buttons.
	/// </summary>
	public static Sprite CreateGear(int size = 28) {
		ValidateDimensions(size, size);
		Color[] pixels = new Color[size * size];
		float half = size * 0.5f;
		float outerR = size * 0.44f;
		float bodyR = size * 0.33f;
		float holeR = size * 0.145f;
		const int teeth = 8;

		for (int y = 0; y < size; y++) {
			float dy = (y + 0.5f) - half;
			for (int x = 0; x < size; x++) {
				float dx = (x + 0.5f) - half;
				float r = Mathf.Sqrt(dx * dx + dy * dy);
				float angle = Mathf.Atan2(dy, dx);
				float toothWave = Mathf.Cos(angle * teeth);
				float toothT = Mathf.Clamp01((toothWave - 0.15f) / 0.35f);
				float maxR = Mathf.Lerp(bodyR, outerR, toothT);

				float outerCov = Mathf.Clamp01(maxR - r + 0.65f);
				float innerCov = Mathf.Clamp01(r - holeR + 0.65f);
				float alpha = Mathf.Min(outerCov, innerCov);
				pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
			}
		}

		return BakeSprite(size, size, pixels);
	}

	/// <summary>
	/// Rasterises an anti-aliased white triangle pointing along the vertical or horizontal axis.
	/// </summary>
	private static Sprite CreateTriangle(int size, bool vertical, bool pointPositive) {
		ValidateDimensions(size, size);
		Color[] pixels = new Color[size * size];
		for (int y = 0; y < size; y++) {
			float ny = (y + 0.5f) / size;
			for (int x = 0; x < size; x++) {
				float nx = (x + 0.5f) / size;
				float along = vertical ? ny : nx;
				float across = Mathf.Abs((vertical ? nx : ny) - 0.5f);
				float t = pointPositive ? (0.82f - along) / 0.64f : (along - 0.18f) / 0.64f;
				float halfSpan = Mathf.Lerp(0f, 0.42f, Mathf.Clamp01(t));
				float dist = across - halfSpan;
				float alpha = (along >= 0.18f && along <= 0.82f)
					? Mathf.Clamp01(0.5f - dist * size * 0.8f)
					: 0f;
				pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
			}
		}

		return BakeSprite(size, size, pixels);
	}

	/// <summary>
	/// Rasterises a 9-sliced rounded rectangle with caller-supplied fill and border colour samplers.
	/// </summary>
	private static Sprite CreateRoundedRect(
		int width,
		int height,
		int radius,
		int borderWidth,
		Func<int, int, float, float, Color> fillAt,
		Func<int, int, float, float, Color> borderAt,
		Vector4? sliceOverride = null
	) {
		ValidateDimensions(width, height);
		Color[] pixels = new Color[width * height];
		float cornerRadius = radius;
		float invWidth = 1f / Mathf.Max(1, width - 1);
		float invHeight = 1f / Mathf.Max(1, height - 1);

		for (int y = 0; y < height; y++) {
			float ny = 1f - y * invHeight;
			for (int x = 0; x < width; x++) {
				float nx = x * invWidth;
				float dist = RoundedCornerDistance(x, y, width, height, cornerRadius);

				if (dist > cornerRadius + 0.5f) {
					pixels[y * width + x] = Color.clear;
				} else {
					Color pixel = IsOnRoundedBorder(x, y, width, height, cornerRadius, dist, borderWidth)
						? borderAt(x, y, nx, ny)
						: fillAt(x, y, nx, ny);
					float edgeAlpha = Mathf.Clamp01(cornerRadius + 0.5f - dist);
					pixels[y * width + x] = new Color(pixel.r, pixel.g, pixel.b, pixel.a * edgeAlpha);
				}
			}
		}

		int slice = Mathf.Max(Mathf.Max(radius + 1, borderWidth + 1), 2);
		Vector4 border = sliceOverride ?? new Vector4(slice, slice, slice, slice);
		return BakeSprite(width, height, pixels, border);
	}

	/// <summary>
	/// Returns the Euclidean distance from pixel <c>(x, y)</c> to the inner rounded-corner box.
	/// </summary>
	private static float RoundedCornerDistance(int x, int y, int width, int height, float radius) {
		float dx = Mathf.Max(0f, Mathf.Max(radius - x - 0.5f, x + 0.5f - (width - radius)));
		float dy = Mathf.Max(0f, Mathf.Max(radius - y - 0.5f, y + 0.5f - (height - radius)));
		return Mathf.Sqrt(dx * dx + dy * dy);
	}

	/// <summary>
	/// Returns <c>true</c> if pixel <c>(x, y)</c> lies inside the rounded rectangle's border stroke.
	/// </summary>
	private static bool IsOnRoundedBorder(int x, int y, int width, int height, float radius, float dist, int borderWidth) =>
		borderWidth > 0 && (
			dist > radius - borderWidth ||
			x < borderWidth ||
			y < borderWidth ||
			x >= width - borderWidth ||
			y >= height - borderWidth
		);

	/// <summary>
	/// Returns the shortest distance from <paramref name="point"/> to the line segment from <paramref name="start"/> to <paramref name="end"/>.
	/// </summary>
	private static float DistanceToSegment(Vector2 point, Vector2 start, Vector2 end) {
		Vector2 segment = end - start;
		float t = Mathf.Clamp01(Vector2.Dot(point - start, segment) / Mathf.Max(0.0001f, segment.sqrMagnitude));
		return Vector2.Distance(point, start + segment * t);
	}

	/// <summary>
	/// Creates a smooth radial white glow sprite fading to transparent at the edges,
	/// intended to be tinted as a subtle studio backlight behind dark icons.
	/// </summary>
	public static Sprite CreateRadialGlow(int size) {
		ValidateDimensions(size, size);
		Color[] pixels = new Color[size * size];
		float half = size * 0.5f;
		for (int y = 0; y < size; y++) {
			float dy = (y + 0.5f - half) / half;
			for (int x = 0; x < size; x++) {
				float dx = (x + 0.5f - half) / half;
				float d = Mathf.Sqrt(dx * dx + dy * dy);
				float t = Mathf.Clamp01(1f - d);
				// Gentle plateau at centre with smooth fade to zero at the edge so hollow icons stay balanced.
				float alpha = t * t * (3f - 2f * t);
				pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
			}
		}

		return BakeSprite(size, size, pixels);
	}

	/// <summary>
	/// Throws <see cref="ArgumentOutOfRangeException"/> if either sprite dimension is non-positive.
	/// </summary>
	private static void ValidateDimensions(int width, int height) {
		if (width <= 0) throw new ArgumentOutOfRangeException(nameof(width), "Sprite width must be positive.");
		if (height <= 0) throw new ArgumentOutOfRangeException(nameof(height), "Sprite height must be positive.");
	}

	/// <summary>
	/// Uploads <paramref name="pixels"/> to a non-readable, scene-persistent <see cref="Texture2D"/>.
	/// </summary>
	private static Texture2D BakeTexture(int width, int height, Color[] pixels, TextureWrapMode wrapMode) {
		Texture2D texture = new(width, height, TextureFormat.RGBA32, false) {
			hideFlags = HideFlags.HideAndDontSave,
			wrapMode = wrapMode,
			filterMode = FilterMode.Bilinear
		};
		texture.SetPixels(pixels);
		texture.Apply(false, true);
		return texture;
	}

	/// <summary>
	/// Bakes <paramref name="pixels"/> into a <see cref="Sprite"/> with an optional 9-slice border.
	/// </summary>
	private static Sprite BakeSprite(int width, int height, Color[] pixels, Vector4? border = null) {
		Texture2D texture = BakeTexture(width, height, pixels, TextureWrapMode.Clamp);
		Rect rect = new(0, 0, width, height);
		Vector2 pivot = new(0.5f, 0.5f);
		Sprite sprite = border.HasValue
			? Sprite.Create(texture, rect, pivot, 100f, 0, SpriteMeshType.FullRect, ClampBorder(border.Value, width, height))
			: Sprite.Create(texture, rect, pivot, 100f);
		sprite.hideFlags = HideFlags.HideAndDontSave;
		return sprite;
	}

	/// <summary>
	/// Clamps 9-slice border insets so opposing slices never overlap across the texture dimensions.
	/// </summary>
	private static Vector4 ClampBorder(Vector4 border, int width, int height) {
		float left = Mathf.Max(0f, border.x);
		float bottom = Mathf.Max(0f, border.y);
		float right = Mathf.Max(0f, border.z);
		float top = Mathf.Max(0f, border.w);

		if (left + right > width) {
			float scaleX = width / (left + right);
			left = Mathf.Floor(left * scaleX);
			right = Mathf.Floor(right * scaleX);
		}
		if (bottom + top > height) {
			float scaleY = height / (bottom + top);
			bottom = Mathf.Floor(bottom * scaleY);
			top = Mathf.Floor(top * scaleY);
		}
		return new Vector4(left, bottom, right, top);
	}
}
