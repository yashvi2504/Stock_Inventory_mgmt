using Inventory_mgmt_system.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class BatchesController : Controller
{
    private readonly ElectronicsInventoryDbContext _context;

    public BatchesController(ElectronicsInventoryDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        int? companyId = HttpContext.Session.GetInt32("CompanyId");

        var data = _context.Batches
         .Where(b => b.CompanyId == companyId)
         .Include(b => b.Variant)
         .ThenInclude(v => v.Product)
         .Include(b => b.PurchaseInvoice)
         .ToList();

        return View(data);
    }
}