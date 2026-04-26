using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Inventory_mgmt_system.Models;

public class StockTransactionsController : Controller
{
    private readonly ElectronicsInventoryDbContext _context;

    public StockTransactionsController(ElectronicsInventoryDbContext context)
    {
        _context = context;
    }

    // SHOW
    public IActionResult Index()
    {
        int? companyId = HttpContext.Session.GetInt32("CompanyId");

        var list = _context.StockTransactions
            .Where(x => x.CompanyId == companyId)
            .Include(x => x.Variant)
            .Include(x => x.Warehouse)
            .ToList();

        ViewBag.Variants = _context.ProductVariants.ToList();
        ViewBag.Warehouses = _context.Warehouses.ToList();

        return View(list);
    }

    // CREATE
    [HttpPost]
    public IActionResult Create(StockTransaction t, int Quantity)
    {
        int? companyId = HttpContext.Session.GetInt32("CompanyId");

        t.CompanyId = companyId ?? 0;
        t.TransactionDate = DateTime.Now;

        if (t.TransactionType == "Purchase")
        {
            t.QuantityIn = Quantity;
            t.QuantityOut = 0;
        }
        else
        {
            t.QuantityOut = Quantity;
            t.QuantityIn = 0;
        }

        _context.StockTransactions.Add(t);
        _context.SaveChanges();

        return RedirectToAction("Index");
    }

    // UPDATE
    [HttpPost]
    public IActionResult Update(StockTransaction t, int Quantity)
    {
        var existing = _context.StockTransactions.Find(t.TransactionId);

        if (existing != null)
        {
            existing.VariantId = t.VariantId;
            existing.WarehouseId = t.WarehouseId;
            existing.TransactionType = t.TransactionType;

            if (t.TransactionType == "Purchase")
            {
                existing.QuantityIn = Quantity;
                existing.QuantityOut = 0;
            }
            else
            {
                existing.QuantityOut = Quantity;
                existing.QuantityIn = 0;
            }

            _context.SaveChanges();
        }

        return RedirectToAction("Index");
    }

    // DELETE
    public IActionResult Delete(int id)
    {
        var item = _context.StockTransactions.Find(id);

        if (item != null)
        {
            _context.StockTransactions.Remove(item);
            _context.SaveChanges();
        }

        return RedirectToAction("Index");
    }
}