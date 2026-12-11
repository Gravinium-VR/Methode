using System;
using System.Collections.Generic;
using System.Linq;
using Gravinium.Methode.API;
using UnityEditor;
using UnityEngine;

namespace Gravinium.Methode.Core
{
    internal static class MethodePluginHost
    {
        private static IReadOnlyList<MethodeRegistration> _registrations = Array.Empty<MethodeRegistration>();
        internal static event Action Reloaded;

        [MenuItem("Tools/Methode/Reload Plugins", priority = 0)]
        internal static void Reload()
        {
            var environment = new MethodeEnvironment();
            var nextRegistrations = new List<MethodeRegistration>();
            var registeredIds = new HashSet<string>(StringComparer.Ordinal);

            var pluginTypes = TypeCache.GetTypesDerivedFrom<IMethodePlugin>()
                .Where(type => type.IsClass && !type.IsAbstract && !type.ContainsGenericParameters)
                .OrderBy(type => type.AssemblyQualifiedName, StringComparer.Ordinal);

            foreach (var type in pluginTypes)
            {
                try
                {
                    var plugin = (IMethodePlugin)Activator.CreateInstance(type, nonPublic: true);
                    if (!plugin.IsAvailable(environment)) continue;

                    string id = plugin.Id;
                    if (string.IsNullOrWhiteSpace(id)) throw new InvalidOperationException("Plugin ID is empty.");
                    if (registeredIds.Contains(id)) throw new InvalidOperationException($"Duplicate plugin ID '{id}'.");

                    var registration = new MethodeRegistration(environment);
                    plugin.Register(registration);
                    
                    nextRegistrations.Add(registration);
                    registeredIds.Add(id);
                    
                    Debug.Log($"[Methode] Registered {plugin.DisplayName} ({id}).");
                }
                catch (Exception exception)
                {
                    Debug.LogError($"[Methode] Failed to register {type.FullName}.\n{exception}");
                }
            }

            _registrations = nextRegistrations;
            Reloaded?.Invoke();
        }
        
        internal static IEnumerable<T> GetContributions<T>()
            where T : class, IMethodeContribution
        {
            return _registrations.SelectMany(registration => registration.GetContributions<T>());
        }
    }

    internal sealed class MethodePluginBootstrap : AssetPostprocessor
    {
        private static void OnPostprocessAllAssets(string[] importedAssets, string[] deletedAssets, string[] movedAssets,
            string[] movedFromAssetPaths, bool didDomainReload)
        {
            if (didDomainReload) MethodePluginHost.Reload();
        }
    }
}