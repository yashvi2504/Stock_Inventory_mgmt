using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Inventory_mgmt_system.Models;

namespace Inventory_mgmt_system.Controllers
{
    public class LedgersController : Controller
    {
        private readonly ElectronicsInventoryDbContext _context;

        public LedgersController(ElectronicsInventoryDbContext context)
        {
            _context = context;
        }

        // ================= INDEX =================
        public async Task<IActionResult> Index()
        {
            var data = _context.Ledgers.Include(l => l.Company);
            return View(await data.ToListAsync());
        }

        // ================= SUMMARY (IMPORTANT) =================
        public async Task<IActionResult> Summary()
        {
            var data = await _context.Ledgers
                .Select(l => new LedgerSummaryVM
                {
                    LedgerName = l.LedgerName,

                    Balance =
                        (l.OpeningBalance ?? 0)

                        + _context.LedgerTransactions
                            .Where(t => t.LedgerId == l.LedgerId)
                            .Sum(t => (decimal?)t.DebitAmount ?? 0)

                        - _context.LedgerTransactions
                            .Where(t => t.LedgerId == l.LedgerId)
                            .Sum(t => (decimal?)t.CreditAmount ?? 0)
                })
                .ToListAsync();

            return View(data);
        }

        // ================= CREATE =================
        public IActionResult Create()
        {
            ViewData["CompanyId"] = new SelectList(_context.Companies, "CompanyId", "CompanyName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Ledger ledger)
        {
            if (ModelState.IsValid)
            {
                _context.Add(ledger);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CompanyId"] = new SelectList(_context.Companies, "CompanyId", "CompanyName", ledger.CompanyId);
            return View(ledger);
        }

        // ================= EDIT =================
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var ledger = await _context.Ledgers.FindAsync(id);
            if (ledger == null) return NotFound();

            ViewData["CompanyId"] = new SelectList(_context.Companies, "CompanyId", "CompanyName", ledger.CompanyId);
            return View(ledger);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Ledger ledger)
        {
            if (id != ledger.LedgerId) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(ledger);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["CompanyId"] = new SelectList(_context.Companies, "CompanyId", "CompanyName", ledger.CompanyId);
            return View(ledger);
        }

        // ================= DELETE =================
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var ledger = await _context.Ledgers
                .Include(l => l.Company)
                .FirstOrDefaultAsync(m => m.LedgerId == id);

            if (ledger == null) return NotFound();

            return View(ledger);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ledger = await _context.Ledgers.FindAsync(id);
            if (ledger != null)
            {
                _context.Ledgers.Remove(ledger);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}