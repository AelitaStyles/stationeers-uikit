// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

namespace Stationeers.UiKit;

/// <summary>
/// Unified session-reset and plugin-shutdown entry points for <c>Stationeers.UiKit</c>
/// 2D modal assets, canvases, and input hooks.
/// </summary>
public static class UiKit {
	/// <summary>
	/// Resets cached procedural 2D UI sprites and clean-font materials on prefab reload or world unload.
	/// </summary>
	public static void ResetSession() {
		UiAssets.Reset();
	}

	/// <summary>
	/// Releases all cached 2D UI assets, destroys the persistent modal overlay canvas, and unhooks
	/// static modal key bindings on plugin shutdown.
	/// </summary>
	public static void Shutdown() {
		UiAssets.Reset();
		ModalInputCoordinator.ShutdownStaticHooks();
		ModalBuilder.DestroyModalCanvas();
	}
}
