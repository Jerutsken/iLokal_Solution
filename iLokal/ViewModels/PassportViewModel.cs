using iLokal.Models;

namespace iLokal.ViewModels;

public class PassportViewModel
{
    public User User { get; set; } = null!;
    public Passport? Passport { get; set; }
    public int TotalRegions { get; set; }
    public List<PassportStamp> Stamps { get; set; } = new();
    public List<Badge> AllBadges { get; set; } = new();
    public HashSet<int> EarnedBadgeIds { get; set; } = new();
    public List<Challenge> Challenges { get; set; } = new();

    // Challenge the user has joined, keyed by ChallengeID
    public Dictionary<int, UserChallenge> Joined { get; set; } = new();
}

public class CheckoutViewModel
{
    public Cart Cart { get; set; } = null!;
    public decimal Total { get; set; }
    public List<Address> Addresses { get; set; } = new();
    public string[] PaymentMethods { get; } = new[] { "Cash on Delivery", "GCash", "Maya", "Credit Card" };
}
