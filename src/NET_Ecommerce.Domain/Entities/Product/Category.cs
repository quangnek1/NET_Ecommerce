using System.ComponentModel.DataAnnotations;
using NET_Ecommerce.Domain.Abstractions.Entities;

namespace NET_Ecommerce.Domain.Entities.Product
{
    public class Category : EntityBase<int>
    {
        [Required] [StringLength(250)] public string Name { get; set; }
        [StringLength(250)] public string? SeoTitle { get; set; }
        public int? Sort { get; set; }
        public int? ParrentId { get; set; }
        [StringLength(250)] public string? Slug { get; set; }
        [StringLength(250)] public string? Image { get; set; }
        [StringLength(250)] public string? Description { get; set; }
        [StringLength(500)] public string? MetaKeyWords { get; set; }
        [StringLength(500)] public string? MetaDescription { get; set; }
        List<Product> Products { get; set; } = new List<Product>();
    }
}