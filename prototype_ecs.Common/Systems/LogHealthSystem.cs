using System.Collections.Generic;
using prototype_services.Interfaces;
using Entitas;

namespace prototype_ecs.Systems
{
    public sealed class LogHealthSystem : ReactiveSystem<CoreEntity>
    {
        private readonly CoreContext _coreContext;
        
        public LogHealthSystem(Contexts contexts) : base(contexts.core)
        {
            _coreContext = contexts.core;
        }

        protected override ICollector<CoreEntity> GetTrigger(IContext<CoreEntity> context)
        {
            return context.CreateCollector(CoreMatcher.Health);
        }

        protected override bool Filter(CoreEntity entity)
        {
            return entity.hasHealth;
        }

        protected override void Execute(List<CoreEntity> entities)
        {
            var logService = _coreContext.logService.Instance;
            
            foreach (var entity in entities)
            {
                var health = entity.health.Value;
                
                logService.Log("Health: " + health);
            }
        }
    }
}