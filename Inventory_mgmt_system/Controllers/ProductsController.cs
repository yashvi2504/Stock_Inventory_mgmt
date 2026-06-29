using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Inventory_mgmt_system.Models;

namespace Inventory_mgmt_system.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ElectronicsInventoryDbContext _context;

        public ProductsController(ElectronicsInventoryDbContext context)
        {
            _context = context;
        }

        // SHOW PRODUCTS
        public IActionResult Index(string search)
        {
            int? companyId = HttpContext.Session.GetInt32("CompanyId");

            var products = _context.Products
                .Where(p => p.CompanyId == companyId)
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.Unit)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                products = products.Where(x =>
                    x.ProductName.Contains(search));
            }

            ViewBag.Search = search;

            ViewBag.Categories = _context.Categories
                .Where(c => c.CompanyId == companyId)
                .ToList();

            ViewBag.Brands = _context.Brands
                .Where(b => b.CompanyId == companyId)
                .ToList();

            ViewBag.Units = _context.Units
                .Where(u => u.CompanyId == companyId)
                .ToList();

            return View(products.ToList());
        }
        // CREATE
        [HttpPost]
        public IActionResult Create(Product product, bool HasSerialNumber)
        {
            int? companyId = HttpContext.Session.GetInt32("CompanyId");

            product.CompanyId = companyId ?? 0;

            // 🔥 FORCE EF TO INSERT THIS FIELD
            product.HasSerialNumber = HasSerialNumber ? true : false;

            _context.Products.Add(product);
            _context.Entry(product).Property(p => p.HasSerialNumber).IsModified = true;

            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Update(Product product, bool HasSerialNumber)
        {
            var existing = _context.Products.Find(product.ProductId);

            if (existing != null)
            {
                existing.ProductName = product.ProductName;
                existing.CategoryId = product.CategoryId;
                existing.BrandId = product.BrandId;
                existing.UnitId = product.UnitId;
                existing.Description = product.Description;

                // 🔥 FIX
                existing.HasSerialNumber = HasSerialNumber;

                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        // DELETE
        public IActionResult Delete(int id)
        {
            var product = _context.Products.Find(id);

            if (product != null)
            {
                _context.Products.Remove(product);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}