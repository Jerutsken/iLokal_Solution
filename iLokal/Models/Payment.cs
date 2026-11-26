using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace iLokal.Models;

public class Payment
{
    public int PaymentID { get; set; }
    public int OrderID { get; set; }

    [Required]
    [StringLength(50)]
    [Display(Name = "Payment Method")]
    public string PaymentMethod { get; set; } = string.Empty;

    [Range(0, 10000000)]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    [Required]
    [StringLength(30)]
    [Display(Name = "Payment Status")]
    public string PaymentStatus { get; set; } = "Pending";

    [DataType(DataType.DateTime)]
    [Display(Name = "Paid At")]
    public DateTime? PaidAt { get; set; }

    public Order? Order { get; set; }
}
