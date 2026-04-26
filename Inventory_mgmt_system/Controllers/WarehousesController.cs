using Inventory_mgmt_system.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Inventory_mgmt_system.Controllers
{
    public class WarehousesController : Controller
    {
        private readonly ElectronicsInventoryDbContext _context;

        public WarehousesController(ElectronicsInventoryDbContext context)
        {
            _context = context;
        }

        // SHOW LIST
        public async Task<IActionResult> Index()
        {
            int? companyId = HttpContext.Session.GetInt32("CompanyId");

            if (companyId == null)
                return RedirectToAction("Login", "Account");

            var warehouses = await _context.Warehouses
                .Where(w => w.CompanyId == companyId)
                .ToListAsync();

            return View(warehouses);
        }

        // CREATE
        [HttpPost]
        public async Task<IActionResult> Create(Warehouse warehouse)
        {
            int? companyId = HttpContext.Session.GetInt32("CompanyId");

            if (companyId == null)
                return RedirectToAction("Login", "Account");

            warehouse.CompanyId = companyId.Value;

            _context.Warehouses.Add(warehouse);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // UPDATE
        [HttpPost]
        public async Task<IActionResult> Update(Warehouse warehouse)
        {
            int? companyId = HttpContext.Session.GetInt32("CompanyId");

            if (companyId == null)
                return RedirectToAction("Login", "Account");

            warehouse.CompanyId = companyId.Value;

            _context.Warehouses.Update(warehouse);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // DELETE
        public async Task<IActionResult> Delete(int id)
        {
            var warehouse = await _context.Warehouses.FindAsync(id);

            if (warehouse != null)
            {
                _context.Warehouses.Remove(warehouse);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}