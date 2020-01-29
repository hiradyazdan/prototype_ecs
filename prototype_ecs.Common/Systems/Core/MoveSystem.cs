using Entitas;

using prototype_config;
using prototype_models;
using prototype_serializers;

namespace prototype_ecs.Systems.Core
{
    public sealed class MoveSystem : _BaseCoreSystem
    {
        private readonly IGroup<CoreEntity> _movedPlayers;
        
        private readonly IGroup<CoreEntity> _movesStarted;
        private readonly IGroup<CoreEntity> _movesCompleted;
        
        public MoveSystem(Contexts contexts) : base(contexts)
        {
            _movedPlayers = CoreContext.GetGroup(CoreMatcher.Player);
            
            _movesStarted = CoreContext.GetGroup(CoreMatcher.MoveStarted);
            _movesCompleted = CoreContext.GetGroup(CoreMatcher.MoveCompleted);
        }
        
        public override void Execute()
        {
            var entities = _movesStarted.GetEntities();
            var movableEntities = _movedPlayers.GetEntities();
            
            /*
             * TODO:
             * This should be revisited on proper ECS retrofitting, but currently
             * it serves as for allowing all entities (incl. non moved ones) to be processed
             * and non local players that are moved to be sent to them and therefore no conflict with
             * other action type triggers
             */
            foreach (var entity in movableEntities)
            {
                if (!entity.isMoveStarted || !entity.hasMovePosition) continue;
                
                foreach (var ntt in movableEntities)
                {
                    /*
                     * This will give move position to all non local players on other clients than
                     * current/local one, so that the moved player can sync with other clients as well
                     */
                    if (!ntt.hasMovePosition)
                    {
                        ntt.AddMovePosition(entity.movePosition.Value);
                    }
                    else
                    {
                        ntt.ReplaceMovePosition(entity.movePosition.Value);
                    }
                }
            }
            
            foreach (var entity in movableEntities)
            {
                if (entity.isMoveCompleted || !entity.hasMovePosition) continue;
                
                /*
                 * Note:
                 * Only replace entity's position when entity has moved (i.e. isMoveStarted)
                 * So, that it doesn't replace other entities' positions
                 */
                if (entity.isMoveStarted)
                {
                    entity.ReplacePosition(entity.movePosition.Value);
                }
                
                SetStates<PositionSerializer, UdpPositionModel>(
                    entity, 
                    movableEntities, 
                    PacketTypes.Positions,
                    ActionTypes.Move,
                    entity.movePosition.Value
                );
                
                SendPacket(
                    false,
                    entity,
                    movableEntities,
                    PacketTypes.Positions
                );
            }
        }
        
        public override void Cleanup()
        {
            SyncCount = 0;
            
            foreach (var entity in _movedPlayers.GetEntities())
            {
                entity.isMoveStarted = false;
                // entity.isMoveCompleted = false;
                
                entity.isIdle = true;
                entity.isLocal = true;

                if (entity.hasMovePosition)
                {
                    entity.RemoveMovePosition();
                }

#if UNITY
                entity.RemoveCoreMoveStartedListener();
#endif
            }
        }
    }
}