using prototype_ecs.Systems.Core;

namespace prototype_ecs.Features
{
    public sealed class CoreFeature : Feature
    {
        public CoreFeature(Contexts contexts) : base("Core Feature")
        {
            Add(new SpawnSystem(contexts));
//            Add(new GestureSystem(contexts));
            Add(new MoveSystem(contexts));
        }
    }
}