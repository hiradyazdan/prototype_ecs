using Entitas;
using Entitas.CodeGeneration.Attributes;

#if UNITY
    using UnityEngine;
#elif NETCOREAPP
    using System.Numerics;
#endif

namespace prototype_ecs.Components
{
    [Action, Command, Core, Event(EventTarget.Self)]
    public sealed class PositionComponent : IComponent
    {
        public Vector3 Value { get; set; }
    }
    
    [Action, Command, Core, Event(EventTarget.Self)]
    public sealed class SpawnPositionComponent : IComponent {
        public Vector3 Value { get; set; }
    }
    
    [Action, Command, Core, Event(EventTarget.Self)]
    public sealed class MovePositionComponent : IComponent {
        public Vector3 Value { get; set; }
    }
    
    [Core]
    public sealed class DirectionComponent : IComponent
    {
        public float Value { get; set; }
    }
    
    [Action, Command, Core]
    public sealed class TouchDownComponent : IComponent {}

    [Action, Command, Core]
    public sealed class ElapsedTimeComponent : IComponent
    {
        public float Value { get; set; }
    }
    
    [Action, Command, Core]
    public sealed class IdComponent : IComponent {
        [PrimaryEntityIndex]
        public long Value { get; set; }
    }
    
    [Action, Command, Core]
    public sealed class SocialIdComponent : IComponent {
        [PrimaryEntityIndex]
        public string Value { get; set; }
    }
    
    [Action, Command, Core]
    public sealed class ActorIdComponent : IComponent {
        public int Value { get; set; }
    }
    
    [Action, Command, Core]
    public sealed class LocalComponent : IComponent {}
    
    /**
     * Spawn Components
     */
    [Action, Command, Core, Event(EventTarget.Self)]
    public sealed class SpawnStartedComponent : IComponent {}
    
    [Core]
    public sealed class SpawnCompletedComponent : IComponent {}
    
    /**
     * Move Components
     */
    [Action, Command, Core, Event(EventTarget.Self)]
    public sealed class MoveStartedComponent : IComponent {}
    
    [Action, Command, Core, Event(EventTarget.Self)]
    public sealed class MoveCompletedComponent : IComponent {}
    
#if UNITY
    [Action]
    public sealed class TouchMovedComponent : IComponent
    {
        public Touch Value { get; set; }
    }
    
    [Action]
    public sealed class TouchStationaryComponent : IComponent
    {
        public Touch Value { get; set; }
    }
    
    [Action]
    public sealed class TouchUpComponent : IComponent
    {
        public Touch Value { get; set; }
    }
    
    [Action]
    public sealed class TouchCanceledComponent : IComponent
    {
        public Touch Value { get; set; }
    }
#endif
    
#if NETCOREAPP
    [Action, Command, Core]
    public sealed class ConnectedPeerComponent : IComponent {
        public LiteNetLib.NetPeer Value { get; set; }
    }
    
    [Action, Command, Core]
    public sealed class IdleComponent : IComponent {}
    
    [Action, Command, Core]
    public sealed class QuitStartedComponent : IComponent {}
#endif
}