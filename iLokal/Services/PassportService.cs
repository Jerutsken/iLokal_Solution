using Microsoft.EntityFrameworkCore;
using iLokal.Data;
using iLokal.Models;

namespace iLokal.Services;

// Local Product Passport rules:
//  - Buying a product from a region gives the buyer one stamp for that region (first purchase only).
//  - Badges that are not tied to a challenge are earned automatically when TotalStamps reaches RequiredStamps.
//  - A joined challenge completes when its Region/Category target has been purchased
//    (a challenge with no target completes at the reward badge's RequiredStamps). Completing it awards its badge.
public static class PassportService
{
    public static async Task<Passport> GetOrCreatePassportAsync(AppDbContext db, int userId)
    {
        var passport = await db.Passports.FirstOrDefaultAsync(p => p.UserID == userId);
        if (passport == null)
        {
            passport = new Passport { UserID = userId, CreatedAt = DateTime.Now };
            db.Passports.Add(passport);
            await db.SaveChangesAsync();
        }
        return passport;
    }

    // Call after an order has been saved
    public static async Task StampAndAwardAsync(AppDbContext db, int userId, IEnumerable<Product> purchased)
    {
        var passport = await GetOrCreatePassportAsync(db, userId);

        var stampedRegions = new HashSet<int>(
            await db.PassportStamps
                .Where(s => s.PassportID == passport.PassportID)
                .Select(s => s.RegionID)
                .ToListAsync());

        foreach (var product in purchased)
        {
            // HashSet.Add returns true only the first time, so a region is stamped once
            if (stampedRegions.Add(product.RegionID))
            {
                db.PassportStamps.Add(new PassportStamp
                {
                    PassportID = passport.PassportID,
                    RegionID = product.RegionID,
                    ProductID = product.ProductID,
                    DateCollected = DateTime.Now
                });
            }
        }

        passport.TotalStamps = stampedRegions.Count;
        await db.SaveChangesAsync();

        await EvaluateAsync(db, userId);
    }

    // Awards badges and completes challenges. Safe to call repeatedly.
    public static async Task EvaluateAsync(AppDbContext db, int userId)
    {
        var passport = await db.Passports.FirstOrDefaultAsync(p => p.UserID == userId);
        if (passport == null) return;

        var earned = new HashSet<int>(
            await db.PassportBadges
                .Where(b => b.PassportID == passport.PassportID)
                .Select(b => b.BadgeID)
                .ToListAsync());

        // 1. Stamp-based badges (only badges that are not a challenge reward)
        var autoBadges = await db.Badges
            .Where(b => b.RequiredStamps <= passport.TotalStamps && !db.Challenges.Any(c => c.BadgeID == b.BadgeID))
            .ToListAsync();
        foreach (var badge in autoBadges)
        {
            if (earned.Add(badge.BadgeID))
            {
                db.PassportBadges.Add(new PassportBadge { PassportID = passport.PassportID, BadgeID = badge.BadgeID, DateEarned = DateTime.Now });
            }
        }

        // 2. Challenges the user has joined and not finished yet
        var open = await db.UserChallenges
            .Include(uc => uc.Challenge).ThenInclude(c => c!.Badge)
            .Where(uc => uc.UserID == userId && uc.Status != "Completed")
            .ToListAsync();

        if (open.Count > 0)
        {
            var bought = await db.OrderItems
                .Where(i => i.Order!.UserID == userId)
                .Select(i => new { i.Product!.RegionID, i.Product!.CategoryID })
                .ToListAsync();

            foreach (var uc in open)
            {
                var c = uc.Challenge!;
                bool done;
                if (c.RegionID == null && c.CategoryID == null)
                {
                    done = passport.TotalStamps >= (c.Badge?.RequiredStamps ?? 3);
                }
                else
                {
                    done = bought.Any(x =>
                        (c.RegionID == null || x.RegionID == c.RegionID) &&
                        (c.CategoryID == null || x.CategoryID == c.CategoryID));
                }

                if (!done) continue;

                uc.Status = "Completed";
                uc.CompletedAt = DateTime.Now;
                if (c.BadgeID.HasValue && earned.Add(c.BadgeID.Value))
                {
                    db.PassportBadges.Add(new PassportBadge { PassportID = passport.PassportID, BadgeID = c.BadgeID.Value, DateEarned = DateTime.Now });
                }
            }
        }

        await db.SaveChangesAsync();
    }
}
