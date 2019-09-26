using System.Collections.Generic;
using Entitas;

namespace prototype_ecs.Systems.Command
{
    public sealed class MoveCommandSystem : _BaseCommandSystem
    {
        private CoreEntity _coreEntity;
        
        public MoveCommandSystem(Contexts contexts) : base(contexts)
        {}
        
        protected override ICollector<CommandEntity> GetTrigger(IContext<CommandEntity> context)
        {
            return context.CreateCollector(CommandMatcher.MoveStarted);
        }
        
        protected override bool Filter(CommandEntity entity)
        {
            return entity.hasId && entity.hasMovePosition;
        }
        
        protected override void Execute(List<CommandEntity> entities)
        {
            foreach (var entity in entities)
            {
                LogService.Log("move command");
                
                _coreEntity = CoreContext.GetEntityWithId(entity.id.Value);
                
                if(_coreEntity == null) continue;
                
                _coreEntity.ReplaceActorId(entity.actorId.Value);
                _coreEntity.ReplaceMovePosition(entity.movePosition.Value);
                
                _coreEntity.isMoveStarted = entity.isMoveStarted;
                
                entity.isDestroyed = true;
            }
        }
    }
}