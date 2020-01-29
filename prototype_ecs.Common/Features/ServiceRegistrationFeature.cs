using prototype_services;
using prototype_ecs.Systems.ServiceRegistration;

namespace prototype_ecs.Features
{
    public sealed class ServiceRegistrationFeature : Feature
    {
        public ServiceRegistrationFeature(Contexts contexts, ISharedServiceCollection services, string featureName) : base("ServiceRegistration Feature")
        {
            switch (featureName)
            {
                case "Game Feature":
                case "Network Feature":
                    Add(new RegisterLogServiceSystem(contexts, services.Log));
#if UNITY
                    Add(new RegisterInputServiceSystem(contexts, services.Input));
                    Add(new RegisterCameraServiceSystem(contexts, services.Camera));
                    Add(new RegisterViewServiceSystem(contexts, services.View));
#elif NETCOREAPP
                    Add(new RegisterCrudServiceSystem(contexts, services.Crud));
#endif
                    Add(new RegisterRelayServiceSystem(contexts, services.Relay));
                    Add(new RegisterStorageServiceSystem(contexts, services.Storage));
                break;
                
                default:
#if UNITY
                    Add(new RegisterTimeServiceSystem(contexts, services.Time));
//                    Add(new RegisterApplicationServiceSystem(contexts, services.Application));
                    Add(new RegisterAiServiceSystem(contexts, services.Ai));
//                    Add(new RegisterConfigurationServiceSystem(contexts, services.Config));
//                    Add(new RegisterPhysicsServiceSystem(contexts, services.Physics));
#endif
                break;
            }
            
//            Add(new ServiceRegistrationCompleteSystem(contexts));
        }
    }
}