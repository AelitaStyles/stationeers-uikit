// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using Assets.Scripts;
using Assets.Scripts.Objects.Entities;
using UnityEngine;

namespace Stationeers.UiKit;

/// <summary>
/// Analytical 2-bone humanoid arm and head-nod IK solver for raising handheld screen devices
/// (such as Tablets) smoothly into view in first-person and third-person / multiplayer views.
/// </summary>
public static class HandheldInspectIk {
	/// <summary>
	/// Default distance in metres from the first-person camera to the handheld screen.
	/// </summary>
	public const float DefaultFirstPersonDistance = 0.215f;

	/// <summary>
	/// Default vertical offset in metres in first-person camera space.
	/// </summary>
	public const float DefaultFirstPersonVerticalOffset = 0.008f;

	/// <summary>
	/// Default forward distance in metres from the character's head in third-person / remote views.
	/// </summary>
	public const float DefaultThirdPersonForwardDistance = 0.30f;

	/// <summary>
	/// Default vertical offset in metres from the character's head in third-person / remote views.
	/// </summary>
	public const float DefaultThirdPersonVerticalOffset = -0.06f;

	/// <summary>
	/// Default head-nod weight applied towards the handheld screen in third-person / remote views.
	/// </summary>
	public const float DefaultThirdPersonHeadNodWeight = 0.55f;

	/// <summary>
	/// Solves and applies arm IK (and subtle head nod in third-person / remote views) for <paramref name="human"/>
	/// holding a device whose screen transform is <paramref name="screenTf"/>.
	/// Call from a late <c>LateUpdate</c> (e.g. <c>[DefaultExecutionOrder(10000)]</c>) after <c>Animator</c>,
	/// <c>Human.LateUpdate</c>, and <c>CameraController.LateUpdate</c> have finished for the frame.
	/// </summary>
	public static void Apply(
		Human human,
		Transform screenTf,
		bool isLeftHand,
		bool useFirstPersonCamera,
		float smoothBlend,
		float firstPersonDistance = DefaultFirstPersonDistance,
		float firstPersonVerticalOffset = DefaultFirstPersonVerticalOffset,
		float thirdPersonForwardDistance = DefaultThirdPersonForwardDistance,
		float thirdPersonVerticalOffset = DefaultThirdPersonVerticalOffset,
		float thirdPersonHeadNodWeight = DefaultThirdPersonHeadNodWeight
	) {
		if (UiPrimitives.IsHeadless || human == null || screenTf == null || human.Animator == null || smoothBlend <= 0.0001f) {
			return;
		}

		Transform upperArm = human.Animator.GetBoneTransform(isLeftHand ? HumanBodyBones.LeftUpperArm : HumanBodyBones.RightUpperArm);
		Transform lowerArm = human.Animator.GetBoneTransform(isLeftHand ? HumanBodyBones.LeftLowerArm : HumanBodyBones.RightLowerArm);
		Transform hand = human.Animator.GetBoneTransform(isLeftHand ? HumanBodyBones.LeftHand : HumanBodyBones.RightHand);
		if (upperArm == null || lowerArm == null || hand == null) {
			return;
		}

		Vector3 desiredScreenPos;
		Quaternion desiredScreenRot;
		Vector3 fallbackRight;
		Vector3 fallbackUp;

		if (useFirstPersonCamera) {
			Transform camTf = CameraController.Instance != null ? CameraController.Instance.MainCameraTransform : null;
			if (camTf == null) {
				return;
			}

			float minSafeDist = Camera.main != null ? Camera.main.nearClipPlane + 0.08f : 0.18f;
			float dist = Mathf.Max(firstPersonDistance, minSafeDist);
			float forwardSign = Vector3.Dot(screenTf.forward, camTf.position - screenTf.position) > 0f ? -1f : 1f;

			desiredScreenRot = Quaternion.LookRotation(camTf.forward * forwardSign, camTf.up);
			desiredScreenPos = camTf.position
				+ camTf.forward * dist
				+ camTf.up * firstPersonVerticalOffset;
			fallbackRight = camTf.right;
			fallbackUp = camTf.up;
		} else {
			Transform head = human.HeadBone != null ? human.HeadBone : human.Animator.GetBoneTransform(HumanBodyBones.Head);
			if (head == null) {
				return;
			}

			Vector3 charUp = human.Transform.up;
			Vector3 bodyForward = human.CharacterRotationY != null ? human.CharacterRotationY.forward : human.Transform.forward;

			Vector3 rawGaze = human.AimIk != null ? (human.AimIk.position - head.position) : bodyForward;
			Vector3 gazeDir;
			if (rawGaze.sqrMagnitude < 0.01f || Vector3.Dot(rawGaze.normalized, bodyForward) < 0.15f) {
				// Use chest-facing gaze when AimIk is behind or uninitialised (e.g. front-orbiting in third-person).
				gazeDir = (bodyForward - charUp * 0.22f).normalized;
			} else {
				// Blend towards a comfortable downward chest/visor reading angle.
				Vector3 naturalReadDir = (bodyForward - charUp * 0.30f).normalized;
				gazeDir = Vector3.Slerp(rawGaze.normalized, naturalReadDir, 0.45f).normalized;
			}

			desiredScreenPos = head.position
				+ charUp * thirdPersonVerticalOffset
				+ gazeDir * thirdPersonForwardDistance;

			Vector3 eyeToScreen = (desiredScreenPos - head.position).normalized;
			if (eyeToScreen.sqrMagnitude < 0.0001f) {
				eyeToScreen = gazeDir;
			}

			// Match whichever Z sign of screenTf faces away from the reader's eyes, avoiding degenerate up-collinear LookRotation.
			float forwardSign = Vector3.Dot(screenTf.forward, head.position - screenTf.position) > 0f ? -1f : 1f;
			Vector3 lookForward = eyeToScreen * forwardSign;
			Vector3 lookUp = Vector3.Cross(charUp, lookForward).sqrMagnitude > 0.0001f ? charUp : bodyForward;
			desiredScreenRot = Quaternion.LookRotation(lookForward, lookUp);
			Vector3 rawRight = Vector3.Cross(charUp, bodyForward);
			fallbackRight = rawRight.sqrMagnitude > 0.0001f ? rawRight.normalized : human.Transform.right;
			fallbackUp = charUp;

			// Subtle head nod towards the screen using Human's IkAxis-aware LookAt solver.
			if (thirdPersonHeadNodWeight > 0f) {
				human.LookAt(head, eyeToScreen, smoothBlend * thirdPersonHeadNodWeight);
			}
		}

		SolveTwoBoneArm(
			upperArm,
			lowerArm,
			hand,
			screenTf,
			desiredScreenPos,
			desiredScreenRot,
			isLeftHand,
			fallbackRight,
			fallbackUp,
			smoothBlend
		);
	}

