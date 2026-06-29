using Microsoft.AspNetCore.Mvc;
using Inventory_mgmt_system.Models;
using System.Net.Http.Json;

namespace Inventory_mgmt_system.Controllers
{
    public class InvoicePaymentsController : Controller
    {
        private readonly HttpClient _httpClient;

        public InvoicePaymentsController(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        private string apiUrl = "http://localhost:5292/api/InvoicePaymentsApi";
        private string invoiceApi = "http://localhost:5292/api/SalesInvoicesApi";

        // ✅ INDEX (FIXED)
        public async Task<IActionResult> Index()
        {
            int? companyId = HttpContext.Session.GetInt32("CompanyId");
            int? yearId = HttpContext.Session.GetInt32("FinancialYearId");

            if (companyId == null || yearId == null)
                return RedirectToAction("Login", "Account");

            // ✅ PAYMENTS
            var payments = await _httpClient
                .GetFromJsonAsync<List<InvoicePaymentVM>>(apiUrl);

            // ✅ FIXED: PASS PARAMETERS
            var invoices = await _httpClient
        .GetFromJsonAsync<List<InvoiceDropdownVM>>(
            $"http://localhost:5292/api/InvoicePaymentsApi/dropdown?companyId={companyId}"
        );
            ViewBag.Invoices = invoices ?? new List<InvoiceDropdownVM>();

            return View(payments ?? new List<InvoicePaymentVM>());
        }
       
        // ✅ CREATE
        [HttpPost]
        public async Task<IActionResult> Create(InvoicePayment payment)
        {
            var response = await _httpClient.PostAsJsonAsync(apiUrl, payment);


            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                return Content("ERROR: " + error);
            }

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