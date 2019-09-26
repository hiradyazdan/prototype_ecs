using Entitas;

using prototype_services.Interfaces;

namespace prototype_ecs.Systems.Core
{
    public abstract class _BaseCoreSystem : IInitializeSystem, IExecuteSystem, ICleanupSystem
    {
        protected readonly Contexts Contexts;
        protected readonly CoreContext CoreContext;
        
        protected ILogService LogService;
        protected IViewService ViewService;
        
        protected _BaseCoreSystem(Contexts contexts)
        {
            Contexts = contexts;
            CoreContext = contexts.core;
        }
        
        public virtual void Initialize()
        {
            LogService = CoreContext.logService.Instance;
            ViewService = CoreContext.viewService.Instance;
            
            LogService.LogScope = this;
        }
        
        public abstract void Execute();
        public abstract void Cleanup();
    }
}