// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Stationeers.UiKit;

/// <summary>
/// Static surface-solving geometry facades for <see cref="DeviceScreenHost"/>.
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
	) => DeviceSurfaceResolver.TryResolveFromCollider(
		hostRoot, collider, out pose, bodyCenterHeight, insetScale, surfaceOffsetMeters,
		minWidthMeters, maxWidthMeters, minHeightMeters, maxHeightMeters);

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
	) => DeviceSurfaceResolver.TryResolveFromLocalBounds(
		hostRoot, panelTransform, localBounds, out pose, bodyCenterHeight, insetScale, surfaceOffsetMeters,
		minWidthMeters, maxWidthMeters, minHeightMeters, maxHeightMeters);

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
	) => DeviceSurfaceResolver.TryResolveFromMaterialSubmesh(
		hostRoot, materialPredicate, out pose, minDimensionMeters, maxDimensionMeters, insetRatio, surfaceOffsetMeters);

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
	) => DeviceSurfaceResolver.OrientUprightToWorld(hostRoot, pose, defaultDownLocal);
}

/// <summary>
/// Internal surface-plane and bounds resolver backing <see cref="DeviceScreenHost"/>.
/// </summary>
internal static class DeviceSurfaceResolver {
	internal static bool TryResolveFromCollider(
		Transform hostRoot,
		Collider collider,
		out ScreenSurfacePose pose,
		float bodyCenterHeight,
		float insetScale,
		float surfaceOffsetMeters,
		float minWidthMeters,
		float maxWidthMeters,
		float minHeightMeters,
		float maxHeightMeters
	) {
		if (collider is BoxCollider box) {
			return TryResolveFromLocalBounds(
				hostRoot, box.transform, new Bounds(box.center, box.size), out pose,
				bodyCenterHeight, insetScale, surfaceOffsetMeters, minWidthMeters, maxWidthMeters, minHeightMeters, maxHeightMeters);
		}
		if (collider is MeshCollider meshCol && meshCol.sharedMesh != null) {
			return TryResolveFromLocalBounds(
				hostRoot, meshCol.transform, meshCol.sharedMesh.bounds, out pose,
				bodyCenterHeight, insetScale, surfaceOffsetMeters, minWidthMeters, maxWidthMeters, minHeightMeters, maxHeightMeters);
		}

		pose = default;
		return false;
	}

	internal static bool TryResolveFromLocalBounds(
		Transform hostRoot,
		Transform panelTransform,
		Bounds localBounds,
		out ScreenSurfacePose pose,
		float bodyCenterHeight,
		float insetScale,
		float surfaceOffsetMeters,
		float minWidthMeters,
		float maxWidthMeters,
		float minHeightMeters,
		float maxHeightMeters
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

		ExtractThinAxisFrame(panelTransform, worldSize, out float thinDim, out Vector3 normal, out Vector3 spanA, out float lenA, out Vector3 spanB, out float lenB);

		Vector3 worldCenter = panelTransform.TransformPoint(localBounds.center);
		normal = OrientNormalOutward(hostRoot, worldCenter, bodyCenterHeight, normal);
		ChooseUpAxisAndDimensions(hostRoot.up, spanA, lenA, spanB, lenB, out Vector3 upDir, out float widthMeters, out float heightMeters);
		upDir = OrthonormaliseUp(hostRoot, upDir, normal);

		widthMeters = Mathf.Clamp(widthMeters * insetScale, minWidthMeters, maxWidthMeters);
		heightMeters = Mathf.Clamp(heightMeters * insetScale, minHeightMeters, maxHeightMeters);

		Vector3 frontCenterWorld = worldCenter + normal * (thinDim * 0.5f + surfaceOffsetMeters);
		Quaternion worldRot = Quaternion.LookRotation(-normal, upDir);
		Vector3 localPos = hostRoot.InverseTransformPoint(frontCenterWorld);
		Quaternion localRot = Quaternion.Inverse(hostRoot.rotation) * worldRot;

		pose = new ScreenSurfacePose(localPos, localRot, widthMeters, heightMeters);
		return true;
	}

