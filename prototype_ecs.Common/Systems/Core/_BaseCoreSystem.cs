using System;
using Entitas;

using prototype_config;
using prototype_models;
using prototype_models.Interfaces;
using prototype_serializers.Interfaces;
using prototype_serializers.JSON;
using prototype_services.Interfaces;

namespace prototype_ecs.Systems.Core
{
    public abstract class _BaseCoreSystem : IInitializeSystem, IExecuteSystem, ICleanupSystem
    {
        protected readonly Contexts Contexts;
        protected readonly CoreContext CoreContext;

        protected ILogService LogService;
        protected IRelayService RelayService;
        protected ICrudService CrudService;
        protected IStorageService StorageService;
        
        protected int SyncCount;
        protected bool PlayerIdle;

#if UNITY
        protected IViewService ViewService;
#endif

        protected _BaseCoreSystem(Contexts contexts)
        {
            Contexts = contexts;
            CoreContext = contexts.core;
        }

        public virtual void Initialize()
        {
            LogService = CoreContext.logService.Instance;
            StorageService = CoreContext.storageService.Instance;
            
#if UNITY // Client
            ViewService = CoreContext.viewService.Instance;
#elif NETCOREAPP // Relay Server
            RelayService = CoreContext.relayService.Instance;
            CrudService = CoreContext.crudService.Instance;
#endif
            
            LogService.LogScope = this;
        }
        
        public abstract void Execute();
        public abstract void Cleanup();

#if NETCOREAPP
        protected void SetStates<TSerializer, TModel>(
            CoreEntity currentPeerEntity,
            CoreEntity[] entities,
            PacketTypes packetType,
            ActionTypes actionType,
            params object[] states
        )
            where TSerializer : IModelSerializer, new()
            where TModel : IModel
        {
            PlayerIdle = true;
            
            RelayService.ResetDataWriter();
            
            RelayService.WriteStates((int) packetType); // 4 bytes
            
            var isReadyToSerialize = false;
            var nonLocalPeerEntityCount = 0;
            var nonLocalPeersTotalCount = 0;
            
            if (actionType == ActionTypes.Spawn)
            {
                /*
                 * NOTE:
                 * In order to inform relay server that how many players are already spawned on each peer/client,
                 * so that server can know on new spawns how many remaining non-local players need to serialize
                 * to send to client in one packet, the relay server needs to keep total count of the number of
                 * already spawned non-local players in a separate variable and compare/match that number
                 * on each inner loop with non local peer entities count to check if the packet is ready to be
                 * serialized or rather wait for the rest of the non local peers and then serialize all in one packet.
                 * 
                 * TODO:
                 * Should investigate whether "nonLocalPeersCount" needs to be stored in a Redis Cache
                 * for further data persistence requirements or not.
                 */
                nonLocalPeersTotalCount = entities.FilterBy(entity =>
                    entity.id.Value != currentPeerEntity.id.Value &&
                    !entity.isIdle
                ).Length;
            }
            
            /*
             * TODO:
             * Should decide whether to separate the non-local entities systems from the local ones
             * so that their behaviours and actions won't conflict with each other and it's more manageable to
             * maintain separate flows of controls.
             *
             * Doing so, also presumably alleviate the issue of conflicting
             * spawn and move entities actions (different action types).
             *
             * Or, separate functionality into two systems or two loops in each respective system:
             * - one for writing/setting the states and,
             * - one for sending the packet
             */
            foreach (var entity in entities)
            {
                entity.isLocal = entity.id.Value == currentPeerEntity.id.Value;
                
                if (entity.isIdle || entity.isLocal) continue;
                
                PlayerIdle = false;
                
                switch (actionType)
                {
                    case ActionTypes.Spawn:
                        nonLocalPeerEntityCount++;
                        
                        isReadyToSerialize = nonLocalPeerEntityCount == nonLocalPeersTotalCount;
                        
                        /*
                         * NOTE:
                         * position is set here as it needs to apply for only non-local entities
                         * and so local entity's position will not replace non local entities' positions
                         *
                         * Also, the current non-local entity's position on spawn should depend on
                         * whether the entity's position state changed or not, if changed before quitting
                         * then it has to take the current modified position state from the entity pool
                         * than preloading from zero state as it's not yet persisted. However, the problem
                         * is if the relay server crash the current entity's modified state will not restore
                         * as it's not persisted anywhere.
                         *
                         * TODO:
                         * So, according to above there has to be a fail-safe procedure considered
                         * on relay server crash scenario which persists latest live game states of the
                         * relevant entity from the entity pool when:
                         * 
                         * - relay server crash (not sure if it's feasible in all scenarios)
                         * - player modifies its entity's state (direct Redis cache is the fastest option,
                         * however, invoking Redis functions in real-time on every change can cause latency spike)
                         */
                        var spawnPosition = entity.hasPosition 
                            ? entity.position.Value
                            : entity.spawnPosition.Value;
                        
                        var positionStates = new UdpPreloadPositionModel
                        {
                            X = spawnPosition.X, 
                            Y = spawnPosition.Y, 
                            Z = spawnPosition.Z
                        };
                        
                        states = new object[] { positionStates };
                        
                        LogService.Log($"isReadyToSerialize: {isReadyToSerialize}");
                        break;
                    case ActionTypes.Move:
                        isReadyToSerialize = true;
                        break;
                    case ActionTypes.Idle:
                        break;
                    default:
                        throw new ArgumentOutOfRangeException(nameof(actionType), actionType, null);
                }
                
                RelayService.WriteStates<TSerializer, TModel>(
                    isReadyToSerialize,
                    
                    /*
                     * Base Packet
                     */
                    (int) actionType, // 4 bytes
                    (int) GetObjectType(entity), // 4 bytes
                    entity.id.Value, // 8 bytes
                    entity.isLocal, // 1 byte
                    
                    /*
                     * Actor Packet
                     */
                    entity.actorId.Value, // 4 bytes
                    
                    /*
                     * T Packet
                     */
                    states
                );
            }
        }
        
