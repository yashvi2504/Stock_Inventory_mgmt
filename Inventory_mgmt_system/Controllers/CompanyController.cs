using Microsoft.AspNetCore.Mvc;
using Inventory_mgmt_system.Models;

namespace Inventory_mgmt_system.Controllers
{
    public class CompanyController : Controller
    {
        private readonly ElectronicsInventoryDbContext _context;

        public CompanyController(ElectronicsInventoryDbContext context)
        {
            _context = context;
        }

        public IActionResult SelectCompany()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
                return RedirectToAction("Login", "Account");

            var companies = _context.UserCompanies
                            .Where(x => x.UserId == userId)
                            .Select(x => x.Company)
                            .ToList();

            return View(companies);
        }
        public IActionResult Select(int id)
        {
            HttpContext.Session.SetInt32("CompanyId", id);
            //return RedirectToAction("Index", "Dashboard");
            return RedirectToAction("SelectYear", "FinancialYear");

        }
        //public IActionResult SetCompany(int id)
        //{
        //    HttpContext.Session.SetInt32("CompanyId", id);
        //    return RedirectToAction("SelectYear", "FinancialYear");

        //}
    }
}