using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Simontzky.RadialMenu
{
    /// <summary>
    /// ScriptableObject to store radial menu settings
    /// </summary>
    [CreateAssetMenu(fileName = "RadialMenuSettings", menuName = "Tools/Radial Menu Settings")]
    public class RadialMenuSettings : ScriptableObject
    {
        [Header("Hotkey Settings")]
        public KeyCode triggerKey = KeyCode.Q;
        public bool requireCtrl = true;
        public bool requireAlt = false;
        public bool requireShift = false;
        public bool useHoldToOpen = true;
    
        [Header("Visual Settings")]
        public float innerRadius = 40f;
        public float outerRadius = 120f;
        public float windowSize = 300f;
    
        [Header("Menu Items")]
        public List<RadialMenuItem> menuItems = new List<RadialMenuItem>();
    
        private static RadialMenuSettings instance;
    
        public static RadialMenuSettings Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = LoadOrCreateSettings();
                }
                return instance;
            }
        }
    
        private static RadialMenuSettings LoadOrCreateSettings()
        {
            // Try to find existing settings with more robust search
            string[] guids = AssetDatabase.FindAssets("t:RadialMenuSettings");
            if (guids.Length > 0)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[0]);
                RadialMenuSettings existingSettings = AssetDatabase.LoadAssetAtPath<RadialMenuSettings>(path);
                if (existingSettings != null)
                {
                    Debug.Log($"[RadialMenu] Loaded existing settings from: {path}");
                    return existingSettings;
                }
            }
        
            // Also try to find by direct path
            string directPath = "Assets/RadialMenuSettings.asset";
            if (AssetDatabase.LoadAssetAtPath<RadialMenuSettings>(directPath) != null)
            {
                Debug.Log($"[RadialMenu] Found settings at direct path: {directPath}");
                return AssetDatabase.LoadAssetAtPath<RadialMenuSettings>(directPath);
            }
        
            // Create new settings if none found
            RadialMenuSettings settings = CreateInstance<RadialMenuSettings>();
            settings.InitializeDefaults();
        
            // Ensure Assets directory exists
            if (!AssetDatabase.IsValidFolder("Assets"))
            {
                Debug.LogError("[RadialMenu] Assets folder not found!");
                return settings;
            }
        
            // Save to Assets folder
            string settingsPath = "Assets/RadialMenuSettings.asset";
            try
            {
                AssetDatabase.CreateAsset(settings, settingsPath);
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
            
                Debug.Log($"[RadialMenu] Created new settings at: {settingsPath}");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[RadialMenu] Failed to create settings asset: {e.Message}");
            }
        
            return settings;
        }
    
        public void InitializeDefaults()
        {
            menuItems = new List<RadialMenuItem>
            {
                new RadialMenuItem { displayName = "Console", windowTypePath = "UnityEditor.ConsoleWindow", segmentColor = new Color(0.8f, 0.3f, 0.3f, 0.8f) },
                new RadialMenuItem { displayName = "Inspector", windowTypePath = "UnityEditor.InspectorWindow", segmentColor = new Color(0.3f, 0.8f, 0.3f, 0.8f) },
                new RadialMenuItem { displayName = "Hierarchy", windowTypePath = "UnityEditor.SceneHierarchyWindow", segmentColor = new Color(0.3f, 0.3f, 0.8f, 0.8f) },
                new RadialMenuItem { displayName = "Project", windowTypePath = "UnityEditor.ProjectBrowser", segmentColor = new Color(0.8f, 0.8f, 0.3f, 0.8f) },
                new RadialMenuItem { displayName = "Scene", windowTypePath = "UnityEditor.SceneView", segmentColor = new Color(0.8f, 0.3f, 0.8f, 0.8f) },
                new RadialMenuItem { displayName = "Game", windowTypePath = "UnityEditor.GameView", segmentColor = new Color(0.3f, 0.8f, 0.8f, 0.8f) }
            };
        }
    
        public List<RadialMenuItem> GetValidMenuItems()
        {
            List<RadialMenuItem> validItems = new List<RadialMenuItem>();
            foreach (var item in menuItems)
            {
                if (item.IsValid())
                {
                    validItems.Add(item);
                }
            }
            return validItems;
        }
    
        public void SaveSettings()
        {
            try
            {
                EditorUtility.SetDirty(this);
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
                Debug.Log("[RadialMenu] Settings saved successfully");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[RadialMenu] Failed to save settings: {e.Message}");
            }
        }
    
        // Menu item to open settings
        [MenuItem("Tools/Radial Menu/Open Settings")]
        public static void OpenSettings()
        {
            Selection.activeObject = Instance;
            EditorGUIUtility.PingObject(Instance);
        }
    }
}