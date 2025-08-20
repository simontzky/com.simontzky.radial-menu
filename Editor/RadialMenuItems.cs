using System;
using UnityEditor;
using UnityEngine;

namespace Simontzky.RadialMenu
{
    /// <summary>
    /// Settings for individual radial menu items
    /// </summary>
    [System.Serializable]
    public class RadialMenuItem
    {
        public string displayName = "New Item";
        public string windowTypePath = ""; // e.g., "UnityEditor.ConsoleWindow" or "UnityEditor.SceneHierarchyWindow"
        public Color segmentColor = Color.blue;
        public bool enabled = true;
    
        [System.NonSerialized]
        private Type cachedType = null;
    
        public Type GetWindowType()
        {
            if (cachedType == null && !string.IsNullOrEmpty(windowTypePath))
            {
                // Try to find the type by name
                cachedType = Type.GetType(windowTypePath);
            
                // If not found, search through all assemblies
                if (cachedType == null)
                {
                    foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
                    {
                        cachedType = assembly.GetType(windowTypePath);
                        if (cachedType != null) break;
                    }
                }
            }
            return cachedType;
        }
    
        public void ClearCachedType()
        {
            cachedType = null;
        }
    
        public bool IsValid()
        {
            return enabled && !string.IsNullOrEmpty(displayName) && GetWindowType() != null;
        }
    }

    /// <summary>
    /// Custom editor for RadialMenuSettings
    /// </summary>
    [CustomEditor(typeof(RadialMenuSettings))]
    public class RadialMenuSettingsEditor : UnityEditor.Editor
    {
        private string[] commonWindowTypes = new string[]
        {
            "UnityEditor.ConsoleWindow",
            "UnityEditor.InspectorWindow", 
            "UnityEditor.SceneHierarchyWindow",
            "UnityEditor.ProjectBrowser",
            "UnityEditor.SceneView",
            "UnityEditor.GameView",
            "UnityEditor.AnimationWindow",
            "UnityEditor.ProfilerWindow",
            "UnityEditor.LightingWindow",
            "UnityEditor.PackageManagerWindow",
            "UnityEngine.TestTools.TestRunner.TestRunnerWindow",
            "UnityEditor.BuildPlayerWindow",
            "UnityEditor.Experimental.GraphView.GraphViewEditorWindow",
            "Unity.Timeline.Editor.TimelineWindow"
        };
    
        private bool isDirty = false;
    
        public override void OnInspectorGUI()
        {
            RadialMenuSettings settings = (RadialMenuSettings)target;
        
            // Track if we made changes this frame
            EditorGUI.BeginChangeCheck();
        
            EditorGUILayout.LabelField("Radial Menu Settings", EditorStyles.boldLabel);
            EditorGUILayout.Space();
        
            // Hotkey Settings
            EditorGUILayout.LabelField("Hotkey Settings", EditorStyles.boldLabel);
            settings.triggerKey = (KeyCode)EditorGUILayout.EnumPopup("Trigger Key", settings.triggerKey);
            settings.requireCtrl = EditorGUILayout.Toggle("Require Ctrl", settings.requireCtrl);
            settings.requireAlt = EditorGUILayout.Toggle("Require Alt", settings.requireAlt);
            settings.requireShift = EditorGUILayout.Toggle("Require Shift", settings.requireShift);
            settings.useHoldToOpen = EditorGUILayout.Toggle("Hold to Open", settings.useHoldToOpen);
        
            // Display current hotkey
            string hotkey = "";
            if (settings.requireCtrl) hotkey += "Ctrl + ";
            if (settings.requireAlt) hotkey += "Alt + ";
            if (settings.requireShift) hotkey += "Shift + ";
            hotkey += settings.triggerKey.ToString();
        
            EditorGUILayout.HelpBox($"Current Hotkey: {hotkey}", MessageType.Info);
            EditorGUILayout.Space();
        
            // Visual Settings
            EditorGUILayout.LabelField("Visual Settings", EditorStyles.boldLabel);
            settings.innerRadius = EditorGUILayout.FloatField("Inner Radius", settings.innerRadius);
            settings.outerRadius = EditorGUILayout.FloatField("Outer Radius", settings.outerRadius);
            settings.windowSize = EditorGUILayout.FloatField("Window Size", settings.windowSize);
            EditorGUILayout.Space();
        
            // Menu Items
            EditorGUILayout.LabelField("Menu Items", EditorStyles.boldLabel);
        
            if (GUILayout.Button("Add New Item"))
            {
                settings.menuItems.Add(new RadialMenuItem());
                isDirty = true;
            }
        
            EditorGUILayout.Space();
        
            // Display menu items
            for (int i = 0; i < settings.menuItems.Count; i++)
            {
                DrawMenuItem(settings, i);
            }
        
            EditorGUILayout.Space();
        
            // Buttons
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Apply Settings"))
            {
                ApplySettings(settings);
                SaveSettings(settings);
            }
            if (GUILayout.Button("Test Menu"))
            {
                RadialMenuInputMonitor.ShowMenuManually();
            }
            if (GUILayout.Button("Reset to Defaults"))
            {
                if (EditorUtility.DisplayDialog("Reset Settings", "Are you sure you want to reset to default settings?", "Yes", "No"))
                {
                    settings.InitializeDefaults();
                    SaveSettings(settings);
                }
            }
            EditorGUILayout.EndHorizontal();
        
            // Only mark dirty if changes were made this frame
            if (EditorGUI.EndChangeCheck())
            {
                isDirty = true;
            }
        
            // Save periodically or when focus is lost, but not on every keystroke
            if (isDirty && (Event.current.type == EventType.MouseDown || 
                            Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Return ||
                            Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Tab))
            {
                SaveSettings(settings);
            }
        }
    
