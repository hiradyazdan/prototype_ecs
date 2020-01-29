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
                
                /*
                 * Server: Core entity persists throughout the lifetime of the relay server
                 * Client: Can only create a new core entity on spawn
                 */
                _coreEntity = CoreContext.GetEntityWithId(entity.id.Value) ?? CoreContext.CreateEntity();
                
#if NETCOREAPP
                _coreEntity.ReplaceConnectedPeer(entity.connectedPeer.Value);
#endif
                
                _coreEntity.ReplaceId(entity.id.Value);
                
                if (entity.hasSocialId)
                {
                    _coreEntity.ReplaceSocialId(entity.socialId.Value);
                }
                
                _coreEntity.ReplaceActorId(entity.actorId.Value);
                _coreEntity.ReplaceSpawnPosition(entity.spawnPosition.Value);
                
                _coreEntity.isPlayer = entity.isPlayer;
                _coreEntity.isLocal = entity.isLocal;
                _coreEntity.isIdle = entity.isIdle;
                
                _coreEntity.isSpawnStarted = entity.isSpawnStarted;
                
                entity.isDestroyed = true;
            }
        }
    }
}