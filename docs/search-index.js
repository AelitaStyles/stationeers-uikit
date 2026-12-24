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
		"summary": "Place stationeers-uikit beside your mod repo (or as a submodule) and import StationeersUiKit.props in your .csproj:"
	},
	{
		"title": "Quick start: 2D modal",
		"page": "Overview",
		"href": "./index.html#quick-start-modal",
		"summary": "Subclass ModalWindowBase for cursor unlock, hotkey suppression, and Escape/Enter on key-up:"
	},
	{
		"title": "Quick start: console screen",
		"page": "Overview",
		"href": "./index.html#quick-start-screen",
		"summary": "Mount screens on a Circuitboard (or Motherboard) via ScreenBuilder.Mount. Screens[0] is the live view; Screens[1] opens…"
	},
	{
		"title": "Stationeers UI gotchas",
		"page": "Overview",
		"href": "./index.html#gotchas",
		"summary": ""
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
		"summary": "Base class for UIKit modals. Registers with MouseModeController (cursor unlock), claims KeyInputState.Typing in…"
	},
	{
		"title": "UnlockCursor",
		"page": "Modals & Controls · ModalWindowBase",
		"href": "./modals-controls.html#modal-window-base",
		"summary": "IModal.UnlockCursor. Override to false for keyboard-only overlays that keep camera free-look active."
	},
	{
		"title": "InputStateKey",
		"page": "Modals & Controls · ModalWindowBase",
		"href": "./modals-controls.html#modal-window-base",
		"summary": "Unique key passed to KeyManager.SetInputState while open."
	},
	{
		"title": "CanCloseOnEscape",
		"page": "Modals & Controls · ModalWindowBase",
		"href": "./modals-controls.html#modal-window-base",
		"summary": "Whether releasing Cancel triggers OnEscapePressed()."
	},
	{
		"title": "IsModalInputAcquired",
		"page": "Modals & Controls · ModalWindowBase",
		"href": "./modals-controls.html#modal-window-base",
		"summary": "true while registered with MouseModeController and KeyManager."
	},
	{
		"title": "IsTopModal",
		"page": "Modals & Controls · ModalWindowBase",
		"href": "./modals-controls.html#modal-window-base",
		"summary": "true when topmost on the UIKit modal stack."
	},
	{
		"title": "IsAnyModalOpen / IsAnyModalOrCursorActive",
		"page": "Modals & Controls · ModalWindowBase",
		"href": "./modals-controls.html#modal-window-base",
		"summary": "Whether any UIKit modal is open; IsAnyModalOrCursorActive() also checks vanilla modals/windows and non-Alt unlocked…"
	},
	{
		"title": "AcquireModalInput",
		"page": "Modals & Controls · ModalWindowBase",
		"href": "./modals-controls.html#modal-window-base",
		"summary": "Unlocks cursor, claims typing input, disables player hotkeys, and pushes onto the modal stack. Call on show."
	},
	{
		"title": "ReleaseModalInput",
		"page": "Modals & Controls · ModalWindowBase",
		"href": "./modals-controls.html#modal-window-base",
		"summary": "Restores cursor lock, releases typing input, and pops from the modal stack. Call on hide."
	},
	{
		"title": "OnEscapePressed",
		"page": "Modals & Controls · ModalWindowBase",
		"href": "./modals-controls.html#modal-window-base",
		"summary": "Called in LateUpdate on Cancel key-up when topmost and CanCloseOnEscape is true."
	},
	{
		"title": "OnSubmitPressed",
		"page": "Modals & Controls · ModalWindowBase",
		"href": "./modals-controls.html#modal-window-base",
		"summary": "Called on Return / KeypadEnter key-up when topmost, no dropdown or higher vanilla modal is open, and no multi-line…"
	},
	{
		"title": "OnSceneUnloaded",
		"page": "Modals & Controls · ModalWindowBase",
		"href": "./modals-controls.html#modal-window-base",
		"summary": "Called if a scene unloads while open (disconnect or main menu). Defaults to OnEscapePressed()."
	},
	{
		"title": "HasModalInput / CloseModal / ShutdownStaticHooks",
		"page": "Modals & Controls · ModalWindowBase",
		"href": "./modals-controls.html#modal-window-base",
		"summary": "Open-state query, overridable close hook for SingletonModalHost<T>, and plugin-unload teardown (closes and destroys…"
	},
	{
		"title": "SingletonModalHost<T>",
		"page": "Modals & Controls",
		"href": "./modals-controls.html#singleton-modal-host",
		"summary": "Lazy DontDestroyOnLoad singleton host with headless gating, open-state checks, and world-clear/shutdown teardown for…"
	},
	{
		"title": "SingletonModalHost",
		"page": "Modals & Controls · SingletonModalHost<T>",
		"href": "./modals-controls.html#singleton-modal-host",
		"summary": "Host using hostObjectName for the lazy DontDestroyOnLoad GameObject."
	},
	{
		"title": "Current / IsOpen",
		"page": "Modals & Controls · SingletonModalHost<T>",
		"href": "./modals-controls.html#singleton-modal-host",
		"summary": "Live modal instance (or null) and whether it holds modal input."
	},
	{
		"title": "GetOrCreate",
		"page": "Modals & Controls · SingletonModalHost<T>",
		"href": "./modals-controls.html#singleton-modal-host",
		"summary": "Returns existing modal or creates one (null when headless)."
	},
	{
		"title": "NotifyDestroyed / Reset",
		"page": "Modals & Controls · SingletonModalHost<T>",
		"href": "./modals-controls.html#singleton-modal-host",
		"summary": "Clears cached reference from OnDestroy(), or closes and destroys the host on world unload/shutdown."
	},
	{
		"title": "OwnedUnityResourceBag",
		"page": "Modals & Controls",
		"href": "./modals-controls.html#owned-unity-resource-bag",
		"summary": "Tracks runtime-owned Unity objects (modal root GameObjects, dynamic Texture2Ds, Sprites) and destroys them in reverse…"
	},
	{
		"title": "OwnedUnityResourceBag / Count",
		"page": "Modals & Controls · OwnedUnityResourceBag",
		"href": "./modals-controls.html#owned-unity-resource-bag",
		"summary": "Resource bag backed by Object.Destroy; Count reports tracked objects."
	},
	{
		"title": "Track<T> / Untrack",
		"page": "Modals & Controls · OwnedUnityResourceBag",
		"href": "./modals-controls.html#owned-unity-resource-bag",
		"summary": "Registers and returns resource (ignoring null and duplicates), or stops tracking without destroying."
	},
	{
		"title": "DestroyAll / Dispose",
		"page": "Modals & Controls · OwnedUnityResourceBag",
		"href": "./modals-controls.html#owned-unity-resource-bag",
		"summary": "Destroys all alive tracked objects in reverse registration order and clears the bag. Safe to call repeatedly or…"
	},
	{
		"title": "ModalBuilder",
		"page": "Modals & Controls",
		"href": "./modals-controls.html#modal-builder",
		"summary": "Centred modal panels over a dimmed scrim on a dedicated ScreenSpaceOverlay canvas (ModalCanvas), with headers…"
	},
	{
		"title": "ModalCanvas",
		"page": "Modals & Controls · ModalBuilder",
		"href": "./modals-controls.html#modal-builder",
		"summary": "Dedicated overlay Canvas shared by UIKit modals, or null before first creation."
	},
	{
		"title": "ResolveCanvasParent",
		"page": "Modals & Controls · ModalBuilder",
		"href": "./modals-controls.html#modal-builder",
		"summary": "Lazily creates and returns the UIKit overlay canvas transform so modals never parent under inactive or WorldSpace…"
	},
	{
		"title": "Create",
		"page": "Modals & Controls · ModalBuilder",
		"href": "./modals-controls.html#modal-builder",
		"summary": "Dimmed backdrop (root, toggle to show/hide) and framed diagonal-gradient panel with VerticalLayoutGroup (content)."
	},
	{
		"title": "CreateHeader",
		"page": "Modals & Controls · ModalBuilder",
		"href": "./modals-controls.html#modal-builder",
		"summary": "Uppercase bold modal title row."
	},
	{
		"title": "CreateRow",
		"page": "Modals & Controls · ModalBuilder",
		"href": "./modals-controls.html#modal-builder",
		"summary": "Fixed-height horizontal row for buttons or inline controls."
	},
	{
		"title": "CreateSectionHeader",
		"page": "Modals & Controls · ModalBuilder",
		"href": "./modals-controls.html#modal-builder",
		"summary": "Muted uppercase section caption."
	},
	{
		"title": "CreateSection",
		"page": "Modals & Controls · ModalBuilder",
		"href": "./modals-controls.html#modal-builder",
		"summary": "Non-expanding vertical container for related controls."
	},
	{
		"title": "CreateFlexPane",
		"page": "Modals & Controls · ModalBuilder",
		"href": "./modals-controls.html#modal-builder",
		"summary": "Flexible vertical pane filling remaining modal height."
	},
	{
		"title": "CreateRecessedBox",
		"page": "Modals & Controls · ModalBuilder",
		"href": "./modals-controls.html#modal-builder",
		"summary": "Recessed dark well using UiAssets.RecessedSurface."
	},
	{
		"title": "CreateOverlayLabel",
		"page": "Modals & Controls · ModalBuilder",
		"href": "./modals-controls.html#modal-builder",
		"summary": "Centred, non-raycasted muted status/empty-state label stretched across its parent."
	},
	{
		"title": "CreateCancelConfirmFooter",
		"page": "Modals & Controls · ModalBuilder",
		"href": "./modals-controls.html#modal-builder",
		"summary": "Standard Cancel / Confirm footer row; returns the Confirm Button."
	},
	{
		"title": "ConfirmModal",
		"page": "Modals & Controls",
		"href": "./modals-controls.html#confirm-modal",
		"summary": "Stackable 1-3 button confirmation dialogue with optional header icon, Escape dismissal, tag inspection, and lifecycle…"
	},
	{
		"title": "Push",
		"page": "Modals & Controls · ConfirmModal",
		"href": "./modals-controls.html#confirm-modal",
		"summary": "Pushes a dialogue onto the stack and shows it immediately."
	},
	{
		"title": "ShowConfirm",
		"page": "Modals & Controls · ConfirmModal",
		"href": "./modals-controls.html#confirm-modal",
		"summary": "Shorthand for pushing a standard two-button confirm/cancel dialogue (ButtonStyle.Primary confirm, ButtonStyle.Default…"
	},
	{
		"title": "PopCurrent",
		"page": "Modals & Controls · ConfirmModal",
		"href": "./modals-controls.html#confirm-modal",
		"summary": "Closes the topmost dialogue, revealing the previous one or closing the modal if empty."
	},
	{
		"title": "CloseAll",
		"page": "Modals & Controls · ConfirmModal",
		"href": "./modals-controls.html#confirm-modal",
		"summary": "Clears all stacked dialogues and invokes each OnClosed hook. Also runs on scene unload."
	},
	{
		"title": "Shutdown",
		"page": "Modals & Controls · ConfirmModal",
		"href": "./modals-controls.html#confirm-modal",
		"summary": "Closes active dialogues and destroys the host on plugin unload (also called by ModalWindowBase.ShutdownStaticHooks())."
	},
	{
		"title": "State properties",
		"page": "Modals & Controls · ConfirmModal",
		"href": "./modals-controls.html#confirm-modal",
		"summary": "Inspects the topmost dialogue's caller Tag and whether a button callback is mid-dispatch."
	},
	{
		"title": "Request fields",
		"page": "Modals & Controls · ConfirmModal",
		"href": "./modals-controls.html#confirm-modal",
		"summary": "Title defaults to \"CONFIRM\" when blank; HeaderIconColor defaults to white when alpha is 0."
	},
	{
		"title": "TextPromptModal",
		"page": "Modals & Controls",
		"href": "./modals-controls.html#text-prompt-modal",
		"summary": "Text entry modal supporting single-line, multi-line, live in-place Markdown with a formatting toolbar, and auto-close…"
	},
	{
		"title": "IsOpen",
		"page": "Modals & Controls · TextPromptModal",
		"href": "./modals-controls.html#text-prompt-modal",
		"summary": "true while open and holding input."
	},
	{
		"title": "Show",
		"page": "Modals & Controls · TextPromptModal",
		"href": "./modals-controls.html#text-prompt-modal",
		"summary": "Opens the prompt. Pass owner to auto-close if the owning structure or screen disappears. No-op when headless."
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
		"summary": "Closes if open and invokes onCancel."
	},
	{
		"title": "CloseIfOwner",
		"page": "Modals & Controls · TextPromptModal",
		"href": "./modals-controls.html#text-prompt-modal",
		"summary": "Closes only if currently bound to owner."
	},
	{
		"title": "Shutdown",
		"page": "Modals & Controls · TextPromptModal",
		"href": "./modals-controls.html#text-prompt-modal",
		"summary": "Closes any open prompt and destroys the singleton host on plugin unload."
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
		"summary": "ButtonStyle: Default (dark slate), Primary (Stationeers orange)."
	},
	{
		"title": "Create",
		"page": "Modals & Controls · ButtonBuilder & ButtonStyle",
		"href": "./modals-controls.html#button-builder",
		"summary": "Raised bevelled button with 2D audio. Pass width <= 0 to stretch across its parent row."
	},
	{
		"title": "CreateTabBar",
		"page": "Modals & Controls · ButtonBuilder & ButtonStyle",
		"href": "./modals-controls.html#button-builder",
		"summary": "Horizontal pill-tab container distributing tabs evenly."
	},
	{
		"title": "CreateTab",
		"page": "Modals & Controls · ButtonBuilder & ButtonStyle",
		"href": "./modals-controls.html#button-builder",
		"summary": "Adds an inactive pill tab button."
	},
	{
		"title": "SetTabActive",
		"page": "Modals & Controls · ButtonBuilder & ButtonStyle",
		"href": "./modals-controls.html#button-builder",
		"summary": "Switches tab colour block between active orange and inactive slate."
	},
	{
		"title": "CreateCheckbox",
		"page": "Modals & Controls · ButtonBuilder & ButtonStyle",
		"href": "./modals-controls.html#button-builder",
		"summary": "Labelled checkbox toggle with vanilla checkmark sprite and toggle audio."
	},
	{
		"title": "CreateColorSwatch",
		"page": "Modals & Controls · ButtonBuilder & ButtonStyle",
		"href": "./modals-controls.html#button-builder",
		"summary": "Colour swatch button with inset fill; returns its highlightable outer border Image."
	},
	{
		"title": "SetLabel",
		"page": "Modals & Controls · ButtonBuilder & ButtonStyle",
		"href": "./modals-controls.html#button-builder",
		"summary": "Updates a button's child TextMeshProUGUI label if present."
	},
	{
		"title": "InputFieldBuilder",
		"page": "Modals & Controls",
		"href": "./modals-controls.html#input-field-builder",
		"summary": "Clones InputWindow.Instance._singleLineInputField or _multiLineInputField for working carets and Ctrl+V. Replaces the…"
	},
	{
		"title": "Create",
		"page": "Modals & Controls · InputFieldBuilder",
		"href": "./modals-controls.html#input-field-builder",
		"summary": "Single-line or multi-line input field. Throws InvalidOperationException if InputWindow.Instance is unavailable."
	},
	{
		"title": "SetPlaceholder",
		"page": "Modals & Controls · InputFieldBuilder",
		"href": "./modals-controls.html#input-field-builder",
		"summary": "Updates the muted placeholder text on an existing input field."
	},
	{
		"title": "AttachSearchIcon",
		"page": "Modals & Controls · InputFieldBuilder",
		"href": "./modals-controls.html#input-field-builder",
		"summary": "Adds a left-edge magnifying-glass icon and pads the text viewport to clear it."
	},
	{
		"title": "DropdownBuilder, SliderBuilder, ScrollAreaBuilder & TileBuilder",
		"page": "Modals & Controls",
		"href": "./modals-controls.html#dropdown-slider-scroll-tile",
		"summary": ""
	},
	{
		"title": "DropdownBuilder.Create",
		"page": "Modals & Controls · DropdownBuilder, SliderBuilder, ScrollAreaBuilder & TileBuilder",
		"href": "./modals-controls.html#dropdown-slider-scroll-tile",
		"summary": "Soft-shadowed dropdown with optional per-option icons, scrollbar, and DropdownItemHover highlighting."
	},
	{
		"title": "DropdownBuilder.SyncCaptionIcon",
		"page": "Modals & Controls · DropdownBuilder, SliderBuilder, ScrollAreaBuilder & TileBuilder",
		"href": "./modals-controls.html#dropdown-slider-scroll-tile",
		"summary": "Syncs caption icon visibility to the selected option. Call after SetValueWithoutNotify."
	},
	{
		"title": "SliderBuilder.Create",
		"page": "Modals & Controls · DropdownBuilder, SliderBuilder, ScrollAreaBuilder & TileBuilder",
		"href": "./modals-controls.html#dropdown-slider-scroll-tile",
		"summary": "Settings-style horizontal slider with recessed track, orange fill, vertical pill handle, audio ticks, and live numeric…"
	},
	{
		"title": "ScrollAreaBuilder.Create",
		"page": "Modals & Controls · DropdownBuilder, SliderBuilder, ScrollAreaBuilder & TileBuilder",
		"href": "./modals-controls.html#dropdown-slider-scroll-tile",
		"summary": "Recessed vertical scroll area (VerticalLayoutGroup or fixed-column GridLayoutGroup), sunken scrollbar, and…"
	},
	{
		"title": "TileBuilder.CreateIcon",
		"page": "Modals & Controls · DropdownBuilder, SliderBuilder, ScrollAreaBuilder & TileBuilder",
		"href": "./modals-controls.html#dropdown-slider-scroll-tile",
		"summary": "Raised tile showing fitted icon, or an uppercase fallback label when icon is null."
	},
	{
		"title": "TileBuilder.CreatePicture",
		"page": "Modals & Controls · DropdownBuilder, SliderBuilder, ScrollAreaBuilder & TileBuilder",
		"href": "./modals-controls.html#dropdown-slider-scroll-tile",
		"summary": "Rounded edge-to-edge picture tile masked via UnityEngine.UI.Mask and centre-cropped to tileAspect."
	},
	{
		"title": "TileBuilder.ApplyCoverUvRect",
		"page": "Modals & Controls · DropdownBuilder, SliderBuilder, ScrollAreaBuilder & TileBuilder",
		"href": "./modals-controls.html#dropdown-slider-scroll-tile",
		"summary": "Sets RawImage.uvRect so texture fills containerAspect without stretching."
	},
	{
		"title": "TileBuilder.SetSelected",
		"page": "Modals & Controls · DropdownBuilder, SliderBuilder, ScrollAreaBuilder & TileBuilder",
		"href": "./modals-controls.html#dropdown-slider-scroll-tile",
		"summary": "Toggles the orange 2 px selection border and updates the icon tile colour block."
	},
	{
		"title": "CornerBannerBuilder",
		"page": "Modals & Controls",
		"href": "./modals-controls.html#corner-banner-builder",
		"summary": "Builds a non-raycasted, restrained bottom-right ScreenSpaceOverlay HUD status banner styled with UiTheme. Headless-safe…"
	},
	{
		"title": "Create",
		"page": "Modals & Controls · CornerBannerBuilder",
		"href": "./modals-controls.html#corner-banner-builder",
		"summary": "Creates a bottom-right corner banner beneath parent, initially hidden (alpha = 0), returning its CanvasGroup and…"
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
		"summary": "In-place Markdown rendering on a TMP_InputField (headings, bullets, bold, italic, dimmed syntax tokens) via…"
	},
	{
		"title": "InputCaretSpacer (internal)",
		"page": "Modals & Controls · UI Components",
		"href": "./modals-controls.html#components",
		"summary": "Attached by InputFieldBuilder.Create. Pads TMP_InputField caret and selection mesh quads after…"
	},
	{
		"title": "ScrollEdgeCues (public)",
		"page": "Modals & Controls · UI Components",
		"href": "./modals-controls.html#components",
		"summary": "Fades top/bottom edge gradients when content overflows the viewport."
	},
	{
		"title": "ScrollGutterAutoLayout (internal)",
		"page": "Modals & Controls · UI Components",
		"href": "./modals-controls.html#components",
		"summary": "Collapses a ScrollRect right scrollbar gutter when content fits, and toggles an optional step-button column."
	},
	{
		"title": "DropdownItemHover (public)",
		"page": "Modals & Controls · UI Components",
		"href": "./modals-controls.html#components",
		"summary": "Pointer-driven hover tinting (IPointerEnterHandler / IPointerExitHandler) on cloned TMP_Dropdown items, where Unity…"
	},
	{
		"title": "Theme, Assets & Audio",
		"page": "Core & Graphics",
		"href": "./core.html#core-theme-assets",
		"summary": ""
	},
	{
		"title": "UiTheme",
		"page": "Core & Graphics",
		"href": "./core.html#ui-theme",
		"summary": "Vanilla Stationeers modal palette and ColorBlock presets. Modal panels and buttons use a top-left to bottom-right…"
	},
	{
		"title": "Rgb / WithAlpha",
		"page": "Core & Graphics · UiTheme",
		"href": "./core.html#ui-theme",
		"summary": "0-255 RGB colour helper, or replaces a colour's alpha channel."
	},
	{
		"title": "AccentOrange / AccentOrangeHover",
		"page": "Core & Graphics · UiTheme",
		"href": "./core.html#ui-theme",
		"summary": "Primary Stationeers orange accent and hover highlight."
	},
	{
		"title": "PanelTopLeft → PanelBottomRight",
		"page": "Core & Graphics · UiTheme",
		"href": "./core.html#ui-theme",
		"summary": "Modal window panel gradient and 1 px outer rim."
	},
	{
		"title": "ButtonTopLeft → ButtonBottomRight",
		"page": "Core & Graphics · UiTheme",
		"href": "./core.html#ui-theme",
		"summary": "Raised buttons, dropdown triggers, and icon tiles. Also includes PrimaryButton* (orange)."
	},
	{
		"title": "RecessedTopLeft → RecessedBottomRight",
		"page": "Core & Graphics · UiTheme",
		"href": "./core.html#ui-theme",
		"summary": "Recessed scroll wells and input fields; DropdownPopupFill is flat (23,23,28)."
	},
	{
		"title": "TextPrimary / TextMuted / MarkdownSyntax",
		"page": "Core & Graphics · UiTheme",
		"href": "./core.html#ui-theme",
		"summary": "Primary text, muted headings/placeholders, and live Markdown punctuation tokens."
	},
	{
		"title": "TextSuccess / TextWarning / TextDanger",
		"page": "Core & Graphics · UiTheme",
		"href": "./core.html#ui-theme",
		"summary": "Semantic modal validation and status text colours (positive, caution, and error states)."
	},
	{
		"title": "ColorBlock presets & builders",
		"page": "Core & Graphics · UiTheme",
		"href": "./core.html#ui-theme",
		"summary": "ColorBlock presets with fadeDuration = 0.04f and no brown-multiplying orange tints on dark sprites."
	},
	{
		"title": "UiAssets & UiAudio",
		"page": "Core & Graphics",
		"href": "./core.html#ui-assets-audio",
		"summary": ""
	},
	{
		"title": "UiAssets.Font / ApplyFont",
		"page": "Core & Graphics · UiAssets & UiAudio",
		"href": "./core.html#ui-assets-audio",
		"summary": "Applies Stationeers' active UI font and default SDF material (avoiding headline dilation distortion on 12-16 px text)."
	},
	{
		"title": "UiAssets sprites",
		"page": "Core & Graphics · UiAssets & UiAudio",
		"href": "./core.html#ui-assets-audio",
		"summary": "Lazy-loaded procedural 9-sliced surfaces and UI icons (headless-safe). Call EnsureLoaded() to pre-warm or Reset() to…"
	},
	{
		"title": "UiAudio.Attach",
		"page": "Core & Graphics · UiAssets & UiAudio",
		"href": "./core.html#ui-assets-audio",
		"summary": "Attaches 2D non-positional hover and click feedback to a modal control. No-op on headless servers."
	},
	{
		"title": "UiAudio playback",
		"page": "Core & Graphics · UiAssets & UiAudio",
		"href": "./core.html#ui-assets-audio",
		"summary": "Triggers vanilla 2D UI sounds (ClickLight, ClickMedium, HoverLight, SFX_UI_Checkbox, SFX_UI_CheckboxOff, SliderClick)."
	},
	{
		"title": "UiPrimitives & UiTextFormatter",
		"page": "Core & Graphics",
		"href": "./core.html#core-primitives",
		"summary": ""
	},
	{
		"title": "UiPrimitives.NoNavigation",
		"page": "Core & Graphics · UiPrimitives & UiTextFormatter",
		"href": "./core.html#core-primitives",
		"summary": "Navigation.Mode.None preset preventing buttons, toggles, and scrollbars from sticking in the Selected state after…"
	},
	{
		"title": "CreateChild / ClearChildren / DestroyChildren / AddFlexSpacer",
		"page": "Core & Graphics · UiPrimitives & UiTextFormatter",
		"href": "./core.html#core-primitives",
		"summary": "Hierarchy creation, child cleanup (DestroyChildren aliases ClearChildren), and flexible horizontal row spacers."
	},
	{
		"title": "StretchFull / AnchorTopStretch",
		"page": "Core & Graphics · UiPrimitives & UiTextFormatter",
		"href": "./core.html#core-primitives",
		"summary": "RectTransform anchor/offset helpers used in both modals and WorldSpace screens."
	},
	{
		"title": "ConfigureSlicedImage / CreateStretchedImage / AddFramedSurface",
		"page": "Core & Graphics · UiPrimitives & UiTextFormatter",
		"href": "./core.html#core-primitives",
		"summary": "9-sliced image setup. AddFramedSurface places the drop shadow at sibling 0 and background at sibling 1 on an Image-less…"
	},
	{
		"title": "SetFixedWidth / SetFixedHeight / SetFlexibleWidth / SetFixedSize",
		"page": "Core & Graphics · UiPrimitives & UiTextFormatter",
		"href": "./core.html#core-primitives",
		"summary": "Configures LayoutElement min/preferred/flexible dimensions. Each helper accepts a LayoutElement, GameObject, or…"
	},
	{
		"title": "SetTextIfChanged",
		"page": "Core & Graphics · UiPrimitives & UiTextFormatter",
		"href": "./core.html#core-primitives",
		"summary": "Assigns text only when it differs from the current label value, avoiding unnecessary TMP mesh rebuilds on polled UI."
	},
	{
		"title": "CreateLabel / CreateCenteredLabel",
		"page": "Core & Graphics · UiPrimitives & UiTextFormatter",
		"href": "./core.html#core-primitives",
		"summary": "Creates TextMeshProUGUI labels configured with UiAssets.ApplyFont."
	},
	{
		"title": "CreateAspectRawImageSlot / ApplyCoverUv",
		"page": "Core & Graphics · UiPrimitives & UiTextFormatter",
		"href": "./core.html#core-primitives",
		"summary": "Creates an AspectRatioFitter-locked RawImage slot (separating slot and image for undistorted scaling animations) and…"
	},
	{
		"title": "Layout & scroll helpers",
		"page": "Core & Graphics · UiPrimitives & UiTextFormatter",
		"href": "./core.html#core-primitives",
		"summary": "Wires buttons with NoNavigation, vertical/horizontal layout groups, and clamped scroll rects using…"
	},
	{
		"title": "UiTextFormatter.FormatMarkdown",
		"page": "Core & Graphics · UiPrimitives & UiTextFormatter",
		"href": "./core.html#core-primitives",
		"summary": "Converts # Heading, ## Subheading, ### Heading, - bullet, **bold**, and *italic* into TMP rich text for read-only…"
	},
	{
		"title": "UiTextFormatter.FormatMarkdownInPlace",
		"page": "Core & Graphics · UiPrimitives & UiTextFormatter",
		"href": "./core.html#core-primitives",
		"summary": "Formats Markdown in-place while preserving a 1-to-1 visible character count so live input carets and selections stay…"
	},
	{
		"title": "UiTextFormatter.EscapeRichText",
		"page": "Core & Graphics · UiPrimitives & UiTextFormatter",
		"href": "./core.html#core-primitives",
		"summary": "Escapes literal < characters using <noparse> so user text renders safely inside rich-text TMP labels while preserving a…"
	},
	{
		"title": "UiTextFormatter.StripNoParseCloseTags / SanitiseNoParseSegment",
		"page": "Core & Graphics · UiPrimitives & UiTextFormatter",
		"href": "./core.html#core-primitives",
		"summary": "Iteratively strips </noparse> tags case-insensitively so untrusted text cannot break out of a <noparse> span, with…"
	},
	{
		"title": "Procedural Sprites, Icons, Pixel Drawing & Capture",
		"page": "Core & Graphics",
		"href": "./core.html#core-graphics",
		"summary": ""
	},
	{
		"title": "ProceduralSprites",
		"page": "Core & Graphics",
		"href": "./core.html#procedural-sprites",
		"summary": ""
	},
	{
		"title": "9-sliced surfaces",
		"page": "Core & Graphics · ProceduralSprites",
		"href": "./core.html#procedural-sprites",
		"summary": "Anti-aliased rounded rectangles with configurable corner radius and border thickness."
	},
	{
		"title": "Shadows & fades",
		"page": "Core & Graphics · ProceduralSprites",
		"href": "./core.html#procedural-sprites",
		"summary": "Match innerRadius to the panel's corner radius for feathered drop shadows."
	},
	{
		"title": "Monochrome icons",
		"page": "Core & Graphics · ProceduralSprites",
		"href": "./core.html#procedural-sprites",
		"summary": "White-on-transparent sprites tintable via Image.color."
	},
	{
		"title": "ProceduralIconCanvas",
		"page": "Core & Graphics",
		"href": "./core.html#procedural-icon-canvas",
		"summary": "Anti-aliased 2D monochrome (white-on-transparent) rasteriser for drawing runtime icons without PNG assets."
	},
	{
		"title": "Dimensions & constructors",
		"page": "Core & Graphics · ProceduralIconCanvas",
		"href": "./core.html#procedural-icon-canvas",
		"summary": "Allocates a canvas (exposing pixel dimensions via Width, Height, and Size), or creates, draws, and converts to a Sprite…"
	},
	{
		"title": "Drawing primitives",
		"page": "Core & Graphics · ProceduralIconCanvas",
		"href": "./core.html#procedural-icon-canvas",
		"summary": "Max-alpha coverage drawing plus ClearCircle / ClearSegment for negative-space cutouts."
	},
	{
		"title": "Export & trimming",
		"page": "Core & Graphics · ProceduralIconCanvas",
		"href": "./core.html#procedural-icon-canvas",
		"summary": "Uploads pixels to a non-readable Texture2D wrapped in a Sprite (caller owns the returned sprite/texture)."
	},
	{
		"title": "PixelDrawing",
		"page": "Core & Graphics",
		"href": "./core.html#pixel-drawing",
		"summary": "CPU-side Color32[] RGBA32 buffer drawing primitives for procedural textures, compositing, and live map rendering."
	},
	{
		"title": "Fill",
		"page": "Core & Graphics · PixelDrawing",
		"href": "./core.html#pixel-drawing",
		"summary": "Fills buffer with color, preserving alpha (e.g. Color.clear)."
	},
	{
		"title": "FillRect",
		"page": "Core & Graphics · PixelDrawing",
		"href": "./core.html#pixel-drawing",
		"summary": "Fills a clamped axis-aligned rectangle."
	},
	{
		"title": "DrawGrid",
		"page": "Core & Graphics · PixelDrawing",
		"href": "./core.html#pixel-drawing",
		"summary": "Draws an evenly spaced 1 px background grid aligned to (originX, originY)."
	},
	{
		"title": "DrawDisc",
		"page": "Core & Graphics · PixelDrawing",
		"href": "./core.html#pixel-drawing",
		"summary": "Draws an anti-aliased filled circle."
	},
	{
		"title": "EraseDisc",
		"page": "Core & Graphics · PixelDrawing",
		"href": "./core.html#pixel-drawing",
		"summary": "Punches an anti-aliased transparent circular hole so the underlying UI surface shows through."
	},
	{
		"title": "DistanceToSegment",
		"page": "Core & Graphics · PixelDrawing",
		"href": "./core.html#pixel-drawing",
		"summary": "Returns the shortest Euclidean distance from point to the line segment between start and end."
	},
	{
		"title": "DrawThickLine",
		"page": "Core & Graphics · PixelDrawing",
		"href": "./core.html#pixel-drawing",
		"summary": "Draws an anti-aliased round-capped line segment."
	},
	{
		"title": "BlendPixel",
		"page": "Core & Graphics · PixelDrawing",
		"href": "./core.html#pixel-drawing",
		"summary": "Porter-Duff source-over alpha blend preserving transparency when the destination pixel is not opaque."
	},
	{
		"title": "RotateSquare90CW",
		"page": "Core & Graphics · PixelDrawing",
		"href": "./core.html#pixel-drawing",
		"summary": "Rotates a square bottom-up RGBA32 buffer 90° clockwise."
	},
	{
		"title": "DrawRectOutline",
		"page": "Core & Graphics · PixelDrawing",
		"href": "./core.html#pixel-drawing",
		"summary": "Draws a hollow rectangle outline of thickness pixels inside the specified bounds."
	},
	{
		"title": "OffscreenUiCapture",
		"page": "Core & Graphics",
		"href": "./core.html#offscreen-ui-capture",
		"summary": "Off-screen Unity camera and RenderTexture helpers for capturing UI prefabs and cropped textures to PNG bytes…"
	},
	{
		"title": "EncodeTextureToPng",
		"page": "Core & Graphics · OffscreenUiCapture",
		"href": "./core.html#offscreen-ui-capture",
		"summary": "Copies a full texture or rectangular region (in top-left pixel coordinates) via a temporary RenderTexture and encodes…"
	},
	{
		"title": "RenderUiPrefabToPng",
		"page": "Core & Graphics · OffscreenUiCapture",
		"href": "./core.html#offscreen-ui-capture",
		"summary": "Instantiates prefab onto an isolated off-screen canvas, rebuilds its layout, renders it via an orthographic camera on…"
	},
	{
		"title": "ScreenBuilder",
		"page": "Screen Layout",
		"href": "./screens-layout.html#screen-builder",
		"summary": "WorldSpace screen roots managed by ScreenViewportScaler, bezel-safe headers, Comms-style steel panels, collapsible…"
	},
	{
		"title": "Mount",
		"page": "Screen Layout · ScreenBuilder",
		"href": "./screens-layout.html#screen-builder",
		"summary": "Creates a screen root, appends it to motherboard.Screens, and mounts immediately if the board is already inserted."
	},
	{
		"title": "Create",
		"page": "Screen Layout · ScreenBuilder",
		"href": "./screens-layout.html#screen-builder",
		"summary": "Standalone full-bleed WorldSpace screen root with a ScreenViewportScaler."
	},
	{
		"title": "SetBackdropColor",
		"page": "Screen Layout · ScreenBuilder",
		"href": "./screens-layout.html#screen-builder",
		"summary": "Updates the rounded surface backdrop colour of a screen root created by Create or Mount at runtime."
	},
	{
		"title": "CreateHeader",
		"page": "Screen Layout · ScreenBuilder",
		"href": "./screens-layout.html#screen-builder",
		"summary": "Bezel-safe uppercase header row. muted: true centres a Console title; false left-aligns a bold Terminal title for…"
	},
	{
		"title": "CreateFramedPanel",
		"page": "Screen Layout · ScreenBuilder",
		"href": "./screens-layout.html#screen-builder",
		"summary": "Comms-style dark panel with 2 px steel border. Pass height <= 0 to fill remaining vertical space."
	},
	{
		"title": "CreateRow / CreateColumn / CreatePage",
		"page": "Screen Layout · ScreenBuilder",
		"href": "./screens-layout.html#screen-builder",
		"summary": "Horizontal rows, vertical columns, and flexible full-viewport pages (toggle SetActive to switch)."
	},
	{
		"title": "CreateDivider / CreateSpacer",
		"page": "Screen Layout · ScreenBuilder",
		"href": "./screens-layout.html#screen-builder",
		"summary": "2 px steel horizontal divider or invisible fixed-height spacer."
	},
	{
		"title": "CreateSectionHeader",
		"page": "Screen Layout · ScreenBuilder",
		"href": "./screens-layout.html#screen-builder",
		"summary": "Muted uppercase section caption or custom-coloured sub-heading."
	},
	{
		"title": "CreateCollapsibleSection",
		"page": "Screen Layout · ScreenBuilder",
		"href": "./screens-layout.html#screen-builder",
		"summary": "Collapsible chevron header returning its vertical body container; rebuilds layoutRoot on toggle."
	},
	{
		"title": "CreateCollapsiblePane",
		"page": "Screen Layout · ScreenBuilder",
		"href": "./screens-layout.html#screen-builder",
		"summary": "Full-width clickable collapsible pane: bordered well card (nested: false) or compact bar with left guide rail (nested…"
	},
	{
		"title": "CreateRoundedSurface",
		"page": "Screen Layout · ScreenBuilder",
		"href": "./screens-layout.html#screen-builder",
		"summary": "Full-face rounded surface whose bezel margin, concentric corner radius, and matte glass overlay auto-calibrate across…"
	},
	{
		"title": "GetCustomThingTitle",
		"page": "Screen Layout · ScreenBuilder",
		"href": "./screens-layout.html#screen-builder",
		"summary": "Returns thing's custom Labeller name in uppercase, or null when blank or matching the prefab default."
	},
	{
		"title": "ScreenLayoutBuilder",
		"page": "Screen Layout",
		"href": "./screens-layout.html#screen-layout",
		"summary": "Composite layout and navigation helpers for Console, Computer, and Tablet screens."
	},
	{
		"title": "CreateMaskedSurface",
		"page": "Screen Layout · ScreenLayoutBuilder",
		"href": "./screens-layout.html#screen-layout",
		"summary": "Rounded, UnityEngine.UI.Mask-clipped screen surface with a VerticalLayoutGroup."
	},
	{
		"title": "CreateVerticalView",
		"page": "Screen Layout · ScreenLayoutBuilder",
		"href": "./screens-layout.html#screen-layout",
		"summary": "Full-stretch vertical view container inside a parent stage."
	},
	{
		"title": "CreateSubPageHeader",
		"page": "Screen Layout · ScreenLayoutBuilder",
		"href": "./screens-layout.html#screen-layout",
		"summary": "Sub-page header row with a < Back button and bold title label (optionally ellipsised)."
	},
	{
		"title": "CreateFramedColorChip",
		"page": "Screen Layout · ScreenLayoutBuilder",
		"href": "./screens-layout.html#screen-layout",
		"summary": "Framed 28×28 clickable colour chip aligned with list row buttons."
	},
	{
		"title": "CreateColoredToggleRow",
		"page": "Screen Layout · ScreenLayoutBuilder",
		"href": "./screens-layout.html#screen-layout",
		"summary": "Composite list row with an ON/OFF toggle, 28×28 colour chip, and selectable label button."
	},
	{
		"title": "AddRichBlock",
		"page": "Screen Layout · ScreenLayoutBuilder",
		"href": "./screens-layout.html#screen-layout",
		"summary": "Word-wrapped rich-text block with normalised paragraph breaks and optional TMP <link=\"Id\"> click handling. Returns null…"
	},
	{
		"title": "AddLinkChips",
		"page": "Screen Layout · ScreenLayoutBuilder",
		"href": "./screens-layout.html#screen-layout",
		"summary": "Wrapping multi-column grid of clickable navigation chips (defaults to 2 columns)."
	},
	{
		"title": "CreateBadgedHeader",
		"page": "Screen Layout · ScreenLayoutBuilder",
		"href": "./screens-layout.html#screen-layout",
		"summary": "Single-row header with ellipsised left title and right status badge."
	},
	{
		"title": "CreateWell / CreateStatStrip",
		"page": "Screen Layout · ScreenLayoutBuilder",
		"href": "./screens-layout.html#screen-layout",
		"summary": "Flexible recessed framed well, or fixed-height horizontal well for ScreenDisplayBuilder.CreateStatTile readouts."
	},
	{
		"title": "CreateFooterLabel",
		"page": "Screen Layout · ScreenLayoutBuilder",
		"href": "./screens-layout.html#screen-layout",
		"summary": "Centred, single-line ellipsised footer or caption label."
	},
	{
		"title": "CreateSplitPane",
		"page": "Screen Layout · ScreenLayoutBuilder",
		"href": "./screens-layout.html#screen-layout",
		"summary": "Flexible two-panel framed split layout (left list + right detail) for wide Console and Computer terminals."
	},
	{
		"title": "CreateWideRow / CreateFlexColumn",
		"page": "Screen Layout · ScreenLayoutBuilder",
		"href": "./screens-layout.html#screen-layout",
		"summary": "Initially inactive flexible horizontal container for wide (2×1) layouts and flexible vertical columns."
	},
	{
		"title": "SetFlexibleLayout / ReparentInOrder",
		"page": "Screen Layout · ScreenLayoutBuilder",
		"href": "./screens-layout.html#screen-layout",
		"summary": "Clears fixed height constraints so a LayoutElement expands on both axes, or reparents children under contiguous sibling…"
	},
	{
		"title": "ScreenDisplayBuilder & ScreenGauge",
		"page": "Screen Layout",
		"href": "./screens-layout.html#screen-display",
		"summary": "Updatable readouts, metric rows, expandable drawers, striped tables, clickable TMP links, status badges, and…"
	},
	{
		"title": "CreateReadout",
		"page": "Screen Layout · ScreenDisplayBuilder & ScreenGauge",
		"href": "./screens-layout.html#screen-display",
		"summary": "Centred large numeric readout (title, value, unit); returns all three handles for zero-allocation updates."
	},
	{
		"title": "CreateMetricRow",
		"page": "Screen Layout · ScreenDisplayBuilder & ScreenGauge",
		"href": "./screens-layout.html#screen-display",
		"summary": "Compact key-value row with muted left label and bold right value."
	},
	{
		"title": "CreateWrappedText",
		"page": "Screen Layout · ScreenDisplayBuilder & ScreenGauge",
		"href": "./screens-layout.html#screen-display",
		"summary": "Word-wrapped label that expands vertically inside a VerticalLayoutGroup."
	},
	{
		"title": "CreateInlineDrawer",
		"page": "Screen Layout · ScreenDisplayBuilder & ScreenGauge",
		"href": "./screens-layout.html#screen-display",
		"summary": "Recessed detail panel for wrapped metadata text."
	},
	{
		"title": "CreateExpandableMetricRow",
		"page": "Screen Layout · ScreenDisplayBuilder & ScreenGauge",
		"href": "./screens-layout.html#screen-display",
		"summary": "Metric row, or tap-to-expand button with toggleable inline drawer when detail is non-empty."
	},
	{
		"title": "CreateTable",
		"page": "Screen Layout · ScreenDisplayBuilder & ScreenGauge",
		"href": "./screens-layout.html#screen-display",
		"summary": "Striped multi-column table with styled header row and equal-width columns."
	},
	{
		"title": "AttachLinkHandler",
		"page": "Screen Layout · ScreenDisplayBuilder & ScreenGauge",
		"href": "./screens-layout.html#screen-display",
		"summary": "Enables 3D pointer clicks on TMP <link=\"Id\"> spans inside a WorldSpace label."
	},
	{
		"title": "CreateStatusBadge / SetStatusBadge",
		"page": "Screen Layout · ScreenDisplayBuilder & ScreenGauge",
		"href": "./screens-layout.html#screen-display",
		"summary": "Flat coloured status badges (e.g. ONLINE, PRESSURISING) with automatic contrast text."
	},
	{
		"title": "CreateGauge",
		"page": "Screen Layout · ScreenDisplayBuilder & ScreenGauge",
		"href": "./screens-layout.html#screen-display",
		"summary": "Horizontal pill bar or vertical column gauge with optional text overlay."
	},
	{
		"title": "ScreenGauge (MonoBehaviour)",
		"page": "Screen Layout · ScreenDisplayBuilder & ScreenGauge",
		"href": "./screens-layout.html#screen-display",
		"summary": "Clamps normalizedValue to 0-1 and updates fill anchor and variant colour in-place."
	},
	{
		"title": "CreateStatTile",
		"page": "Screen Layout · ScreenDisplayBuilder & ScreenGauge",
		"href": "./screens-layout.html#screen-display",
		"summary": "Compact vertical stat tile (muted caption over bold auto-sizing value) for ScreenLayoutBuilder.CreateStatStrip rows."
	},
	{
		"title": "CreateStatCard / CreateLabeledStatCard",
		"page": "Screen Layout · ScreenDisplayBuilder & ScreenGauge",
		"href": "./screens-layout.html#screen-display",
		"summary": "Compact framed stat card for tablet and terminal readouts. CreateLabeledStatCard returns (GameObject Card…"
	},
	{
		"title": "ScreenListBuilder",
		"page": "Screen Layout",
		"href": "./screens-layout.html#screen-lists",
		"summary": "Sunken vertical scroll lists with page-proportional ▲ / ▼ crosshair step buttons, high-contrast selectable rows (with…"
	},
	{
		"title": "Create",
		"page": "Screen Layout · ScreenListBuilder",
		"href": "./screens-layout.html#screen-lists",
		"summary": "Scroll list with flat scrollbar and optional ▲ / ▼ crosshair step buttons. showFrame: false for a frameless reading…"
	},
	{
		"title": "CreateItem (3 overloads)",
		"page": "Screen Layout · ScreenListBuilder",
		"href": "./screens-layout.html#screen-lists",
		"summary": "Selectable high-contrast row. Icon overloads reserve the icon column even when icon is null to keep sibling rows…"
	},
	{
		"title": "SetItemSelected / SetItemIcon / AttachRightTag",
		"page": "Screen Layout · ScreenListBuilder",
		"href": "./screens-layout.html#screen-lists",
		"summary": "Switches row state between dark slate (unselected) and light off-white with dark text (ScreenVariant.Light), updates…"
	},
	{
		"title": "PopulateTwoColumn<T>",
		"page": "Screen Layout · ScreenListBuilder",
		"href": "./screens-layout.html#screen-lists",
		"summary": "Pairs items into two equal-width columns per row, adding a trailing spacer on odd counts so the final cell stays…"
	},
	{
		"title": "CreateMultiColumnGrid<T>",
		"page": "Screen Layout · ScreenListBuilder",
		"href": "./screens-layout.html#screen-lists",
		"summary": "Lays out items in balanced N-column rows, padding incomplete trailing rows with flexible spacers and placing any isWide…"
	},
	{
		"title": "CreateGridCard / CreateGridSpacer",
		"page": "Screen Layout · ScreenListBuilder",
		"href": "./screens-layout.html#screen-lists",
		"summary": "Flexible-width clickable grid card and balancing spacer cell for odd-length rows."
	},
	{
		"title": "HandleScrollDelta",
		"page": "Screen Layout · ScreenListBuilder",
		"href": "./screens-layout.html#screen-lists",
		"summary": "Applies a mouse-wheel scrollDelta to scroll in pixel steps; returns true if the delta was consumed."
	},
	{
		"title": "ScrollToChild",
		"page": "Screen Layout · ScreenListBuilder",
		"href": "./screens-layout.html#screen-lists",
		"summary": "Scrolls vertically so target (including nested children) sits flush with the top of the viewport."
	},
	{
		"title": "ScreenViewportScaler & ScreenGlassOverlay",
		"page": "Screen Layout",
		"href": "./screens-layout.html#scaling-glass",
		"summary": "ScreenViewportScaler adapts layouts across vanilla Computers, Consoles, Laptops, 2×2 / 3×3 Large Consoles, and Modular…"
	},
	{
		"title": "ScreenScaleMode (enum)",
		"page": "Screen Layout · ScreenViewportScaler & ScreenGlassOverlay",
		"href": "./screens-layout.html#scaling-glass",
		"summary": "FitReference normalises the shorter axis to ReferenceSize (magnifying on large consoles); PhysicalDensity scales…"
	},
	{
		"title": "ScreenViewportScaler properties",
		"page": "Screen Layout · ScreenViewportScaler & ScreenGlassOverlay",
		"href": "./screens-layout.html#scaling-glass",
		"summary": "Calibrated so a vanilla 1×1 Console (~0.47 m) maps to ~400×400 while a 3×3 Large Console maps to ~1200×1200 in…"
	},
	{
		"title": "OnViewportResized / RefreshBezelSurfaces / ClassifyAspect",
		"page": "Screen Layout · ScreenViewportScaler & ScreenGlassOverlay",
		"href": "./screens-layout.html#scaling-glass",
		"summary": "Subscribe to adapt responsive layouts for wide/portrait/multi-tile displays, classify viewport aspect buckets, or…"
	},
	{
		"title": "ScreenGlassOverlay (internal MonoBehaviour)",
		"page": "Screen Layout · ScreenViewportScaler & ScreenGlassOverlay",
		"href": "./screens-layout.html#scaling-glass",
		"summary": "Renders a non-raycasted PBR transparent matte LCD mesh (ScreenAssets.MatteLcdMaterial) in front of the screen. Disables…"
	},
	{
		"title": "ScreenTheme, ScreenAssets & ScreenAudio",
		"page": "Screen Layout",
		"href": "./screens-layout.html#screen-theme-assets-audio",
		"summary": ""
	},
	{
		"title": "ScreenStyle (enum)",
		"page": "Screen Layout · ScreenTheme, ScreenAssets & ScreenAudio",
		"href": "./screens-layout.html#screen-theme-assets-audio",
		"summary": "Backdrop presets matching vanilla Comms Terminals and Wall Consoles."
	},
	{
		"title": "ScreenVariant (enum)",
		"page": "Screen Layout · ScreenTheme, ScreenAssets & ScreenAudio",
		"href": "./screens-layout.html#screen-theme-assets-audio",
		"summary": "Semantic colour variants for buttons, action pads, status badges, and gauges."
	},
	{
		"title": "ScreenTheme helpers & palette",
		"page": "Screen Layout · ScreenTheme, ScreenAssets & ScreenAudio",
		"href": "./screens-layout.html#screen-theme-assets-audio",
		"summary": "High-contrast flat palette, monochrome LCD ink/backlight colours, and ColorBlock presets for WorldSpace lighting."
	},
	{
		"title": "PaintPaletteHelper",
		"page": "Screen Layout · ScreenTheme, ScreenAssets & ScreenAudio",
		"href": "./screens-layout.html#screen-theme-assets-audio",
		"summary": "Resolves Stationeers vanilla paint swatches (ColorType 0..11) plus Metallic Paints DLC swatches for colour pickers and…"
	},
	{
		"title": "ScreenAssets",
		"page": "Screen Layout · ScreenTheme, ScreenAssets & ScreenAudio",
		"href": "./screens-layout.html#screen-theme-assets-audio",
		"summary": "Lazy-loaded procedural flat sprites, icons, and shared PBR transparent matte LCD material (headless-safe; call Reset()…"
	},
	{
		"title": "ScreenAudio",
		"page": "Screen Layout · ScreenTheme, ScreenAssets & ScreenAudio",
		"href": "./screens-layout.html#screen-theme-assets-audio",
		"summary": "Plays 3D positional, atmosphere-attenuated vanilla UI clicks and focus ticks from in-world devices. No-op on headless…"
	},
	{
		"title": "ScreenButtonBuilder",
		"page": "Screen Inputs",
		"href": "./screens-inputs.html#screen-buttons",
		"summary": "Crosshair-friendly terminal buttons, Wall Console action pads, ON/OFF toggles, Comms-style tab bars, and square icon…"
	},
	{
		"title": "Create / SetLabel / SetVariant",
		"page": "Screen Inputs · ScreenButtonBuilder",
		"href": "./screens-inputs.html#screen-buttons",
		"summary": "Flat terminal button; updates label or ScreenVariant in-place."
	},
	{
		"title": "CreateActionPad / SetActionPadState",
		"page": "Screen Inputs · ScreenButtonBuilder",
		"href": "./screens-inputs.html#screen-buttons",
		"summary": "Large Wall Console button. Pass subtitle for a two-line card (Label / Value) or height <= 0 to fill the face."
	},
	{
		"title": "CreateToggle / SetToggleState",
		"page": "Screen Inputs · ScreenButtonBuilder",
		"href": "./screens-inputs.html#screen-buttons",
		"summary": "Toggle row with ON / OFF pill badge. SetToggleState updates silently without firing onChanged (safe for network sync)."
	},
	{
		"title": "CreateTabBar / CreateTab / SetTabActive",
		"page": "Screen Inputs · ScreenButtonBuilder",
		"href": "./screens-inputs.html#screen-buttons",
		"summary": "Comms-style tab strip: 2 px steel underline when inactive, solid steel block when active."
	},
	{
		"title": "CreateIconButton / SetIcon",
		"page": "Screen Inputs · ScreenButtonBuilder",
		"href": "./screens-inputs.html#screen-buttons",
		"summary": "Square icon button for settings gears, clear crosses, home buttons, or step-scroll controls."
	},
	{
		"title": "CreateCompactButton / SetSegmentedActive",
		"page": "Screen Inputs · ScreenButtonBuilder",
		"href": "./screens-inputs.html#screen-buttons",
		"summary": "Compact flat toolbar/tab button for tablets and dense screens, plus a segmented active-state toggle."
	},
	{
		"title": "CreateStepperRow",
		"page": "Screen Inputs · ScreenButtonBuilder",
		"href": "./screens-inputs.html#screen-buttons",
		"summary": "Labelled < Value > stepper row for WorldSpace console and fabricator screens; returns the centred value label for live…"
	},
	{
		"title": "CreateCheckbox",
		"page": "Screen Inputs · ScreenButtonBuilder",
		"href": "./screens-inputs.html#screen-buttons",
		"summary": "Compact inline checkbox (sunken square tick-box with UiAssets.Checkmark beside a label) for WorldSpace terminal…"
	},
	{
		"title": "ScreenInputBuilder, ScreenInlineInput & ScreenInlineTextOps",
		"page": "Screen Inputs",
		"href": "./screens-inputs.html#screen-inputs",
		"summary": "WorldSpace dropdowns (pre-wired with MyGraphicsRaycaster), colour swatch strips, and text fields that either open…"
	},
	{
		"title": "PreferInlineInput",
		"page": "Screen Inputs · ScreenInputBuilder, ScreenInlineInput & ScreenInlineTextOps",
		"href": "./screens-inputs.html#screen-inputs",
		"summary": "Process-wide preference (stored in AppDomain.CurrentDomain) selecting inline typing vs TextPromptModal for CreatePrompt…"
	},
	{
		"title": "CreateDropdown / DismissOpenDropdownsUnder",
		"page": "Screen Inputs · ScreenInputBuilder, ScreenInlineInput & ScreenInlineTextOps",
		"href": "./screens-inputs.html#screen-inputs",
		"summary": "WorldSpace TMP_Dropdown pre-attached with MyGraphicsRaycaster for 3D crosshair clicks; DismissOpenDropdownsUnder closes…"
	},
	{
		"title": "CreatePrompt",
		"page": "Screen Inputs · ScreenInputBuilder, ScreenInlineInput & ScreenInlineTextOps",
		"href": "./screens-inputs.html#screen-inputs",
		"summary": "Prompt button supporting single-line, multi-line, and Markdown. height == 0 uses 34 px (single) or 104 px (multi); < 0…"
	},
	{
		"title": "SetPromptValue / GetPromptValue",
		"page": "Screen Inputs · ScreenInputBuilder, ScreenInlineInput & ScreenInlineTextOps",
		"href": "./screens-inputs.html#screen-inputs",
		"summary": "Reads or silently updates stored value without firing onSubmitted."
	},
	{
		"title": "CreateInlineInput",
		"page": "Screen Inputs · ScreenInputBuilder, ScreenInlineInput & ScreenInlineTextOps",
		"href": "./screens-inputs.html#screen-inputs",
		"summary": "Direct 3D text input. unlockCursorWhenFocused: false for stationary Consoles (free-look blurs on look-away), true for…"
	},
	{
		"title": "CreateColorSwatchStrip / SetColorSwatchSelected",
		"page": "Screen Inputs · ScreenInputBuilder, ScreenInlineInput & ScreenInlineTextOps",
		"href": "./screens-inputs.html#screen-inputs",
		"summary": "Horizontal row of clickable colour swatches; returns outer border images for external selection updates."
	},
	{
		"title": "CreateInlineRename",
		"page": "Screen Inputs · ScreenInputBuilder, ScreenInlineInput & ScreenInlineTextOps",
		"href": "./screens-inputs.html#screen-inputs",
		"summary": "Read-only title label paired with a RENAME / SAVE toggle that swaps in place into a ScreenInlineInput."
	},
	{
		"title": "ScreenInlineRename",
		"page": "Screen Inputs",
		"href": "./screens-inputs.html#screen-inline-rename",
		"summary": "Manages a WorldSpace title label (Label) and toggle button (Button) that swap in place into a ScreenInlineInput (Input)…"
	},
	{
		"title": "ScreenInlineInput & ScreenInlineTextOps",
		"page": "Screen Inputs",
		"href": "./screens-inputs.html#screen-inline-input",
		"summary": ""
	},
	{
		"title": "ScreenInlineInput options",
		"page": "Screen Inputs · ScreenInlineInput & ScreenInlineTextOps",
		"href": "./screens-inputs.html#screen-inline-input",
		"summary": "Configures single/multi-line/Markdown mode, custom 1:1 TMP syntax highlighting, cursor locking, Escape commit/revert…"
	},
	{
		"title": "ScreenInlineInput state & callbacks",
		"page": "Screen Inputs · ScreenInlineInput & ScreenInlineTextOps",
		"href": "./screens-inputs.html#screen-inline-input",
		"summary": "Inspects live value, focus, undo/redo availability, vertical scroll offset, and caret line index (for syncing external…"
	},
	{
		"title": "ScreenInlineInput methods",
		"page": "Screen Inputs · ScreenInlineInput & ScreenInlineTextOps",
		"href": "./screens-inputs.html#screen-inline-input",
		"summary": "Programmatic text, font-size, scroll, line-jump, undo/redo, clipboard, comment-toggling, and focus control. Supports…"
	},
	{
		"title": "ScreenInlineTextOps",
		"page": "Screen Inputs · ScreenInlineInput & ScreenInlineTextOps",
		"href": "./screens-inputs.html#screen-inline-input",
		"summary": "Text-navigation and input-sanitisation utilities backing ScreenInlineInput (strips control chars, normalises line…"
	},
	{
		"title": "InlineTextEditorState",
		"page": "Screen Inputs",
		"href": "./screens-inputs.html#inline-text-editor-state",
		"summary": "Pure C# single-line inline text editing state machine (caret position, select-all, key-repeat timing via…"
	},
	{
		"title": "Widgets, Overlays & Vector Graphics",
		"page": "Screen Inputs",
		"href": "./screens-inputs.html#screen-widgets-vectors",
		"summary": ""
	},
	{
		"title": "ScreenArcGauge",
		"page": "Screen Inputs · Widgets, Overlays & Vector Graphics",
		"href": "./screens-inputs.html#screen-widgets-vectors",
		"summary": "220-degree semicircular vector arc gauge with outer scale ticks for WorldSpace console screens."
	},
	{
		"title": "ScreenTabBar",
		"page": "Screen Inputs · Widgets, Overlays & Vector Graphics",
		"href": "./screens-inputs.html#screen-widgets-vectors",
		"summary": "Compact horizontal tab strip highlighting the active tab with ScreenVariant.Light and toggling bound panels…"
	},
	{
		"title": "ScreenMenuBar & ScreenMenuItem",
		"page": "Screen Inputs · Widgets, Overlays & Vector Graphics",
		"href": "./screens-inputs.html#screen-widgets-vectors",
		"summary": "Workstation dropdown menu bar (File, Edit, View, etc.) for 3D WorldSpace terminal screens, with shortcut hints…"
	},
	{
		"title": "ScreenBootOverlay",
		"page": "Screen Inputs · Widgets, Overlays & Vector Graphics",
		"href": "./screens-inputs.html#screen-widgets-vectors",
		"summary": "Plays a staggered monochrome BIOS/POST self-test overlay on cold boot before revealing the live interface."
	},
	{
		"title": "ScreenKioskIdleView",
		"page": "Screen Inputs · Widgets, Overlays & Vector Graphics",
		"href": "./screens-inputs.html#screen-widgets-vectors",
		"summary": "Accent-badged kiosk idle view with animated dual pulse rings, optional timeout bar, and responsive 1×1 / 2×1 / 1×2…"
	},
	{
		"title": "ScreenAspectLayout & ScreenAspectClassifier",
		"page": "Screen Inputs · Widgets, Overlays & Vector Graphics",
		"href": "./screens-inputs.html#screen-widgets-vectors",
		"summary": "Pure, engine-independent aspect-ratio bucketing (1×1, 2×1, 1×2) and symmetric Cover-scaling UV helper."
	},
	{
		"title": "VectorMapCanvas",
		"page": "Screen Inputs · Widgets, Overlays & Vector Graphics",
		"href": "./screens-inputs.html#screen-widgets-vectors",
		"summary": "Lightweight MaskableGraphic vector canvas for 2D orbital and schematic maps that clips cleanly inside a RectMask2D."
	},
	{
		"title": "VectorMeshHelpers",
		"page": "Screen Inputs · Widgets, Overlays & Vector Graphics",
		"href": "./screens-inputs.html#screen-widgets-vectors",
		"summary": "Shared 2D VertexHelper geometry primitives backing custom gauges, vector maps, and reticles."
	},
	{
		"title": "DeviceScreenHost , ScreenSurfacePose & DeviceScreenInputHooks",
		"page": "Screen Hosts",
		"href": "./screens-hosts.html#device-screen-host",
		"summary": "Mounts a flush WorldSpace UIKit screen onto any device or structure's display surface (printer monitor, appliance…"
	},
	{
		"title": "ScreenSurfaceMeshResolver",
		"page": "Screen Hosts",
		"href": "./screens-hosts.html#screen-surface-mesh-resolver",
		"summary": "Resolves flush ScreenSurfacePoses directly from a display submesh's triangle geometry in host-local space, useful for…"
	},
	{
		"title": "TryResolveSubmeshQuads",
		"page": "Screen Hosts · ScreenSurfaceMeshResolver",
		"href": "./screens-hosts.html#screen-surface-mesh-resolver",
		"summary": "Extracts opposing front (+Z) and back (-Z) ScreenSurfacePoses from submeshIndex in host-local space. Returns true when…"
	},
	{
		"title": "CircuitboardScreenHost",
		"page": "Screen Hosts",
		"href": "./screens-hosts.html#circuitboard-screen-host",
		"summary": "Reusable WorldSpace Console Circuitboard base behaviour managing dual live/config ScreenBuilder.Mount viewports…"
	},
	{
		"title": "ManagedCircuitboardHost",
		"page": "Screen Hosts",
		"href": "./screens-hosts.html#managed-circuitboard-host",
		"summary": "Opt-in CircuitboardScreenHost subclass whose Circuitboard lifecycle (Awake, SetMainScreenVisibility, SetMode…"
	},
	{
		"title": "Shutdown",
		"page": "Screen Hosts · ManagedCircuitboardHost",
		"href": "./screens-hosts.html#managed-circuitboard-host",
		"summary": "Unpatches the lazily installed managed-circuitboard Harmony hooks on plugin unload."
	},
	{
		"title": "CreateSaveData",
		"page": "Screen Hosts · ManagedCircuitboardHost",
		"href": "./screens-hosts.html#managed-circuitboard-host",
		"summary": "Returns a custom ThingSaveData subclass instance for SerializeSave, or null to use vanilla save data."
	},
	{
		"title": "WriteSavePayload / ReadSavePayload",
		"page": "Screen Hosts · ManagedCircuitboardHost",
		"href": "./screens-hosts.html#managed-circuitboard-host",
		"summary": "Serialises state during InitialiseSaveData and restores state during DeserializeSave."
	},
	{
		"title": "CanReadLogic / CanWriteLogic",
		"page": "Screen Hosts · ManagedCircuitboardHost",
		"href": "./screens-hosts.html#managed-circuitboard-host",
		"summary": "Declares which LogicType values can be read or written via IC10 on the hosting Console."
	},
	{
		"title": "GetLogicValue / SetLogicValue",
		"page": "Screen Hosts · ManagedCircuitboardHost",
		"href": "./screens-hosts.html#managed-circuitboard-host",
		"summary": "Handles live IC10 logic reads and writes (may run off-thread; never touch Unity objects). SetLogicValue returns true…"
	},
	{
		"title": "SuppressedScreenState",
		"page": "Screen Hosts",
		"href": "./screens-hosts.html#suppressed-screen-state",
		"summary": "Reversibly captures and hides vanilla root Graphic.enabled, child CanvasGroup properties, and descendant 3D…"
	},
	{
		"title": "TabletScreenHost",
		"page": "Screen Hosts",
		"href": "./screens-hosts.html#tablet-screen-host",
		"summary": "Hosts interactive UIKit screens inside handheld Tablet cartridges without breaking serialised vanilla cartridge…"
	},
	{
		"title": "CreateScreen",
		"page": "Screen Hosts · TabletScreenHost",
		"href": "./screens-hosts.html#tablet-screen-host",
		"summary": "Tablet-proportioned WorldSpace UIKit screen with matte LCD glass overlay."
	},
	{
		"title": "CreateCartridgeScreen",
		"page": "Screen Hosts · TabletScreenHost",
		"href": "./screens-hosts.html#tablet-screen-host",
		"summary": "Mounts a UIKit screen directly onto cartridge.RectTransform, configures canvas sharpness, and suppresses vanilla…"
	},
	{
		"title": "SoftHideChildren",
		"page": "Screen Hosts · TabletScreenHost",
		"href": "./screens-hosts.html#tablet-screen-host",
		"summary": "Hides cloned vanilla cartridge child UI via CanvasGroup without destroying GameObjects."
	},
	{
		"title": "ResolveCanvas / ConfigureCanvasSharpness",
		"page": "Screen Hosts · TabletScreenHost",
		"href": "./screens-hosts.html#tablet-screen-host",
		"summary": "Locates a handheld/Tablet WorldSpace Canvas, enables TexCoord1, and raises dynamicPixelsPerUnit for sharp handheld TMP…"
	},
	{
		"title": "SetFreeCursorRaycasterEnabled",
		"page": "Screen Hosts · TabletScreenHost",
		"href": "./screens-hosts.html#tablet-screen-host",
		"summary": "Toggles a plain GraphicRaycaster on any handheld WorldSpace screen (leaving MyGraphicsRaycaster untouched), sets canvas…"
	},
	{
		"title": "SetRaycasterEnabled",
		"page": "Screen Hosts · TabletScreenHost",
		"href": "./screens-hosts.html#tablet-screen-host",
		"summary": "Toggles a GraphicRaycaster on the Tablet canvas for Alt-click pointer interaction, binding worldCamera to the active…"
	},
	{
		"title": "SetCrosshairHidden",
		"page": "Screen Hosts · TabletScreenHost",
		"href": "./screens-hosts.html#tablet-screen-host",
		"summary": "Hides and restores the HUD centre-dot crosshair while zoomed into a Tablet."
	},
	{
		"title": "VisorOverlayHost",
		"page": "Screen Hosts",
		"href": "./screens-hosts.html#visor-overlay-host",
		"summary": "3D first-person WorldSpace overlay mounted inside Stationeers' helmet overlay hierarchy. Manages non-raycasted Canvas…"
	},
	{
		"title": "TryCreate",
		"page": "Screen Hosts · VisorOverlayHost",
		"href": "./screens-hosts.html#visor-overlay-host",
		"summary": "Creates a visor overlay host, or returns null on headless builds or before the helmet overlay is available."
	},
	{
		"title": "Handles & tuning",
		"page": "Screen Hosts · VisorOverlayHost",
		"href": "./screens-hosts.html#visor-overlay-host",
		"summary": "Attach UI children to CanvasRect and tune rotational lag via the inertia properties."
	},
	{
		"title": "Lifecycle methods",
		"page": "Screen Hosts · VisorOverlayHost",
		"href": "./screens-hosts.html#visor-overlay-host",
		"summary": "Call ApplyLayer() after adding UI children so they render on the helmet overlay layer, and call…"
	},
	{
		"title": "MonochromeLcdBuilder & MonochromeLcdBacklight",
		"page": "Screen Hosts",
		"href": "./screens-hosts.html#monochrome-lcd",
		"summary": "Helpers for dark-ink-on-backlit-LCD WorldSpace displays mounted directly onto a device's coloured LCD mesh face…"
	},
	{
		"title": "MonochromeLcdBuilder.DefaultGreenBacklightEmission",
		"page": "Screen Hosts · MonochromeLcdBuilder & MonochromeLcdBacklight",
		"href": "./screens-hosts.html#monochrome-lcd",
		"summary": "Bright green backlight emission matching Stationeers' ColorGreenEmissive so dark ink stays legible in shadow."
	},
	{
		"title": "MonochromeLcdBuilder.CreateHost",
		"page": "Screen Hosts · MonochromeLcdBuilder & MonochromeLcdBacklight",
		"href": "./screens-hosts.html#monochrome-lcd",
		"summary": "Creates a DeviceScreenHost with dark backdrop, glass overlay, and root padding disabled so ink sits flush over the…"
	},
	{
		"title": "MonochromeLcdBuilder widgets",
		"page": "Screen Hosts · MonochromeLcdBuilder & MonochromeLcdBacklight",
		"href": "./screens-hosts.html#monochrome-lcd",
		"summary": "Vertical LCD surface, single-line ink labels, thin dividers, ghost-track progress bars, aspect-preserved icons, and…"
	},
	{
		"title": "MonochromeLcdBacklight.IsGreenScreenMaterial",
		"page": "Screen Hosts · MonochromeLcdBuilder & MonochromeLcdBacklight",
		"href": "./screens-hosts.html#monochrome-lcd",
		"summary": "Heuristic matching standard green LCD face materials (by name or green-dominant albedo)."
	},
	{
		"title": "MonochromeLcdBacklight.TryAttach",
		"page": "Screen Hosts · MonochromeLcdBuilder & MonochromeLcdBacklight",
		"href": "./screens-hosts.html#monochrome-lcd",
		"summary": "Clones the first matching MeshRenderer submesh material under root, applies backlight emission, and binds it through…"
	},
	{
		"title": "MonochromeLcdBacklight.SetLit / Dispose",
		"page": "Screen Hosts · MonochromeLcdBuilder & MonochromeLcdBacklight",
		"href": "./screens-hosts.html#monochrome-lcd",
		"summary": "Toggles backlight emission while rebinding if ThingRenderer resets after painting or load; Dispose() restores the…"
	},
	{
		"title": "HandheldInspectIk",
		"page": "Screen Hosts",
		"href": "./screens-hosts.html#handheld-inspect-ik",
		"summary": "Analytical 2-bone humanoid arm and head-nod IK solver for raising handheld devices (such as Tablets) into view in…"
	},
	{
		"title": "Apply",
		"page": "Screen Hosts · HandheldInspectIk",
		"href": "./screens-hosts.html#handheld-inspect-ik",
		"summary": "Call from a late LateUpdate (e.g. [DefaultExecutionOrder(10000)]) after Animator, Human.LateUpdate, and…"
	},
	{
		"title": "SolveArmToPoint",
		"page": "Screen Hosts · HandheldInspectIk",
		"href": "./screens-hosts.html#handheld-inspect-ik",
		"summary": "Analytically solves a 2-bone arm chain to place the wrist bone at targetWristWorldPos with the elbow bending towards…"
	},
	{
		"title": "Default constants",
		"page": "Screen Hosts · HandheldInspectIk",
		"href": "./screens-hosts.html#handheld-inspect-ik",
		"summary": "Defaults for first-person legibility and third-person posture."
	},
	{
		"title": "FindRenderingCamera / BindWorldCamera",
		"page": "Screen Hosts · HandheldInspectIk",
		"href": "./screens-hosts.html#handheld-inspect-ik",
		"summary": "Finds the highest-depth active screen camera rendering layer (such as first-person ForegroundCamera) and binds…"
	},
	{
		"title": "HandheldInspectState",
		"page": "Screen Hosts",
		"href": "./screens-hosts.html#handheld-inspect-state",
		"summary": "Higher-level handheld inspect-zoom state tracker wrapping HandheldInspectIk and TabletScreenHost.SetCrosshairHidden…"
	},
	{
		"title": "ScreenLodBridge",
		"page": "Screen Hosts",
		"href": "./screens-hosts.html#screen-lod-bridge",
		"summary": "Zero-dependency reflection bridge to InteractiveScreenLod's ScreenLodApi (ProfileConsole = 0, ProfileSmallDevice = 1…"
	}
];
