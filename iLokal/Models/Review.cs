using System.ComponentModel.DataAnnotations;

namespace iLokal.Models;

// One review per purchased OrderItem (unique index on OrderItemID)
public class Review
{
    public int ReviewID { get; set; }
    public int OrderItemID { get; set; }
    public int UserID { get; set; }
    public int ProductID { get; set; }

    [Range(1, 5, ErrorMessage = "Rating must be from 1 to 5")]
    public int Rating { get; set; } = 5;

    [StringLength(1000)]
    public string? Comment { get; set; }

    [DataType(DataType.DateTime)]
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public OrderItem? OrderItem { get; set; }
    public User? User { get; set; }
    public Product? Product { get; set; }
}
