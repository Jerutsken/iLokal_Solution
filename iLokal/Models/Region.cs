using System.ComponentModel.DataAnnotations;

namespace iLokal.Models;

public class Region
{
    public int RegionID { get; set; }

    [Required(ErrorMessage = "Region name is required")]
    [StringLength(100)]
    [Display(Name = "Region Name")]
    public string RegionName { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Division is required")]
    [StringLength(50)]
    public string Division { get; set; } = string.Empty;

    public ICollection<Seller> Sellers { get; set; } = new List<Seller>();
    public ICollection<Product> Products { get; set; } = new List<Product>();
    public ICollection<Address> Addresses { get; set; } = new List<Address>();
}
