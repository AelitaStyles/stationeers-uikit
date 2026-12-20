// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Reflection;
using Assets.Scripts.Objects;
using UnityEngine;
using UnityEngine.UI;

namespace Stationeers.UiKit;

/// <summary>
/// Zero-dependency reflection bridge to <c>InteractiveScreenLod</c>'s <c>ScreenLod.ScreenLodApi</c>.
/// Resolves typed delegates once on first use and safely no-ops when Interactive Screen LOD is not installed.
/// </summary>
public static class ScreenLodBridge {
	/// <summary>Standard console distances (5 m / 14 m / 36 m / 64 m) and 256 px proxy.</summary>
	public const int ProfileConsole = 0;

	/// <summary>Compact machine/appliance monitor (5 m / 12 m / 30 m / 54 m) and 256 px proxy.</summary>
	public const int ProfileSmallDevice = 1;

	/// <summary>Handheld tool display (6 m / 14 m / 20 m) and 128 px proxy; pinned live while held.</summary>
	public const int ProfileHandheld = 2;

	/// <summary>Compact wall/door panel: proxy-only past 4 m (22 m / 40 m) and 128 px proxy.</summary>
	public const int ProfileDoorPanel = 3;

	private static volatile bool _dirty = true;
	private static bool _subscribed;
	private static bool _available;
	private static Func<bool> _isActiveGetter;
	private static Func<Thing, GameObject, GraphicRaycaster, int, bool, Func<bool>, Func<bool>, bool> _registerCustom;
	private static Action<Thing> _unregister;
	private static Action<Thing> _notifyDirty;

	/// <summary>
	/// Clears cached reflection delegates and unsubscribes from <see cref="AppDomain.AssemblyLoad"/>.
	/// </summary>
	public static void Reset() {
		if (_subscribed) {
			AppDomain.CurrentDomain.AssemblyLoad -= OnAssemblyLoad;
			_subscribed = false;
		}
		_dirty = true;
		ClearDelegates();
	}

	private static void OnAssemblyLoad(object sender, AssemblyLoadEventArgs args) {
		if (!_available) {
			_dirty = true;
		}
	}

	/// <summary>
	/// <c>true</c> when <c>InteractiveScreenLod</c>'s public <c>ScreenLodApi</c> was found in the loaded AppDomain.
	/// </summary>
	public static bool IsAvailable {
		get {
			EnsureResolved();
			return _available;
		}
	}

	/// <summary>
	/// <c>true</c> when <c>InteractiveScreenLod</c> is installed, non-headless, and currently enabled in configuration.
	/// </summary>
	public static bool IsActive {
		get {
			EnsureResolved();
			return _available && _isActiveGetter != null && _isActiveGetter();
		}
	}

	/// <summary>
	/// Registers a custom WorldSpace screen with Interactive Screen LOD if available.
	/// Returns <c>true</c> when registration succeeded; returns <c>false</c> when Screen LOD is absent or rejected the screen.
	/// </summary>
	public static bool RegisterCustomScreen(
		Thing owner,
		GameObject screenObject,
		GraphicRaycaster raycaster,
		int profileKind = ProfileSmallDevice,
		bool eventDriven = false,
		Func<bool> canRender = null,
		Func<bool> isPinnedLive = null
	) {
		if (UiPrimitives.IsHeadless || owner == null || screenObject == null) {
			return false;
		}
		EnsureResolved();
		if (!_available || _registerCustom == null) {
			return false;
		}
		return _registerCustom(owner, screenObject, raycaster, profileKind, eventDriven, canRender, isPinnedLive);
	}

	/// <summary>
	/// Unregisters <paramref name="owner"/> from Interactive Screen LOD if available.
	/// </summary>
	public static void Unregister(Thing owner) {
		if (UiPrimitives.IsHeadless || owner == null) {
			return;
		}
		EnsureResolved();
		if (_available && _unregister != null) {
			_unregister(owner);
		}
	}

	/// <summary>
	/// Marks <paramref name="owner"/>'s screen dirty so Interactive Screen LOD refreshes its visibility and proxy snapshot.
	/// </summary>
	public static void NotifyDirty(Thing owner) {
		if (UiPrimitives.IsHeadless || owner == null) {
			return;
		}
		EnsureResolved();
		if (_available && _notifyDirty != null) {
			_notifyDirty(owner);
		}
	}

	private static void EnsureResolved() {
		if (_available || !_dirty) {
			return;
		}
		if (UiPrimitives.IsHeadless) {
			_dirty = false;
			return;
		}
		EnsureAssemblyLoadHook();
		_dirty = false;

		try {
			BindApiDelegates(FindApiType());
		} catch {
			ClearDelegates();
		}
	}

	private static void EnsureAssemblyLoadHook() {
		if (_subscribed) return;
		AppDomain.CurrentDomain.AssemblyLoad += OnAssemblyLoad;
		_subscribed = true;
	}

	private static void BindApiDelegates(Type apiType) {
		if (apiType == null) return;

		MethodInfo activeGetter = apiType.GetProperty("IsActive", BindingFlags.Public | BindingFlags.Static)?.GetGetMethod();
		MethodInfo registerMethod = apiType.GetMethod(
			"RegisterCustomScreen",
			BindingFlags.Public | BindingFlags.Static,
			binder: null,
			types: new[] {
				typeof(Thing),
				typeof(GameObject),
				typeof(GraphicRaycaster),
				typeof(int),
				typeof(bool),
				typeof(Func<bool>),
				typeof(Func<bool>)
			},
			modifiers: null
		);
		MethodInfo unregisterMethod = apiType.GetMethod(
			"Unregister",
			BindingFlags.Public | BindingFlags.Static,
			binder: null,
			types: new[] { typeof(Thing) },
			modifiers: null
		);
		MethodInfo notifyMethod = apiType.GetMethod(
			"NotifyDirty",
			BindingFlags.Public | BindingFlags.Static,
			binder: null,
			types: new[] { typeof(Thing) },
			modifiers: null
		);

		if (activeGetter == null || registerMethod == null || unregisterMethod == null || notifyMethod == null) {
			return;
		}

		_isActiveGetter = (Func<bool>)Delegate.CreateDelegate(typeof(Func<bool>), activeGetter);
		_registerCustom = (Func<Thing, GameObject, GraphicRaycaster, int, bool, Func<bool>, Func<bool>, bool>)Delegate.CreateDelegate(
			typeof(Func<Thing, GameObject, GraphicRaycaster, int, bool, Func<bool>, Func<bool>, bool>),
			registerMethod
		);
		_unregister = (Action<Thing>)Delegate.CreateDelegate(typeof(Action<Thing>), unregisterMethod);
		_notifyDirty = (Action<Thing>)Delegate.CreateDelegate(typeof(Action<Thing>), notifyMethod);
		_available = true;
		if (_subscribed) {
			AppDomain.CurrentDomain.AssemblyLoad -= OnAssemblyLoad;
			_subscribed = false;
		}
	}

	private static void ClearDelegates() {
		_available = false;
		_isActiveGetter = null;
		_registerCustom = null;
		_unregister = null;
		_notifyDirty = null;
	}

	private static Type FindApiType() {
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		for (int i = 0; i < assemblies.Length; i++) {
			Assembly asm = assemblies[i];
			if (asm == null || asm.IsDynamic) {
				continue;
			}
			try {
				Type found = asm.GetType("ScreenLod.ScreenLodApi", throwOnError: false);
				if (found != null) {
					return found;
				}
			} catch {
				// Ignore assemblies whose metadata cannot be inspected.
			}
		}
		return null;
	}
}
