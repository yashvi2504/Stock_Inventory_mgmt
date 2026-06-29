using Inventory_mgmt_system.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;

namespace Inventory_mgmt_system.Controllers
{
    public class CustomerStatementController : Controller
    {
        private readonly HttpClient _httpClient;

        public CustomerStatementController(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public IActionResult DownloadPdf(int customerId)
        {
            string url =
                $"http://localhost:5292/api/CustomerStatementApi/pdf?customerId={customerId}";

            return Redirect(url);
        }
        //public async Task<IActionResult> Index(int customerId = 0)
        //{
        //    int? companyId = HttpContext.Session.GetInt32("CompanyId");

        //    var customers =
        //        await _httpClient.GetFromJsonAsync<List<Customer>>
        //        ($"http://localhost:5292/api/CustomersApi?companyId={companyId}");

        //    ViewBag.Customers = customers;

        //    if (customerId == 0)
        //        return View(new List<CustomerStatementDto>());

        //    var data =
        //        await _httpClient.GetFromJsonAsync<List<CustomerStatementDto>>
        //        ($"http://localhost:5292/api/CustomerStatementApi?customerId={customerId}");

        //    return View(data);
        //}
        public async Task<IActionResult> Index(
         int customerId = 0,
         DateTime? fromDate = null,
         DateTime? toDate = null)
        {
            int? companyId =
                HttpContext.Session.GetInt32("CompanyId");

            var customers =
                await _httpClient.GetFromJsonAsync<List<Customer>>
                ($"http://localhost:5292/api/CustomersApi?companyId={companyId}");

            ViewBag.Customers = customers;

            if (customerId == 0)
                return View(new List<CustomerStatementDto>());

            string url =
                $"http://localhost:5292/api/CustomerStatementApi" +
                $"?customerId={customerId}" +
                $"&fromDate={fromDate:yyyy-MM-dd}" +
                $"&toDate={toDate:yyyy-MM-dd}";

            var data =
                await _httpClient.GetFromJsonAsync<List<CustomerStatementDto>>(url);

            return View(data);
        }
    }
}