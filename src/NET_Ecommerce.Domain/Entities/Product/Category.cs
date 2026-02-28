using NET_Ecommerce.Domain.Abstractions.Entities;

namespace NET_Ecommerce.Domain.Entities.Order.Product
{
	public class Category :EntityBase<int>
	{
		public string Name { get; set; } = null!;
		public string Description { get; set; } = null!;
		List<Product> Products { get; set; } = new List<Product>();	
	}
}
