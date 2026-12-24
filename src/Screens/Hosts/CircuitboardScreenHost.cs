// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System.Collections.Concurrent;
using Assets.Scripts;
using Assets.Scripts.Objects;
using Assets.Scripts.Objects.Items;
using Assets.Scripts.Objects.Motherboards;
using UnityEngine;

namespace Stationeers.UiKit;

/// <summary>
/// Reusable WorldSpace Console <see cref="Circuitboard"/> host base behaviour.
/// Manages dual live/config <see cref="ScreenBuilder.Mount"/> viewports, vanilla screen stripping,
/// thread-safe <see cref="Motherboard"/> lookup for off-thread IC10/sensor callbacks, camera
/// visibility culling, and stale console error clearing.
/// </summary>
public abstract class CircuitboardScreenHost : MonoBehaviour {
	private static readonly ConcurrentDictionary<Motherboard, CircuitboardScreenHost> HostsByMotherboard = new();

	/// <summary>Clears the static motherboard lookup table (call on <c>WorldManager.ClearWorld</c>).</summary>
	public static void ClearSessionState() => HostsByMotherboard.Clear();

	/// <summary>Thread-safe lookup for off-thread logic or sensor callbacks that must not call <c>GetComponent</c>.</summary>
	public static bool TryGetForMotherboard<T>(Motherboard motherboard, out T host) where T : CircuitboardScreenHost {
		if (!ReferenceEquals(motherboard, null)
			&& HostsByMotherboard.TryGetValue(motherboard, out CircuitboardScreenHost raw)
			&& raw is T typed) {
			host = typed;
			return true;
		}
		host = null;
		return false;
	}

	/// <summary>The Stationeers <see cref="Circuitboard"/> component hosted by this behaviour.</summary>
	public Circuitboard Board { get; private set; }

	/// <summary>The hosting Stationeers <see cref="Assets.Scripts.Objects.Electrical.Console"/>, if installed.</summary>
	public Assets.Scripts.Objects.Electrical.Console HostConsole =>
		Board != null ? Board.ParentComputer as Assets.Scripts.Objects.Electrical.Console : null;

	/// <summary>Root GameObject of the primary live screen.</summary>
	protected GameObject MainScreenRoot { get; private set; }

	/// <summary>Viewport container of the primary live screen.</summary>
	protected RectTransform MainViewport { get; private set; }

	/// <summary>Viewport scaler attached to <see cref="MainScreenRoot"/>.</summary>
	protected ScreenViewportScaler MainScaler { get; private set; }

	/// <summary>Root GameObject of the mode-screw configuration screen.</summary>
	protected GameObject ConfigScreenRoot { get; private set; }

	/// <summary>Viewport container of the mode-screw configuration screen.</summary>
	protected RectTransform ConfigViewport { get; private set; }

	/// <summary>Viewport scaler attached to <see cref="ConfigScreenRoot"/>.</summary>
	protected ScreenViewportScaler ConfigScaler { get; private set; }

	/// <summary><c>true</c> when the configuration viewport currently classifies as wide (2x1).</summary>
	protected bool IsConfigWide { get; private set; }

	/// <summary><c>true</c> when the live screen is active; <c>false</c> when the config screen is shown.</summary>
	protected bool IsNormalMode { get; private set; } = true;

	/// <summary><c>true</c> after live and config screens have been constructed.</summary>
	protected bool ScreensBuilt { get; private set; }

	/// <summary>Scale mode used when mounting the primary live screen.</summary>
	protected virtual ScreenScaleMode MainScaleMode => ScreenScaleMode.FitReference;

	/// <summary>Virtual reference size for the primary live screen.</summary>
	protected virtual float MainReferenceSize => 400f;

	/// <summary>Virtual reference size for the configuration screen.</summary>
	protected virtual float ConfigReferenceSize => 420f;

	/// <summary>Backdrop style for the primary live screen.</summary>
	protected virtual ScreenStyle MainScreenStyle => ScreenStyle.Console;

