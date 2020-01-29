using Entitas;

using prototype_services.Interfaces;

namespace prototype_ecs.Systems.ServiceRegistration
{
    public sealed class RegisterStorageServiceSystem : IInitializeSystem
    {
        private readonly CoreContext _coreContext;
        private readonly IStorageService _storageService;
        
        public RegisterStorageServiceSystem(Contexts contexts, IStorageService storageService)
        {
            _coreContext = contexts.core;
            _storageService = storageService;
        }
        
        public void Initialize()
        {
            _coreContext.ReplaceStorageService(_storageService);
        }
    }
}