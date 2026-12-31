// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

namespace Stationeers.UiKit;

/// <summary>
/// Pure, engine-independent media cropping maths shared by 2D modal tiles and 3D WorldSpace screens.
/// </summary>
public static class UiMediaLayout {
	/// <summary>
	/// Computes a normalised UV rectangle that fills the viewport completely (Cover scaling)
	/// without distortion or letterbox bars, cropping excess width or height symmetrically.
	/// </summary>
	public static (float x, float y, float w, float h) ComputeCoverUv(float viewAspect, float texAspect) {
		if (viewAspect <= 0.001f || texAspect <= 0.001f
			|| float.IsNaN(viewAspect) || float.IsInfinity(viewAspect)
			|| float.IsNaN(texAspect) || float.IsInfinity(texAspect)) {
			return (0f, 0f, 1f, 1f);
		}

		if (texAspect > viewAspect) {
			float visibleU = viewAspect / texAspect;
			return ((1f - visibleU) * 0.5f, 0f, visibleU, 1f);
		}

		float visibleV = texAspect / viewAspect;
		return (0f, (1f - visibleV) * 0.5f, 1f, visibleV);
	}
}
