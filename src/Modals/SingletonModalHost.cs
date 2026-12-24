// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using UnityEngine;

namespace Stationeers.UiKit;

/// <summary>
/// Reusable singleton lifecycle host for <see cref="ModalWindowBase"/> subclasses, managing
/// lazy <c>DontDestroyOnLoad</c> instantiation, world-clear reset, and safe destruction.
/// </summary>
public sealed class SingletonModalHost<T> where T : ModalWindowBase {
	private readonly string _hostObjectName;
	private T _instance;

	/// <summary>Creates a singleton modal host with the given <see cref="GameObject"/> name.</summary>
	public SingletonModalHost(string hostObjectName) {
		_hostObjectName = string.IsNullOrEmpty(hostObjectName) ? typeof(T).Name + "_Host" : hostObjectName;
	}

	/// <summary>Returns the current instance if created and alive, or <c>null</c>.</summary>
	public T Current => _instance != null ? _instance : null;

	/// <summary>Returns <c>true</c> if the hosted modal exists and currently holds modal input.</summary>
	public bool IsOpen => _instance != null && _instance.HasModalInput;

	/// <summary>
	/// Returns the singleton modal instance, lazily creating a <c>DontDestroyOnLoad</c> host
	/// <see cref="GameObject"/> on non-headless builds.
	/// </summary>
	public T GetOrCreate() {
		if (UiPrimitives.IsHeadless) {
			return null;
		}
		if (_instance != null) {
			return _instance;
		}
		GameObject host = new(_hostObjectName);
		Object.DontDestroyOnLoad(host);
		_instance = host.AddComponent<T>();
		return _instance;
	}

	/// <summary>Clears the cached reference when the modal destroys itself.</summary>
	public void NotifyDestroyed(T instance) {
		if (ReferenceEquals(_instance, instance)) {
			_instance = null;
		}
	}

	/// <summary>Closes and destroys the hosted modal (call on <c>WorldManager.ClearWorld</c> or shutdown).</summary>
	public void Reset() {
		if (_instance == null) {
			return;
		}
		T old = _instance;
		_instance = null;
		old.CloseModal();
		Object.Destroy(old.gameObject);
	}
}
