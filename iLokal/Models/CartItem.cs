using System.ComponentModel.DataAnnotations;

namespace iLokal.Models;

public class CartItem
{
    public int CartItemID { get; set; }
    public int CartID { get; set; }
    public int ProductID { get; set; }

    [Range(1, 10000)]
    public int Quantity { get; set; } = 1;

    public Cart? Cart { get; set; }
    public Product? Product { get; set; }
}
