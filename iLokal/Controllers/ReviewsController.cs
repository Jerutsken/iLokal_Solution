using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using iLokal.Data;
using iLokal.Models;
using iLokal.Services;

namespace iLokal.Controllers;

// A user can review a purchased OrderItem once
public class ReviewsController : Controller
{
    private readonly AppDbContext _context;

    public ReviewsController(AppDbContext context)
    {
        _context = context;
    }

    private Task<OrderItem?> FindOwnedItemAsync(int orderItemId, int userId)
    {
        return _context.OrderItems
            .Include(i => i.Product)
            .Include(i => i.Review)
            .Include(i => i.Order)
            .FirstOrDefaultAsync(i => i.OrderItemID == orderItemId && i.Order!.UserID == userId);
    }

    public async Task<IActionResult> Create(int? orderItemId)
    {
        if (orderItemId == null) return NotFound();
        var userId = await CurrentUser.GetIdAsync(HttpContext, _context);
        if (userId == null) return RedirectToAction("Index", "Orders");

        var item = await FindOwnedItemAsync(orderItemId.Value, userId.Value);
        if (item == null) return NotFound();
        if (item.Review != null)
        {
            TempData["Error"] = "You have already reviewed this item.";
            return RedirectToAction("Details", "Orders", new { id = item.OrderID });
        }

        ViewBag.Item = item;
        return View(new Review { OrderItemID = item.OrderItemID });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("OrderItemID,Rating,Comment")] Review review)
    {
        var userId = await CurrentUser.GetIdAsync(HttpContext, _context);
        if (userId == null) return RedirectToAction("Index", "Orders");

        var item = await FindOwnedItemAsync(review.OrderItemID, userId.Value);
        if (item == null) return NotFound();
        if (item.Review != null)
        {
            TempData["Error"] = "You have already reviewed this item.";
            return RedirectToAction("Details", "Orders", new { id = item.OrderID });
        }

        if (ModelState.IsValid)
        {
            review.UserID = userId.Value;
            review.ProductID = item.ProductID;
            review.CreatedAt = DateTime.Now;
            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Thanks for your review!";
            return RedirectToAction("Details", "Orders", new { id = item.OrderID });
        }

        ViewBag.Item = item;
        return View(review);
    }
}
