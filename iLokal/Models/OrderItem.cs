using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace iLokal.Models;

public class OrderItem
{
    public int OrderItemID { get; set; }
    public int OrderID { get; set; }
    public int ProductID { get; set; }

    [Range(1, 10000)]
    public int Quantity { get; set; }

    // Price at the time of purchase, so later price changes do not alter past orders
    [Range(0.01, 1000000)]
    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }

    public Order? Order { get; set; }
    public Product? Product { get; set; }

    // Zero or one review per purchased item
    public Review? Review { get; set; }
}
