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

    public IActionResult Index(int? invoiceId)
    {
        int? companyId = HttpContext.Session.GetInt32("CompanyId");

        var data = _context.PurchaseInvoiceItems
            .Include(x => x.PurchaseInvoice)
            .Include(x => x.Variant)
            .ThenInclude(v => v.Product)
            .Where(x => invoiceId == null || x.PurchaseInvoiceId == invoiceId)
            .ToList();

        ViewBag.InvoiceId = invoiceId;

        ViewBag.Invoices = _context.PurchaseInvoices
            .Where(x => x.CompanyId == companyId)
            .ToList();

        // SAME AS YOUR CODE (KEEP THIS)
        var variants = _context.ProductVariants
            .Include(v => v.Product)
            .Where(v => v.CompanyId == companyId)
            .Select(v => new
            {
                Id = v.VariantId,
                Name = v.Product.ProductName + " - " + v.VariantName,
                Price = (decimal?)v.PurchasePrice,
                Gst = (decimal?)v.Gst
            });

        var products = _context.Products
            .Where(p => p.CompanyId == companyId &&
                !_context.ProductVariants.Any(v => v.ProductId == p.ProductId))
            .Select(p => new
            {
                Id = p.ProductId,
                Name = p.ProductName,
                Price = (decimal?)0,
                Gst = (decimal?)0
            });

        ViewBag.Items = variants.Concat(products).ToList();

        return View(data);
    }
    // 🔥 CREATE (MOST IMPORTANT)
    [HttpPost]
    public IActionResult Create(PurchaseInvoiceItem item)
    {
        var invoice = _context.PurchaseInvoices
            .FirstOrDefault(x => x.PurchaseInvoiceId == item.PurchaseInvoiceId);

        int companyId = invoice.CompanyId;

        // 🔥 CHECK: does variant exist?
        var variant = _context.ProductVariants
            .FirstOrDefault(v => v.VariantId == item.VariantId);

        if (variant == null)
        {
            // 👉 THIS IS PRODUCT → create variant

            var newVariant = new ProductVariant
            {
                ProductId = item.VariantId, // product id comes here
                CompanyId = companyId,
                VariantName = "Default",
                SellingPrice = item.Rate ?? 0,
                Gst = item.Gstpercent ?? 0
            };

            _context.ProductVariants.Add(newVariant);
            _context.SaveChanges();

            // 👉 replace productId with real VariantId
            item.VariantId = newVariant.VariantId;
        }

        // ✅ CALCULATE
        item.LineTotal =
      (item.Quantity ?? 0) *
      (item.Rate ?? 0);

        _context.PurchaseInvoiceItems.Add(item);
        _context.SaveChanges();

        // ✅ BATCH
        var batch = new Batch
        {
            CompanyId = companyId,
            VariantId = item.VariantId,
            BatchNumber = "BATCH-" + DateTime.Now.Ticks,
            PurchaseInvoiceId = item.PurchaseInvoiceId,
            QuantityPurchased = item.Quantity,
            QuantityAvailable = item.Quantity
        };

        _context.Batches.Add(batch);
        _context.SaveChanges();

        // ✅ STOCK
        var stock = new StockTransaction
        {
            CompanyId = companyId,
            VariantId = item.VariantId,
            BatchId = batch.BatchId,
            TransactionType = "Purchase",
            QuantityIn = item.Quantity,
            QuantityOut = 0,
            TransactionDate = DateTime.Now
        };

        _context.StockTransactions.Add(stock);
        _context.SaveChanges();

        UpdatePurchaseTotal(item.PurchaseInvoiceId);

        return RedirectToAction("Index", new { invoiceId = item.PurchaseInvoiceId });
    }
    // 🔥 UPDATE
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

            // 🔥 UPDATE BATCH ALSO
            var batch = _context.Batches
                .FirstOrDefault(b => b.PurchaseInvoiceId == existing.PurchaseInvoiceId
                                  && b.VariantId == existing.VariantId);

            if (batch != null)
            {
                batch.QuantityPurchased = item.Quantity;
                batch.QuantityAvailable = item.Quantity;
            }

            _context.SaveChanges();

            UpdatePurchaseTotal(existing.PurchaseInvoiceId);
        }

        return RedirectToAction("Index");
    }

    // 🔥 DELETE
    public IActionResult Delete(int id)
    {
        var item = _context.PurchaseInvoiceItems.Find(id);

        if (item != null)
        {
            var batch = _context.Batches
                .FirstOrDefault(b => b.PurchaseInvoiceId == item.PurchaseInvoiceId
                                  && b.VariantId == item.VariantId);

            if (batch != null)
                _context.Batches.Remove(batch);

            _context.PurchaseInvoiceItems.Remove(item);
            _context.SaveChanges();

            UpdatePurchaseTotal(item.PurchaseInvoiceId);
        }

        return RedirectToAction("Index");
    }

    // 🔥 TOTAL CALCULATION
    private void UpdatePurchaseTotal(int invoiceId)
    {
        var invoice = _context.PurchaseInvoices
            .FirstOrDefault(x => x.PurchaseInvoiceId == invoiceId);

        if (invoice != null)
        {
            decimal subTotal = _context.PurchaseInvoiceItems
                .Where(x => x.PurchaseInvoiceId == invoiceId)
                .Sum(x => (x.Quantity ?? 0) * (x.Rate ?? 0));

            decimal gstAmount = _context.PurchaseInvoiceItems
                .Where(x => x.PurchaseInvoiceId == invoiceId)
                .Sum(x =>
                    ((x.Quantity ?? 0) * (x.Rate ?? 0))
                    * (x.Gstpercent ?? 0) / 100);

            invoice.SubTotal = subTotal;
            invoice.Gstamount = gstAmount;

            invoice.GrandTotal =
                subTotal +
                gstAmount +
                (invoice.TransportCost ?? 0);

            _context.SaveChanges();
        }
    }
}