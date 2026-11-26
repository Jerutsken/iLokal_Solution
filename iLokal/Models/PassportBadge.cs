namespace iLokal.Models;

public class PassportBadge
{
    public int PassportBadgeID { get; set; }
    public int PassportID { get; set; }
    public int BadgeID { get; set; }
    public DateTime DateEarned { get; set; } = DateTime.Now;

    public Passport? Passport { get; set; }
    public Badge? Badge { get; set; }
}
