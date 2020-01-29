using System;
using System.Collections.Generic;
using Entitas;

using prototype_config;

namespace prototype_ecs.Systems.Command
{
    public sealed class QuitCommandSystem : _BaseCommandSystem
    {
        private CoreEntity _coreEntity;
        private readonly IGroup<CoreEntity> _coreEntities;
        
        public QuitCommandSystem(Contexts contexts) : base(contexts)
        {
            _coreEntities = CoreContext.GetGroup(CoreMatcher.Player);
        }
        
        protected override ICollector<CommandEntity> GetTrigger(IContext<CommandEntity> context)
        {
            return context.CreateCollector(CommandMatcher.QuitStarted);
        }
        
        protected override bool Filter(CommandEntity entity)
        {
            return entity.hasConnectedPeer;
        }
        
        protected override void Execute(List<CommandEntity> entities)
        {
            var activeEntities = _coreEntities.GetEntities();
            
            foreach (var entity in entities)
            {
                LogService.Log("quit command");
                
                try
                {
                    var disconnectedEntityId = FindDisconnectedEntityId(activeEntities, entity);
                    
                    /*
                     * Server: Core entity persists throughout the lifetime of the relay server
                     */
                    _coreEntity = CoreContext.GetEntityWithId(disconnectedEntityId);
                    _coreEntity.isQuitStarted = entity.isQuitStarted;
                }
                catch (NullReferenceException exc)
                {
                    LogService.LogError(exc);
                }
                
                entity.isDestroyed = true;
            }
        }
        
        private long FindDisconnectedEntityId(CoreEntity[] activeEntities, IConnectedPeerEntity entity)
        {
            var disconnectedPeer = entity.connectedPeer.Value;
            
            var disconnectedEntity = activeEntities.SingleOrDefaultBy(coreEntity =>
            {
                var peer = coreEntity.connectedPeer.Value;
                        
                /*
                 * TODO:
                 * Not sure checking with ip and port to retrieve the profile id is the
                 * best and robust solution here as there might be some edge cases that break the functionality!
                 */
                return peer.EndPoint.Address.ToString() == disconnectedPeer.EndPoint.Address.ToString() && 
                       peer.EndPoint.Port == disconnectedPeer.EndPoint.Port;
            });
                    
            return disconnectedEntity.id.Value;
        }
    }
}