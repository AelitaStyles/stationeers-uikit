// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;

namespace UnityEngine;

public struct Color : IEquatable<Color> {
	public float r;
	public float g;
	public float b;
	public float a;

	public Color(float r, float g, float b, float a) {
		this.r = r;
		this.g = g;
		this.b = b;
		this.a = a;
	}

	public Color(float r, float g, float b) : this(r, g, b, 1f) { }

	public static Color white => new(1f, 1f, 1f, 1f);
	public static Color black => new(0f, 0f, 0f, 1f);
	public static Color clear => new(0f, 0f, 0f, 0f);
	public static Color red => new(1f, 0f, 0f, 1f);
	public static Color green => new(0f, 1f, 0f, 1f);
	public static Color blue => new(0f, 0f, 1f, 1f);

	public static implicit operator Color32(Color c) => new(
		(byte)Mathf.RoundToInt(Mathf.Clamp01(c.r) * 255f),
		(byte)Mathf.RoundToInt(Mathf.Clamp01(c.g) * 255f),
		(byte)Mathf.RoundToInt(Mathf.Clamp01(c.b) * 255f),
		(byte)Mathf.RoundToInt(Mathf.Clamp01(c.a) * 255f)
	);

	public bool Equals(Color other) =>
		r.Equals(other.r) && g.Equals(other.g) && b.Equals(other.b) && a.Equals(other.a);

	public override bool Equals(object obj) => obj is Color other && Equals(other);
	public override int GetHashCode() => HashCode.Combine(r, g, b, a);
	public override string ToString() => $"RGBA({r:F3}, {g:F3}, {b:F3}, {a:F3})";
}

public struct Color32 : IEquatable<Color32> {
	public byte r;
	public byte g;
	public byte b;
	public byte a;

	public Color32(byte r, byte g, byte b, byte a) {
		this.r = r;
		this.g = g;
		this.b = b;
		this.a = a;
	}

	public bool Equals(Color32 other) =>
		r == other.r && g == other.g && b == other.b && a == other.a;

	public override bool Equals(object obj) => obj is Color32 other && Equals(other);
	public override int GetHashCode() => HashCode.Combine(r, g, b, a);
	public static bool operator ==(Color32 left, Color32 right) => left.Equals(right);
	public static bool operator !=(Color32 left, Color32 right) => !left.Equals(right);
	public override string ToString() => $"RGBA({r}, {g}, {b}, {a})";
}

public struct Vector2 : IEquatable<Vector2> {
	public float x;
	public float y;

	public Vector2(float x, float y) {
		this.x = x;
		this.y = y;
	}

	public float sqrMagnitude => x * x + y * y;

	public static float Dot(Vector2 lhs, Vector2 rhs) => lhs.x * rhs.x + lhs.y * rhs.y;

	public static float Distance(Vector2 a, Vector2 b) {
		float dx = a.x - b.x;
		float dy = a.y - b.y;
		return Mathf.Sqrt(dx * dx + dy * dy);
	}

	public static Vector2 operator +(Vector2 a, Vector2 b) => new(a.x + b.x, a.y + b.y);
	public static Vector2 operator -(Vector2 a, Vector2 b) => new(a.x - b.x, a.y - b.y);
	public static Vector2 operator *(Vector2 a, float d) => new(a.x * d, a.y * d);
	public static Vector2 operator *(float d, Vector2 a) => new(a.x * d, a.y * d);

	public bool Equals(Vector2 other) => x.Equals(other.x) && y.Equals(other.y);
	public override bool Equals(object obj) => obj is Vector2 other && Equals(other);
	public override int GetHashCode() => HashCode.Combine(x, y);
	public override string ToString() => $"({x:F3}, {y:F3})";
}

public static class Mathf {
	public static int Clamp(int value, int min, int max) =>
		value < min ? min : (value > max ? max : value);

	public static float Clamp01(float value) =>
		value < 0f ? 0f : (value > 1f ? 1f : value);

	public static int Max(int a, int b) => a > b ? a : b;
	public static float Max(float a, float b) => a > b ? a : b;
	public static int Min(int a, int b) => a < b ? a : b;
	public static float Min(float a, float b) => a < b ? a : b;
	public static int FloorToInt(float f) => (int)Math.Floor(f);
	public static int CeilToInt(float f) => (int)Math.Ceiling(f);
	public static int RoundToInt(float f) => (int)Math.Round(f);
	public static float Sqrt(float f) => (float)Math.Sqrt(f);
}

public static class ColorUtility {
	public static string ToHtmlStringRGB(Color color) {
		Color32 c = color;
		return $"{c.r:X2}{c.g:X2}{c.b:X2}";
	}
}
