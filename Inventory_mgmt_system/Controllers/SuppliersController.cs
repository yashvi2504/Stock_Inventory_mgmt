using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Inventory_mgmt_system.Models;

public class SuppliersController : Controller
{
    private readonly ElectronicsInventoryDbContext _context;

    public SuppliersController(ElectronicsInventoryDbContext context)
    {
        _context = context;
    }

    // SHOW
    public IActionResult Index()
    {
        int? companyId = HttpContext.Session.GetInt32("CompanyId");

        var list = _context.Suppliers
            .Where(s => s.CompanyId == companyId)
            .ToList();

        return View(list);
    }

    // CREATE
    [HttpPost]
    public IActionResult Create(Supplier supplier)
    {
        int? companyId = HttpContext.Session.GetInt32("CompanyId");

        supplier.CompanyId = companyId ?? 0;

        _context.Suppliers.Add(supplier);
        _context.SaveChanges();

        return RedirectToAction("Index");
    }

    // UPDATE
    [HttpPost]
    public IActionResult Update(Supplier supplier)
    {
        var existing = _context.Suppliers.Find(supplier.SupplierId);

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

    // DELETE
    public IActionResult Delete(int id)
    {
        var item = _context.Suppliers.Find(id);

        if (item != null)
        {
            _context.Suppliers.Remove(item);
            _context.SaveChanges();
        }

        return RedirectToAction("Index");
    }
}