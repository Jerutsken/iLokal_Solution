using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using iLokal.Data;
using iLokal.Models;

namespace iLokal.Controllers;

public class UsersController : Controller
{
    private readonly AppDbContext _context;

    public UsersController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var users = await _context.Users.OrderBy(u => u.FullName).ToListAsync();
        return View(users);
    }

    public IActionResult Create()
    {
        return View();
    }

    // The password typed in the form arrives in PasswordHash and is hashed before saving
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("FullName,Email,PasswordHash,Phone,Role")] User user)
    {
        if (await _context.Users.AnyAsync(u => u.Email == user.Email))
        {
            ModelState.AddModelError("Email", "This email is already registered.");
        }

        if (ModelState.IsValid)
        {
            user.PasswordHash = PasswordHelper.Hash(user.PasswordHash);
            _context.Add(user);
            await _context.SaveChangesAsync();
            TempData["Success"] = "User added.";
            return RedirectToAction(nameof(Index));
        }
        return View(user);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var user = await _context.Users.FindAsync(id);
        if (user == null) return NotFound();
        return View(user);
    }

    // Edit does not change the password, so PasswordHash is not bound or validated here
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("UserID,FullName,Email,Phone,Role")] User user)
    {
        if (id != user.UserID) return NotFound();

        ModelState.Remove("PasswordHash");
        if (await _context.Users.AnyAsync(u => u.Email == user.Email && u.UserID != id))
        {
            ModelState.AddModelError("Email", "Another user already uses this email.");
        }

        if (ModelState.IsValid)
        {
            var existing = await _context.Users.FindAsync(id);
            if (existing == null) return NotFound();

            existing.FullName = user.FullName;
            existing.Email = user.Email;
            existing.Phone = user.Phone;
            existing.Role = user.Role;
            await _context.SaveChangesAsync();

            TempData["Success"] = "User updated.";
            return RedirectToAction(nameof(Index));
        }
        return View(user);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var user = await _context.Users.FirstOrDefaultAsync(u => u.UserID == id);
        if (user == null) return NotFound();
        return View(user);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user != null)
        {
            try
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
                TempData["Success"] = "User deleted.";
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "This user is still linked to other records (seller accounts, orders, addresses, a cart or a passport) and cannot be deleted.";
            }
        }
        return RedirectToAction(nameof(Index));
    }
}
