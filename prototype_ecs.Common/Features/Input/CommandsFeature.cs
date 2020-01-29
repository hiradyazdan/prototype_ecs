using prototype_ecs.Systems.Command;

namespace prototype_ecs.Features.Input
{
    public sealed class CommandsFeature : Feature
    {
        public CommandsFeature(Contexts contexts) : base("Commands Feature")
        {
            // Change Game State
            
            Add(new SpawnCommandSystem(contexts));
            Add(new MoveCommandSystem(contexts));
            
#if NETCOREAPP
            Add(new QuitCommandSystem(contexts));
#endif
        }
    }
}