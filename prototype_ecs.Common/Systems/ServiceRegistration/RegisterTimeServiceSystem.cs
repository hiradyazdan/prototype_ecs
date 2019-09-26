using prototype_services.Interfaces;
using Entitas;

namespace prototype_ecs.Systems.ServiceRegistration
{
    public sealed class RegisterTimeServiceSystem : IInitializeSystem
    {
        private readonly CoreContext _coreContext;
        private readonly ITimeService m_TimeService;

        public RegisterTimeServiceSystem(Contexts contexts, ITimeService timeService)
        {
            _coreContext = contexts.core;
            m_TimeService = timeService;
        }

        public void Initialize()
        {
            _coreContext.ReplaceTimeService(m_TimeService);
        }
    }
}