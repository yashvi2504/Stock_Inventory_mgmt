using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Inventory_mgmt_system.Models;

namespace Inventory_mgmt_system.Controllers
{
    public class InvoicePaymentsController : Controller
    {
        private readonly ElectronicsInventoryDbContext _context;

        public InvoicePaymentsController(ElectronicsInventoryDbContext context)
        {
            _context = context;
        }

        // ✅ SHOW
        public IActionResult Index()
        {
            var list = _context.InvoicePayments
                .Include(x => x.SalesInvoice)
                .ToList();

            ViewBag.Invoices = _context.SalesInvoices.ToList();

            return View(list);
        }

        // ✅ CREATE PAYMENT
        [HttpPost]
        public IActionResult Create(InvoicePayment payment)
        {
            var invoice = _context.SalesInvoices
                .FirstOrDefault(x => x.SalesInvoiceId == payment.SalesInvoiceId);

            if (invoice == null)
                return NotFound();

            // 🔥 TOTAL PAID SO FAR
            var totalPaid = _context.InvoicePayments
                .Where(x => x.SalesInvoiceId == payment.SalesInvoiceId)
                .Sum(x => x.AmountPaid ?? 0);

            decimal grandTotal = invoice.GrandTotal ?? 0;
            decimal newTotalPaid = totalPaid + (payment.AmountPaid ?? 0);

            // ❌ PREVENT OVERPAYMENT
            if (newTotalPaid > grandTotal)
            {
                TempData["error"] = "Payment exceeds invoice amount!";
                return RedirectToAction("Index");
            }

            // ✅ SAVE PAYMENT
            payment.PaymentDate = DateTime.Now;

            _context.InvoicePayments.Add(payment);
            _context.SaveChanges();

            // 🔥 UPDATE STATUS
            if (newTotalPaid == grandTotal)
                invoice.PaymentStatus = "Paid";
            else
                invoice.PaymentStatus = "Partial";

            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // ✅ DELETE PAYMENT
        public IActionResult Delete(int id)
        {
            var payment = _context.InvoicePayments.Find(id);

            if (payment != null)
            {
                var invoice = _context.SalesInvoices
                    .FirstOrDefault(x => x.SalesInvoiceId == payment.SalesInvoiceId);

                _context.InvoicePayments.Remove(payment);
                _context.SaveChanges();

                // 🔥 RE-CALCULATE STATUS AFTER DELETE
                var totalPaid = _context.InvoicePayments
                    .Where(x => x.SalesInvoiceId == payment.SalesInvoiceId)
                    .Sum(x => x.AmountPaid ?? 0);

                if (invoice != null)
                {
                    if (totalPaid == 0)
                        invoice.PaymentStatus = "Unpaid";
                    else if (totalPaid < (invoice.GrandTotal ?? 0))
                        invoice.PaymentStatus = "Partial";
                    else
                        invoice.PaymentStatus = "Paid";

                    _context.SaveChanges();
                }
            }

            return RedirectToAction("Index");
        }
    }
}