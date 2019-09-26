using System.Collections.Generic;
using Entitas;

using prototype_services.Interfaces;

namespace prototype_ecs.Systems.Action
{
    public abstract class _BaseActionSystem : ReactiveSystem<ActionEntity>, IInitializeSystem
    {
        protected ILogService LogService;
        
        protected readonly CoreContext CoreContext;
        
        protected _BaseActionSystem(Contexts contexts) : base(contexts.action)
        {
            CoreContext = contexts.core;
        }
        
        public virtual void Initialize()
        {
            LogService = CoreContext.logService.Instance;
            LogService.LogScope = this;
        }
        
        protected abstract override ICollector<ActionEntity> GetTrigger(IContext<ActionEntity> context);
        protected abstract override bool Filter(ActionEntity entity);
        protected abstract override void Execute(List<ActionEntity> entities);
    }
}