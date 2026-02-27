namespace NET_Ecommerce.Domain.Abstractions.Entities.Interfaces
{
	public interface IDateTracking
	{
		DateTimeOffset CreatedDate { get; set; }
		DateTimeOffset? LastModifiedDate { get; set; }
	}
}
