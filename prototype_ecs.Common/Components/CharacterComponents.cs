using Entitas;
using Entitas.CodeGeneration.Attributes;

namespace prototype_ecs.Components
{
    [Action, Command, Core]
    public sealed class PlayerComponent : IComponent {}
    
    [Action, Command, Core]
    public sealed class EnemyComponent : IComponent {}
}