using prototype_services.Interfaces;
using Entitas;

namespace prototype_ecs.Systems.ServiceRegistration
{
    public sealed class RegisterAiServiceSystem : IInitializeSystem
    {
        private readonly CoreContext _coreContext;
        private readonly IAiService m_AiService;

        public RegisterAiServiceSystem(Contexts contexts, IAiService aiService)
        {
            _coreContext = contexts.core;
            m_AiService = aiService;
        }

        public void Initialize()
        {
            _coreContext.ReplaceAiService(m_AiService);
        }
    }
}