// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using Assets.Scripts.Inventory;
using Assets.Scripts.Objects.Items;
using UnityEngine;
using UnityEngine.UI;

namespace Stationeers.UiKit;

/// <summary>
/// Helpers for hosting interactive WorldSpace UIKit screens inside handheld <see cref="Tablet"/>
/// cartridges: screen creation, non-destructive hiding of cloned vanilla cartridge UI children,
/// canvas sharpness setup, and Alt-click <see cref="GraphicRaycaster"/> toggling.
/// </summary>
public static class TabletScreenHost {
	/// <summary>
	/// Creates a WorldSpace UIKit screen inside <paramref name="parent"/> tailored for a handheld Tablet,
	/// including the matte LCD glass overlay.
	/// </summary>
	public static (GameObject root, RectTransform content) CreateScreen(
		Transform parent,
		string name = "TabletScreen",
		ScreenStyle style = ScreenStyle.Terminal,
		float referenceSize = 380f,
		ScreenScaleMode scaleMode = ScreenScaleMode.FitReference
	) {
		if (parent == null) {
			throw new ArgumentNullException(nameof(parent));
		}

		return ScreenBuilder.Create(
			name,
			style,
			referenceSize: referenceSize,
			parent: parent,
			scaleMode: scaleMode
		);
	}

	/// <summary>
	/// Mounts a WorldSpace UIKit screen directly onto <paramref name="cartridge"/>'s
	/// <see cref="Cartridge.RectTransform"/>, capturing and suppressing vanilla children so
	/// <see cref="Tablet.TransferScreen"/> manages parenting and visibility across cartridge swaps.
	/// </summary>
	public static (GameObject root, RectTransform content) CreateCartridgeScreen(
		Cartridge cartridge,
		string name,
		out SuppressedScreenState suppressed,
		ScreenStyle style = ScreenStyle.Terminal,
		float referenceSize = 380f
	) {
		suppressed = null;
		RectTransform host = cartridge != null ? cartridge.RectTransform : null;
		if (host == null) {
			return (null, null);
		}

		ConfigureCanvasSharpness(cartridge.Tablet);
		suppressed = SuppressedScreenState.CaptureAndSuppress(host.gameObject, name);

		(GameObject root, RectTransform content) = CreateScreen(
			host,
			name: name,
			style: style,
			referenceSize: referenceSize
		);
		UiPrimitives.StretchFull(root.GetComponent<RectTransform>());
		LayoutElement le = root.AddComponent<LayoutElement>();
		le.ignoreLayout = true;
		root.transform.SetAsLastSibling();
		return (root, content);
	}

	/// <summary>
	/// Hides existing child UI elements under <paramref name="rect"/> via <see cref="CanvasGroup"/>
	/// without destroying GameObjects, keeping serialised vanilla cartridge references intact.
	/// </summary>
	public static void SoftHideChildren(RectTransform rect) {
		if (rect == null) {
			return;
		}

		for (int i = 0; i < rect.childCount; i++) {
			Transform child = rect.GetChild(i);
			if (child == null) {
				continue;
			}

			CanvasGroup cg = child.GetComponent<CanvasGroup>();
			if (cg == null) {
				cg = child.gameObject.AddComponent<CanvasGroup>();
			}
			cg.alpha = 0f;
			cg.interactable = false;
			cg.blocksRaycasts = false;
		}
	}

	/// <summary>
	/// Locates the WorldSpace <see cref="Canvas"/> hosting <paramref name="screenRoot"/>.
	/// </summary>
	public static Canvas ResolveCanvas(GameObject screenRoot) {
		if (screenRoot == null) {
			return null;
		}
		Canvas canvas = screenRoot.GetComponentInParent<Canvas>();
		return canvas != null ? canvas : screenRoot.GetComponentInChildren<Canvas>(true);
	}

	/// <summary>
	/// Locates the WorldSpace <see cref="Canvas"/> hosting <paramref name="tablet"/>'s screen.
	/// </summary>
	public static Canvas ResolveCanvas(Tablet tablet) =>
		tablet != null ? ResolveCanvas(tablet.Screen) : null;

	/// <summary>
	/// Enables <see cref="AdditionalCanvasShaderChannels.TexCoord1"/> and sets a minimum
	/// <see cref="CanvasScaler.dynamicPixelsPerUnit"/> on <paramref name="canvas"/> so small handheld TMP glyphs stay crisp.
	/// </summary>
	public static void ConfigureCanvasSharpness(Canvas canvas, float minDynamicPixelsPerUnit = 4f) {
		if (UiPrimitives.IsHeadless || canvas == null) {
			return;
		}
		canvas.additionalShaderChannels |= AdditionalCanvasShaderChannels.TexCoord1;
		CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
		if (scaler != null && scaler.dynamicPixelsPerUnit < minDynamicPixelsPerUnit) {
			scaler.dynamicPixelsPerUnit = minDynamicPixelsPerUnit;
		}
	}

	/// <summary>
	/// Enables <see cref="AdditionalCanvasShaderChannels.TexCoord1"/> and sets a minimum
	/// <see cref="CanvasScaler.dynamicPixelsPerUnit"/> on <paramref name="tablet"/>'s WorldSpace
	/// canvas so small handheld TMP glyphs stay crisp.
	/// </summary>
	public static void ConfigureCanvasSharpness(Tablet tablet, float minDynamicPixelsPerUnit = 4f) =>
		ConfigureCanvasSharpness(ResolveCanvas(tablet), minDynamicPixelsPerUnit);

