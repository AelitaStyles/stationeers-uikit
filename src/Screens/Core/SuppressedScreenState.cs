// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Stationeers.UiKit;

/// <summary>
/// Captures and reversibly suppresses vanilla graphics, child <see cref="CanvasGroup"/>s, and
/// descendant 3D <see cref="Renderer"/>s under a screen root so custom WorldSpace overlays can be
/// toggled on and off cleanly at runtime without destroying vanilla UI hierarchies.
/// </summary>
public sealed class SuppressedScreenState {
	private readonly Graphic _rootGraphic;
	private readonly List<CanvasGroupRecord> _canvasGroups = new();
	private readonly List<RendererRecord> _renderers = new();

	/// <summary>Snapshot of a suppressed <see cref="CanvasGroup"/>'s original visibility and raycast flags.</summary>
	private readonly struct CanvasGroupRecord {
		public readonly CanvasGroup Group;
		public readonly float Alpha;
		public readonly bool Interactable;
		public readonly bool BlocksRaycasts;
		public readonly bool IgnoreParentGroups;

		public CanvasGroupRecord(CanvasGroup group) {
			Group = group;
			Alpha = group.alpha;
			Interactable = group.interactable;
			BlocksRaycasts = group.blocksRaycasts;
			IgnoreParentGroups = group.ignoreParentGroups;
		}
	}

	/// <summary>Snapshot of a suppressed 3D <see cref="Renderer"/>'s original <c>forceRenderingOff</c> state.</summary>
	private readonly struct RendererRecord {
		public readonly Renderer Renderer;
		public readonly bool ForceRenderingOff;

		public RendererRecord(Renderer renderer) {
			Renderer = renderer;
			ForceRenderingOff = renderer.forceRenderingOff;
		}
	}

	private SuppressedScreenState(Graphic rootGraphic) {
		_rootGraphic = rootGraphic;
	}

	/// <summary>
	/// Captures the root <see cref="Graphic"/> (if enabled), all direct children of
	/// <paramref name="vanillaRoot"/> whose names are not in <paramref name="excludeChildNames"/>,
	/// and all descendant <see cref="Renderer"/>s, then hides them immediately.
	/// </summary>
	public static SuppressedScreenState CaptureAndSuppress(GameObject vanillaRoot, params string[] excludeChildNames) {
		if (vanillaRoot == null) {
			return new SuppressedScreenState(null);
		}

		Graphic rootGraphic = vanillaRoot.GetComponent<Graphic>();
		if (rootGraphic != null && !rootGraphic.enabled) {
			rootGraphic = null;
		}

		SuppressedScreenState state = new(rootGraphic);
		Transform rootTransform = vanillaRoot.transform;

		for (int i = 0; i < rootTransform.childCount; i++) {
			Transform child = rootTransform.GetChild(i);
			if (IsExcluded(child.name, excludeChildNames)) {
				continue;
			}
			state.CaptureChild(child);
		}

		state.Suppress();
		return state;
	}

	/// <summary>
	/// Captures an explicit list of vanilla child transforms (ignoring any whose name matches
	/// <paramref name="excludeChildNames"/>) and their descendant <see cref="Renderer"/>s, then hides them.
	/// </summary>
	public static SuppressedScreenState CaptureChildrenAndSuppress(
		IReadOnlyList<Transform> targets,
		params string[] excludeChildNames
	) {
		SuppressedScreenState state = new(null);
		if (targets != null) {
			for (int i = 0; i < targets.Count; i++) {
				Transform child = targets[i];
				if (child == null || IsExcluded(child.name, excludeChildNames)) {
					continue;
				}
				state.CaptureChild(child);
			}
		}
		state.Suppress();
		return state;
	}

	/// <summary>Hides all captured vanilla visuals and disables their raycasts.</summary>
	public void Suppress() {
		if (_rootGraphic != null) {
			_rootGraphic.enabled = false;
		}
		for (int i = 0; i < _canvasGroups.Count; i++) {
			CanvasGroup cg = _canvasGroups[i].Group;
			if (cg != null) {
				cg.alpha = 0f;
				cg.interactable = false;
				cg.blocksRaycasts = false;
				cg.ignoreParentGroups = false;
			}
		}
		for (int i = 0; i < _renderers.Count; i++) {
			Renderer r = _renderers[i].Renderer;
			if (r != null) {
				r.forceRenderingOff = true;
			}
		}
	}

	/// <summary>Restores all captured vanilla visuals, canvas groups, and renderer flags.</summary>
	public void Restore() {
		if (_rootGraphic != null) {
			_rootGraphic.enabled = true;
		}
		for (int i = 0; i < _canvasGroups.Count; i++) {
			CanvasGroupRecord rec = _canvasGroups[i];
			if (rec.Group != null) {
				rec.Group.alpha = rec.Alpha;
				rec.Group.interactable = rec.Interactable;
				rec.Group.blocksRaycasts = rec.BlocksRaycasts;
				rec.Group.ignoreParentGroups = rec.IgnoreParentGroups;
			}
		}
		for (int i = 0; i < _renderers.Count; i++) {
			RendererRecord rec = _renderers[i];
			if (rec.Renderer != null) {
				rec.Renderer.forceRenderingOff = rec.ForceRenderingOff;
			}
		}
	}

	private void CaptureChild(Transform child) {
		CanvasGroup cg = child.GetComponent<CanvasGroup>();
		if (cg == null) {
			cg = child.gameObject.AddComponent<CanvasGroup>();
		}
		_canvasGroups.Add(new CanvasGroupRecord(cg));

		Renderer[] renderers = child.GetComponentsInChildren<Renderer>(includeInactive: true);
		for (int r = 0; r < renderers.Length; r++) {
			if (renderers[r] != null) {
				_renderers.Add(new RendererRecord(renderers[r]));
			}
		}
	}

	private static bool IsExcluded(string name, string[] excludeChildNames) {
		if (excludeChildNames == null || string.IsNullOrEmpty(name)) {
			return false;
		}
		for (int i = 0; i < excludeChildNames.Length; i++) {
			if (name == excludeChildNames[i]) {
				return true;
			}
		}
		return false;
	}
}