        private void SaveSettings(RadialMenuSettings settings)
        {
            EditorUtility.SetDirty(settings);
            isDirty = false;
        }
    
        private void OnDisable()
        {
            // Save when the inspector is closed if there are unsaved changes
            if (isDirty && target != null)
            {
                RadialMenuSettings settings = (RadialMenuSettings)target;
                SaveSettings(settings);
            }
        }
    
        private void DrawMenuItem(RadialMenuSettings settings, int index)
        {
            RadialMenuItem item = settings.menuItems[index];
        
            EditorGUILayout.BeginVertical("box");
            EditorGUILayout.BeginHorizontal();
        
            item.enabled = EditorGUILayout.Toggle(item.enabled, GUILayout.Width(20));
            EditorGUILayout.LabelField($"Item {index + 1}", EditorStyles.boldLabel, GUILayout.Width(60));
        
            if (GUILayout.Button("▲", GUILayout.Width(25)) && index > 0)
            {
                // Move up
                var temp = settings.menuItems[index];
                settings.menuItems[index] = settings.menuItems[index - 1];
                settings.menuItems[index - 1] = temp;
                isDirty = true;
            }
        
            if (GUILayout.Button("▼", GUILayout.Width(25)) && index < settings.menuItems.Count - 1)
            {
                // Move down
                var temp = settings.menuItems[index];
                settings.menuItems[index] = settings.menuItems[index + 1];
                settings.menuItems[index + 1] = temp;
                isDirty = true;
            }
        
            if (GUILayout.Button("✕", GUILayout.Width(25)))
            {
                settings.menuItems.RemoveAt(index);
                isDirty = true;
                return;
            }
        
            EditorGUILayout.EndHorizontal();
        
            // Track if these fields changed to clear cache
            string oldWindowTypePath = item.windowTypePath;
        
            item.displayName = EditorGUILayout.TextField("Display Name", item.displayName);
        
            // Window type selection
            EditorGUILayout.BeginHorizontal();
            item.windowTypePath = EditorGUILayout.TextField("Window Type Path", item.windowTypePath);
        
            if (GUILayout.Button("...", GUILayout.Width(30)))
            {
                ShowWindowTypeSelector(item);
            }
            EditorGUILayout.EndHorizontal();
        
            // Clear cache if window type path changed
            if (oldWindowTypePath != item.windowTypePath)
            {
                item.ClearCachedType();
            }
        
            item.segmentColor = EditorGUILayout.ColorField("Segment Color", item.segmentColor);
        
            // Only validate when not actively editing (to avoid lag during typing)
            if (!EditorGUIUtility.editingTextField && !string.IsNullOrEmpty(item.windowTypePath))
            {
                // Add a small button to manually validate
                if (GUILayout.Button("Validate Type", GUILayout.Height(20)))
                {
                    item.ClearCachedType(); // Force refresh
                    Type windowType = item.GetWindowType();
                    if (windowType == null)
                    {
                        EditorUtility.DisplayDialog("Validation", $"Invalid window type path: {item.windowTypePath}", "OK");
                    }
                    else
                    {
                        EditorUtility.DisplayDialog("Validation", $"✓ Valid: {windowType.Name}", "OK");
                    }
                }
            }
        
            EditorGUILayout.EndVertical();
            EditorGUILayout.Space();
        }
    
        private void ShowWindowTypeSelector(RadialMenuItem item)
        {
            GenericMenu menu = new GenericMenu();
        
            foreach (string windowType in commonWindowTypes)
            {
                string displayName = windowType.Substring(windowType.LastIndexOf('.') + 1);
                menu.AddItem(new GUIContent(displayName), false, () => {
                    item.windowTypePath = windowType;
                });
            }
        
            menu.AddSeparator("");
            menu.AddItem(new GUIContent("Custom..."), false, () => {
                // Keep current value for custom input
            });
        
            menu.ShowAsContext();
        }
    
        private void ApplySettings(RadialMenuSettings settings)
        {
            Debug.Log($"[RadialMenu] Applying settings... {settings.requireShift}");
            RadialMenuInputMonitor.SetTriggerKey(settings.triggerKey);
            RadialMenuInputMonitor.SetRequireCtrl(settings.requireCtrl);
            RadialMenuInputMonitor.SetRequireAlt(settings.requireAlt);
            RadialMenuInputMonitor.SetRequireShift(settings.requireShift);
            RadialMenuInputMonitor.SetUseHoldToOpen(settings.useHoldToOpen);
            RadialMenuInputMonitor.SaveSettingsToPersistentData();
            
            // Update Unity's shortcut manager to match the radial menu settings
            try
            {
                var shortcutManager = UnityEditor.ShortcutManagement.ShortcutManager.instance;
                var shortcutId = "Main Menu/Tools/Radial Menu/Trigger";
                
                // Build the key combination
                var keyCombination = new UnityEditor.ShortcutManagement.KeyCombination(
                    settings.triggerKey,
                    (settings.requireCtrl ? UnityEditor.ShortcutManagement.ShortcutModifiers.Control : 0) |
                    (settings.requireAlt ? UnityEditor.ShortcutManagement.ShortcutModifiers.Alt : 0) |
                    (settings.requireShift ? UnityEditor.ShortcutManagement.ShortcutModifiers.Shift : 0)
                );
                
                // Rebind the shortcut
                shortcutManager.RebindShortcut(shortcutId, new UnityEditor.ShortcutManagement.ShortcutBinding(keyCombination));
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"[RadialMenu] Failed to update Unity shortcut: {e.Message}");
            }
        
            EditorUtility.DisplayDialog("Settings Applied", "Radial menu settings have been updated!", "OK");
        }
    }
}

