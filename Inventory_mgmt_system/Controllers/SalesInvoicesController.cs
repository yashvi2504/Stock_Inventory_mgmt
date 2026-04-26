using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Inventory_mgmt_system.Models;

namespace Inventory_mgmt_system.Controllers
{
    public class SalesInvoicesController : Controller
    {
        private readonly ElectronicsInventoryDbContext _context;

        public SalesInvoicesController(ElectronicsInventoryDbContext context)
        {
            _context = context;
        }

        // SHOW
        public IActionResult Index()
        {
            int? companyId = HttpContext.Session.GetInt32("CompanyId");

            var list = _context.SalesInvoices
                .Where(s => s.CompanyId == companyId)
                .Include(s => s.Customer)
                .ToList();

            ViewBag.Customers = _context.Customers
                .Where(c => c.CompanyId == companyId)
                .ToList();

            return View(list);
        }

        // CREATE
        [HttpPost]
        public IActionResult Create(SalesInvoice invoice)
        {
            int? companyId = HttpContext.Session.GetInt32("CompanyId");

            invoice.CompanyId = companyId ?? 0;

            // 🔥 AUTO CALCULATION
            invoice.GrandTotal =
                (invoice.SubTotal ?? 0)
                + (invoice.Gstamount ?? 0)
                - (invoice.DiscountAmount ?? 0)
                + (invoice.TransportCharges ?? 0);

            _context.SalesInvoices.Add(invoice);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // UPDATE
        [HttpPost]
        public IActionResult Update(SalesInvoice invoice)
        {
            var existing = _context.SalesInvoices.Find(invoice.SalesInvoiceId);

            if (existing != null)
            {
                existing.CustomerId = invoice.CustomerId;
                existing.InvoiceNumber = invoice.InvoiceNumber;
                existing.InvoiceDate = invoice.InvoiceDate;
                existing.SubTotal = invoice.SubTotal;
                existing.Gstamount = invoice.Gstamount;
                existing.DiscountAmount = invoice.DiscountAmount;
                existing.TransportCharges = invoice.TransportCharges;

                invoice.SubTotal = 0;
                invoice.GrandTotal = 0;

                existing.PaymentStatus = invoice.PaymentStatus;

                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        // DELETE
        public IActionResult Delete(int id)
        {
            var item = _context.SalesInvoices.Find(id);

            if (item != null)
            {
                _context.SalesInvoices.Remove(item);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}