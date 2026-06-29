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

    // ✅ INDEX (FIXED)
    public IActionResult Index()
    {
        int? companyId = HttpContext.Session.GetInt32("CompanyId");
        int? yearId = HttpContext.Session.GetInt32("FinancialYearId");

        if (companyId == null || yearId == null)
            return RedirectToAction("Login", "Account");

        var list = _context.PurchaseInvoices
            .Where(x => x.CompanyId == companyId && x.FinancialYearId == yearId)
            .Include(x => x.Supplier)
            .ToList();

        ViewBag.Suppliers = _context.Suppliers
            .Where(x => x.CompanyId == companyId)
            .ToList();

        return View(list);
    }

    // ✅ CREATE (YOU ALREADY GOOD, just clean version)
    [HttpPost]
    public IActionResult Create(PurchaseInvoice invoice)
    {
        int? companyId = HttpContext.Session.GetInt32("CompanyId");
        int? yearId = HttpContext.Session.GetInt32("FinancialYearId");

        if (companyId == null || yearId == null)
            return RedirectToAction("Login", "Account");

        // 🔥 GET SETTINGS
        var setting = _context.InvoiceSettings
            .FirstOrDefault(x =>
                x.CompanyId == companyId &&
                x.FinancialYearId == yearId &&
                x.InvoiceType == "Purchase");

        if (setting != null)
        {
            invoice.InvoiceNumber = setting.Prefix + "-" + setting.CurrentNumber;
            setting.CurrentNumber += 1;
        }

        invoice.CompanyId = companyId.Value;
        invoice.FinancialYearId = yearId.Value;

        invoice.SubTotal = 0;
        invoice.GrandTotal = 0;

        _context.PurchaseInvoices.Add(invoice);
        _context.SaveChanges();

        return RedirectToAction("Index");
    }

    // ✅ UPDATE
    [HttpPost]
    public IActionResult Update(PurchaseInvoice invoice)
    {
        var existing = _context.PurchaseInvoices.Find(invoice.PurchaseInvoiceId);

        if (existing != null)
        {
            existing.SupplierId = invoice.SupplierId;
            existing.InvoiceNumber = invoice.InvoiceNumber;
            existing.PurchaseDate = invoice.PurchaseDate;
            existing.Gstamount = invoice.Gstamount;
            existing.TransportCost = invoice.TransportCost;

            _context.SaveChanges();
        }

        return RedirectToAction("Index");
    }
}