using eBookStore.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using eBookStore.Models;

namespace eBookStore.Controllers
{
    public class DashController : Controller
    {
        readonly private ContextDB _context;
        public DashController(ContextDB context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            ViewBag.NewOrdersCount = _context.Orderss
.Count(o => o.OrderStatus == "Pending");
            return View();
        }
        [Authorize]
        public IActionResult AllUser()
        {
            if (HttpContext.Session.GetString("UserRole") != "admin")
            {
                return RedirectToAction("login");
            }

            // Fetch all users from the database
            var users = _context.Registers
                         .Select(u => new
                         {
                             u.Id,
                             u.Name,
                             u.Email,
                             u.Phone
                         })
                         .ToList();
            ViewBag.NewOrdersCount = _context.Orderss
.Count(o => o.OrderStatus == "Pending");

            return View(users);
        }
        
        public IActionResult Setting()
        {
            return View();
        }
    }
}
