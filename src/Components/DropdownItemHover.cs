// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Stationeers.UiKit;

/// <summary>
/// Drives hover background highlighting on cloned <see cref="TMPro.TMP_Dropdown"/> items.
/// Unity's <see cref="ColorBlock"/> with a transparent normal colour gets culled by
/// <see cref="CanvasRenderer"/> on runtime-cloned items, so hover tinting is applied directly.
/// </summary>
public sealed class DropdownItemHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler {
	/// <summary>Row background graphic tinted on pointer enter and exit.</summary>
	public Image Background;

	/// <summary>Background colour when not hovered.</summary>
	public Color NormalColor = Color.clear;

	/// <summary>Background colour while hovered.</summary>
	public Color HoverColor = UiTheme.DropdownItemHover;

	private void OnEnable() {
		if (Background != null) Background.color = NormalColor;
	}

	/// <inheritdoc />
	public void OnPointerEnter(PointerEventData eventData) {
		if (Background != null) Background.color = HoverColor;
	}

	/// <inheritdoc />
	public void OnPointerExit(PointerEventData eventData) {
		if (Background != null) Background.color = NormalColor;
	}
}
