using System.ComponentModel.DataAnnotations;

namespace GadgetHub.Api.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
        
        [Required]
        [StringLength(50)]
        public string Brand { get; set; } = string.Empty;
        
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;
        
        [Required]
        [StringLength(50)]
        public string SKU { get; set; } = string.Empty;
        
        public decimal Price { get; set; }
        
        public decimal? OriginalPrice { get; set; }
        
        [StringLength(255)]
        public string ImageUrl { get; set; } = string.Empty;
        
        [Required]
        [StringLength(50)]
        public string Category { get; set; } = string.Empty;
        
        public decimal Rating { get; set; } = 0;
        
        public int ReviewCount { get; set; } = 0;
        
        public int Stock { get; set; } = 0;
        
        public bool IsNew { get; set; } = false;
        
        public bool IsActive { get; set; } = true;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? UpdatedAt { get; set; }
    }
}
