# Stationeers UI Kit: Agent Rules

1. Cursor: MouseModeController.Check() forces CursorManager.SetCursor(true) every frame unless an IModal (UnlockCursor=>true) is registered. Subclass ModalWindowBase (AddModal/RemoveModal, KeyManager.SetInputState/RemoveInputState).
2. TMP_InputField:
   - Runtime creation on active GameObject breaks carets/Ctrl+V; InputFieldBuilder.Create clones InputWindow.Instance._singleLineInputField/_multiLineInputField.
   - Disable root Image/TranslucentImage (blurs backdrop); add opaque CleanInputBg at sibling 0; set 4px TMP_Text.margin (clears padded carets).
   - Set parseCtrlCharacters=false (literal \n/\t/\\ otherwise collapse and drift characterInfo).
   - Use stringPosition/selectionStringAnchorPosition/selectionStringFocusPosition (caretPosition/selection*Position clamp to stale textInfo.characterCount-1).
3. Fonts: Never copy InputWindow.Instance.TitleText.fontSharedMaterial onto 12-16px text (headline dilation distorts glyphs). Use font.material + integer sizes (12,14,16,20).
4. ScrollRect: AutoHideAndExpandViewport zeroes viewport.offsetMin/offsetMax every frame. Use ScrollbarVisibility.AutoHide + explicit viewport offsets.
5. Shadows: uGUI children render over parent Image. Leave panel root Image-less; Shadow sibling 0, Background sibling 1. Use ProceduralSprites.CreateSoftShadow (matching innerRadius), not UnityEngine.UI.Shadow.
6. TMP_Dropdown: normalColor.a==0 is culled on cloned items; drive hover via DropdownItemHover (IPointerEnterHandler/IPointerExitHandler) + Toggle.transition=None. Show() adds ~14px vertical padding to Content; size Template accordingly or enable scrollbar (viewport.offsetMax.x=-22, scrollbar 8px at 7px inset).
7. Scrollbar: navigation=UiPrimitives.NoNavigation (avoids sticky Selected). Keep ColorBlock in 0..1; no orange pressedColor on dark slate sprite (multiplies brown).
8. Mask: Stationeers defines Assets.Scripts.Mask; always qualify UnityEngine.UI.Mask.
9. Vanilla palette: TL->BR diagonal gradient (80% H, 20% V). Modal [56,56,66]->[35,35,42] + 1px [90,90,105] rim; Button/Tile [62,62,73]->[34,34,40] + 1px [94,94,110] rim; Well [38,38,45]->[33,33,39] + 3px@16% top/left inner shadow; Popup [23,23,28] flat; Accent #F65D18 (246,93,24).
10. WorldSpace Screens (src/Screens/):
    - Computer.OnChildEnterInventory mounts Motherboard.Screens ([0] live, [1] config) at localScale=1 with zeroed offsets; roots need stretched (0,0)-(1,1) anchors (UiPrimitives.StretchFull) or collapse to 0x0.
    - Legacy Console canvases can lack TexCoord1; ScreenViewportScaler enables AdditionalCanvasShaderChannels.TexCoord1.
    - 3D clicks use MyGraphicsRaycaster (GraphicRaycastCamera); pre-attach to WorldSpace TMP_Dropdown templates (ScreenInputBuilder.CreateDropdown).
    - CursorManager.ManagerUpdate() only pumps UI while aiming at IComputer; use ScreenInputBuilder.CreatePrompt (TextPromptModal), not raw WorldSpace TMP_InputField.
    - Error light: Motherboard.IsOperable checks LinkedDevices.Count>0. Standalone/cloned circuitboards must override IsOperable=>true, IsError=>false, and call HostConsole.CheckStatus() to clear saved Error==1.
11. Modal keys (ModalWindowBase):
    - Cancel (Escape) fires on InputPhase.Up; never close on KeyDown (releasing KeyInputState.Typing early lets KeyUp open pause menu).
    - Bind KeyMap._Cancel via KeyWrapBindings.Bind (avoids Krafs.Publicizer CS0229 on KeyWrap.KeyUp/KeyDown), defer close to LateUpdate(), latch _swallowNextCancelUp/_swallowNextSubmitUp on KeyDown when a dropdown or higher vanilla modal is open.
    - InventoryManager.ManagerUpdate() polls hotkeys (Chatting, ToggleUi, etc.) ignoring KeyInputState.Typing; set InventoryManager.EnablePlayerKeys=false while open.
12. MarkdownLiveInput: TMP_InputField.OnEnable() hooks UpdateLabel() on RegisterDirtyVerticesCallback; hold m_PreventCallback=true while writing textComponent.text. Remap characterInfo[i].index=i in TMP_Text.OnPreRenderText (before ON_TEXT_CHANGED updates caretPositionInternal). Skip formatting while _input.isFocused && !string.IsNullOrEmpty(Input.compositionString) (IME).
13. InputCaretSpacer: TMP_SelectionCaret renders caret+selection from m_Mesh; AssignPositioningIfNeeded() resets RectTransform. Mutate m_Mesh in Canvas.willRenderCanvases (after CanvasUpdateRegistry.PerformUpdate()), diff vs last padded verts to avoid compounding, keep 4px TMP_Text.margin against RectMask2D clipping at col 0/line 0.
14. ScreenGlassOverlay: Unmounted circuitboards have world scale 1.0 vs Canvas 0.001 (400x400 UI=400m). Keep disabled unless under RenderMode.WorldSpace Canvas within 0.05-10m; hide on OnTransformParentChanged if detached. Standard Transparent (_Mode=3, _ALPHAPREMULTIPLY_ON, renderQueue=3050) keeps Fresnel/specular at low albedo alpha.
15. Headless & Teardown: Guard canvas/sprite/material creation with UiPrimitives.IsHeadless. ScreenLodBridge subscribes to AppDomain.AssemblyLoad (ignoring dynamic assemblies) so late-loaded InteractiveScreenLod is never permanently missed. ManagedCircuitboardHost patches lazily on first subclass construction; call ManagedCircuitboardHost.Shutdown() alongside UiAssets.Reset(), ScreenAssets.Reset(), DeviceScreenHost.Reset(), ScreenLodBridge.Reset(), CircuitboardScreenHost.ClearSessionState(), and ModalWindowBase.ShutdownStaticHooks() (which also destroys the shared modal canvas) on teardown as applicable.
