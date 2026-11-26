using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using iLokal.Data;

namespace iLokal.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    // Home / Dashboard: summary counts and the newest products
    public async Task<IActionResult> Index()
    {
        ViewBag.ProductCount = await _context.Products.CountAsync();
        ViewBag.SellerCount = await _context.Sellers.CountAsync();
        ViewBag.RegionCount = await _context.Regions.CountAsync();
        ViewBag.CategoryCount = await _context.Categories.CountAsync();

        var latest = await _context.Products
            .Include(p => p.Seller)
            .Include(p => p.Region)
            .Include(p => p.Category)
            .Include(p => p.ProductDiscoveryLabels).ThenInclude(x => x.Label)
            .OrderByDescending(p => p.CreatedAt)
            .Take(6)
            .ToListAsync();

        return View(latest);
    }
}
