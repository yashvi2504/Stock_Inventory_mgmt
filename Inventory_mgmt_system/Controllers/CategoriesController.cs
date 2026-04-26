using Inventory_mgmt_system.Models;
using Inventory_mgmt_system.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Inventory_mgmt_system.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly ElectronicsInventoryDbContext _context;

        public CategoriesController(ElectronicsInventoryDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            int? companyId = HttpContext.Session.GetInt32("CompanyId");

            if (companyId == null)
                return RedirectToAction("SelectCompany", "Companies");

            var categories = await _context.Categories
                .Where(c => c.CompanyId == companyId)
                .ToListAsync();

            return View(categories);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Category category)
        {
            int? companyId = HttpContext.Session.GetInt32("CompanyId");

            category.CompanyId = companyId.Value;

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Update(Category category)
        {
            int? companyId = HttpContext.Session.GetInt32("CompanyId");

            category.CompanyId = companyId.Value;

            _context.Categories.Update(category);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var category = await _context.Categories.FindAsync(id);

            _context.Categories.Remove(category);

            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }
    }
}




