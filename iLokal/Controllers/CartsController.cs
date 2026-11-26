using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using iLokal.Data;
using iLokal.Models;
using iLokal.Services;
using iLokal.ViewModels;

namespace iLokal.Controllers;

public class CartsController : Controller
{
    private readonly AppDbContext _context;

    public CartsController(AppDbContext context)
    {
        _context = context;
    }

    private IActionResult NeedUser()
    {
        TempData["Error"] = "Choose who you are shopping as (top right) to use the cart.";
        return RedirectToAction("Index", "Home");
    }

    private Task<Cart?> GetActiveCartAsync(int userId)
    {
        return _context.Carts
            .Include(c => c.CartItems).ThenInclude(i => i.Product).ThenInclude(p => p!.Region)
            .FirstOrDefaultAsync(c => c.UserID == userId && c.Status == "Active");
    }

    // View the cart
    public async Task<IActionResult> Index()
    {
        var userId = await CurrentUser.GetIdAsync(HttpContext, _context);
        if (userId == null) return NeedUser();

        var cart = await GetActiveCartAsync(userId.Value);
        return View(cart);
    }

    // Add an item (creates the Active cart on first use)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int productId, int quantity = 1)
    {
        var userId = await CurrentUser.GetIdAsync(HttpContext, _context);
        if (userId == null) return NeedUser();

        var product = await _context.Products.FindAsync(productId);
        if (product == null) return NotFound();
        if (quantity < 1) quantity = 1;

        var cart = await GetActiveCartAsync(userId.Value);
        if (cart == null)
        {
            cart = new Cart { UserID = userId.Value, Status = "Active", CreatedAt = DateTime.Now };
            _context.Carts.Add(cart);
        }

        var item = cart.CartItems.FirstOrDefault(i => i.ProductID == productId);
        int newQuantity = (item?.Quantity ?? 0) + quantity;
        if (newQuantity > product.StockQuantity)
        {
            TempData["Error"] = $"Only {product.StockQuantity} of {product.ProductName} in stock.";
            return RedirectToAction("Details", "Products", new { id = productId });
        }

        if (item == null)
        {
            cart.CartItems.Add(new CartItem { ProductID = productId, Quantity = quantity });
        }
        else
        {
            item.Quantity = newQuantity;
        }

        await _context.SaveChangesAsync();
        TempData["Success"] = $"{product.ProductName} added to your cart.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(int cartItemId)
    {
        var userId = await CurrentUser.GetIdAsync(HttpContext, _context);
        if (userId == null) return NeedUser();

        var item = await _context.CartItems
            .Include(i => i.Cart)
            .FirstOrDefaultAsync(i => i.CartItemID == cartItemId && i.Cart!.UserID == userId && i.Cart.Status == "Active");
        if (item != null)
        {
            _context.CartItems.Remove(item);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Item removed from your cart.";
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task<CheckoutViewModel?> BuildCheckoutAsync(int userId)
    {
        var cart = await GetActiveCartAsync(userId);
        if (cart == null || !cart.CartItems.Any()) return null;

        return new CheckoutViewModel
        {
            Cart = cart,
            Total = cart.CartItems.Sum(i => i.Quantity * i.Product!.Price),
            Addresses = await _context.Addresses
                .Include(a => a.Region)
                .Where(a => a.UserID == userId)
                .OrderBy(a => a.AddressID)
                .ToListAsync()
        };
    }

    // CHECKOUT (GET): pick an address and payment method
    public async Task<IActionResult> Checkout()
    {
        var userId = await CurrentUser.GetIdAsync(HttpContext, _context);
        if (userId == null) return NeedUser();

        var model = await BuildCheckoutAsync(userId.Value);
        if (model == null)
        {
            TempData["Error"] = "Your cart is empty.";
            return RedirectToAction(nameof(Index));
        }
        return View(model);
    }

    // CHECKOUT (POST): creates the Order, OrderItems and Payment, empties the cart, then stamps the passport
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(int? addressId, string? paymentMethod)
    {
        var userId = await CurrentUser.GetIdAsync(HttpContext, _context);
        if (userId == null) return NeedUser();

        var model = await BuildCheckoutAsync(userId.Value);
        if (model == null)
        {
            TempData["Error"] = "Your cart is empty.";
            return RedirectToAction(nameof(Index));
        }

        var address = model.Addresses.FirstOrDefault(a => a.AddressID == addressId);
        if (address == null)
            ModelState.AddModelError("", "Choose a delivery address (or add one first).");
        if (string.IsNullOrWhiteSpace(paymentMethod) || !model.PaymentMethods.Contains(paymentMethod))
            ModelState.AddModelError("", "Choose a payment method.");

        foreach (var item in model.Cart.CartItems)
        {
            if (item.Quantity > item.Product!.StockQuantity)
                ModelState.AddModelError("", $"Only {item.Product.StockQuantity} of {item.Product.ProductName} left in stock.");
        }

        if (!ModelState.IsValid) return View(model);

        using var tx = await _context.Database.BeginTransactionAsync();

        var order = new Order
        {
            UserID = userId.Value,
            AddressID = address!.AddressID,
            OrderDate = DateTime.Now,
            OrderStatus = "Processing",
            TotalAmount = model.Total
        };

        foreach (var item in model.Cart.CartItems)
        {
            order.OrderItems.Add(new OrderItem
            {
                ProductID = item.ProductID,
                Quantity = item.Quantity,
                UnitPrice = item.Product!.Price   // price is frozen at purchase time
            });
            item.Product.StockQuantity -= item.Quantity;
        }

        order.Payments.Add(new Payment
        {
            PaymentMethod = paymentMethod!,
            Amount = model.Total,
            PaymentStatus = "Paid",
            PaidAt = DateTime.Now
        });

        model.Cart.Status = "CheckedOut";
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        // Local Product Passport: one stamp per new region, then badges and challenges
        var purchased = model.Cart.CartItems.Select(i => i.Product!).ToList();
        await PassportService.StampAndAwardAsync(_context, userId.Value, purchased);

        await tx.CommitAsync();

        TempData["Success"] = "Order placed! Check your Passport for new stamps.";
        return RedirectToAction("Details", "Orders", new { id = order.OrderID });
    }
}
