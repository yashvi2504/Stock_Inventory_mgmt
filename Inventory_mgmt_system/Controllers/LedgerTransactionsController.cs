using Inventory_mgmt_system.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

public class LedgerTransactionsController : Controller
{
    private readonly ElectronicsInventoryDbContext _context;

    public LedgerTransactionsController(ElectronicsInventoryDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var data = _context.LedgerTransactions
            .Include(l => l.Ledger)
            .Include(l => l.Company);

        return View(await data.ToListAsync());
    }

    public IActionResult Create()
    {
        ViewBag.CompanyId = new SelectList(_context.Companies, "CompanyId", "CompanyName");
        ViewBag.LedgerId = new SelectList(_context.Ledgers, "LedgerId", "LedgerName");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(LedgerTransaction model)
    {
        if (ModelState.IsValid)
        {
            model.TransactionDate = DateTime.Now;

            _context.LedgerTransactions.Add(model);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        ViewBag.CompanyId = new SelectList(_context.Companies, "CompanyId", "CompanyName");
        ViewBag.LedgerId = new SelectList(_context.Ledgers, "LedgerId", "LedgerName");

        return View(model);
    }
}