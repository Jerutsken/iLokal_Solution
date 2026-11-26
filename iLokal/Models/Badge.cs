using System.ComponentModel.DataAnnotations;

namespace iLokal.Models;

public class Badge
{
    public int BadgeID { get; set; }

    [Required(ErrorMessage = "Badge name is required")]
    [StringLength(100)]
    [Display(Name = "Badge")]
    public string BadgeName { get; set; } = string.Empty;

    [StringLength(255)]
    public string? Description { get; set; }

    [Range(0, 1000)]
    [Display(Name = "Required Stamps")]
    public int RequiredStamps { get; set; }

    public ICollection<PassportBadge> PassportBadges { get; set; } = new List<PassportBadge>();
    public ICollection<Challenge> Challenges { get; set; } = new List<Challenge>();
}
