using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using iLokal.Data;
using iLokal.Models;
using iLokal.Services;

namespace iLokal.Controllers;

public class ProductsController : Controller
{
    private readonly AppDbContext _context;

    public ProductsController(AppDbContext context)
    {
        _context = context;
    }

    // Fills the Seller, Region and Category dropdowns and the discovery-label checkboxes on the Create and Edit forms
    private void LoadDropdowns(int? sellerId = null, int? categoryId = null, int? regionId = null, IEnumerable<int>? selectedLabelIds = null)
    {
        ViewBag.Sellers = new SelectList(_context.Sellers.OrderBy(s => s.BusinessName), "SellerID", "BusinessName", sellerId);
        ViewBag.Categories = new SelectList(_context.Categories.OrderBy(c => c.CategoryName), "CategoryID", "CategoryName", categoryId);
        ViewBag.Regions = new SelectList(_context.Regions.OrderBy(r => r.RegionName), "RegionID", "RegionName", regionId);
        ViewBag.Labels = _context.DiscoveryLabels.OrderBy(l => l.LabelID).ToList();
        ViewBag.SelectedLabelIds = (selectedLabelIds ?? Enumerable.Empty<int>()).ToList();
    }

    // READ: browse products with search and filters (Region, Category, price range)
    public async Task<IActionResult> Index(string? search, int? regionId, int? categoryId, decimal? minPrice, decimal? maxPrice)
    {
        var query = _context.Products
            .Include(p => p.Seller)
            .Include(p => p.Region)
            .Include(p => p.Category)
            .Include(p => p.ProductDiscoveryLabels).ThenInclude(x => x.Label)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(p => p.ProductName.Contains(search) || p.Description.Contains(search));
        if (regionId.HasValue)
            query = query.Where(p => p.RegionID == regionId);
        if (categoryId.HasValue)
            query = query.Where(p => p.CategoryID == categoryId);
        if (minPrice.HasValue)
            query = query.Where(p => p.Price >= minPrice);
        if (maxPrice.HasValue)
            query = query.Where(p => p.Price <= maxPrice);

        ViewBag.Regions = new SelectList(_context.Regions.OrderBy(r => r.RegionName), "RegionID", "RegionName", regionId);
        ViewBag.Categories = new SelectList(_context.Categories.OrderBy(c => c.CategoryName), "CategoryID", "CategoryName", categoryId);

        var products = await query.OrderBy(p => p.ProductName).ToListAsync();
        return View(products);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var product = await _context.Products
            .Include(p => p.Seller)
            .Include(p => p.Region)
            .Include(p => p.Category)
            .Include(p => p.ProductDiscoveryLabels).ThenInclude(x => x.Label)
            .FirstOrDefaultAsync(p => p.ProductID == id);
        if (product == null) return NotFound();

        // Hidden Local: log this view. UserID stays null for guests.
        var userId = await CurrentUser.GetIdAsync(HttpContext, _context);
        _context.ProductViews.Add(new ProductView { ProductID = product.ProductID, UserID = userId, ViewedAt = DateTime.Now });
        await _context.SaveChangesAsync();

        ViewBag.ViewCount = await _context.ProductViews.CountAsync(v => v.ProductID == product.ProductID);

        var reviews = await _context.Reviews
            .Include(r => r.User)
            .Where(r => r.ProductID == product.ProductID)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
        ViewBag.Reviews = reviews;

        return View(product);
    }

    // CREATE (GET): blank Add Product form
    public IActionResult Create()
    {
        LoadDropdowns();
        return View();
    }

