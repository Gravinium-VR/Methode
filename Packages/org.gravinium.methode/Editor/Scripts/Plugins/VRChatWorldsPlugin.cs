using System;
using Gravinium.Methode.API;
using Gravinium.Methode.Hierarchy.API;

namespace Gravinium.Methode.Plugins.VRChatWorlds
{
    internal sealed class VRChatWorldsPlugin : IMethodePlugin
    {
        public string Id => "org.gravinium.methode.vrchat.worlds";
        public string DisplayName => "VRChat Worlds (Built-in)";
        public string Authors => "Nighthawk <nighthawk.gravinium.org>";
        public string Description => "Built-in Methode support for the VRChat Worlds SDK";

        private const string Icons = "Packages/org.gravinium.methode/Editor/Icons/Components/VRChat/";

        private Type _vrcSceneDescriptor;
        
        private Type _vrcPhysBone;
        private Type _vrcPhysBoneCollider;

        private Type _vrcAimConstraint;
        private Type _vrcLookAtConstraint;
        private Type _vrcParentConstraint;
        private Type _vrcPositionConstraint;
        private Type _vrcRotationConstraint;
        private Type _vrcScaleConstraint;

        public bool IsAvailable(MethodeEnvironment environment)
        {
            _vrcSceneDescriptor = environment.FindComponent("VRC.SDK3.Components.VRCSceneDescriptor");
            
            _vrcPhysBone = environment.FindComponent("VRC.SDK3.Dynamics.PhysBone.Components.VRCPhysBone");
            _vrcPhysBoneCollider = environment.FindComponent("VRC.SDK3.Dynamics.PhysBone.Components.VRCPhysBoneCollider");

            _vrcAimConstraint = environment.FindComponent("VRC.SDK3.Dynamics.Constraint.Components.VRCAimConstraint");
            _vrcLookAtConstraint = environment.FindComponent("VRC.SDK3.Dynamics.Constraint.Components.VRCLookAtConstraint");
            _vrcParentConstraint = environment.FindComponent("VRC.SDK3.Dynamics.Constraint.Components.VRCParentConstraint");
            _vrcPositionConstraint = environment.FindComponent("VRC.SDK3.Dynamics.Constraint.Components.VRCPositionConstraint");
            _vrcRotationConstraint = environment.FindComponent("VRC.SDK3.Dynamics.Constraint.Components.VRCRotationConstraint");
            _vrcScaleConstraint = environment.FindComponent("VRC.SDK3.Dynamics.Constraint.Components.VRCScaleConstraint");

            return _vrcSceneDescriptor != null;
        }

        public void Register(MethodeRegistration registration)
        {
            registration.AddHierarchyIconIfAvailable(_vrcSceneDescriptor, Icons + "VRC Scene Descriptor.png");
            
            registration.AddHierarchyIconIfAvailable(_vrcPhysBone, Icons + "VRC PhysBone.png");
            RegisterPhysBoneCollider(registration);
            RegisterVrcConstraints(registration);
        }

        private void RegisterPhysBoneCollider(MethodeRegistration registration)
        {
            registration.AddHierarchyIconIfAvailable(
                _vrcPhysBoneCollider,
                Icons + "VRC PhysBone Collider (Capsule).png", 
                priority: 0);

            var isSphere = ComponentMembers.EnumEquals(
                _vrcPhysBoneCollider,
                "shapeType",
                "Sphere");
            
            if (isSphere != null)
                registration.AddHierarchyIconIfAvailable(
                    _vrcPhysBoneCollider,
                    Icons + "VRC PhysBone Collider (Sphere).png",
                    priority: 10,
                    when: isSphere);

            var isPlane = ComponentMembers.EnumEquals(
                _vrcPhysBoneCollider,
                "shapeType",
                "Plane");
            
            if (isPlane != null)
                registration.AddHierarchyIconIfAvailable(
                    _vrcPhysBoneCollider,
                    Icons + "VRC PhysBone Collider (Plane).png",
                    priority: 10,
                    when: isPlane);
        }

        private void RegisterVrcConstraints(MethodeRegistration registration)
        {
            registration.AddHierarchyIconIfAvailable(_vrcAimConstraint, Icons + "VRC Aim Constraint.png");
            registration.AddHierarchyIconIfAvailable(_vrcLookAtConstraint, Icons + "VRC Look At Constraint.png");
            registration.AddHierarchyIconIfAvailable(_vrcParentConstraint, Icons + "VRC Parent Constraint.png");
            registration.AddHierarchyIconIfAvailable(_vrcPositionConstraint, Icons + "VRC Position Constraint.png");
            registration.AddHierarchyIconIfAvailable(_vrcRotationConstraint, Icons + "VRC Rotation Constraint.png");
            registration.AddHierarchyIconIfAvailable(_vrcScaleConstraint, Icons + "VRC Scale Constraint.png");
        }
    }
}