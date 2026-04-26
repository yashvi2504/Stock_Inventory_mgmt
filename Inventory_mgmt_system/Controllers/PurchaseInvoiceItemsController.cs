using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Inventory_mgmt_system.Models;

public class PurchaseInvoiceItemsController : Controller
{
    private readonly ElectronicsInventoryDbContext _context;

    public PurchaseInvoiceItemsController(ElectronicsInventoryDbContext context)
    {
        _context = context;
    }

    // ================== SHOW ==================
    public IActionResult Index()
    {
        int? companyId = HttpContext.Session.GetInt32("CompanyId");

        var data = _context.PurchaseInvoiceItems
            .Include(x => x.PurchaseInvoice)
            .Include(x => x.Variant)
            .ThenInclude(v => v.Product)
            .ToList();

        ViewBag.Invoices = _context.PurchaseInvoices
            .Where(x => x.CompanyId == companyId)
            .ToList();

        // 🔥 PRODUCTS WITHOUT VARIANTS
        var products = _context.Products
            .Where(p => p.CompanyId == companyId &&
                !_context.ProductVariants.Any(v => v.ProductId == p.ProductId))
            .Select(p => new
            {
                Id = p.ProductId,
                Name = p.ProductName,
                Type = "Product"
            });

        // 🔥 VARIANTS
        var variants = _context.ProductVariants
            .Include(v => v.Product)
            .Where(v => v.CompanyId == companyId)
            .Select(v => new
            {
                Id = v.VariantId,
                Name = v.Product.ProductName + " - " + v.VariantName,
                Type = "Variant"
            });

        ViewBag.Items = products.Concat(variants).ToList();

        return View(data);
    }

    // ================== CREATE ==================
    [HttpPost]
    public IActionResult Create(int ItemId, PurchaseInvoiceItem item)
    {
        var invoice = _context.PurchaseInvoices
            .FirstOrDefault(x => x.PurchaseInvoiceId == item.PurchaseInvoiceId);

        int companyId = invoice?.CompanyId ?? 0;

        // 🔥 CHECK VARIANT OR PRODUCT
        var variant = _context.ProductVariants.Find(ItemId);

        if (variant != null)
        {
            item.VariantId = variant.VariantId;
        }
        else
        {
            // PRODUCT SELECTED → CREATE AUTO VARIANT
            var newVariant = new ProductVariant()
            {
                ProductId = ItemId,
                VariantName = "Auto",
                CompanyId = companyId
            };

            _context.ProductVariants.Add(newVariant);
            _context.SaveChanges();

            item.VariantId = newVariant.VariantId;
        }

        // 🔥 CALCULATE
        item.LineTotal =
            (item.Quantity ?? 0) *
            (item.Rate ?? 0) *
            (1 + (item.Gstpercent ?? 0) / 100);

        // 1️⃣ SAVE ITEM
        _context.PurchaseInvoiceItems.Add(item);
        _context.SaveChanges();

        // 2️⃣ CREATE BATCH
        var batch = new Batch()
        {
            CompanyId = companyId,
            VariantId = item.VariantId,
            BatchNumber = "BATCH-" + DateTime.Now.Ticks,
            PurchaseInvoiceId = item.PurchaseInvoiceId,
            MfgDate = DateOnly.FromDateTime(DateTime.Now),
            ExpiryDate = DateOnly.FromDateTime(DateTime.Now.AddYears(1)),
            QuantityPurchased = item.Quantity,
            QuantityAvailable = item.Quantity
        };

        _context.Batches.Add(batch);
        _context.SaveChanges();

        // 3️⃣ STOCK TRANSACTION
        var stock = new StockTransaction()
        {
            CompanyId = companyId,
            VariantId = item.VariantId,
            BatchId = batch.BatchId,
            TransactionType = "Purchase",
            ReferenceId = item.PurchaseInvoiceId,
            QuantityIn = item.Quantity,
            QuantityOut = 0,
            TransactionDate = DateTime.Now
        };

        _context.StockTransactions.Add(stock);
        _context.SaveChanges();

        return RedirectToAction("Index");
    }

    // ================== UPDATE ==================
    [HttpPost]
    public IActionResult Update(PurchaseInvoiceItem item)
    {
        var existing = _context.PurchaseInvoiceItems
            .FirstOrDefault(x => x.PurchaseInvoiceItemId == item.PurchaseInvoiceItemId);

        if (existing != null)
        {
            existing.Quantity = item.Quantity;
            existing.Rate = item.Rate;
            existing.Gstpercent = item.Gstpercent;

            existing.LineTotal =
                (item.Quantity ?? 0) *
                (item.Rate ?? 0) *
                (1 + (item.Gstpercent ?? 0) / 100);

            _context.SaveChanges();
        }

        return RedirectToAction("Index");
    }

    // ================== DELETE ==================
    public IActionResult Delete(int id)
    {
        var item = _context.PurchaseInvoiceItems.Find(id);

        if (item != null)
        {
            _context.PurchaseInvoiceItems.Remove(item);
            _context.SaveChanges();
        }

        return RedirectToAction("Index");
    }
}