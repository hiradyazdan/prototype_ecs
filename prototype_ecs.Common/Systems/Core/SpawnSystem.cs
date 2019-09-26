using Entitas;

namespace prototype_ecs.Systems.Core
{
    public sealed class SpawnSystem : _BaseCoreSystem
    {
        private readonly IGroup<CoreEntity> _spawnsStarted;
        private readonly IGroup<CoreEntity> _spawnsCompleted;
        
        public SpawnSystem(Contexts contexts) : base(contexts)
        {
            _spawnsStarted = CoreContext.GetGroup(CoreMatcher.SpawnStarted);
            _spawnsCompleted = CoreContext.GetGroup(CoreMatcher.SpawnCompleted);
        }
        
        public override void Execute()
        {
//            LogService.Log("_spawnsStarted.GetEntities().Length: " + _spawnsStarted.GetEntities().Length);
            
            foreach (var entity in _spawnsStarted.GetEntities())
            {
                if (entity.isSpawnCompleted || !entity.hasSpawnPosition) continue;
                
//                LogService.Log("entity.spawnPosition.Value: " + entity.spawnPosition.Value, true, LogTypes.Log);
                
                entity.AddPosition(entity.spawnPosition.Value);
                
#if UNITY
                ViewService.ActiveScene = "Main";
                ViewService.LoadAsset(Contexts, entity);
#endif
            }
        }
        
        public override void Cleanup()
        {
            foreach (var entity in _spawnsCompleted.GetEntities())
            {
                entity.isSpawnStarted = false;
                entity.isSpawnCompleted = false;
                
                if (entity.hasSocialId)
                {
                    entity.RemoveSocialId();
                }
                
                entity.RemoveSpawnPosition();
                entity.RemoveCoreSpawnStartedListener();
            }
        }
    }
}