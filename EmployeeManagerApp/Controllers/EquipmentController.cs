using EmployeeManagerApp.Data;
using EmployeeManagerApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagerApp.Controllers;

public class EquipmentController : Controller
{
    private readonly ApplicationDbContext _context;

    public EquipmentController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var equipment = await _context.Equipment.AsNoTracking()
            .OrderBy(item => item.ItemName).ToListAsync();
        return View(equipment);
    }

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ItemName,Category,Price")] Equipment equipment)
    {
        if (ModelState.IsValid)
        {
            _context.Equipment.Add(equipment);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(equipment);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();
        var equipment = await _context.Equipment.FindAsync(id);
        return equipment is null ? NotFound() : View(equipment);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,ItemName,Category,Price")] Equipment equipment)
    {
        if (id != equipment.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(equipment);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Equipment.AnyAsync(item => item.Id == equipment.Id)) return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }
        return View(equipment);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();
        var equipment = await _context.Equipment.AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id);
        return equipment is null ? NotFound() : View(equipment);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var equipment = await _context.Equipment.FindAsync(id);
        if (equipment is not null)
        {
            _context.Equipment.Remove(equipment);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
