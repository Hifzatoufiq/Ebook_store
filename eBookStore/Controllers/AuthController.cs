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





public IActionResult Dashboard()
    {
        // Only allow admin
        if (HttpContext.Session.GetString("UserRole") != "admin")
        {
            return RedirectToAction("login");
        }

        // Fetch data dynamically
        var totalUsers = _context.Registers.Count();
        //var totalOrders = _context.Orders.Count();
        //var totalRevenue = _context.Orders
            //.Where(o => o.Status == "Completed")
            //.Sum(o => o.Total);

        // Growth example (month-over-month)
        //var currentMonthOrders = _context.Orders
        //    .Where(o => o.OrderDate.Month == DateTime.Now.Month)
        //    .Count();

        //var lastMonthOrders = _context.Orders
        //    .Where(o => o.OrderDate.Month == DateTime.Now.AddMonths(-1).Month)
        //    .Count();

        //double growthPercent = lastMonthOrders == 0
        //    ? 100
        //    : ((double)(currentMonthOrders - lastMonthOrders) / lastMonthOrders) * 100;

        //// Top 3 products sold
        //var topProducts = _context.OrderDetails
        //    .Include(od => od.Product)
        //    .GroupBy(od => new { od.ProductId, od.Product.name })
        //    .Select(g => new
        //    {
        //        ProductName = g.Key.name,
        //        SoldCount = g.Sum(od => od.Quantity)
        //    })
        //    .OrderByDescending(x => x.SoldCount)
        //    .Take(3)
        //    .ToList();

        // Recent 3 users
        var recentUsers = _context.Registers
            .OrderByDescending(static u => u.Id)
            .Take(3)
            .ToList();

        // Recent 3 orders
        //var recentOrders = _context.Orders
        //    .Include(o => o.User)
        //    .OrderByDescending(o => o.OrderDate)
        //    .Take(3)
        //    .ToList();

        // Pass data to ViewBag
        ViewBag.TotalUsers = totalUsers;
        //ViewBag.TotalOrders = totalOrders;
        //ViewBag.TotalRevenue = totalRevenue;
        //ViewBag.GrowthPercent = growthPercent;
        //ViewBag.TopProducts = topProducts;
        ViewBag.RecentUsers = recentUsers;
        //ViewBag.RecentOrders = recentOrders;

        return View();
    }

    public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            HttpContext.Session.Clear();

            return RedirectToAction("Login");
        }
    }
}
