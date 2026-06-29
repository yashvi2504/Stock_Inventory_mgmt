using Inventory_mgmt_system.Models;
using Microsoft.AspNetCore.Mvc;

namespace Inventory_mgmt_system.Controllers
{
    public class SuppliersController : Controller
    {
        private readonly ElectronicsInventoryDbContext _context;

        public SuppliersController(ElectronicsInventoryDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string search)
        {
            int companyId =
                HttpContext.Session.GetInt32("CompanyId") ?? 0;

            var suppliers = _context.Suppliers
                .Where(x => x.CompanyId == companyId)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                suppliers = suppliers.Where(x =>
                    x.SupplierName.Contains(search));
            }

            ViewBag.Search = search;

            return View(suppliers.ToList());
        }
        [HttpPost]
        public IActionResult Create(Supplier supplier)
        {
            supplier.CompanyId =
                HttpContext.Session.GetInt32("CompanyId") ?? 0;

            _context.Suppliers.Add(supplier);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
        [HttpPost]
        public IActionResult Update(Supplier supplier)
        {
            var existing = _context.Suppliers
                .FirstOrDefault(x => x.SupplierId == supplier.SupplierId);

            if (existing != null)
            {
                existing.SupplierName = supplier.SupplierName;
                existing.Phone = supplier.Phone;
                existing.Email = supplier.Email;
                existing.Address = supplier.Address;
                existing.Gstnumber = supplier.Gstnumber;

                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var supplier = _context.Suppliers
                .FirstOrDefault(x => x.SupplierId == id);

            if (supplier != null)
            {
                _context.Suppliers.Remove(supplier);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}