using eBookStore.Data;
using eBookStore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace eBookStore.Controllers
{
    public class HomeController : Controller
    {
       
        private readonly ContextDB _context;
        public HomeController(ContextDB context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _context.products
                .Include(p => p.category)
                 .Include(p => p.subCategory)
                 .Include(p => p.manufacturer)
                .ToListAsync();

            return View(products);
        }


        public async Task<IActionResult> Collection()
        {
            var products = _context.products
                 .Include(p => p.category)
                 .Include(p => p.subCategory)
                 .Include(p => p.manufacturer)
                 .ToList();

            // Filters
            ViewBag.Categories = _context.Categories.ToList();
            ViewBag.SubCategories = _context.subcategories.ToList();
            ViewBag.Manufacturers = _context.manufacturers.ToList();

            return View(products);
        }
        [HttpGet]
        public IActionResult FilterProducts(int[] categoryIds, int[] subCategoryIds, int[] manufacturerIds, decimal? minPrice, decimal? maxPrice)
        {
            var products = _context.products
                .Include(p => p.category)
                .Include(p => p.subCategory)
                .Include(p => p.manufacturer)
                .AsQueryable();

            if (categoryIds != null && categoryIds.Any())
                products = products.Where(p => categoryIds.Contains(p.category.Id));

            if (subCategoryIds != null && subCategoryIds.Any())
                products = products.Where(p => subCategoryIds.Contains(p.subCategory.Id));

            if (manufacturerIds != null && manufacturerIds.Any())
                products = products.Where(p => manufacturerIds.Contains(p.manufacturer.id));

            if (minPrice.HasValue)
                products = products.Where(p => p.price >= minPrice.Value);

            if (maxPrice.HasValue)
                products = products.Where(p => p.price <= maxPrice.Value);

            return PartialView("_ProductCardsPartial", products.ToList());
        }

        
        public async Task<IActionResult> AboutUs()
        {
            return View();
        }
        public async Task<IActionResult> FQAs()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        public IActionResult Search(string query)
        {
            var products = _context.products
                .Include(p => p.category)
                .Include(p => p.subCategory)
                .Include(p => p.manufacturer)
                .Where(p =>
                    p.name.Contains(query) ||
                    p.category.CategoryName.Contains(query) ||
                    p.subCategory.SubName.Contains(query) ||
                    p.manufacturer.name.Contains(query)
                )
                .ToList();

            ViewBag.Categories = _context.Categories.ToList();
            ViewBag.SubCategories = _context.subcategories.ToList();
            ViewBag.Manufacturers = _context.manufacturers.ToList();

            return View("Collection", products);
        }

        public IActionResult ContactUs()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ContactUs(contactus contact)
        {
            if (ModelState.IsValid)
            {
                _context.ContactUs.Add(contact);
                _context.SaveChanges();

                TempData["success"] = "Message sent successfully!";
                return RedirectToAction("ContactUs");
            }

            return View(contact);
        }
    }
}
