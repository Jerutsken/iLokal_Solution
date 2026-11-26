using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using iLokal.Data;
using iLokal.Models;
using iLokal.Services;

namespace iLokal.Controllers;

// The signed-in ("shopping as") user's delivery addresses
public class AddressesController : Controller
{
    private readonly AppDbContext _context;

    public AddressesController(AppDbContext context)
    {
        _context = context;
    }

    private IActionResult NeedUser()
    {
        TempData["Error"] = "Choose who you are shopping as (top right) to manage addresses.";
        return RedirectToAction("Index", "Home");
    }

    private void LoadRegions(int? selected = null)
    {
        ViewBag.Regions = new SelectList(_context.Regions.OrderBy(r => r.RegionName), "RegionID", "RegionName", selected);
    }

    public async Task<IActionResult> Index()
    {
        var userId = await CurrentUser.GetIdAsync(HttpContext, _context);
        if (userId == null) return NeedUser();

        var addresses = await _context.Addresses
            .Include(a => a.Region)
            .Where(a => a.UserID == userId)
            .OrderBy(a => a.AddressID)
            .ToListAsync();
        return View(addresses);
    }

    public IActionResult Create(string? returnUrl)
    {
        LoadRegions();
        ViewBag.ReturnUrl = returnUrl;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("RegionID,StreetAddress,City,PostalCode")] Address address, string? returnUrl)
    {
        var userId = await CurrentUser.GetIdAsync(HttpContext, _context);
        if (userId == null) return NeedUser();

        if (ModelState.IsValid)
        {
            address.UserID = userId.Value;
            _context.Add(address);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Address added.";
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)) return LocalRedirect(returnUrl);
            return RedirectToAction(nameof(Index));
        }
        LoadRegions(address.RegionID);
        ViewBag.ReturnUrl = returnUrl;
        return View(address);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = await CurrentUser.GetIdAsync(HttpContext, _context);
        if (userId == null) return NeedUser();

        var address = await _context.Addresses.FirstOrDefaultAsync(a => a.AddressID == id && a.UserID == userId);
        if (address != null)
        {
            try
            {
                _context.Addresses.Remove(address);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Address deleted.";
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "This address is used by an existing order and cannot be deleted.";
            }
        }
        return RedirectToAction(nameof(Index));
    }
}
