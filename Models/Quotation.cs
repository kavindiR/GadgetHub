using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GadgetHub.Api.Models
{
    public class Quotation
    {
        [Key]
        public int QuotationId { get; set; }
        
        [ForeignKey("Order")]
        public int OrderId { get; set; }
        
        [Required]
        [StringLength(100)]
        public string DistributorName { get; set; } = string.Empty;
        
        public decimal TotalPrice { get; set; }
        
        public DateTime QuotationDate { get; set; } = DateTime.UtcNow;
        
        public int EstimatedDeliveryDays { get; set; }
        
        public bool IsSelected { get; set; } = false;
        
        public QuotationStatus Status { get; set; } = QuotationStatus.Pending;
        
        // Navigation Properties
        public virtual Order Order { get; set; } = null!;
        public virtual ICollection<QuotationItem> QuotationItems { get; set; } = new List<QuotationItem>();
    }
    
    public enum QuotationStatus
    {
        Pending,
        Received,
        Selected,
        Rejected,
        Expired
    }
}
