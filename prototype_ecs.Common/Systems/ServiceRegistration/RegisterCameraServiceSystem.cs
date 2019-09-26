using prototype_services.Interfaces;
using Entitas;

namespace prototype_ecs.Systems.ServiceRegistration
{
    public sealed class RegisterCameraServiceSystem : IInitializeSystem
    {
        private readonly CoreContext _coreContext;
        private readonly ICameraService _cameraService;

        public RegisterCameraServiceSystem(Contexts contexts, ICameraService cameraService)
        {
            _coreContext = contexts.core;
            _cameraService = cameraService;
        }

        public void Initialize()
        {
            _coreContext.ReplaceCameraService(_cameraService);
        }
    }
}