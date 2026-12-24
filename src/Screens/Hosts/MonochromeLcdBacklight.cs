// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using Assets.Scripts.Objects;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Stationeers.UiKit;

/// <summary>
/// Clones a device's LCD submesh material to drive a subtle sub-HDR backlight emission that keeps
/// monochrome dark ink legible in shadows and darkness, restoring the original shared material on
/// <see cref="Dispose"/>.
/// </summary>
public sealed class MonochromeLcdBacklight : IDisposable {
	private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

	private MeshRenderer _renderer;
	private ThingRenderer _thingRenderer;
	private int _submeshIndex = -1;
	private Material _originalMaterial;
	private Material _clonedMaterial;
	private Color _emissionOn;
	private bool _isLit;

	/// <summary>
	/// Heuristic matching Stationeers' standard green LCD face materials (such as <c>ColorGreen</c>
	/// or a green-dominant albedo).
	/// </summary>
	public static bool IsGreenScreenMaterial(Material mat) {
		if (mat == null) return false;
		if (!string.IsNullOrEmpty(mat.name) &&
			mat.name.IndexOf("Green", StringComparison.OrdinalIgnoreCase) >= 0) {
			return true;
		}
		if (mat.HasProperty("_Color")) {
			Color c = mat.color;
			if (c.g > 0.35f && c.g > c.r * 1.4f && c.g > c.b * 1.4f) {
				return true;
			}
		}
		return false;
	}

	/// <summary>
	/// Finds the first <see cref="MeshRenderer"/> submesh under <paramref name="root"/> matching
	/// <paramref name="materialPredicate"/> (defaults to <see cref="IsGreenScreenMaterial"/>),
	/// clones its material, and applies <paramref name="emissionOn"/>.
	/// Returns <c>null</c> on headless servers or if no matching submesh is found.
	/// </summary>
	public static MonochromeLcdBacklight TryAttach(
		Transform root,
		Func<Material, bool> materialPredicate = null,
		Color? emissionOn = null,
		bool startLit = true
	) {
		if (UiPrimitives.IsHeadless || root == null) {
			return null;
		}

		Func<Material, bool> predicate = materialPredicate ?? IsGreenScreenMaterial;
		Color litColor = emissionOn ?? MonochromeLcdBuilder.DefaultGreenBacklightEmission;
		MeshRenderer[] renderers = root.GetComponentsInChildren<MeshRenderer>(includeInactive: true);
		for (int r = 0; r < renderers.Length; r++) {
			MonochromeLcdBacklight attached = TryAttachToRenderer(root, renderers[r], predicate, litColor, startLit);
			if (attached != null) return attached;
		}

		return null;
	}

	private static MonochromeLcdBacklight TryAttachToRenderer(
		Transform root,
		MeshRenderer mr,
		Func<Material, bool> predicate,
		Color litColor,
		bool startLit
	) {
		if (mr == null) return null;
		Material[] mats = mr.sharedMaterials;
		if (mats == null) return null;

		for (int s = 0; s < mats.Length; s++) {
			if (!predicate(mats[s])) continue;

			Material clone = new(mats[s]) {
				name = $"{mats[s].name}_UiKitBacklit",
				hideFlags = HideFlags.HideAndDontSave
			};
			ApplyEmission(clone, startLit ? litColor : Color.black);

			ThingRenderer thingRenderer = FindThingRenderer(root, mr);
			MonochromeLcdBacklight backlight = new() {
				_renderer = mr,
				_thingRenderer = thingRenderer,
				_submeshIndex = s,
				_originalMaterial = mats[s],
				_clonedMaterial = clone,
				_emissionOn = litColor,
				_isLit = startLit
			};

			mats[s] = clone;
			ApplyMaterials(mr, thingRenderer, mats);
			return backlight;
		}
		return null;
	}

	/// <summary>Switches the backlight emission on or off and keeps <see cref="ThingRenderer"/> synced.</summary>
	public void SetLit(bool lit) {
		if (_clonedMaterial == null) return;

		bool stateChanged = _isLit != lit;
		if (stateChanged) {
			_isLit = lit;
			ApplyEmission(_clonedMaterial, lit ? _emissionOn : Color.black);
		}

		if (_thingRenderer == null && _renderer != null) {
			_thingRenderer = FindThingRenderer(_renderer.transform, _renderer);
		}

		// Re-bind if Stationeers' ThingRenderer/RocketRenderer was swapped or reset (e.g. after paint or load).
		bool needsRebind = NeedsMaterialRebind();
		if (needsRebind || stateChanged) {
			RebindMaterialSlot(needsRebind);
		}
	}

