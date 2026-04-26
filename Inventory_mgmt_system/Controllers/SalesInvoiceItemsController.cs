using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Inventory_mgmt_system.Models;

public class SalesInvoiceItemsController : Controller
{
    private readonly ElectronicsInventoryDbContext _context;

    public SalesInvoiceItemsController(ElectronicsInventoryDbContext context)
    {
        _context = context;
    }

    // SHOW
    public IActionResult Index()
    {
        var list = _context.SalesInvoiceItems
            .Include(x => x.SalesInvoice)
            .Include(x => x.Variant)
             .ThenInclude(v => v.Product)   // ✅ THIS IS THE KEY
            .Include(x => x.Batch)
            .ToList();

        ViewBag.Invoices = _context.SalesInvoices.ToList();
        var variants = _context.ProductVariants
     .Include(v => v.Product)
     .Select(v => new
     {
         Id = v.VariantId,
         Name = v.Product.ProductName + " - " + v.VariantName
     })
     .ToList();

        var productsWithoutVariants = _context.Products
            .Where(p => !_context.ProductVariants.Any(v => v.ProductId == p.ProductId))
            .Select(p => new
            {
                Id = p.ProductId * -1,   // 🔥 negative ID to differentiate
                Name = p.ProductName
            })
            .ToList();

        ViewBag.Variants = variants.Concat(productsWithoutVariants).ToList();
        ViewBag.Batches = _context.Batches.ToList();

        return View(list);
    }

    [HttpPost]
    public IActionResult Create(SalesInvoiceItem item)
    {
        // 🔥 CALC
        decimal rate = item.Rate ?? 0;
        int qty = item.Quantity ?? 0;
        decimal gstPer = item.Gstpercent ?? 0;

        decimal total = rate * qty;
        decimal gstAmt = (total * gstPer) / 100;

        item.Gstamount = gstAmt;
        item.LineTotal = total + gstAmt;

        // 🔥 GET OLDEST BATCH (FIFO)
        var batch = _context.Batches
            .Where(b => b.VariantId == item.VariantId && b.QuantityAvailable > 0)
            .OrderBy(b => b.BatchId) // oldest first
            .FirstOrDefault();

        if (batch == null)
        {
            TempData["error"] = "No stock available!";
            return RedirectToAction("Index");
        }

        // ❗ CHECK STOCK
        if ((batch.QuantityAvailable ?? 0) < qty)
        {
            TempData["error"] = "Not enough stock!";
            return RedirectToAction("Index");
        }

        // ✅ ASSIGN AUTO
        item.BatchId = batch.BatchId;

        // 🔥 REDUCE STOCK
        batch.QuantityAvailable -= qty;

        _context.SalesInvoiceItems.Add(item);
        _context.SaveChanges();

        // 🔥 STOCK TRANSACTION
        var invoice = _context.SalesInvoices.Find(item.SalesInvoiceId);

        var stock = new StockTransaction()
        {
            CompanyId = invoice?.CompanyId ?? 0,
            VariantId = item.VariantId,
            BatchId = batch.BatchId,
            TransactionType = "Sale",
            ReferenceId = item.SalesInvoiceId,
            QuantityIn = 0,
            QuantityOut = qty,
            TransactionDate = DateTime.Now
        };

        _context.StockTransactions.Add(stock);
        _context.SaveChanges();
        // UPDATE INVOICE TOTAL
        var invoicetotal = _context.SalesInvoiceItems
            .Where(x => x.SalesInvoiceId == item.SalesInvoiceId)
            .Sum(x => x.LineTotal ?? 0);

        var invoiceUpdate = _context.SalesInvoices
            .FirstOrDefault(x => x.SalesInvoiceId == item.SalesInvoiceId);

        if (invoiceUpdate != null)
        {
            invoiceUpdate.SubTotal = invoicetotal;
            invoiceUpdate.GrandTotal = invoicetotal;
            _context.SaveChanges();
        }


        return RedirectToAction("Index");
    }
    // UPDATE
    [HttpPost]
    public IActionResult Update(SalesInvoiceItem item)
    {
        var existing = _context.SalesInvoiceItems.Find(item.SalesInvoiceItemId);

        if (existing != null)
        {
            var batch = _context.Batches.Find(existing.BatchId);

            // 🔥 RETURN OLD QTY
            if (batch != null)
            {
                batch.QuantityAvailable += existing.Quantity ?? 0;
            }

            // 🔥 APPLY NEW QTY
            if (batch != null)
            {
                if ((batch.QuantityAvailable ?? 0) < (item.Quantity ?? 0))
                {
                    TempData["error"] = "Not enough stock!";
                    return RedirectToAction("Index");
                }

                batch.QuantityAvailable -= item.Quantity ?? 0;
            }

            existing.VariantId = item.VariantId;
            existing.BatchId = item.BatchId;
            existing.Quantity = item.Quantity;
            existing.Rate = item.Rate;
            existing.Gstpercent = item.Gstpercent;

            decimal total = (item.Quantity ?? 0) * (item.Rate ?? 0);
            decimal gstAmt = (total * (item.Gstpercent ?? 0)) / 100;

            existing.Gstamount = gstAmt;
            existing.LineTotal = total + gstAmt;

            _context.SaveChanges();
            var invoiceTotal = _context.SalesInvoiceItems
    .Where(x => x.SalesInvoiceId == existing.SalesInvoiceId)
    .Sum(x => x.LineTotal ?? 0);

            var invoiceUpdate = _context.SalesInvoices
                .FirstOrDefault(x => x.SalesInvoiceId == existing.SalesInvoiceId);

            if (invoiceUpdate != null)
            {
                invoiceUpdate.SubTotal = invoiceTotal;
                invoiceUpdate.GrandTotal = invoiceTotal;
                _context.SaveChanges();
            }
        }

        return RedirectToAction("Index");
    }
    // DELETE
    public IActionResult Delete(int id)
    {
        var item = _context.SalesInvoiceItems.Find(id);

        if (item != null)
        {
            int invoiceId = item.SalesInvoiceId;

            var batch = _context.Batches.Find(item.BatchId);
            if (batch != null)
            {
                batch.QuantityAvailable += item.Quantity ?? 0;
            }

            _context.SalesInvoiceItems.Remove(item);
            _context.SaveChanges();

            // 🔥 UPDATE TOTAL
            var invoiceTotal = _context.SalesInvoiceItems
                .Where(x => x.SalesInvoiceId == invoiceId)
                .Sum(x => x.LineTotal ?? 0);

            var invoiceUpdate = _context.SalesInvoices
                .FirstOrDefault(x => x.SalesInvoiceId == invoiceId);

            if (invoiceUpdate != null)
            {
                invoiceUpdate.SubTotal = invoiceTotal;
                invoiceUpdate.GrandTotal = invoiceTotal;
                _context.SaveChanges();
            }
        }

        return RedirectToAction("Index");
    }
}