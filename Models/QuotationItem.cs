using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GadgetHub.Api.Models
{
    public class QuotationItem
    {
        [Key]
        public int QuotationItemId { get; set; }
        
        [ForeignKey("Quotation")]
        public int QuotationId { get; set; }
        
        [Required]
        [StringLength(50)]
        public string ProductSku { get; set; } = string.Empty;
        
        [Required]
        [StringLength(200)]
        public string ProductName { get; set; } = string.Empty;
        
        [Range(1, int.MaxValue)]
        public int RequestedQuantity { get; set; }
        
        [Range(0, int.MaxValue)]
        public int AvailableQuantity { get; set; }
        
        [Range(0.01, double.MaxValue)]
        public decimal UnitPrice { get; set; }
        
        [Range(0.01, double.MaxValue)]
        public decimal TotalPrice { get; set; }
        
        public bool IsAvailable { get; set; } = false;
        
        public bool IsSelected { get; set; } = false;
        
        [StringLength(500)]
        public string? Notes { get; set; }
        
        // Navigation Property
        public virtual Quotation Quotation { get; set; } = null!;
    }
}
