using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Gravinium.Methode.Core.Hierarchy
{
    [InitializeOnLoad]
    internal static class HierarchyIconRenderer
    {
        private const float IconSize = 16f;

        private static HierarchyIconRule[] _rules = Array.Empty<HierarchyIconRule>();
        private static readonly List<Component> Components = new();
        private static readonly Dictionary<Type, HierarchyIconRule[]> RulesByType = new();

        static HierarchyIconRenderer()
        {
            MethodePluginHost.Reloaded += ReloadRules;
            EditorApplication.hierarchyWindowItemOnGUI += DrawRow;
        }

        private static void ReloadRules()
        {
            _rules = HierarchyIconLoader.Load().OrderByDescending(rule => rule.Priority).ToArray();
            RulesByType.Clear();
            EditorApplication.RepaintHierarchyWindow();
        }

        private static void DrawRow(int instanceId, Rect row)
        {
            if (Event.current.type != EventType.Repaint) return;
            if (EditorUtility.InstanceIDToObject(instanceId) is not GameObject gameObject) return;

            gameObject.GetComponents(Components);

            HierarchyIconRule best = null;
            foreach (var component in Components)
            {
                if (component == null) continue;

                var rule = FindRule(component);
                if (rule != null && (best == null || rule.Priority > best.Priority))
                    best = rule;
            }
            
            var icon = best?.GetTexture(EditorGUIUtility.pixelsPerPoint);

            if (icon == null)
                icon = FindInspectorIcon();

            if (icon == null)
                return;
            
            var iconRect = new Rect(
                row.xMin,
                row.y + (row.height - IconSize) * 0.5f,
                IconSize,
                IconSize);

            Color32 background = EditorGUIUtility.isProSkin
                ? new Color32(56, 56, 56, 255)
                : new Color32(200, 200, 200, 255);
            
            var mouse = Event.current.mousePosition;
            var hoveredWindow = EditorWindow.mouseOverWindow;

            bool hoveringThisRow =
                hoveredWindow != null &&
                hoveredWindow.GetType().Name == "SceneHierarchyWindow" &&
                mouse.x >= 0f && mouse.x < EditorGUIUtility.currentViewWidth &&
                mouse.y >= row.yMin && mouse.y < row.yMax;

            if (EditorGUIUtility.isProSkin && hoveringThisRow && GUIUtility.hotControl == 0)
                background = new Color32(68, 68, 68, 255);

            EditorGUI.DrawRect(iconRect, background);
            
            if (HierarchyRowSelection.IsSelected(instanceId))
            {
                var selectionStyle = GUI.skin.FindStyle("TV Selection");
                var focusedWindow = EditorWindow.focusedWindow;
                bool hierarchyFocused =
                    focusedWindow != null && focusedWindow.GetType().Name == "SceneHierarchyWindow";

                selectionStyle?.Draw(
                    iconRect,
                    GUIContent.none,
                    false, 
                    false, 
                    true, 
                    hierarchyFocused);
            }
            
            var tint = gameObject.activeInHierarchy ? Color.white : new Color(1f, 1f, 1f, 0.5f);
            GUI.DrawTexture(
                iconRect,
                icon,
                ScaleMode.ScaleToFit,
                true,
                0f,
                tint,
                0f,
                0f);
        }
        
        private static Texture2D FindInspectorIcon()
        {
            foreach (var component in Components)
            {
                if (component == null || component is Transform)
                    continue;

                var icon = AssetPreview.GetMiniThumbnail(component);
                if (icon != null)
                    return icon;
            }

            return null;
        }
        
        private static HierarchyIconRule FindRule(Component component)
        {
            var type = component.GetType();

            if (!RulesByType.TryGetValue(type, out var candidates))
            {
                candidates = _rules
                    .Where(rule => rule.ComponentType.IsAssignableFrom(type))
                    .ToArray();

                RulesByType.Add(type, candidates);
            }

            return candidates.FirstOrDefault(rule => rule.Matches(component));
        }
    }
}