    // CREATE (POST): ModelState.IsValid checks the Data Annotations on the Product model.
    // selectedLabelIds comes from the discovery-label checkboxes.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("SellerID,CategoryID,RegionID,ProductName,Description,Price,StockQuantity,ImageUrl")] Product product, int[]? selectedLabelIds)
    {
        if (ModelState.IsValid)
        {
            product.CreatedAt = DateTime.Now;
            foreach (var labelId in (selectedLabelIds ?? Array.Empty<int>()).Distinct())
            {
                product.ProductDiscoveryLabels.Add(new ProductDiscoveryLabel { LabelID = labelId });
            }

            _context.Add(product);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Product added.";
            return RedirectToAction(nameof(Index));
        }
        // Invalid: reload the dropdowns and show the form again with error messages
        LoadDropdowns(product.SellerID, product.CategoryID, product.RegionID, selectedLabelIds);
        return View(product);
    }

    // UPDATE (GET)
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var product = await _context.Products
            .Include(p => p.ProductDiscoveryLabels)
            .FirstOrDefaultAsync(p => p.ProductID == id);
        if (product == null) return NotFound();
        LoadDropdowns(product.SellerID, product.CategoryID, product.RegionID, product.ProductDiscoveryLabels.Select(x => x.LabelID));
        return View(product);
    }

    // UPDATE (POST): copies the form values onto the stored product so CreatedAt is kept and UpdatedAt is set
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("ProductID,SellerID,CategoryID,RegionID,ProductName,Description,Price,StockQuantity,ImageUrl")] Product product, int[]? selectedLabelIds)
    {
        if (id != product.ProductID) return NotFound();

        if (ModelState.IsValid)
        {
            var existing = await _context.Products
                .Include(p => p.ProductDiscoveryLabels)
                .FirstOrDefaultAsync(p => p.ProductID == id);
            if (existing == null) return NotFound();

            existing.SellerID = product.SellerID;
            existing.CategoryID = product.CategoryID;
            existing.RegionID = product.RegionID;
            existing.ProductName = product.ProductName;
            existing.Description = product.Description;
            existing.Price = product.Price;
            existing.StockQuantity = product.StockQuantity;
            existing.ImageUrl = product.ImageUrl;
            existing.UpdatedAt = DateTime.Now;

            // Sync labels: remove unticked ones, add newly ticked ones
            var wanted = new HashSet<int>(selectedLabelIds ?? Array.Empty<int>());
            var toRemove = existing.ProductDiscoveryLabels.Where(x => !wanted.Contains(x.LabelID)).ToList();
            _context.ProductDiscoveryLabels.RemoveRange(toRemove);
            var have = existing.ProductDiscoveryLabels.Select(x => x.LabelID).ToHashSet();
            foreach (var labelId in wanted.Where(l => !have.Contains(l)))
            {
                existing.ProductDiscoveryLabels.Add(new ProductDiscoveryLabel { LabelID = labelId });
            }

            try
            {
                await _context.SaveChangesAsync();
                TempData["Success"] = "Product updated.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                // For example: changing the region of a product that already has passport stamps
                ModelState.AddModelError("", "This product could not be updated. If it already has passport stamps, its region cannot be changed.");
            }
        }
        LoadDropdowns(product.SellerID, product.CategoryID, product.RegionID, selectedLabelIds);
        return View(product);
    }

    // DELETE (GET): confirmation page
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var product = await _context.Products
            .Include(p => p.Seller)
            .Include(p => p.Region)
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.ProductID == id);
        if (product == null) return NotFound();
        return View(product);
    }

    // DELETE (POST): also clears the product's labels, view log and cart rows, which are not worth keeping.
    // Orders, reviews and passport stamps still block the delete (DeleteBehavior.Restrict).
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product != null)
        {
            try
            {
                _context.ProductDiscoveryLabels.RemoveRange(_context.ProductDiscoveryLabels.Where(x => x.ProductID == id));
                _context.ProductViews.RemoveRange(_context.ProductViews.Where(v => v.ProductID == id));
                _context.CartItems.RemoveRange(_context.CartItems.Where(c => c.ProductID == id));
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Product deleted.";
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "This product is part of existing orders, reviews or passport stamps and cannot be deleted.";
            }
        }
        return RedirectToAction(nameof(Index));
    }
}
