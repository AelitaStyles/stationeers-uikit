// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Stationeers.UiKit;

/// <summary>
/// Static surface-solving geometry helpers for <see cref="DeviceScreenHost"/>.
/// </summary>
public sealed partial class DeviceScreenHost {
	/// <summary>
	/// Resolves a flush <see cref="ScreenSurfacePose"/> in <paramref name="hostRoot"/>'s local space
	/// from a <see cref="BoxCollider"/> or <see cref="MeshCollider"/> representing a device panel.
	/// </summary>
	public static bool TryResolveFromCollider(
		Transform hostRoot,
		Collider collider,
		out ScreenSurfacePose pose,
		float bodyCenterHeight = 0.65f,
		float insetScale = 0.94f,
		float surfaceOffsetMeters = 0.004f,
		float minWidthMeters = 0.08f,
		float maxWidthMeters = 2.0f,
		float minHeightMeters = 0.06f,
		float maxHeightMeters = 1.5f
	) {
		if (collider is BoxCollider box) {
			return TryResolveFromLocalBounds(
				hostRoot,
				box.transform,
				new Bounds(box.center, box.size),
				out pose,
				bodyCenterHeight,
				insetScale,
				surfaceOffsetMeters,
				minWidthMeters,
				maxWidthMeters,
				minHeightMeters,
				maxHeightMeters
			);
		}
		if (collider is MeshCollider meshCol && meshCol.sharedMesh != null) {
			return TryResolveFromLocalBounds(
				hostRoot,
				meshCol.transform,
				meshCol.sharedMesh.bounds,
				out pose,
				bodyCenterHeight,
				insetScale,
				surfaceOffsetMeters,
				minWidthMeters,
				maxWidthMeters,
				minHeightMeters,
				maxHeightMeters
			);
		}

		pose = default;
		return false;
	}

	/// <summary>
	/// Resolves an outward-facing <see cref="ScreenSurfacePose"/> in <paramref name="hostRoot"/>'s
	/// local space from <paramref name="localBounds"/> on <paramref name="panelTransform"/> by
	/// treating the thinnest axis as the surface normal.
	/// </summary>
	public static bool TryResolveFromLocalBounds(
		Transform hostRoot,
		Transform panelTransform,
		Bounds localBounds,
		out ScreenSurfacePose pose,
		float bodyCenterHeight = 0.65f,
		float insetScale = 0.94f,
		float surfaceOffsetMeters = 0.004f,
		float minWidthMeters = 0.08f,
		float maxWidthMeters = 2.0f,
		float minHeightMeters = 0.06f,
		float maxHeightMeters = 1.5f
	) {
		if (hostRoot == null || panelTransform == null) {
			pose = default;
			return false;
		}

		Vector3 lossy = panelTransform.lossyScale;
		Vector3 worldSize = new(
			Mathf.Abs(localBounds.size.x * lossy.x),
			Mathf.Abs(localBounds.size.y * lossy.y),
			Mathf.Abs(localBounds.size.z * lossy.z)
		);

		if (worldSize.sqrMagnitude < 0.0001f) {
			pose = default;
			return false;
		}

		// The thinnest local axis of a monitor collider or quad is its surface normal.
		int thinAxis = 2;
		float thinDim = worldSize.z;
		if (worldSize.x < thinDim) {
			thinAxis = 0;
			thinDim = worldSize.x;
		}
		if (worldSize.y < thinDim) {
			thinAxis = 1;
			thinDim = worldSize.y;
		}

		Vector3 normal;
		Vector3 spanA;
		Vector3 spanB;
		float lenA;
		float lenB;

		if (thinAxis == 0) {
			normal = panelTransform.right;
			spanA = panelTransform.up;
			lenA = worldSize.y;
			spanB = panelTransform.forward;
			lenB = worldSize.z;
		} else if (thinAxis == 1) {
			normal = panelTransform.up;
			spanA = panelTransform.right;
			lenA = worldSize.x;
			spanB = panelTransform.forward;
			lenB = worldSize.z;
		} else {
			normal = panelTransform.forward;
			spanA = panelTransform.right;
			lenA = worldSize.x;
			spanB = panelTransform.up;
			lenB = worldSize.y;
		}

		Vector3 worldCenter = panelTransform.TransformPoint(localBounds.center);
		Vector3 bodyCenter = hostRoot.position + hostRoot.up * bodyCenterHeight;
		float outwardDot = Vector3.Dot(normal, worldCenter - bodyCenter);
		if (Mathf.Abs(outwardDot) < 1e-4f) {
			outwardDot = Vector3.Dot(normal, hostRoot.forward);
		}
		if (outwardDot < 0f) {
			normal = -normal;
		}
		normal.Normalize();

		// Choose whichever in-plane axis aligns closest to the host's vertical up axis as Canvas +Y.
		Vector3 hostUp = hostRoot.up;
		float dotA = Mathf.Abs(Vector3.Dot(spanA, hostUp));
		float dotB = Mathf.Abs(Vector3.Dot(spanB, hostUp));

		Vector3 upDir;
		float heightMeters;
		float widthMeters;
		if (dotA >= dotB) {
			upDir = Vector3.Dot(spanA, hostUp) >= 0f ? spanA : -spanA;
			heightMeters = lenA;
			widthMeters = lenB;
		} else {
			upDir = Vector3.Dot(spanB, hostUp) >= 0f ? spanB : -spanB;
			heightMeters = lenB;
			widthMeters = lenA;
		}

		// Orthonormalise upDir against normal so tilted, flat, or negatively scaled panels render undistorted.
		upDir = Vector3.ProjectOnPlane(upDir, normal);
		if (upDir.sqrMagnitude < 0.0001f) {
			upDir = Vector3.ProjectOnPlane(hostUp, normal);
		}
		if (upDir.sqrMagnitude < 0.0001f) {
			upDir = Vector3.ProjectOnPlane(hostRoot.forward, normal);
		}
		if (upDir.sqrMagnitude < 0.0001f) {
			upDir = Vector3.ProjectOnPlane(hostRoot.right, normal);
		}
		upDir.Normalize();

		widthMeters = Mathf.Clamp(widthMeters * insetScale, minWidthMeters, maxWidthMeters);
		heightMeters = Mathf.Clamp(heightMeters * insetScale, minHeightMeters, maxHeightMeters);

		Vector3 frontCenterWorld = worldCenter + normal * (thinDim * 0.5f + surfaceOffsetMeters);

		// Unity WorldSpace Canvases face -Z (viewer looks along +Z), so forward = -normal.
		Quaternion worldRot = Quaternion.LookRotation(-normal, upDir);
		Vector3 localPos = hostRoot.InverseTransformPoint(frontCenterWorld);
		Quaternion localRot = Quaternion.Inverse(hostRoot.rotation) * worldRot;

		pose = new ScreenSurfacePose(localPos, localRot, widthMeters, heightMeters);
		return true;
	}

