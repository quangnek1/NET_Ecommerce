using NET_Ecommerce.Domain.Abstractions.Entities.Interfaces;

namespace NET_Ecommerce.Domain.Abstractions.Entities
{
	public abstract class EntityBase<TKey> : IEntityBase<TKey>
	{
		public TKey Id { get; set; }
	}
}
