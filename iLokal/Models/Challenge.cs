using System.ComponentModel.DataAnnotations;

namespace iLokal.Models;

public class Challenge
{
    public int ChallengeID { get; set; }

    [Required(ErrorMessage = "Title is required")]
    [StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    // Optional targets: a challenge can aim at a region, a category, both, or neither
    [Display(Name = "Region")]
    public int? RegionID { get; set; }

    [Display(Name = "Category")]
    public int? CategoryID { get; set; }

    // Optional badge awarded when the challenge is completed
    [Display(Name = "Reward Badge")]
    public int? BadgeID { get; set; }

    public Region? Region { get; set; }
    public Category? Category { get; set; }
    public Badge? Badge { get; set; }
    public ICollection<UserChallenge> UserChallenges { get; set; } = new List<UserChallenge>();
}