	/// <summary>When <c>true</c>, zeroes out the primary viewport's layout padding and spacing for edge-to-edge full-bleed canvases.</summary>
	protected virtual bool MainFullBleed => false;

	/// <summary>Backdrop style for the configuration screen.</summary>
	protected virtual ScreenStyle ConfigScreenStyle => ScreenStyle.Terminal;

	/// <summary>
	/// Returns <c>true</c> when this circuitboard's live screen is powered, unoccluded, within
	/// <paramref name="maxDistance"/> metres of <see cref="Camera.main"/>, and roughly in front of the camera.
	/// </summary>
	protected bool IsScreenVisibleToPlayer(float maxDistance = 48f) {
		if (!ScreensBuilt || !IsNormalMode || UiPrimitives.IsHeadless) return false;
		Assets.Scripts.Objects.Electrical.Console console = HostConsole;
		if (!IsConsoleRenderable(console)) return false;

		Camera cam = Camera.main;
		if (cam == null) return false;
		Vector3 delta = console.transform.position - cam.transform.position;
		float sqrDist = delta.sqrMagnitude;
		if (sqrDist > maxDistance * maxDistance) return false;
		return sqrDist <= 9f || Vector3.Dot(cam.transform.forward, delta) >= -0.1f;
	}

	private static bool IsConsoleRenderable(Assets.Scripts.Objects.Electrical.Console console) =>
		console != null && console.ShowComputerScreen && !console.BeingDestroyed && !console.IsOccluded;

	/// <summary>
	/// Replaces cloned vanilla screens on <paramref name="board"/> with mounted UIKit live and config screens.
	/// </summary>
	public void OnCircuitboardAwake(Circuitboard board) {
		Board = board;
		if (Board != null) {
			HostsByMotherboard[Board] = this;
		}
		if (UiPrimitives.IsHeadless || Board == null || ScreensBuilt) {
			return;
		}
		ScreensBuilt = true;

		StripClonedVanillaScreens();

		var (mainRoot, mainViewport) = ScreenBuilder.Mount(
			Board, $"{GetType().Name}_Main", MainScreenStyle, MainReferenceSize, MainScaleMode);
		MainScreenRoot = mainRoot;
		MainViewport = mainViewport;
		if (MainFullBleed && MainViewport != null && MainViewport.TryGetComponent(out UnityEngine.UI.VerticalLayoutGroup vlg)) {
			vlg.padding = new RectOffset(0, 0, 0, 0);
			vlg.spacing = 0f;
		}
		MainScaler = mainRoot.GetComponent<ScreenViewportScaler>();
		if (MainScaler != null) {
			MainScaler.OnViewportResized += OnViewportSizeChanged;
		}

		var (cfgRoot, cfgViewport) = ScreenBuilder.Mount(
			Board, $"{GetType().Name}_Config", ConfigScreenStyle, ConfigReferenceSize, ScreenScaleMode.FitReference);
		ConfigScreenRoot = cfgRoot;
		ConfigViewport = cfgViewport;
		ConfigScaler = cfgRoot.GetComponent<ScreenViewportScaler>();
		if (ConfigScaler != null) {
			ConfigScaler.OnViewportResized += HandleConfigViewportResized;
		}

		BuildMainScreen(MainViewport);
		BuildConfigScreen(ConfigViewport);

		IsNormalMode = true;
		MainScreenRoot.SetActive(true);
		ConfigScreenRoot.SetActive(false);

		OnBoardReady();
	}

	/// <summary>Switches between the live screen (<paramref name="isNormal"/>) and mode-screw config screen.</summary>
	public void HandleModeChanged(bool isNormal) {
		IsNormalMode = isNormal;
		if (MainScreenRoot != null) MainScreenRoot.SetActive(isNormal);
		if (ConfigScreenRoot != null) ConfigScreenRoot.SetActive(!isNormal);
		ClearStaleConsoleError();
		OnModeChanged(isNormal);
	}

	/// <summary>Clears any stale Console error indicator if the hosting console is healthy.</summary>
	public void ClearStaleConsoleError() {
		Assets.Scripts.Objects.Electrical.Console console = HostConsole;
		if (console != null && console.Error != 0) {
			console.CheckStatus();
		}
	}

