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
    public class FinancialYearController : Controller
    {
        private readonly ElectronicsInventoryDbContext _context;

        public FinancialYearController(ElectronicsInventoryDbContext context)
        {
            _context = context;
        }

        // GET: FinancialYears
        public async Task<IActionResult> Index()
        {
            var electronicsInventoryDbContext = _context.FinancialYears.Include(f => f.Company);
            return View(await electronicsInventoryDbContext.ToListAsync());
        }

        // GET: FinancialYears/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var financialYear = await _context.FinancialYears
                .Include(f => f.Company)
                .FirstOrDefaultAsync(m => m.FinancialYearId == id);
            if (financialYear == null)
            {
                return NotFound();
            }

            return View(financialYear);
        }

        //// GET: FinancialYears/Create
        //public IActionResult Create()
        //{
        //    ViewData["CompanyId"] = new SelectList(_context.Companies, "CompanyId", "CompanyId");
        //    return View();
        //}

        //// POST: FinancialYears/Create
        //// To protect from overposting attacks, enable the specific properties you want to bind to.
        //// For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        ////[HttpPost]
        ////[ValidateAntiForgeryToken]
        ////public async Task<IActionResult> Create([Bind("FinancialYearId,CompanyId,YearName,StartDate,EndDate,IsActive")] FinancialYear financialYear)
        ////{
        ////    if (ModelState.IsValid)
        ////    {
        ////        _context.Add(financialYear);
        ////        await _context.SaveChangesAsync();
        ////        return RedirectToAction(nameof(Index));
        ////    }
        ////    ViewData["CompanyId"] = new SelectList(_context.Companies, "CompanyId", "CompanyId", financialYear.CompanyId);
        ////    return View(financialYear);
        ////}
        //[HttpPost]
        //public IActionResult Create(FinancialYear financialYear)
        //{
        //    int? companyId = HttpContext.Session.GetInt32("CompanyId");

        //    financialYear.CompanyId = companyId ?? 0;

        //    // ❗ MAKE OLD YEARS INACTIVE
        //    var oldYears = _context.FinancialYears
        //        .Where(x => x.CompanyId == financialYear.CompanyId && x.IsActive == true)
        //        .ToList();

        //    foreach (var y in oldYears)
        //    {
        //        y.IsActive = false;
        //    }

        //    // ✅ NEW YEAR ACTIVE
        //    financialYear.IsActive = true;

        //    _context.FinancialYears.Add(financialYear);
        //    _context.SaveChanges();

        //    return RedirectToAction("SelectYear");
        //}
        // SHOW FORM
        public IActionResult Create()
        {
            return View();
        }

        // SAVE NEW YEAR
        [HttpPost]
        public IActionResult Create(FinancialYear fy)
        {
            int companyId = HttpContext.Session.GetInt32("CompanyId") ?? 0;

            // ❗ deactivate old years
            var oldYears = _context.FinancialYears
                .Where(x => x.CompanyId == companyId);

            foreach (var y in oldYears)
            {
                y.IsActive = false;
            }

            // ✅ new year
            fy.CompanyId = companyId;
            fy.IsActive = true;

            _context.FinancialYears.Add(fy);
            _context.SaveChanges();

            return RedirectToAction("SelectYear");
        }
        // GET: FinancialYears/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var financialYear = await _context.FinancialYears.FindAsync(id);
            if (financialYear == null)
            {
                return NotFound();
            }
            ViewData["CompanyId"] = new SelectList(_context.Companies, "CompanyId", "CompanyId", financialYear.CompanyId);
            return View(financialYear);
        }

        // POST: FinancialYears/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("FinancialYearId,CompanyId,YearName,StartDate,EndDate,IsActive")] FinancialYear financialYear)
        {
            if (id != financialYear.FinancialYearId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(financialYear);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FinancialYearExists(financialYear.FinancialYearId))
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
            ViewData["CompanyId"] = new SelectList(_context.Companies, "CompanyId", "CompanyId", financialYear.CompanyId);
            return View(financialYear);
        }

        // GET: FinancialYears/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var financialYear = await _context.FinancialYears
                .Include(f => f.Company)
                .FirstOrDefaultAsync(m => m.FinancialYearId == id);
            if (financialYear == null)
            {
                return NotFound();
            }

            return View(financialYear);
        }

        // POST: FinancialYears/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var financialYear = await _context.FinancialYears.FindAsync(id);
            if (financialYear != null)
            {
                _context.FinancialYears.Remove(financialYear);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool FinancialYearExists(int id)
        {
            return _context.FinancialYears.Any(e => e.FinancialYearId == id);
        }
        public IActionResult SetYear(int id)
        {
            HttpContext.Session.SetInt32("FinancialYearId", id);

            return RedirectToAction("Index", "Dashboard");
        }
        public IActionResult SelectYear()
        {
            int? companyId = HttpContext.Session.GetInt32("CompanyId");

            if (companyId == null)
                return RedirectToAction("Login", "Account");

            var years = _context.FinancialYears
                .Where(x => x.CompanyId == companyId)
                .ToList();

            return View(years);
        }
    }
}
