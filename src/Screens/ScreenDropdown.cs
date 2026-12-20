// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using Assets.Scripts.UI;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Stationeers.UiKit;

/// <summary>
/// WorldSpace <see cref="TMP_Dropdown"/> subclass that reparents its open popup out of enclosing
/// <see cref="RectMask2D"/> scroll viewports, clamps horizontal bounds inside the host screen,
/// flips upward when near the bottom bezel, and wires <see cref="MyGraphicsRaycaster"/> onto its blocker.
/// </summary>
internal sealed class ScreenDropdown : TMP_Dropdown {
	private static readonly RectTransform NoHostRect = null;

	/// <summary>Minimum popup width in virtual pixels (0 uses the trigger width).</summary>
	public float MinPopupWidth { get; set; }

	private GameObject _activeList;

	/// <inheritdoc />
	public override void OnPointerClick(PointerEventData eventData) {
		base.OnPointerClick(eventData);
		PositionActiveList();
	}

	/// <inheritdoc />
	public override void OnSubmit(BaseEventData eventData) {
		base.OnSubmit(eventData);
		PositionActiveList();
	}

	/// <inheritdoc />
	protected override GameObject CreateDropdownList(GameObject template) {
		_activeList = base.CreateDropdownList(template);
		return _activeList;
	}

	/// <inheritdoc />
	protected override void DestroyDropdownList(GameObject dropdownList) {
		if (_activeList == dropdownList) {
			_activeList = null;
		}
		base.DestroyDropdownList(dropdownList);
	}

	/// <inheritdoc />
	protected override GameObject CreateBlocker(Canvas rootCanvas) {
		GameObject blocker = base.CreateBlocker(rootCanvas);
		if (blocker != null) {
			if (blocker.GetComponent<MyGraphicsRaycaster>() == null) {
				blocker.AddComponent<MyGraphicsRaycaster>();
			}
			SyncFreeCursorRaycaster(blocker, UsesFreeCursorRaycaster(rootCanvas));
		}
		return blocker;
	}

	/// <summary>
	/// Reparents the open dropdown popup to the enclosing screen viewport (escaping scroll masks)
	/// and positions it below or above the trigger within the visible screen bounds.
	/// </summary>
	private void PositionActiveList() {
		if (_activeList == null) return;
		RectTransform listRt = _activeList.transform as RectTransform;
		RectTransform triggerRt = transform as RectTransform;
		RectTransform hostRt = ResolvePopupHost();
		if (listRt == null || triggerRt == null || hostRt == null) return;

		ReparentActiveList(listRt, hostRt);
		ApplyPopupBounds(listRt, triggerRt, hostRt);
	}

	private void ReparentActiveList(RectTransform listRt, RectTransform hostRt) {
		listRt.SetParent(hostRt, worldPositionStays: false);
		if (!_activeList.TryGetComponent(out LayoutElement listLe)) {
			listLe = _activeList.AddComponent<LayoutElement>();
		}
		listLe.ignoreLayout = true;
		listRt.SetAsLastSibling();
		listRt.localScale = Vector3.one;
		listRt.localRotation = Quaternion.identity;

		Canvas hostCanvas = hostRt.GetComponentInParent<Canvas>();
		SyncFreeCursorRaycaster(_activeList, UsesFreeCursorRaycaster(hostCanvas != null ? hostCanvas.rootCanvas : null));
	}

	private void ApplyPopupBounds(RectTransform listRt, RectTransform triggerRt, RectTransform hostRt) {
		const float margin = 12f;
		const float itemHeight = 30f;
		const float viewportPaddingY = 12f;
		const int maxVisibleItems = 5;

		Vector3[] corners = new Vector3[4];
		triggerRt.GetWorldCorners(corners);
		Vector3 bl = hostRt.InverseTransformPoint(corners[0]);
		Vector3 tl = hostRt.InverseTransformPoint(corners[1]);
		Vector3 tr = hostRt.InverseTransformPoint(corners[2]);

		Rect hostRect = hostRt.rect;
		float triggerWidth = Mathf.Abs(tr.x - tl.x);
		float maxHostWidth = Mathf.Max(80f, hostRect.width - margin * 2f);
		float popupWidth = Mathf.Clamp(Mathf.Max(triggerWidth, MinPopupWidth), 60f, maxHostWidth);

		float fullContentHeight = ComputeFullContentHeight(itemHeight);
		float maxUncappedHeight = Mathf.Min(fullContentHeight, maxVisibleItems * itemHeight) + viewportPaddingY;

		float spaceBelow = bl.y - (hostRect.yMin + margin);
		float spaceAbove = (hostRect.yMax - margin) - tl.y;
		bool openUpward = spaceBelow < maxUncappedHeight && spaceAbove > spaceBelow;
		float finalHeight = Mathf.Min(maxUncappedHeight, Mathf.Max(itemHeight + viewportPaddingY, openUpward ? spaceAbove : spaceBelow));

		ConfigurePopupScroll(fullContentHeight + viewportPaddingY, finalHeight);

		float minLeft = hostRect.xMin + margin;
		float maxLeft = hostRect.xMax - margin - popupWidth;
		float leftX = maxLeft < minLeft ? minLeft : Mathf.Clamp(bl.x, minLeft, maxLeft);

		listRt.anchorMin = new Vector2(0.5f, 0.5f);
		listRt.anchorMax = new Vector2(0.5f, 0.5f);
		listRt.sizeDelta = new Vector2(popupWidth, finalHeight);
		listRt.pivot = openUpward ? new Vector2(0f, 0f) : new Vector2(0f, 1f);
		listRt.localPosition = new Vector3(leftX, openUpward ? tl.y + 3f : bl.y - 3f, 0f);
	}

