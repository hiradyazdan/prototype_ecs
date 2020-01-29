using System.Collections.Generic;
using Entitas;

namespace prototype_ecs.Systems.Action
{
    public sealed class SpawnActionSystem : _BaseActionSystem
    {
        private readonly CommandContext _commandContext;
        
        private CommandEntity _commandEntity;
        
        public SpawnActionSystem(Contexts contexts) : base(contexts)
        {
            _commandContext = contexts.command;
        }
        
        protected override ICollector<ActionEntity> GetTrigger(IContext<ActionEntity> context)
        {
            return context.CreateCollector(ActionMatcher.SpawnStarted);
        }
        
        protected override bool Filter(ActionEntity entity)
        {
            return entity.hasId && entity.hasPosition;
        }
        
        protected override void Execute(List<ActionEntity> entities)
        {
            foreach (var entity in entities)
            {
                LogService.Log("spawn action");
                
                _commandEntity = _commandContext.CreateEntity();
                
#if NETCOREAPP
                _commandEntity.AddConnectedPeer(entity.connectedPeer.Value);
#endif
                
                _commandEntity.AddId(entity.id.Value);
                
                if (entity.hasSocialId)
                {
                    _commandEntity.AddSocialId(entity.socialId.Value);
                }
                
                _commandEntity.AddActorId(entity.actorId.Value);
                _commandEntity.AddSpawnPosition(entity.position.Value);
                
                _commandEntity.isPlayer = entity.isPlayer;
                _commandEntity.isLocal = entity.isLocal;
                
                _commandEntity.isSpawnStarted = entity.isSpawnStarted;
                _commandEntity.isIdle = entity.isIdle;
                
                entity.isDestroyed = true;
            }
        }
    }
}