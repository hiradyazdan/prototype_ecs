using Entitas;
using Entitas.CodeGeneration.Attributes;

namespace prototype_ecs.Components
{
    [Action, Command, Core, Cleanup(CleanupMode.DestroyEntity)]
    public sealed class DestroyedComponent : IComponent {}
}