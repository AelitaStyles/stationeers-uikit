// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using Assets.Scripts.FirstPerson;
using UnityEngine;

namespace Stationeers.UiKit;

/// <summary>
/// Reusable 3D first-person WorldSpace overlay host mounted inside
/// <see cref="FirstPersonHelmetOverlay"/> on <see cref="FirstPersonHelmetOverlay.FirstPersonLayer"/>.
/// Manages non-raycasted <see cref="Canvas"/> setup, camera FOV/aspect frustum scaling,
/// and spring-damped head-turn rotational inertia for visor, glasses, and AR projections.
/// </summary>
public sealed class VisorOverlayHost {
	private Quaternion _lastCamRotation = Quaternion.identity;
	private bool _hasLastCamRotation;
	private float _lagYaw;
	private float _lagPitch;

	/// <summary>Root pivot GameObject parented under <see cref="FirstPersonHelmetOverlay"/>.</summary>
	public GameObject Pivot { get; private set; }

	/// <summary>WorldSpace <see cref="Canvas"/> mounted inside <see cref="Pivot"/>.</summary>
	public Canvas Canvas { get; private set; }

	/// <summary><see cref="RectTransform"/> of <see cref="Canvas"/> to attach overlay UI children to.</summary>
	public RectTransform CanvasRect { get; private set; }

	/// <summary>Root <see cref="CanvasGroup"/> controlling overall overlay opacity.</summary>
	public CanvasGroup RootGroup { get; private set; }

	/// <summary>Forward distance in world metres from the first-person overlay camera.</summary>
	public float DistanceMeters { get; set; }

	/// <summary>Fraction of vertical camera frustum height filled by the overlay canvas.</summary>
	public float FrustumFillRatio { get; set; }

	/// <summary>Virtual reference height in UI units for layout sizing.</summary>
	public float ReferenceHeight { get; set; }

	/// <summary>Maximum horizontal rotational inertia lag in degrees.</summary>
	public float MaxLagYawDeg { get; set; } = 2.2f;

	/// <summary>Maximum vertical rotational inertia lag in degrees.</summary>
	public float MaxLagPitchDeg { get; set; } = 1.6f;

	/// <summary>Exponential return rate for rotational inertia damping.</summary>
	public float InertiaReturnSpeed { get; set; } = 11f;

	/// <summary>Multiplier converting per-frame camera rotation deltas into lag degrees.</summary>
	public float InertiaSensitivity { get; set; } = 0.35f;

	/// <summary><c>true</c> while the host's pivot and canvas GameObjects are alive.</summary>
	public bool IsValid => Pivot != null && CanvasRect != null;

	/// <summary>
	/// Creates a new <see cref="VisorOverlayHost"/> mounted under <see cref="FirstPersonHelmetOverlay.Instance"/>,
	/// or returns <c>null</c> on headless builds or if the helmet overlay is not yet available.
	/// </summary>
	public static VisorOverlayHost TryCreate(
		string name = "StationeersUiKit_VisorOverlay",
		float referenceHeight = 720f,
		float distanceMeters = 0.45f,
		float frustumFillRatio = 0.80f
	) {
		if (UiPrimitives.IsHeadless) return null;

		FirstPersonHelmetOverlay overlay = FirstPersonHelmetOverlay.Instance;
		if (overlay == null) return null;

		GameObject pivot = new(name);
		pivot.transform.SetParent(overlay.transform, false);
		pivot.transform.localPosition = Vector3.zero;
		pivot.transform.localRotation = Quaternion.identity;

		GameObject canvasGo = new(
			"VisorCanvas",
			typeof(RectTransform),
			typeof(Canvas),
			typeof(CanvasGroup)
		);
		canvasGo.transform.SetParent(pivot.transform, false);

		Canvas canvas = canvasGo.GetComponent<Canvas>();
		canvas.renderMode = RenderMode.WorldSpace;
		canvas.additionalShaderChannels |= AdditionalCanvasShaderChannels.TexCoord1;

		RectTransform canvasRect = canvasGo.GetComponent<RectTransform>();
		canvasRect.sizeDelta = new Vector2(referenceHeight * (16f / 9f), referenceHeight);
		canvasRect.pivot = new Vector2(0.5f, 0.5f);

		CanvasGroup rootGroup = canvasGo.GetComponent<CanvasGroup>();
		rootGroup.alpha = 0f;
		rootGroup.interactable = false;
		rootGroup.blocksRaycasts = false;

		VisorOverlayHost host = new() {
			Pivot = pivot,
			Canvas = canvas,
			CanvasRect = canvasRect,
			RootGroup = rootGroup,
			ReferenceHeight = referenceHeight,
			DistanceMeters = distanceMeters,
			FrustumFillRatio = frustumFillRatio
		};
		host.ApplyLayer();
		return host;
	}

