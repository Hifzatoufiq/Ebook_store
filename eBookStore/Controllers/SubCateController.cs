//using eBookStore.Data;
//using eBookStore.Models;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.Rendering;
//using Microsoft.EntityFrameworkCore;

//namespace eBookStore.Controllers
//{
//    public class SubCateController : Controller
//    {
//        private readonly ContextDB _context;
//        public SubCateController(ContextDB context)
//        {
//            _context = context;
//        }   
//        public async Task<IActionResult> Index()
//        {
//            var subcategories = _context.subcategories
//                .Include(s => s.category);

//            return View(await subcategories.ToListAsync());
//        }

//        // GET: SubCategory/Create
//        public IActionResult Create()
//        {
//            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "CategoryName");
//            return View();
//        }

//        // POST: SubCategory/Create
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Create([Bind("Id,SubName,categoryId")] subcategories subCategory)
//        {
//            if (ModelState.IsValid)
//            {
//                _context.Add(subCategory);
//                await _context.SaveChangesAsync();
//                return RedirectToAction(nameof(Index));
//            }

//            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "CategoryName", subCategory.categoryId);
//            return View(subCategory);
//        }

//        // GET: SubCategory/Edit/5
//        public async Task<IActionResult> Edit(int? id)
//        {
//            if (id == null)
//                return NotFound();

//            var subCategory = await _context.subcategories.FindAsync(id);
//            if (subCategory == null)
//                return NotFound();

//            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "CategoryName", subCategory.categoryId);
//            return View(subCategory);
//        }

//        // POST: SubCategory/Edit/5
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,CategoryId")] subcategories subCategory)
//        {
//            if (id != subCategory.Id)
//                return NotFound();

//            if (ModelState.IsValid)
//            {
//                _context.Update(subCategory);
//                await _context.SaveChangesAsync();
//                return RedirectToAction(nameof(Index));
//            }

//            return View(subCategory);
//        }

//        // GET: SubCategory/Delete/5
//        public async Task<IActionResult> Delete(int? id)
//        {
//            if (id == null)
//                return NotFound();

//            var subCategory = await _context.subcategories
//                .Include(s => s.category)
//                .FirstOrDefaultAsync(m => m.Id == id);

//            if (subCategory == null)
//                return NotFound();

//            return View(subCategory);
//        }

//        // POST: SubCategory/Delete/5
//        [HttpPost, ActionName("Delete")]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> DeleteConfirmed(int id)
//        {
//            var subCategory = await _context.subcategories.FindAsync(id);
//            _context.subcategories.Remove(subCategory);
//            await _context.SaveChangesAsync();
//            return RedirectToAction(nameof(Index));
//        }
//    }
//}



using eBookStore.Data;
using eBookStore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace eBookStore.Controllers
{
    public class SubCateController : Controller
    {
        private readonly ContextDB _context;

        public SubCateController(ContextDB context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.NewOrdersCount = _context.Orderss
.Count(o => o.OrderStatus == "Pending");
            var subcategories = _context.subcategories
                                        .Include(s => s.category);

            return View(await subcategories.ToListAsync());
        }

        // GET
        public IActionResult Create()
        {
            ViewBag.CategoryId = new SelectList(
                _context.Categories,
                "Id",
                "CategoryName"
            );

            return View();
        }

        // POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(subcategories subCategory)
        {
            if (!ModelState.IsValid)
            {
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    Console.WriteLine(error.ErrorMessage);
                }
            }
            if (ModelState.IsValid)
            {
                _context.subcategories.Add(subCategory);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // reload dropdown if validation fails
            ViewBag.CategoryId = new SelectList(
                _context.Categories,
                "Id",
                "CategoryName",
                subCategory.categoryId
            );

            return View(subCategory);
        }

        // GET Edit
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var subCategory = await _context.subcategories.FindAsync(id);

            if (subCategory == null)
                return NotFound();

            ViewBag.CategoryId = new SelectList(
                _context.Categories,
                "Id",
                "CategoryName",
                subCategory.categoryId
            );

            return View(subCategory);
        }

        // POST Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, subcategories subCategory)
        {
            if (id != subCategory.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(subCategory);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.CategoryId = new SelectList(
                _context.Categories,
                "Id",
                "CategoryName",
                subCategory.categoryId
            );

            return View(subCategory);
        }

        // DELETE
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var subCategory = await _context.subcategories
                                            .Include(s => s.category)
                                            .FirstOrDefaultAsync(m => m.Id == id);

            if (subCategory == null)
                return NotFound();

            return View(subCategory);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var subCategory = await _context.subcategories.FindAsync(id);

            if (subCategory != null)
            {
                _context.subcategories.Remove(subCategory);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }






        //[HttpGet]
        //public IActionResult GetSubCategories(int categoryId)
        //{
        //    var subCategories = _context.subcategories
        //                                .Where(sc => sc.categoryId == categoryId)
        //                                .Select(sc => new {
        //                                    id = sc.Id,
        //                                    subName = sc.SubName
        //                                })
        //                                .ToList();

        //    return Json(subCategories);
        //}
        [HttpGet]
        public IActionResult GetSubCategories(int categoryId)
        {
            var subCategories = _context.subcategories
                .Where(sc => sc.categoryId == categoryId)
                .Select(sc => new { id = sc.Id, subName = sc.SubName }) // lowercase for JS
                .ToList();

            return Json(subCategories);
        }
    }
}