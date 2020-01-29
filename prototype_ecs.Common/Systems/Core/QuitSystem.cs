using System.Collections.Generic;
using Entitas;

using prototype_config;
using prototype_models;
using prototype_serializers.JSON;

namespace prototype_ecs.Systems.Core
{
    public sealed class QuitSystem : _BaseCoreSystem
    {
        private readonly IGroup<CoreEntity> _quitStarted;
        private readonly Dictionary<HttpHeaderFields, string> _httpHeaders;
        
        public QuitSystem(Contexts contexts) : base(contexts)
        {
            _quitStarted = CoreContext.GetGroup(CoreMatcher.QuitStarted);
            
            _httpHeaders = new Dictionary<HttpHeaderFields, string>
            {
                { HttpHeaderFields.AuthScheme, "Bearer" }
            };
        }
        
        public override void Execute()
        {
            var entities = _quitStarted.GetEntities();
            
            foreach (var entity in entities)
            {
                var lastGameStatePosition = entity.position.Value;
                var actorId = entity.actorId.Value;
                
                var cache = StorageService.CacheStore.GetCache($"{entity.id.Value}");
                
                /*
                 * TODO:
                 * utf8json doesn't parse numbers from string,
                 * should create a custom formatter
                 * or wait till msgpack binary formats are implemented through http/2 messages
                 */
                // var gameStates = JsonSerializer.FromJsonArray<UdpGameStateModel>(cache);
                
                /*
                 * If the player makes no changes on the client before disconnect
                 *
                 * TODO (this will cancel above TODO):
                 * Change could be anything in the future, and not only the position of the player,
                 * So, it would make sense to set a generic flag when/if there's a change regardless of what it is.
                 * This way, perhaps there won't be any need to check with the cache store (redis) and any change
                 * through the ecs systems can trigger and set the flag for this stage.
                 */
                // if (gameStates.IsAllMatchBy(gameState => gameState.Position.ToVector3() == entity.position.Value))
                // {
                    // continue;
                // }
                
                var profileGameStatesJson = JsonSerializer.ToAnyJson(new
                {
                    // entity.Name,
                    ActorsAttributes = new []
                    {
                        new
                        {
                            Id = actorId,
                            ActorTypeId = 1,
                            Name = "Player Actor",
                            GameStateAttributes = new
                            {
                                actorId,
                                
                                lastGameStatePosition.X, 
                                lastGameStatePosition.Y, 
                                lastGameStatePosition.Z
                            }
                        }
                    }
                });
                
                LogService.Log("gameStatesJson: " + profileGameStatesJson);
                
                AuthenticateProfile(entity.socialId.Value);
                
                var urlParams = new Dictionary<string, string>
                {
                    { "id", $"{entity.id.Value}" }
                };
                
                var patchRes = CrudService.RequestStringAsync(
                    $"{ContentApiEndpoints.PROFILES}/:id",
                    profileGameStatesJson,
                    urlParams,
                    HttpMethods.Patch,
                    _httpHeaders
                ).Result;
                
                CrudService.AuthToken = null;
                
                LogService.Log("quit completed!");
            }
        }
        
        public override void Cleanup()
        {
            var entities = _quitStarted.GetEntities();
            
            foreach (var entity in entities)
            {
                entity.isDestroyed = true;
            }
        }
    }
}