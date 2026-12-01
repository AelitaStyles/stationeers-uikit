// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Stationeers.UiKit;

/// <summary>
/// Builds bevelled buttons, settings-style pill tab bars, and checkboxes.
/// </summary>
public static class ButtonBuilder {
	/// <summary>
	/// Creates a raised bevelled button. Pass <paramref name="width"/> &lt;= 0 to stretch across its parent row.
	/// </summary>
	public static Button Create(
		Transform parent,
		string text,
		Action onClick,
		float height = 34f,
		float width = -1f,
		bool accentBorder = false,
		ButtonStyle style = ButtonStyle.Default
	) {
		GameObject child = UiPrimitives.CreateChild(
			parent, $"Btn_{text}", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));

		Sprite surface = style switch {
			ButtonStyle.Primary => UiAssets.PrimaryButtonSurface,
			ButtonStyle.Positive => UiAssets.PositiveButtonSurface,
			_ => UiAssets.ButtonSurface
		};

		Image background = UiPrimitives.ConfigureSlicedImage(
			child.GetComponent<Image>(), surface, Color.white);

		Button button = UiPrimitives.ConfigureButton(
			child.GetComponent<Button>(), background, UiTheme.RaisedControlColors, onClick);

		UiPrimitives.SetFixedSize(child.GetComponent<LayoutElement>(), width, height);

		if (accentBorder) {
			UiPrimitives.CreateStretchedImage(
				child.transform, "Outline", UiAssets.AccentOutline, UiTheme.WithAlpha(UiTheme.AccentOrange, 0.7f));
		}

		UiPrimitives.CreateCenteredLabel(child.transform, text, 16f, UiTheme.TextPrimary, paddingX: 8f, paddingY: 2f);
		UiAudio.Attach(child, accentClick: accentBorder || style != ButtonStyle.Default);
		return button;
	}

	/// <summary>
	/// Creates a horizontal tab bar container that distributes child tabs evenly across its width.
	/// </summary>
	public static GameObject CreateTabBar(Transform parent, string name = "TabBar") {
		GameObject row = UiPrimitives.CreateChild(
			parent, name, typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));

		UiPrimitives.ConfigureHorizontalLayout(
			row.GetComponent<HorizontalLayoutGroup>(), spacing: 6f, expandWidth: true, expandHeight: true);

		UiPrimitives.SetFixedHeight(row.GetComponent<LayoutElement>(), 32f);
		return row;
	}

	/// <summary>
	/// Creates an inactive pill tab button inside a <paramref name="tabBar"/>.
	/// </summary>
	public static Button CreateTab(Transform tabBar, string label, Action onClick) {
		GameObject child = UiPrimitives.CreateChild(
			tabBar, $"Tab_{label}", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));

		Image background = UiPrimitives.ConfigureSlicedImage(
			child.GetComponent<Image>(), UiAssets.TabFill, Color.white);

		Button button = UiPrimitives.ConfigureButton(
			child.GetComponent<Button>(), background, UiTheme.TabColors(active: false), onClick);

		UiPrimitives.SetFixedHeight(child.GetComponent<LayoutElement>(), 32f, flexibleWidth: 1f);

		UiPrimitives.CreateCenteredLabel(
			child.transform,
			(label ?? string.Empty).ToUpperInvariant(),
			14f,
			UiTheme.TextPrimary,
			paddingX: 6f,
			paddingY: 2f,
			characterSpacing: 1f
		);
		UiAudio.Attach(child);

		return button;
	}

	/// <summary>
	/// Updates a tab button's colours to reflect whether it is currently selected.
	/// </summary>
	public static void SetTabActive(Button tabButton, bool active) {
		if (tabButton == null) return;
		tabButton.colors = UiTheme.TabColors(active);
	}

	/// <summary>
	/// Creates a labelled checkbox toggle.
	/// </summary>
	public static Toggle CreateCheckbox(Transform parent, string label, Action<bool> onChanged) {
		GameObject child = UiPrimitives.CreateChild(
			parent, $"Checkbox_{label}",
			typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(Toggle), typeof(LayoutElement));

		HorizontalLayoutGroup layout = child.GetComponent<HorizontalLayoutGroup>();
		layout.spacing = 12f;
		layout.childControlWidth = false;
		layout.childControlHeight = false;
		layout.childForceExpandWidth = false;
		layout.childForceExpandHeight = false;
		layout.childAlignment = TextAnchor.MiddleLeft;

		UiPrimitives.SetFixedHeight(child.GetComponent<LayoutElement>(), 26f, flexibleWidth: 0f);

		TextMeshProUGUI textLabel = UiPrimitives.CreateLabel(child.transform, label, 14f, UiTheme.TextPrimary);
		textLabel.enableWordWrapping = false;
		textLabel.raycastTarget = false;
		textLabel.rectTransform.sizeDelta = new Vector2(150f, 22f);

		GameObject box = UiPrimitives.CreateChild(child.transform, "Box", typeof(RectTransform), typeof(Image));
		box.GetComponent<RectTransform>().sizeDelta = new Vector2(22f, 22f);
		Image boxImage = UiPrimitives.ConfigureSlicedImage(
			box.GetComponent<Image>(), UiAssets.ControlFill, Color.white);
		UiPrimitives.CreateStretchedImage(box.transform, "Rim", UiAssets.AccentOutline, UiTheme.ButtonRim);

		Image checkmark = UiPrimitives.CreateStretchedImage(
			box.transform, "Checkmark", UiAssets.Checkmark, Color.white,
			raycastTarget: false, sliced: false,
			offsetMin: new Vector2(3f, 3f), offsetMax: new Vector2(-3f, -3f));
		checkmark.preserveAspect = true;

		Toggle toggle = child.GetComponent<Toggle>();
		toggle.navigation = UiPrimitives.NoNavigation;
		toggle.targetGraphic = boxImage;
		toggle.graphic = checkmark;
		toggle.colors = UiTheme.CheckboxColors;
		toggle.onValueChanged.AddListener(value => {
			UiAudio.PlayToggle(value);
			onChanged?.Invoke(value);
		});
		UiAudio.Attach(child, playClick: false, playHover: true);

		return toggle;
	}

	/// <summary>
	/// Creates a colour swatch button with an inset fill and returns its highlightable outer border <see cref="Image"/>.
	/// </summary>
	public static Image CreateColorSwatch(
		Transform parent,
		Color swatchColor,
		Action onClick,
		float height = 26f,
		float minWidth = 24f
	) {
		Image border = UiPrimitives.CreateColorSwatchCell(
			parent, "Swatch", swatchColor, UiTheme.SwatchBorder, height, minWidth, onClick);
		UiAudio.Attach(border.gameObject);
		return border;
	}

	/// <summary>
	/// Updates the text on a UI button's child label if present.
	/// </summary>
	public static void SetLabel(Button button, string text) {
		if (button == null) return;
		TextMeshProUGUI label = button.GetComponentInChildren<TextMeshProUGUI>(true);
		if (label != null) {
			label.text = text ?? string.Empty;
		}
	}
}