	private float ComputeFullContentHeight(float itemHeight) {
		// TMP_Dropdown.Show() shrinks the popup root to Content height without preserving the Viewport's
		// 12px vertical border inset, clipping the last item. Compute exact height from option count + inset.
		int optionCount = Mathf.Max(1, options != null ? options.Count : 1);
		float fullContentHeight = optionCount * itemHeight;
		ScrollRect sr = _activeList.GetComponent<ScrollRect>();
		if (sr != null && sr.content != null && sr.content.sizeDelta.y > fullContentHeight) {
			fullContentHeight = sr.content.sizeDelta.y;
		}
		return fullContentHeight;
	}

	private void ConfigurePopupScroll(float requiredHeight, float finalHeight) {
		ScrollRect sr = _activeList.GetComponent<ScrollRect>();
		if (sr == null) return;
		sr.vertical = finalHeight < (requiredHeight - 0.5f);
		sr.verticalNormalizedPosition = 1f;
	}

	private RectTransform ResolvePopupHost() {
		ScreenViewportScaler scaler = GetComponentInParent<ScreenViewportScaler>();
		if (scaler != null && scaler.Viewport != null) {
			return scaler.Viewport;
		}
		Canvas canvas = GetComponentInParent<Canvas>();
		return canvas != null ? canvas.rootCanvas.transform as RectTransform : NoHostRect;
	}

	private static bool UsesFreeCursorRaycaster(Canvas rootCanvas) {
		if (rootCanvas == null) return false;
		GraphicRaycaster[] raycasters = rootCanvas.GetComponents<GraphicRaycaster>();
		for (int i = 0; i < raycasters.Length; i++) {
			GraphicRaycaster r = raycasters[i];
			if (r != null && r.enabled && r.GetType() == typeof(GraphicRaycaster)) {
				return true;
			}
		}
		return false;
	}

	private static void SyncFreeCursorRaycaster(GameObject target, bool enabled) {
		if (target == null) return;
		GraphicRaycaster plain = null;
		GraphicRaycaster[] raycasters = target.GetComponents<GraphicRaycaster>();
		for (int i = 0; i < raycasters.Length; i++) {
			GraphicRaycaster r = raycasters[i];
			if (r != null && r.GetType() == typeof(GraphicRaycaster)) {
				plain = r;
				break;
			}
		}
		if (enabled) {
			if (plain == null) {
				plain = target.AddComponent<GraphicRaycaster>();
			}
			if (!plain.enabled) {
				plain.enabled = true;
			}
		} else if (plain != null && plain.enabled) {
			plain.enabled = false;
		}
	}
}

/// <summary>
/// Flips a WorldSpace dropdown item's label ink between <see cref="ScreenTheme.TextDark"/> (selected
/// on white highlight) and <see cref="ScreenTheme.TextPrimary"/> (unselected on dark slate).
/// </summary>
internal sealed class ScreenDropdownItemContrast : MonoBehaviour {
	/// <summary>Dropdown option label whose ink colour flips on selection.</summary>
	public TextMeshProUGUI Label;

	private Toggle _toggle;

	private void Awake() {
		_toggle = GetComponent<Toggle>();
		if (_toggle != null) {
			_toggle.onValueChanged.AddListener(Apply);
		}
	}

	private void OnEnable() {
		if (_toggle != null) {
			Apply(_toggle.isOn);
		}
	}

	private void OnDestroy() {
		if (_toggle != null) {
			_toggle.onValueChanged.RemoveListener(Apply);
		}
	}

	/// <summary>
	/// Sets the option label ink to dark when selected or light when unselected.
	/// </summary>
	private void Apply(bool selected) {
		if (Label != null) {
			Label.color = selected ? ScreenTheme.TextDark : ScreenTheme.TextPrimary;
		}
	}
}
