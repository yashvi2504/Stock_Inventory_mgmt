using Inventory_mgmt_system.Models;
using Microsoft.AspNetCore.Mvc;

namespace Inventory_mgmt_system.Controllers
{
    public class AnalyticsController : Controller
    {
        //public IActionResult Index()
        //{
        //    return View();
        //}
        private readonly ElectronicsInventoryDbContext _context;

        public AnalyticsController(
            ElectronicsInventoryDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            decimal sales =
                _context.SalesInvoices
                .Sum(x => x.GrandTotal ?? 0);

            decimal purchases =
                _context.PurchaseInvoices
                .Sum(x => x.GrandTotal ?? 0);

            ViewBag.TotalSales = sales;
            ViewBag.TotalPurchases = purchases;
            ViewBag.Profit = sales - purchases;

            return View();
        }
    }
}

