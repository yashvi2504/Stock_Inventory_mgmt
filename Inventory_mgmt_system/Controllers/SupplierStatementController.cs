using Inventory_mgmt_system.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;

namespace Inventory_mgmt_system.Controllers
{
    public class SupplierStatementController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly ElectronicsInventoryDbContext _context;

        public SupplierStatementController(
            HttpClient httpClient,
            ElectronicsInventoryDbContext context)
        {
            _httpClient = httpClient;
            _context = context;
        }

        public async Task<IActionResult> Index(
     int supplierId = 0,
     DateTime? fromDate = null,
     DateTime? toDate = null)
        {
            int? companyId =
                HttpContext.Session.GetInt32("CompanyId");

            ViewBag.Suppliers =
                _context.Suppliers
                .Where(x => x.CompanyId == companyId)
                .ToList();

            if (supplierId == 0)
                return View(
                    new List<SupplierStatementDto>());

            string url =
                $"http://localhost:5292/api/SupplierStatementApi?supplierId={supplierId}";

            if (fromDate.HasValue)
                url += $"&fromDate={fromDate:yyyy-MM-dd}";

            if (toDate.HasValue)
                url += $"&toDate={toDate:yyyy-MM-dd}";

            var data =
                await _httpClient.GetFromJsonAsync<List<SupplierStatementDto>>
                (url);

            return View(data);
        }
    }
}