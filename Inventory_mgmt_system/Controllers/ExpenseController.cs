using Inventory_mgmt_system.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Inventory_mgmt_system.Controllers
{
    public class ExpenseController : Controller
    {
        private readonly ElectronicsInventoryDbContext  _context;

        public ExpenseController(
            ElectronicsInventoryDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var data = _context.Expenses
                .OrderByDescending(x => x.ExpenseDate)
                .ToList();

            return View(data);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(
            Expense expense)
        {
            expense.CompanyId = 1;

            expense.ExpenseHeadId = 1;

            expense.LedgerId = 1;

            _context.Expenses.Add(expense);

            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}