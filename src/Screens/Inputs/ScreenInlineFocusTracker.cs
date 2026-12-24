// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using Assets.Scripts;
using Assets.Scripts.Objects;
using Assets.Scripts.Objects.Electrical;
using Assets.Scripts.UI;
using UnityEngine;

namespace Stationeers.UiKit;

/// <summary>
/// Tracks 3D WorldSpace camera position, aim geometry, host screen liveness, and movement-key
/// rollback snapshots for <see cref="ScreenInlineInput"/> so stationary screens auto-blur cleanly
/// when the player looks away or steps out of range.
/// </summary>
internal sealed class ScreenInlineFocusTracker {
	private const float MinPlaneDistance = 0.05f;
	private const float MinViewCosine = 0.26f;
	private const float MaxStepBackMeters = 0.30f;
	private const float MaxStepForwardMeters = 0.45f;
	private const float BaseDriftMeters = 0.28f;
	private const float DriftPerMeter = 0.05f;
	private const float MinDriftMeters = 0.30f;
	private const float MaxDriftMeters = 0.42f;
	private const float SustainedMoveHoldSeconds = 0.15f;
	private const float SustainedMoveMinMeters = 0.06f;
	private const float AltFocusAngleGraceDegrees = 2.8f;
	private const float SingleLineTanMaxYaw = 0.1584f;
	private const float SingleLineTanMaxPitch = 0.0875f;
	private const float MultiLineTanMaxYaw = 0.2126f;
	private const float MultiLineTanMaxPitch = 0.1763f;
	private const float FieldPadXPerMeter = 0.020f;
	private const float MinFieldPadX = 0.010f;
	private const float MaxFieldPadX = 0.036f;
	private const float FieldPadYPerMeter = 0.024f;
	private const float MinFieldPadY = 0.012f;
	private const float MaxFieldPadY = 0.042f;
	private const float ScreenRimAllowanceMeters = 0.008f;

	private readonly Vector3[] _worldCorners = new Vector3[4];
	private readonly Vector3[] _screenCorners = new Vector3[4];

	private RectTransform _screenBoundsRect;
	private IComputer _hostComputer;
	private Thing _hostThing;
	private bool _wasShouldCastAtFocus;
	private bool _hasFocusAnchor;
	private bool _enteredFieldAim;
	private float _outwardNormalSign = 1f;
	private Vector3 _focusCamPos;
	private Vector3 _focusAimDir;
	private Vector3 _focusCamRight;
	private Vector3 _focusCamUp;
	private float _focusDistance;
	private float _heldMovementKeyTime;
	private bool _wasMovementKeyHeld;
	private bool _hasPreMoveSnapshot;
	private string _preMoveValue = string.Empty;
	private int _preMoveCaretPos;
	private bool _preMoveDirty;
	private bool _rollbackOnMovementBlur;

	/// <summary>
	/// Enclosing screen or canvas <see cref="RectTransform"/> resolved on focus acquisition.
	/// </summary>
	internal RectTransform ScreenBoundsRect => _screenBoundsRect;