	/// <summary>Clears any stale error light once the console finishes initialising.</summary>
	protected virtual void Start() => ClearStaleConsoleError();

	/// <summary>Unsubscribes viewport resize events and removes this board from the static host registry.</summary>
	protected virtual void OnDestroy() {
		if (MainScaler != null) {
			MainScaler.OnViewportResized -= OnViewportSizeChanged;
		}
		if (ConfigScaler != null) {
			ConfigScaler.OnViewportResized -= HandleConfigViewportResized;
		}
		if (!ReferenceEquals(Board, null)) {
			HostsByMotherboard.TryRemove(Board, out _);
		}
	}

	/// <summary>Populates the primary live screen inside <paramref name="viewport"/>.</summary>
	protected abstract void BuildMainScreen(RectTransform viewport);

	/// <summary>Populates the mode-screw configuration screen inside <paramref name="viewport"/>.</summary>
	protected abstract void BuildConfigScreen(RectTransform viewport);

	/// <summary>Invoked once after both live and configuration screens have been built.</summary>
	protected virtual void OnBoardReady() { }

	/// <summary>Invoked when the console toggles between live mode and configuration mode.</summary>
	protected virtual void OnModeChanged(bool isNormal) { }

	/// <summary>Invoked when the primary live viewport's virtual dimensions change.</summary>
	protected virtual void OnViewportSizeChanged(Vector2 virtualSize) { }

	/// <summary>Invoked when the configuration viewport's virtual dimensions change.</summary>
	protected virtual void OnConfigViewportSizeChanged(Vector2 virtualSize) { }

	/// <summary>Allocates or resizes a canvas <see cref="Texture2D"/> to match the viewport aspect ratio.</summary>
	protected static Texture2D EnsureCanvasTexture(ref Texture2D texture, Vector2 viewportSize, float minAspect = 0.5f) =>
		CircuitboardScreenHelpers.EnsureCanvasTexture(ref texture, viewportSize, minAspect);

	private void HandleConfigViewportResized(Vector2 virtualSize) {
		IsConfigWide = ScreenViewportScaler.ClassifyAspect(virtualSize) == ScreenAspectLayout.Wide;
		OnConfigViewportSizeChanged(virtualSize);
	}

	private void StripClonedVanillaScreens() => CircuitboardScreenHelpers.StripClonedVanillaScreens(Board);
}

/// <summary>Internal canvas-texture sizing and cloned-screen stripping helpers backing <see cref="CircuitboardScreenHost"/>.</summary>
internal static class CircuitboardScreenHelpers {
	internal static Texture2D EnsureCanvasTexture(ref Texture2D texture, Vector2 viewportSize, float minAspect) {
		float aspect = viewportSize.y > 1f ? Mathf.Clamp(viewportSize.x / viewportSize.y, minAspect, 3f) : 1f;
		int texH = Mathf.Clamp(Mathf.RoundToInt(viewportSize.y * 1.4f), 384, 896);
		int texW = Mathf.Clamp(Mathf.RoundToInt(texH * aspect), 384, 1280);

		if (texture == null || texture.width != texW || texture.height != texH) {
			if (texture != null) UnityEngine.Object.Destroy(texture);
			texture = new Texture2D(texW, texH, TextureFormat.RGBA32, false) {
				wrapMode = TextureWrapMode.Clamp,
				filterMode = FilterMode.Bilinear
			};
		}
		return texture;
	}

	internal static void StripClonedVanillaScreens(Circuitboard board) {
		if (board.Screens != null) {
			for (int i = 0; i < board.Screens.Count; i++) {
				if (board.Screens[i] != null) {
					UnityEngine.Object.Destroy(board.Screens[i]);
				}
			}
			board.Screens.Clear();
		}
		board.TitleText = null;
		board.DynamicGrid = null;
		board.ButtonPrefab = null;
		board.CreateFilterButton = null;
		board.ClearFilterButton = null;
		board._mainScreenButtons?.Clear();
		board._configScreenButtons?.Clear();
	}
}