        protected void SendPacket(
            bool isPreload,
            CoreEntity currentPeerEntity,
            CoreEntity[] entities,
            PacketTypes packetType
            // ActionTypes actionType,
            // params object[] states
        ) 
        {
             var deliveryMethod = isPreload ? RelayService.ReliableOrderedDelivery : RelayService.SequencedDelivery; // 3 bytes
             var headerSize = deliveryMethod.GetSize() - 1; // header size is 3 bytes
             var dataWriter = RelayService.DataWriter;
             var connectedPeer = RelayService.GetNetPeer(currentPeerEntity.connectedPeer.Value);
             
             if (PlayerIdle || SyncCount >= entities.Length) return;
             
             LogService.Log(
//                $"{(IsSerialized ? "" : "Un-")}Serialized " + 
                $"##### {packetType} RawDataSize: {dataWriter.Length + headerSize}"
             );
             
             connectedPeer.Send(dataWriter, deliveryMethod); 
             SyncCount++;
        }

//         protected void SyncWithConnectedPeer<TSerializer, TModel>(
//             bool isPreload,
//             CoreEntity currentPeerEntity,
//             CoreEntity[] entities,
//             PacketTypes packetType, 
//             ActionTypes actionType,
//             params object[] states
//         )
//             where TSerializer : IModelSerializer, new()
//             where TModel : IModel
//         {
//             /*
//              * TODO:
//              * Most of this functionality should relocate to Relay Service
//              */
//             
//             var deliveryMethod = isPreload ? RelayService.ReliableOrderedDelivery : RelayService.SequencedDelivery; // 3 bytes
//             var headerSize = deliveryMethod.GetSize() - 1; // header size is 3 bytes
//             var dataWriter = RelayService.DataWriter;
//             var connectedPeer = RelayService.GetNetPeer(currentPeerEntity.connectedPeer.Value);
//             
//             PlayerIdle = true;
//             
//             RelayService.ResetDataWriter();
//             
//             RelayService.WriteStates((int) packetType); // 4 bytes
//             
//             switch (packetType)
//             {
//                 case PacketTypes.GameStates:
//                 case PacketTypes.Positions:
//                     SetStates<TSerializer, TModel>(
//                         currentPeerEntity, 
//                         entities, 
//                         packetType, 
//                         actionType, 
//                         states
//                     );
//                     break;
//                 case PacketTypes.Profile:
//                 case PacketTypes.GameState:
//                 case PacketTypes.Position:
//                     throw new ArgumentOutOfRangeException(nameof(packetType), packetType, "This packet is only for receiving from clients");
//                 default:
//                     throw new ArgumentOutOfRangeException(nameof(packetType), packetType, null);
//             }
//             
//             if (PlayerIdle || SyncCount >= entities.Length) return;
//             
//             LogService.Log($"_playerIdle: {PlayerIdle}");
//             LogService.Log($"_syncCount: {SyncCount}");
//             LogService.Log($"entities: {entities.Length}");
//             
//             LogService.Log(
// //                $"{(IsSerialized ? "" : "Un-")}Serialized " + 
//                 $"##### {packetType} RawDataSize: {dataWriter.Length + headerSize}"
//             );
//             
//             connectedPeer.Send(dataWriter, deliveryMethod);
//             SyncCount++;
//         }
        
