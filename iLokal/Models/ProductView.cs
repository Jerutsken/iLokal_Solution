using System.ComponentModel.DataAnnotations;

namespace iLokal.Models;

// One row each time a product's Details page is opened (UserID is null for guests)
public class ProductView
{
    [Key]
    public int ViewID { get; set; }
    public int ProductID { get; set; }
    public int? UserID { get; set; }
    public DateTime ViewedAt { get; set; } = DateTime.Now;

    public Product? Product { get; set; }
    public User? User { get; set; }
}
