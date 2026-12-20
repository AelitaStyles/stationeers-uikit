// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System.Collections.Generic;
using Xunit;
using UnityObject = UnityEngine.Object;

namespace Stationeers.UiKit.Tests;

/// <summary>
/// Unit tests for <see cref="OwnedUnityResourceBag"/>.
/// </summary>
public sealed class OwnedUnityResourceBagTests {
	private sealed class DummyTexture : UnityObject {
		public DummyTexture(string label) {
			name = label;
		}
	}

	[Fact]
	public void Track_IgnoresNullAndDuplicates_AndReturnsTrackedInstance() {
		using OwnedUnityResourceBag bag = new();
		DummyTexture tex = new("preview");

		Assert.Null(bag.Track<DummyTexture>(null));
		Assert.Same(tex, bag.Track(tex));
		Assert.Same(tex, bag.Track(tex));
		Assert.Equal(1, bag.Count);
	}

	[Fact]
	public void DestroyAll_DestroysInReverseOrderAndClearsBag() {
		List<string> destroyed = new();
		OwnedUnityResourceBag bag = new(obj => {
			destroyed.Add(obj.name);
			UnityObject.Destroy(obj);
		});

		DummyTexture first = bag.Track(new DummyTexture("modalRoot"));
		DummyTexture second = bag.Track(new DummyTexture("previewA"));
		DummyTexture third = bag.Track(new DummyTexture("previewB"));

		bag.DestroyAll();

		Assert.Equal(0, bag.Count);
		Assert.Equal(new[] { "previewB", "previewA", "modalRoot" }, destroyed);
		Assert.True(first.IsDestroyed);
		Assert.True(second.IsDestroyed);
		Assert.True(third.IsDestroyed);
	}

	[Fact]
	public void DestroyAll_SkipsAlreadyDestroyedObjects() {
		List<string> destroyed = new();
		OwnedUnityResourceBag bag = new(obj => {
			destroyed.Add(obj.name);
			UnityObject.Destroy(obj);
		});

		DummyTexture alive = bag.Track(new DummyTexture("alive"));
		DummyTexture gone = bag.Track(new DummyTexture("gone"));
		UnityObject.Destroy(gone);

		bag.DestroyAll();

		Assert.Equal(new[] { "alive" }, destroyed);
		Assert.True(alive.IsDestroyed);
	}

	[Fact]
	public void Untrack_PreventsDestruction() {
		List<string> destroyed = new();
		OwnedUnityResourceBag bag = new(obj => {
			destroyed.Add(obj.name);
			UnityObject.Destroy(obj);
		});

		DummyTexture keep = bag.Track(new DummyTexture("keep"));
		DummyTexture drop = bag.Track(new DummyTexture("drop"));

		Assert.True(bag.Untrack(keep));
		Assert.False(bag.Untrack(keep));
		Assert.False(bag.Untrack(null));
		Assert.Equal(1, bag.Count);

		bag.Dispose();

		Assert.Equal(new[] { "drop" }, destroyed);
		Assert.False(keep.IsDestroyed);
		Assert.True(drop.IsDestroyed);
	}

	[Fact]
	public void DestroyAll_IsSafeWhenReenteredDuringDestruction() {
		int calls = 0;
		OwnedUnityResourceBag bag = null;
		bag = new OwnedUnityResourceBag(obj => {
			calls++;
			UnityObject.Destroy(obj);
			bag.DestroyAll();
		});

		bag.Track(new DummyTexture("root"));
		bag.DestroyAll();

		Assert.Equal(1, calls);
		Assert.Equal(0, bag.Count);
	}
}
