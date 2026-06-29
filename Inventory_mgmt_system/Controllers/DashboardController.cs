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
            int? companyId = HttpContext.Session.GetInt32("CompanyId");
            int? financialYearId =
    HttpContext.Session.GetInt32("FinancialYearId");
            if (companyId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var today = DateTime.Today;

            // TOTALS
            ViewBag.TotalProducts =
                _context.Products
                .Count(x => x.CompanyId == companyId);

            ViewBag.TotalCustomers =
                _context.Customers
                .Count(x => x.CompanyId == companyId);

            ViewBag.TotalSuppliers =
                _context.Suppliers
                .Count(x => x.CompanyId == companyId);
            ViewBag.TotalSales =
                _context.SalesInvoices
                .Where(x =>
                    x.CompanyId == companyId &&
                    x.FinancialYearId == financialYearId)
                .Sum(x => x.GrandTotal ?? 0);

            ViewBag.TotalPurchase =
          _context.PurchaseInvoices
          .Where(x =>
              x.CompanyId == companyId &&
              x.FinancialYearId == financialYearId)
          .Sum(x => x.GrandTotal ?? 0);

            ViewBag.TotalProfit =
                (_context.SalesInvoices
                    .Where(x => x.CompanyId == companyId)
                    .Sum(x => x.GrandTotal ?? 0))
                -
                (_context.PurchaseInvoices
                    .Where(x => x.CompanyId == companyId)
                    .Sum(x => x.GrandTotal ?? 0));

            // TODAY SALES
            ViewBag.TodaySales =
                _context.SalesInvoices
               .Where(x =>
    x.CompanyId == companyId &&
    x.FinancialYearId == financialYearId &&
    x.InvoiceDate.HasValue &&
    x.InvoiceDate.Value.Date == today)
                .Sum(x => x.GrandTotal ?? 0);

            // TODAY PURCHASE
            ViewBag.TodayPurchase =
                _context.PurchaseInvoices
               .Where(x =>
    x.CompanyId == companyId &&
    x.FinancialYearId == financialYearId &&
    x.PurchaseDate.HasValue &&
    x.PurchaseDate.Value.Date == today)
                .Sum(x => x.GrandTotal ?? 0);

            // PENDING RECEIVABLE
            ViewBag.PendingReceivable =
                (_context.SalesInvoices
                    .Where(x => x.CompanyId == companyId)
                    .Sum(x => x.GrandTotal ?? 0))
                -
                (_context.InvoicePayments
                    .Include(x => x.SalesInvoice)
                    .Where(x => x.SalesInvoice.CompanyId == companyId)
                    .Sum(x => x.AmountPaid ?? 0));

            // SALES CHART
            var sales = _context.SalesInvoices
           .Where(x =>
    x.CompanyId == companyId &&
    x.FinancialYearId == financialYearId &&
    x.InvoiceDate != null)
                .GroupBy(x => x.InvoiceDate.Value.Month)
                .Select(g => new
                {
                    Month = g.Key,
                    Total = g.Sum(x => x.GrandTotal ?? 0)
                })
                .ToList();
            int CompanyId =
                HttpContext.Session.GetInt32("CompanyId") ?? 0;

            ViewBag.Receivable =
            (
                _context.SalesInvoices
                    .Where(x => x.CompanyId == companyId)
                    .Sum(x => x.GrandTotal) ?? 0
            )
            -
            (
                _context.InvoicePayments
                    .Where(x => x.SalesInvoice.CompanyId == companyId)
                    .Sum(x => x.AmountPaid) ?? 0
            );

            ViewBag.Payable =
            (
                _context.PurchaseInvoices
                    .Where(x => x.CompanyId == companyId)
                    .Sum(x => x.GrandTotal) ?? 0
            )
            -
            (
                _context.SupplierPayments
                    .Where(x => x.PurchaseInvoice.CompanyId == companyId)
                    .Sum(x => x.AmountPaid) ?? 0
            );
            // PURCHASE CHART
            var purchase = _context.PurchaseInvoices
.Where(x =>
    x.CompanyId == companyId &&
    x.FinancialYearId == financialYearId &&
    x.PurchaseDate != null)
                .GroupBy(x => x.PurchaseDate.Value.Month)
                .Select(g => new
                {
                    Month = g.Key,
                    Total = g.Sum(x => x.GrandTotal ?? 0)
                })
                .ToList();

            var months = Enumerable.Range(1, 12).ToList();

            var salesList = months
                .Select(m =>
                    sales.FirstOrDefault(x => x.Month == m)?.Total ?? 0)
                .ToList();

            var purchaseList = months
                .Select(m =>
                    purchase.FirstOrDefault(x => x.Month == m)?.Total ?? 0)
                .ToList();

            ViewBag.Months = months;
            ViewBag.Sales = salesList;
            ViewBag.Purchase = purchaseList;

            // RECENT PURCHASES
            ViewBag.RecentPurchases =
                _context.PurchaseInvoices
                .Include(x => x.Supplier)
               .Where(x =>
    x.CompanyId == companyId &&
    x.FinancialYearId == financialYearId)
                .OrderByDescending(x => x.PurchaseDate)
                .Take(5)
                .ToList();

            // LOW STOCK
            ViewBag.LowStock =
                _context.Batches
                .Include(x => x.Variant)
                .ThenInclude(x => x.Product)
                .Where(x =>
                    x.QuantityAvailable <= 5 &&
                    x.CompanyId == companyId)
                .ToList();

            // LATEST SALES INVOICES
            ViewBag.LatestInvoices =
                _context.SalesInvoices
                .Include(x => x.Customer)
             .Where(x =>
    x.CompanyId == companyId &&
    x.FinancialYearId == financialYearId)
                .OrderByDescending(x => x.InvoiceDate)
                .Take(5)
                .ToList();

            return View();
        }
    }
}