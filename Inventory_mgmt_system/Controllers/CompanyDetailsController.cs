using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Inventory_mgmt_system.Models;

namespace Inventory_mgmt_system.Controllers
{
    public class CompanyDetailsController : Controller
    {
        private readonly ElectronicsInventoryDbContext _context;

        public CompanyDetailsController(ElectronicsInventoryDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Companies.ToListAsync());
        }

        [HttpPost]
        public async Task<IActionResult> Create(Company company)
        {
            if (ModelState.IsValid)
            {
                company.CreatedDate = DateTime.Now;
                _context.Companies.Add(company);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Update(Company company)
        {
            var existing = await _context.Companies.FindAsync(company.CompanyId);

            if (existing != null)
            {
                existing.CompanyName = company.CompanyName;
                existing.Address = company.Address;
                existing.Phone = company.Phone;
                existing.Email = company.Email;
                existing.Gstnumber = company.Gstnumber;
                existing.Pannumber = company.Pannumber;

                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var company = await _context.Companies.FindAsync(id);

            if (company != null)
            {
                _context.Companies.Remove(company);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}