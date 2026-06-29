using Inventory_mgmt_system.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;

namespace Inventory_mgmt_system.Controllers
{
    public class SalesInvoiceItemsController : Controller
    {
        private readonly HttpClient _httpClient;

        public SalesInvoiceItemsController(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        private string apiUrl = "http://localhost:5292/api/SalesInvoiceItemsApi";

        // ✅ INDEX (FIXED)
        public async Task<IActionResult> Index(int invoiceId)
        {
            if (invoiceId == 0)
                return Content("InvoiceId is required");

            // ✅ Get items
            var items = await _httpClient
                .GetFromJsonAsync<List<SalesInvoiceItemDto>>(
                    $"{apiUrl}?invoiceId={invoiceId}"
                );

            int? companyId = HttpContext.Session.GetInt32("CompanyId");

            var variants = await _httpClient
                .GetFromJsonAsync<List<ProductVariantDropdownDto>>(
                    $"http://localhost:5292/api/ProductVariantsApi?companyId={companyId}"
               
       );

            ViewBag.Variants = variants ?? new List<ProductVariantDropdownDto>();
            ViewBag.InvoiceId = invoiceId;

            return View(items ?? new List<SalesInvoiceItemDto>());
        }

        // ✅ CREATE
        [HttpPost]
        public async Task<IActionResult> Create(SalesInvoiceItemCreateDto item)
        {
            var response = await _httpClient.PostAsJsonAsync(apiUrl, item);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                return Content("ERROR: " + error);
            }

            return RedirectToAction("Index", new { invoiceId = item.SalesInvoiceId });
        }

        // ✅ DELETE
        public async Task<IActionResult> Delete(int id, int invoiceId)
        {
            await _httpClient.DeleteAsync($"{apiUrl}/{id}");
            return RedirectToAction("Index", new { invoiceId = invoiceId });
        }
    }
}