        // protected void SetStates<TSerializer, TModel>(
        //     CoreEntity currentPeerEntity,
        //     CoreEntity[] entities,
        //     PacketTypes packetType, 
        //     ActionTypes actionType, 
        //     params object[] states
        // )
        //     where TSerializer : IModelSerializer, new() 
        //     where TModel : IModel
        // {
        //     var isReadyToSerialize = false;
        //     var nonLocalPeerEntityCount = 0;
        //     var nonLocalPeersTotalCount = 0;
        //     
        //     if (actionType == ActionTypes.Spawn)
        //     {
        //         /*
        //          * NOTE:
        //          * In order to inform relay server that how many players are already spawned on each peer/client,
        //          * so that server can know on new spawns how many remaining non-local players need to serialize
        //          * to send to client in one packet, the relay server needs to keep total count of the number of
        //          * already spawned non-local players in a separate variable and compare/match that number
        //          * on each inner loop with non local peer entities count to check if the packet is ready to be
        //          * serialized or rather wait for the rest of the non local peers and then serialize all in one packet.
        //          * 
        //          * TODO:
        //          * Should investigate whether "nonLocalPeersCount" needs to be stored in a Redis Cache
        //          * for further data persistence requirements or not.
        //          */
        //         nonLocalPeersTotalCount = entities.FilterBy(entity => 
        //             entity.id.Value != currentPeerEntity.id.Value && 
        //             !entity.isIdle
        //         ).Length;
        //     }
        //     
        //     /*
        //      * TODO:
        //      * Should decide whether to separate the non-local entities systems from the local ones
        //      * so that their behaviours and actions won't conflict with each other and it's more manageable to
        //      * maintain separate flows of controls.
        //      *
        //      * Doing so, also presumably alleviate the issue of conflicting
        //      * spawn and move entities actions (different action types).
        //      *
        //      * Or, separate functionality into two systems or two loops in each respective system:
        //      * - one for writing/setting the states and,
        //      * - one for sending the packet
        //      */
        //     foreach (var entity in entities)
        //     {
        //         entity.isLocal = entity.id.Value == currentPeerEntity.id.Value;
        //         
        //         LogService.Log($"actionType: {actionType}");
        //         
        //         if (entity.isIdle || 
        //             entity.isLocal || 
        //             /*
        //              * NOTE: Temporary as to avoid conflicting with move actions
        //              * TODO:
        //              * This should be revisited on refactoring to retrofit the implementation for ECS Architecture
        //              */
        //             entity.isMoveStarted && actionType == ActionTypes.Spawn
        //             ) continue;
        //         
        //         PlayerIdle = false;
        //         
        //         switch (actionType)
        //         {
        //             case ActionTypes.Spawn:
        //                 // entity.isSpawnCompleted = false;
        //                 
        //                 nonLocalPeerEntityCount++;
        //                 
        //                 isReadyToSerialize = nonLocalPeerEntityCount == nonLocalPeersTotalCount;
        //                 
        //                 LogService.Log($"isReadyToSerialize: {isReadyToSerialize}");
        //                 break;
        //             case ActionTypes.Move:
        //                 isReadyToSerialize = true;
        //                 
        //                 LogService.Log($"packetType: {packetType}");
        //                 LogService.Log($"actionType: {actionType}");
        //                 break;
        //             case ActionTypes.Idle:
        //                 break;
        //             default:
        //                 throw new ArgumentOutOfRangeException(nameof(actionType), actionType, null);
        //         }
        //         
        //         RelayService.WriteStates<TSerializer, TModel>(
        //             isReadyToSerialize,
        //             
        //             /*
        //              * Base Packet
        //              */
        //             (int) actionType, // 4 bytes
        //             (int) GetObjectType(entity), // 4 bytes
        //             entity.id.Value, // 8 bytes
        //             entity.isLocal, // 1 byte
        //             
        //             /*
        //              * Actor Packet
        //              */
        //             entity.actorId.Value, // 4 bytes
        //             
        //             /*
        //              * T Packet
        //              */
        //             states
        //         );
        //     }
        // }
        
