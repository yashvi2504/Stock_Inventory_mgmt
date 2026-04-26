using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Inventory_mgmt_system.Models;

namespace Inventory_mgmt_system.Controllers
{
    public class UnitsController : Controller
    {
        private readonly ElectronicsInventoryDbContext _context;

        public UnitsController(ElectronicsInventoryDbContext context)
        {
            _context = context;
        }

        // LIST UNITS
        public async Task<IActionResult> Index()
        {
            int? companyId = HttpContext.Session.GetInt32("CompanyId");

            var units = await _context.Units
                            .Where(u => u.CompanyId == companyId)
                            .ToListAsync();

            return View(units);
        }

        // CREATE UNIT
        [HttpPost]
        public async Task<IActionResult> Create(Unit unit)
        {
            int? companyId = HttpContext.Session.GetInt32("CompanyId");

            if (companyId == null)
                return RedirectToAction("Login", "Account");

            unit.CompanyId = companyId.Value;

            _context.Units.Add(unit);

            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        // UPDATE UNIT
        [HttpPost]
        public async Task<IActionResult> Update(Unit unit)
        {
            int? companyId = HttpContext.Session.GetInt32("CompanyId");

            unit.CompanyId = companyId.Value;

            _context.Units.Update(unit);

            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        // DELETE UNIT
        public async Task<IActionResult> Delete(int id)
        {
            var unit = await _context.Units.FindAsync(id);

            if (unit != null)
            {
                _context.Units.Remove(unit);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }
    }
}