	private static void ExtractThinAxisFrame(
		Transform panelTransform,
		Vector3 worldSize,
		out float thinDim,
		out Vector3 normal,
		out Vector3 spanA,
		out float lenA,
		out Vector3 spanB,
		out float lenB
	) {
		if (worldSize.x <= worldSize.y && worldSize.x <= worldSize.z) {
			thinDim = worldSize.x;
			normal = panelTransform.right;
			spanA = panelTransform.up;
			lenA = worldSize.y;
			spanB = panelTransform.forward;
			lenB = worldSize.z;
		} else if (worldSize.y <= worldSize.z) {
			thinDim = worldSize.y;
			normal = panelTransform.up;
			spanA = panelTransform.right;
			lenA = worldSize.x;
			spanB = panelTransform.forward;
			lenB = worldSize.z;
		} else {
			thinDim = worldSize.z;
			normal = panelTransform.forward;
			spanA = panelTransform.right;
			lenA = worldSize.x;
			spanB = panelTransform.up;
			lenB = worldSize.y;
		}
	}

	private static Vector3 OrientNormalOutward(Transform hostRoot, Vector3 worldCenter, float bodyCenterHeight, Vector3 normal) {
		Vector3 bodyCenter = hostRoot.position + hostRoot.up * bodyCenterHeight;
		float outwardDot = Vector3.Dot(normal, worldCenter - bodyCenter);
		if (Mathf.Abs(outwardDot) < 1e-4f) {
			outwardDot = Vector3.Dot(normal, hostRoot.forward);
		}
		if (outwardDot < 0f) {
			normal = -normal;
		}
		return normal.normalized;
	}

	private static void ChooseUpAxisAndDimensions(
		Vector3 hostUp,
		Vector3 spanA,
		float lenA,
		Vector3 spanB,
		float lenB,
		out Vector3 upDir,
		out float widthMeters,
		out float heightMeters
	) {
		if (Mathf.Abs(Vector3.Dot(spanA, hostUp)) >= Mathf.Abs(Vector3.Dot(spanB, hostUp))) {
			upDir = Vector3.Dot(spanA, hostUp) >= 0f ? spanA : -spanA;
			heightMeters = lenA;
			widthMeters = lenB;
		} else {
			upDir = Vector3.Dot(spanB, hostUp) >= 0f ? spanB : -spanB;
			heightMeters = lenB;
			widthMeters = lenA;
		}
	}

	private static Vector3 OrthonormaliseUp(Transform hostRoot, Vector3 upDir, Vector3 normal) {
		upDir = Vector3.ProjectOnPlane(upDir, normal);
		if (upDir.sqrMagnitude < 0.0001f) upDir = Vector3.ProjectOnPlane(hostRoot.up, normal);
		if (upDir.sqrMagnitude < 0.0001f) upDir = Vector3.ProjectOnPlane(hostRoot.forward, normal);
		if (upDir.sqrMagnitude < 0.0001f) upDir = Vector3.ProjectOnPlane(hostRoot.right, normal);
		return upDir.normalized;
	}

	internal static bool TryResolveFromMaterialSubmesh(
		Transform hostRoot,
		Func<Material, bool> materialPredicate,
		out ScreenSurfacePose pose,
		float minDimensionMeters,
		float maxDimensionMeters,
		float insetRatio,
		float surfaceOffsetMeters
	) {
		pose = default;
		if (hostRoot == null || materialPredicate == null) {
			return false;
		}

		MeshFilter[] filters = hostRoot.GetComponentsInChildren<MeshFilter>(includeInactive: true);
		float bestArea = 0f;
		for (int f = 0; f < filters.Length; f++) {
			EvaluateMeshFilter(
				hostRoot, filters[f], materialPredicate,
				minDimensionMeters, maxDimensionMeters, insetRatio, surfaceOffsetMeters,
				ref bestArea, ref pose);
		}
		return pose.IsValid;
	}

