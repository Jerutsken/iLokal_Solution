using System.ComponentModel.DataAnnotations;

namespace iLokal.Models;

public class Seller
{
    public int SellerID { get; set; }

    // The user who owns this seller account. Not unique: one user can run several seller accounts.
    [Display(Name = "Owner (User)")]
    public int UserID { get; set; }

    [Display(Name = "Region")]
    public int RegionID { get; set; }

    [Required(ErrorMessage = "Business name is required")]
    [StringLength(150)]
    [Display(Name = "Business Name")]
    public string BusinessName { get; set; } = string.Empty;

    [StringLength(255)]
    [Display(Name = "Contact Info")]
    public string? ContactInfo { get; set; }

    [Required]
    [RegularExpression("Pending|Verified|Rejected", ErrorMessage = "Status must be Pending, Verified or Rejected")]
    [Display(Name = "Verification Status")]
    public string VerificationStatus { get; set; } = "Pending";

    public User? User { get; set; }
    public Region? Region { get; set; }
    public ICollection<Product> Products { get; set; } = new List<Product>();
}
