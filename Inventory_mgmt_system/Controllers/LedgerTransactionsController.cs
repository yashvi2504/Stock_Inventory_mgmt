using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Inventory_mgmt_system.Models;

namespace Inventory_mgmt_system.Controllers
{
    public class LedgerTransactionsController : Controller
    {
        private readonly ElectronicsInventoryDbContext _context;

        public LedgerTransactionsController(ElectronicsInventoryDbContext context)
        {
            _context = context;
        }

        // GET: LedgerTransactions
        public async Task<IActionResult> Index()
        {
            var electronicsInventoryDbContext = _context.LedgerTransactions.Include(l => l.Company).Include(l => l.Ledger);
            return View(await electronicsInventoryDbContext.ToListAsync());
        }

        // GET: LedgerTransactions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ledgerTransaction = await _context.LedgerTransactions
                .Include(l => l.Company)
                .Include(l => l.Ledger)
                .FirstOrDefaultAsync(m => m.LedgerTransactionId == id);
            if (ledgerTransaction == null)
            {
                return NotFound();
            }

            return View(ledgerTransaction);
        }

        // GET: LedgerTransactions/Create
        public IActionResult Create()
        {
            ViewData["CompanyId"] = new SelectList(_context.Companies, "CompanyId", "CompanyId");
            ViewData["LedgerId"] = new SelectList(_context.Ledgers, "LedgerId", "LedgerName");
            return View();
        }

        // POST: LedgerTransactions/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("LedgerTransactionId,CompanyId,LedgerId,TransactionDate,TransactionType,ReferenceId,DebitAmount,CreditAmount,Description")] LedgerTransaction ledgerTransaction)
        {
            if (ModelState.IsValid)
            {
                _context.Add(ledgerTransaction);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CompanyId"] = new SelectList(_context.Companies, "CompanyId", "CompanyId", ledgerTransaction.CompanyId);
            ViewData["LedgerId"] = new SelectList(_context.Ledgers, "LedgerId", "LedgerName", ledgerTransaction.LedgerId);
            return View(ledgerTransaction);
        }

        // GET: LedgerTransactions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ledgerTransaction = await _context.LedgerTransactions.FindAsync(id);
            if (ledgerTransaction == null)
            {
                return NotFound();
            }
            ViewData["CompanyId"] = new SelectList(_context.Companies, "CompanyId", "CompanyId", ledgerTransaction.CompanyId);
            ViewData["LedgerId"] = new SelectList(_context.Ledgers, "LedgerId", "LedgerId", ledgerTransaction.LedgerId);
            return View(ledgerTransaction);
        }

        // POST: LedgerTransactions/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("LedgerTransactionId,CompanyId,LedgerId,TransactionDate,TransactionType,ReferenceId,DebitAmount,CreditAmount,Description")] LedgerTransaction ledgerTransaction)
        {
            if (id != ledgerTransaction.LedgerTransactionId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(ledgerTransaction);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LedgerTransactionExists(ledgerTransaction.LedgerTransactionId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["CompanyId"] = new SelectList(_context.Companies, "CompanyId", "CompanyId", ledgerTransaction.CompanyId);
            ViewData["LedgerId"] = new SelectList(_context.Ledgers, "LedgerId", "LedgerId", ledgerTransaction.LedgerId);
            return View(ledgerTransaction);
        }

        // GET: LedgerTransactions/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ledgerTransaction = await _context.LedgerTransactions
                .Include(l => l.Company)
                .Include(l => l.Ledger)
                .FirstOrDefaultAsync(m => m.LedgerTransactionId == id);
            if (ledgerTransaction == null)
            {
                return NotFound();
            }

            return View(ledgerTransaction);
        }

        // POST: LedgerTransactions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ledgerTransaction = await _context.LedgerTransactions.FindAsync(id);
            if (ledgerTransaction != null)
            {
                _context.LedgerTransactions.Remove(ledgerTransaction);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool LedgerTransactionExists(int id)
        {
            return _context.LedgerTransactions.Any(e => e.LedgerTransactionId == id);
        }
    }
}
