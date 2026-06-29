using Inventory_mgmt_system.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Inventory_mgmt_system.Controllers
{
    public class StockReportController : Controller
    {
        private readonly ElectronicsInventoryDbContext _context;

        public StockReportController(ElectronicsInventoryDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(int? variantId)
        {
            int? companyId =
                HttpContext.Session.GetInt32("CompanyId");

            var query = _context.ProductVariants
                .Include(x => x.Product)
                .Where(x => x.CompanyId == companyId);

            // Filter by selected variant
            if (variantId.HasValue)
            {
                query = query.Where(x => x.VariantId == variantId);
            }

            var report = query
                .Select(x => new StockReportDto
                {
                    ProductName = x.Product.ProductName,

                    VariantName = x.VariantName,

                    PurchasedQty =
                        _context.Batches
                        .Where(b => b.VariantId == x.VariantId)
                        .Sum(b => (int?)b.QuantityPurchased) ?? 0,

                    SoldQty =
                        _context.SalesInvoiceItems
                        .Where(s => s.VariantId == x.VariantId)
                        .Sum(s => (int?)s.Quantity) ?? 0,

                    AvailableQty =
                        _context.Batches
                        .Where(b => b.VariantId == x.VariantId)
                        .Sum(b => (int?)b.QuantityAvailable) ?? 0
                })
                .ToList();

            // Dropdown data
            ViewBag.Variants = _context.ProductVariants
                .Include(x => x.Product)
                .Where(x => x.CompanyId == companyId)
                .OrderBy(x => x.Product.ProductName)
                .ToList();

            // Keep selected value
            ViewBag.SelectedVariantId = variantId;

            ViewBag.TotalInventoryValue =
                _context.Batches
                .Include(b => b.Variant)
                .Where(b => b.CompanyId == companyId)
                .Sum(b => b.QuantityAvailable * (b.Variant.PurchasePrice ?? 0));

            return View(report);
        }
    }
}