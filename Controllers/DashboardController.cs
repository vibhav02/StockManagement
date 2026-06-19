using Microsoft.AspNetCore.Mvc;

namespace StockManagement.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}