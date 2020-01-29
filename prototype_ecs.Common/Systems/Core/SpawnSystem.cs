using Entitas;

using prototype_config;
using prototype_models;
using prototype_serializers;

namespace prototype_ecs.Systems.Core
{
    public sealed class SpawnSystem : _BaseCoreSystem
    {
        private readonly IGroup<CoreEntity> _spawnsStarted;
        private readonly IGroup<CoreEntity> _spawnsCompleted;
        
#if NETCOREAPP
        private readonly IGroup<CoreEntity> _spawnedPlayers;
#endif
        
        public SpawnSystem(Contexts contexts) : base(contexts)
        {
#if NETCOREAPP
            _spawnedPlayers = CoreContext.GetGroup(CoreMatcher.Player);
#endif
            _spawnsStarted = CoreContext.GetGroup(CoreMatcher.SpawnStarted);
            _spawnsCompleted = CoreContext.GetGroup(CoreMatcher.SpawnCompleted);
        }
        
        public override void Execute()
        {
#if UNITY
            var entities = _spawnsStarted.GetEntities();
#elif NETCOREAPP
            var entities = _spawnedPlayers.GetEntities();

            /*
             * TODO:
             * This should be revisited on proper ECS retrofitting, but currently
             * it serves as for allowing new spawns to be processed after blocking the loop when all
             * entities were already spawned, because it doesn't conflict with other action type triggers
             */
            foreach (var entity in entities)
            {
                if (!entity.isSpawnStarted) continue;
                
                foreach (var ntt in entities)
                {
                    ntt.isSpawnCompleted = false;
                }
            }
#endif
            
            foreach (var entity in entities)
            {
#if UNITY
                /**
                 * Client: Can Only Add Position, as entity on spawn is non-persistent
                 */
                entity.AddPosition(spawnPosition);

                ViewService.ActiveScene = "Main";
                ViewService.LoadAsset(Contexts, entity);
#elif NETCOREAPP
                
                /*
                 * On network receive is called once the player is spawned and sends packet to relay server
                 * Currently this is the best solution to spawn non-local players
                 * 
                 * TODO:
                 * modifying relay server to ECS Architecture should alleviate/rectify implementations like this
                 * However, below snippet is a replica of the original implementation rather than retrofitting
                 * and redesigning for the ECS Architecture
                 */
                if (entity.isSpawnStarted)
                {
                    foreach (var ntt in entities)
                    {
                        ntt.isIdle = false;
                    }
                }
                
                if (entity.isSpawnCompleted/*|| !entity.hasSpawnPosition*/) continue;
                
                /*
                 * Note: This condition will prevent the non-local entity's modified position state (if there's any)
                 * to reset before client quits and only retrieve the local entity's persisted position.
                 */
                if (entity.isSpawnStarted)
                {
                    entity.ReplacePosition(entity.spawnPosition.Value);
                }
                
                SetStates<GameStateSerializer, UdpNonLocalPreloadGameStateModel>(
                    entity, 
                    entities, 
                    PacketTypes.GameStates, 
                    ActionTypes.Spawn
                );
                
                SendPacket(
                    true, 
                    entity, 
                    entities, 
                    PacketTypes.GameStates
                );
                
                entity.isSpawnCompleted = true;
                
                LogService.Log("spawn completed!");
#endif
            }
        }
        
        public override void Cleanup()
        {
            var entities = _spawnedPlayers.GetEntities();
            
            SyncCount = 0;
            
            foreach (var entity in entities)
            {
                entity.isSpawnStarted = false;
                entity.isIdle = true;
                entity.isLocal = true;
                
                // if (entity.hasSocialId)
                // {
                //     entity.RemoveSocialId();
                // }
                
                // if (entity.hasSpawnPosition)
                // {
                //     entity.RemoveSpawnPosition();
                // }
#if UNITY
                entity.RemoveCoreSpawnStartedListener();
#endif
            }
        }
    }
}