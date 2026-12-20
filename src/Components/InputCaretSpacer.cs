// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System.Reflection;
using HarmonyLib;
using TMPro;
using UnityEngine;

namespace Stationeers.UiKit;

/// <summary>
/// Pads <see cref="TMP_InputField"/>'s generated caret and selection highlight quads after
/// <c>CanvasUpdateRegistry</c> rebuilds them so the caret has clean height and spacing.
/// </summary>
internal sealed class InputCaretSpacer : MonoBehaviour {
	private const float CaretOffsetX = 3f;
	private const float CaretPadY = 3.5f;
	private const float HighlightPadX = 3f;
	private const float HighlightPadY = 3f;

	private static readonly FieldInfo MeshField = AccessTools.Field(typeof(TMP_InputField), "m_Mesh");

	private static readonly FieldInfo CachedRendererField = AccessTools.Field(typeof(TMP_InputField), "m_CachedInputRenderer");

	private TMP_InputField _input;
	private Vector3[] _lastPaddedVerts;

	private void Awake() => _input = GetComponent<TMP_InputField>();

	private void OnEnable() => Canvas.willRenderCanvases += OnWillRenderCanvases;

	private void OnDisable() {
		Canvas.willRenderCanvases -= OnWillRenderCanvases;
		_lastPaddedVerts = null;
	}

	private void OnDestroy() => Canvas.willRenderCanvases -= OnWillRenderCanvases;

	/// <summary>
	/// Pads the caret or selection highlight quads once per mesh rebuild before canvas rendering.
	/// </summary>
	private void OnWillRenderCanvases() {
		if (!TryGetEditableMesh(out Mesh mesh, out CanvasRenderer cachedRenderer)) return;

		int vertCount = mesh.vertexCount;
		if (vertCount < 4 || (vertCount % 4) != 0) {
			_lastPaddedVerts = null;
			return;
		}

		Vector3[] verts = mesh.vertices;
		if (MatchesLastPadded(verts)) {
			return;
		}

		ApplyQuadPadding(verts, vertCount);
		mesh.vertices = verts;
		mesh.RecalculateBounds();
		cachedRenderer.SetMesh(mesh);
		_lastPaddedVerts = verts;
	}

	private bool TryGetEditableMesh(out Mesh mesh, out CanvasRenderer cachedRenderer) {
		mesh = null;
		cachedRenderer = null;
		if (_input == null || !_input.isFocused || !isActiveAndEnabled) return false;
		mesh = MeshField?.GetValue(_input) as Mesh;
		cachedRenderer = CachedRendererField?.GetValue(_input) as CanvasRenderer;
		return mesh != null && cachedRenderer != null;
	}

	private void ApplyQuadPadding(Vector3[] verts, int vertCount) {
		bool hasSelection = _input.selectionStringAnchorPosition != _input.selectionStringFocusPosition;
		if (!hasSelection) {
			float xShift = IsAtLineStart(_input.text, _input.stringPosition) ? 0f : CaretOffsetX;
			PadQuad(verts, 0, xShift, xShift, -CaretPadY, CaretPadY);
			return;
		}

		for (int i = 0; i < vertCount; i += 4) {
			PadQuad(verts, i, -HighlightPadX, HighlightPadX, -HighlightPadY, HighlightPadY);
		}
	}

	/// <summary>
	/// Returns <c>true</c> if <paramref name="verts"/> matches the last padded snapshot to avoid compounding offsets.
	/// </summary>
	private bool MatchesLastPadded(Vector3[] verts) {
		if (_lastPaddedVerts == null || _lastPaddedVerts.Length != verts.Length) {
			return false;
		}
		for (int i = 0; i < verts.Length; i++) {
			if (verts[i] != _lastPaddedVerts[i]) {
				return false;
			}
		}
		return true;
	}

	/// <summary>
	/// Expands or shifts a 4-vertex quad starting at <paramref name="offset"/> by the given edge deltas.
	/// </summary>
	private static void PadQuad(Vector3[] verts, int offset, float dLeft, float dRight, float dBottom, float dTop) {
		float minX = verts[offset].x;
		float maxX = minX;
		float minY = verts[offset].y;
		float maxY = minY;

		for (int i = 1; i < 4; i++) {
			Vector3 v = verts[offset + i];
			if (v.x < minX) minX = v.x;
			if (v.x > maxX) maxX = v.x;
			if (v.y < minY) minY = v.y;
			if (v.y > maxY) maxY = v.y;
		}

		float midX = (minX + maxX) * 0.5f;
		float midY = (minY + maxY) * 0.5f;

		for (int i = 0; i < 4; i++) {
			Vector3 v = verts[offset + i];
			v.x = (v.x <= midX) ? (minX + dLeft) : (maxX + dRight);
			v.y = (v.y <= midY) ? (minY + dBottom) : (maxY + dTop);
			verts[offset + i] = v;
		}
	}

	/// <summary>
	/// Returns <c>true</c> when <paramref name="caretPos"/> is at column 0 or immediately after a newline.
	/// </summary>
	private static bool IsAtLineStart(string text, int caretPos) {
		if (string.IsNullOrEmpty(text) || caretPos <= 0) return true;
		int prevIndex = Mathf.Min(caretPos - 1, text.Length - 1);
		return text[prevIndex] == '\n';
	}
}
