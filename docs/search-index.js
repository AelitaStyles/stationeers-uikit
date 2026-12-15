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
		"summary": "Clone stationeers-uikit beside your mod repository (or as a git submodule), then import StationeersUiKit.props in your…"
	},
	{
		"title": "Quick start: 2D modal",
		"page": "Overview",
		"href": "./index.html#quick-start-modal",
		"summary": "Subclass ModalWindowBase so Stationeers unlocks the mouse cursor, blocks gameplay hotkeys, and handles Escape/Enter on…"
	},
	{
		"title": "Quick start: console screen",
		"page": "Overview",
		"href": "./index.html#quick-start-screen",
		"summary": "Mount screens onto a Circuitboard (or Motherboard ) with ScreenBuilder.Mount . Stationeers displays Screens[0] as the…"
	},
	{
		"title": "Stationeers UI gotchas",
		"page": "Overview",
		"href": "./index.html#gotchas",
		"summary": "Stationeers UI Kit · Namespace Stationeers.UiKit · MIT Licence"
	},
	{
		"title": "Modal Windows",
		"page": "Modals & Controls",
		"href": "./modals-controls.html#modals",
		"summary": ""
	},
	{
		"title": "ModalWindowBase",
		"page": "Modals & Controls",
		"href": "./modals-controls.html#modal-window-base",
		"summary": "Base class for UI Kit modals. Registers with MouseModeController (keeping the cursor unlocked), claims…"
	},
	{
		"title": "UnlockCursor",
		"page": "Modals & Controls · ModalWindowBase",
		"href": "./modals-controls.html#modal-window-base",
		"summary": "Implements IModal.UnlockCursor . Override to false for keyboard-only overlays that keep camera free-look active."
	},
	{
		"title": "InputStateKey",
		"page": "Modals & Controls · ModalWindowBase",
		"href": "./modals-controls.html#modal-window-base",
		"summary": "Unique key passed to KeyManager.SetInputState while this modal holds typing focus."
	},
	{
		"title": "CanCloseOnEscape",
		"page": "Modals & Controls · ModalWindowBase",
		"href": "./modals-controls.html#modal-window-base",
		"summary": "Controls whether releasing the Cancel key triggers OnEscapePressed() ."
	},
	{
		"title": "IsModalInputAcquired",
		"page": "Modals & Controls · ModalWindowBase",
		"href": "./modals-controls.html#modal-window-base",
		"summary": "true while registered with MouseModeController and KeyManager ."
	},
	{
		"title": "IsTopModal",
		"page": "Modals & Controls · ModalWindowBase",
		"href": "./modals-controls.html#modal-window-base",
		"summary": "true when this modal sits at the top of the open UIKit modal stack."
	},
	{
		"title": "IsAnyModalOrCursorActive",
		"page": "Modals & Controls · ModalWindowBase",
		"href": "./modals-controls.html#modal-window-base",
		"summary": "Returns true if any UIKit modal, vanilla modal/window, or non-Alt unlocked cursor is active."
	},
	{
		"title": "AcquireModalInput",
		"page": "Modals & Controls · ModalWindowBase",
		"href": "./modals-controls.html#modal-window-base",
		"summary": "Unlocks cursor, claims typing input, disables player hotkeys, and pushes onto the modal stack. Call when showing your…"
	},
	{
		"title": "ReleaseModalInput",
		"page": "Modals & Controls · ModalWindowBase",
		"href": "./modals-controls.html#modal-window-base",
		"summary": "Restores cursor lock, releases typing input, and pops from the modal stack. Call when hiding your modal."
	},
	{
		"title": "OnEscapePressed",
		"page": "Modals & Controls · ModalWindowBase",
		"href": "./modals-controls.html#modal-window-base",
		"summary": "Invoked in LateUpdate when Cancel is released while topmost and CanCloseOnEscape is true ."
	},
	{
		"title": "OnSubmitPressed",
		"page": "Modals & Controls · ModalWindowBase",
		"href": "./modals-controls.html#modal-window-base",
		"summary": "Invoked on Return / KeypadEnter release when topmost, no dropdown/higher vanilla modal is open, and no multi-line input…"
	},
	{
		"title": "OnSceneUnloaded",
		"page": "Modals & Controls · ModalWindowBase",
		"href": "./modals-controls.html#modal-window-base",
		"summary": "Called if a Unity scene unloads while open (e.g. disconnect or returning to main menu). Defaults to OnEscapePressed() ."
	},
	{
		"title": "HasModalInput / CloseModal / ShutdownStaticHooks",
		"page": "Modals & Controls · ModalWindowBase",
		"href": "./modals-controls.html#modal-window-base",
		"summary": "Public open-state query, overridable close hook used by SingletonModalHost<T> , and static event teardown for plugin…"
	},
	{
		"title": "SingletonModalHost<T>",
		"page": "Modals & Controls",
		"href": "./modals-controls.html#singleton-modal-host",
		"summary": "Manages lazy DontDestroyOnLoad singleton creation, headless gating, open-state checks, and world-clear / shutdown…"
	},
	{
		"title": "SingletonModalHost",
		"page": "Modals & Controls · SingletonModalHost<T>",
		"href": "./modals-controls.html#singleton-modal-host",
		"summary": "Creates a singleton host using hostObjectName for the lazy DontDestroyOnLoad GameObject."
	},
	{
		"title": "Current / IsOpen",
		"page": "Modals & Controls · SingletonModalHost<T>",
		"href": "./modals-controls.html#singleton-modal-host",
		"summary": "Returns the live modal instance (or null ) and whether it currently holds modal input."
	},
	{
		"title": "GetOrCreate",
		"page": "Modals & Controls · SingletonModalHost<T>",
		"href": "./modals-controls.html#singleton-modal-host",
		"summary": "Returns the existing modal or creates one on non-headless builds (returns null when headless)."
	},
	{
		"title": "NotifyDestroyed / Reset",
		"page": "Modals & Controls · SingletonModalHost<T>",
		"href": "./modals-controls.html#singleton-modal-host",
		"summary": "Clears the cached reference from OnDestroy() , or closes and destroys the host on world unload/shutdown."
	},
	{
		"title": "ModalBuilder",
		"page": "Modals & Controls",
		"href": "./modals-controls.html#modal-builder",
		"summary": "Creates centred modal panels over a dimmed scrim on a dedicated ScreenSpaceOverlay canvas ( ModalCanvas ), plus…"
	},
	{
		"title": "ModalCanvas",
		"page": "Modals & Controls · ModalBuilder",
		"href": "./modals-controls.html#modal-builder",
		"summary": "Dedicated overlay Canvas shared by UIKit modals, or null before the first modal is created."
	},
	{
		"title": "ResolveCanvasParent",
		"page": "Modals & Controls · ModalBuilder",
		"href": "./modals-controls.html#modal-builder",
		"summary": "Lazily creates and returns the transform of the dedicated UIKit overlay canvas so modals do not parent under inactive…"
	},
	{
		"title": "Create",
		"page": "Modals & Controls · ModalBuilder",
		"href": "./modals-controls.html#modal-builder",
		"summary": "Creates a dimmed backdrop ( root , toggled to show/hide) and a framed diagonal-gradient panel with a…"
	},
	{
		"title": "CreateHeader",
		"page": "Modals & Controls · ModalBuilder",
		"href": "./modals-controls.html#modal-builder",
		"summary": "Adds an uppercase bold modal title row."
	},
	{
		"title": "CreateRow",
		"page": "Modals & Controls · ModalBuilder",
		"href": "./modals-controls.html#modal-builder",
		"summary": "Creates a fixed-height horizontal layout row for buttons or inline controls."
	},
	{
		"title": "CreateSectionHeader",
		"page": "Modals & Controls · ModalBuilder",
		"href": "./modals-controls.html#modal-builder",
		"summary": "Adds a muted uppercase section caption label."
	},
	{
		"title": "CreateSection",
		"page": "Modals & Controls · ModalBuilder",
		"href": "./modals-controls.html#modal-builder",
		"summary": "Creates a non-expanding vertical container for grouping related controls."
	},
	{
		"title": "CreateFlexPane",
		"page": "Modals & Controls · ModalBuilder",
		"href": "./modals-controls.html#modal-builder",
		"summary": "Creates a flexible vertical pane that expands to fill remaining modal height."
	},
	{
		"title": "CreateRecessedBox",
		"page": "Modals & Controls · ModalBuilder",
		"href": "./modals-controls.html#modal-builder",
		"summary": "Creates a recessed dark well using UiAssets.RecessedSurface ."
	},
	{
		"title": "CreateOverlayLabel",
		"page": "Modals & Controls · ModalBuilder",
		"href": "./modals-controls.html#modal-builder",
		"summary": "Creates a centred, non-raycasted muted status or empty-state label stretched across its parent."
	},
	{
		"title": "CreateCancelConfirmFooter",
		"page": "Modals & Controls · ModalBuilder",
		"href": "./modals-controls.html#modal-builder",
		"summary": "Adds a standard Cancel / Confirm footer row and returns the Confirm Button ."
	},
	{
		"title": "ConfirmModal",
		"page": "Modals & Controls",
		"href": "./modals-controls.html#confirm-modal",
		"summary": "Stackable confirmation and choice dialogue supporting 1-3 styled buttons, optional header icon, optional Escape…"
	},
	{
		"title": "Push",
		"page": "Modals & Controls · ConfirmModal",
		"href": "./modals-controls.html#confirm-modal",
		"summary": "Pushes a dialogue onto the confirmation stack and displays it immediately."
	},
	{
		"title": "PopCurrent",
		"page": "Modals & Controls · ConfirmModal",
		"href": "./modals-controls.html#confirm-modal",
		"summary": "Closes the topmost dialogue, revealing the previous stacked request or closing the modal if empty."
	},
	{
		"title": "CloseAll",
		"page": "Modals & Controls · ConfirmModal",
		"href": "./modals-controls.html#confirm-modal",
		"summary": "Clears all stacked dialogues and invokes each request's OnClosed hook. Also runs on scene unload."
	},
	{
		"title": "Shutdown",
		"page": "Modals & Controls · ConfirmModal",
		"href": "./modals-controls.html#confirm-modal",
		"summary": "Closes active dialogues and destroys the persistent host object on plugin unload."
	},
	{
		"title": "State properties",
		"page": "Modals & Controls · ConfirmModal",
		"href": "./modals-controls.html#confirm-modal",
		"summary": "Inspect whether a dialogue is open, its caller-defined Tag , or whether a button callback is mid-dispatch."
	},
	{
		"title": "Request fields",
		"page": "Modals & Controls · ConfirmModal",
		"href": "./modals-controls.html#confirm-modal",
		"summary": "Title defaults to \"CONFIRM\" when blank; HeaderIconColor defaults to white when its alpha is 0."
	},
	{
		"title": "TextPromptModal",
		"page": "Modals & Controls",
		"href": "./modals-controls.html#text-prompt-modal",
		"summary": "Text entry dialogue supporting single-line input, multi-line input, live in-place Markdown editing with a formatting…"
	},
	{
		"title": "IsOpen",
		"page": "Modals & Controls · TextPromptModal",
		"href": "./modals-controls.html#text-prompt-modal",
		"summary": "true while the prompt modal is open and holding input."
	},
	{
		"title": "Show",
		"page": "Modals & Controls · TextPromptModal",
		"href": "./modals-controls.html#text-prompt-modal",
		"summary": "Opens the prompt modal. Pass owner to close automatically if the owning structure or screen disappears. No-op on…"
	},
	{
		"title": "Close",
		"page": "Modals & Controls · TextPromptModal",
		"href": "./modals-controls.html#text-prompt-modal",
		"summary": "Closes silently without invoking cancel or confirm callbacks."
	},
	{
		"title": "Cancel",
		"page": "Modals & Controls · TextPromptModal",
		"href": "./modals-controls.html#text-prompt-modal",
		"summary": "Closes the prompt if open and invokes any registered onCancel callback."
	},
	{
		"title": "CloseIfOwner",
		"page": "Modals & Controls · TextPromptModal",
		"href": "./modals-controls.html#text-prompt-modal",
		"summary": "Closes the prompt only if it is currently bound to owner ."
	},
	{
		"title": "Shutdown",
		"page": "Modals & Controls · TextPromptModal",
		"href": "./modals-controls.html#text-prompt-modal",
		"summary": "Closes any open prompt and destroys the persistent singleton host on plugin unload."
	},
	{
		"title": "Control Builders",
		"page": "Modals & Controls",
		"href": "./modals-controls.html#controls",
		"summary": ""
	},
	{
		"title": "ButtonBuilder & ButtonStyle",
		"page": "Modals & Controls",
		"href": "./modals-controls.html#button-builder",
		"summary": "ButtonStyle variants: Default (dark slate), Primary (Stationeers orange), and Positive (Stationeers green)."
	},
	{
		"title": "Create",
		"page": "Modals & Controls · ButtonBuilder & ButtonStyle",
		"href": "./modals-controls.html#button-builder",
		"summary": "Creates a raised bevelled button with 2D UI audio. Pass width <= 0 to stretch flexibly across its parent row."
	},
	{
		"title": "CreateTabBar",
		"page": "Modals & Controls · ButtonBuilder & ButtonStyle",
		"href": "./modals-controls.html#button-builder",
		"summary": "Creates a horizontal pill-tab container distributing tabs evenly across its width."
	},
	{
		"title": "CreateTab",
		"page": "Modals & Controls · ButtonBuilder & ButtonStyle",
		"href": "./modals-controls.html#button-builder",
		"summary": "Adds an inactive pill tab button inside a tab bar."
	},
	{
		"title": "SetTabActive",
		"page": "Modals & Controls · ButtonBuilder & ButtonStyle",
		"href": "./modals-controls.html#button-builder",
		"summary": "Updates a tab button's colour block between active orange and inactive slate."
	},
	{
		"title": "CreateCheckbox",
		"page": "Modals & Controls · ButtonBuilder & ButtonStyle",
		"href": "./modals-controls.html#button-builder",
		"summary": "Creates a labelled checkbox toggle with vanilla checkmark sprite and toggle audio."
	},
	{
		"title": "CreateColorSwatch",
		"page": "Modals & Controls · ButtonBuilder & ButtonStyle",
		"href": "./modals-controls.html#button-builder",
		"summary": "Creates a colour swatch button with an inset fill and returns its highlightable outer border Image ."
	},
	{
		"title": "SetLabel",
		"page": "Modals & Controls · ButtonBuilder & ButtonStyle",
		"href": "./modals-controls.html#button-builder",
		"summary": "Updates the text of a button's child TextMeshProUGUI label if present."
	},
	{
		"title": "InputFieldBuilder",
		"page": "Modals & Controls",
		"href": "./modals-controls.html#input-field-builder",
		"summary": "Clones Stationeers' live InputWindow.Instance._singleLineInputField or _multiLineInputField so caret rendering and…"
	},
	{
		"title": "Create",
		"page": "Modals & Controls · InputFieldBuilder",
		"href": "./modals-controls.html#input-field-builder",
		"summary": "Creates a single-line or multi-line input field. Throws InvalidOperationException if InputWindow.Instance is not yet…"
	},
	{
		"title": "SetPlaceholder",
		"page": "Modals & Controls · InputFieldBuilder",
		"href": "./modals-controls.html#input-field-builder",
		"summary": "Updates the muted placeholder caption on an existing input field."
	},
	{
		"title": "AttachSearchIcon",
		"page": "Modals & Controls · InputFieldBuilder",
		"href": "./modals-controls.html#input-field-builder",
		"summary": "Attaches a monochrome magnifying-glass icon to the left edge and pads the text viewport so typed text clears it."
	},
	{
		"title": "DropdownBuilder , SliderBuilder , ScrollAreaBuilder & TileBuilder",
		"page": "Modals & Controls",
		"href": "./modals-controls.html#dropdown-slider-scroll-tile",
		"summary": ""
	},
	{
		"title": "DropdownBuilder.Create",
		"page": "Modals & Controls · DropdownBuilder , SliderBuilder , ScrollAreaBuilder & TileBuilder",
		"href": "./modals-controls.html#dropdown-slider-scroll-tile",
		"summary": "Creates a soft-shadowed dropdown with optional per-option icons, scrollbar, and pointer-driven DropdownItemHover…"
	},
	{
		"title": "DropdownBuilder.SyncCaptionIcon",
		"page": "Modals & Controls · DropdownBuilder , SliderBuilder , ScrollAreaBuilder & TileBuilder",
		"href": "./modals-controls.html#dropdown-slider-scroll-tile",
		"summary": "Shows or hides the caption icon to match the selected option. Call after SetValueWithoutNotify ."
	},
	{
		"title": "SliderBuilder.Create",
		"page": "Modals & Controls · DropdownBuilder , SliderBuilder , ScrollAreaBuilder & TileBuilder",
		"href": "./modals-controls.html#dropdown-slider-scroll-tile",
		"summary": "Creates a Settings-style horizontal slider with recessed track, orange fill bar, vertical pill handle, slider audio…"
	},
	{
		"title": "ScrollAreaBuilder.Create",
		"page": "Modals & Controls · DropdownBuilder , SliderBuilder , ScrollAreaBuilder & TileBuilder",
		"href": "./modals-controls.html#dropdown-slider-scroll-tile",
		"summary": "Creates a recessed vertical scroll area ( VerticalLayoutGroup or fixed-column GridLayoutGroup ), sunken scrollbar, and…"
	},
	{
		"title": "TileBuilder.CreateIcon",
		"page": "Modals & Controls · DropdownBuilder , SliderBuilder , ScrollAreaBuilder & TileBuilder",
		"href": "./modals-controls.html#dropdown-slider-scroll-tile",
		"summary": "Creates a raised tile displaying icon fitted inside, or an uppercase fallback label when icon is null ."
	},
	{
		"title": "TileBuilder.CreatePicture",
		"page": "Modals & Controls · DropdownBuilder , SliderBuilder , ScrollAreaBuilder & TileBuilder",
		"href": "./modals-controls.html#dropdown-slider-scroll-tile",
		"summary": "Creates a rounded edge-to-edge picture preview tile masked via UnityEngine.UI.Mask and centre-cropped to tileAspect ."
	},
	{
		"title": "TileBuilder.ApplyCoverUvRect",
		"page": "Modals & Controls · DropdownBuilder , SliderBuilder , ScrollAreaBuilder & TileBuilder",
		"href": "./modals-controls.html#dropdown-slider-scroll-tile",
		"summary": "Computes RawImage.uvRect so texture fills a container with aspect ratio containerAspect without stretching."
	},
	{
		"title": "TileBuilder.SetSelected",
		"page": "Modals & Controls · DropdownBuilder , SliderBuilder , ScrollAreaBuilder & TileBuilder",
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
		"title": "MarkdownLiveInput (public)",
		"page": "Modals & Controls · UI Components",
		"href": "./modals-controls.html#components",
		"summary": "Attach to a TMP_InputField to render in-place Markdown (headings, bullets, bold, italic, dimmed syntax tokens) via…"
	},
	{
		"title": "InputCaretSpacer (internal)",
		"page": "Modals & Controls · UI Components",
		"href": "./modals-controls.html#components",
		"summary": "Attached by InputFieldBuilder.Create . Pads TMP_InputField 's generated caret and selection highlight mesh quads after…"
	},
	{
		"title": "ScrollEdgeCues (public)",
		"page": "Modals & Controls · UI Components",
		"href": "./modals-controls.html#components",
		"summary": "Fades top and bottom edge gradient overlays when content overflows the viewport."
	},
	{
		"title": "ScrollGutterAutoLayout (internal)",
		"page": "Modals & Controls · UI Components",
		"href": "./modals-controls.html#components",
		"summary": "Collapses a ScrollRect viewport's right scrollbar gutter when content fits without scrolling, and toggles an optional…"
	},
	{
		"title": "DropdownItemHover (public)",
		"page": "Modals & Controls · UI Components",
		"href": "./modals-controls.html#components",
		"summary": "Drives hover tinting via IPointerEnterHandler / IPointerExitHandler on cloned TMP_Dropdown items (where Unity culls…"
	},
	{
		"title": "Core: Theme, Assets & Audio",
		"page": "Modals & Controls",
		"href": "./modals-controls.html#core-theme-assets",
		"summary": ""
	},
	{
		"title": "UiTheme",
		"page": "Modals & Controls",
		"href": "./modals-controls.html#ui-theme",
		"summary": "Vanilla Stationeers modal palette and ColorBlock presets. Modal panels and buttons use a top-left to bottom-right…"
	},
	{
		"title": "Rgb / WithAlpha",
		"page": "Modals & Controls · UiTheme",
		"href": "./modals-controls.html#ui-theme",
		"summary": "Constructs 0-255 RGB colours or returns a colour with a replaced alpha channel."
	},
	{
		"title": "AccentOrange / AccentOrangeHover",
		"page": "Modals & Controls · UiTheme",
		"href": "./modals-controls.html#ui-theme",
		"summary": "Primary Stationeers orange accent and hover highlight."
	},
	{
		"title": "PanelTopLeft → PanelBottomRight",
		"page": "Modals & Controls · UiTheme",
		"href": "./modals-controls.html#ui-theme",
		"summary": "Modal window panel gradient and 1 px outer rim."
	},
	{
		"title": "ButtonTopLeft → ButtonBottomRight",
		"page": "Modals & Controls · UiTheme",
		"href": "./modals-controls.html#ui-theme",
		"summary": "Raised buttons, dropdown triggers, and icon tiles. Also includes PrimaryButton* (orange) and PositiveButton* (green)."
	},
	{
		"title": "RecessedTopLeft → RecessedBottomRight",
		"page": "Modals & Controls · UiTheme",
		"href": "./modals-controls.html#ui-theme",
		"summary": "Recessed scroll wells and input fields; DropdownPopupFill is flat (23,23,28) ."
	},
	{
		"title": "TextPrimary / TextMuted / MarkdownSyntax",
		"page": "Modals & Controls · UiTheme",
		"href": "./modals-controls.html#ui-theme",
		"summary": "Primary text, muted headings/placeholders, and live Markdown punctuation tokens."
	},
	{
		"title": "TextSuccess / TextWarning / TextDanger",
		"page": "Modals & Controls · UiTheme",
		"href": "./modals-controls.html#ui-theme",
		"summary": "Semantic modal validation and status text colours (positive, caution, and error states)."
	},
	{
		"title": "ColorBlock presets & builders",
		"page": "Modals & Controls · UiTheme",
		"href": "./modals-controls.html#ui-theme",
		"summary": "ColorBlock presets with fadeDuration = 0.04f and no brown-multiplying orange tints on dark sprites."
	},
	{
		"title": "UiAssets & UiAudio",
		"page": "Modals & Controls",
		"href": "./modals-controls.html#ui-assets-audio",
		"summary": ""
	},
	{
		"title": "UiAssets.Font / ApplyFont",
		"page": "Modals & Controls · UiAssets & UiAudio",
		"href": "./modals-controls.html#ui-assets-audio",
		"summary": "Applies Stationeers' active UI font and default SDF material (avoiding headline dilation distortion on 12-16 px text)."
	},
	{
		"title": "UiAssets sprites",
		"page": "Modals & Controls · UiAssets & UiAudio",
		"href": "./modals-controls.html#ui-assets-audio",
		"summary": "Lazy-loaded procedural 9-sliced surfaces and UI icons (headless-safe). Call EnsureLoaded() to pre-warm or Reset() to…"
	},
	{
		"title": "UiAudio.Attach",
		"page": "Modals & Controls · UiAssets & UiAudio",
		"href": "./modals-controls.html#ui-assets-audio",
		"summary": "Attaches 2D non-positional hover and click feedback to a modal control. No-op on headless servers."
	},
	{
		"title": "UiAudio playback",
		"page": "Modals & Controls · UiAssets & UiAudio",
		"href": "./modals-controls.html#ui-assets-audio",
		"summary": "Triggers vanilla 2D UI sounds ( ClickLight , ClickMedium , HoverLight , SFX_UI_Checkbox , SFX_UI_CheckboxOff ,…"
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
		"summary": "Navigation.Mode.None preset preventing buttons, toggles, and scrollbars from sticking in the Selected state after…"
	},
	{
		"title": "CreateChild / ClearChildren / AddFlexSpacer",
		"page": "Modals & Controls · Core: UiPrimitives & UiTextFormatter",
		"href": "./modals-controls.html#core-primitives",
		"summary": "Hierarchy creation, cleanup, and flexible horizontal row spacers."
	},
	{
		"title": "StretchFull / AnchorTopStretch",
		"page": "Modals & Controls · Core: UiPrimitives & UiTextFormatter",
		"href": "./modals-controls.html#core-primitives",
		"summary": "RectTransform anchor/offset helpers used in both modals and WorldSpace screens."
	},
	{
		"title": "ConfigureSlicedImage / CreateStretchedImage / AddFramedSurface",
		"page": "Modals & Controls · Core: UiPrimitives & UiTextFormatter",
		"href": "./modals-controls.html#core-primitives",
		"summary": "9-sliced image setup. AddFramedSurface places the drop shadow at sibling 0 and background at sibling 1 on an Image-less…"
	},
	{
		"title": "SetFixedHeight / SetFixedSize",
		"page": "Modals & Controls · Core: UiPrimitives & UiTextFormatter",
		"href": "./modals-controls.html#core-primitives",
		"summary": "Configures LayoutElement min/preferred/flexible dimensions."
	},
	{
		"title": "CreateLabel / CreateCenteredLabel",
		"page": "Modals & Controls · Core: UiPrimitives & UiTextFormatter",
		"href": "./modals-controls.html#core-primitives",
		"summary": "Creates TextMeshProUGUI labels configured with UiAssets.ApplyFont ."
	},
	{
		"title": "Layout & scroll helpers",
		"page": "Modals & Controls · Core: UiPrimitives & UiTextFormatter",
		"href": "./modals-controls.html#core-primitives",
		"summary": "Wires buttons with NoNavigation , vertical/horizontal layout groups, and clamped scroll rects using…"
	},
	{
		"title": "UiTextFormatter.FormatMarkdown",
		"page": "Modals & Controls · Core: UiPrimitives & UiTextFormatter",
		"href": "./modals-controls.html#core-primitives",
		"summary": "Converts # Heading , ## Subheading , - bullet , **bold** , and *italic* into TMP rich text for read-only display,…"
	},
	{
		"title": "UiTextFormatter.FormatMarkdownInPlace",
		"page": "Modals & Controls · Core: UiPrimitives & UiTextFormatter",
		"href": "./modals-controls.html#core-primitives",
		"summary": "Formats Markdown in-place while preserving a 1-to-1 visible character count so live input carets and selections stay…"
	},
	{
		"title": "Core: Procedural Sprites, Icons & Pixel Drawing",
		"page": "Modals & Controls",
		"href": "./modals-controls.html#core-graphics",
		"summary": ""
	},
	{
		"title": "ProceduralSprites",
		"page": "Modals & Controls",
		"href": "./modals-controls.html#procedural-sprites",
		"summary": ""
	},
	{
		"title": "9-sliced surfaces",
		"page": "Modals & Controls · ProceduralSprites",
		"href": "./modals-controls.html#procedural-sprites",
		"summary": "Anti-aliased rounded rectangles with configurable corner radius and border thickness."
	},
	{
		"title": "Shadows & fades",
		"page": "Modals & Controls · ProceduralSprites",
		"href": "./modals-controls.html#procedural-sprites",
		"summary": "Match innerRadius to the panel's corner radius for feathered drop shadows."
	},
	{
		"title": "Monochrome icons",
		"page": "Modals & Controls · ProceduralSprites",
		"href": "./modals-controls.html#procedural-sprites",
		"summary": "White-on-transparent sprites tintable via Image.color ."
	},
	{
		"title": "ProceduralIconCanvas",
		"page": "Modals & Controls",
		"href": "./modals-controls.html#procedural-icon-canvas",
		"summary": "Anti-aliased 2D monochrome (white-on-transparent) rasteriser for drawing runtime icons without PNG assets."
	},
	{
		"title": "Constructors & Create",
		"page": "Modals & Controls · ProceduralIconCanvas",
		"href": "./modals-controls.html#procedural-icon-canvas",
		"summary": "Allocates a canvas, or creates, draws, and converts to a Sprite in one call."
	},
	{
		"title": "Drawing primitives",
		"page": "Modals & Controls · ProceduralIconCanvas",
		"href": "./modals-controls.html#procedural-icon-canvas",
		"summary": "Max-alpha coverage drawing plus ClearCircle / ClearSegment for negative-space cutouts."
	},
	{
		"title": "Export & trimming",
		"page": "Modals & Controls · ProceduralIconCanvas",
		"href": "./modals-controls.html#procedural-icon-canvas",
		"summary": "Uploads pixels to a non-readable Texture2D wrapped in a Sprite (caller owns the returned sprite/texture)."
	},
	{
		"title": "PixelDrawing",
		"page": "Modals & Controls",
		"href": "./modals-controls.html#pixel-drawing",
		"summary": "CPU-side Color32[] RGBA32 buffer drawing primitives for procedural textures, compositing, and live map rendering."
	},
	{
		"title": "Fill",
		"page": "Modals & Controls · PixelDrawing",
		"href": "./modals-controls.html#pixel-drawing",
		"summary": "Fills the entire buffer with color , preserving its alpha channel (e.g. Color.clear )."
	},
	{
		"title": "FillRect",
		"page": "Modals & Controls · PixelDrawing",
		"href": "./modals-controls.html#pixel-drawing",
		"summary": "Fills a clamped axis-aligned rectangle."
	},
	{
		"title": "DrawGrid",
		"page": "Modals & Controls · PixelDrawing",
		"href": "./modals-controls.html#pixel-drawing",
		"summary": "Draws an evenly spaced 1 px background grid aligned to (originX, originY) ."
	},
	{
		"title": "DrawDisc",
		"page": "Modals & Controls · PixelDrawing",
		"href": "./modals-controls.html#pixel-drawing",
		"summary": "Draws an anti-aliased filled circle."
	},
	{
		"title": "EraseDisc",
		"page": "Modals & Controls · PixelDrawing",
		"href": "./modals-controls.html#pixel-drawing",
		"summary": "Punches an anti-aliased transparent circular hole so the underlying UI surface shows through."
	},
	{
		"title": "DrawThickLine",
		"page": "Modals & Controls · PixelDrawing",
		"href": "./modals-controls.html#pixel-drawing",
		"summary": "Draws an anti-aliased round-capped line segment."
	},
	{
		"title": "BlendPixel",
		"page": "Modals & Controls · PixelDrawing",
		"href": "./modals-controls.html#pixel-drawing",
		"summary": "Porter-Duff source-over alpha blend preserving transparency when the destination pixel is not opaque."
	},
	{
		"title": "RotateSquare90CW",
		"page": "Modals & Controls · PixelDrawing",
		"href": "./modals-controls.html#pixel-drawing",
		"summary": "Rotates a square bottom-up RGBA32 buffer 90° clockwise."
	},
	{
		"title": "DrawRectOutline",
		"page": "Modals & Controls · PixelDrawing",
		"href": "./modals-controls.html#pixel-drawing",
		"summary": "Draws a hollow rectangle outline of thickness pixels inside the specified bounds."
	},
	{
		"title": "ScreenBuilder",
		"page": "WorldSpace Screens",
		"href": "./screens.html#screen-builder",
		"summary": "Builds WorldSpace screen roots managed by ScreenViewportScaler , bezel-safe headers, Comms-style steel-framed panels,…"
	},
	{
		"title": "Mount",
		"page": "WorldSpace Screens · ScreenBuilder",
		"href": "./screens.html#screen-builder",
		"summary": "Creates a screen root, appends it to motherboard.Screens , and mounts it immediately if the board is already inserted…"
	},
	{
		"title": "Create",
		"page": "WorldSpace Screens · ScreenBuilder",
		"href": "./screens.html#screen-builder",
		"summary": "Creates a standalone full-bleed WorldSpace screen root with a ScreenViewportScaler ."
	},
	{
		"title": "SetStyle / SetBackdropColor",
		"page": "WorldSpace Screens · ScreenBuilder",
		"href": "./screens.html#screen-builder",
		"summary": "Updates a screen root's backdrop preset or custom rounded surface colour at runtime."
	},
	{
		"title": "CreateHeader",
		"page": "WorldSpace Screens · ScreenBuilder",
		"href": "./screens.html#screen-builder",
		"summary": "Creates a bezel-safe uppercase header row. Set muted: true for a centred Console title; false left-aligns a bold…"
	},
	{
		"title": "CreateFramedPanel",
		"page": "WorldSpace Screens · ScreenBuilder",
		"href": "./screens.html#screen-builder",
		"summary": "Creates a Comms-style dark panel with a 2 px steel border. Pass height <= 0 to fill remaining vertical space."
	},
	{
		"title": "CreateRow / CreateColumn / CreatePage",
		"page": "WorldSpace Screens · ScreenBuilder",
		"href": "./screens.html#screen-builder",
		"summary": "Horizontal rows, vertical columns, and flexible full-viewport pages (toggle SetActive to switch pages)."
	},
	{
		"title": "CreateDivider / CreateSpacer",
		"page": "WorldSpace Screens · ScreenBuilder",
		"href": "./screens.html#screen-builder",
		"summary": "Adds a 2 px steel horizontal divider line or an invisible fixed-height spacer."
	},
	{
		"title": "CreateSectionHeader",
		"page": "WorldSpace Screens · ScreenBuilder",
		"href": "./screens.html#screen-builder",
		"summary": "Creates a muted uppercase section caption or custom-coloured sub-heading."
	},
	{
		"title": "CreateCollapsibleSection",
		"page": "WorldSpace Screens · ScreenBuilder",
		"href": "./screens.html#screen-builder",
		"summary": "Creates a collapsible chevron header and returns its vertical body container, rebuilding layoutRoot on toggle."
	},
	{
		"title": "CreateCollapsiblePane",
		"page": "WorldSpace Screens · ScreenBuilder",
		"href": "./screens.html#screen-builder",
		"summary": "Creates a full-width clickable collapsible pane: bordered well card when nested: false , or compact bar with left guide…"
	},
	{
		"title": "CreateRoundedSurface",
		"page": "WorldSpace Screens · ScreenBuilder",
		"href": "./screens.html#screen-builder",
		"summary": "Creates a full-face rounded surface whose bezel margin, concentric corner radius, and matte glass overlay…"
	},
	{
		"title": "ScreenLayoutBuilder",
		"page": "WorldSpace Screens",
		"href": "./screens.html#screen-layout",
		"summary": "Composite layout and navigation helpers shared across Console, Computer, and Tablet screens."
	},
	{
		"title": "CreateMaskedSurface",
		"page": "WorldSpace Screens · ScreenLayoutBuilder",
		"href": "./screens.html#screen-layout",
		"summary": "Creates a rounded, UnityEngine.UI.Mask -clipped screen surface with a VerticalLayoutGroup ."
	},
	{
		"title": "CreateVerticalView",
		"page": "WorldSpace Screens · ScreenLayoutBuilder",
		"href": "./screens.html#screen-layout",
		"summary": "Creates a full-stretch vertical view container inside a parent stage."
	},
	{
		"title": "CreateSubPageHeader",
		"page": "WorldSpace Screens · ScreenLayoutBuilder",
		"href": "./screens.html#screen-layout",
		"summary": "Creates a sub-page header row with a < Back button and a bold title label (optionally ellipsised)."
	},
	{
		"title": "CreateFramedColorChip",
		"page": "WorldSpace Screens · ScreenLayoutBuilder",
		"href": "./screens.html#screen-layout",
		"summary": "Adds a framed 28×28 clickable colour chip aligned with configuration list row buttons."
	},
	{
		"title": "CreateColoredToggleRow",
		"page": "WorldSpace Screens · ScreenLayoutBuilder",
		"href": "./screens.html#screen-layout",
		"summary": "Creates a composite list row with an ON/OFF toggle button, a 28×28 colour chip, and a selectable label button."
	},
	{
		"title": "AddRichBlock",
		"page": "WorldSpace Screens · ScreenLayoutBuilder",
		"href": "./screens.html#screen-layout",
		"summary": "Adds a word-wrapped rich-text block with normalised paragraph breaks and optional inline TMP <link=\"Id\"> click…"
	},
	{
		"title": "AddLinkChips",
		"page": "WorldSpace Screens · ScreenLayoutBuilder",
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
		"summary": "Creates a centred large numeric readout (title, value, unit) and returns all three text handles for zero-allocation…"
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
		"summary": "Creates a word-wrapped text label that expands vertically inside a VerticalLayoutGroup ."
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
		"title": "CreateStatusBadge / SetStatusBadge",
		"page": "WorldSpace Screens · ScreenDisplayBuilder & ScreenGauge",
		"href": "./screens.html#screen-display",
		"summary": "Creates and updates flat coloured status badges (e.g. ONLINE , PRESSURISING ) with automatic contrast text."
	},
	{
		"title": "CreateGauge",
		"page": "WorldSpace Screens · ScreenDisplayBuilder & ScreenGauge",
		"href": "./screens.html#screen-display",
		"summary": "Creates a horizontal pill bar or vertical column gauge with an optional text overlay."
	},
	{
		"title": "ScreenGauge (MonoBehaviour)",
		"page": "WorldSpace Screens · ScreenDisplayBuilder & ScreenGauge",
		"href": "./screens.html#screen-display",
		"summary": "Clamps normalizedValue to 0-1 and updates fill anchor and variant colour in-place."
	},
	{
		"title": "CreateStatCard",
		"page": "WorldSpace Screens · ScreenDisplayBuilder & ScreenGauge",
		"href": "./screens.html#screen-display",
		"summary": "Creates a compact framed stat card (muted caption over bold auto-sized value) for tablet and compact terminal readouts."
	},
	{
		"title": "ScreenButtonBuilder",
		"page": "WorldSpace Screens",
		"href": "./screens.html#screen-buttons",
		"summary": "3D crosshair-friendly terminal buttons, Wall Console action pads, ON/OFF toggles, Comms-style underline/block tab bars,…"
	},
	{
		"title": "Create / SetLabel / SetVariant",
		"page": "WorldSpace Screens · ScreenButtonBuilder",
		"href": "./screens.html#screen-buttons",
		"summary": "Creates a flat terminal button and updates its label or ScreenVariant in-place."
	},
	{
		"title": "CreateActionPad / SetActionPadState",
		"page": "WorldSpace Screens · ScreenButtonBuilder",
		"href": "./screens.html#screen-buttons",
		"summary": "Large Wall Console button. Pass subtitle for a two-line card (Label / Value ) or leave height <= 0 to fill the console…"
	},
	{
		"title": "CreateToggle / SetToggleState",
		"page": "WorldSpace Screens · ScreenButtonBuilder",
		"href": "./screens.html#screen-buttons",
		"summary": "Creates a toggle row with an ON / OFF pill badge. SetToggleState updates state silently without firing onChanged (safe…"
	},
	{
		"title": "CreateTabBar / CreateTab / SetTabActive",
		"page": "WorldSpace Screens · ScreenButtonBuilder",
		"href": "./screens.html#screen-buttons",
		"summary": "Comms-style tab strip: 2 px steel underline when inactive, solid steel block when active."
	},
	{
		"title": "CreateIconButton / SetIcon",
		"page": "WorldSpace Screens · ScreenButtonBuilder",
		"href": "./screens.html#screen-buttons",
		"summary": "Square icon button for settings gears, clear crosses, home buttons, or step-scroll controls."
	},
	{
		"title": "CreateCompactButton / SetSegmentedActive",
		"page": "WorldSpace Screens · ScreenButtonBuilder",
		"href": "./screens.html#screen-buttons",
		"summary": "Compact flat toolbar/tab button for tablets and dense screens, plus a segmented active-state toggle."
	},
	{
		"title": "CreateCheckbox",
		"page": "WorldSpace Screens · ScreenButtonBuilder",
		"href": "./screens.html#screen-buttons",
		"summary": "Compact inline checkbox (sunken square tick-box with UiAssets.Checkmark beside a label) for WorldSpace terminal toolbars."
	},
	{
		"title": "InlineTextEditorState",
		"page": "WorldSpace Screens",
		"href": "./screens.html#inline-text-editor-state",
		"summary": "Pure, Unity-free single-line inline text editing state machine (caret position, select-all, key-repeat timing via…"
	},
	{
		"title": "ScreenInputBuilder , ScreenInlineInput & ScreenInlineTextOps",
		"page": "WorldSpace Screens",
		"href": "./screens.html#screen-inputs",
		"summary": "WorldSpace dropdowns (pre-wired with MyGraphicsRaycaster ), colour swatch strips, and text fields that either open…"
	},
	{
		"title": "PreferInlineInput",
		"page": "WorldSpace Screens · ScreenInputBuilder , ScreenInlineInput & ScreenInlineTextOps",
		"href": "./screens.html#screen-inputs",
		"summary": "Process-wide preference (persisted in PlayerPrefs ) selecting inline typing vs TextPromptModal for CreatePrompt fields."
	},
	{
		"title": "CreateDropdown",
		"page": "WorldSpace Screens · ScreenInputBuilder , ScreenInlineInput & ScreenInlineTextOps",
		"href": "./screens.html#screen-inputs",
		"summary": "Creates a WorldSpace TMP_Dropdown pre-attached with Stationeers' MyGraphicsRaycaster so 3D crosshair clicks hit popup…"
	},
	{
		"title": "CreatePrompt",
		"page": "WorldSpace Screens · ScreenInputBuilder , ScreenInlineInput & ScreenInlineTextOps",
		"href": "./screens.html#screen-inputs",
		"summary": "Creates a prompt button supporting single-line, multi-line, and Markdown. height == 0 uses 34 px (single) or 104 px…"
	},
	{
		"title": "SetPromptValue / GetPromptValue",
		"page": "WorldSpace Screens · ScreenInputBuilder , ScreenInlineInput & ScreenInlineTextOps",
		"href": "./screens.html#screen-inputs",
		"summary": "Reads or silently updates a prompt field's stored string without firing onSubmitted ."
	},
	{
		"title": "CreateInlineInput",
		"page": "WorldSpace Screens · ScreenInputBuilder , ScreenInlineInput & ScreenInlineTextOps",
		"href": "./screens.html#screen-inputs",
		"summary": "Creates a direct 3D text input. Pass unlockCursorWhenFocused: false for stationary Consoles (free-look auto-blurs on…"
	},
	{
		"title": "CreateColorSwatchStrip / SetColorSwatchSelected",
		"page": "WorldSpace Screens · ScreenInputBuilder , ScreenInlineInput & ScreenInlineTextOps",
		"href": "./screens.html#screen-inputs",
		"summary": "Builds a horizontal row of clickable colour swatches and returns their outer border images for external selection…"
	},
	{
		"title": "ScreenInlineInput & ScreenInlineTextOps",
		"page": "WorldSpace Screens",
		"href": "./screens.html#screen-inline-input",
		"summary": ""
	},
	{
		"title": "ScreenInlineInput options",
		"page": "WorldSpace Screens · ScreenInlineInput & ScreenInlineTextOps",
		"href": "./screens.html#screen-inline-input",
		"summary": "Configures single/multi-line/Markdown mode, cursor locking, look-away distance, and custom per-frame focus validity…"
	},
	{
		"title": "ScreenInlineInput state & callbacks",
		"page": "WorldSpace Screens · ScreenInlineInput & ScreenInlineTextOps",
		"href": "./screens.html#screen-inline-input",
		"summary": "Inspects live value/focus and subscribes to edits and submissions (Enter in single-line, Ctrl+Enter in multi-line, or…"
	},
	{
		"title": "ScreenInlineInput methods",
		"page": "WorldSpace Screens · ScreenInlineInput & ScreenInlineTextOps",
		"href": "./screens.html#screen-inline-input",
		"summary": "Programmatic text updates and focus control. Double-clicking the field selects all text."
	},
	{
		"title": "ScreenInlineTextOps",
		"page": "WorldSpace Screens · ScreenInlineInput & ScreenInlineTextOps",
		"href": "./screens.html#screen-inline-input",
		"summary": "Text-navigation and input-sanitisation utilities backing ScreenInlineInput (strips control chars, normalises line…"
	},
	{
		"title": "ScreenListBuilder",
		"page": "WorldSpace Screens",
		"href": "./screens.html#screen-lists",
		"summary": "Sunken vertical scroll lists with page-proportional ▲ / ▼ crosshair step buttons, high-contrast selectable rows (with…"
	},
	{
		"title": "Create",
		"page": "WorldSpace Screens · ScreenListBuilder",
		"href": "./screens.html#screen-lists",
		"summary": "Creates a scroll list with flat scrollbar and ▲ / ▼ crosshair step buttons. Set showFrame: false for a frameless…"
	},
	{
		"title": "CreateItem (3 overloads)",
		"page": "WorldSpace Screens · ScreenListBuilder",
		"href": "./screens.html#screen-lists",
		"summary": "Creates a selectable high-contrast row. The icon overloads reserve the icon column even when icon is null so sibling…"
	},
	{
		"title": "SetItemSelected / SetItemIcon",
		"page": "WorldSpace Screens · ScreenListBuilder",
		"href": "./screens.html#screen-lists",
		"summary": "Switches row state between slate (unselected) and bright green (selected), or updates its icon sprite."
	},
	{
		"title": "CreateTwoColumnGrid<T>",
		"page": "WorldSpace Screens · ScreenListBuilder",
		"href": "./screens.html#screen-lists",
		"summary": "Lays out items in 2-column rows, placing any isWide items in full-width single-column rows underneath."
	},
	{
		"title": "CreateGridCard / CreateGridSpacer",
		"page": "WorldSpace Screens · ScreenListBuilder",
		"href": "./screens.html#screen-lists",
		"summary": "Flexible-width clickable grid card and balancing spacer cell for odd-length rows."
	},
	{
		"title": "ScrollToChild",
		"page": "WorldSpace Screens · ScreenListBuilder",
		"href": "./screens.html#screen-lists",
		"summary": "Scrolls vertically so target (including nested children) sits flush with the top of the viewport."
	},
	{
		"title": "ScreenViewportScaler & ScreenGlassOverlay",
		"page": "WorldSpace Screens",
		"href": "./screens.html#scaling-glass",
		"summary": "ScreenViewportScaler adapts layouts across vanilla Computers, Consoles, Laptops, 2×2 / 3×3 Large Consoles, and Modular…"
	},
	{
		"title": "ScreenScaleMode (enum)",
		"page": "WorldSpace Screens · ScreenViewportScaler & ScreenGlassOverlay",
		"href": "./screens.html#scaling-glass",
		"summary": "FitReference normalises the shorter axis to ReferenceSize (magnifying on large consoles); PhysicalDensity scales…"
	},
	{
		"title": "ScreenViewportScaler properties",
		"page": "WorldSpace Screens · ScreenViewportScaler & ScreenGlassOverlay",
		"href": "./screens.html#scaling-glass",
		"summary": "Calibrated so a vanilla 1×1 Console (~0.47 m) maps to ~400×400 while a 3×3 Large Console maps to ~1200×1200 in…"
	},
	{
		"title": "OnViewportResized / RefreshBezelSurfaces",
		"page": "WorldSpace Screens · ScreenViewportScaler & ScreenGlassOverlay",
		"href": "./screens.html#scaling-glass",
		"summary": "Subscribe to adapt responsive layouts for wide/portrait/multi-tile displays, or refresh concentric bezel radii and…"
	},
	{
		"title": "ScreenGlassOverlay (internal MonoBehaviour)",
		"page": "WorldSpace Screens · ScreenViewportScaler & ScreenGlassOverlay",
		"href": "./screens.html#scaling-glass",
		"summary": "Renders a non-raycasted PBR transparent matte LCD mesh ( ScreenAssets.MatteLcdMaterial ) in front of the screen.…"
	},
	{
		"title": "Handheld Tablets, Visor Overlays & Arm IK",
		"page": "WorldSpace Screens",
		"href": "./screens.html#tablet-visor-ik",
		"summary": ""
	},
	{
		"title": "TabletScreenHost",
		"page": "WorldSpace Screens",
		"href": "./screens.html#tablet-screen-host",
		"summary": "Hosts interactive UIKit screens inside handheld Tablet cartridges without breaking serialised vanilla cartridge…"
	},
	{
		"title": "CreateScreen",
		"page": "WorldSpace Screens · TabletScreenHost",
		"href": "./screens.html#tablet-screen-host",
		"summary": "Creates a Tablet-proportioned WorldSpace UIKit screen with matte LCD glass overlay."
	},
	{
		"title": "SoftHideChildren",
		"page": "WorldSpace Screens · TabletScreenHost",
		"href": "./screens.html#tablet-screen-host",
		"summary": "Hides cloned vanilla cartridge child UI via CanvasGroup without destroying GameObject s."
	},
	{
		"title": "ResolveCanvas / ConfigureCanvasSharpness",
		"page": "WorldSpace Screens · TabletScreenHost",
		"href": "./screens.html#tablet-screen-host",
		"summary": "Locates the Tablet's WorldSpace Canvas and raises dynamicPixelsPerUnit so small handheld TMP glyphs stay sharp."
	},
	{
		"title": "SetRaycasterEnabled",
		"page": "WorldSpace Screens · TabletScreenHost",
		"href": "./screens.html#tablet-screen-host",
		"summary": "Toggles a GraphicRaycaster on the Tablet canvas for Alt-click pointer interaction, binding worldCamera to the active…"
	},
	{
		"title": "SetCrosshairHidden",
		"page": "WorldSpace Screens · TabletScreenHost",
		"href": "./screens.html#tablet-screen-host",
		"summary": "Temporarily hides and restores the HUD centre-dot crosshair while zoomed into a handheld Tablet."
	},
	{
		"title": "VisorOverlayHost",
		"page": "WorldSpace Screens",
		"href": "./screens.html#visor-overlay-host",
		"summary": "3D first-person WorldSpace overlay mounted inside Stationeers' helmet overlay hierarchy. Manages non-raycasted Canvas…"
	},
	{
		"title": "TryCreate",
		"page": "WorldSpace Screens · VisorOverlayHost",
		"href": "./screens.html#visor-overlay-host",
		"summary": "Creates a visor overlay host, or returns null on headless builds or before the helmet overlay is available."
	},
	{
		"title": "Handles & tuning",
		"page": "WorldSpace Screens · VisorOverlayHost",
		"href": "./screens.html#visor-overlay-host",
		"summary": "Attach UI children to CanvasRect and tune rotational lag via the inertia properties."
	},
	{
		"title": "Lifecycle methods",
		"page": "WorldSpace Screens · VisorOverlayHost",
		"href": "./screens.html#visor-overlay-host",
		"summary": "Call ApplyLayer() after adding UI children so they render on the helmet overlay layer, and call…"
	},
	{
		"title": "HandheldInspectIk",
		"page": "WorldSpace Screens",
		"href": "./screens.html#handheld-inspect-ik",
		"summary": "Analytical 2-bone humanoid arm and head-nod IK solver for raising handheld devices (such as Tablets) into view in…"
	},
	{
		"title": "Apply",
		"page": "WorldSpace Screens · HandheldInspectIk",
		"href": "./screens.html#handheld-inspect-ik",
		"summary": "Call from a late LateUpdate (e.g. [DefaultExecutionOrder(10000)] ) after Animator , Human.LateUpdate , and…"
	},
	{
		"title": "Default constants",
		"page": "WorldSpace Screens · HandheldInspectIk",
		"href": "./screens.html#handheld-inspect-ik",
		"summary": "Defaults for first-person legibility and third-person posture."
	},
	{
		"title": "HandheldInspectState",
		"page": "WorldSpace Screens",
		"href": "./screens.html#handheld-inspect-state",
		"summary": "Higher-level handheld inspect-zoom state tracker wrapping HandheldInspectIk and TabletScreenHost.SetCrosshairHidden ,…"
	},
	{
		"title": "CircuitboardScreenHost",
		"page": "WorldSpace Screens",
		"href": "./screens.html#circuitboard-screen-host",
		"summary": "Reusable WorldSpace Console Circuitboard base behaviour managing dual live/config ScreenBuilder.Mount viewports,…"
	},
	{
		"title": "SuppressedScreenState",
		"page": "WorldSpace Screens",
		"href": "./screens.html#suppressed-screen-state",
		"summary": "Reversibly captures and hides vanilla root Graphic.enabled , child CanvasGroup properties, and descendant 3D…"
	},
	{
		"title": "ScreenLodBridge",
		"page": "WorldSpace Screens",
		"href": "./screens.html#screen-lod-bridge",
		"summary": "Zero-dependency reflection bridge to InteractiveScreenLod 's ScreenLodApi ( IsAvailable , IsActive ,…"
	},
	{
		"title": "ScreenInlineRename",
		"page": "WorldSpace Screens",
		"href": "./screens.html#screen-inline-rename",
		"summary": "Manages a WorldSpace title label that toggles in place into a ScreenInlineInput for diegetic renaming."
	},
	{
		"title": "DeviceScreenHost, ScreenSurfacePose & DeviceScreenInputHooks",
		"page": "WorldSpace Screens",
		"href": "./screens.html#device-screen-host",
		"summary": "Mounts flush WorldSpace UIKit screens onto arbitrary devices with surface pose solvers and opt-in 3D crosshair click hooks."
	},
	{
		"title": "MonochromeLcdBuilder & MonochromeLcdBacklight",
		"page": "WorldSpace Screens",
		"href": "./screens.html#monochrome-lcd",
		"summary": "Dark-ink-on-backlit-LCD WorldSpace display builders and emission backlight control for tools and analysers."
	},
	{
		"title": "Widgets, Overlays & Vector Graphics",
		"page": "WorldSpace Screens",
		"href": "./screens.html#screen-widgets-vectors",
		"summary": "ScreenArcGauge, ScreenTabBar, ScreenMenuBar, ScreenBootOverlay, ScreenKioskIdleView, ScreenAspectLayout, ScreenAspectClassifier, VectorMapCanvas, and VectorMeshHelpers."
	},
	{
		"title": "ScreenArcGauge",
		"page": "WorldSpace Screens · Widgets, Overlays & Vector Graphics",
		"href": "./screens.html#screen-widgets-vectors",
		"summary": "220-degree semicircular vector arc gauge with outer scale ticks for WorldSpace console screens."
	},
	{
		"title": "ScreenTabBar",
		"page": "WorldSpace Screens · Widgets, Overlays & Vector Graphics",
		"href": "./screens.html#screen-widgets-vectors",
		"summary": "Compact horizontal tab strip highlighting the active tab and toggling bound panels automatically."
	},
	{
		"title": "ScreenMenuBar & ScreenMenuItem",
		"page": "WorldSpace Screens · Widgets, Overlays & Vector Graphics",
		"href": "./screens.html#screen-widgets-vectors",
		"summary": "Workstation dropdown menu bar (File, Edit, View, etc.) for 3D WorldSpace terminal screens with shortcut hints and shared MyGraphicsRaycaster popups."
	},
	{
		"title": "ScreenBootOverlay",
		"page": "WorldSpace Screens · Widgets, Overlays & Vector Graphics",
		"href": "./screens.html#screen-widgets-vectors",
		"summary": "Compact BIOS/POST power-on self-test overlay mounted inside a WorldSpace UIKit viewport."
	},
	{
		"title": "ScreenKioskIdleView",
		"page": "WorldSpace Screens · Widgets, Overlays & Vector Graphics",
		"href": "./screens.html#screen-widgets-vectors",
		"summary": "Accent-badged kiosk idle view with animated pulse rings and responsive 1x1 / 2x1 / 1x2 layout positioning."
	},
	{
		"title": "ScreenAspectLayout & ScreenAspectClassifier",
		"page": "WorldSpace Screens · Widgets, Overlays & Vector Graphics",
		"href": "./screens.html#screen-widgets-vectors",
		"summary": "Pure aspect-ratio bucketing (Square, Wide, Tall) and symmetric Cover-scaling UV calculation."
	},
	{
		"title": "VectorMapCanvas",
		"page": "WorldSpace Screens · Widgets, Overlays & Vector Graphics",
		"href": "./screens.html#screen-widgets-vectors",
		"summary": "Lightweight MaskableGraphic vector canvas for 2D orbital and schematic maps clipped inside a RectMask2D."
	},
	{
		"title": "VectorMeshHelpers",
		"page": "WorldSpace Screens · Widgets, Overlays & Vector Graphics",
		"href": "./screens.html#screen-widgets-vectors",
		"summary": "Shared 2D VertexHelper geometry primitives for custom gauges, vector maps, and reticles."
	},
	{
		"title": "ScreenTheme , ScreenAssets & ScreenAudio",
		"page": "WorldSpace Screens",
		"href": "./screens.html#screen-theme-assets-audio",
		"summary": ""
	},
	{
		"title": "ScreenStyle (enum)",
		"page": "WorldSpace Screens · ScreenTheme , ScreenAssets & ScreenAudio",
		"href": "./screens.html#screen-theme-assets-audio",
		"summary": "Backdrop presets matching vanilla Comms Terminals, Wall Consoles, and Data-Disk Setup screens."
	},
	{
		"title": "ScreenVariant (enum)",
		"page": "WorldSpace Screens · ScreenTheme , ScreenAssets & ScreenAudio",
		"href": "./screens.html#screen-theme-assets-audio",
		"summary": "Semantic colour variants for buttons, action pads, status badges, and gauges."
	},
	{
		"title": "ScreenTheme helpers & palette",
		"page": "WorldSpace Screens · ScreenTheme , ScreenAssets & ScreenAudio",
		"href": "./screens.html#screen-theme-assets-audio",
		"summary": "High-contrast flat palette and ColorBlock presets for WorldSpace lighting."
	},
	{
		"title": "PaintPaletteHelper",
		"page": "WorldSpace Screens · ScreenTheme , ScreenAssets & ScreenAudio",
		"href": "./screens.html#screen-theme-assets-audio",
		"summary": "Resolves Stationeers vanilla paint swatches ( ColorType 0..11) plus Metallic Paints DLC swatches for colour pickers and…"
	},
	{
		"title": "ScreenAssets",
		"page": "WorldSpace Screens · ScreenTheme , ScreenAssets & ScreenAudio",
		"href": "./screens.html#screen-theme-assets-audio",
		"summary": "Lazy-loaded procedural flat sprites, icons, and shared PBR transparent matte LCD material (headless-safe; call Reset()…"
	},
	{
		"title": "ScreenAudio",
		"page": "WorldSpace Screens · ScreenTheme , ScreenAssets & ScreenAudio",
		"href": "./screens.html#screen-theme-assets-audio",
		"summary": "Plays 3D positional, atmosphere-attenuated vanilla UI clicks and focus ticks from in-world devices. No-op on headless…"
	}
];
