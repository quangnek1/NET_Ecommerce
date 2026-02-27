using NET_Ecommerce.Domain.Abstractions.Entities.Interfaces;

namespace NET_Ecommerce.Domain.Abstractions.Entities
{
	public abstract class EntityAuditBase<T> : EntityBase<T>, IAuditable
	{
		public DateTimeOffset CreatedDate { get; set; }
		public DateTimeOffset? LastModifiedDate { get; set; }
	}
}
