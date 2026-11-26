using System.ComponentModel.DataAnnotations;

namespace iLokal.Models;

public class Cart
{
    public int CartID { get; set; }

    [Display(Name = "User")]
    public int UserID { get; set; }

    [DataType(DataType.DateTime)]
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Active = the cart being filled. CheckedOut = turned into an order.
    // A filtered unique index (see AppDbContext) allows only one Active cart per user.
    [Required]
    [RegularExpression("Active|CheckedOut", ErrorMessage = "Status must be Active or CheckedOut")]
    [StringLength(20)]
    public string Status { get; set; } = "Active";

    public User? User { get; set; }
    public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
}