	/// <summary>
	/// Captures the player's camera position, distance, aim frame, and host screen state at focus acquisition.
	/// </summary>
	internal void Capture(Component owner, RectTransform fieldRect) {
		_screenBoundsRect = ResolveScreenBoundsRect(owner, fieldRect);
		_hostComputer = owner.GetComponentInParent<IComputer>();
		Thing computerThing = _hostComputer as Thing;
		_hostThing = computerThing != null ? computerThing : owner.GetComponentInParent<Thing>();
		_wasShouldCastAtFocus = _hostComputer != null
			&& CursorManager.Instance != null
			&& MyGraphicsRaycaster.ShouldCast
			&& ReferenceEquals(CursorManager.CursorThing, _hostThing);
		_heldMovementKeyTime = 0f;
		_wasMovementKeyHeld = false;
		_hasPreMoveSnapshot = false;
		_rollbackOnMovementBlur = false;

		Camera cam = Camera.main;
		if (cam == null || fieldRect == null) {
			_hasFocusAnchor = false;
			return;
		}

		Transform camTf = cam.transform;
		Vector3 camPos = camTf.position;
		Vector3 camForward = camTf.forward;
		_focusCamPos = camPos;
		_focusAimDir = camForward;
		_focusCamRight = camTf.right;
		_focusCamUp = camTf.up;

		if (TryBuildFieldFrame(fieldRect, out Vector3 fieldCenter, out Vector3 rightDir, out Vector3 upDir, out Vector3 rawNormal, out float width, out float height)) {
			_outwardNormalSign = Vector3.Dot(camPos - fieldCenter, rawNormal) >= 0f ? 1f : -1f;
			Vector3 outwardNormal = rawNormal * _outwardNormalSign;
			_focusDistance = ComputeClosestDistanceToQuad(_worldCorners[0], rightDir, upDir, width, height, camPos);
			_enteredFieldAim = !MouseModeController.AltKeyDown
				&& IsRayInsideFieldBounds(camPos, camForward, fieldCenter, rightDir, upDir, outwardNormal, width, height);
		} else {
			_outwardNormalSign = 1f;
			_focusDistance = Vector3.Distance(camPos, fieldRect.position);
			_enteredFieldAim = false;
		}
		_hasFocusAnchor = true;
	}

	/// <summary>
	/// Clears tracked focus anchor and movement-rollback state when the field blurs.
	/// </summary>
	internal void Reset() {
		_heldMovementKeyTime = 0f;
		_wasMovementKeyHeld = false;
		_hasPreMoveSnapshot = false;
		_rollbackOnMovementBlur = false;
		_hasFocusAnchor = false;
	}

	/// <summary>
	/// Gently re-centres the focus anchor during non-movement editing so long typing sessions do not accumulate drift.
	/// </summary>
	internal void RefreshOnNonMovementEdit(RectTransform fieldRect) {
		if (!_hasFocusAnchor || MouseModeController.AltKeyDown || IsAnyMovementKeyHeld()) {
			return;
		}

		Camera cam = Camera.main;
		if (cam == null || fieldRect == null) return;

		Transform camTf = cam.transform;
		Vector3 camPos = camTf.position;
		_focusCamPos = Vector3.Lerp(_focusCamPos, camPos, 0.5f);

		if (TryBuildFieldFrame(fieldRect, out _, out Vector3 rightDir, out Vector3 upDir, out _, out float width, out float height)) {
			float currentDist = ComputeClosestDistanceToQuad(_worldCorners[0], rightDir, upDir, width, height, camPos);
			_focusDistance = Mathf.Lerp(_focusDistance, currentDist, 0.5f);
		}

		if (_enteredFieldAim) {
			_focusAimDir = Vector3.Slerp(_focusAimDir, camTf.forward, 0.35f).normalized;
			_focusCamRight = camTf.right;
			_focusCamUp = camTf.up;
		}
	}

	/// <summary>
	/// Tracks continuous hold time on player movement keys and snapshots pre-movement text so walking away
	/// blurs before OS key-repeat engages and strips the stray leading movement character.
	/// </summary>
	internal void UpdateMovementKeyHold(string value, int caretPos, bool dirtySinceFocus) {
		if (IsAnyMovementKeyHeld()) {
			if (!_wasMovementKeyHeld) {
				_preMoveValue = value;
				_preMoveCaretPos = caretPos;
				_preMoveDirty = dirtySinceFocus;
				_hasPreMoveSnapshot = true;
				_wasMovementKeyHeld = true;
			}
			_heldMovementKeyTime += Time.unscaledDeltaTime;
		} else {
			_heldMovementKeyTime = 0f;
			_wasMovementKeyHeld = false;
			_hasPreMoveSnapshot = false;
			_rollbackOnMovementBlur = false;
		}
	}