	private static void EvaluateMeshFilter(
		Transform hostRoot,
		MeshFilter mf,
		Func<Material, bool> materialPredicate,
		float minDimensionMeters,
		float maxDimensionMeters,
		float insetRatio,
		float surfaceOffsetMeters,
		ref float bestArea,
		ref ScreenSurfacePose bestPose
	) {
		if (mf == null || mf.sharedMesh == null || !mf.sharedMesh.isReadable) return;
		MeshRenderer mr = mf.GetComponent<MeshRenderer>();
		if (mr == null) return;

		Material[] mats = mr.sharedMaterials;
		Mesh mesh = mf.sharedMesh;
		int subCount = Math.Min(mesh.subMeshCount, mats != null ? mats.Length : 0);
		if (subCount <= 0) return;

		Vector3[] verts = mesh.vertices;
		Vector3[] normals = mesh.normals;
		bool hasNormals = normals != null && normals.Length == verts.Length;

		for (int s = 0; s < subCount; s++) {
			if (!materialPredicate(mats[s])) continue;
			EvaluateSubmeshIslands(
				hostRoot, mf.transform, verts, normals, hasNormals, mesh.GetTriangles(s),
				minDimensionMeters, maxDimensionMeters, insetRatio, surfaceOffsetMeters,
				ref bestArea, ref bestPose);
		}
	}

	private static void EvaluateSubmeshIslands(
		Transform hostRoot,
		Transform meshTransform,
		Vector3[] verts,
		Vector3[] normals,
		bool hasNormals,
		int[] tris,
		float minDimensionMeters,
		float maxDimensionMeters,
		float insetRatio,
		float surfaceOffsetMeters,
		ref float bestArea,
		ref ScreenSurfacePose bestPose
	) {
		if (tris == null || tris.Length < 3) return;
		foreach (List<int> islandTris in SplitConnectedTriangleIslands(tris)) {
			if (TrySolveSubmeshPlane(
					hostRoot, meshTransform, verts, normals, hasNormals, islandTris,
					minDimensionMeters, maxDimensionMeters, insetRatio, surfaceOffsetMeters,
					out ScreenSurfacePose candidate, out float area)
				&& area > bestArea) {
				bestArea = area;
				bestPose = candidate;
			}
		}
	}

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

		HashSet<int> uniqueIndices = CollectIslandVerticesAndNormal(hostRoot, meshTransform, verts, tris, out Vector3 weightedNormal);
		if (uniqueIndices.Count < 3 || weightedNormal.sqrMagnitude < 1e-8f) {
			return false;
		}

		Vector3 outward = ResolveOutwardNormal(hostRoot, meshTransform, normals, hasNormals, uniqueIndices, weightedNormal.normalized);
		Vector3 refUp = Mathf.Abs(Vector3.Dot(outward, Vector3.up)) > 0.92f ? Vector3.forward : Vector3.up;
		Vector3 right = Vector3.Cross(outward, refUp).normalized;
		Vector3 up = Vector3.Cross(right, outward).normalized;

		ProjectIslandBounds(
			hostRoot, meshTransform, verts, uniqueIndices, right, up, outward,
			out float minR, out float maxR, out float minU, out float maxU, out float maxN);

		float width = maxR - minR;
		float height = maxU - minU;
		if (width < minDimensionMeters || height < minDimensionMeters || width > maxDimensionMeters || height > maxDimensionMeters) {
			return false;
		}

		area = width * height;
		Vector3 center = right * ((minR + maxR) * 0.5f) + up * ((minU + maxU) * 0.5f) + outward * (maxN + surfaceOffsetMeters);

		if (Mathf.Abs(Vector3.Dot(outward, Vector3.up)) > 0.92f && height > width) {
			up = right;
			(width, height) = (height, width);
		}

