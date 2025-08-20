using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Simontzky.RadialMenu
{
    public class RadialEditorMenu : EditorWindow
    {
        private Vector2 center;
        private float innerRadius = 40f;
        private float outerRadius = 120f;
        private int selectedSegment = -1;
        private int hoveredSegment = -1;
        private bool isDragging = false;
        private bool holdToOpen = true;
        private bool selectionMade = false;

        private List<RadialMenuItem> menuItems = new List<RadialMenuItem>();
        private RadialMenuSettings settings;

        public void SetHoldToOpen(bool holdToOpen)
        {
            this.holdToOpen = holdToOpen;
        }

        public void InitializeFromSettings()
        {
            settings = RadialMenuSettings.Instance;
            menuItems = settings.GetValidMenuItems();
            innerRadius = settings.innerRadius;
            outerRadius = settings.outerRadius;
        }

        private void OnEnable()
        {
            // Set window properties
            this.wantsMouseMove = true;
            this.wantsMouseEnterLeaveWindow = true;
            rootVisualElement.style.borderBottomLeftRadius = new StyleLength(15f);
            rootVisualElement.style.borderTopLeftRadius = new StyleLength(15f);
            rootVisualElement.style.borderTopRightRadius = new StyleLength(15f);
            rootVisualElement.style.borderBottomRightRadius = new StyleLength(15f);

            EditorApplication.update += OnGlobalUpdate; // Ensure window updates regularly

            // Initialize with settings
            InitializeFromSettings();
        }

        private void OnDisable()
        {
            EditorApplication.update -= OnGlobalUpdate; // Ensure window updates regularly
        }

        private void OnGlobalUpdate()
        {
            // Get event
            Event evt = Event.current;

            if (evt == null || evt.type != EventType.Repaint)
                return;

            // Check if event is mouse button down
            if (evt.type == EventType.MouseDown && evt.button == 0 && settings.useHoldToOpen)
            {
                Close();
            }
        }


        void OnGUI()
        {
            Event evt = Event.current;

            // Calculate center of window
            center = new Vector2(position.width * 0.5f, position.height * 0.5f);

            // Handle mouse input
            HandleMouseInput(evt);

            // Draw the radial menu immediately without waiting for repaint
            DrawRadialMenu();

            // Close on escape
            if (evt.type == EventType.KeyDown && evt.keyCode == KeyCode.Escape)
            {
                Close();
                evt.Use();
                return;
            }

            // Check if the required modifiers from settings are present
            bool hasRequiredModifiers = !(settings.requireAlt && !evt.modifiers.HasFlag(EventModifiers.Alt));

            if (settings.requireCtrl && !evt.modifiers.HasFlag(EventModifiers.Control))
                hasRequiredModifiers = false;

            if (settings.requireShift && !evt.modifiers.HasFlag(EventModifiers.Shift))
                hasRequiredModifiers = false;

            if (!hasRequiredModifiers)
            {
                // check if we are on highlights
                if (hoveredSegment >= 0)
                {
                    // Select the hovered segment
                    selectedSegment = hoveredSegment;
                    selectionMade = true;
                    
                    if(holdToOpen)
                    {
                        // For hold mode, just mark selection and close (will execute in OnDestroy)
                        OpenSelectedWindow();
                        Close();
                    }
                    else
                    {
                        // For toggle mode, execute immediately
                    }
                }
                else
                {
                    if (holdToOpen)
                    {
                        Close();
                    }
                    evt.Use();
                }
            }
            
            // Handle selection on mouse up
            if (evt.type == EventType.MouseUp && evt.button == 0)
            {
                Vector2 mousePos = evt.mousePosition;
                Vector2 direction = mousePos - center;
                float distance = direction.magnitude;

                // Check if clicked within the radial menu bounds
                if (distance >= innerRadius && distance <= outerRadius && hoveredSegment >= 0)
                {
                    // Clicked on a segment - execute selection
                    selectedSegment = hoveredSegment;
                    selectionMade = true;

                    if (!holdToOpen)
                    {
                        // For toggle mode, execute immediately
                        OpenSelectedWindow();
                        Close();
                    }
                    else
                    {
                        // For hold mode, just mark selection and close (will execute in OnDestroy)
                        Close();
                    }

                    evt.Use();
                }
                else if (distance < innerRadius || distance > outerRadius)
                {
                    // Clicked outside - close without selection
                    Close();
                    evt.Use();
                }
            }




            Repaint();
        }

        private void HandleMouseInput(Event evt)
        {
            Vector2 mousePos = evt.mousePosition;
            Vector2 direction = mousePos - center;
            float distance = direction.magnitude;

            // Check if mouse is within the radial menu bounds
            if (distance >= innerRadius && menuItems.Count > 0)
            {
                // Calculate which segment the mouse is over
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

                // Normalize angle to 0-360 range
                if (angle < 0)
                    angle += 360f;

                // Rotate by 90 degrees to make 0 degrees point up
                angle = (angle + 90f) % 360f;

                // Calculate segment
                float segmentAngle = 360f / menuItems.Count;
                hoveredSegment = Mathf.FloorToInt(angle / segmentAngle);

                // Ensure segment is within bounds
                hoveredSegment = Mathf.Clamp(hoveredSegment, 0, menuItems.Count - 1);
            }
            else
            {
                hoveredSegment = -1;
            }

            // Track dragging state
            if (evt.type == EventType.MouseDown && evt.button == 0)
            {
                isDragging = true;
            }
        }

        private void DrawRadialMenu()
        {
            if (menuItems.Count == 0)
            {
                // Show message if no items configured
                GUIStyle style = new GUIStyle(GUI.skin.label);
                style.alignment = TextAnchor.MiddleCenter;
                style.normal.textColor = Color.white;
                style.fontSize = 14;

                // Draw dark background covering the entire window
                Rect fullBg = new Rect(0, 0, position.width, position.height);
                EditorGUI.DrawRect(fullBg, new Color(0.1f, 0.1f, 0.1f, 0.95f));

                GUI.Label(new Rect(0, 0, position.width, position.height),
                    "No menu items configured.\nOpen Radial Menu Settings to add items.", style);
                return;
            }

            // Draw a dark background covering the entire window to hide the grey
            Rect windowBg = new Rect(0, 0, position.width, position.height);
            EditorGUI.DrawRect(windowBg, new Color(0, 0, 0, 0.5f));

            // Draw background circles with transparency
            DrawCircle(center, outerRadius, new Color(0.25f, 0.25f, 0.25f, 0.9f));
            DrawCircle(center, innerRadius, new Color(0.1f, 0.1f, 0.1f, 0.95f));

            // Draw segments
            float segmentAngle = 360f / menuItems.Count;

            for (int i = 0; i < menuItems.Count; i++)
            {
                float startAngle = i * segmentAngle - 90f; // -90 to start from top
                float endAngle = (i + 1) * segmentAngle - 90f;

                Color segmentColor = menuItems[i].segmentColor;

                // Highlight hovered segment
                if (i == hoveredSegment)
                {
                    segmentColor.a = 1.0f;
                    segmentColor = Color.Lerp(segmentColor, Color.white, 0.3f);
                }
                else
                {
                    segmentColor.a = 0.8f;
                }

                // Draw segment
                DrawSegment(center, innerRadius, outerRadius, startAngle, endAngle, segmentColor);

                // Draw segment borders
                DrawSegmentBorder(center, innerRadius, outerRadius, startAngle, endAngle, new Color(0, 0, 0, 0.9f));

                // Draw text label
                DrawSegmentLabel(center, innerRadius, outerRadius, startAngle, endAngle, menuItems[i].displayName);
            }

            // Draw center circle with transparency
            DrawCircle(center, innerRadius * 0.3f, new Color(0.15f, 0.15f, 0.15f, 0.95f));

            // Draw outer borders with transparency
            DrawCircleOutline(center, outerRadius, new Color(0.6f, 0.6f, 0.6f, 0.8f), 2f);
            DrawCircleOutline(center, innerRadius, new Color(0.4f, 0.4f, 0.4f, 0.8f), 2f);
        }

        private void DrawSegment(Vector2 center,
            float innerRadius,
            float outerRadius,
            float startAngle,
            float endAngle,
            Color color)
        {
            Handles.color = color;
            Handles.DrawSolidArc(center, Vector3.forward, GetAngleVector(startAngle), endAngle - startAngle,
                outerRadius);

            // Remove inner part
            Handles.color = new Color(0.1f, 0.1f, 0.1f, 0.9f);
            Handles.DrawSolidArc(center, Vector3.forward, GetAngleVector(startAngle), endAngle - startAngle,
                innerRadius);
        }

        private void DrawSegmentBorder(Vector2 center,
            float innerRadius,
            float outerRadius,
            float startAngle,
            float endAngle,
            Color color)
        {
            Handles.color = color;

            // Draw radial lines
            Vector2 startDir = GetAngleVector(startAngle);
            Vector2 endDir = GetAngleVector(endAngle);

            Handles.DrawLine(center + startDir * innerRadius, center + startDir * outerRadius);
            Handles.DrawLine(center + endDir * innerRadius, center + endDir * outerRadius);
        }

        private void DrawSegmentLabel(Vector2 center,
            float innerRadius,
            float outerRadius,
            float startAngle,
            float endAngle,
            string text)
        {
            float midAngle = (startAngle + endAngle) * 0.5f;
            float labelRadius = (innerRadius + outerRadius) * 0.5f;
            Vector2 labelPos = center + GetAngleVector(midAngle) * labelRadius;

            // Create GUIStyle for centered text
            GUIStyle labelStyle = new GUIStyle(GUI.skin.label);
            labelStyle.alignment = TextAnchor.MiddleCenter;
            labelStyle.normal.textColor = Color.white;
            labelStyle.fontStyle = FontStyle.Bold;

            // Calculate label rect
            Vector2 labelSize = labelStyle.CalcSize(new GUIContent(text));
            Rect labelRect = new Rect(labelPos.x - labelSize.x * 0.5f, labelPos.y - labelSize.y * 0.5f, labelSize.x,
                labelSize.y);

            GUI.Label(labelRect, text, labelStyle);
        }

        private void DrawCircle(Vector2 center, float radius, Color color)
        {
            Handles.color = color;
            Handles.DrawSolidDisc(center, Vector3.forward, radius);
        }

        private void DrawCircleOutline(Vector2 center,
            float radius,
            Color color,
            float thickness = 1f)
        {
            Handles.color = color;
            Handles.DrawWireDisc(center, Vector3.forward, radius);
        }

        private Vector2 GetAngleVector(float angle)
        {
            float rad = angle * Mathf.Deg2Rad;
            return new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
        }

        private void OnDestroy()
        {
            // Execute selection when window is closed (for hold-to-open mode)
            if (holdToOpen && selectedSegment >= 0 && selectionMade)
            {
                // Delay the window opening slightly to avoid conflicts
                EditorApplication.delayCall += () => OpenSelectedWindow();
            }
        }

        private void OpenSelectedWindow()
        {
            if (selectedSegment < 0 || selectedSegment >= menuItems.Count)
                return;

            RadialMenuItem item = menuItems[selectedSegment];
            Type windowType = item.GetWindowType();

            if (windowType == null)
            {
                Debug.LogError($"[RadialMenu] Cannot open window: Invalid type '{item.windowTypePath}'");
                return;
            }

            try
            {
                // Use reflection to call EditorWindow.GetWindow<T>()
                MethodInfo getWindowMethod = typeof(EditorWindow).GetMethod("GetWindow", new Type[] { typeof(Type) });
                if (getWindowMethod != null)
                {
                    EditorWindow window = (EditorWindow)getWindowMethod.Invoke(null, new object[] { windowType });
                    if (window != null)
                    {
                        window.Show();
                        window.Focus();
                        Debug.Log($"[RadialMenu] Opened window: {item.displayName} ({windowType.Name})");
                    }
                }
                else
                {
                    // Fallback method
                    EditorWindow window = (EditorWindow)CreateInstance(windowType);
                    if (window != null)
                    {
                        window.Show();
                        window.Focus();
                        Debug.Log($"[RadialMenu] Opened window: {item.displayName} ({windowType.Name})");
                    }
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"[RadialMenu] Failed to open window '{item.displayName}': {e.Message}");

                // Show user-friendly error
                EditorUtility.DisplayDialog("Window Open Error",
                    $"Failed to open '{item.displayName}' window.\n\nError: {e.Message}\n\nPlease check the window type path in settings.",
                    "OK");
            }
        }
    }
}