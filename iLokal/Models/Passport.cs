using System.ComponentModel.DataAnnotations;

namespace iLokal.Models;

// Local Product Passport: one per user (unique index on UserID)
public class Passport
{
    public int PassportID { get; set; }
    public int UserID { get; set; }

    [DataType(DataType.DateTime)]
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    [Display(Name = "Total Stamps")]
    public int TotalStamps { get; set; }

    public User? User { get; set; }
    public ICollection<PassportStamp> PassportStamps { get; set; } = new List<PassportStamp>();
    public ICollection<PassportBadge> PassportBadges { get; set; } = new List<PassportBadge>();
}
