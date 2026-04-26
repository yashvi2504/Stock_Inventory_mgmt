using Inventory_mgmt_system.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Inventory_mgmt_system.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ElectronicsInventoryDbContext _context;

        public DashboardController(ElectronicsInventoryDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // ✅ TOTAL PRODUCTS
            ViewBag.TotalProducts = _context.Products.Count();

            // ✅ TOTAL SALES
            ViewBag.TotalSales = _context.SalesInvoices
                .Sum(x => x.GrandTotal ?? 0);

            // ✅ TOTAL PURCHASE
            ViewBag.TotalPurchase = _context.PurchaseInvoices
                .Sum(x => x.GrandTotal ?? 0);
            // SALES DATA
            var sales = _context.SalesInvoices
                .Where(x => x.InvoiceDate != null)
                .GroupBy(x => x.InvoiceDate.Value.Month)
                .Select(g => new
                {
                    Month = g.Key,
                    Total = g.Sum(x => x.GrandTotal ?? 0)
                })
                .ToList();

            // PURCHASE DATA
            var purchase = _context.PurchaseInvoices
    .Where(x => x.PurchaseDate != null)
    .GroupBy(x => x.PurchaseDate.Value.Month)
    .Select(g => new
    {
        Month = g.Key,
        Total = g.Sum(x => x.GrandTotal ?? 0)
    })
    .ToList();

            // ALL MONTHS (1–12)
            var months = Enumerable.Range(1, 12).ToList();

            // MATCH DATA MONTH-WISE
            var salesList = months.Select(m =>
                sales.FirstOrDefault(x => x.Month == m)?.Total ?? 0).ToList();

            var purchaseList = months.Select(m =>
                purchase.FirstOrDefault(x => x.Month == m)?.Total ?? 0).ToList();

            ViewBag.Months = months;
            ViewBag.Sales = salesList;
            ViewBag.Purchase = purchaseList;
            // ✅ RECENT PURCHASE ORDERS
            ViewBag.RecentPurchases = _context.PurchaseInvoices
                .Include(x => x.Supplier)
                .OrderByDescending(x => x.PurchaseDate)
                .Take(5)
                .ToList();

            // ✅ LOW STOCK ITEMS (from batches)
            ViewBag.LowStock = _context.Batches
                .Include(b => b.Variant)
                .ThenInclude(v => v.Product)
                .Where(b => b.QuantityAvailable <= 5)
                .ToList();

            // ✅ LATEST SALES INVOICES
            ViewBag.LatestInvoices = _context.SalesInvoices
                .Include(x => x.Customer)
                .OrderByDescending(x => x.InvoiceDate)
                .Take(5)
                .ToList();
            return View();
        }
    }
}