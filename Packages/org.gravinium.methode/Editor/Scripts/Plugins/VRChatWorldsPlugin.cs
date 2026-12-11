using System;
using Gravinium.Methode.API;
using Gravinium.Methode.Hierarchy.API;

namespace Gravinium.Methode.Plugins
{
    internal sealed class VRChatWorldsPlugin : IMethodePlugin
    {
        public string Id => "org.gravinium.methode.vrchat.worlds";
        public string DisplayName => "VRChat Worlds (Built-in)";
        public string Authors => "Nighthawk <nighthawk.gravinium.org>";
        public string Description => "Built-in Methode support for the VRChat Worlds SDK";

        private const string Icons = "Packages/org.gravinium.methode/Editor/Icons/Components/VRChat/";
        private Type _vrcSceneDescriptor;
        
        public bool IsAvailable(MethodeEnvironment environment)
        {
            _vrcSceneDescriptor = environment.FindComponent("VRC.SDK3.Components.VRCSceneDescriptor");
            return _vrcSceneDescriptor != null;
        }

        public void Register(MethodeRegistration registration)
        {
            registration.Add(new HierarchyIcon(_vrcSceneDescriptor,Icons + "VRC Scene Descriptor.png"));
        }
    }
}