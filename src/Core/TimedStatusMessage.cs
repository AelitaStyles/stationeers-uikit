// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

namespace Stationeers.UiKit;

/// <summary>
/// Pure C# transient status banner state tracking a short-lived user feedback message
/// (with error/status severity) that expires automatically after a configured duration.
/// </summary>
public sealed class TimedStatusMessage {
	private string _text = string.Empty;
	private bool _isError;
	private float _expiresAt;

	/// <summary>Sets a transient status message expiring at <paramref name="nowSeconds"/> + <paramref name="durationSeconds"/>.</summary>
	public void Set(string text, float nowSeconds, float durationSeconds = 4f, bool isError = false) {
		if (string.IsNullOrEmpty(text) || durationSeconds <= 0f) {
			Clear();
			return;
		}
		_text = text;
		_isError = isError;
		_expiresAt = nowSeconds + durationSeconds;
	}

	/// <summary>Returns <c>true</c> while a non-expired message is active at <paramref name="nowSeconds"/>.</summary>
	public bool IsActive(float nowSeconds) => !string.IsNullOrEmpty(_text) && nowSeconds < _expiresAt;

	/// <summary>Retrieves the active message and error flag at <paramref name="nowSeconds"/>, clearing expired state.</summary>
	public bool TryGetActive(float nowSeconds, out string text, out bool isError) {
		if (!IsActive(nowSeconds)) {
			Clear();
			text = string.Empty;
			isError = false;
			return false;
		}
		text = _text;
		isError = _isError;
		return true;
	}

	/// <summary>Immediately clears any active message.</summary>
	public void Clear() {
		_text = string.Empty;
		_isError = false;
		_expiresAt = 0f;
	}
}