        protected void SendPacket<TSerializer, TModel>(
            CoreEntity entity, 
            PacketTypes packetType, 
            ActionTypes actionType, 
            params object[] states
        )
            where TSerializer : IModelSerializer, new() 
            where TModel : IModel
        {
            RelayService.SendPacket<TSerializer, TModel>(
                packetType, // 4 bytes
                
                /*
                 * Base Packet
                 */
                actionType, // 4 bytes
                GetObjectType(entity), // 4 bytes
                entity.id.Value, // 8 bytes
                entity.isLocal, // 1 byte
                
                /*
                 * Actor Packet
                 */
                entity.actorId.Value, // 4 bytes
                
                /*
                 * T Packet
                 */
                states
            );
        }
        
        protected void AuthenticateProfile(string profileSocialId)
        {
            /*
             * TODO:
             * Figure out a way to generate a more secure password
             *
             * Note:
             * Could generating one-time password be a good solution in this scenario,
             * as passwords are currently always generated using
             * some already known components (social id, auth endpoint, ...)
             * However, one-time passwords are quite random and can only work per login sessions
             */
            var password = $"{profileSocialId}/{ContentApiEndpoints.AUTH}".ConvertToSecureToken();
            
            var profile = new ProfileModel
            {
                SocialId = profileSocialId,
                Password = password
            };
            
            var reqData = JsonSerializer.ToJson(profile, new[]
            {
                "action_type", 
                "object_type", 
                "id", 
                "is_local"
            });
            
            var authRes = CrudService.RequestStringAsync(
                ContentApiEndpoints.AUTH,
                reqData
            ).Result;
            
            CrudService.AuthToken = authRes != null 
                ? JsonSerializer.FromJson<ProfileModel>(authRes)?.AuthToken
                : null;
        }
        
        // ReSharper disable once SuggestBaseTypeForParameter
        private static ObjectTypes GetObjectType(CoreEntity entity)
        {
            return entity.isEnemy 
                ? ObjectTypes.Enemy 
                : ObjectTypes.Player;
        }
#endif
    }
}