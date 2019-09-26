using System.Collections.Generic;
using Entitas;

using prototype_services.Interfaces;

namespace prototype_ecs.Systems.Command
{
    public abstract class _BaseCommandSystem : ReactiveSystem<CommandEntity>, IInitializeSystem
    {
        protected ILogService LogService;
        
        protected readonly CoreContext CoreContext;
        
        protected _BaseCommandSystem(Contexts contexts) : base(contexts.command)
        {
            CoreContext = contexts.core;
        }
        
        public virtual void Initialize()
        {
            LogService = CoreContext.logService.Instance;
            LogService.LogScope = this;
        }
        
        protected abstract override ICollector<CommandEntity> GetTrigger(IContext<CommandEntity> context);
        protected abstract override bool Filter(CommandEntity entity);
        protected abstract override void Execute(List<CommandEntity> entities);
    }
}