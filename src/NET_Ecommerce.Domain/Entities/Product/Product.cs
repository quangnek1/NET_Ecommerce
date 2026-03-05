using System.ComponentModel.DataAnnotations;
using NET_Ecommerce.Domain.Abstractions.Entities;

namespace NET_Ecommerce.Domain.Entities.Product
{
    public class Product : EntityAuditBase<Guid>
    {
        [Required] 
        [StringLength(250)] 
        public string Name { get; set; }
        [StringLength(250)] 
        public string? SeoTitle { get; set; }
        [StringLength(250)] 
        public string? Description { get; set; }
        public string? Detail { get; set; }
        public int? Warranty { get; set; }
        public int? ViewCout { get; set; }
        
        
        public int CategoryId { get; set; }
        public Category Category { get; set; }
        
        public int BrandId { get; set; }
        public Brand Brand { get; set; }
        
        public int SupplierId { get; set; }
        public Supplier Supplier { get; set; }
    }
}