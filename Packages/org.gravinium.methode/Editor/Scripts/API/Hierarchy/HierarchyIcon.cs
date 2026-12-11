using System;
using Gravinium.Methode.API;
using UnityEngine;

namespace Gravinium.Methode.Hierarchy.API
{
    public sealed class HierarchyIcon : IMethodeContribution
    {
        public Type ComponentType { get; }
        public string TexturePath { get; }
        public int Priority { get; }
        
        internal Func<Component, bool> Condition { get; }

        public HierarchyIcon(Type componentType, string texturePath, int priority = 0, Func<Component, bool> when = null)
        {
            if (componentType == null || !typeof(Component).IsAssignableFrom(componentType))
                throw new ArgumentException("Expected a Unity component type.", nameof(componentType));

            if (string.IsNullOrWhiteSpace(texturePath))
                throw new ArgumentException("Expected a texture asset path.", nameof(texturePath));
            
            ComponentType = componentType;
            TexturePath = texturePath;
            Priority = priority;
            Condition = when;
        }

        public static HierarchyIcon For<T>(string texturePath, int priority = 0, Func<T, bool> when = null)
            where T : Component
        {
            Func<Component, bool> condition = null;

            if (when != null) condition = component => when((T)component);

            return new HierarchyIcon(typeof(T), texturePath, priority, condition);
        }
    }
    
    public static class HierarchyRegistrationExtensions
    {
        public static void AddHierarchyIconIfAvailable(
            this MethodeRegistration registration,
            Type componentType,
            string texturePath,
            int priority = 0,
            Func<Component, bool> when = null)
        {
            if (componentType == null) return;

            registration.Add(new HierarchyIcon(componentType, texturePath, priority, when));
        }
    }
}