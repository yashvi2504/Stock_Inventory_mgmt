using Microsoft.AspNetCore.Mvc;

namespace Inventory_mgmt_system.Controllers
{
    public class TestController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
