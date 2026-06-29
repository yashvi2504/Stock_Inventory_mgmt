using Microsoft.AspNetCore.Mvc;
using Inventory_mgmt_system.Models;
using System.Net.Http.Json;

namespace Inventory_mgmt_system.Controllers
{
    public class SalesInvoicesController : Controller
    {
        private readonly HttpClient _httpClient;

        public SalesInvoicesController(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        private string apiUrl = "http://localhost:5292/api/SalesInvoicesApi";
        private string customerApi = "http://localhost:5292/api/CustomersApi";

        // ✅ INDEX
        public async Task<IActionResult> Index()
        {
            int? companyId = HttpContext.Session.GetInt32("CompanyId");
            int? yearId = HttpContext.Session.GetInt32("FinancialYearId");

            if (companyId == null || yearId == null)
                return RedirectToAction("Login", "Account");

            // ✅ FIXED → using DTO
            var sales = await _httpClient.GetFromJsonAsync<List<SalesInvoiceDto>>(
                $"{apiUrl}?companyId={companyId}&yearId={yearId}");

            var customers = await _httpClient.GetFromJsonAsync<List<Customer>>(
                $"{customerApi}?companyId={companyId}");

            ViewBag.Customers = customers ?? new List<Customer>();

            return View(sales ?? new List<SalesInvoiceDto>());
        }

        // ✅ CREATE
        [HttpPost]
        public async Task<IActionResult> Create(SalesInvoiceCreateDto invoice)
        {
            int? companyId = HttpContext.Session.GetInt32("CompanyId");
            int? yearId = HttpContext.Session.GetInt32("FinancialYearId");

            invoice.CompanyId = companyId.Value;
            invoice.FinancialYearId = yearId.Value;

            var response = await _httpClient.PostAsJsonAsync(apiUrl, invoice);
            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = await response.Content.ReadAsStringAsync();
                return RedirectToAction("Index");
            }

            return RedirectToAction("Index");
        }
        // ✅ UPDATE
        [HttpPost]
        public async Task<IActionResult> Update(SalesInvoice invoice)
        {
            await _httpClient.PutAsJsonAsync($"{apiUrl}/{invoice.SalesInvoiceId}", invoice);
            return RedirectToAction("Index");
        }

        // ✅ DELETE
        public async Task<IActionResult> Delete(int id)
        {
            await _httpClient.DeleteAsync($"{apiUrl}/{id}");
            return RedirectToAction("Index");
        }
    }
}