	/// <summary>
	/// Returns <c>true</c> and outputs the pre-movement snapshot if the latest look-away check triggered
	/// a sustained-movement blur rollback.
	/// </summary>
	internal bool TryConsumeMovementRollback(out string value, out int caretPos, out bool dirtySinceFocus) {
		if (_rollbackOnMovementBlur && _hasPreMoveSnapshot) {
			value = _preMoveValue;
			caretPos = _preMoveCaretPos;
			dirtySinceFocus = _preMoveDirty;
			_rollbackOnMovementBlur = false;
			_hasPreMoveSnapshot = false;
			return true;
		}
		value = null;
		caretPos = 0;
		dirtySinceFocus = false;
		return false;
	}

	/// <summary>
	/// Returns <c>true</c> if the player stepped out of range, walked away from their focus spot, moved to an extreme
	/// angle or behind the screen, lost line-of-sight, or turned the crosshair off the focused input field.
	/// </summary>
	internal bool HasLookedAwayOrLeftRange(RectTransform fieldRect, int focusFrame, float maxFocusDistance, bool isMultiLine) {
		if (focusFrame == Time.frameCount) {
			return false;
		}
		if (!TryBeginFocusCheck(fieldRect, out Camera cam)) {
			return true;
		}

		if (!TryBuildFieldFrame(fieldRect, out Vector3 fieldCenter, out Vector3 rightDir, out Vector3 upDir, out Vector3 rawNormal, out float width, out float height)) {
			return true;
		}

		Transform camTf = cam.transform;
		Vector3 camPos = camTf.position;
		Vector3 camForward = camTf.forward;
		Vector3 outwardNormal = rawNormal * _outwardNormalSign;
		float maxDist = ResolveMaxDistance(maxFocusDistance);
		float dist = ComputeClosestDistanceToQuad(_worldCorners[0], rightDir, upDir, width, height, camPos);

		if (IsOutOfRangeOrBehind(camPos, fieldCenter, outwardNormal, dist, maxDist) || HasDriftedFromAnchor(camPos, dist)) {
			return true;
		}

		// While holding Alt for free-cursor interaction, keep spatial/movement checks active but skip centre-crosshair bounds.
		if (MouseModeController.AltKeyDown) {
			return false;
		}

		return HasLostCursorTarget()
			|| IsAimOutsideField(fieldRect, camPos, camForward, fieldCenter, rightDir, upDir, outwardNormal, width, height, maxDist)
			|| ExceedsFocusCone(camForward, isMultiLine);
	}

	private bool TryBeginFocusCheck(RectTransform fieldRect, out Camera cam) {
		cam = Camera.main;
		return cam != null && fieldRect != null && !IsHostInvalid();
	}

	private bool IsHostInvalid() {
		if (_hostComputer != null
			&& ((_hostComputer is UnityEngine.Object hostObj && hostObj == null)
				|| _hostComputer.Screen == null
				|| !_hostComputer.Screen.activeInHierarchy)) {
			return true;
		}
		return _hostThing != null && (_hostThing.BeingDestroyed || _hostThing.IsOccluded);
	}

	private float ResolveMaxDistance(float maxFocusDistance) {
		if (_hostComputer != null && CursorManager.MaxInteractDistance > 0.1f) {
			return Mathf.Min(maxFocusDistance, CursorManager.MaxInteractDistance);
		}
		return maxFocusDistance;
	}

	private static bool IsOutOfRangeOrBehind(
		Vector3 camPos,
		Vector3 fieldCenter,
		Vector3 outwardNormal,
		float dist,
		float maxDist
	) {
		if (dist > maxDist) return true;
		Vector3 centerToCam = camPos - fieldCenter;
		float centerDist = centerToCam.magnitude;
		float signedPlaneDist = Vector3.Dot(centerToCam, outwardNormal);
		if (signedPlaneDist <= MinPlaneDistance) return true;
		return centerDist > 1e-4f && (signedPlaneDist / centerDist) < MinViewCosine;
	}

