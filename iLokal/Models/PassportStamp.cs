using System.ComponentModel.DataAnnotations;

namespace iLokal.Models;

// A stamp is earned by buying a product from a region. The (ProductID, RegionID) pair is a composite
// foreign key to Product's alternate key, so the stamp region always matches the product's region.
public class PassportStamp
{
    [Key]
    public int StampID { get; set; }
    public int PassportID { get; set; }
    public int RegionID { get; set; }
    public int ProductID { get; set; }
    public DateTime DateCollected { get; set; } = DateTime.Now;

    public Passport? Passport { get; set; }
    public Region? Region { get; set; }
    public Product? Product { get; set; }
}
