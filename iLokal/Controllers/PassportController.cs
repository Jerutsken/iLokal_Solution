using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using iLokal.Data;
using iLokal.Models;
using iLokal.Services;
using iLokal.ViewModels;

namespace iLokal.Controllers;

// Local Product Passport: stamps, badges and challenges of the signed-in ("shopping as") user
public class PassportController : Controller
{
    private readonly AppDbContext _context;

    public PassportController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var userId = await CurrentUser.GetIdAsync(HttpContext, _context);
        if (userId == null)
        {
            TempData["Error"] = "Choose who you are shopping as (top right) to open your Passport.";
            return RedirectToAction("Index", "Home");
        }

        var model = new PassportViewModel
        {
            User = await _context.Users.FirstAsync(u => u.UserID == userId),
            TotalRegions = await _context.Regions.CountAsync(),
            AllBadges = await _context.Badges.OrderBy(b => b.RequiredStamps).ThenBy(b => b.BadgeName).ToListAsync(),
            Challenges = await _context.Challenges
                .Include(c => c.Region)
                .Include(c => c.Category)
                .Include(c => c.Badge)
                .OrderBy(c => c.ChallengeID)
                .ToListAsync()
        };

        // The passport row is created on the first purchase, so a new user may not have one yet
        model.Passport = await _context.Passports.FirstOrDefaultAsync(p => p.UserID == userId);
        if (model.Passport != null)
        {
            model.Stamps = await _context.PassportStamps
                .Include(s => s.Region)
                .Include(s => s.Product)
                .Where(s => s.PassportID == model.Passport.PassportID)
                .OrderBy(s => s.DateCollected)
                .ToListAsync();

            model.EarnedBadgeIds = new HashSet<int>(
                await _context.PassportBadges
                    .Where(b => b.PassportID == model.Passport.PassportID)
                    .Select(b => b.BadgeID)
                    .ToListAsync());
        }

        model.Joined = await _context.UserChallenges
            .Where(uc => uc.UserID == userId)
            .ToDictionaryAsync(uc => uc.ChallengeID);

        return View(model);
    }

    // Join a challenge (it may complete right away if the user already qualifies)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Join(int challengeId)
    {
        var userId = await CurrentUser.GetIdAsync(HttpContext, _context);
        if (userId == null) return RedirectToAction(nameof(Index));

        var challenge = await _context.Challenges.FindAsync(challengeId);
        if (challenge == null) return NotFound();

        bool already = await _context.UserChallenges.AnyAsync(uc => uc.UserID == userId && uc.ChallengeID == challengeId);
        if (!already)
        {
            _context.UserChallenges.Add(new UserChallenge { UserID = userId.Value, ChallengeID = challengeId, Status = "InProgress" });
            await _context.SaveChangesAsync();
            await PassportService.EvaluateAsync(_context, userId.Value);
            TempData["Success"] = $"You joined \"{challenge.Title}\".";
        }
        return RedirectToAction(nameof(Index));
    }
}