	/// <summary>
	/// Analytically solves upper-arm, forearm, and hand rotations to place <paramref name="screenTf"/>
	/// at the target pose while preserving natural elbow swing and partial forearm twist.
	/// </summary>
	private static void SolveTwoBoneArm(
		Transform upperArm,
		Transform lowerArm,
		Transform hand,
		Transform screenTf,
		Vector3 desiredScreenPos,
		Quaternion desiredScreenRot,
		bool isLeftHand,
		Vector3 refRight,
		Vector3 refUp,
		float smooth
	) {
		Vector3 shoulderPos = upperArm.position;
		Vector3 elbowNatPos = lowerArm.position;
		Vector3 wristNatPos = hand.position;
		Quaternion wristNatRot = hand.rotation;

		float len1 = Vector3.Distance(shoulderPos, elbowNatPos);
		float len2 = Vector3.Distance(elbowNatPos, wristNatPos);
		if (len1 < 0.02f || len2 < 0.02f) {
			return;
		}

		// Rigid relationship between the hand bone and the screen in the current frame's grip.
		Quaternion handToScreenRot = Quaternion.Inverse(wristNatRot) * screenTf.rotation;
		Vector3 handToScreenOffset = Quaternion.Inverse(wristNatRot) * (screenTf.position - wristNatPos);

		Quaternion targetWristRot = desiredScreenRot * Quaternion.Inverse(handToScreenRot);
		Vector3 targetWristPos = desiredScreenPos - (targetWristRot * handToScreenOffset);

		Vector3 blendedWristPos = Vector3.Lerp(wristNatPos, targetWristPos, smooth);
		Quaternion blendedWristRot = Quaternion.Slerp(wristNatRot, targetWristRot, smooth);

		Vector3 toWrist = blendedWristPos - shoulderPos;
		float rawDist = toWrist.magnitude;
		if (rawDist < 0.001f) {
			return;
		}

		float minReach = Mathf.Abs(len1 - len2) + 0.01f;
		float maxReach = (len1 + len2) - 0.008f;
		float clampedDist = Mathf.Clamp(rawDist, minReach, maxReach);
		Vector3 dirSW = toWrist / rawDist;

		Vector3 natSW = wristNatPos - shoulderPos;
		Vector3 natPole = natSW.sqrMagnitude > 0.0001f
			? Vector3.ProjectOnPlane(elbowNatPos - shoulderPos, natSW.normalized)
			: Vector3.zero;
		Vector3 swungPole = natSW.sqrMagnitude > 0.0001f
			? (Quaternion.FromToRotation(natSW.normalized, dirSW) * natPole)
			: Vector3.zero;
		Vector3 poleDir = Vector3.ProjectOnPlane(swungPole, dirSW);
		if (poleDir.sqrMagnitude < 0.0001f) {
			Vector3 fallbackOut = -refUp + (isLeftHand ? -refRight : refRight) * 0.6f;
			poleDir = Vector3.ProjectOnPlane(fallbackOut, dirSW);
		}
		if (poleDir.sqrMagnitude < 0.0001f) {
			poleDir = Vector3.ProjectOnPlane(refRight, dirSW);
		}
		if (poleDir.sqrMagnitude < 0.0001f) {
			poleDir = Vector3.Cross(dirSW, Mathf.Abs(Vector3.Dot(dirSW, Vector3.up)) < 0.9f ? Vector3.up : Vector3.right);
		}
		poleDir.Normalize();

		float x = (len1 * len1 - len2 * len2 + clampedDist * clampedDist) / (2f * clampedDist);
		float y = Mathf.Sqrt(Mathf.Max(0f, len1 * len1 - x * x));
		Vector3 solvedElbowPos = shoulderPos + dirSW * x + poleDir * y;
		Vector3 solvedWristPos = shoulderPos + dirSW * clampedDist;

		Vector3 curUpperVec = lowerArm.position - shoulderPos;
		Vector3 targetUpperVec = solvedElbowPos - shoulderPos;
		if (curUpperVec.sqrMagnitude > 0.0001f && targetUpperVec.sqrMagnitude > 0.0001f) {
			upperArm.rotation = Quaternion.FromToRotation(curUpperVec, targetUpperVec) * upperArm.rotation;
		}

		Vector3 curLowerVec = hand.position - lowerArm.position;
		Vector3 targetLowerVec = solvedWristPos - lowerArm.position;
		if (curLowerVec.sqrMagnitude > 0.0001f && targetLowerVec.sqrMagnitude > 0.0001f) {
			lowerArm.rotation = Quaternion.FromToRotation(curLowerVec, targetLowerVec) * lowerArm.rotation;

			Vector3 forearmAxis = targetLowerVec.normalized;
			Quaternion wristDelta = blendedWristRot * Quaternion.Inverse(hand.rotation);
			DecomposeTwist(wristDelta, forearmAxis, out Quaternion twist);
			lowerArm.rotation = Quaternion.Slerp(Quaternion.identity, twist, 0.45f) * lowerArm.rotation;
		}

		hand.rotation = blendedWristRot;
	}

