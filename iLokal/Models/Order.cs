using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace iLokal.Models;

public class Order
{
    public int OrderID { get; set; }

    [Display(Name = "User")]
    public int UserID { get; set; }

    [Display(Name = "Ship To")]
    public int AddressID { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Order Date")]
    public DateTime OrderDate { get; set; } = DateTime.Now;

    [Required]
    [StringLength(30)]
    [Display(Name = "Order Status")]
    public string OrderStatus { get; set; } = "Pending";

    [Range(0, 10000000)]
    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Total Amount")]
    public decimal TotalAmount { get; set; }

    public User? User { get; set; }
    public Address? Address { get; set; }
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
