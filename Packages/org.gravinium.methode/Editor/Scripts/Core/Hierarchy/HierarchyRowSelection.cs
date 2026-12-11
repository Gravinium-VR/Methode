using System;
using System.Linq.Expressions;
using UnityEditor;
using UnityEditor.IMGUI.Controls;
using UnityEngine;

namespace Gravinium.Methode.Core.Hierarchy
{
    internal static class HierarchyRowSelection
    {
        private static readonly Func<TreeViewItem, bool> ReadSelection = BuildReader();
        private static readonly TreeViewItem Row = new();

        internal static bool IsSelected(int instanceId)
        {
            if (ReadSelection == null) return Selection.Contains(instanceId);
            Row.id = instanceId;
            return ReadSelection(Row);
        }

        private static Func<TreeViewItem, bool> BuildReader()
        {
            try
            {
                var editor = typeof(EditorWindow).Assembly;
                var guiViewType = editor.GetType("UnityEditor.GUIView", throwOnError: true);
                var hostViewType = editor.GetType("UnityEditor.HostView", throwOnError: true);
                var hierarchyType = editor.GetType("UnityEditor.SceneHierarchyWindow", throwOnError: true);

                var currentView = Expression.Property(null, guiViewType, "current");
                var host = Expression.Convert(currentView, hostViewType);
                var window = Expression.Property(host, "actualView");
                var hierarchyWindow = Expression.Convert(window, hierarchyType);

                var hierarchy = Expression.Property(hierarchyWindow, "sceneHierarchy");
                var tree = Expression.Property(hierarchy, "treeView");
                var item = Expression.Parameter(typeof(TreeViewItem), "item");
                var selected = Expression.Call(
                    tree,
                    "IsItemDragSelectedOrSelected",
                    Type.EmptyTypes,
                    item);

                return Expression.Lambda<Func<TreeViewItem, bool>>(selected, item).Compile();
            }
            catch (Exception e)
            {
                Debug.LogWarning(
                    $"[Methode] Couldn't bind Hierarchy row selection. Using committed selection instead. {e.Message}");
                return null;
            }
        }
    }
}