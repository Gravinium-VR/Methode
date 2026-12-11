using System;
using System.Collections.Generic;
using System.IO;
using Gravinium.Methode.API;
using Gravinium.Methode.Hierarchy.API;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Gravinium.Methode.Core.Hierarchy
{
    internal sealed class HierarchyIconRule
    {
        public Type ComponentType { get; }
        public Texture2D Texture { get; }
        public int Priority { get; }

        private readonly Func<Component, bool> _condition;
        private readonly Texture2D _texture2X;

        public HierarchyIconRule(Type componentType,
            Texture2D texture,
            int priority,
            Func<Component, bool> condition = null,
            Texture2D texture2x = null)
        {
            ComponentType = componentType;
            Texture = texture;
            Priority = priority;
            _condition = condition;
            _texture2X = texture2x;
        }
        
        public bool Matches(Component component)
        {
            return _condition == null || _condition(component);
        }
        
        public Texture2D GetTexture(float pixelsPerPoint)
        {
            return pixelsPerPoint > 1f && _texture2X != null ? _texture2X : Texture;
        }
    }
    
    internal static class HierarchyIconLoader
    {
        internal static IReadOnlyList<HierarchyIconRule> Load()
        {
            var rules = new List<HierarchyIconRule>();

            foreach (var icon in MethodePluginHost.GetContributions<HierarchyIcon>())
            {
                string path = icon.TexturePath.Replace('\\', '/');
                string extension = Path.GetExtension(path);
                string highPath = path.Insert(path.Length - extension.Length, "@2x");
                
                var normal = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                var high = AssetDatabase.LoadAssetAtPath<Texture2D>(highPath);

                if (normal == null && high == null)
                {
                    Debug.LogWarning($"[Methode] No hierarchy icon found at '{path}' or '{highPath}'.");
                    continue;
                }
                
                rules.Add(new HierarchyIconRule(
                    icon.ComponentType,
                    normal != null ? normal : high,
                    icon.Priority,
                    icon.Condition,
                    high));
            }

            return rules;
        }
        
        [MenuItem("Tools/Methode/Debug/Inspect Hierarchy Icons", priority = 100)]
        private static void Inspect()
        {
            var rules = Load();

            foreach (var rule in rules)
            {
                Debug.Log($"[Methode] {rule.ComponentType.FullName} -> " +
                          $"{AssetDatabase.GetAssetPath(rule.Texture)} (priority {rule.Priority})", rule.Texture);
            }

            Debug.Log($"[Methode] Loaded {rules.Count} hierarchy icon rule(s).");
        }
    }
}