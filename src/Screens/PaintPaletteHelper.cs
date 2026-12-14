// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using Assets.Scripts;
using Assets.Scripts.Objects;
using DLC;
using UnityEngine;

namespace Stationeers.UiKit;

/// <summary>
/// Resolves Stationeers vanilla paint swatches (<c>ColorType</c> 0..11) and Metallic Paints
/// DLC swatches for <see cref="ScreenInputBuilder.CreateColorSwatchStrip"/> and modal colour pickers.
/// </summary>
public static class PaintPaletteHelper {
	/// <summary>Fallback vanilla swatches ordered to match <c>ColorType</c> 0..11.</summary>
	public static readonly (string Name, Color Color)[] VanillaSwatches = {
		("Blue",   new Color(0.12f, 0.45f, 0.85f, 1f)), // 0
		("Grey",   new Color(0.46f, 0.50f, 0.54f, 1f)), // 1
		("Green",  new Color(0.18f, 0.62f, 0.27f, 1f)), // 2
		("Orange", new Color(0.92f, 0.46f, 0.10f, 1f)), // 3
		("Red",    new Color(0.84f, 0.18f, 0.18f, 1f)), // 4
		("Yellow", new Color(0.94f, 0.78f, 0.14f, 1f)), // 5
		("White",  new Color(0.92f, 0.94f, 0.96f, 1f)), // 6
		("Black",  new Color(0.11f, 0.13f, 0.16f, 1f)), // 7
		("Brown",  new Color(0.48f, 0.30f, 0.18f, 1f)), // 8
		("Khaki",  new Color(0.72f, 0.66f, 0.44f, 1f)), // 9
		("Pink",   new Color(0.85f, 0.24f, 0.52f, 1f)), // 10
		("Purple", new Color(0.54f, 0.22f, 0.70f, 1f))  // 11
	};

	/// <summary>Default swatch index (<c>ColorType.Blue</c>).</summary>
	public const int DefaultIndex = 0;

	/// <summary>Total number of valid colour indices (including DLC swatches so multiplayer peers always render them).</summary>
	public static int Count => GameManager.Instance != null && GameManager.ColorCount >= VanillaSwatches.Length
		? GameManager.ColorCount
		: VanillaSwatches.Length;

	/// <summary><c>true</c> when the local player owns the Metallic Paints DLC.</summary>
	public static bool HasMetallicPaintsDlc => (DLCManager.GetOwnedDLC() & DLCType.MetallicPaints) != 0;

	/// <summary>Number of colour swatches selectable by the local player in UI pickers.</summary>
	public static int SelectableCount => HasMetallicPaintsDlc ? Count : VanillaSwatches.Length;

	/// <summary>Returns <c>true</c> when <paramref name="index"/> maps to a valid vanilla or DLC paint colour.</summary>
	public static bool IsValid(int index) => index >= 0 && index < Count;

	/// <summary>Returns all colour swatches selectable by the local player in UI pickers.</summary>
	public static Color[] GetSelectableColors() {
		int count = SelectableCount;
		Color[] colors = new Color[count];
		for (int i = 0; i < count; i++) {
			colors[i] = GetColor(i);
		}
		return colors;
	}

	/// <summary>Resolves a vanilla or DLC paint colour by index, falling back to <see cref="DefaultIndex"/>.</summary>
	public static Color GetColor(int index) {
		int idx = IsValid(index) ? index : DefaultIndex;
		if (GameManager.IsValidColor(idx)) {
			ColorSwatch swatch = GameManager.GetColorSwatch(idx);
			if (swatch != null) {
				return swatch.Color;
			}
		}
		return VanillaSwatches[idx < VanillaSwatches.Length ? idx : DefaultIndex].Color;
	}
}
