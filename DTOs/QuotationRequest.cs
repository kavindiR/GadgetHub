using System.ComponentModel.DataAnnotations;

namespace GadgetHub.Api.DTOs
{
    /// <summary>
    /// Request sent to distributors for quotation
    /// </summary>
    public class QuotationRequest
    {
        [Required]
        public int OrderId { get; set; }
        
        [Required]
        public string CustomerEmail { get; set; } = string.Empty;
        
        [Required]
        public string ShippingAddress { get; set; } = string.Empty;
        
        [Required]
        public List<QuotationItemRequest> Items { get; set; } = new List<QuotationItemRequest>();
    }
    
    public class QuotationItemRequest
    {
        [Required]
        public string ProductSku { get; set; } = string.Empty;
        
        [Required]
        public string ProductName { get; set; } = string.Empty;
        
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
    }
    
    /// <summary>
    /// Response received from distributors
    /// </summary>
    public class DistributorQuotationResponse
    {
        public string DistributorName { get; set; } = string.Empty;
        public int OrderId { get; set; }
        public decimal TotalPrice { get; set; }
        public int EstimatedDeliveryDays { get; set; }
        public DateTime QuotationDate { get; set; } = DateTime.UtcNow;
        
        public List<DistributorQuotationItem> Items { get; set; } = new List<DistributorQuotationItem>();
    }
    
    public class DistributorQuotationItem
    {
        public string ProductSku { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int RequestedQuantity { get; set; }
        public int AvailableQuantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
        public bool IsAvailable { get; set; }
        public string? Notes { get; set; }
    }
}
