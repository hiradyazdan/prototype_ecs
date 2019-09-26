using prototype_services.Interfaces;
using Entitas;

namespace prototype_ecs.Systems.ServiceRegistration
{
    public sealed class RegisterInputServiceSystem : IInitializeSystem
    {
        private readonly CoreContext _coreContext;
        private readonly IInputService m_InputService;

        public RegisterInputServiceSystem(Contexts contexts, IInputService inputService)
        {
            _coreContext = contexts.core;
            m_InputService = inputService;
        }

        public void Initialize()
        {
            _coreContext.ReplaceInputService(m_InputService);
        }
    }
}