	/// <summary>
	/// Returns the highest-depth enabled screen camera that renders <paramref name="layer"/>,
	/// falling back to <see cref="Camera.main"/>. Needed for WorldSpace canvases on first-person held tools
	/// rendered by <c>ForegroundCamera</c> (95 deg FOV) so pointer raycasts match the visible screen.
	/// </summary>
	public static Camera FindRenderingCamera(int layer) {
		int layerMask = 1 << layer;
		Camera best = null;
		float bestDepth = float.NegativeInfinity;
		Camera[] all = Camera.allCameras;
		for (int i = 0; i < all.Length; i++) {
			Camera cam = all[i];
			if (cam == null || !cam.isActiveAndEnabled || cam.targetTexture != null) {
				continue;
			}
			if ((cam.cullingMask & layerMask) == 0) {
				continue;
			}
			if (cam.depth >= bestDepth) {
				bestDepth = cam.depth;
				best = cam;
			}
		}
		return best != null ? best : Camera.main;
	}

	/// <summary>
	/// Binds <paramref name="canvas"/>.<see cref="Canvas.worldCamera"/> to the active screen camera rendering its layer.
	/// </summary>
	public static void BindWorldCamera(Canvas canvas) {
		if (canvas == null) {
			return;
		}
		Camera cam = FindRenderingCamera(canvas.gameObject.layer);
		if (cam != null && canvas.worldCamera != cam) {
			canvas.worldCamera = cam;
		}
	}

	/// <summary>
	/// Extracts the twist rotation component of <paramref name="q"/> around <paramref name="axis"/>.
	/// </summary>
	private static void DecomposeTwist(Quaternion q, Vector3 axis, out Quaternion twist) {
		Vector3 proj = Vector3.Project(new Vector3(q.x, q.y, q.z), axis);
		twist = new Quaternion(proj.x, proj.y, proj.z, q.w);
		float magSq = twist.x * twist.x + twist.y * twist.y + twist.z * twist.z + twist.w * twist.w;
		if (magSq > 0.000001f) {
			float inv = 1f / Mathf.Sqrt(magSq);
			twist.x *= inv;
			twist.y *= inv;
			twist.z *= inv;
			twist.w *= inv;
		} else {
			twist = Quaternion.identity;
		}
	}
}
