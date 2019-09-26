using prototype_services.Interfaces;
using Entitas;

namespace prototype_ecs.Systems.ServiceRegistration
{
    public sealed class RegisterNetworkServiceSystem : IInitializeSystem
    {
        private readonly CoreContext _coreContext;
        private readonly INetworkService m_NetworkService;

        public RegisterNetworkServiceSystem(Contexts contexts, INetworkService networkService)
        {
            _coreContext = contexts.core;
            m_NetworkService = networkService;
        }

        public void Initialize()
        {
            _coreContext.ReplaceNetworkService(m_NetworkService);
        }
    }
}