using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using iLokal.Data;
using iLokal.Models;

namespace iLokal.Controllers;

public class RegionsController : Controller
{
    private readonly AppDbContext _context;

    public RegionsController(AppDbContext context)
    {
        _context = context;
    }

    // READ: list all regions
    public async Task<IActionResult> Index()
    {
        var regions = await _context.Regions
            .Include(r => r.Sellers)
            .OrderBy(r => r.RegionName)
            .ToListAsync();
        return View(regions);
    }

    // CREATE (GET): empty form
    public IActionResult Create()
    {
        return View();
    }

    // CREATE (POST): validate and save
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("RegionName,Description,Division")] Region region)
    {
        if (await _context.Regions.AnyAsync(r => r.RegionName == region.RegionName))
        {
            ModelState.AddModelError("RegionName", "This region already exists.");
        }

        if (ModelState.IsValid)
        {
            _context.Add(region);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Region added.";
            return RedirectToAction(nameof(Index));
        }
        return View(region);
    }

    // UPDATE (GET): form filled with the existing record
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var region = await _context.Regions.FindAsync(id);
        if (region == null) return NotFound();
        return View(region);
    }

    // UPDATE (POST)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("RegionID,RegionName,Description,Division")] Region region)
    {
        if (id != region.RegionID) return NotFound();

        if (await _context.Regions.AnyAsync(r => r.RegionName == region.RegionName && r.RegionID != id))
        {
            ModelState.AddModelError("RegionName", "Another region already uses this name.");
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(region);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Region updated.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Regions.AnyAsync(r => r.RegionID == id)) return NotFound();
                throw;
            }
        }
        return View(region);
    }

    // DELETE (GET): confirmation page
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var region = await _context.Regions
            .Include(r => r.Sellers)
            .FirstOrDefaultAsync(r => r.RegionID == id);
        if (region == null) return NotFound();
        return View(region);
    }

    // DELETE (POST): remove the record, or show a friendly message if it is still in use
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var region = await _context.Regions.FindAsync(id);
        if (region != null)
        {
            try
            {
                _context.Regions.Remove(region);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Region deleted.";
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "This region still has sellers, products or addresses and cannot be deleted.";
            }
        }
        return RedirectToAction(nameof(Index));
    }
}
