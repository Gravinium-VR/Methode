using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace Gravinium.Methode.API
{
    public interface IMethodePlugin
    {
        string Id { get; }
        string DisplayName { get; }
        string Authors { get; }
        string Description { get; }

        bool IsAvailable(MethodeEnvironment environment);
        void Register(MethodeRegistration registration);
    }

    public sealed class MethodeEnvironment
    {
        private readonly Dictionary<string, Type> _componentTypes = new();
        private readonly Assembly[] _assemblies = AppDomain.CurrentDomain.GetAssemblies();
        
        internal MethodeEnvironment() {}

        public Type FindComponent(string fullName)
        {
            if (_componentTypes.TryGetValue(fullName, out var cached)) return cached;

            Type result = null;
            foreach (var assembly in _assemblies)
            {
                var type = assembly.GetType(fullName, throwOnError: false);
                if (type == null || !typeof(Component).IsAssignableFrom(type)) continue;
                if (result != null && result != type)
                    throw new InvalidOperationException($"[Methode] Ambiguous component type: {fullName}");

                result = type;
            }

            _componentTypes.Add(fullName, result);
            return result;
        }
    }
}