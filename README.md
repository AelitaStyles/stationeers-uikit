# Stationeers UI Kit

A code-only uGUI (`UnityEngine.UI` + `TextMeshPro`) component library for **Stationeers** BepInEx / StationeersLaunchPad mods, covering **gameplay modals** and **in-game Computer, Console, and Laptop screens**.

Distributed as a shared source package ([StationeersUiKit.props](StationeersUiKit.props)), it compiles directly into each mod's DLL, with no Workshop dependency and no BepInEx assembly-version conflicts.

## Features

### Gameplay Modals (`src/Controls/`)
- **Vanilla Styling**: Diagonal slate gradients, `1 px` bevel rims, feathered drop shadows, and recessed wells.
- **Cursor & Input Handling**: `ModalWindowBase` implements `IModal`, unlocks the cursor via `MouseModeController`, claims `KeyManager` typing state, suppresses stray gameplay hotkeys, and handles Escape/Enter on key-up.
- **Text Entry & Live Markdown**: `InputFieldBuilder` clones Stationeers' live `InputWindow` fields for working carets and `Ctrl+V` paste; `TextPromptModal` provides single-line, multi-line, and live in-place Markdown editing (`MarkdownLiveInput`).
- **Builders**: `ModalBuilder`, `ButtonBuilder`, `InputFieldBuilder`, `DropdownBuilder`, `SliderBuilder`, `ScrollAreaBuilder`, `TileBuilder`, `TextPromptModal`.

### In-Game Computer & Console Screens (`src/Screens/`)
- **Screen Styles**:
  - `ScreenStyle.Terminal`: matte charcoal backdrop, `2 px` steel panels, and Comms-style tabs.
  - `ScreenStyle.Console`: transparent root preserving the Console's 3D bezel, paired with rounded LCD surfaces, a subtle PBR glass sheen, action pads, readouts, and gauges.
  - `ScreenStyle.Setup`: deep crimson backdrop matching vanilla Data-Disk setup mode.
- **Multi-Size Scaling**: `ScreenViewportScaler` adapts across Computers, Consoles, Laptops, Large Consoles (2×2 / 3×3), and Modular Consoles Reloaded (`FitReference` or `PhysicalDensity`, bezel calibration, and `OnViewportResized`).
- **3D Crosshair Controls**: Step-scrollable lists (`ScreenListBuilder`), `MyGraphicsRaycaster`-wired dropdowns, `TextPromptModal`-backed prompt fields, and colour swatch strips (`ScreenInputBuilder`).
- **Markdown Formatting**: `UiTextFormatter` (`src/Core/`) converts lightweight Markdown (`# Heading`, `- bullet`, `**bold**`, `*italic*`) to TMP rich text for display and live editing.
- **Builders**: `ScreenBuilder`, `ScreenDisplayBuilder`, `ScreenButtonBuilder`, `ScreenListBuilder`, `ScreenInputBuilder`.

## Usage

### 1. Import into your mod's `.csproj`

```xml
<Import Project="../stationeers-uikit/StationeersUiKit.props" />
```

### 2. Build a gameplay modal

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

### 3. Build an in-game Computer / Console screen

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
		var (_, setup) = ScreenBuilder.Mount(this, "SetupScreen", ScreenStyle.Setup);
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

Reference Stationeers' `Assembly-CSharp.dll` (publicised via `Krafs.Publicizer` for `InputWindow._singleLineInputField` / `_multiLineInputField`), `UnityEngine.UI.dll`, and `Unity.TextMeshPro.dll`.

## Contributing

See [CONTRIBUTING.md](CONTRIBUTING.md).