	/// <summary>
	/// Resolves a flush <see cref="ScreenSurfacePose"/> in <paramref name="hostRoot"/>'s local space
	/// by searching readable child <see cref="MeshFilter"/> submeshes whose shared <see cref="Material"/>
	/// satisfies <paramref name="materialPredicate"/>, picking the largest valid planar face.
	/// </summary>
	public static bool TryResolveFromMaterialSubmesh(
		Transform hostRoot,
		Func<Material, bool> materialPredicate,
		out ScreenSurfacePose pose,
		float minDimensionMeters = 0.035f,
		float maxDimensionMeters = 1.2f,
		float insetRatio = 0.08f,
		float surfaceOffsetMeters = 0.0018f
	) {
		pose = default;
		if (hostRoot == null || materialPredicate == null) {
			return false;
		}

		MeshFilter[] filters = hostRoot.GetComponentsInChildren<MeshFilter>(includeInactive: true);
		float bestArea = 0f;

		for (int f = 0; f < filters.Length; f++) {
			MeshFilter mf = filters[f];
			if (mf == null || mf.sharedMesh == null || !mf.sharedMesh.isReadable) {
				continue;
			}
			MeshRenderer mr = mf.GetComponent<MeshRenderer>();
			if (mr == null) {
				continue;
			}

			Material[] mats = mr.sharedMaterials;
			Mesh mesh = mf.sharedMesh;
			int subCount = Math.Min(mesh.subMeshCount, mats != null ? mats.Length : 0);
			if (subCount <= 0) {
				continue;
			}

			Vector3[] verts = mesh.vertices;
			Vector3[] normals = mesh.normals;
			bool hasNormals = normals != null && normals.Length == verts.Length;

			for (int s = 0; s < subCount; s++) {
				if (!materialPredicate(mats[s])) {
					continue;
				}
				int[] tris = mesh.GetTriangles(s);
				if (tris == null || tris.Length < 3) {
					continue;
				}

				// Split the submesh into connected vertex islands so a shared material (e.g. a green
				// LCD screen plus a separate green power-LED button) never merges into one giant bounds box.
				foreach (List<int> islandTris in SplitConnectedTriangleIslands(tris)) {
					if (TrySolveSubmeshPlane(
							hostRoot,
							mf.transform,
							verts,
							normals,
							hasNormals,
							islandTris,
							minDimensionMeters,
							maxDimensionMeters,
							insetRatio,
							surfaceOffsetMeters,
							out ScreenSurfacePose candidate,
							out float area)
						&& area > bestArea) {
						bestArea = area;
						pose = candidate;
					}
				}
			}
		}

		return pose.IsValid;
	}

