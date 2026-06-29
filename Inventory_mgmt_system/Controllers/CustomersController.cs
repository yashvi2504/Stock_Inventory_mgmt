using Microsoft.AspNetCore.Mvc;
using Inventory_mgmt_system.Models;
using System.Net.Http.Json;

namespace Inventory_mgmt_system.Controllers
{
    public class CustomersController : Controller
    {
        private readonly HttpClient _httpClient;

        public CustomersController(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        private string apiUrl = "http://localhost:5292/api/CustomersApi";

        // ✅ SHOW
        public async Task<IActionResult> Index(string search)
        {
            int? companyId = HttpContext.Session.GetInt32("CompanyId");

            if (companyId == null)
                return RedirectToAction("Login", "Account");

            var data = await _httpClient.GetFromJsonAsync<List<Customer>>
            (
                $"{apiUrl}?companyId={companyId}"
            );

            if (!string.IsNullOrEmpty(search))
            {
                data = data
                    .Where(x => x.CustomerName != null &&
                                x.CustomerName.Contains(search,
                                StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            ViewBag.Search = search;

            return View(data);
        }

        // ✅ CREATE (FINAL FIX)
        [HttpPost]
        public async Task<IActionResult> Create(Customer c)
        {
            int? companyId = HttpContext.Session.GetInt32("CompanyId");

            if (companyId == null)
                return Content("❌ Company not selected");

            var dto = new
            {
                CompanyId = companyId.Value,
                CustomerName = c.CustomerName,
                Phone = c.Phone,
                Email = c.Email,
                Address = c.Address,
                Gstnumber = c.Gstnumber,
                CreditLimit = c.CreditLimit ?? 0,
                OpeningBalance = c.OpeningBalance ?? 0
            };

            var response = await _httpClient.PostAsJsonAsync(apiUrl, dto);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                return Content("❌ API ERROR:\n" + error);
            }

            // ✅ DEBUG (temporary)
            var result = await response.Content.ReadAsStringAsync();
            Console.WriteLine(result);

            return RedirectToAction("Index");
        }
        // ✅ UPDATE
        [HttpPost]
        public async Task<IActionResult> Update(Customer c)
        {
            var response = await _httpClient.PutAsJsonAsync(
                $"{apiUrl}/{c.CustomerId}", c);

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