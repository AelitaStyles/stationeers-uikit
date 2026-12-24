# Stationeers UI Kit

Code-only uGUI (`UnityEngine.UI` + `TextMeshPro`) library for Stationeers BepInEx and StationeersLaunchPad mods: 2D gameplay modals and 3D WorldSpace screens (Computers, Consoles, Laptops, Tablets, Helmet Visors).

Source package ([StationeersUiKit.props](StationeersUiKit.props)); compiles directly into your mod DLL with no Workshop dependency or assembly version conflicts.

## Features

### Gameplay Modals & Controls (`src/Modals/`, `src/Controls/`, `src/Components/`)
- **Vanilla styling**: Diagonal slate gradients, `1 px` bevel rims, feathered drop shadows, recessed wells, and semantic status text colours (`UiTheme.TextSuccess`, `TextWarning`, `TextDanger`).
- **Cursor & input**: `ModalWindowBase` (`IModal`) unlocks the cursor via `MouseModeController`, claims `KeyManager` typing state, suppresses gameplay hotkeys, and handles Escape/Enter on key-up. `SingletonModalHost<T>` handles lazy `DontDestroyOnLoad` creation and teardown.
- **Text entry & Markdown**: `InputFieldBuilder` clones vanilla `InputWindow` fields for working carets and `Ctrl+V`; `TextPromptModal` adds single-line, multi-line, and live Markdown editing (`MarkdownLiveInput`); `ConfirmModal` provides stackable 1-3 button prompts.
- **Builders**: `ModalBuilder`, `ButtonBuilder`, `InputFieldBuilder`, `DropdownBuilder`, `SliderBuilder`, `ScrollAreaBuilder`, `TileBuilder`, `CornerBannerBuilder`, `ConfirmModal`, `TextPromptModal`, `SingletonModalHost<T>`, `OwnedUnityResourceBag`.

### In-Game Screens (`src/Screens/{Core,Hosts,Inputs,Layout,Widgets}/`)
- **Styles**: `ScreenStyle.Terminal` (matte charcoal, `2 px` steel panels, Comms-style tabs and config screens), `ScreenStyle.Console` (transparent root for 3D bezel, rounded LCD surfaces, PBR glass sheen, action pads, readouts, gauges), plus `MonochromeLcdBuilder` and `MonochromeLcdBacklight` for dark-ink-on-backlit-LCD device displays.
- **Screen hosts & overlays**: `CircuitboardScreenHost` (dual live/config Console circuitboards with thread-safe `Motherboard` lookup), `ManagedCircuitboardHost` (opt-in lazily patched `Circuitboard` lifecycle, save/load, and Console IC10 host), `DeviceScreenHost`, `ScreenSurfaceMeshResolver` & `DeviceScreenInputHooks` (flush screens on arbitrary structures/devices), `TabletScreenHost`, `HandheldInspectIk` & `HandheldInspectState`, `VisorOverlayHost` (3D helmet HUD), `SuppressedScreenState` (reversible vanilla UI suppression), `ScreenBootOverlay`, `ScreenKioskIdleView`, and `ScreenLodBridge` (zero-dependency reflection bridge to `InteractiveScreenLod`).
- **Multi-size scaling**: `ScreenViewportScaler` adapts to Computers, Consoles, Laptops, Large Consoles (2x2 / 3x3), and Modular Consoles Reloaded (`FitReference` / `PhysicalDensity`, bezel calibration, `OnViewportResized`).
- **3D crosshair & inline controls**: Step-scrollable lists (`ScreenListBuilder`), `MyGraphicsRaycaster` dropdowns, `ScreenMenuBar` workstation dropdown menus, `ScreenInlineInput` / `InlineTextEditorState` (direct 3D single-line and multi-line editing with undo/redo, selection, mouse-wheel scrolling, optional scrollbar, and code-editor shortcuts), `TextPromptModal` prompt fields, `PaintPaletteHelper` (vanilla + Metallic Paints DLC colour swatches), and colour swatch strips (`ScreenInputBuilder`).
- **Core utilities (`src/Core/`)**: `UiTextFormatter` (Markdown to TMP rich text), `PixelDrawing` (anti-aliased pixel/SDF primitives), `ProceduralSprites` (panels, shadows, and monochrome/file-browser icons), `ProceduralIconCanvas`, `UiAudio`, and `ScreenAudio`.
- **Builders**: `ScreenBuilder`, `ScreenLayoutBuilder`, `ScreenDisplayBuilder` (readouts, gauges, stat tiles, `CreateStatCard`), `ScreenButtonBuilder` (action pads, tabs, `CreateCompactButton`, `CreateCheckbox`, `SetSegmentedActive`), `ScreenMenuBar`, `ScreenListBuilder`, `ScreenInputBuilder`.

