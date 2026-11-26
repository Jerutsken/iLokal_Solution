using System.ComponentModel.DataAnnotations;

namespace iLokal.Models;

public class User
{
    public int UserID { get; set; }

    [Required(ErrorMessage = "Full name is required")]
    [StringLength(150)]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Enter a valid email address")]
    [StringLength(256)]
    public string Email { get; set; } = string.Empty;

    // On the Create form the user types a password here; the controller hashes it before saving
    [Required(ErrorMessage = "Password is required")]
    [StringLength(512, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters")]
    [DataType(DataType.Password)]
    [Display(Name = "Password")]
    public string PasswordHash { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Enter a valid phone number")]
    [StringLength(20)]
    public string? Phone { get; set; }

    [Required]
    [RegularExpression("Customer|Seller|Admin", ErrorMessage = "Role must be Customer, Seller or Admin")]
    [StringLength(20)]
    public string Role { get; set; } = "Customer";

    public ICollection<Seller> Sellers { get; set; } = new List<Seller>();
    public ICollection<Address> Addresses { get; set; } = new List<Address>();
    public ICollection<Cart> Carts { get; set; } = new List<Cart>();
    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public Passport? Passport { get; set; }
}
