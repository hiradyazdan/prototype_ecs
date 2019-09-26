using System.Collections.Generic;
using Entitas;

namespace prototype_ecs.Systems.Command
{
    public sealed class SpawnCommandSystem : _BaseCommandSystem
    {
        private CoreEntity _coreEntity;
        
        public SpawnCommandSystem(Contexts contexts) : base(contexts)
        {}
        
        protected override ICollector<CommandEntity> GetTrigger(IContext<CommandEntity> context)
        {
            return context.CreateCollector(CommandMatcher.SpawnStarted);
        }
        
        protected override bool Filter(CommandEntity entity)
        {
            return entity.hasId && entity.hasSpawnPosition;
        }
        
        protected override void Execute(List<CommandEntity> entities)
        {
            foreach (var entity in entities)
            {
                LogService.Log("spawn command");
                
                _coreEntity = CoreContext.CreateEntity();
                
                _coreEntity.AddId(entity.id.Value);
                
                if (entity.hasSocialId)
                {
                    _coreEntity.AddSocialId(entity.socialId.Value);
                }
                
                _coreEntity.AddActorId(entity.actorId.Value);
                _coreEntity.AddSpawnPosition(entity.spawnPosition.Value);
                
                _coreEntity.isPlayer = entity.isPlayer;
                _coreEntity.isLocal = entity.isLocal;
                
                _coreEntity.isSpawnStarted = entity.isSpawnStarted;
                
                entity.isDestroyed = true;
            }
        }
    }
}