// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using UnityEngine;
using UnityEngine.Rendering;

namespace Stationeers.UiKit;

/// <summary>
/// Lazy-loaded flat procedural sprites for in-game Computer and Console screens.
/// </summary>
public static class ScreenAssets {
	private static bool _loaded;

	private static Sprite _flatFill;
	private static Sprite _framedPanel;
	private static Sprite _framedWell;
	private static Sprite _dropdownPopup;
	private static Sprite _padFill;
	private static Sprite _roundedSurface;
	private static Sprite _pillFill;
	private static Sprite _chevronUp;
	private static Sprite _chevronDown;
	private static Sprite _clearCross;
	private static Sprite _settingsGear;
	private static Sprite _trashCan;
	private static Sprite _circleFill;
	private static Sprite _circleRing;
	private static Material _matteLcdMaterial;

	/// <summary>Sharp 2 px-radius white fill sprite for terminal buttons, tabs, and rows.</summary>
	public static Sprite FlatFill    { get { EnsureLoaded(); return _flatFill; } }

	/// <summary>9-sliced dark panel sprite with a crisp 2 px steel border (Comms Terminal style).</summary>
	public static Sprite FramedPanel { get { EnsureLoaded(); return _framedPanel; } }

	/// <summary>9-sliced sunken well sprite with a 1 px steel border for lists and prompt fields.</summary>
	public static Sprite FramedWell    { get { EnsureLoaded(); return _framedWell; } }

	/// <summary>9-sliced dark floating popup sprite with a 1 px steel border for WorldSpace dropdowns.</summary>
	public static Sprite DropdownPopup { get { EnsureLoaded(); return _dropdownPopup; } }

	/// <summary>9-sliced 8 px-radius white fill sprite for chunky Wall Console action pads.</summary>
	public static Sprite PadFill        { get { EnsureLoaded(); return _padFill; } }

	/// <summary>9-sliced white fill sprite with generous rounded corners for full-face Console displays.</summary>
	public static Sprite RoundedSurface { get { EnsureLoaded(); return _roundedSurface; } }

	/// <summary>9-sliced pill sprite for horizontal and vertical gauge bars.</summary>
	public static Sprite PillFill    { get { EnsureLoaded(); return _pillFill; } }

	/// <summary>Upward triangle icon for step-scroll buttons.</summary>
	public static Sprite ChevronUp   { get { EnsureLoaded(); return _chevronUp; } }

	/// <summary>Downward triangle icon for dropdowns and step-scroll buttons.</summary>
	public static Sprite ChevronDown { get { EnsureLoaded(); return _chevronDown; } }

	/// <summary>Diagonal cross icon for clear buttons.</summary>
	public static Sprite ClearCross      { get { EnsureLoaded(); return _clearCross; } }

	/// <summary>Gear icon for settings and style buttons.</summary>
	public static Sprite SettingsGear    { get { EnsureLoaded(); return _settingsGear; } }

	/// <summary>Trash-can icon for delete buttons.</summary>
	public static Sprite TrashCan        { get { EnsureLoaded(); return _trashCan; } }

	/// <summary>Anti-aliased solid white circle sprite for badges and status dots.</summary>
	public static Sprite CircleFill      { get { EnsureLoaded(); return _circleFill; } }

	/// <summary>Anti-aliased hollow white circle ring sprite for pulsing pings and map markers.</summary>
	public static Sprite CircleRing      { get { EnsureLoaded(); return _circleRing; } }

	/// <summary>
	/// Shared PBR transparent matte LCD glass material rendered in front of WorldSpace console screens
	/// so scene lighting and reflections produce a soft anti-glare sheen over the UI.
	/// </summary>
	public static Material MatteLcdMaterial {
		get {
			if (_matteLcdMaterial == null) {
				_matteLcdMaterial = CreateMatteLcdMaterial();
			}
			return _matteLcdMaterial;
		}
	}

	private static Material CreateMatteLcdMaterial() {
		Shader shader = Shader.Find("Standard");
		if (shader == null) {
			return null;
		}

		Material mat = new(shader) {
			name = "StationeersUiKit_MatteLcdGlass",
			hideFlags = HideFlags.HideAndDontSave
		};

		// Standard Transparent mode (premultiplied alpha): keeps physical Fresnel/specular
		// reflections at full strength while keeping diffuse tint barely perceptible (5% alpha).
		mat.SetFloat("_Mode", 3f);
		mat.SetInt("_SrcBlend", (int)BlendMode.One);
		mat.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
		mat.SetInt("_ZWrite", 0);
		mat.DisableKeyword("_ALPHATEST_ON");
		mat.DisableKeyword("_ALPHABLEND_ON");
		mat.EnableKeyword("_ALPHAPREMULTIPLY_ON");
		mat.renderQueue = 3050;

		mat.SetColor("_Color", new Color(0.80f, 0.85f, 0.90f, 0.05f));
		mat.SetFloat("_Metallic", 0.04f);
		mat.SetFloat("_Glossiness", 0.62f);
		return mat;
	}

	/// <summary>
	/// Generates all screen sprites if they have not been created yet.
	/// Called automatically on first access to any property.
	/// </summary>
	public static void EnsureLoaded() {
		if (_loaded && _framedPanel != null) {
			return;
		}

		_flatFill = ProceduralSprites.CreateRounded(16, 16, radius: 2, borderWidth: 0, Color.white, Color.clear);
		_framedPanel = ProceduralSprites.CreateRounded(
			32, 32, radius: 2, borderWidth: 2, ScreenTheme.PanelFill, ScreenTheme.PanelBorder);
		_framedWell = ProceduralSprites.CreateRounded(
			32, 32, radius: 2, borderWidth: 1, ScreenTheme.WellFill, ScreenTheme.PanelBorder);
		_dropdownPopup = ProceduralSprites.CreateRounded(
			32, 32, radius: 4, borderWidth: 1, ScreenTheme.DropdownPopupFill, ScreenTheme.PanelBorder);
		_padFill = ProceduralSprites.CreateRounded(48, 48, radius: 8, borderWidth: 0, Color.white, Color.clear);
		_roundedSurface = ProceduralSprites.CreateRounded(96, 96, radius: 38, borderWidth: 0, Color.white, Color.clear);
		_pillFill = ProceduralSprites.CreateRounded(32, 16, radius: 7, borderWidth: 0, Color.white, Color.clear);

		_chevronUp = ProceduralSprites.CreateTriangleUp(28);
		_chevronDown = ProceduralSprites.CreateTriangleDown(28);
		_clearCross = ProceduralSprites.CreateCross(24);
		_settingsGear = ProceduralSprites.CreateGear(28);
		_trashCan = ProceduralSprites.CreateTrashCan(28);
		_circleFill = ProceduralSprites.CreateCircle(96);
		_circleRing = ProceduralSprites.CreateCircleRing(96, thickness: 4f);

		_loaded = true;
	}
}
