using Entitas;

namespace prototype_ecs.Systems.Core
{
    public sealed class MoveSystem : _BaseCoreSystem
    {
        private readonly IGroup<CoreEntity> _movesStarted;
        private readonly IGroup<CoreEntity> _movesCompleted;
        
        public MoveSystem(Contexts contexts) : base(contexts)
        {
            _movesStarted = CoreContext.GetGroup(CoreMatcher.MoveStarted);
            _movesCompleted = CoreContext.GetGroup(CoreMatcher.MoveCompleted);
        }
        
        public override void Execute()
        {
            var entities = _movesStarted.GetEntities();
            
            foreach (var entity in entities)
            {
                if (entity.isMoveCompleted) continue;
                
                // PositionListener listens to this
                entity.ReplacePosition(entity.movePosition.Value);
            }
        }
        
        public override void Cleanup()
        {
            foreach (var entity in _movesCompleted.GetEntities())
            {
                entity.isMoveStarted = false;
                entity.isMoveCompleted = false;
                
                entity.RemoveMovePosition();
            }
        }
    }
}