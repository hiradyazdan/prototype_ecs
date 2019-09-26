using prototype_services.Interfaces;
using Entitas;

namespace prototype_ecs.Systems.ServiceRegistration
{
    public sealed class RegisterLogServiceSystem : IInitializeSystem
    {
        private readonly CoreContext _coreContext;
        private readonly ILogService _logService;

        public RegisterLogServiceSystem(Contexts contexts, ILogService logService)
        {
            _coreContext = contexts.core;
            _logService = logService;
        }

        public void Initialize()
        {
            _coreContext.ReplaceLogService(_logService);
        }
    }
}