using Microsoft.AspNetCore.Mvc;
using Inventory_mgmt_system.Models;
using System.Linq;
namespace Inventory_mgmt_system.Controllers
{ public class AccountController : Controller 
    {
        private readonly ElectronicsInventoryDbContext _context;
        public AccountController(ElectronicsInventoryDbContext context) 
        { _context = context; } 
        public IActionResult Login() 
        { return View(); }
        [HttpPost] 
        public IActionResult Login(string email, string password)
        { var user = _context.Users.FirstOrDefault(x => x.Email == email && x.PasswordHash == password); 
            if (user != null) { HttpContext.Session.SetInt32("UserId", user.UserId);
                HttpContext.Session.SetString("UserName", user.FullName);
                return RedirectToAction("SelectCompany", "Company"); 
            } ViewBag.Error = "Invalid Login"; return View(); 
        }
    }
}