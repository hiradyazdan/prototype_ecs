namespace prototype_ecs.Features
{
    using Systems.Core;
    
    public sealed class CoreFeature : Feature
    {
        public CoreFeature(Contexts contexts) : base("Core Feature")
        {
            Add(new SpawnSystem(contexts));
//            Add(new GestureSystem(contexts));
            Add(new MoveSystem(contexts));
            
#if NETCOREAPP
            Add(new QuitSystem(contexts));
#endif
        }
    }
}