using prototype_ecs.Systems.Action;

namespace prototype_ecs.Features.Input
{
    public sealed class ActionsFeature : Feature
    {
        public ActionsFeature(Contexts contexts) : base("Actions Feature")
        {
            // Filter and Validate inputs
            
            Add(new SpawnActionSystem(contexts));
            Add(new MoveActionSystem(contexts));
        }
    }
}