	/// <summary>
	/// Partitions a triangle index buffer into connected components by shared vertex index
	/// so disconnected elements sharing one material slot are evaluated independently.
	/// </summary>
	private static IEnumerable<List<int>> SplitConnectedTriangleIslands(int[] tris) {
		Dictionary<int, int> parent = new();
		int Find(int x) {
			while (parent[x] != x) {
				parent[x] = parent[parent[x]];
				x = parent[x];
			}
			return x;
		}
		void Union(int a, int b) {
			int ra = Find(a);
			int rb = Find(b);
			if (ra != rb) parent[rb] = ra;
		}

		for (int i = 0; i + 2 < tris.Length; i += 3) {
			int i0 = tris[i];
			int i1 = tris[i + 1];
			int i2 = tris[i + 2];
			if (!parent.ContainsKey(i0)) parent[i0] = i0;
			if (!parent.ContainsKey(i1)) parent[i1] = i1;
			if (!parent.ContainsKey(i2)) parent[i2] = i2;
			Union(i0, i1);
			Union(i0, i2);
		}

		Dictionary<int, List<int>> islands = new();
		for (int i = 0; i + 2 < tris.Length; i += 3) {
			int root = Find(tris[i]);
			if (!islands.TryGetValue(root, out List<int> list)) {
				list = new List<int>();
				islands[root] = list;
			}
			list.Add(tris[i]);
			list.Add(tris[i + 1]);
			list.Add(tris[i + 2]);
		}
		return islands.Values;
	}

	private static bool TrySolveSubmeshPlane(
		Transform hostRoot,
		Transform meshTransform,
		Vector3[] verts,
		Vector3[] normals,
		bool hasNormals,
		IReadOnlyList<int> tris,
		float minDimensionMeters,
		float maxDimensionMeters,
		float insetRatio,
		float surfaceOffsetMeters,
		out ScreenSurfacePose pose,
		out float area
	) {
		pose = default;
		area = 0f;

		HashSet<int> uniqueIndices = new();
		Vector3 weightedNormal = Vector3.zero;

		for (int i = 0; i + 2 < tris.Count; i += 3) {
			int i0 = tris[i];
			int i1 = tris[i + 1];
			int i2 = tris[i + 2];
			uniqueIndices.Add(i0);
			uniqueIndices.Add(i1);
			uniqueIndices.Add(i2);

			Vector3 p0 = ToHostLocal(hostRoot, meshTransform, verts[i0]);
			Vector3 p1 = ToHostLocal(hostRoot, meshTransform, verts[i1]);
			Vector3 p2 = ToHostLocal(hostRoot, meshTransform, verts[i2]);
			weightedNormal += Vector3.Cross(p1 - p0, p2 - p0);
		}

		if (uniqueIndices.Count < 3 || weightedNormal.sqrMagnitude < 1e-8f) {
			return false;
		}

		Vector3 outward = weightedNormal.normalized;

		if (hasNormals) {
			Vector3 avgVertNormal = Vector3.zero;
			foreach (int idx in uniqueIndices) {
				Vector3 worldN = meshTransform.TransformDirection(normals[idx]);
				avgVertNormal += hostRoot.InverseTransformDirection(worldN);
			}
			if (avgVertNormal.sqrMagnitude > 1e-6f && Vector3.Dot(outward, avgVertNormal) < 0f) {
				outward = -outward;
			}
		}

		Vector3 refUp = Mathf.Abs(Vector3.Dot(outward, Vector3.up)) > 0.92f ? Vector3.forward : Vector3.up;
		Vector3 right = Vector3.Cross(outward, refUp).normalized;
		Vector3 up = Vector3.Cross(right, outward).normalized;

		float minR = float.PositiveInfinity, maxR = float.NegativeInfinity;
		float minU = float.PositiveInfinity, maxU = float.NegativeInfinity;
		float maxN = float.NegativeInfinity;

		foreach (int idx in uniqueIndices) {
			Vector3 p = ToHostLocal(hostRoot, meshTransform, verts[idx]);
			float r = Vector3.Dot(p, right);
			float u = Vector3.Dot(p, up);
			float n = Vector3.Dot(p, outward);
			if (r < minR) minR = r;
			if (r > maxR) maxR = r;
			if (u < minU) minU = u;
			if (u > maxU) maxU = u;
			if (n > maxN) maxN = n;
		}

		float width = maxR - minR;
		float height = maxU - minU;
		if (width < minDimensionMeters || height < minDimensionMeters
			|| width > maxDimensionMeters || height > maxDimensionMeters) {
			return false;
		}

		area = width * height;
		float midR = (minR + maxR) * 0.5f;
		float midU = (minU + maxU) * 0.5f;
		Vector3 center = right * midR + up * midU + outward * (maxN + surfaceOffsetMeters);

		// For upward/downward-facing screens (e.g. CableAnalyser), orient the wide axis horizontally
		// by rotating 90 degrees clockwise around outward when the initial height exceeds width.
		if (Mathf.Abs(Vector3.Dot(outward, Vector3.up)) > 0.92f && height > width) {
			up = right;
			(width, height) = (height, width);
		}

		Quaternion rot = Quaternion.LookRotation(-outward, up);

		float scale = Mathf.Clamp01(1f - insetRatio * 2f);
		pose = new ScreenSurfacePose(center, rot, width * scale, height * scale);
		return pose.IsValid;
	}

