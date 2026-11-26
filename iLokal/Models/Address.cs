using System.ComponentModel.DataAnnotations;

namespace iLokal.Models;

public class Address
{
    public int AddressID { get; set; }

    [Display(Name = "User")]
    public int UserID { get; set; }

    [Display(Name = "Region")]
    public int RegionID { get; set; }

    [Required(ErrorMessage = "Street address is required")]
    [StringLength(200)]
    [Display(Name = "Street Address")]
    public string StreetAddress { get; set; } = string.Empty;

    [Required(ErrorMessage = "City is required")]
    [StringLength(100)]
    public string City { get; set; } = string.Empty;

    [Required(ErrorMessage = "Postal code is required")]
    [StringLength(10)]
    [Display(Name = "Postal Code")]
    public string PostalCode { get; set; } = string.Empty;

    public User? User { get; set; }
    public Region? Region { get; set; }
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