	/// <summary>
	/// Enables or disables a plain Unity <see cref="GraphicRaycaster"/> on any handheld WorldSpace screen
	/// (leaving Stationeers' <c>MyGraphicsRaycaster</c> untouched), configures canvas sharpness, binds
	/// <see cref="Canvas.worldCamera"/> via <see cref="HandheldInspectIk.BindWorldCamera"/>, and dismisses
	/// open dropdowns + restores <see cref="Camera.main"/> on exit.
	/// </summary>
	public static bool SetFreeCursorRaycasterEnabled(
		GameObject screenRoot,
		bool enabled,
		ref Canvas cachedCanvas,
		ref GraphicRaycaster cachedRaycaster,
		ref bool canvasConfigured,
		float minDynamicPixelsPerUnit = 4f
	) {
		if (UiPrimitives.IsHeadless) {
			return false;
		}
		if (!enabled) {
			DisableFreeCursorRaycaster(screenRoot, cachedCanvas, cachedRaycaster);
			return false;
		}

		if (cachedCanvas == null) {
			cachedCanvas = ResolveCanvas(screenRoot);
		}
		if (cachedCanvas == null) {
			return false;
		}

		if (!canvasConfigured) {
			ConfigureCanvasSharpness(cachedCanvas, minDynamicPixelsPerUnit);
			canvasConfigured = true;
		}

		HandheldInspectIk.BindWorldCamera(cachedCanvas);
		if (cachedRaycaster == null) {
			cachedRaycaster = FindOrAddPlainGraphicRaycaster(cachedCanvas);
		}
		if (!cachedRaycaster.enabled) {
			cachedRaycaster.enabled = true;
		}
		return true;
	}

	private static void DisableFreeCursorRaycaster(GameObject screenRoot, Canvas cachedCanvas, GraphicRaycaster cachedRaycaster) {
		if (screenRoot != null) {
			ScreenInputBuilder.DismissOpenDropdownsUnder(screenRoot.transform);
		}
		if (cachedRaycaster != null && cachedRaycaster.enabled) {
			cachedRaycaster.enabled = false;
		}
		if (cachedCanvas != null && Camera.main != null && cachedCanvas.worldCamera != Camera.main) {
			cachedCanvas.worldCamera = Camera.main;
		}
	}

	internal static GraphicRaycaster FindPlainGraphicRaycaster(GameObject target) {
		if (target == null) return null;
		GraphicRaycaster[] raycasters = target.GetComponents<GraphicRaycaster>();
		for (int i = 0; i < raycasters.Length; i++) {
			GraphicRaycaster candidate = raycasters[i];
			if (candidate != null && candidate.GetType() == typeof(GraphicRaycaster)) {
				return candidate;
			}
		}
		return null;
	}

	internal static bool HasEnabledPlainGraphicRaycaster(Canvas rootCanvas) {
		if (rootCanvas == null) return false;
		GraphicRaycaster plain = FindPlainGraphicRaycaster(rootCanvas.gameObject);
		return plain != null && plain.enabled;
	}

	internal static void SyncPlainGraphicRaycaster(GameObject target, bool enabled) {
		if (target == null) return;
		GraphicRaycaster plain = FindPlainGraphicRaycaster(target);
		if (enabled) {
			if (plain == null) {
				plain = target.AddComponent<GraphicRaycaster>();
			}
			if (!plain.enabled) {
				plain.enabled = true;
			}
		} else if (plain != null && plain.enabled) {
			plain.enabled = false;
		}
	}

	private static GraphicRaycaster FindOrAddPlainGraphicRaycaster(Canvas canvas) {
		GraphicRaycaster existing = FindPlainGraphicRaycaster(canvas.gameObject);
		return existing != null ? existing : canvas.gameObject.AddComponent<GraphicRaycaster>();
	}

	/// <summary>
	/// Enables or disables a plain <see cref="GraphicRaycaster"/> on <paramref name="tablet"/>'s WorldSpace
	/// canvas for pointer interaction, binding <see cref="Canvas.worldCamera"/> via <see cref="HandheldInspectIk.BindWorldCamera"/>.
	/// Returns <c>true</c> if the raycaster is enabled after this call.
	/// </summary>
	public static bool SetRaycasterEnabled(
		Tablet tablet,
		bool enabled,
		ref Canvas cachedCanvas,
		ref GraphicRaycaster cachedRaycaster
	) {
		if (UiPrimitives.IsHeadless) {
			return false;
		}
		if (!enabled) {
			DisableFreeCursorRaycaster(screenRoot: null, cachedCanvas, cachedRaycaster);
			return false;
		}

		if (cachedCanvas == null) {
			cachedCanvas = ResolveCanvas(tablet);
		}
		if (cachedCanvas == null) {
			return false;
		}

		HandheldInspectIk.BindWorldCamera(cachedCanvas);

		if (cachedRaycaster == null) {
			cachedRaycaster = FindOrAddPlainGraphicRaycaster(cachedCanvas);
		}

		if (!cachedRaycaster.enabled) {
			cachedRaycaster.enabled = true;
		}
		return true;
	}

	/// <summary>
	/// Temporarily hides or restores the HUD centre-dot crosshair (<see cref="InventoryManager.UiCursor"/>)
	/// while the player is zoomed into a handheld Tablet screen.
	/// </summary>
	public static void SetCrosshairHidden(bool hidden, ref bool hidCrosshair) {
		if (UiPrimitives.IsHeadless) {
			hidCrosshair = false;
			return;
		}
		GameObject uiCursor = InventoryManager.Instance != null ? InventoryManager.Instance.UiCursor : null;
		if (hidden) {
			if (uiCursor != null && uiCursor.activeSelf) {
				uiCursor.SetActive(false);
				hidCrosshair = true;
			}
			return;
		}

		if (hidCrosshair) {
			if (uiCursor != null) {
				uiCursor.SetActive(true);
			}
			hidCrosshair = false;
		}
	}
}