### Teardown & Headless Safety
- Builders, hosts, and asset caches guard against `UiPrimitives.IsHeadless`.
- On `WorldManager.ClearWorld` or plugin shutdown, call `DeviceScreenHost.Reset()`, `DeviceScreenInputHooks.Reset()`, `CircuitboardScreenHost.ClearSessionState()`, `ManagedCircuitboardHost.Shutdown()`, `ScreenLodBridge.Reset()`, `UiAssets.Reset()`, `ScreenAssets.Reset()`, and `ModalWindowBase.ShutdownStaticHooks()` as needed.

## Usage

### 1. Import in `.csproj`

```xml
<Import Project="../stationeers-uikit/StationeersUiKit.props" />
```

### 2. Gameplay modal

```csharp
using Stationeers.UiKit;
using UnityEngine;

public sealed class MyModal : ModalWindowBase {
	protected override string InputStateKey => "MyMod_MyModal";
	protected override void OnEscapePressed() => Hide();

	private GameObject _root;

	private void BuildUi() {
		var (root, content) = ModalBuilder.Create("MyMod_Modal", 560f, 420f, autoFitHeight: true);
		_root = root;

		ModalBuilder.CreateHeader(content, "MY WINDOW");
		var input = InputFieldBuilder.Create(content, "Type here...", characterLimit: 128);
		ModalBuilder.CreateCancelConfirmFooter(content, Hide, () => { /* apply */ Hide(); });

		_root.SetActive(false);
	}

	public void Show() {
		_root.SetActive(true);
		_root.transform.SetAsLastSibling();
		AcquireModalInput();
	}

	public void Hide() {
		_root.SetActive(false);
		ReleaseModalInput();
	}
}
```

### 3. Console screen

```csharp
using Assets.Scripts.Objects.Items;
using Stationeers.UiKit;
using TMPro;
using UnityEngine.UI;

public sealed class MyCircuitboard : Circuitboard {
	private TextMeshProUGUI _pressureValue;
	private Button _cyclePad;

	public override void Awake() {
		// Screens[0]: Live Wall Console face
		var (_, live) = ScreenBuilder.Mount(this, "LiveScreen", ScreenStyle.Console);
		ScreenBuilder.CreateHeader(live, "AIRLOCK", muted: true);
		(_, _pressureValue, _) = ScreenDisplayBuilder.CreateReadout(live, "PRESSURE", "101.3", "kPa", height: 150f);
		_cyclePad = ScreenButtonBuilder.CreateActionPad(live, "CYCLE AIRLOCK", OnCycleClicked, ScreenVariant.Light);

		// Screens[1]: Setup screen
		var (_, setup) = ScreenBuilder.Mount(this, "SetupScreen", ScreenStyle.Terminal);
		ScreenBuilder.CreateHeader(setup, "AIRLOCK SETUP");
		var (_, listContent, _, _) = ScreenListBuilder.Create(setup);
		ScreenListBuilder.CreateItem(listContent, "Active Vent", OnVentClicked, selected: true);

		base.Awake();
	}

	private void OnCycleClicked() { /* ... */ }
	private void OnVentClicked() { /* ... */ }
}
```

## Requirements

Target `net48` (`LangVersion` `latest`). Reference `Assembly-CSharp.dll` (publicised via `Krafs.Publicizer` for `InputWindow._singleLineInputField` / `_multiLineInputField`), `UnityEngine.UI.dll`, and `Unity.TextMeshPro.dll`.

## Contributing

See [CONTRIBUTING.md](CONTRIBUTING.md). AI tools are used for C# coding assistance only; design, review, and in-game testing are human-led. No AI-generated art, models, or audio.

## Licence

[MIT Licence](LICENSE).