	private static Vector3 ToHostLocal(Transform hostRoot, Transform source, Vector3 localPoint) {
		if (ReferenceEquals(hostRoot, source)) {
			return localPoint;
		}
		return hostRoot.InverseTransformPoint(source.TransformPoint(localPoint));
	}

	/// <summary>
	/// Snaps a local-space <see cref="ScreenSurfacePose"/> to the 90-degree in-plane rotation
	/// whose up axis aligns closest with world <see cref="Vector3.up"/>, keeping text readable
	/// regardless of how the host device is rotated on walls or vertical runs.
	/// When the screen is horizontal (floor/ceiling-facing), aligns its bottom edge towards
	/// <paramref name="defaultDownLocal"/> (such as a cable/data port) when provided.
	/// </summary>
	public static ScreenSurfacePose OrientUprightToWorld(
		Transform hostRoot,
		ScreenSurfacePose pose,
		Vector3? defaultDownLocal = null
	) {
		if (hostRoot == null || !pose.IsValid) {
			return pose;
		}

		Vector3 localForward = pose.LocalRotation * Vector3.forward;
		Vector3 localUp = pose.LocalRotation * Vector3.up;
		Vector3 localRight = pose.LocalRotation * Vector3.right;
		Vector3 worldOutward = hostRoot.TransformDirection(-localForward).normalized;

		Vector3 targetUpLocal;
		if (Mathf.Abs(Vector3.Dot(worldOutward, Vector3.up)) > 0.92f) {
			if (!defaultDownLocal.HasValue || defaultDownLocal.Value.sqrMagnitude < 1e-6f) {
				return pose;
			}
			// Put defaultDownLocal at the bottom of the screen by pointing target up away from it.
			targetUpLocal = -defaultDownLocal.Value.normalized;
		} else {
			targetUpLocal = hostRoot.InverseTransformDirection(Vector3.up).normalized;
		}

		float dotUp = Vector3.Dot(localUp, targetUpLocal);
		float dotRight = Vector3.Dot(localRight, targetUpLocal);

		Vector3 bestUp;
		bool swapDimensions;
		if (Mathf.Abs(dotUp) >= Mathf.Abs(dotRight)) {
			bestUp = dotUp >= 0f ? localUp : -localUp;
			swapDimensions = false;
		} else {
			bestUp = dotRight >= 0f ? localRight : -localRight;
			swapDimensions = true;
		}

		Quaternion orientedRot = Quaternion.LookRotation(localForward, bestUp);
		float width = swapDimensions ? pose.HeightMeters : pose.WidthMeters;
		float height = swapDimensions ? pose.WidthMeters : pose.HeightMeters;
		return new ScreenSurfacePose(pose.LocalPosition, orientedRot, width, height);
	}
}
