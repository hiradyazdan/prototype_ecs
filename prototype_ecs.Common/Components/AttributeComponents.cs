using Entitas;

namespace prototype_ecs.Components
{
    [Core]
    public sealed class HealthComponent : IComponent
    {
        public float Value { get; set; }
    }
    
    [Core]
    public sealed class DamageComponent : IComponent
    {
        public float Value { get; set; }
    }
}