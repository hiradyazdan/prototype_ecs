using System.Collections.Generic;
using Entitas;

namespace prototype_ecs.Systems.Action
{
    public sealed class MoveActionSystem : _BaseActionSystem
    {
        private readonly CommandContext _commandContext;
        
        private CommandEntity _moveCommandEntity;
        
        public MoveActionSystem(Contexts contexts) : base(contexts)
        {
            _commandContext = contexts.command;
        }
        
        protected override ICollector<ActionEntity> GetTrigger(IContext<ActionEntity> context)
        {
            return context.CreateCollector(ActionMatcher.MoveStarted);
        }
        
        protected override bool Filter(ActionEntity entity)
        {
            return entity.hasId && entity.hasPosition;
        }
        
        protected override void Execute(List<ActionEntity> entities)
        {
            foreach (var entity in entities)
            {
                LogService.Log("move action");
                
                _moveCommandEntity = _commandContext.CreateEntity();
                
#if NETCOREAPP
                _moveCommandEntity.AddConnectedPeer(entity.connectedPeer.Value);
#endif
                
                _moveCommandEntity.AddId(entity.id.Value);
                _moveCommandEntity.AddActorId(entity.actorId.Value);
                _moveCommandEntity.AddMovePosition(entity.position.Value);
                
                _moveCommandEntity.isPlayer = entity.isPlayer;
                _moveCommandEntity.isLocal = entity.isLocal;
                
                _moveCommandEntity.isMoveStarted = entity.isMoveStarted;
                _moveCommandEntity.isIdle = entity.isIdle;
                
                entity.isDestroyed = true;
            }
        }
    }
}