using Inventory_mgmt_system.Models;
using Microsoft.AspNetCore.Mvc;

namespace Inventory_mgmt_system.Controllers
{
    public class SalesReturnController : Controller
    {
        private readonly ElectronicsInventoryDbContext _context;

        public SalesReturnController(
            ElectronicsInventoryDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var data =
                _context.SalesReturns.ToList();

            return View(data);
        }

        public IActionResult Create(int invoiceId)
        {
            ViewBag.InvoiceId = invoiceId;

            return View();
        }

        [HttpPost]
        public IActionResult Create(
            int invoiceId,
            decimal returnAmount,
            string reason)
        {
            var invoice =
                _context.SalesInvoices
                .FirstOrDefault(x =>
                    x.SalesInvoiceId == invoiceId);

            if (invoice == null)
            {
                return NotFound();
            }

            SalesReturn sr =
                new SalesReturn
                {
                    SalesInvoiceId = invoiceId,

                    CustomerId =
                        invoice.CustomerId,

                    ReturnDate =
                        DateTime.Now,

                    ReturnAmount =
                        returnAmount,

                    Reason =
                        reason
                };

            _context.SalesReturns.Add(sr);

            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}