using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Inventory_mgmt_system.Models;

public class ProductVariantsController : Controller
{
    private readonly ElectronicsInventoryDbContext _context;

    public ProductVariantsController(ElectronicsInventoryDbContext context)
    {
        _context = context;
    }

    // SHOW
    public IActionResult Index()
    {
        int? companyId = HttpContext.Session.GetInt32("CompanyId");

        var list = _context.ProductVariants
            .Where(p => p.CompanyId == companyId)
            .Include(p => p.Product)
            .ToList();

        ViewBag.Products = _context.Products
            .Where(p => p.CompanyId == companyId)
            .ToList();

        return View(list);
    }

    // CREATE
    [HttpPost]
    public IActionResult Create(ProductVariant variant)
    {
        int? companyId = HttpContext.Session.GetInt32("CompanyId");

        variant.CompanyId = companyId ?? 0;

        _context.ProductVariants.Add(variant);
        _context.SaveChanges();

        return RedirectToAction("Index");
    }

    // UPDATE
    [HttpPost]
    public IActionResult Update(ProductVariant variant)
    {
        var existing = _context.ProductVariants.Find(variant.VariantId);

        if (existing != null)
        {
            existing.ProductId = variant.ProductId;
            existing.VariantName = variant.VariantName;
            existing.PurchasePrice = variant.PurchasePrice;
            existing.SellingPrice = variant.SellingPrice;
            existing.Gst = variant.Gst;

            _context.SaveChanges();
        }

        return RedirectToAction("Index");
    }

    // DELETE
    public IActionResult Delete(int id)
    {
        var item = _context.ProductVariants.Find(id);

        if (item != null)
        {
            _context.ProductVariants.Remove(item);
            _context.SaveChanges();
        }

        return RedirectToAction("Index");
    }
}