// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Stationeers.UiKit;

/// <summary>
/// Tracks runtime-owned Unity objects (such as external modal root <see cref="GameObject"/>s,
/// dynamic <see cref="Texture2D"/>s, and <see cref="Sprite"/>s) and destroys them cleanly in
/// reverse registration order on teardown.
/// </summary>
public sealed class OwnedUnityResourceBag : IDisposable {
	private readonly List<Object> _owned = new();
	private readonly Action<Object> _destroyAction;

	/// <summary>Creates a resource bag that destroys tracked objects via <see cref="Object.Destroy(Object)"/>.</summary>
	public OwnedUnityResourceBag() : this(Object.Destroy) { }

	/// <summary>Creates a resource bag using a custom destroy callback for unit tests.</summary>
	internal OwnedUnityResourceBag(Action<Object> destroyAction) {
		_destroyAction = destroyAction ?? Object.Destroy;
	}

	/// <summary>Number of currently tracked Unity objects.</summary>
	public int Count => _owned.Count;

	/// <summary>
	/// Registers <paramref name="resource"/> for teardown and returns it unchanged so callers
	/// can track newly allocated roots, textures, or sprites inline.
	/// Ignores <c>null</c> and already-tracked references.
	/// </summary>
	public T Track<T>(T resource) where T : Object {
		if (resource == null) {
			return null;
		}
		if (!_owned.Contains(resource)) {
			_owned.Add(resource);
		}
		return resource;
	}

	/// <summary>
	/// Registers a procedurally generated <see cref="Sprite"/> and its backing <see cref="Texture2D"/>
	/// (if present) for teardown, returning <paramref name="sprite"/> unchanged.
	/// </summary>
	public Sprite TrackSprite(Sprite sprite) {
		if (sprite == null) {
			return null;
		}
		if (sprite.texture != null) {
			Track(sprite.texture);
		}
		return Track(sprite);
	}

	/// <summary>
	/// Stops tracking <paramref name="resource"/> without destroying it.
	/// Returns <c>true</c> if the resource was present and removed.
	/// </summary>
	public bool Untrack(Object resource) => resource != null && _owned.Remove(resource);

	/// <summary>
	/// Destroys every still-alive tracked Unity object in reverse registration order and clears the bag.
	/// Safe to call repeatedly or re-entrantly from <c>OnDestroy</c>.
	/// </summary>
	public void DestroyAll() {
		if (_owned.Count == 0) {
			return;
		}

		Object[] snapshot = _owned.ToArray();
		_owned.Clear();
		for (int i = snapshot.Length - 1; i >= 0; i--) {
			Object resource = snapshot[i];
			if (resource != null) {
				_destroyAction(resource);
			}
		}
	}

	/// <summary>Destroys all tracked Unity objects.</summary>
	public void Dispose() => DestroyAll();
}
