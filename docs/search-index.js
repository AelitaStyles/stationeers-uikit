/* Auto-generated static search index for local file:// and GitHub Pages docs. */
window.DOCS_INDEX = [
	{
		"title": "Modules",
		"page": "Overview",
		"href": "./index.html#modules",
		"summary": ""
	},
	{
		"title": "Installation",
		"page": "Overview",
		"href": "./index.html#installation",
		"summary": "Clone stationeers-uikit beside your mod repository (or as a git submodule), then import StationeersUiKit.props in your .csproj…"
	},
	{
		"title": "Quick start: 2D modal",
		"page": "Overview",
		"href": "./index.html#quick-start-modal",
		"summary": "Subclass ModalWindowBase so Stationeers unlocks the mouse cursor, blocks gameplay hotkeys, and handles Escape/Enter on key…"
	},
	{
		"title": "Quick start: console screen",
		"page": "Overview",
		"href": "./index.html#quick-start-screen",
		"summary": "Mount screens onto a Circuitboard (or Motherboard) with ScreenBuilder.Mount. Stationeers displays Screens[0] as the live screen…"
	},
	{
		"title": "Stationeers UI gotchas",
		"page": "Overview",
		"href": "./index.html#gotchas",
		"summary": ""
	},
	{
		"title": "UnityEngine.UI.Mask",
		"page": "Overview · Stationeers UI gotchas",
		"href": "./index.html#gotchas",
		"summary": "Always qualify UnityEngine.UI.Mask explicitly (or use ScreenLayoutBuilder.CreateMaskedSurface / TileBuilder.CreatePicture)."
	},
	{
		"title": "TMP_InputField",
		"page": "Overview · Stationeers UI gotchas",
		"href": "./index.html#gotchas",
		"summary": "InputFieldBuilder.Create clones InputWindow.Instance._singleLineInputField / _multiLineInputField, replaces the blurred root…"
	},
	{
		"title": "KeyInputState.Typing",
		"page": "Overview · Stationeers UI gotchas",
		"href": "./index.html#gotchas",
		"summary": "ModalWindowBase binds KeyMap._Cancel on InputPhase.Up, defers close to LateUpdate(), swallows Cancel/Submit when a dropdown or…"
	},
	{
		"title": "IsOperable",
		"page": "Overview · Stationeers UI gotchas",
		"href": "./index.html#gotchas",
		"summary": "Override IsOperable => true and IsError => false on custom circuitboards, and call HostConsole.CheckStatus() after mount/load to…"
	},
	{
		"title": "Modal Windows",
		"page": "Modals & Controls",
		"href": "./modals-controls.html#modals",
		"summary": "Base class for UI Kit modals. Registers with MouseModeController (keeping the cursor unlocked), claims KeyInputState.Typing in…"
	},
	{
		"title": "ModalWindowBase abstract MonoBehaviour, IModal",
		"page": "Modals & Controls",
		"href": "./modals-controls.html#modal-window-base",
		"summary": "Base class for UI Kit modals. Registers with MouseModeController (keeping the cursor unlocked), claims KeyInputState.Typing in…"
	},
	{
		"title": "UnlockCursor",
		"page": "Modals & Controls · ModalWindowBase abstract MonoBehaviour, IModal",
		"href": "./modals-controls.html#modal-window-base",
		"summary": "Implements IModal.UnlockCursor. Override to false for keyboard-only overlays that keep camera free-look active."
	},
	{
		"title": "InputStateKey",
		"page": "Modals & Controls · ModalWindowBase abstract MonoBehaviour, IModal",
		"href": "./modals-controls.html#modal-window-base",
		"summary": "Unique key passed to KeyManager.SetInputState while this modal holds typing focus."
	},
	{
		"title": "CanCloseOnEscape",
		"page": "Modals & Controls · ModalWindowBase abstract MonoBehaviour, IModal",
		"href": "./modals-controls.html#modal-window-base",
		"summary": "Controls whether releasing the Cancel key triggers OnEscapePressed()."
	},
	{
		"title": "IsModalInputAcquired",
		"page": "Modals & Controls · ModalWindowBase abstract MonoBehaviour, IModal",
		"href": "./modals-controls.html#modal-window-base",
		"summary": "true while registered with MouseModeController and KeyManager."
	},
	{
		"title": "IsTopModal",
		"page": "Modals & Controls · ModalWindowBase abstract MonoBehaviour, IModal",
		"href": "./modals-controls.html#modal-window-base",
		"summary": "true when this modal sits at the top of the open UIKit modal stack."
	},
	{
		"title": "IsAnyModalOrCursorActive",
		"page": "Modals & Controls · ModalWindowBase abstract MonoBehaviour, IModal",
		"href": "./modals-controls.html#modal-window-base",
		"summary": "Returns true if any UIKit modal, vanilla modal/window, or non-Alt unlocked cursor is active."
	},
	{
		"title": "AcquireModalInput",
		"page": "Modals & Controls · ModalWindowBase abstract MonoBehaviour, IModal",
		"href": "./modals-controls.html#modal-window-base",
		"summary": "Unlocks cursor, claims typing input, disables player hotkeys, and pushes onto the modal stack. Call when showing your modal."
	},
	{
		"title": "ReleaseModalInput",
		"page": "Modals & Controls · ModalWindowBase abstract MonoBehaviour, IModal",
		"href": "./modals-controls.html#modal-window-base",
		"summary": "Restores cursor lock, releases typing input, and pops from the modal stack. Call when hiding your modal."
	},
	{
		"title": "OnEscapePressed",
		"page": "Modals & Controls · ModalWindowBase abstract MonoBehaviour, IModal",
		"href": "./modals-controls.html#modal-window-base",
		"summary": "Invoked in LateUpdate when Cancel is released while topmost and CanCloseOnEscape is true."
	},
	{
		"title": "OnSubmitPressed",
		"page": "Modals & Controls · ModalWindowBase abstract MonoBehaviour, IModal",
		"href": "./modals-controls.html#modal-window-base",
		"summary": "Invoked on Return / KeypadEnter release when topmost, no dropdown/higher vanilla modal is open, and no multi-line input is…"
	},
	{
		"title": "OnSceneUnloaded",
		"page": "Modals & Controls · ModalWindowBase abstract MonoBehaviour, IModal",
		"href": "./modals-controls.html#modal-window-base",
		"summary": "Called if a Unity scene unloads while open (e.g. disconnect or returning to main menu). Defaults to OnEscapePressed()."
	},
	{
		"title": "ModalBuilder static class",
		"page": "Modals & Controls",
		"href": "./modals-controls.html#modal-builder",
		"summary": "Creates centred modal panels over a dimmed scrim on a dedicated ScreenSpaceOverlay canvas (ModalCanvas), plus standard headers,…"
	},
	{
		"title": "ModalCanvas",
		"page": "Modals & Controls · ModalBuilder static class",
		"href": "./modals-controls.html#modal-builder",
		"summary": "Dedicated overlay Canvas shared by UIKit modals, or null before the first modal is created."
	},
	{
		"title": "ResolveCanvasParent",
		"page": "Modals & Controls · ModalBuilder static class",
		"href": "./modals-controls.html#modal-builder",
		"summary": "Lazily creates and returns the transform of the dedicated UIKit overlay canvas so modals do not parent under inactive or…"
	},
	{
		"title": "Create",
		"page": "Modals & Controls · ModalBuilder static class",
		"href": "./modals-controls.html#modal-builder",
		"summary": "Creates a dimmed backdrop (root, toggled to show/hide) and a framed diagonal-gradient panel with a VerticalLayoutGroup…"
	},
	{
		"title": "CreateHeader",
		"page": "Modals & Controls · ModalBuilder static class",
		"href": "./modals-controls.html#modal-builder",
		"summary": "Adds an uppercase bold modal title row."
	},
	{
		"title": "CreateRow",
		"page": "Modals & Controls · ModalBuilder static class",
		"href": "./modals-controls.html#modal-builder",
		"summary": "Creates a fixed-height horizontal layout row for buttons or inline controls."
	},
	{
		"title": "CreateSectionHeader",
		"page": "Modals & Controls · ModalBuilder static class",
		"href": "./modals-controls.html#modal-builder",
		"summary": "Adds a muted uppercase section caption label."
	},
	{
		"title": "CreateSection",
		"page": "Modals & Controls · ModalBuilder static class",
		"href": "./modals-controls.html#modal-builder",
		"summary": "Creates a non-expanding vertical container for grouping related controls."
	},
	{
		"title": "CreateFlexPane",
		"page": "Modals & Controls · ModalBuilder static class",
		"href": "./modals-controls.html#modal-builder",
		"summary": "Creates a flexible vertical pane that expands to fill remaining modal height."
	},
	{
		"title": "CreateRecessedBox",
		"page": "Modals & Controls · ModalBuilder static class",
		"href": "./modals-controls.html#modal-builder",
		"summary": "Creates a recessed dark well using UiAssets.RecessedSurface."
	},
	{
		"title": "CreateOverlayLabel",
		"page": "Modals & Controls · ModalBuilder static class",
		"href": "./modals-controls.html#modal-builder",
		"summary": "Creates a centred, non-raycasted muted status or empty-state label stretched across its parent."
	},
	{
		"title": "CreateCancelConfirmFooter",
		"page": "Modals & Controls · ModalBuilder static class",
		"href": "./modals-controls.html#modal-builder",
		"summary": "Adds a standard Cancel / Confirm footer row and returns the Confirm Button."
	},
	{
		"title": "ConfirmModal sealed ModalWindowBase",
		"page": "Modals & Controls",
		"href": "./modals-controls.html#confirm-modal",
		"summary": "Stackable confirmation and choice dialogue supporting 1–3 styled buttons, optional header icon, optional Escape dismissal, tag…"
	},
	{
		"title": "Push",
		"page": "Modals & Controls · ConfirmModal sealed ModalWindowBase",
		"href": "./modals-controls.html#confirm-modal",
		"summary": "Pushes a dialogue onto the confirmation stack and displays it immediately."
	},
	{
		"title": "PopCurrent",
		"page": "Modals & Controls · ConfirmModal sealed ModalWindowBase",
		"href": "./modals-controls.html#confirm-modal",
		"summary": "Closes the topmost dialogue, revealing the previous stacked request or closing the modal if empty."
	},
	{
		"title": "CloseAll",
		"page": "Modals & Controls · ConfirmModal sealed ModalWindowBase",
		"href": "./modals-controls.html#confirm-modal",
		"summary": "Clears all stacked dialogues and invokes each request's OnClosed hook. Also runs on scene unload."
	},
	{
		"title": "Shutdown",
		"page": "Modals & Controls · ConfirmModal sealed ModalWindowBase",
		"href": "./modals-controls.html#confirm-modal",
		"summary": "Closes active dialogues and destroys the persistent host object on plugin unload."
	},
	{
		"title": "Request",
		"page": "Modals & Controls · ConfirmModal sealed ModalWindowBase",
		"href": "./modals-controls.html#confirm-modal",
		"summary": "Title defaults to \"CONFIRM\" when blank; HeaderIconColor defaults to white when its alpha is 0."
	},
	{
		"title": "TextPromptModal sealed ModalWindowBase",
		"page": "Modals & Controls",
		"href": "./modals-controls.html#text-prompt-modal",
		"summary": "Text entry dialogue supporting single-line input, multi-line input, live in-place Markdown editing with a formatting toolbar,…"
	},
	{
		"title": "IsOpen",
		"page": "Modals & Controls · TextPromptModal sealed ModalWindowBase",
		"href": "./modals-controls.html#text-prompt-modal",
		"summary": "true while the prompt modal is open and holding input."
	},
	{
		"title": "Show",
		"page": "Modals & Controls · TextPromptModal sealed ModalWindowBase",
		"href": "./modals-controls.html#text-prompt-modal",
		"summary": "Opens the prompt modal. Pass owner to close automatically if the owning structure or screen disappears. No-op on headless servers."
	},
	{
		"title": "Close",
		"page": "Modals & Controls · TextPromptModal sealed ModalWindowBase",
		"href": "./modals-controls.html#text-prompt-modal",
		"summary": "Closes silently without invoking cancel or confirm callbacks."
	},
	{
		"title": "Cancel",
		"page": "Modals & Controls · TextPromptModal sealed ModalWindowBase",
		"href": "./modals-controls.html#text-prompt-modal",
		"summary": "Closes the prompt if open and invokes any registered onCancel callback."
	},
	{
		"title": "CloseIfOwner",
		"page": "Modals & Controls · TextPromptModal sealed ModalWindowBase",
		"href": "./modals-controls.html#text-prompt-modal",
		"summary": "Closes the prompt only if it is currently bound to owner."
	},
	{
		"title": "Shutdown",
		"page": "Modals & Controls · TextPromptModal sealed ModalWindowBase",
		"href": "./modals-controls.html#text-prompt-modal",
		"summary": "Closes any open prompt and destroys the persistent singleton host on plugin unload."
	},
	{
		"title": "Control Builders",
		"page": "Modals & Controls",
		"href": "./modals-controls.html#controls",
		"summary": "ButtonStyle variants: Default (dark slate), Primary (Stationeers orange), and Positive (Stationeers green)."
	},
	{
		"title": "ButtonBuilder & ButtonStyle static class",
		"page": "Modals & Controls",
		"href": "./modals-controls.html#button-builder",
		"summary": "ButtonStyle variants: Default (dark slate), Primary (Stationeers orange), and Positive (Stationeers green)."
	},
	{
		"title": "Create",
		"page": "Modals & Controls · ButtonBuilder & ButtonStyle static class",
		"href": "./modals-controls.html#button-builder",
		"summary": "Creates a raised bevelled button with 2D UI audio. Pass width <= 0 to stretch flexibly across its parent row."
	},
	{
		"title": "CreateTabBar",
		"page": "Modals & Controls · ButtonBuilder & ButtonStyle static class",
		"href": "./modals-controls.html#button-builder",
		"summary": "Creates a horizontal pill-tab container distributing tabs evenly across its width."
	},
	{
		"title": "CreateTab",
		"page": "Modals & Controls · ButtonBuilder & ButtonStyle static class",
		"href": "./modals-controls.html#button-builder",
		"summary": "Adds an inactive pill tab button inside a tab bar."
	},
	{
		"title": "SetTabActive",
		"page": "Modals & Controls · ButtonBuilder & ButtonStyle static class",
		"href": "./modals-controls.html#button-builder",
		"summary": "Updates a tab button's colour block between active orange and inactive slate."
	},
	{
		"title": "CreateCheckbox",
		"page": "Modals & Controls · ButtonBuilder & ButtonStyle static class",
		"href": "./modals-controls.html#button-builder",
		"summary": "Creates a labelled checkbox toggle with vanilla checkmark sprite and toggle audio."
	},
	{
		"title": "CreateColorSwatch",
		"page": "Modals & Controls · ButtonBuilder & ButtonStyle static class",
		"href": "./modals-controls.html#button-builder",
		"summary": "Creates a colour swatch button with an inset fill and returns its highlightable outer border Image."
	},
	{
		"title": "SetLabel",
		"page": "Modals & Controls · ButtonBuilder & ButtonStyle static class",
		"href": "./modals-controls.html#button-builder",
		"summary": "Updates the text of a button's child TextMeshProUGUI label if present."
	},
	{
		"title": "InputFieldBuilder static class",
		"page": "Modals & Controls",
		"href": "./modals-controls.html#input-field-builder",
		"summary": "Clones Stationeers' live InputWindow.Instance._singleLineInputField or _multiLineInputField so caret rendering and Ctrl+V paste…"
	},
	{
		"title": "Create",
		"page": "Modals & Controls · InputFieldBuilder static class",
		"href": "./modals-controls.html#input-field-builder",
		"summary": "Creates a single-line or multi-line input field. Throws InvalidOperationException if InputWindow.Instance is not yet available."
	},
	{
		"title": "SetPlaceholder",
		"page": "Modals & Controls · InputFieldBuilder static class",
		"href": "./modals-controls.html#input-field-builder",
		"summary": "Updates the muted placeholder caption on an existing input field."
	},
	{
		"title": "AttachSearchIcon",
		"page": "Modals & Controls · InputFieldBuilder static class",
		"href": "./modals-controls.html#input-field-builder",
		"summary": "Attaches a monochrome magnifying-glass icon to the left edge and pads the text viewport so typed text clears it."
	},
	{
		"title": "DropdownBuilder, SliderBuilder, ScrollAreaBuilder & TileBuilder static classes",
		"page": "Modals & Controls",
		"href": "./modals-controls.html#dropdown-slider-scroll-tile",
		"summary": ""
	},
	{
		"title": "DropdownBuilder.Create",
		"page": "Modals & Controls · DropdownBuilder, SliderBuilder, ScrollAreaBuilder & TileBuilder static classes",
		"href": "./modals-controls.html#dropdown-slider-scroll-tile",
		"summary": "Creates a soft-shadowed dropdown with optional per-option icons, scrollbar, and pointer-driven DropdownItemHover highlighting."
	},
	{
		"title": "DropdownBuilder.SyncCaptionIcon",
		"page": "Modals & Controls · DropdownBuilder, SliderBuilder, ScrollAreaBuilder & TileBuilder static classes",
		"href": "./modals-controls.html#dropdown-slider-scroll-tile",
		"summary": "Shows or hides the caption icon to match the selected option. Call after SetValueWithoutNotify."
	},
	{
		"title": "SliderBuilder.Create",
		"page": "Modals & Controls · DropdownBuilder, SliderBuilder, ScrollAreaBuilder & TileBuilder static classes",
		"href": "./modals-controls.html#dropdown-slider-scroll-tile",
		"summary": "Creates a Settings-style horizontal slider with recessed track, orange fill bar, vertical pill handle, slider audio ticks, and…"
	},
	{
		"title": "ScrollAreaBuilder.Create",
		"page": "Modals & Controls · DropdownBuilder, SliderBuilder, ScrollAreaBuilder & TileBuilder static classes",
		"href": "./modals-controls.html#dropdown-slider-scroll-tile",
		"summary": "Creates a recessed vertical scroll area (VerticalLayoutGroup or fixed-column GridLayoutGroup), sunken scrollbar, and…"
	},
	{
		"title": "TileBuilder.CreateIcon",
		"page": "Modals & Controls · DropdownBuilder, SliderBuilder, ScrollAreaBuilder & TileBuilder static classes",
		"href": "./modals-controls.html#dropdown-slider-scroll-tile",
		"summary": "Creates a raised tile displaying icon fitted inside, or an uppercase fallback label when icon is null."
	},
	{
		"title": "TileBuilder.CreatePicture",
		"page": "Modals & Controls · DropdownBuilder, SliderBuilder, ScrollAreaBuilder & TileBuilder static classes",
		"href": "./modals-controls.html#dropdown-slider-scroll-tile",
		"summary": "Creates a rounded edge-to-edge picture preview tile masked via UnityEngine.UI.Mask and centre-cropped to tileAspect."
	},
	{
		"title": "TileBuilder.ApplyCoverUvRect",
		"page": "Modals & Controls · DropdownBuilder, SliderBuilder, ScrollAreaBuilder & TileBuilder static classes",
		"href": "./modals-controls.html#dropdown-slider-scroll-tile",
		"summary": "Computes RawImage.uvRect so texture fills a container with aspect ratio containerAspect without stretching."
	},
	{
		"title": "TileBuilder.SetSelected",
		"page": "Modals & Controls · DropdownBuilder, SliderBuilder, ScrollAreaBuilder & TileBuilder static classes",
		"href": "./modals-controls.html#dropdown-slider-scroll-tile",
		"summary": "Toggles the orange 2 px selection border and updates the colour block on icon tiles."
	},
	{
		"title": "UI Components",
		"page": "Modals & Controls",
		"href": "./modals-controls.html#components",
		"summary": ""
	},
	{
		"title": "MarkdownLiveInput",
		"page": "Modals & Controls · UI Components",
		"href": "./modals-controls.html#components",
		"summary": "Attach to a TMP_InputField to render in-place Markdown (headings, bullets, bold, italic, dimmed syntax tokens) via…"
	},
	{
		"title": "InputCaretSpacer",
		"page": "Modals & Controls · UI Components",
		"href": "./modals-controls.html#components",
		"summary": "Attached by InputFieldBuilder.Create. Pads TMP_InputField's generated caret and selection highlight mesh quads after…"
	},
	{
		"title": "ScrollEdgeCues",
		"page": "Modals & Controls · UI Components",
		"href": "./modals-controls.html#components",
		"summary": "Fades top and bottom edge gradient overlays when content overflows the viewport."
	},
	{
		"title": "ScrollGutterAutoLayout",
		"page": "Modals & Controls · UI Components",
		"href": "./modals-controls.html#components",
		"summary": "Collapses a ScrollRect viewport's right scrollbar gutter when content fits without scrolling, and toggles an optional…"
	},
	{
		"title": "DropdownItemHover",
		"page": "Modals & Controls · UI Components",
		"href": "./modals-controls.html#components",
		"summary": "Drives hover tinting via IPointerEnterHandler / IPointerExitHandler on cloned TMP_Dropdown items (where Unity culls transparent…"
	},
	{
		"title": "Core: Theme, Assets & Audio",
		"page": "Modals & Controls",
		"href": "./modals-controls.html#core-theme-assets",
		"summary": "Vanilla Stationeers modal palette and ColorBlock presets. Modal panels and buttons use a top-left to bottom-right diagonal…"
	},
	{
		"title": "UiTheme static class",
		"page": "Modals & Controls",
		"href": "./modals-controls.html#ui-theme",
		"summary": "Vanilla Stationeers modal palette and ColorBlock presets. Modal panels and buttons use a top-left to bottom-right diagonal…"
	},
	{
		"title": "Rgb",
		"page": "Modals & Controls · UiTheme static class",
		"href": "./modals-controls.html#ui-theme",
		"summary": "Constructs 0–255 RGB colours or returns a colour with a replaced alpha channel."
	},
	{
		"title": "AccentOrange",
		"page": "Modals & Controls · UiTheme static class",
		"href": "./modals-controls.html#ui-theme",
		"summary": "Primary Stationeers orange accent and hover highlight."
	},
	{
		"title": "PanelTopLeft",
		"page": "Modals & Controls · UiTheme static class",
		"href": "./modals-controls.html#ui-theme",
		"summary": "Modal window panel gradient and 1 px outer rim."
	},
	{
		"title": "ButtonTopLeft",
		"page": "Modals & Controls · UiTheme static class",
		"href": "./modals-controls.html#ui-theme",
		"summary": "Raised buttons, dropdown triggers, and icon tiles. Also includes PrimaryButton* (orange) and PositiveButton* (green)."
	},
	{
		"title": "RecessedTopLeft",
		"page": "Modals & Controls · UiTheme static class",
		"href": "./modals-controls.html#ui-theme",
		"summary": "Recessed scroll wells and input fields; DropdownPopupFill is flat (23,23,28)."
	},
	{
		"title": "TextPrimary",
		"page": "Modals & Controls · UiTheme static class",
		"href": "./modals-controls.html#ui-theme",
		"summary": "Primary text, muted headings/placeholders, and live Markdown punctuation tokens."
	},
	{
		"title": "ColorBlock",
		"page": "Modals & Controls · UiTheme static class",
		"href": "./modals-controls.html#ui-theme",
		"summary": "ColorBlock presets with fadeDuration = 0.04f and no brown-multiplying orange tints on dark sprites."
	},
	{
		"title": "UiAssets & UiAudio static classes",
		"page": "Modals & Controls",
		"href": "./modals-controls.html#ui-assets-audio",
		"summary": ""
	},
	{
		"title": "UiAssets.Font",
		"page": "Modals & Controls · UiAssets & UiAudio static classes",
		"href": "./modals-controls.html#ui-assets-audio",
		"summary": "Applies Stationeers' active UI font and default SDF material (avoiding headline dilation distortion on 12–16 px text)."
	},
	{
		"title": "UiAssets",
		"page": "Modals & Controls · UiAssets & UiAudio static classes",
		"href": "./modals-controls.html#ui-assets-audio",
		"summary": "Lazy-loaded procedural 9-sliced surfaces and UI icons. Call EnsureLoaded() to pre-warm manually."
	},
	{
		"title": "UiAudio.Attach",
		"page": "Modals & Controls · UiAssets & UiAudio static classes",
		"href": "./modals-controls.html#ui-assets-audio",
		"summary": "Attaches 2D non-positional hover and click feedback to a modal control. No-op on headless servers."
	},
	{
		"title": "UiAudio",
		"page": "Modals & Controls · UiAssets & UiAudio static classes",
		"href": "./modals-controls.html#ui-assets-audio",
		"summary": "Triggers vanilla 2D UI sounds (ClickLight, ClickMedium, HoverLight, SFX_UI_Checkbox, SFX_UI_CheckboxOff, SliderClick)."
	},
	{
		"title": "Core: UiPrimitives & UiTextFormatter",
		"page": "Modals & Controls",
		"href": "./modals-controls.html#core-primitives",
		"summary": ""
	},
	{
		"title": "UiPrimitives.NoNavigation",
		"page": "Modals & Controls · Core: UiPrimitives & UiTextFormatter",
		"href": "./modals-controls.html#core-primitives",
		"summary": "Navigation.Mode.None preset preventing buttons, toggles, and scrollbars from sticking in the Selected state after clicks."
	},
	{
		"title": "CreateChild",
		"page": "Modals & Controls · Core: UiPrimitives & UiTextFormatter",
		"href": "./modals-controls.html#core-primitives",
		"summary": "Hierarchy creation, cleanup, and flexible horizontal row spacers."
	},
	{
		"title": "StretchFull",
		"page": "Modals & Controls · Core: UiPrimitives & UiTextFormatter",
		"href": "./modals-controls.html#core-primitives",
		"summary": "RectTransform anchor/offset helpers used in both modals and WorldSpace screens."
	},
	{
		"title": "ConfigureSlicedImage",
		"page": "Modals & Controls · Core: UiPrimitives & UiTextFormatter",
		"href": "./modals-controls.html#core-primitives",
		"summary": "9-sliced image setup. AddFramedSurface places the drop shadow at sibling 0 and background at sibling 1 on an Image-less root so…"
	},
	{
		"title": "SetFixedHeight",
		"page": "Modals & Controls · Core: UiPrimitives & UiTextFormatter",
		"href": "./modals-controls.html#core-primitives",
		"summary": "Configures LayoutElement min/preferred/flexible dimensions."
	},
	{
		"title": "CreateLabel",
		"page": "Modals & Controls · Core: UiPrimitives & UiTextFormatter",
		"href": "./modals-controls.html#core-primitives",
		"summary": "Creates TextMeshProUGUI labels configured with UiAssets.ApplyFont."
	},
	{
		"title": "UiTextFormatter.FormatMarkdown",
		"page": "Modals & Controls · Core: UiPrimitives & UiTextFormatter",
		"href": "./modals-controls.html#core-primitives",
		"summary": "Converts # Heading, ## Subheading, - bullet, **bold**, and *italic* into TMP rich text for read-only display, escaping raw <."
	},
	{
		"title": "UiTextFormatter.FormatMarkdownInPlace",
		"page": "Modals & Controls · Core: UiPrimitives & UiTextFormatter",
		"href": "./modals-controls.html#core-primitives",
		"summary": "Formats Markdown in-place while preserving a 1-to-1 visible character count so live input carets and selections stay aligned."
	},
	{
		"title": "Core: Procedural Sprites, Icons & Pixel Drawing",
		"page": "Modals & Controls",
		"href": "./modals-controls.html#core-graphics",
		"summary": ""
	},
	{
		"title": "ProceduralSprites static class",
		"page": "Modals & Controls",
		"href": "./modals-controls.html#procedural-sprites",
		"summary": ""
	},
	{
		"title": "ProceduralIconCanvas sealed class",
		"page": "Modals & Controls",
		"href": "./modals-controls.html#procedural-icon-canvas",
		"summary": "Anti-aliased 2D monochrome (white-on-transparent) rasteriser for drawing runtime icons without PNG assets."
	},
	{
		"title": "Create",
		"page": "Modals & Controls · ProceduralIconCanvas sealed class",
		"href": "./modals-controls.html#procedural-icon-canvas",
		"summary": "Allocates a canvas, or creates, draws, and converts to a Sprite in one call."
	},
	{
		"title": "PixelDrawing static class",
		"page": "Modals & Controls",
		"href": "./modals-controls.html#pixel-drawing",
		"summary": "CPU-side Color32[] RGBA32 buffer drawing primitives for procedural textures, compositing, and live map rendering."
	},
	{
		"title": "Fill",
		"page": "Modals & Controls · PixelDrawing static class",
		"href": "./modals-controls.html#pixel-drawing",
		"summary": "Fills the entire buffer with color, preserving its alpha channel (e.g. Color.clear)."
	},
	{
		"title": "FillRect",
		"page": "Modals & Controls · PixelDrawing static class",
		"href": "./modals-controls.html#pixel-drawing",
		"summary": "Fills a clamped axis-aligned rectangle."
	},
	{
		"title": "DrawGrid",
		"page": "Modals & Controls · PixelDrawing static class",
		"href": "./modals-controls.html#pixel-drawing",
		"summary": "Draws an evenly spaced 1 px background grid aligned to (originX, originY)."
	},
	{
		"title": "DrawDisc",
		"page": "Modals & Controls · PixelDrawing static class",
		"href": "./modals-controls.html#pixel-drawing",
		"summary": "Draws an anti-aliased filled circle."
	},
	{
		"title": "EraseDisc",
		"page": "Modals & Controls · PixelDrawing static class",
		"href": "./modals-controls.html#pixel-drawing",
		"summary": "Punches an anti-aliased transparent circular hole so the underlying UI surface shows through."
	},
	{
		"title": "DrawThickLine",
		"page": "Modals & Controls · PixelDrawing static class",
		"href": "./modals-controls.html#pixel-drawing",
		"summary": "Draws an anti-aliased round-capped line segment."
	},
	{
		"title": "BlendPixel",
		"page": "Modals & Controls · PixelDrawing static class",
		"href": "./modals-controls.html#pixel-drawing",
		"summary": "Porter-Duff source-over alpha blend preserving transparency when the destination pixel is not opaque."
	},
	{
		"title": "RotateSquare90CW",
		"page": "Modals & Controls · PixelDrawing static class",
		"href": "./modals-controls.html#pixel-drawing",
		"summary": "Rotates a square bottom-up RGBA32 buffer 90° clockwise."
	},
	{
		"title": "ScreenBuilder static class",
		"page": "WorldSpace Screens",
		"href": "./screens.html#screen-builder",
		"summary": "Builds WorldSpace screen roots managed by ScreenViewportScaler, bezel-safe headers, Comms-style steel-framed panels, collapsible…"
	},
	{
		"title": "Mount",
		"page": "WorldSpace Screens · ScreenBuilder static class",
		"href": "./screens.html#screen-builder",
		"summary": "Creates a screen root, appends it to motherboard.Screens, and mounts it immediately if the board is already inserted in a…"
	},
	{
		"title": "Create",
		"page": "WorldSpace Screens · ScreenBuilder static class",
		"href": "./screens.html#screen-builder",
		"summary": "Creates a standalone full-bleed WorldSpace screen root with a ScreenViewportScaler."
	},
	{
		"title": "SetStyle",
		"page": "WorldSpace Screens · ScreenBuilder static class",
		"href": "./screens.html#screen-builder",
		"summary": "Updates a screen root's backdrop preset or custom rounded surface colour at runtime."
	},
	{
		"title": "CreateHeader",
		"page": "WorldSpace Screens · ScreenBuilder static class",
		"href": "./screens.html#screen-builder",
		"summary": "Creates a bezel-safe uppercase header row. Set muted: true for a centred Console title; false left-aligns a bold Terminal title…"
	},
	{
		"title": "CreateFramedPanel",
		"page": "WorldSpace Screens · ScreenBuilder static class",
		"href": "./screens.html#screen-builder",
		"summary": "Creates a Comms-style dark panel with a 2 px steel border. Pass height <= 0 to fill remaining vertical space."
	},
	{
		"title": "CreateRow",
		"page": "WorldSpace Screens · ScreenBuilder static class",
		"href": "./screens.html#screen-builder",
		"summary": "Horizontal rows, vertical columns, and flexible full-viewport pages (toggle SetActive to switch pages)."
	},
	{
		"title": "CreateDivider",
		"page": "WorldSpace Screens · ScreenBuilder static class",
		"href": "./screens.html#screen-builder",
		"summary": "Adds a 2 px steel horizontal divider line or an invisible fixed-height spacer."
	},
	{
		"title": "CreateSectionHeader",
		"page": "WorldSpace Screens · ScreenBuilder static class",
		"href": "./screens.html#screen-builder",
		"summary": "Creates a muted uppercase section caption or custom-coloured sub-heading."
	},
	{
		"title": "CreateCollapsibleSection",
		"page": "WorldSpace Screens · ScreenBuilder static class",
		"href": "./screens.html#screen-builder",
		"summary": "Creates a collapsible chevron header and returns its vertical body container, rebuilding layoutRoot on toggle."
	},
	{
		"title": "CreateCollapsiblePane",
		"page": "WorldSpace Screens · ScreenBuilder static class",
		"href": "./screens.html#screen-builder",
		"summary": "Creates a full-width clickable collapsible pane: bordered well card when nested: false, or compact bar with left guide rail when…"
	},
	{
		"title": "CreateRoundedSurface",
		"page": "WorldSpace Screens · ScreenBuilder static class",
		"href": "./screens.html#screen-builder",
		"summary": "Creates a full-face rounded surface whose bezel margin, concentric corner radius, and matte glass overlay auto-calibrate across…"
	},
	{
		"title": "ScreenLayoutBuilder static class",
		"page": "WorldSpace Screens",
		"href": "./screens.html#screen-layout",
		"summary": "Composite layout and navigation helpers shared across Console, Computer, and Tablet screens."
	},
	{
		"title": "CreateMaskedSurface",
		"page": "WorldSpace Screens · ScreenLayoutBuilder static class",
		"href": "./screens.html#screen-layout",
		"summary": "Creates a rounded, UnityEngine.UI.Mask-clipped screen surface with a VerticalLayoutGroup."
	},
	{
		"title": "CreateVerticalView",
		"page": "WorldSpace Screens · ScreenLayoutBuilder static class",
		"href": "./screens.html#screen-layout",
		"summary": "Creates a full-stretch vertical view container inside a parent stage."
	},
	{
		"title": "CreateSubPageHeader",
		"page": "WorldSpace Screens · ScreenLayoutBuilder static class",
		"href": "./screens.html#screen-layout",
		"summary": "Creates a sub-page header row with a < Back button and a bold title label (optionally ellipsised)."
	},
	{
		"title": "CreateFramedColorChip",
		"page": "WorldSpace Screens · ScreenLayoutBuilder static class",
		"href": "./screens.html#screen-layout",
		"summary": "Adds a framed 28×28 clickable colour chip aligned with configuration list row buttons."
	},
	{
		"title": "CreateColoredToggleRow",
		"page": "WorldSpace Screens · ScreenLayoutBuilder static class",
		"href": "./screens.html#screen-layout",
		"summary": "Creates a composite list row with an ON/OFF toggle button, a 28×28 colour chip, and a selectable label button."
	},
	{
		"title": "AddRichBlock",
		"page": "WorldSpace Screens · ScreenLayoutBuilder static class",
		"href": "./screens.html#screen-layout",
		"summary": "Adds a word-wrapped rich-text block with normalised paragraph breaks and optional inline TMP <link=\"Id\"> click handling. Returns…"
	},
	{
		"title": "AddLinkChips",
		"page": "WorldSpace Screens · ScreenLayoutBuilder static class",
		"href": "./screens.html#screen-layout",
		"summary": "Renders a list of keyed labels as a 2-column grid of clickable navigation chips."
	},
	{
		"title": "ScreenDisplayBuilder & ScreenGauge",
		"page": "WorldSpace Screens",
		"href": "./screens.html#screen-display",
		"summary": "In-place updatable readouts, metric rows, expandable drawers, striped tables, clickable TMP links, status badges, and…"
	},
	{
		"title": "CreateReadout",
		"page": "WorldSpace Screens · ScreenDisplayBuilder & ScreenGauge",
		"href": "./screens.html#screen-display",
		"summary": "Creates a centred large numeric readout (title, value, unit) and returns all three text handles for zero-allocation live updates."
	},
	{
		"title": "CreateMetricRow",
		"page": "WorldSpace Screens · ScreenDisplayBuilder & ScreenGauge",
		"href": "./screens.html#screen-display",
		"summary": "Creates a compact key-value row with muted left label and bold right-aligned value."
	},
	{
		"title": "CreateWrappedText",
		"page": "WorldSpace Screens · ScreenDisplayBuilder & ScreenGauge",
		"href": "./screens.html#screen-display",
		"summary": "Creates a word-wrapped text label that expands vertically inside a VerticalLayoutGroup."
	},
	{
		"title": "CreateInlineDrawer",
		"page": "WorldSpace Screens · ScreenDisplayBuilder & ScreenGauge",
		"href": "./screens.html#screen-display",
		"summary": "Creates a recessed detail panel displaying wrapped metadata text."
	},
	{
		"title": "CreateExpandableMetricRow",
		"page": "WorldSpace Screens · ScreenDisplayBuilder & ScreenGauge",
		"href": "./screens.html#screen-display",
		"summary": "Renders a metric row, or a tap-to-expand button with a toggleable inline drawer when detail is non-empty."
	},
	{
		"title": "CreateTable",
		"page": "WorldSpace Screens · ScreenDisplayBuilder & ScreenGauge",
		"href": "./screens.html#screen-display",
		"summary": "Renders a striped multi-column table with a styled header row and equal-width columns."
	},
	{
		"title": "AttachLinkHandler",
		"page": "WorldSpace Screens · ScreenDisplayBuilder & ScreenGauge",
		"href": "./screens.html#screen-display",
		"summary": "Enables 3D pointer clicking on TMP <link=\"Id\"> spans inside a WorldSpace label."
	},
	{
		"title": "CreateStatusBadge",
		"page": "WorldSpace Screens · ScreenDisplayBuilder & ScreenGauge",
		"href": "./screens.html#screen-display",
		"summary": "Creates and updates flat coloured status badges (e.g. ONLINE, PRESSURISING) with automatic contrast text."
	},
	{
		"title": "CreateGauge",
		"page": "WorldSpace Screens · ScreenDisplayBuilder & ScreenGauge",
		"href": "./screens.html#screen-display",
		"summary": "Creates a horizontal pill bar or vertical column gauge with an optional text overlay."
	},
	{
		"title": "ScreenGauge",
		"page": "WorldSpace Screens · ScreenDisplayBuilder & ScreenGauge",
		"href": "./screens.html#screen-display",
		"summary": "Clamps normalizedValue to 0–1 and updates fill anchor and variant colour in-place."
	},
	{
		"title": "ScreenButtonBuilder static class",
		"page": "WorldSpace Screens",
		"href": "./screens.html#screen-buttons",
		"summary": "3D crosshair-friendly terminal buttons, Wall Console action pads, ON/OFF toggles, Comms-style underline/block tab bars, and…"
	},
	{
		"title": "Create",
		"page": "WorldSpace Screens · ScreenButtonBuilder static class",
		"href": "./screens.html#screen-buttons",
		"summary": "Creates a flat terminal button and updates its label or ScreenVariant in-place."
	},
	{
		"title": "CreateActionPad",
		"page": "WorldSpace Screens · ScreenButtonBuilder static class",
		"href": "./screens.html#screen-buttons",
		"summary": "Large Wall Console button. Pass subtitle for a two-line card (Label / Value) or leave height <= 0 to fill the console face."
	},
	{
		"title": "CreateToggle",
		"page": "WorldSpace Screens · ScreenButtonBuilder static class",
		"href": "./screens.html#screen-buttons",
		"summary": "Creates a toggle row with an ON / OFF pill badge. SetToggleState updates state silently without firing onChanged (safe for…"
	},
	{
		"title": "CreateTabBar",
		"page": "WorldSpace Screens · ScreenButtonBuilder static class",
		"href": "./screens.html#screen-buttons",
		"summary": "Comms-style tab strip: 2 px steel underline when inactive, solid steel block when active."
	},
	{
		"title": "CreateIconButton",
		"page": "WorldSpace Screens · ScreenButtonBuilder static class",
		"href": "./screens.html#screen-buttons",
		"summary": "Square icon button for settings gears, clear crosses, home buttons, or step-scroll controls."
	},
	{
		"title": "ScreenInputBuilder, ScreenInlineInput & ScreenInlineTextOps",
		"page": "WorldSpace Screens",
		"href": "./screens.html#screen-inputs",
		"summary": "WorldSpace dropdowns (pre-wired with MyGraphicsRaycaster), colour swatch strips, and text fields that either open…"
	},
	{
		"title": "PreferInlineInput",
		"page": "WorldSpace Screens · ScreenInputBuilder, ScreenInlineInput & ScreenInlineTextOps",
		"href": "./screens.html#screen-inputs",
		"summary": "Process-wide preference (persisted in PlayerPrefs) selecting inline typing vs TextPromptModal for CreatePrompt fields."
	},
	{
		"title": "CreateDropdown",
		"page": "WorldSpace Screens · ScreenInputBuilder, ScreenInlineInput & ScreenInlineTextOps",
		"href": "./screens.html#screen-inputs",
		"summary": "Creates a WorldSpace TMP_Dropdown pre-attached with Stationeers' MyGraphicsRaycaster so 3D crosshair clicks hit popup items."
	},
	{
		"title": "CreatePrompt",
		"page": "WorldSpace Screens · ScreenInputBuilder, ScreenInlineInput & ScreenInlineTextOps",
		"href": "./screens.html#screen-inputs",
		"summary": "Creates a prompt button supporting single-line, multi-line, and Markdown. height == 0 uses 34 px (single) or 104 px (multi); < 0…"
	},
	{
		"title": "SetPromptValue",
		"page": "WorldSpace Screens · ScreenInputBuilder, ScreenInlineInput & ScreenInlineTextOps",
		"href": "./screens.html#screen-inputs",
		"summary": "Reads or silently updates a prompt field's stored string without firing onSubmitted."
	},
	{
		"title": "CreateInlineInput",
		"page": "WorldSpace Screens · ScreenInputBuilder, ScreenInlineInput & ScreenInlineTextOps",
		"href": "./screens.html#screen-inputs",
		"summary": "Creates a direct 3D text input. Pass unlockCursorWhenFocused: false for stationary Consoles (free-look auto-blurs on look-away),…"
	},
	{
		"title": "CreateColorSwatchStrip",
		"page": "WorldSpace Screens · ScreenInputBuilder, ScreenInlineInput & ScreenInlineTextOps",
		"href": "./screens.html#screen-inputs",
		"summary": "Builds a horizontal row of clickable colour swatches and returns their outer border images for external selection updates."
	},
	{
		"title": "ScreenInlineInput sealed ModalWindowBase, IPointerDownHandler & ScreenInlineTextOps internal static",
		"page": "WorldSpace Screens",
		"href": "./screens.html#screen-inline-input",
		"summary": ""
	},
	{
		"title": "ScreenInlineInput",
		"page": "WorldSpace Screens · ScreenInlineInput sealed ModalWindowBase, IPointerDownHandler & ScreenInlineTextOps internal static",
		"href": "./screens.html#screen-inline-input",
		"summary": "Configures single/multi-line/Markdown mode, cursor locking, look-away distance, and custom per-frame focus validity predicates."
	},
	{
		"title": "ScreenInlineTextOps",
		"page": "WorldSpace Screens · ScreenInlineInput sealed ModalWindowBase, IPointerDownHandler & ScreenInlineTextOps internal static",
		"href": "./screens.html#screen-inline-input",
		"summary": "Text-navigation and input-sanitisation utilities backing ScreenInlineInput (strips control chars, normalises line endings/tabs,…"
	},
	{
		"title": "ScreenListBuilder static class",
		"page": "WorldSpace Screens",
		"href": "./screens.html#screen-lists",
		"summary": "Sunken vertical scroll lists with page-proportional ▲ / ▼ crosshair step buttons, high-contrast selectable rows (with optional…"
	},
	{
		"title": "Create",
		"page": "WorldSpace Screens · ScreenListBuilder static class",
		"href": "./screens.html#screen-lists",
		"summary": "Creates a scroll list with flat scrollbar and ▲ / ▼ crosshair step buttons. Set showFrame: false for a frameless reading pane…"
	},
	{
		"title": "CreateItem",
		"page": "WorldSpace Screens · ScreenListBuilder static class",
		"href": "./screens.html#screen-lists",
		"summary": "Creates a selectable high-contrast row. The icon overloads reserve the icon column even when icon is null so sibling rows stay…"
	},
	{
		"title": "SetItemSelected",
		"page": "WorldSpace Screens · ScreenListBuilder static class",
		"href": "./screens.html#screen-lists",
		"summary": "Switches row state between slate (unselected) and bright green (selected), or updates its icon sprite."
	},
	{
		"title": "CreateTwoColumnGrid<T>",
		"page": "WorldSpace Screens · ScreenListBuilder static class",
		"href": "./screens.html#screen-lists",
		"summary": "Lays out items in 2-column rows, placing any isWide items in full-width single-column rows underneath."
	},
	{
		"title": "CreateGridCard",
		"page": "WorldSpace Screens · ScreenListBuilder static class",
		"href": "./screens.html#screen-lists",
		"summary": "Flexible-width clickable grid card and balancing spacer cell for odd-length rows."
	},
	{
		"title": "ScrollToChild",
		"page": "WorldSpace Screens · ScreenListBuilder static class",
		"href": "./screens.html#screen-lists",
		"summary": "Scrolls vertically so target (including nested children) sits flush with the top of the viewport."
	},
	{
		"title": "ScreenViewportScaler & ScreenGlassOverlay",
		"page": "WorldSpace Screens",
		"href": "./screens.html#scaling-glass",
		"summary": "ScreenViewportScaler adapts layouts across vanilla Computers, Consoles, Laptops, 2×2 / 3×3 Large Consoles, and Modular Consoles…"
	},
	{
		"title": "ScreenScaleMode",
		"page": "WorldSpace Screens · ScreenViewportScaler & ScreenGlassOverlay",
		"href": "./screens.html#scaling-glass",
		"summary": "FitReference normalises the shorter axis to ReferenceSize (magnifying on large consoles); PhysicalDensity scales virtual units…"
	},
	{
		"title": "ScreenViewportScaler",
		"page": "WorldSpace Screens · ScreenViewportScaler & ScreenGlassOverlay",
		"href": "./screens.html#scaling-glass",
		"summary": "Calibrated so a vanilla 1×1 Console (~0.47 m) maps to ~400×400 while a 3×3 Large Console maps to ~1200×1200 in PhysicalDensity…"
	},
	{
		"title": "OnViewportResized",
		"page": "WorldSpace Screens · ScreenViewportScaler & ScreenGlassOverlay",
		"href": "./screens.html#scaling-glass",
		"summary": "Subscribe to adapt responsive layouts for wide/portrait/multi-tile displays, or refresh concentric bezel radii and glass meshes…"
	},
	{
		"title": "ScreenGlassOverlay",
		"page": "WorldSpace Screens · ScreenViewportScaler & ScreenGlassOverlay",
		"href": "./screens.html#scaling-glass",
		"summary": "Renders a non-raycasted PBR transparent matte LCD mesh (ScreenAssets.MatteLcdMaterial) in front of the screen. Disables itself…"
	},
	{
		"title": "Handheld Tablets, Visor Overlays & Arm IK",
		"page": "WorldSpace Screens",
		"href": "./screens.html#tablet-visor-ik",
		"summary": "Hosts interactive UIKit screens inside handheld Tablet cartridges without breaking serialised vanilla cartridge references."
	},
	{
		"title": "TabletScreenHost static class",
		"page": "WorldSpace Screens",
		"href": "./screens.html#tablet-screen-host",
		"summary": "Hosts interactive UIKit screens inside handheld Tablet cartridges without breaking serialised vanilla cartridge references."
	},
	{
		"title": "CreateScreen",
		"page": "WorldSpace Screens · TabletScreenHost static class",
		"href": "./screens.html#tablet-screen-host",
		"summary": "Creates a Tablet-proportioned WorldSpace UIKit screen with matte LCD glass overlay."
	},
	{
		"title": "SoftHideChildren",
		"page": "WorldSpace Screens · TabletScreenHost static class",
		"href": "./screens.html#tablet-screen-host",
		"summary": "Hides cloned vanilla cartridge child UI via CanvasGroup without destroying GameObjects."
	},
	{
		"title": "ResolveCanvas",
		"page": "WorldSpace Screens · TabletScreenHost static class",
		"href": "./screens.html#tablet-screen-host",
		"summary": "Locates the Tablet's WorldSpace Canvas and raises dynamicPixelsPerUnit so small handheld TMP glyphs stay sharp."
	},
	{
		"title": "SetRaycasterEnabled",
		"page": "WorldSpace Screens · TabletScreenHost static class",
		"href": "./screens.html#tablet-screen-host",
		"summary": "Toggles a GraphicRaycaster on the Tablet canvas for Alt-click pointer interaction, binding worldCamera to the active camera."
	},
	{
		"title": "SetCrosshairHidden",
		"page": "WorldSpace Screens · TabletScreenHost static class",
		"href": "./screens.html#tablet-screen-host",
		"summary": "Temporarily hides and restores the HUD centre-dot crosshair while zoomed into a handheld Tablet."
	},
	{
		"title": "VisorOverlayHost sealed class",
		"page": "WorldSpace Screens",
		"href": "./screens.html#visor-overlay-host",
		"summary": "3D first-person WorldSpace overlay mounted inside Stationeers' helmet overlay hierarchy. Manages non-raycasted Canvas setup,…"
	},
	{
		"title": "TryCreate",
		"page": "WorldSpace Screens · VisorOverlayHost sealed class",
		"href": "./screens.html#visor-overlay-host",
		"summary": "Creates a visor overlay host, or returns null on headless builds or before the helmet overlay is available."
	},
	{
		"title": "HandheldInspectIk static class",
		"page": "WorldSpace Screens",
		"href": "./screens.html#handheld-inspect-ik",
		"summary": "Analytical 2-bone humanoid arm and head-nod IK solver for raising handheld devices (such as Tablets) into view in first-person…"
	},
	{
		"title": "Apply",
		"page": "WorldSpace Screens · HandheldInspectIk static class",
		"href": "./screens.html#handheld-inspect-ik",
		"summary": "Call from a late LateUpdate (e.g. [DefaultExecutionOrder(10000)]) after Animator, Human.LateUpdate, and…"
	},
	{
		"title": "ScreenTheme, ScreenAssets & ScreenAudio",
		"page": "WorldSpace Screens",
		"href": "./screens.html#screen-theme-assets-audio",
		"summary": ""
	},
	{
		"title": "ScreenStyle",
		"page": "WorldSpace Screens · ScreenTheme, ScreenAssets & ScreenAudio",
		"href": "./screens.html#screen-theme-assets-audio",
		"summary": "Backdrop presets matching vanilla Comms Terminals, Wall Consoles, and Data-Disk Setup screens."
	},
	{
		"title": "ScreenVariant",
		"page": "WorldSpace Screens · ScreenTheme, ScreenAssets & ScreenAudio",
		"href": "./screens.html#screen-theme-assets-audio",
		"summary": "Semantic colour variants for buttons, action pads, status badges, and gauges."
	},
	{
		"title": "ScreenTheme",
		"page": "WorldSpace Screens · ScreenTheme, ScreenAssets & ScreenAudio",
		"href": "./screens.html#screen-theme-assets-audio",
		"summary": "High-contrast flat palette and ColorBlock presets for WorldSpace lighting."
	},
	{
		"title": "ScreenAssets",
		"page": "WorldSpace Screens · ScreenTheme, ScreenAssets & ScreenAudio",
		"href": "./screens.html#screen-theme-assets-audio",
		"summary": "Lazy-loaded procedural flat sprites, icons, and shared PBR transparent matte LCD material."
	},
	{
		"title": "ScreenAudio",
		"page": "WorldSpace Screens · ScreenTheme, ScreenAssets & ScreenAudio",
		"href": "./screens.html#screen-theme-assets-audio",
		"summary": "Plays 3D positional, atmosphere-attenuated vanilla UI clicks and focus ticks from in-world devices. No-op on headless servers."
	}
];
