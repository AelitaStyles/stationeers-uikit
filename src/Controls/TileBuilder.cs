// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Stationeers.UiKit;

/// <summary>
/// Builds selectable icon tiles and rounded cover-fill picture preview tiles.
/// </summary>
public static class TileBuilder {
	private const string SelectionBorderName = "SelectionBorder";

	/// <summary>
	/// Creates a raised tile showing <paramref name="icon"/> fitted inside the tile,
	/// or an uppercase text label if <paramref name="icon"/> is <c>null</c>.
	/// </summary>
	public static Button CreateIcon(Transform parent, Texture2D icon, string fallbackLabel, Action onClick) {
		GameObject child = UiPrimitives.CreateChild(
			parent, $"Tile_{fallbackLabel}", typeof(RectTransform), typeof(Image), typeof(Button));

		Image background = UiPrimitives.ConfigureSlicedImage(
			child.GetComponent<Image>(), UiAssets.ButtonSurface, Color.white);

		Button button = UiPrimitives.ConfigureButton(
			child.GetComponent<Button>(), background, UiTheme.TileColors(selected: false), onClick);

		if (icon != null) {
			GameObject frame = UiPrimitives.CreateChild(child.transform, "IconFrame", typeof(RectTransform));
			RectTransform frameRect = frame.GetComponent<RectTransform>();
			frameRect.anchorMin = new Vector2(0.14f, 0.14f);
			frameRect.anchorMax = new Vector2(0.86f, 0.86f);
			frameRect.offsetMin = Vector2.zero;
			frameRect.offsetMax = Vector2.zero;

			GameObject iconObject = UiPrimitives.CreateChild(frame.transform, "Icon", typeof(RectTransform), typeof(RawImage));
			RawImage rawImage = iconObject.GetComponent<RawImage>();
			rawImage.texture = icon;
			rawImage.color = UiTheme.TextPrimary;
			rawImage.raycastTarget = false;

			AspectRatioFitter fitter = iconObject.AddComponent<AspectRatioFitter>();
			fitter.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
			fitter.aspectRatio = icon.height > 0 ? (float)icon.width / icon.height : 1f;
		} else {
			UiPrimitives.CreateCenteredLabel(
				child.transform,
				(fallbackLabel ?? string.Empty).ToUpperInvariant(),
				12f,
				UiTheme.TextMuted,
				style: FontStyles.Bold,
				characterSpacing: 0.5f
			);
		}

		AddSelectionBorder(child.transform);
		UiAudio.Attach(child);
		return button;
	}

	/// <summary>
	/// Creates a rounded edge-to-edge picture tile cropped to cover <paramref name="tileAspect"/> without distortion.
	/// </summary>
	public static (Button tile, RawImage preview) CreatePicture(
		Transform parent,
		Texture2D preview,
		float tileAspect,
		Action onClick
	) {
		// Fully qualify UnityEngine.UI.Mask to avoid collision with Assets.Scripts.Mask.
		GameObject child = UiPrimitives.CreateChild(
			parent, "PictureTile",
			typeof(RectTransform), typeof(Image), typeof(UnityEngine.UI.Mask), typeof(Button));

		Image maskImage = UiPrimitives.ConfigureSlicedImage(
			child.GetComponent<Image>(), UiAssets.RoundedMask, Color.white);
		child.GetComponent<UnityEngine.UI.Mask>().showMaskGraphic = true;

		Button button = UiPrimitives.ConfigureButton(
			child.GetComponent<Button>(), maskImage, UiTheme.PictureTileColors, onClick);

		GameObject previewObject = UiPrimitives.CreateChild(child.transform, "Preview", typeof(RectTransform), typeof(RawImage));
		UiPrimitives.StretchFull(previewObject.GetComponent<RectTransform>());

		RawImage rawImage = previewObject.GetComponent<RawImage>();
		rawImage.texture = preview;
		rawImage.color = Color.white;
		rawImage.raycastTarget = false;
		ApplyCoverUvRect(rawImage, preview, tileAspect);

		UiPrimitives.CreateStretchedImage(child.transform, "TileRim", UiAssets.TileRim, Color.white);
		AddSelectionBorder(child.transform);
		UiAudio.Attach(child);
		return (button, rawImage);
	}

	/// <summary>
	/// Sets <see cref="RawImage.uvRect"/> so <paramref name="texture"/> centre-crops to fill a container
	/// with the given width-to-height aspect ratio.
	/// </summary>
	public static void ApplyCoverUvRect(RawImage target, Texture texture, float containerAspect) {
		if (target == null) return;
		target.uvRect = texture == null
			? new Rect(0f, 0f, 1f, 1f)
			: ComputeCoverUvRect(texture.width, texture.height, containerAspect);
	}

	/// <summary>
	/// Toggles a tile's orange selection border and updates its colour block on icon tiles.
	/// </summary>
	public static void SetSelected(Button tile, bool selected) {
		if (tile == null) return;
		Transform border = tile.transform.Find(SelectionBorderName);
		if (border != null) {
			border.gameObject.SetActive(selected);
		}
		if (tile.GetComponent<UnityEngine.UI.Mask>() == null) {
			tile.colors = UiTheme.TileColors(selected);
		}
	}

	/// <summary>
	/// Computes a centred cover-crop UV rectangle matching <paramref name="containerAspect"/> without stretching.
	/// </summary>
	private static Rect ComputeCoverUvRect(int textureWidth, int textureHeight, float containerAspect) {
		if (textureWidth <= 0 || textureHeight <= 0 || !(containerAspect > 0.001f) || float.IsInfinity(containerAspect)) {
			return new Rect(0f, 0f, 1f, 1f);
		}

		float textureAspect = (float)textureWidth / textureHeight;
		if (textureAspect > containerAspect) {
			float uvWidth = containerAspect / textureAspect;
			return new Rect((1f - uvWidth) * 0.5f, 0f, uvWidth, 1f);
		}

		float uvHeight = textureAspect / containerAspect;
		return new Rect(0f, (1f - uvHeight) * 0.5f, 1f, uvHeight);
	}

	/// <summary>
	/// Adds a hidden 2 px orange selection outline overlay to <paramref name="tileTransform"/>.
	/// </summary>
	private static void AddSelectionBorder(Transform tileTransform) {
		Image border = UiPrimitives.CreateStretchedImage(
			tileTransform, SelectionBorderName, UiAssets.SelectionOutline, UiTheme.AccentOrange);
		border.gameObject.SetActive(false);
	}
}