	/// <summary>
	/// Returns <c>true</c> when this host is alive and parented under the current <see cref="FirstPersonHelmetOverlay.Instance"/>.
	/// </summary>
	public bool IsMountedUnderCurrentOverlay() {
		FirstPersonHelmetOverlay overlay = FirstPersonHelmetOverlay.Instance;
		return IsValid && overlay != null && ReferenceEquals(Pivot.transform.parent, overlay.transform);
	}

	/// <summary>
	/// Assigns <see cref="FirstPersonHelmetOverlay.FirstPersonLayer"/> to all objects under <see cref="Pivot"/>.
	/// Call after adding child UI elements to <see cref="CanvasRect"/>.
	/// </summary>
	public void ApplyLayer() {
		if (Pivot == null) return;
		FirstPersonHelmetOverlay.SetAllLayers(Pivot.transform, FirstPersonHelmetOverlay.FirstPersonLayer);
	}

	/// <summary>
	/// Shows or hides the overlay pivot, resetting inertia state when hidden.
	/// </summary>
	public void SetActive(bool active) {
		if (Pivot == null) return;
		if (Pivot.activeSelf != active) {
			Pivot.SetActive(active);
		}
		if (!active) {
			ResetInertia();
		}
	}

	/// <summary>
	/// Sets overall opacity on <see cref="RootGroup"/>.
	/// </summary>
	public void SetAlpha(float alpha) {
		if (RootGroup != null) {
			RootGroup.alpha = alpha;
		}
	}

	/// <summary>
	/// Updates canvas dimensions and scale from <paramref name="camera"/> (defaulting to <see cref="Camera.main"/>)
	/// and applies spring-damped head-turn rotational inertia.
	/// </summary>
	public void UpdateTransformAndInertia(Camera camera = null) {
		if (!IsValid) return;

		Camera cam = camera != null ? camera : Camera.main;
		if (cam == null) return;

		float frustumHeight = 2f * DistanceMeters * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
		float scale = (frustumHeight * FrustumFillRatio) / ReferenceHeight;
		float virtualWidth = ReferenceHeight * Mathf.Clamp(cam.aspect, 1.25f, 2.4f);

		CanvasRect.sizeDelta = new Vector2(virtualWidth, ReferenceHeight);
		CanvasRect.localPosition = new Vector3(0f, 0f, DistanceMeters);
		CanvasRect.localScale = new Vector3(scale, scale, scale);

		Quaternion camRot = cam.transform.rotation;
		if (_hasLastCamRotation) {
			Quaternion delta = Quaternion.Inverse(_lastCamRotation) * camRot;
			Vector3 euler = delta.eulerAngles;
			float dPitch = NormalizeAngle(euler.x);
			float dYaw = NormalizeAngle(euler.y);

			_lagYaw = Mathf.Clamp(_lagYaw - dYaw * InertiaSensitivity, -MaxLagYawDeg, MaxLagYawDeg);
			_lagPitch = Mathf.Clamp(_lagPitch - dPitch * InertiaSensitivity, -MaxLagPitchDeg, MaxLagPitchDeg);
		}
		_lastCamRotation = camRot;
		_hasLastCamRotation = true;

		float damp = Mathf.Exp(-InertiaReturnSpeed * Time.unscaledDeltaTime);
		_lagYaw *= damp;
		_lagPitch *= damp;

		Pivot.transform.localRotation = Quaternion.Euler(_lagPitch, _lagYaw, 0f);
	}

	/// <summary>
	/// Clears tracked camera rotation and zeroes out rotational inertia lag.
	/// </summary>
	public void ResetInertia() {
		_hasLastCamRotation = false;
		_lagYaw = 0f;
		_lagPitch = 0f;
		if (Pivot != null) {
			Pivot.transform.localRotation = Quaternion.identity;
		}
	}

	/// <summary>
	/// Destroys the overlay pivot hierarchy and clears references.
	/// </summary>
	public void Destroy() {
		if (Pivot != null) {
			UnityEngine.Object.Destroy(Pivot);
		}
		Pivot = null;
		Canvas = null;
		CanvasRect = null;
		RootGroup = null;
		_hasLastCamRotation = false;
		_lagYaw = 0f;
		_lagPitch = 0f;
	}

	/// <summary>
	/// Wraps a Euler angle in degrees into the signed <c>[-180, 180]</c> range.
	/// </summary>
	private static float NormalizeAngle(float deg) {
		if (deg > 180f) deg -= 360f;
		return deg;
	}
}
