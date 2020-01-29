using prototype_services.Interfaces;
using Entitas;

namespace prototype_ecs.Systems.ServiceRegistration
{
    public sealed class RegisterCrudServiceSystem : IInitializeSystem
    {
        private readonly CoreContext _coreContext;
        private readonly ICrudService _crudService;

        public RegisterCrudServiceSystem(Contexts contexts, ICrudService crudService)
        {
            _coreContext = contexts.core;
            _crudService = crudService;
        }

        public void Initialize()
        {
            _coreContext.ReplaceCrudService(_crudService);
        }
    }
}