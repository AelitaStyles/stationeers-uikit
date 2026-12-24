// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Stationeers.UiKit;

/// <summary>
/// Builds 3D crosshair-friendly buttons, Wall Console action pads, terminal toggles,
/// and Comms-style underline/block tab bars for in-game screens.
/// </summary>
public static class ScreenButtonBuilder {
	private const string TitleLabelName = "TitleLabel";
	private const string SubtitleLabelName = "SubtitleLabel";
	private const string TabUnderlineName = "Underline";

	/// <summary>
	/// Creates a flat terminal button for Computer and Console screens.
	/// </summary>
	public static Button Create(
		Transform parent,
		string text,
		Action onClick,
		float height = 34f,
		float width = -1f,
		ScreenVariant variant = ScreenVariant.Neutral
	) {
		GameObject child = UiPrimitives.CreateChild(
			parent, $"Btn_{text}", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));

		Image background = UiPrimitives.ConfigureSlicedImage(
			child.GetComponent<Image>(), ScreenAssets.FlatFill, Color.white);

		Button button = UiPrimitives.ConfigureButton(
			child.GetComponent<Button>(), background, ScreenTheme.InteractiveColors(variant), onClick);
		ScreenAudio.Attach(child);

		UiPrimitives.SetFixedSize(child.GetComponent<LayoutElement>(), width, height);

		Color textColor = ScreenTheme.GetVariantColors(variant).text;
		TextMeshProUGUI label = UiPrimitives.CreateCenteredLabel(
			child.transform, text, fontSize: 15f, color: textColor,
			paddingX: 8f, paddingY: 2f, style: FontStyles.Bold);
		label.gameObject.name = TitleLabelName;
		label.enableWordWrapping = false;
		label.overflowMode = TextOverflowModes.Ellipsis;

