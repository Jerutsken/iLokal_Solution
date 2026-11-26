using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using iLokal.Data;
using iLokal.Services;

namespace iLokal.Controllers;

// Shows the signed-in ("shopping as") user's own orders
public class OrdersController : Controller
{
    private readonly AppDbContext _context;

    public OrdersController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var userId = await CurrentUser.GetIdAsync(HttpContext, _context);
        if (userId == null)
        {
            TempData["Error"] = "Choose who you are shopping as (top right) to see orders.";
            return RedirectToAction("Index", "Home");
        }

        var orders = await _context.Orders
            .Include(o => o.OrderItems)
            .Include(o => o.Payments)
            .Where(o => o.UserID == userId)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();
        return View(orders);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var userId = await CurrentUser.GetIdAsync(HttpContext, _context);
        if (userId == null) return RedirectToAction(nameof(Index));

        var order = await _context.Orders
            .Include(o => o.Address).ThenInclude(a => a!.Region)
            .Include(o => o.Payments)
            .Include(o => o.OrderItems).ThenInclude(i => i.Product)
            .Include(o => o.OrderItems).ThenInclude(i => i.Review)
            .FirstOrDefaultAsync(o => o.OrderID == id && o.UserID == userId);
        if (order == null) return NotFound();
        return View(order);
    }
}
