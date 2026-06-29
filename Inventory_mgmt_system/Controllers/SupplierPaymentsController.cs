using Inventory_mgmt_system.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;

namespace Inventory_mgmt_system.Controllers
{
    public class SupplierPaymentsController : Controller
    {
        private readonly HttpClient _httpClient;

        public SupplierPaymentsController(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        string apiUrl =
            "http://localhost:5292/api/SupplierPaymentsApi";

        public async Task<IActionResult> Index()
        {
            var payments =
                await _httpClient.GetFromJsonAsync<List<SupplierPaymentDto>>
                (apiUrl);

            var suppliers =
                await _httpClient.GetFromJsonAsync<List<SupplierPendingDto>>
                ($"{apiUrl}/dropdown");

            ViewBag.Suppliers = suppliers;

            return View(payments ?? new List<SupplierPaymentDto>());
        }

        [HttpPost]
        public async Task<IActionResult> Create(SupplierPaymentDto dto)
        {
            await _httpClient.PostAsJsonAsync(apiUrl, dto);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            await _httpClient.DeleteAsync($"{apiUrl}/{id}");

            return RedirectToAction("Index");
        }
    }
}