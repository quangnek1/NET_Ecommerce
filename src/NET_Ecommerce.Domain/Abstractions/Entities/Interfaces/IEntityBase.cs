namespace NET_Ecommerce.Domain.Abstractions.Entities.Interfaces
{
	public interface IEntityBase<T>
	{
		T Id { get; set; }
	}
}
