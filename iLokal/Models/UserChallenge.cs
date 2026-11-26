using System.ComponentModel.DataAnnotations;

namespace iLokal.Models;

public class UserChallenge
{
    public int UserChallengeID { get; set; }
    public int UserID { get; set; }
    public int ChallengeID { get; set; }

    // InProgress or Completed
    [Required]
    [StringLength(20)]
    public string Status { get; set; } = "InProgress";

    public DateTime? CompletedAt { get; set; }

    public User? User { get; set; }
    public Challenge? Challenge { get; set; }
}
