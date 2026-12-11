using Gravinium.Methode.API;
using Gravinium.Methode.Hierarchy.API;
using UnityEngine;

namespace Gravinium.Methode.Plugins
{
    internal sealed class UnityPlugin : IMethodePlugin
    {
        public string Id => "org.gravinium.methode.unity";
        public string DisplayName => "Unity (Built-in)";
        public string Authors => "Nighthawk <nighthawk.gravinium.org>";
        public string Description => "Built-in Methode support for Unity";

        private const string Icons = "Packages/org.gravinium.methode/Editor/Icons/Components/Unity/";

        public bool IsAvailable(MethodeEnvironment environment) => true;

        public void Register(MethodeRegistration registration)
        {
            registration.Add(HierarchyIcon.For<BoxCollider>(
                Icons + "Box Trigger.png",
                when: collider => collider.isTrigger));
        }
    }
}