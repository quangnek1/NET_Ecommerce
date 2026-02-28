using NET_Ecommerce.Domain.Abstractions.Entities;

namespace NET_Ecommerce.Domain.Entities.Order
{
	public class OrderDetail : EntityAuditBase<int>
	{
		public int Quantity { get; set; }
		public decimal UnitPrice { get; set; }
		public decimal TotalPrice => Quantity * UnitPrice;
		public int OrderId { get; set; }
		public Order Order { get; set; }
		public int ProductId { get; set; }
		public Product Product { get; set; } = null!;
	}
}
