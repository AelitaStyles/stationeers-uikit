// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Reflection;
using Assets.Scripts.Objects;
using Assets.Scripts.Objects.Electrical;
using Assets.Scripts.Objects.Items;
using Assets.Scripts.Objects.Motherboards;
using Assets.Scripts.Objects.Pipes;
using HarmonyLib;
using ConsoleDevice = Assets.Scripts.Objects.Electrical.Console;

namespace Stationeers.UiKit;

/// <summary>
/// Opt-in <see cref="CircuitboardScreenHost"/> subclass whose <see cref="Circuitboard"/> lifecycle,
/// mode toggling, custom <see cref="ThingSaveData"/> persistence, and thread-safe Console IC10
/// logic hooks are lazily patched by <see cref="ManagedCircuitboardHostPatches"/> on first use.
/// Mods that do not subclass <see cref="ManagedCircuitboardHost"/> incur zero Harmony patches.
/// </summary>
public abstract class ManagedCircuitboardHost : CircuitboardScreenHost {
	/// <summary>
	/// Ensures the shared <see cref="ManagedCircuitboardHostPatches"/> hooks are installed once
	/// for this mod assembly when the first host subclass is constructed.
	/// </summary>
	protected ManagedCircuitboardHost() {
		ManagedCircuitboardHostPatches.EnsurePatched();
	}

	/// <summary>
	/// Unpatches the lazily installed managed-circuitboard Harmony hooks on plugin unload.
	/// </summary>
	public static void Shutdown() => ManagedCircuitboardHostPatches.Shutdown();

	/// <summary>Creates the custom <see cref="ThingSaveData"/> subclass instance, or <c>null</c> to use vanilla save data.</summary>
	public virtual ThingSaveData CreateSaveData() => null;

	/// <summary>Writes serialised state into <paramref name="savedData"/> during <c>InitialiseSaveData</c>.</summary>
	public virtual void WriteSavePayload(ThingSaveData savedData) { }

	/// <summary>Restores state from <paramref name="saveData"/> during <c>DeserializeSave</c>.</summary>
	public virtual void ReadSavePayload(ThingSaveData saveData) { }

	/// <summary>Returns <c>true</c> when <paramref name="logicType"/> can be read via IC10 on the hosting Console.</summary>
	public virtual bool CanReadLogic(LogicType logicType) => false;

	/// <summary>Returns <c>true</c> when <paramref name="logicType"/> can be written via IC10 on the hosting Console.</summary>
	public virtual bool CanWriteLogic(LogicType logicType) => false;

	/// <summary>Reads a live IC10 logic value without touching Unity objects (may be called off-thread).</summary>
	public virtual double GetLogicValue(LogicType logicType) => 0.0;

	/// <summary>Handles an IC10 logic write (may be called off-thread); returns <c>true</c> when consumed.</summary>
	public virtual bool SetLogicValue(LogicType logicType, double value) => false;
}

/// <summary>
/// Lazily installed Harmony patches routing <see cref="Circuitboard"/> lifecycle, save/load, and
/// Console IC10 hooks to all <see cref="ManagedCircuitboardHost"/> components.
/// </summary>
internal static class ManagedCircuitboardHostPatches {
	private static readonly object PatchGate = new();
	private static volatile Harmony _harmony;

	internal static void EnsurePatched() {
		if (_harmony != null) {
			return;
		}
		lock (PatchGate) {
			if (_harmony != null) {
				return;
			}
			string id = $"Stationeers.UiKit.ManagedBoard.{typeof(ManagedCircuitboardHostPatches).Assembly.GetName().Name}";
			Harmony harmony = new(id);
			try {
				ApplyLifecyclePatches(harmony);
				ApplySaveAndLogicPatches(harmony);
			} catch {
				harmony.UnpatchSelf();
				throw;
			}
			_harmony = harmony;
		}
	}

	internal static void Shutdown() {
		lock (PatchGate) {
			if (_harmony != null) {
				try {
					_harmony.UnpatchSelf();
				} catch {
					// Ignore teardown errors if Harmony already unpatched during shutdown.
				}
				_harmony = null;
			}
		}
	}

	private static void ApplyLifecyclePatches(Harmony harmony) {
		PatchMethod(harmony, typeof(Circuitboard), nameof(Circuitboard.SetMainScreenVisibility), null, nameof(CircuitboardSetMainScreenVisibilityPrefix), isPrefix: true);
		PatchMethod(harmony, typeof(Circuitboard), nameof(Circuitboard.Awake), null, nameof(CircuitboardAwakePostfix), isPrefix: false);
		PatchMethod(harmony, typeof(Motherboard), nameof(Motherboard.OnInsertedToComputer), null, nameof(MotherboardOnInsertedToComputerPostfix), isPrefix: false);
		PatchMethod(harmony, typeof(Circuitboard), nameof(Circuitboard.SetMode), null, nameof(CircuitboardSetModePostfix), isPrefix: false);
	}

