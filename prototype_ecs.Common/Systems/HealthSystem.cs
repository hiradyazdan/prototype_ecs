using System.Collections.Generic;
using Entitas;

namespace prototype_ecs.Systems
{
	public sealed class HealthSystem : ReactiveSystem<CoreEntity> {

		public HealthSystem (Contexts contexts) : base(contexts.core) 
		{
		}
		
		protected override ICollector<CoreEntity> GetTrigger(IContext<CoreEntity> context) 
		{
			return context.CreateCollector(CoreMatcher.Health);
		}
		
		protected override bool Filter(CoreEntity entity) 
		{
			return entity.hasHealth;
		}

		protected override void Execute(List<CoreEntity> entities) 
		{
			foreach (var entity in entities)
			{
				if (entity.health.Value <= 0)
				{
					entity.isDestroyed = true;
				}
			}
		}
	}
}
