namespace iLokal.Models;

// Join table: a product can have many labels and a label can tag many products.
// Composite key (ProductID, LabelID) is set in AppDbContext.
public class ProductDiscoveryLabel
{
    public int ProductID { get; set; }
    public int LabelID { get; set; }

    public Product? Product { get; set; }
    public DiscoveryLabel? Label { get; set; }
}