	private bool HasDriftedFromAnchor(Vector3 camPos, float dist) {
		if (!_hasFocusAnchor) return false;

		float distDelta = dist - _focusDistance;
		if (distDelta > MaxStepBackMeters || distDelta < -MaxStepForwardMeters) {
			return true;
		}

		float camDriftSq = (camPos - _focusCamPos).sqrMagnitude;
		float maxDrift = Mathf.Clamp(BaseDriftMeters + _focusDistance * DriftPerMeter, MinDriftMeters, MaxDriftMeters);
		if (camDriftSq > maxDrift * maxDrift) {
			return true;
		}

		if (_heldMovementKeyTime >= SustainedMoveHoldSeconds && camDriftSq >= SustainedMoveMinMeters * SustainedMoveMinMeters) {
			_rollbackOnMovementBlur = _hasPreMoveSnapshot;
			return true;
		}
		return false;
	}

	private bool HasLostCursorTarget() =>
		_wasShouldCastAtFocus
		&& CursorManager.Instance != null
		&& (!MyGraphicsRaycaster.ShouldCast || !ReferenceEquals(CursorManager.CursorThing, _hostThing));

	private bool IsAimOutsideField(
		RectTransform fieldRect,
		Vector3 camPos,
		Vector3 camForward,
		Vector3 fieldCenter,
		Vector3 rightDir,
		Vector3 upDir,
		Vector3 outwardNormal,
		float width,
		float height,
		float maxDist
	) {
		float rayIntoScreen = Vector3.Dot(camForward, -outwardNormal);
		if (rayIntoScreen <= 0.05f) return true;

		float hitDist = Vector3.Dot(fieldCenter - camPos, -outwardNormal) / rayIntoScreen;
		if (hitDist <= 0.02f || hitDist > maxDist + 0.15f) return true;

		Vector3 hitWorld = camPos + camForward * hitDist;
		if (!IsPointWithinHostScreen(fieldRect, hitWorld, rightDir, upDir)) return true;

		float padX = Mathf.Clamp(hitDist * FieldPadXPerMeter, MinFieldPadX, MaxFieldPadX);
		float padY = Mathf.Clamp(hitDist * FieldPadYPerMeter, MinFieldPadY, MaxFieldPadY);
		Vector3 hitOffset = hitWorld - fieldCenter;
		bool insideField = Mathf.Abs(Vector3.Dot(hitOffset, rightDir)) <= (width * 0.5f + padX)
			&& Mathf.Abs(Vector3.Dot(hitOffset, upDir)) <= (height * 0.5f + padY);

		if (insideField) {
			_enteredFieldAim = true;
			return false;
		}
		return _enteredFieldAim || !_hasFocusAnchor || Vector3.Angle(camForward, _focusAimDir) > AltFocusAngleGraceDegrees;
	}

	private bool ExceedsFocusCone(Vector3 camForward, bool isMultiLine) {
		if (!_hasFocusAnchor) return false;

		float forwardDot = Vector3.Dot(camForward, _focusAimDir);
		if (forwardDot <= 0.1f) return true;

		float tanMaxYaw = isMultiLine ? MultiLineTanMaxYaw : SingleLineTanMaxYaw;
		float tanMaxPitch = isMultiLine ? MultiLineTanMaxPitch : SingleLineTanMaxPitch;
		return Mathf.Abs(Vector3.Dot(camForward, _focusCamRight)) > forwardDot * tanMaxYaw
			|| Mathf.Abs(Vector3.Dot(camForward, _focusCamUp)) > forwardDot * tanMaxPitch;
	}

	private static bool IsAnyMovementKeyHeld() =>
		Input.GetKey(KeyMap.Forward)
		|| Input.GetKey(KeyMap.Backward)
		|| Input.GetKey(KeyMap.Left)
		|| Input.GetKey(KeyMap.Right)
		|| Input.GetKey(KeyMap.Ascend)
		|| Input.GetKey(KeyMap.Descend);