	private static void ApplySaveAndLogicPatches(Harmony harmony) {
		PatchMethod(harmony, typeof(Circuitboard), nameof(Circuitboard.SerializeSave), null, nameof(CircuitboardSerializeSavePrefix), isPrefix: true);
		PatchMethod(harmony, typeof(Circuitboard), "InitialiseSaveData", null, nameof(CircuitboardInitialiseSaveDataPostfix), isPrefix: false);
		PatchMethod(harmony, typeof(Circuitboard), nameof(Circuitboard.DeserializeSave), null, nameof(CircuitboardDeserializeSavePostfix), isPrefix: false);
		PatchMethod(harmony, typeof(ConsoleDevice), nameof(ConsoleDevice.CanLogicRead), new[] { typeof(LogicType) }, nameof(ConsoleCanLogicReadPrefix), isPrefix: true);
		PatchMethod(harmony, typeof(Device), nameof(Device.CanLogicWrite), new[] { typeof(LogicType) }, nameof(DeviceCanLogicWritePrefix), isPrefix: true);
		PatchMethod(harmony, typeof(ConsoleDevice), nameof(ConsoleDevice.GetLogicValue), new[] { typeof(LogicType) }, nameof(ConsoleGetLogicValuePrefix), isPrefix: true);
		PatchMethod(harmony, typeof(Device), nameof(Device.SetLogicValue), new[] { typeof(LogicType), typeof(double) }, nameof(DeviceSetLogicValuePrefix), isPrefix: true);
	}

	private static void PatchMethod(
		Harmony harmony,
		Type targetType,
		string methodName,
		Type[] parameters,
		string patchMethodName,
		bool isPrefix
	) {
		MethodInfo target = AccessTools.Method(targetType, methodName, parameters);
		MethodInfo patch = AccessTools.Method(typeof(ManagedCircuitboardHostPatches), patchMethodName);
		if (target == null || patch == null) {
			return;
		}
		HarmonyMethod hm = new(patch);
		if (isPrefix) {
			harmony.Patch(target, prefix: hm);
		} else {
			harmony.Patch(target, postfix: hm);
		}
	}

	/// <summary>Suppresses vanilla <c>Circuitboard.SetMainScreenVisibility</c> on managed hosts.</summary>
	private static bool CircuitboardSetMainScreenVisibilityPrefix(Circuitboard __instance) =>
		!__instance.TryGetComponent(out ManagedCircuitboardHost _);

	private static void CircuitboardAwakePostfix(Circuitboard __instance) {
		if (__instance.TryGetComponent(out ManagedCircuitboardHost host)) {
			host.OnCircuitboardAwake(__instance);
		}
	}

	private static void MotherboardOnInsertedToComputerPostfix(Motherboard __instance) {
		if (__instance.TryGetComponent(out ManagedCircuitboardHost host)) {
			host.ClearStaleConsoleError();
		}
	}

	private static void CircuitboardSetModePostfix(Circuitboard __instance, bool isNormal) {
		if (__instance.TryGetComponent(out ManagedCircuitboardHost host)) {
			host.HandleModeChanged(isNormal);
		}
	}

	private static bool CircuitboardSerializeSavePrefix(Circuitboard __instance, ref ThingSaveData __result) {
		if (__instance.TryGetComponent(out ManagedCircuitboardHost host)) {
			ThingSaveData savedData = host.CreateSaveData();
			if (savedData != null) {
				__instance.InitialiseSaveData(ref savedData);
				__result = savedData;
				return false;
			}
		}
		return true;
	}

	private static void CircuitboardInitialiseSaveDataPostfix(Circuitboard __instance, ref ThingSaveData savedData) {
		if (savedData != null && __instance.TryGetComponent(out ManagedCircuitboardHost host)) {
			host.WriteSavePayload(savedData);
		}
	}

	private static void CircuitboardDeserializeSavePostfix(Circuitboard __instance, ThingSaveData saveData) {
		if (saveData != null && __instance.TryGetComponent(out ManagedCircuitboardHost host)) {
			host.ReadSavePayload(saveData);
		}
	}

	private static ManagedCircuitboardHost GetHostedBoard(Computer computer) =>
		!ReferenceEquals(computer, null)
		&& !ReferenceEquals(computer.CurrentMotherboard, null)
		&& CircuitboardScreenHost.TryGetForMotherboard(computer.CurrentMotherboard, out ManagedCircuitboardHost host)
			? host
			: null;

	private static bool ConsoleCanLogicReadPrefix(ConsoleDevice __instance, LogicType logicType, ref bool __result) {
		ManagedCircuitboardHost host = GetHostedBoard(__instance);
		if (host != null && host.CanReadLogic(logicType)) {
			__result = true;
			return false;
		}
		return true;
	}

	private static bool DeviceCanLogicWritePrefix(Device __instance, LogicType logicType, ref bool __result) {
		if (__instance is ConsoleDevice console) {
			ManagedCircuitboardHost host = GetHostedBoard(console);
			if (host != null && host.CanWriteLogic(logicType)) {
				__result = true;
				return false;
			}
		}
		return true;
	}

	private static bool ConsoleGetLogicValuePrefix(ConsoleDevice __instance, LogicType logicType, ref double __result) {
		ManagedCircuitboardHost host = GetHostedBoard(__instance);
		if (host != null && host.CanReadLogic(logicType)) {
			__result = host.GetLogicValue(logicType);
			return false;
		}
		return true;
	}

	private static bool DeviceSetLogicValuePrefix(Device __instance, LogicType logicType, double value) {
		if (__instance is ConsoleDevice console) {
			ManagedCircuitboardHost host = GetHostedBoard(console);
			if (host != null && host.SetLogicValue(logicType, value)) {
				return false;
			}
		}
		return true;
	}
}
