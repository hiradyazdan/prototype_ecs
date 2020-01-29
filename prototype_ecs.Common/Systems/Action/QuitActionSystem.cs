using System.Collections.Generic;
using Entitas;

namespace prototype_ecs.Systems.Action
{
    public sealed class QuitActionSystem : _BaseActionSystem
    {
        private readonly CommandContext _commandContext;
        
        private CommandEntity _commandEntity;
        
        public QuitActionSystem(Contexts contexts) : base(contexts)
        {
            _commandContext = contexts.command;
        }
        
        protected override ICollector<ActionEntity> GetTrigger(IContext<ActionEntity> context)
        {
            return context.CreateCollector(ActionMatcher.QuitStarted);
        }
        
        protected override bool Filter(ActionEntity entity)
        {
            return entity.hasConnectedPeer;
        }
        
        protected override void Execute(List<ActionEntity> entities)
        {
            foreach (var entity in entities)
            {
                LogService.Log("quit action");
                
                _commandEntity = _commandContext.CreateEntity();
                
                _commandEntity.AddConnectedPeer(entity.connectedPeer.Value);
                
                _commandEntity.isQuitStarted = entity.isQuitStarted;
                
                entity.isDestroyed = true;
            }
        }
    }
}