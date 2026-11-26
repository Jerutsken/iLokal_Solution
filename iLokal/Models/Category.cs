using System.ComponentModel.DataAnnotations;

namespace iLokal.Models;

public class Category
{
    public int CategoryID { get; set; }

    [Required(ErrorMessage = "Category name is required")]
    [StringLength(100)]
    [Display(Name = "Category Name")]
    public string CategoryName { get; set; } = string.Empty;

    public ICollection<Product> Products { get; set; } = new List<Product>();
}
