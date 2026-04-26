using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Inventory_mgmt_system.Models;

public class PurchaseInvoicesController : Controller
{
    private readonly ElectronicsInventoryDbContext _context;

    public PurchaseInvoicesController(ElectronicsInventoryDbContext context)
    {
        _context = context;
    }

    // SHOW
    public IActionResult Index()
    {
        int? companyId = HttpContext.Session.GetInt32("CompanyId");

        var list = _context.PurchaseInvoices
            .Where(p => p.CompanyId == companyId)
            .Include(p => p.Supplier)
            .ToList();

        ViewBag.Suppliers = _context.Suppliers
            .Where(s => s.CompanyId == companyId)
            .ToList();

        return View(list);
    }

    [HttpPost]
    public IActionResult Create(PurchaseInvoice invoice)
    {
        int? companyId = HttpContext.Session.GetInt32("CompanyId");

        invoice.CompanyId = companyId ?? 0;

        // 🔥 FORCE CALCULATION (BACKEND SAFETY)
        invoice.GrandTotal =
            (invoice.SubTotal ?? 0) +
            (invoice.Gstamount ?? 0) +
            (invoice.TransportCost ?? 0);

        _context.PurchaseInvoices.Add(invoice);
        _context.SaveChanges();

        return RedirectToAction("Index");
    }
    // UPDATE
    // UPDATE
    [HttpPost]
    public IActionResult Update(PurchaseInvoice invoice)
    {
        var existing = _context.PurchaseInvoices.Find(invoice.PurchaseInvoiceId);

        if (existing != null)
        {
            existing.SupplierId = invoice.SupplierId;
            existing.InvoiceNumber = invoice.InvoiceNumber;
            existing.PurchaseDate = invoice.PurchaseDate;
            existing.SubTotal = invoice.SubTotal;
            existing.Gstamount = invoice.Gstamount;
            existing.TransportCost = invoice.TransportCost;

            // 🔥 FORCE CALCULATION
            existing.GrandTotal =
                (invoice.SubTotal ?? 0) +
                (invoice.Gstamount ?? 0) +
                (invoice.TransportCost ?? 0);

            _context.SaveChanges();
        }

        return RedirectToAction("Index");
    }
    // DELETE
    public IActionResult Delete(int id)
    {
        var item = _context.PurchaseInvoices.Find(id);

        if (item != null)
        {
            _context.PurchaseInvoices.Remove(item);
            _context.SaveChanges();
        }

        return RedirectToAction("Index");
    }
}