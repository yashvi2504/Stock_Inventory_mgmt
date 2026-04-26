using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Inventory_mgmt_system.Models;

namespace Inventory_mgmt_system.Controllers
{
    public class BatchesController : Controller
    {
        private readonly ElectronicsInventoryDbContext _context;

        public BatchesController(ElectronicsInventoryDbContext context)
        {
            _context = context;
        }

        // SHOW
        public IActionResult Index()
        {
            int? companyId = HttpContext.Session.GetInt32("CompanyId");

            var data = _context.Batches
                .Where(b => b.CompanyId == companyId)
                .Include(b => b.Variant)
                .Include(b => b.PurchaseInvoice)
                .ToList();

            ViewBag.Variants = _context.ProductVariants
                .Where(v => v.CompanyId == companyId)
                .ToList();

            ViewBag.Invoices = _context.PurchaseInvoices
                .Where(i => i.CompanyId == companyId)
                .ToList();

            return View(data);
        }
        [HttpPost]
        public IActionResult Create(Batch batch)
        {
            int? companyId = HttpContext.Session.GetInt32("CompanyId");

            batch.CompanyId = companyId ?? 0;

            // 🔥 AUTO GENERATE BATCH NUMBER
            batch.BatchNumber = "BATCH-" + DateTime.Now.Ticks;

            // AUTO SET
            batch.QuantityAvailable = batch.QuantityPurchased;

            _context.Batches.Add(batch);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // UPDATE
        [HttpPost]
        public IActionResult Update(Batch batch)
        {
            var existing = _context.Batches.Find(batch.BatchId);

            if (existing != null)
            {
                existing.VariantId = batch.VariantId;
                existing.BatchNumber = batch.BatchNumber;
                existing.PurchaseInvoiceId = batch.PurchaseInvoiceId;
                existing.MfgDate = batch.MfgDate;
                existing.ExpiryDate = batch.ExpiryDate;
                existing.QuantityPurchased = batch.QuantityPurchased;

                // 🔥 RESET AVAILABLE
                existing.QuantityAvailable = batch.QuantityPurchased;

                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        // DELETE
        public IActionResult Delete(int id)
        {
            var item = _context.Batches.Find(id);

            if (item != null)
            {
                _context.Batches.Remove(item);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}