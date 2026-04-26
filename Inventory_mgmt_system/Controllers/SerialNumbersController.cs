using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Inventory_mgmt_system.Models;

public class SerialNumbersController : Controller
{
    private readonly ElectronicsInventoryDbContext _context;

    public SerialNumbersController(ElectronicsInventoryDbContext context)
    {
        _context = context;
    }

    // SHOW
    public IActionResult Index()
    {
        int? companyId = HttpContext.Session.GetInt32("CompanyId");

        var data = _context.SerialNumbers
            .Where(s => s.CompanyId == companyId)
            .Include(s => s.Variant)
            .Include(s => s.Batch)
            .ToList();

        ViewBag.Variants = _context.ProductVariants
            .Where(v => v.CompanyId == companyId).ToList();

        ViewBag.Batches = _context.Batches
            .Where(b => b.CompanyId == companyId).ToList();

        return View(data);
    }

    // CREATE
    [HttpPost]
    public IActionResult Create(SerialNumber s)
    {
        int? companyId = HttpContext.Session.GetInt32("CompanyId");

        s.CompanyId = companyId ?? 0;
        s.Status = "Available";

        _context.SerialNumbers.Add(s);
        _context.SaveChanges();

        return RedirectToAction("Index");
    }

    // UPDATE
    [HttpPost]
    public IActionResult Update(SerialNumber s)
    {
        var existing = _context.SerialNumbers.Find(s.SerialId);

        if (existing != null)
        {
            existing.VariantId = s.VariantId;
            existing.BatchId = s.BatchId;
            existing.SerialNumber1 = s.SerialNumber1;
            existing.Status = s.Status;

            _context.SaveChanges();
        }

        return RedirectToAction("Index");
    }

    // DELETE
    public IActionResult Delete(int id)
    {
        var item = _context.SerialNumbers.Find(id);

        if (item != null)
        {
            _context.SerialNumbers.Remove(item);
            _context.SaveChanges();
        }

        return RedirectToAction("Index");
    }
}