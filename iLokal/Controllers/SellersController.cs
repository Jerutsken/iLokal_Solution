using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using iLokal.Data;
using iLokal.Models;

namespace iLokal.Controllers;

public class SellersController : Controller
{
    private readonly AppDbContext _context;

    public SellersController(AppDbContext context)
    {
        _context = context;
    }

    // "Sell" landing page from the wireframe
    public IActionResult Sell()
    {
        return View();
    }

    public async Task<IActionResult> Index()
    {
        var sellers = await _context.Sellers
            .Include(s => s.Region)
            .Include(s => s.User)
            .Include(s => s.Products)
            .OrderBy(s => s.BusinessName)
            .ToListAsync();
        return View(sellers);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var seller = await _context.Sellers
            .Include(s => s.Region)
            .Include(s => s.User)
            .Include(s => s.Products)
            .FirstOrDefaultAsync(s => s.SellerID == id);
        if (seller == null) return NotFound();
        return View(seller);
    }

    // Fills the Region and Owner (User) dropdowns
    private void LoadRegions(int? selected = null, int? selectedUser = null)
    {
        ViewBag.Regions = new SelectList(_context.Regions.OrderBy(r => r.RegionName), "RegionID", "RegionName", selected);
        ViewBag.Users = new SelectList(_context.Users.OrderBy(u => u.FullName), "UserID", "FullName", selectedUser);
    }

    public IActionResult Create()
    {
        LoadRegions();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("UserID,RegionID,BusinessName,ContactInfo,VerificationStatus")] Seller seller)
    {
        if (ModelState.IsValid)
        {
            _context.Add(seller);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Seller registered.";
            return RedirectToAction(nameof(Index));
        }
        LoadRegions(seller.RegionID, seller.UserID);
        return View(seller);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var seller = await _context.Sellers.FindAsync(id);
        if (seller == null) return NotFound();
        LoadRegions(seller.RegionID, seller.UserID);
        return View(seller);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("SellerID,UserID,RegionID,BusinessName,ContactInfo,VerificationStatus")] Seller seller)
    {
        if (id != seller.SellerID) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(seller);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Seller updated.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Sellers.AnyAsync(s => s.SellerID == id)) return NotFound();
                throw;
            }
        }
        LoadRegions(seller.RegionID, seller.UserID);
        return View(seller);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var seller = await _context.Sellers
            .Include(s => s.Region)
            .Include(s => s.Products)
            .FirstOrDefaultAsync(s => s.SellerID == id);
        if (seller == null) return NotFound();
        return View(seller);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var seller = await _context.Sellers.FindAsync(id);
        if (seller != null)
        {
            try
            {
                _context.Sellers.Remove(seller);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Seller deleted.";
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "This seller still has products and cannot be deleted.";
            }
        }
        return RedirectToAction(nameof(Index));
    }
}
