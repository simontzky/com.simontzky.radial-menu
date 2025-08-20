using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Simontzky.RadialMenu
{
    /// <summary>
    /// Simplified input monitoring that doesn't create visible windows
    /// Uses EditorApplication.update for global input detection
    /// </summary>
    [InitializeOnLoad]
    public static class RadialMenuInputMonitor
    {
        private static RadialEditorMenu currentMenu = null;
        private static bool isHoldingKey = false;
        private static bool wasKeyPressed = false;
    
        // Configurable settings - will be loaded from RadialMenuSettings
        private static KeyCode triggerKey = KeyCode.Q;
        private static bool requireCtrl = true;
        private static bool requireAlt = false;
        private static bool requireShift = false;
        private static bool useHoldToOpen = true;
    
        static RadialMenuInputMonitor()
        {
            EditorApplication.update += MonitorInput;
            SceneView.duringSceneGui += OnSceneGUI;
        
            // Load settings from persistent storage after domain reload
            LoadSettingsFromPersistentData();
        }
    
        private static void LoadSettingsFromPersistentData()
        {
            try
            {
                // Load settings from RadialMenuSettings if available
                RadialMenuSettings settings = RadialMenuSettings.Instance;
                if (settings != null)
                {
                    triggerKey = settings.triggerKey;
                    requireCtrl = settings.requireCtrl;
                    requireAlt = settings.requireAlt;
                    requireShift = settings.requireShift;
                    useHoldToOpen = settings.useHoldToOpen;
                
                    Debug.Log($"[RadialMenu] Loaded settings: {triggerKey} (Ctrl:{requireCtrl}, Alt:{requireAlt}, Shift:{requireShift}, Hold:{useHoldToOpen})");
                }
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"[RadialMenu] Failed to load settings: {e.Message}");
            }
        }
    
        private static void OnSceneGUI(SceneView sceneView)
        {
            HandleInputEvent(Event.current);
        }
    
        private static void MonitorInput()
        {
            // Check if radial menu window was closed externally
            if (currentMenu != null && (currentMenu == null || currentMenu.GetInstanceID() == 0))
            {
                currentMenu = null;
                isHoldingKey = false;
                wasKeyPressed = false;
            }
        
            // Monitor keyboard state using Unity's legacy input (works in editor)
            bool keyCurrentlyPressed = false;
            bool modifiersPressed = true;
        
            try
            {
                // Check if the trigger key is currently pressed
                keyCurrentlyPressed = Event.current != null && Event.current.type == EventType.KeyDown && Event.current.keyCode == triggerKey;
            
                // Check modifiers from current event if available
                if (Event.current != null)
                {
                    if (requireCtrl && !Event.current.control) modifiersPressed = false;
                    if (requireAlt && !Event.current.alt) modifiersPressed = false;
                    if (requireShift && !Event.current.shift) modifiersPressed = false;
                }
            }
            catch
            {
                // Fallback if Event.current is not available
                return;
            }
        
            // Handle state changes
            if (useHoldToOpen)
            {
                // For hold-to-open: close menu if key is no longer held
                if (isHoldingKey && currentMenu != null && !keyCurrentlyPressed)
                {
                    isHoldingKey = false;
                    CloseRadialMenu();
                }
            }
        }
    
        private static void HandleInputEvent(Event evt)
        {
            if (evt == null) return;
        
            // Check modifier keys
            bool modifiersPressed = true;
            if (requireCtrl && !evt.control) modifiersPressed = false;
            if (requireAlt && !evt.alt) modifiersPressed = false;
            if (requireShift && !evt.shift) modifiersPressed = false;
        
            if (useHoldToOpen)
            {
                // Hold-to-open behavior
                if (evt.type == EventType.KeyDown && evt.keyCode == triggerKey && modifiersPressed && currentMenu == null)
                {
                    isHoldingKey = true;
                    wasKeyPressed = true;
                    ShowRadialMenu();
                    evt.Use();
                }
                else if (evt.type == EventType.KeyUp && evt.keyCode == triggerKey && isHoldingKey)
                {
                    isHoldingKey = false;
                    wasKeyPressed = false;
                    CloseRadialMenu();
                    evt.Use();
                }
            }
            else
            {
                // Toggle behavior
                if (evt.type == EventType.KeyDown && evt.keyCode == triggerKey && modifiersPressed && !wasKeyPressed)
                {
                    wasKeyPressed = true;
                    if (currentMenu == null)
                    {
                        ShowRadialMenu();
                    }
                    else
                    {
                        CloseRadialMenu();
                    }
                    evt.Use();
                }
                else if (evt.type == EventType.KeyUp && evt.keyCode == triggerKey)
                {
                    wasKeyPressed = false;
                }
            }
        
            // Close menu on Escape
            if (evt.type == EventType.KeyDown && evt.keyCode == KeyCode.Escape && currentMenu != null)
            {
                CloseRadialMenu();
                evt.Use();
            }
        }
    
        private static void ShowRadialMenu()
        {
            if (currentMenu != null) return;
        
            currentMenu = ScriptableObject.CreateInstance<RadialEditorMenu>();
        
            // Initialize the menu with settings before showing
            currentMenu.InitializeFromSettings();
            currentMenu.SetHoldToOpen(useHoldToOpen);
        
            // Get settings for window size
            RadialMenuSettings settings = RadialMenuSettings.Instance;
            float windowSize = settings.windowSize;
        
            // Get mouse position in screen coordinates
            Vector2 mousePos = Vector2.zero;
            if (Event.current != null)
            {
                mousePos = GUIUtility.GUIToScreenPoint(Event.current.mousePosition);
            }
            else
            {
                // Fallback to screen center if no event
                mousePos = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
            }
        
            currentMenu.position = new Rect(
                mousePos.x - windowSize * 0.5f,
                mousePos.y - windowSize * 0.5f,
                windowSize,
                windowSize
            );
        
            // Try to make it borderless and transparent
            currentMenu.ShowPopup();
            currentMenu.Focus();
        
            // Force remove window decorations (this is a hack but might work)
            try
            {
                var windowType = typeof(EditorWindow);
                var flagsField = windowType.GetField("m_ShowMode", BindingFlags.NonPublic | BindingFlags.Instance);
                if (flagsField != null)
                {
                    flagsField.SetValue(currentMenu, 4); // ShowMode.PopupMenu
                }
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"[RadialMenu] Could not set borderless mode: {e.Message}");
            }
        }
    
        private static void CloseRadialMenu()
        {
            Debug.Log("[RadialMenu] Closing radial menu");
            if (currentMenu != null)
            {
                currentMenu.Close();
                currentMenu = null;
            }
            isHoldingKey = false;
            wasKeyPressed = false;
        }
    
        // Public methods for configuration - now also save to persistent storage
        public static void SetTriggerKey(KeyCode key) 
        { 
            triggerKey = key;
        }
    
        public static void SetRequireCtrl(bool require) 
        { 
            requireCtrl = require;
        }
    
        public static void SetRequireAlt(bool require) 
        { 
            requireAlt = require;
        }
    
        public static void SetRequireShift(bool require) 
        { 
            requireShift = require;
        }
    
        public static void SetUseHoldToOpen(bool holdToOpen) 
        { 
            useHoldToOpen = holdToOpen;
        }
    
        public static void SaveSettingsToPersistentData()
        {
            try
            {
                // Save to RadialMenuSettings
                RadialMenuSettings settings = RadialMenuSettings.Instance;
                if (settings != null)
                {
                    settings.triggerKey = triggerKey;
                    settings.requireCtrl = requireCtrl;
                    settings.requireAlt = requireAlt;
                    settings.requireShift = requireShift;
                    settings.useHoldToOpen = useHoldToOpen;
                
                    settings.SaveSettings();
                    Debug.Log($"[RadialMenu] Saved settings: {triggerKey} (Ctrl:{requireCtrl}, Alt:{requireAlt}, Shift:{requireShift}, Hold:{useHoldToOpen})");
                }
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"[RadialMenu] Failed to save settings: {e.Message}");
            }
        }
    
        [MenuItem("Tools/Radial Menu/Trigger")]
        public static void ShowMenuManually()
        {
            ShowRadialMenu();
        }
    }
}