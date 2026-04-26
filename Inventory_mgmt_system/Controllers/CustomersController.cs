using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Inventory_mgmt_system.Models;

namespace Inventory_mgmt_system.Controllers
{
    public class CustomersController : Controller
    {
        private readonly ElectronicsInventoryDbContext _context;

        public CustomersController(ElectronicsInventoryDbContext context)
        {
            _context = context;
        }
        // SHOW
        public IActionResult Index()
        {
            int? companyId = HttpContext.Session.GetInt32("CompanyId");

            var list = _context.Customers
                .Where(c => c.CompanyId == companyId)
                .ToList();

            return View(list);
        }

        // CREATE
        [HttpPost]
        public IActionResult Create(Customer c)
        {
            int? companyId = HttpContext.Session.GetInt32("CompanyId");
            c.CompanyId = companyId ?? 0;

            _context.Customers.Add(c);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // UPDATE
        [HttpPost]
        public IActionResult Update(Customer c)
        {
            var existing = _context.Customers.Find(c.CustomerId);

            if (existing != null)
            {
                existing.CustomerName = c.CustomerName;
                existing.Phone = c.Phone;
                existing.Email = c.Email;
                existing.Address = c.Address;
                existing.Gstnumber = c.Gstnumber;
                existing.CreditLimit = c.CreditLimit;
                existing.OpeningBalance = c.OpeningBalance;

                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        // DELETE
        public IActionResult Delete(int id)
        {
            var item = _context.Customers.Find(id);

            if (item != null)
            {
                _context.Customers.Remove(item);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}
