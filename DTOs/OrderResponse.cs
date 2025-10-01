using GadgetHub.Api.Models;

namespace GadgetHub.Api.DTOs
{
    public class OrderResponse
    {
        public int OrderId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerEmail { get; set; } = string.Empty;
        public string CustomerPhone { get; set; } = string.Empty;
        public string ShippingAddress { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public OrderStatus Status { get; set; }
        public string? SelectedDistributor { get; set; }
        public DateTime? EstimatedDeliveryDate { get; set; }
        
        public List<OrderItemResponse> OrderItems { get; set; } = new List<OrderItemResponse>();
        public List<QuotationResponse> Quotations { get; set; } = new List<QuotationResponse>();
    }
    
    public class OrderItemResponse
    {
        public int OrderItemId { get; set; }
        public string ProductSku { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
    }
    
    public class QuotationResponse
    {
        public int QuotationId { get; set; }
        public string DistributorName { get; set; } = string.Empty;
        public decimal TotalPrice { get; set; }
        public DateTime QuotationDate { get; set; }
        public int EstimatedDeliveryDays { get; set; }
        public bool IsSelected { get; set; }
        public QuotationStatus Status { get; set; }
        
        public List<QuotationItemResponse> QuotationItems { get; set; } = new List<QuotationItemResponse>();
    }
    
    public class QuotationItemResponse
    {
        public int QuotationItemId { get; set; }
        public string ProductSku { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int RequestedQuantity { get; set; }
        public int AvailableQuantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
        public bool IsAvailable { get; set; }
        public bool IsSelected { get; set; }
        public string? Notes { get; set; }
    }
}
