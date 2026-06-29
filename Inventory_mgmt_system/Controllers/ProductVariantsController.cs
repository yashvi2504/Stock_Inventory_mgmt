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
    public IActionResult Index(string search)
    {
        int? companyId = HttpContext.Session.GetInt32("CompanyId");

        var variants = _context.ProductVariants
            .Where(p => p.CompanyId == companyId)
            .Include(p => p.Product)
            .AsQueryable();

        if (!string.IsNullOrEmpty(search))
        {
            variants = variants.Where(x =>
                x.VariantName.Contains(search) ||
                x.Product.ProductName.Contains(search));
        }

        ViewBag.Search = search;

        ViewBag.Products = _context.Products
            .Where(p => p.CompanyId == companyId)
            .ToList();

        return View(variants.ToList());
    }

    // CREATE
    [HttpPost]
    public IActionResult Create(ProductVariant variant)
    {
        int? companyId = HttpContext.Session.GetInt32("CompanyId");

        variant.CompanyId = companyId ?? 0;
        var exists = _context.ProductVariants.Any(x =>
    x.ProductId == variant.ProductId &&
    x.VariantName == variant.VariantName &&
    x.CompanyId == variant.CompanyId);

        if (exists)
        {
            return BadRequest("Variant already exists for this product");
        }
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