// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using UnityEngine;
using UnityEngine.Rendering;

namespace Stationeers.UiKit;

/// <summary>
/// Renders a 3D PBR matte LCD glass mesh slightly in front of a WorldSpace UI screen
/// so scene lighting and reflections produce a soft anti-glare sheen without blocking raycasts.
/// </summary>
internal sealed class ScreenGlassOverlay : MonoBehaviour {
	private const int CornerSegments = 8;
	private const float FrontZOffset = -0.5f;

	private MeshFilter _filter;
	private MeshRenderer _renderer;
	private Mesh _mesh;
	private float _lastWidth;
	private float _lastHeight;
	private float _lastRadius;

	private void OnEnable() => HideIfDetached();

	private void OnTransformParentChanged() => HideIfDetached();

	/// <summary>
	/// Disables the glass renderer whenever this screen is not mounted under a <see cref="Canvas"/>.
	/// </summary>
	private void HideIfDetached() {
		if (_renderer != null && GetComponentInParent<Canvas>() == null) {
			_renderer.enabled = false;
		}
	}

	/// <summary>
	/// Lazily attaches and configures the <see cref="MeshFilter"/> and <see cref="MeshRenderer"/> for the glass pane.
	/// </summary>
	private void EnsureComponents() {
		if (_filter != null) return;

		if (!TryGetComponent(out _filter)) {
			_filter = gameObject.AddComponent<MeshFilter>();
		}
		if (!TryGetComponent(out _renderer)) {
			_renderer = gameObject.AddComponent<MeshRenderer>();
		}
		_renderer.sharedMaterial = ScreenAssets.MatteLcdMaterial;
		_renderer.shadowCastingMode = ShadowCastingMode.Off;
		_renderer.receiveShadows = false;
		_renderer.lightProbeUsage = LightProbeUsage.BlendProbes;
		_renderer.reflectionProbeUsage = ReflectionProbeUsage.BlendProbes;
		_renderer.enabled = false;

		if (transform is RectTransform rt) {
			rt.anchorMin = new Vector2(0.5f, 0.5f);
			rt.anchorMax = new Vector2(0.5f, 0.5f);
			rt.pivot = new Vector2(0.5f, 0.5f);
			rt.sizeDelta = Vector2.zero;
			rt.localPosition = new Vector3(0f, 0f, FrontZOffset);
			rt.localRotation = Quaternion.identity;
			rt.localScale = Vector3.one;
		}
	}

	/// <summary>
	/// Shows or hides the 3D matte glass pane, ignoring calls on headless servers.
	/// </summary>
	public void SetVisible(bool visible) {
		if (UiPrimitives.IsHeadless) return;
		EnsureComponents();
		if (_renderer != null) {
			if (visible && _renderer.sharedMaterial == null) {
				_renderer.sharedMaterial = ScreenAssets.MatteLcdMaterial;
			}
			_renderer.enabled = visible && _renderer.sharedMaterial != null;
		}
	}

	/// <summary>
	/// Rebuilds the rounded-rectangle glass mesh when dimensions or corner radius change.
	/// </summary>
	public void UpdateGeometry(float width, float height, float cornerRadius) {
		if (UiPrimitives.IsHeadless || width <= 0f || height <= 0f) return;
		EnsureComponents();

		float radius = Mathf.Clamp(cornerRadius, 0f, Mathf.Min(width, height) * 0.5f);
		if (_mesh != null
			&& Mathf.Approximately(width, _lastWidth)
			&& Mathf.Approximately(height, _lastHeight)
			&& Mathf.Approximately(radius, _lastRadius)) {
			return;
		}

		_lastWidth = width;
		_lastHeight = height;
		_lastRadius = radius;

		if (_mesh == null) {
			_mesh = new Mesh { name = "UiKit_LcdGlassPane" };
			_filter.sharedMesh = _mesh;
		}

		BuildRoundedRectMesh(_mesh, width, height, radius);
	}

	/// <summary>
	/// Populates <paramref name="mesh"/> with a triangle-fan rounded rectangle facing <c>-Z</c>.
	/// </summary>
	private static void BuildRoundedRectMesh(Mesh mesh, float width, float height, float radius) {
		float halfWidth = width * 0.5f;
		float halfHeight = height * 0.5f;
		int pointsPerCorner = CornerSegments + 1;
		int ringCount = pointsPerCorner * 4;
		int vertCount = ringCount + 1;

		Vector3[] verts = new Vector3[vertCount];
		Vector3[] normals = new Vector3[vertCount];
		Vector4[] tangents = new Vector4[vertCount];
		Vector2[] uvs = new Vector2[vertCount];
		int[] tris = new int[ringCount * 3];

		verts[0] = Vector3.zero;
		normals[0] = Vector3.back;
		tangents[0] = new Vector4(1f, 0f, 0f, 1f);
		uvs[0] = new Vector2(0.5f, 0.5f);

		// Clockwise perimeter starting at top-right so the triangle fan faces -Z (towards the viewer).
		float[] cx = { halfWidth - radius, halfWidth - radius, -halfWidth + radius, -halfWidth + radius };
		float[] cy = { halfHeight - radius, -halfHeight + radius, -halfHeight + radius, halfHeight - radius };
		float[] startDeg = { 90f, 0f, -90f, -180f };

		int idx = 1;
		for (int c = 0; c < 4; c++) {
			for (int s = 0; s <= CornerSegments; s++) {
				float angle = (startDeg[c] - (90f * s / CornerSegments)) * Mathf.Deg2Rad;
				float px = cx[c] + Mathf.Cos(angle) * radius;
				float py = cy[c] + Mathf.Sin(angle) * radius;
				verts[idx] = new Vector3(px, py, 0f);
				normals[idx] = Vector3.back;
				tangents[idx] = new Vector4(1f, 0f, 0f, 1f);
				uvs[idx] = new Vector2(px / width + 0.5f, py / height + 0.5f);
				idx++;
			}
		}

		for (int i = 0; i < ringCount; i++) {
			int cur = i + 1;
			int next = (i + 1 < ringCount) ? cur + 1 : 1;
			int t = i * 3;
			tris[t] = 0;
			tris[t + 1] = cur;
			tris[t + 2] = next;
		}

		mesh.Clear();
		mesh.vertices = verts;
		mesh.normals = normals;
		mesh.tangents = tangents;
		mesh.uv = uvs;
		mesh.triangles = tris;
		mesh.RecalculateBounds();
	}

	private void OnDestroy() {
		if (_mesh != null) {
			Destroy(_mesh);
			_mesh = null;
		}
	}
}

/// <summary>
/// Marker component attached to full-screen bezel surfaces created by <see cref="ScreenBuilder"/>
/// so <see cref="ScreenViewportScaler"/> keeps their physical margin and corner radius consistent.
/// </summary>
internal sealed class ScreenBezelSurface : MonoBehaviour {
	/// <summary>Returns <c>true</c> when this bezel surface is attached to an active object.</summary>
	internal bool IsAttached => this != null && gameObject != null;
}
