using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GadgetHub.Api.Models
{
    public class OrderItem
    {
        [Key]
        public int OrderItemId { get; set; }
        
        [ForeignKey("Order")]
        public int OrderId { get; set; }
        
        [Required]
        [StringLength(50)]
        public string ProductSku { get; set; } = string.Empty;
        
        [Required]
        [StringLength(200)]
        public string ProductName { get; set; } = string.Empty;
        
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
        
        [Range(0.01, double.MaxValue)]
        public decimal UnitPrice { get; set; }
        
        [Range(0.01, double.MaxValue)]
        public decimal TotalPrice { get; set; }
        
        // Navigation Property
        public virtual Order Order { get; set; } = null!;
    }
}
