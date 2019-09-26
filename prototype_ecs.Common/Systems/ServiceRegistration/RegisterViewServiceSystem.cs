using prototype_services.Interfaces;
using Entitas;

namespace prototype_ecs.Systems.ServiceRegistration
{
    public sealed class RegisterViewServiceSystem : IInitializeSystem
    {
        private readonly CoreContext _coreContext;
        private readonly IViewService m_ViewService;

        public RegisterViewServiceSystem(Contexts contexts, IViewService viewService)
        {
            _coreContext = contexts.core;
            m_ViewService = viewService;
        }

        public void Initialize()
        {
            _coreContext.ReplaceViewService(m_ViewService);
        }
    }
}