	private bool TryBuildFieldFrame(
		RectTransform fieldRect,
		out Vector3 center,
		out Vector3 rightDir,
		out Vector3 upDir,
		out Vector3 rawOutwardNormal,
		out float width,
		out float height
	) {
		fieldRect.GetWorldCorners(_worldCorners);
		Vector3 c0 = _worldCorners[0];
		Vector3 rightEdge = _worldCorners[3] - c0;
		Vector3 upEdge = _worldCorners[1] - c0;
		width = rightEdge.magnitude;
		height = upEdge.magnitude;
		if (width <= 1e-4f || height <= 1e-4f) {
			center = Vector3.zero;
			rightDir = Vector3.right;
			upDir = Vector3.up;
			rawOutwardNormal = Vector3.back;
			return false;
		}

		center = (c0 + _worldCorners[2]) * 0.5f;
		rightDir = rightEdge / width;
		upDir = upEdge / height;
		Vector3 cross = Vector3.Cross(upDir, rightDir);
		float crossMag = cross.magnitude;
		if (crossMag <= 1e-4f) {
			rawOutwardNormal = -fieldRect.forward;
			return false;
		}
		rawOutwardNormal = cross / crossMag;
		return true;
	}

	private static bool IsRayInsideFieldBounds(
		Vector3 camPos,
		Vector3 camForward,
		Vector3 fieldCenter,
		Vector3 rightDir,
		Vector3 upDir,
		Vector3 outwardNormal,
		float width,
		float height
	) {
		float denom = Vector3.Dot(camForward, -outwardNormal);
		if (denom <= 0.05f) return false;
		float hitDist = Vector3.Dot(fieldCenter - camPos, -outwardNormal) / denom;
		if (hitDist <= 0.02f) return false;

		Vector3 hitOffset = (camPos + camForward * hitDist) - fieldCenter;
		float padX = Mathf.Clamp(hitDist * FieldPadXPerMeter, MinFieldPadX, MaxFieldPadX);
		float padY = Mathf.Clamp(hitDist * FieldPadYPerMeter, MinFieldPadY, MaxFieldPadY);
		return Mathf.Abs(Vector3.Dot(hitOffset, rightDir)) <= (width * 0.5f + padX)
			&& Mathf.Abs(Vector3.Dot(hitOffset, upDir)) <= (height * 0.5f + padY);
	}

	private bool IsPointWithinHostScreen(RectTransform fieldRect, Vector3 hitWorld, Vector3 rightDir, Vector3 upDir) {
		if (_screenBoundsRect == null || ReferenceEquals(_screenBoundsRect, fieldRect)) {
			return true;
		}

		_screenBoundsRect.GetWorldCorners(_screenCorners);
		float screenW = (_screenCorners[3] - _screenCorners[0]).magnitude;
		float screenH = (_screenCorners[1] - _screenCorners[0]).magnitude;
		if (screenW <= 1e-4f || screenH <= 1e-4f) {
			return true;
		}

		Vector3 screenCenter = (_screenCorners[0] + _screenCorners[2]) * 0.5f;
		Vector3 offset = hitWorld - screenCenter;
		return Mathf.Abs(Vector3.Dot(offset, rightDir)) <= (screenW * 0.5f + ScreenRimAllowanceMeters)
			&& Mathf.Abs(Vector3.Dot(offset, upDir)) <= (screenH * 0.5f + ScreenRimAllowanceMeters);
	}

	private static float ComputeClosestDistanceToQuad(
		Vector3 origin,
		Vector3 rightDir,
		Vector3 upDir,
		float width,
		float height,
		Vector3 point
	) {
		Vector3 rel = point - origin;
		float u = Mathf.Clamp(Vector3.Dot(rel, rightDir), 0f, width);
		float v = Mathf.Clamp(Vector3.Dot(rel, upDir), 0f, height);
		Vector3 closest = origin + rightDir * u + upDir * v;
		return Vector3.Distance(point, closest);
	}

	private static RectTransform ResolveScreenBoundsRect(Component owner, RectTransform fallback) {
		ScreenViewportScaler scaler = owner.GetComponentInParent<ScreenViewportScaler>();
		if (scaler != null && scaler.TryGetComponent(out RectTransform scalerRect)) {
			return scalerRect;
		}
		Canvas canvas = owner.GetComponentInParent<Canvas>();
		if (canvas != null && canvas.TryGetComponent(out RectTransform canvasRect)) {
			return canvasRect;
		}
		return fallback;
	}
}