		float scale = Mathf.Clamp01(1f - insetRatio * 2f);
		pose = new ScreenSurfacePose(center, Quaternion.LookRotation(-outward, up), width * scale, height * scale);
		return pose.IsValid;
	}

	private static HashSet<int> CollectIslandVerticesAndNormal(
		Transform hostRoot,
		Transform meshTransform,
		Vector3[] verts,
		IReadOnlyList<int> tris,
		out Vector3 weightedNormal
	) {
		HashSet<int> uniqueIndices = new();
		weightedNormal = Vector3.zero;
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
		return uniqueIndices;
	}

	private static Vector3 ResolveOutwardNormal(
		Transform hostRoot,
		Transform meshTransform,
		Vector3[] normals,
		bool hasNormals,
		HashSet<int> uniqueIndices,
		Vector3 outward
	) {
		if (!hasNormals) return outward;
		Vector3 avgVertNormal = Vector3.zero;
		foreach (int idx in uniqueIndices) {
			Vector3 worldN = meshTransform.TransformDirection(normals[idx]);
			avgVertNormal += hostRoot.InverseTransformDirection(worldN);
		}
		if (avgVertNormal.sqrMagnitude > 1e-6f && Vector3.Dot(outward, avgVertNormal) < 0f) {
			return -outward;
		}
		return outward;
	}

	private static void ProjectIslandBounds(
		Transform hostRoot,
		Transform meshTransform,
		Vector3[] verts,
		HashSet<int> uniqueIndices,
		Vector3 right,
		Vector3 up,
		Vector3 outward,
		out float minR,
		out float maxR,
		out float minU,
		out float maxU,
		out float maxN
	) {
		minR = float.PositiveInfinity;
		maxR = float.NegativeInfinity;
		minU = float.PositiveInfinity;
		maxU = float.NegativeInfinity;
		maxN = float.NegativeInfinity;

		foreach (int idx in uniqueIndices) {
			Vector3 p = ToHostLocal(hostRoot, meshTransform, verts[idx]);
			float r = Vector3.Dot(p, right);
			float u = Vector3.Dot(p, up);
			float n = Vector3.Dot(p, outward);
			minR = Mathf.Min(minR, r);
			maxR = Mathf.Max(maxR, r);
			minU = Mathf.Min(minU, u);
			maxU = Mathf.Max(maxU, u);
			maxN = Mathf.Max(maxN, n);
		}
	}

	private static Vector3 ToHostLocal(Transform hostRoot, Transform source, Vector3 localPoint) {
		if (ReferenceEquals(hostRoot, source)) {
			return localPoint;
		}
		return hostRoot.InverseTransformPoint(source.TransformPoint(localPoint));
	}

	internal static ScreenSurfacePose OrientUprightToWorld(
		Transform hostRoot,
		ScreenSurfacePose pose,
		Vector3? defaultDownLocal
	) {
		if (hostRoot == null || !pose.IsValid) {
			return pose;
		}

		Vector3 localForward = pose.LocalRotation * Vector3.forward;
		Vector3 localUp = pose.LocalRotation * Vector3.up;
		Vector3 localRight = pose.LocalRotation * Vector3.right;
		Vector3 worldOutward = hostRoot.TransformDirection(-localForward).normalized;

		if (!TryResolveTargetUpLocal(hostRoot, worldOutward, defaultDownLocal, out Vector3 targetUpLocal)) {
			return pose;
		}

		float dotUp = Vector3.Dot(localUp, targetUpLocal);
		float dotRight = Vector3.Dot(localRight, targetUpLocal);
		bool swapDimensions = Mathf.Abs(dotRight) > Mathf.Abs(dotUp);
		Vector3 bestUp;
		if (swapDimensions) {
			bestUp = dotRight >= 0f ? localRight : -localRight;
		} else {
			bestUp = dotUp >= 0f ? localUp : -localUp;
		}

		Quaternion orientedRot = Quaternion.LookRotation(localForward, bestUp);
		float width = swapDimensions ? pose.HeightMeters : pose.WidthMeters;
		float height = swapDimensions ? pose.WidthMeters : pose.HeightMeters;
		return new ScreenSurfacePose(pose.LocalPosition, orientedRot, width, height);
	}

	private static bool TryResolveTargetUpLocal(
		Transform hostRoot,
		Vector3 worldOutward,
		Vector3? defaultDownLocal,
		out Vector3 targetUpLocal
	) {
		if (Mathf.Abs(Vector3.Dot(worldOutward, Vector3.up)) <= 0.92f) {
			targetUpLocal = hostRoot.InverseTransformDirection(Vector3.up).normalized;
			return true;
		}
		if (!defaultDownLocal.HasValue || defaultDownLocal.Value.sqrMagnitude < 1e-6f) {
			targetUpLocal = default;
			return false;
		}
		targetUpLocal = -defaultDownLocal.Value.normalized;
		return true;
	}
}
