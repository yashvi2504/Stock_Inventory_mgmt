using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Inventory_mgmt_system.Models;

public class InvoiceSettingsController : Controller
{
    private readonly ElectronicsInventoryDbContext _context;

    public InvoiceSettingsController(ElectronicsInventoryDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        int? companyId = HttpContext.Session.GetInt32("CompanyId");

        var data = _context.InvoiceSettings
            .Where(x => x.CompanyId == companyId)
            .Include(x => x.FinancialYear)
            .ToList();

        ViewBag.Years = _context.FinancialYears
            .Where(x => x.CompanyId == companyId)
            .ToList();

        return View(data);
    }

    [HttpPost]
    public IActionResult Create(InvoiceSetting setting)
    {
        int? companyId = HttpContext.Session.GetInt32("CompanyId");
        int? yearId = HttpContext.Session.GetInt32("FinancialYearId");

        setting.CompanyId = companyId ?? 0;
        setting.FinancialYearId = yearId ?? 0;
        setting.CurrentNumber = 1;

        _context.InvoiceSettings.Add(setting);
        _context.SaveChanges();

        return RedirectToAction("Index");
    }
}