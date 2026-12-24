// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using Assets.Scripts;
using Assets.Scripts.Objects;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Stationeers.UiKit;

/// <summary>
/// Internal platform, audio, clipboard, and TMP cursor-probe helpers backing <see cref="ScreenInlineInput"/>.
/// </summary>
internal static class ScreenInlineInputHelpers {
	internal static bool IsHeadless => UiPrimitives.IsHeadless;

	internal static bool IsGamePaused => WorldManager.IsGamePaused;

	internal static bool PreferInlineInput => ScreenInputBuilder.PreferInlineInput;

	internal static string ClipboardText {
		get => GUIUtility.systemCopyBuffer;
		set => GUIUtility.systemCopyBuffer = value;
	}

	internal static void PlayFocusAudio(Transform t) => ScreenAudio.PlayFocus(t);

	internal static void PlayBlurAudio(Transform t) => ScreenAudio.PlayBlur(t);

	internal static void PlaySubmitAudio(Transform t) => ScreenAudio.PlaySubmit(t);

	internal static bool IsHostedInHeldItem(Transform transform) {
		for (Transform current = transform; current != null; current = current.parent) {
			if (current.TryGetComponent(out Thing thing) && HandheldInspectState.IsLocalActiveHeldItem(thing)) {
				return true;
			}
		}
		return false;
	}

	internal static bool IsLeftButton(PointerEventData eventData) =>
		eventData != null && eventData.button == PointerEventData.InputButton.Left;

	internal static bool IsEventOverChild(PointerEventData eventData, GameObject child) {
		return child != null
			&& eventData.pointerEnter != null
			&& (eventData.pointerEnter == child || eventData.pointerEnter.transform.IsChildOf(child.transform));
	}

	internal static int GetCursorIndexAtPointer(TextMeshProUGUI label, int valueLength, PointerEventData eventData) {
		Camera cam = eventData.pressEventCamera != null ? eventData.pressEventCamera : Camera.main;
		int idx = TMP_TextUtilities.GetCursorIndexFromPosition(label, eventData.position, cam);
		return idx >= 0 ? Mathf.Clamp(idx, 0, valueLength) : valueLength;
	}

	internal static bool TryMoveCaretVertical(
		TextMeshProUGUI label,
		string value,
		int caretPos,
		int lineDelta,
		ref float preferredCaretX,
		out int nextCaretPos
	) {
		nextCaretPos = caretPos;
		if (label == null || value.Length == 0) return false;

		label.ForceMeshUpdate();
		TMP_TextInfo info = label.textInfo;
		if (info == null || info.lineCount <= 1 || info.characterCount == 0) return false;

		int clampedIdx = Mathf.Clamp(caretPos, 0, info.characterCount - 1);
		int currentLine = info.characterInfo[clampedIdx].lineNumber;
		if (preferredCaretX < 0f) {
			preferredCaretX = info.characterInfo[clampedIdx].origin;
		}

		int targetLine = currentLine + lineDelta;
		if (targetLine < 0) {
			nextCaretPos = 0;
			return true;
		}
		if (targetLine >= info.lineCount) {
			nextCaretPos = value.Length;
			return true;
		}

		nextCaretPos = FindClosestIndexOnLine(info, info.lineInfo[targetLine], value, preferredCaretX);
		return true;
	}

	private static int FindClosestIndexOnLine(TMP_TextInfo info, TMP_LineInfo line, string value, float targetX) {
		int first = Mathf.Clamp(line.firstCharacterIndex, 0, info.characterCount - 1);
		int last = Mathf.Clamp(line.lastCharacterIndex, first, info.characterCount - 1);

		int bestIdx = first;
		float bestDist = float.MaxValue;
		for (int i = first; i <= last; i++) {
			float dist = Mathf.Abs(info.characterInfo[i].origin - targetX);
			if (dist < bestDist) {
				bestDist = dist;
				bestIdx = i;
			}
		}

		// If the target X is past the last character on the line, land after the line's last non-newline char.
		if (last < value.Length && value[last] != '\n') {
			float endX = info.characterInfo[last].xAdvance;
			if (Mathf.Abs(endX - targetX) < bestDist) {
				bestIdx = Mathf.Min(last + 1, value.Length);
			}
		}

		return Mathf.Clamp(bestIdx, 0, value.Length);
	}
}
