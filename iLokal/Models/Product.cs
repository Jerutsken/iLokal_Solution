using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace iLokal.Models;

public class Product
{
    public int ProductID { get; set; }

    [Display(Name = "Seller")]
    public int SellerID { get; set; }

    [Display(Name = "Category")]
    public int CategoryID { get; set; }

    // The region the product comes from (can differ from the seller's own region)
    [Display(Name = "Region")]
    public int RegionID { get; set; }

    [Required(ErrorMessage = "Product name is required")]
    [StringLength(100, ErrorMessage = "Product name cannot exceed 100 characters")]
    [Display(Name = "Product Name")]
    public string ProductName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required")]
    public string Description { get; set; } = string.Empty;

    [Range(0.01, 1000000, ErrorMessage = "Price must be greater than 0")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    [Range(0, 100000, ErrorMessage = "Quantity cannot be negative")]
    [Display(Name = "Stock Quantity")]
    public int StockQuantity { get; set; }

    [Url(ErrorMessage = "Enter a valid URL (starting with http:// or https://)")]
    [StringLength(500)]
    [Display(Name = "Image URL")]
    public string? ImageUrl { get; set; }

    [DataType(DataType.DateTime)]
    [Display(Name = "Listed On")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    [DataType(DataType.DateTime)]
    [Display(Name = "Last Updated")]
    public DateTime? UpdatedAt { get; set; }

    // Derived from StockQuantity, so it is not stored in the database
    [NotMapped]
    public bool IsInStock => StockQuantity > 0;

    public Seller? Seller { get; set; }
    public Category? Category { get; set; }
    public Region? Region { get; set; }
    public ICollection<ProductDiscoveryLabel> ProductDiscoveryLabels { get; set; } = new List<ProductDiscoveryLabel>();
}
