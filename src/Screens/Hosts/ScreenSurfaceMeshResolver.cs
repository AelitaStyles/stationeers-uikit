// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System.Collections.Generic;
using UnityEngine;

namespace Stationeers.UiKit;

/// <summary>
/// Resolves flush <see cref="ScreenSurfacePose"/>s directly from mesh display submesh geometry.
/// </summary>
public static class ScreenSurfaceMeshResolver {
	/// <summary>
	/// Extracts opposing front (<c>+Z</c>) and back (<c>-Z</c>) <see cref="ScreenSurfacePose"/>s from a
	/// display submesh's triangles in host-local space.
	/// </summary>
	public static bool TryResolveSubmeshQuads(
		Mesh mesh,
		int submeshIndex,
		Matrix4x4 meshToHost,
		float surfaceOffsetMeters,
		float marginMeters,
		out ScreenSurfacePose sideA,
		out ScreenSurfacePose sideB
	) {
		sideA = default;
		sideB = default;
		if (!TryReadSubmeshGeometry(mesh, submeshIndex, out int[] tris, out Vector3[] verts)) {
			return false;
		}

		SplitVerticesByZPlane(tris, verts, meshToHost, out List<Vector3> sideAPts, out List<Vector3> sideBPts);
		sideA = BuildQuadPose(sideAPts, Vector3.forward, surfaceOffsetMeters, marginMeters);
		sideB = BuildQuadPose(sideBPts, Vector3.back, surfaceOffsetMeters, marginMeters);
		return sideA.IsValid || sideB.IsValid;
	}

	private static bool TryReadSubmeshGeometry(Mesh mesh, int submeshIndex, out int[] tris, out Vector3[] verts) {
		tris = null;
		verts = null;
		if (mesh == null || submeshIndex < 0 || submeshIndex >= mesh.subMeshCount) {
			return false;
		}
		tris = mesh.GetTriangles(submeshIndex);
		verts = mesh.vertices;
		return tris != null && tris.Length >= 3 && verts != null && verts.Length > 0;
	}

	private static void SplitVerticesByZPlane(
		int[] tris,
		Vector3[] verts,
		Matrix4x4 meshToHost,
		out List<Vector3> sideAPts,
		out List<Vector3> sideBPts
	) {
		List<Vector3> allPts = new(tris.Length);
		float zSum = 0f;
		for (int i = 0; i < tris.Length; i++) {
			Vector3 p = meshToHost.MultiplyPoint3x4(verts[tris[i]]);
			allPts.Add(p);
			zSum += p.z;
		}

		float midZ = zSum / allPts.Count;
		sideAPts = new List<Vector3>();
		sideBPts = new List<Vector3>();
		for (int i = 0; i < allPts.Count; i++) {
			if (allPts[i].z >= midZ) {
				sideAPts.Add(allPts[i]);
			} else {
				sideBPts.Add(allPts[i]);
			}
		}
	}

	private static ScreenSurfacePose BuildQuadPose(
		List<Vector3> pts,
		Vector3 outwardNormal,
		float surfaceOffsetMeters,
		float marginMeters
	) {
		if (pts == null || pts.Count < 3) {
			return default;
		}
		Vector3 min = pts[0];
		Vector3 max = pts[0];
		for (int i = 1; i < pts.Count; i++) {
			min = Vector3.Min(min, pts[i]);
			max = Vector3.Max(max, pts[i]);
		}
		Vector3 center = (min + max) * 0.5f + outwardNormal * surfaceOffsetMeters;
		float width = Mathf.Max(0.04f, (max.x - min.x) - marginMeters);
		float height = Mathf.Max(0.08f, (max.y - min.y) - marginMeters);
		return new ScreenSurfacePose(center, Quaternion.LookRotation(-outwardNormal, Vector3.up), width, height);
	}
}