		return button;
	}

	/// <summary>
	/// Updates the title text on a screen button created by <see cref="Create"/>.
	/// </summary>
	public static void SetLabel(Button button, string text) {
		TextMeshProUGUI label = FindTitleLabel(button);
		if (label != null) {
			label.text = text ?? string.Empty;
		}
	}

	/// <summary>
	/// Updates the colour variant and label colour of a screen button created by <see cref="Create"/>.
	/// </summary>
	public static void SetVariant(Button button, ScreenVariant variant) {
		if (button == null) return;
		button.colors = ScreenTheme.InteractiveColors(variant);
		TextMeshProUGUI label = FindTitleLabel(button);
		if (label != null) {
			label.color = ScreenTheme.GetVariantColors(variant).text;
		}
	}

	/// <summary>
	/// Creates a large Wall Console button for fast crosshair clicking.
	/// Pass <paramref name="subtitle"/> for a two-line card (<c>Label</c> / <b>Value</b>),
	/// or leave <paramref name="height"/> &lt;= 0 to fill the console face.
	/// </summary>
	public static Button CreateActionPad(
		Transform parent,
		string title,
		Action onClick,
		ScreenVariant variant = ScreenVariant.Light,
		string subtitle = null,
		float height = -1f,
		float width = -1f
	) => ScreenTabAndPadHelpers.CreateActionPad(parent, title, onClick, variant, subtitle, height, width);

	/// <summary>
	/// Updates an action pad's colour variant and optional title/subtitle text in-place.
	/// </summary>
	public static void SetActionPadState(Button pad, ScreenVariant variant, string title = null, string subtitle = null) {
		if (pad == null) return;
		pad.colors = ScreenTheme.InteractiveColors(variant);
		Color textColor = ScreenTheme.GetVariantColors(variant).text;

		Transform subtitleTransform = pad.transform.Find(SubtitleLabelName);
		Transform titleTransform = pad.transform.Find(TitleLabelName);

		if (titleTransform != null && titleTransform.TryGetComponent(out TextMeshProUGUI titleLabel)) {
			titleLabel.color = subtitleTransform != null ? UiTheme.WithAlpha(textColor, 0.85f) : textColor;
			if (title != null) {
				titleLabel.text = subtitleTransform == null ? title.ToUpperInvariant() : title;
			}
		}
		if (subtitleTransform != null && subtitleTransform.TryGetComponent(out TextMeshProUGUI subtitleLabel)) {
			subtitleLabel.color = textColor;
			if (subtitle != null) {
				subtitleLabel.text = subtitle;
			}
		}
	}

	/// <summary>
	/// Creates a flat terminal toggle row with a labelled state pill (<c>ON</c> / <c>OFF</c>).
	/// </summary>
	public static Toggle CreateToggle(
		Transform parent,
		string label,
		bool initialValue,
		Action<bool> onChanged,
		float height = 34f
	) => ScreenControlButtonHelpers.CreateToggle(parent, label, initialValue, onChanged, height);

	/// <summary>
	/// Updates a screen toggle's state and <c>ON</c> / <c>OFF</c> status badge without firing
	/// <see cref="Toggle.onValueChanged"/> (safe for applying network state updates).
	/// </summary>
	public static void SetToggleState(Toggle toggle, bool isOn) =>
		ScreenControlButtonHelpers.SetToggleState(toggle, isOn);

	/// <summary>
	/// Creates a compact flat terminal button suitable for tablet toolbars, tabs, and unit toggles.
	/// </summary>
	public static Button CreateCompactButton(
		Transform parent,
		string text,
		Action onClick,
		float width = -1f,
		float height = 22f,
		float fontSize = 11f,
		ScreenVariant variant = ScreenVariant.Neutral
	) {
		Button btn = Create(parent, text, onClick, height: height, width: width, variant: variant);
		TextMeshProUGUI label = btn.GetComponentInChildren<TextMeshProUGUI>(true);
		if (label != null) {
			label.fontSize = fontSize;
		}
		if (width <= 0f) {
			LayoutElement le = btn.GetComponent<LayoutElement>();
			if (le != null) {
				le.flexibleWidth = 1f;
			}
		}
		return btn;
	}

	/// <summary>Updates a segmented filter/tab button's active visual state.</summary>
	public static void SetSegmentedActive(Button button, bool active) {
		if (button == null) {
			return;
		}
		SetVariant(button, active ? ScreenVariant.Light : ScreenVariant.Neutral);
	}

	/// <summary>
	/// Creates a Comms-style horizontal tab strip (can be placed directly inside a header row or panel).
	/// </summary>
	public static GameObject CreateTabBar(Transform parent, string name = "TabBar", float height = 30f) =>
		ScreenTabAndPadHelpers.CreateTabBar(parent, name, height);

	/// <summary>
	/// Creates a Comms-style tab button (2 px steel underline when inactive, solid steel block when active).
	/// </summary>
	public static Button CreateTab(Transform tabBar, string label, Action onClick, float width = 112f) =>
		ScreenTabAndPadHelpers.CreateTab(tabBar, label, onClick, width);

	/// <summary>
	/// Toggles a Comms-style tab between its active steel-block state and inactive underlined state.
	/// </summary>
	public static void SetTabActive(Button tabButton, bool active) {
		if (tabButton == null) return;
		tabButton.colors = ScreenTheme.TabColors(active);

		Transform underline = tabButton.transform.Find(TabUnderlineName);
		if (underline != null) {
			underline.gameObject.SetActive(!active);
		}

		TextMeshProUGUI label = FindTitleLabel(tabButton);
		if (label != null) {
			label.color = active ? ScreenTheme.TextDark : ScreenTheme.TextPrimary;
		}
	}

	/// <summary>
	/// Creates a square icon button for WorldSpace screens (e.g. settings, clear, or step-scroll buttons).
	/// </summary>
	public static Button CreateIconButton(
		Transform parent,
		string name,
		Sprite iconSprite,
		Action onClick,
		float size = 38f,
		ScreenVariant variant = ScreenVariant.Neutral
	) {
		GameObject child = UiPrimitives.CreateChild(
			parent, name, typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));

		Image background = UiPrimitives.ConfigureSlicedImage(
			child.GetComponent<Image>(), ScreenAssets.FlatFill, Color.white);

		Button button = UiPrimitives.ConfigureButton(
			child.GetComponent<Button>(), background, ScreenTheme.InteractiveColors(variant), onClick);
		ScreenAudio.Attach(child);

		UiPrimitives.SetFixedSize(child.GetComponent<LayoutElement>(), size, size);

		Color iconColor = ScreenTheme.GetVariantColors(variant).text;
		Image icon = UiPrimitives.CreateStretchedImage(
			child.transform, "Icon", iconSprite, iconColor,
			raycastTarget: false, sliced: false,
			offsetMin: new Vector2(7f, 7f), offsetMax: new Vector2(-7f, -7f));
		icon.preserveAspect = true;

		return button;
	}

	/// <summary>
	/// Updates the icon sprite on an icon button created by <see cref="CreateIconButton"/>.
	/// </summary>
	public static void SetIcon(Button iconButton, Sprite iconSprite) {
		if (iconButton == null) return;
		Transform iconTransform = iconButton.transform.Find("Icon");
		if (iconTransform != null && iconTransform.TryGetComponent(out Image icon)) {
			icon.sprite = iconSprite;
			icon.enabled = iconSprite != null;
		}
	}

	/// <summary>
	/// Finds the primary title label on <paramref name="button"/>, falling back to any child TMP label.
	/// </summary>
	private static TextMeshProUGUI FindTitleLabel(Button button) {
		if (button == null) return null;
		Transform titleTransform = button.transform.Find(TitleLabelName);
		return titleTransform != null
			? titleTransform.GetComponent<TextMeshProUGUI>()
			: button.GetComponentInChildren<TextMeshProUGUI>(true);
	}

	/// <summary>
	/// Creates a labelled <c>&lt; Value &gt;</c> stepper row for WorldSpace console and fabricator screens.
	/// Returns the centred value label for live updates.
	/// </summary>
	public static TextMeshProUGUI CreateStepperRow(
		Transform parent,
		string title,
		string initialValue,
		Action<int> onStep,
		float height = 30f,
		float buttonWidth = 34f,
		float spacing = 6f
	) => ScreenStepperHelpers.CreateStepperRow(parent, title, initialValue, onStep, height, buttonWidth, spacing);

	/// <summary>
	/// Creates a compact inline checkbox (sunken square tick-box with <see cref="UiAssets.Checkmark"/>
	/// beside a label) for WorldSpace terminal toolbars.
	/// </summary>
	public static Toggle CreateCheckbox(
		Transform parent,
		string label,
		bool initialValue,
		Action<bool> onChanged,
		float width = 76f,
		float height = 24f,
		float fontSize = 11f
	) => ScreenCheckboxHelpers.CreateCheckbox(parent, label, initialValue, onChanged, width, height, fontSize);
}

/// <summary>
/// Tracks the <c>ON</c> / <c>OFF</c> status badge created by <see cref="ScreenButtonBuilder.CreateToggle"/>
/// so <see cref="ScreenButtonBuilder.SetToggleState"/> can keep it in sync on network updates.
/// </summary>
internal sealed class ScreenToggleBadge : MonoBehaviour {
	/// <summary>Status pill background graphic.</summary>
	public Image PillBg;

	/// <summary>Status pill text label.</summary>
	public TextMeshProUGUI PillText;

	/// <summary>
	/// Updates the pill colour and <c>ON</c> / <c>OFF</c> text to match <paramref name="isOn"/>.
	/// </summary>
	public void UpdateVisual(bool isOn) {
		ScreenDisplayBuilder.SetStatusBadge(
			PillBg, PillText, isOn ? "ON" : "OFF", isOn ? ScreenVariant.Success : ScreenVariant.Neutral);
	}
}
