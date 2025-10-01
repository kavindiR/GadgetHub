using System.ComponentModel.DataAnnotations;

namespace GadgetHub.Api.DTOs
{
    public class CreateOrderRequest
    {
        [Required]
        [StringLength(100)]
        public string CustomerName { get; set; } = string.Empty;
        
        [Required]
        [EmailAddress]
        [StringLength(255)]
        public string CustomerEmail { get; set; } = string.Empty;
        
        [Required]
        [StringLength(20)]
        public string CustomerPhone { get; set; } = string.Empty;
        
        [Required]
        [StringLength(500)]
        public string ShippingAddress { get; set; } = string.Empty;
        
        [Required]
        public List<OrderItemRequest> OrderItems { get; set; } = new List<OrderItemRequest>();
    }
    
    public class OrderItemRequest
    {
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
    }
}
