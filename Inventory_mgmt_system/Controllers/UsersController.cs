using Inventory_mgmt_system.Models;
using Microsoft.AspNetCore.Mvc;

namespace Inventory_mgmt_system.Controllers
{
    public class UsersController : Controller
    {
        private readonly ElectronicsInventoryDbContext _context;

        public UsersController(ElectronicsInventoryDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var users = _context.Users
                .Select(u => new
                {
                    u.UserId,
                    u.FullName,
                    u.Email,
                    Companies = _context.UserCompanies
                        .Where(uc => uc.UserId == u.UserId)
                        .Select(uc => uc.Company.CompanyName)
                        .ToList()
                })
                .ToList();

            ViewBag.Companies = _context.Companies.ToList();

            return View(users);
        }

        [HttpPost]
        public IActionResult Create(string FullName, string Email, string Password, int CompanyId)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
            {
                return Unauthorized(); // ❌ block
            }

            var user = new User
            {
                FullName = FullName,
                Email = Email,
                PasswordHash = Password,
                CreatedDate = DateTime.Now,
                Role = "User"
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            var userCompany = new UserCompany
            {
                UserId = user.UserId,
                CompanyId = CompanyId
            };

            _context.UserCompanies.Add(userCompany);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
