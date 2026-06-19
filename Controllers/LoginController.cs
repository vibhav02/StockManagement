using Microsoft.AspNetCore.Mvc;
using StockManagement.Data;
using System.Linq;

namespace StockManagement.Controllers
{
    public class LoginController : Controller
    {
        private readonly AppDbContext _context;

        public LoginController(AppDbContext context)
        {
            _context = context;
        }

        // LOGIN PAGE
        public IActionResult Index()
        {
            return View();
        }

        // LOGIN VALIDATION
        [HttpPost]
        public IActionResult Index(string username, string password)
        {
            var user = _context.Users.FirstOrDefault(u =>
                u.UserId == username &&
                u.Password == password);

            if (user != null)
            {
                HttpContext.Session.SetString(
                    "UserName",
                    user.UserId);

                return RedirectToAction("Dashboard");
            }

            ViewBag.Error = "Invalid Username or Password";

            return View();
        }

        // DASHBOARD
        public IActionResult Dashboard()
        {
            if (HttpContext.Session.GetString("UserName") == null)
            {
                return RedirectToAction("Index");
            }

            var products = _context.Products.ToList();

            ViewBag.TotalProducts = products.Count;
            ViewBag.TotalQuantity = products.Sum(x => x.Quantity);
            ViewBag.TotalValue = products.Sum(x => x.Quantity * x.Price);

            ViewBag.Categories =
                string.Join(",",
                    products
                    .GroupBy(x => x.Category)
                    .Select(g => $"'{g.Key}'"));

            ViewBag.CategoryCounts =
                string.Join(",",
                    products
                    .GroupBy(x => x.Category)
                    .Select(g => g.Count()));

            return View();
        }

        // LOGOUT
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Index");
        }
    }
}
