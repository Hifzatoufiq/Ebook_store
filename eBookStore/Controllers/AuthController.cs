using eBookStore.Data;
using eBookStore.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;
using System.Security.Claims;

namespace eBookStore.Controllers
{
    public class AuthController : Controller
    {
        readonly ContextDB _context;
        public AuthController(ContextDB context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Register(Register regis)
        {
            if (ModelState.IsValid)
            {

                bool emailExists = _context.Registers.Any(r => r.Email == regis.Email);

                if (emailExists)
                {
                    ModelState.AddModelError("Email", "Email is already registered.");
                }
              

                if (emailExists)
                {
                    return View(regis);
                }
                _context.Registers.Add(regis);
                _context.SaveChanges();

                return RedirectToAction("Login");
            }

            return View();
        }
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(Login log)
        {
            var user = _context.Registers.FirstOrDefault(u =>
                (u.Email == log.Email) && u.Password == log.Password);

            if (user == null)
            {
                ViewBag.error = "Invalid Email or Password";
                return View();
            }

            // 🔑 CREATE CLAIMS
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            var principal = new ClaimsPrincipal(identity);

            // 🔥 THIS LINE MAKES [Authorize] WORK
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal
            );

            // Optional: keep session if you want
            HttpContext.Session.SetString("UserRole", user.Role);
            HttpContext.Session.SetInt32("userid", user.Id);

            if (user.Role.ToLower() == "admin")
            {
                return RedirectToAction("Dashboard", "Auth");
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }

        }





        //public IActionResult Dashboard()
        //    {
        //        // Only allow admin
        //        if (HttpContext.Session.GetString("UserRole") != "admin")
        //        {
        //            return RedirectToAction("login");
        //        }

        //        // Fetch data dynamically
        //        var totalUsers = _context.Registers.Count();
        //        // Recent 3 users
        //        var recentUsers = _context.Registers
        //            .OrderByDescending(static u => u.Id)
        //            .Take(3)
        //            .ToList();

        //        // Pass data to ViewBag
        //        ViewBag.TotalUsers = totalUsers;
        //        ViewBag.RecentUsers = recentUsers;





        //            ViewBag.NewOrdersCount = _context.Orderss
        //      .Count(o => o.OrderStatus == "Pending");

        //            return View();



        //    }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            HttpContext.Session.Clear();

            return RedirectToAction("Login");
        }
        


        public IActionResult Dashboard()
        {
            // Only allow admin
            if (HttpContext.Session.GetString("UserRole") != "admin")
                return RedirectToAction("Login");

            // Total users
            ViewBag.TotalUsers = _context.Registers.Count();

            // Recent 3 users
            ViewBag.RecentUsers = _context.Registers
                .OrderByDescending(u => u.Id)
                .Take(3)
                .ToList();

            // Total orders
            ViewBag.TotalOrders = _context.Orderss.Count();

            // New orders (Pending)
            ViewBag.NewOrdersCount = _context.Orderss
                .Count(o => o.OrderStatus == "Pending");

            // Total revenue (only completed/shipped/delivered orders)
            ViewBag.TotalRevenue = _context.Orderss
                .Where(o => o.OrderStatus == "Completed" || o.OrderStatus == "Shipped" || o.OrderStatus == "Delivered")
                .Sum(o => o.TotalAmount);

            // Growth example: compare last month revenue vs this month
            var lastMonthRevenue = _context.Orderss
                .Where(o => o.OrderDate.Month == DateTime.Now.AddMonths(-1).Month)
                .Sum(o => (decimal?)o.TotalAmount) ?? 0;

            var thisMonthRevenue = _context.Orderss
                .Where(o => o.OrderDate.Month == DateTime.Now.Month)
                .Sum(o => (decimal?)o.TotalAmount) ?? 0;

            ViewBag.Growth = lastMonthRevenue == 0
                ? 0
                : ((thisMonthRevenue - lastMonthRevenue) / lastMonthRevenue) * 100;

            // Recent 5 orders
            ViewBag.RecentOrders = _context.Orderss
                .OrderByDescending(o => o.OrderDate)
                .Take(5)
                .ToList();

            // Top Products (based on sold quantity)
            ViewBag.TopProducts = _context.OrderItemss
                .GroupBy(x => x.ProductId)
                .Select(g => new
                {
                    ProductName = g.First().Product.name,
                    Sold = g.Sum(x => x.Quantity)
                })
                .OrderByDescending(x => x.Sold)
                .Take(5)
                .ToList();

            return View();
        }
    }
}
