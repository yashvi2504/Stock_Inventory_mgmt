using Inventory_mgmt_system.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

public class LedgersController : Controller
{
    private readonly ElectronicsInventoryDbContext _context;

    public LedgersController(ElectronicsInventoryDbContext context)
    {
        _context = context;
    }

    // LIST
    public async Task<IActionResult> Index()
    {
        return View(await _context.Ledgers.ToListAsync());
    }

    // CREATE (GET)
    public IActionResult Create()
    {
        ViewBag.CompanyId = new SelectList(_context.Companies, "CompanyId", "CompanyName");
        return View();
    }

    // CREATE (POST)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Ledger model)
    {
        if (ModelState.IsValid)
        {
            // 🔥 TEMP FIX (important)
            if (model.CompanyId == 0)
                model.CompanyId = _context.Companies.First().CompanyId;

            _context.Ledgers.Add(model);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        ViewBag.CompanyId = new SelectList(_context.Companies, "CompanyId", "CompanyName", model.CompanyId);
        return View(model);
    }
}