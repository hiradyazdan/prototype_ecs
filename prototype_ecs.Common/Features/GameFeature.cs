using prototype_ecs.Features.Input;
using prototype_services;

namespace prototype_ecs.Features
{
    public sealed class GameFeature : Feature
    {
        public GameFeature(Contexts contexts, ISharedServiceCollection services, string name) : base(name)
        {
            // Init
            Add(new ServiceRegistrationFeature(contexts, services, name));
            
            // Input
            Add(new ActionsFeature(contexts));
            Add(new CommandsFeature(contexts));
            
            // Update
            Add(new CoreFeature(contexts));
//            Add(new NetworkEventFeature(contexts));
//            Add(new GameEventSystems(contexts));
//            Add(new LoadAssetSystem(contexts));
//            Add(new HandleDebugLogMessageSystem(contexts));
//            Add(new LogHealthSystem(contexts));
//            Add(new HealthSystem(contexts));

            // Events
            Add(new CoreEventSystems(contexts));
            
            // View/Render

            // Cleanup
            Add(new ActionCleanupSystems(contexts));
            Add(new CommandCleanupSystems(contexts));
            Add(new CoreCleanupSystems(contexts));
        }
    }
}