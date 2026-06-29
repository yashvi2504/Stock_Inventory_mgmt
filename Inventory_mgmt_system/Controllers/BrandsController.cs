

//using Inventory_mgmt.Models;
using Inventory_mgmt_system.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Inventory_mgmt.Controllers
{
    public class BrandsController : Controller
    {
        private readonly ElectronicsInventoryDbContext _context;

        public BrandsController(ElectronicsInventoryDbContext context)
        {
            _context = context;
        }

        // =========================
        // GET: Brands
        // =========================
        public async Task<IActionResult> Index()
        {
            int companyId =
                HttpContext.Session.GetInt32("CompanyId") ?? 0;

            var brands = _context.Brands
                .Include(b => b.Company)
                .Where(x => x.CompanyId == companyId);

            return View(await brands.ToListAsync());
        }

        // =========================
        // CREATE BRAND (Modal Save)
        // =========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Brand brand)
        {
            brand.CompanyId =
                HttpContext.Session.GetInt32("CompanyId") ?? 0;

            _context.Brands.Add(brand);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        // =========================
        // UPDATE BRAND (Modal Edit)
        // =========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(Brand brand)
        {
            var existingBrand = await _context.Brands.FindAsync(brand.BrandId);

            if (existingBrand != null)
            {
                existingBrand.CompanyId =
    HttpContext.Session.GetInt32("CompanyId") ?? 0;
                //existingBrand.CompanyId = brand.CompanyId;
                existingBrand.BrandName = brand.BrandName;
                existingBrand.ContactNumber = brand.ContactNumber;
                existingBrand.Email = brand.Email;
                existingBrand.Gstnumber = brand.Gstnumber;

                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }
        // =========================
        // DELETE BRAND
        // =========================
        public async Task<IActionResult> Delete(int id)
        {
            int companyId =
                HttpContext.Session.GetInt32("CompanyId") ?? 0;

            var brand = await _context.Brands
                .FirstOrDefaultAsync(x =>
                    x.BrandId == id &&
                    x.CompanyId == companyId);

            if (brand != null)
            {
                _context.Brands.Remove(brand);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }
    }
}


