using NET_Ecommerce.Domain.Abstractions.Entities;

namespace NET_Ecommerce.Domain.Entities.Order
{
	public class Product : EntityAuditBase<int>
	{
		public string Name { get; set; } = null!;
		public string Description { get; set; } = null!;
		public decimal Price { get; set; }
		public int StockQuantity { get; set; }
		public int CategoryId { get; set; }
		public Category Category { get; set; } = null!;
	}
}
