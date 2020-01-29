using prototype_services.Interfaces;
using Entitas;

namespace prototype_ecs.Systems.ServiceRegistration
{
    public sealed class RegisterRelayServiceSystem : IInitializeSystem
    {
        private readonly CoreContext _coreContext;
        private readonly IRelayService _relayService;

        public RegisterRelayServiceSystem(Contexts contexts, IRelayService relayService)
        {
            _coreContext = contexts.core;
            _relayService = relayService;
        }

        public void Initialize()
        {
            _coreContext.ReplaceRelayService(_relayService);
        }
    }
}