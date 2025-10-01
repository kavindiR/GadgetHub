using System.ComponentModel.DataAnnotations;

namespace GadgetHub.Api.Models
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }
        
        // Foreign key to User
        public int? UserId { get; set; }
        
        [Required]
        [StringLength(100)]
        public string CustomerName { get; set; } = string.Empty;
        
        [Required]
        [EmailAddress]
        [StringLength(255)]
        public string CustomerEmail { get; set; } = string.Empty;
        
        [StringLength(20)]
        public string CustomerPhone { get; set; } = string.Empty;
        
        [StringLength(500)]
        public string ShippingAddress { get; set; } = string.Empty;
        
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        
        public decimal TotalAmount { get; set; }
        
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        
        [StringLength(100)]
        public string? SelectedDistributor { get; set; }
        
        public DateTime? EstimatedDeliveryDate { get; set; }
        
        // Navigation Properties
        public virtual User? User { get; set; }
        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        public virtual ICollection<Quotation> Quotations { get; set; } = new List<Quotation>();
    }
    
    public enum OrderStatus
    {
        Pending,
        QuotationRequested,
        QuotationReceived,
        OrderPlaced,
        Processing,
        Completed,
        Shipped,
        Delivered,
        Cancelled
    }
}
