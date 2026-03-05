using NET_Ecommerce.Domain.Abstractions.Entities;
using NET_Ecommerce.Domain.Entities.Product;

namespace NET_Ecommerce.Domain.Entities.Order
{
	public class Order : EntityAuditBase<int>
	{
		public int CustomerId { get; set; }
		public UserId UserId { get; set; } = null!;
		public DateTime OrderDate { get; set; }
		public decimal TotalAmount { get; set; }
		public List<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();

	}
}