	private void RebindMaterialSlot(bool updateOriginal) {
		if (_renderer == null || _submeshIndex < 0) return;
		Material[] mats = _renderer.sharedMaterials;
		if (mats == null || _submeshIndex >= mats.Length) return;

		if (updateOriginal && mats[_submeshIndex] != _clonedMaterial) {
			_originalMaterial = mats[_submeshIndex];
		}
		mats[_submeshIndex] = _clonedMaterial;
		ApplyMaterials(_renderer, _thingRenderer, mats);
	}

	/// <summary>Restores the host renderer's original shared material and destroys the cloned material.</summary>
	public void Dispose() {
		if (_renderer != null && _originalMaterial != null && _submeshIndex >= 0) {
			Material[] mats = _renderer.sharedMaterials;
			if (mats != null && _submeshIndex < mats.Length && mats[_submeshIndex] == _clonedMaterial) {
				mats[_submeshIndex] = _originalMaterial;
				ApplyMaterials(_renderer, _thingRenderer, mats);
			}
		}
		if (_clonedMaterial != null) {
			Object.Destroy(_clonedMaterial);
		}
		_clonedMaterial = null;
		_originalMaterial = null;
		_thingRenderer = null;
		_renderer = null;
		_submeshIndex = -1;
		_isLit = false;
	}

	/// <summary>Finds the owning <see cref="ThingRenderer"/> for <paramref name="mr"/> on the parent <see cref="Thing"/>.</summary>
	private static ThingRenderer FindThingRenderer(Transform root, MeshRenderer mr) {
		if (root == null || mr == null) return null;
		Thing thing = root.GetComponentInParent<Thing>();
		if (thing == null || thing.Renderers == null) return null;
		for (int i = 0; i < thing.Renderers.Count; i++) {
			ThingRenderer tr = thing.Renderers[i];
			if (tr != null && ReferenceEquals(tr.UnityRenderer, mr)) {
				return tr;
			}
		}
		return null;
	}

	/// <summary>
	/// Returns <c>true</c> if the Unity renderer or its <see cref="ThingRenderer.RocketRenderer"/> no longer
	/// references <see cref="_clonedMaterial"/> at <see cref="_submeshIndex"/>.
	/// </summary>
	private bool NeedsMaterialRebind() {
		if (_renderer == null || _submeshIndex < 0) return false;
		if (SlotMismatchesClonedMaterial(_renderer.sharedMaterials)) {
			return true;
		}
		return _thingRenderer != null
			&& _thingRenderer.RocketRenderer != null
			&& SlotMismatchesClonedMaterial(_thingRenderer.RocketRenderer.Materials);
	}

	private bool SlotMismatchesClonedMaterial(Material[] mats) =>
		mats != null && _submeshIndex < mats.Length && !ReferenceEquals(mats[_submeshIndex], _clonedMaterial);

	/// <summary>Applies <paramref name="mats"/> to both Unity's <see cref="MeshRenderer"/> and Stationeers' <see cref="ThingRenderer"/>.</summary>
	private static void ApplyMaterials(MeshRenderer mr, ThingRenderer tr, Material[] mats) {
		if (tr != null) {
			tr.sharedMaterials = mats;
		} else if (mr != null) {
			mr.sharedMaterials = mats;
		}
	}

	/// <summary>Toggles the shader emission keyword and writes <paramref name="emission"/> to <c>_EmissionColor</c>.</summary>
	private static void ApplyEmission(Material mat, Color emission) {
		if (mat == null) return;
		bool lit = emission.r > 0.0001f || emission.g > 0.0001f || emission.b > 0.0001f;
		if (lit) {
			mat.EnableKeyword("_EMISSION");
		} else {
			mat.DisableKeyword("_EMISSION");
		}
		if (mat.HasProperty(EmissionColorId)) {
			mat.SetColor(EmissionColorId, emission);
		}
	}
}
