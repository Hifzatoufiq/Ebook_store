using eBookStore.Data;
using eBookStore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Build.Logging;
using Microsoft.EntityFrameworkCore;

namespace eBookStore.Controllers
{
    public class ManuFactController : Controller
    {
        private readonly ContextDB _context;
        public ManuFactController(ContextDB context)
        {
            _context = context;
        }
        // GET: Manufacturer
        public async Task<IActionResult> Index()
        {
            ViewBag.NewOrdersCount = _context.Orderss
.Count(o => o.OrderStatus == "Pending");
            return View(await _context.manufacturers.ToListAsync());
        }

        // GET: Manufacturer/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Manufacturer/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("id,code,name,contact")] manufacturers manufacturer)
        {
            if (ModelState.IsValid)
            {
                _context.Add(manufacturer);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(manufacturer);
        }

        // GET: Manufacturer/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var manufacturer = await _context.manufacturers.FindAsync(id);
            if (manufacturer == null)
                return NotFound();

            return View(manufacturer);
        }

        // POST: Manufacturer/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Code,Name,Contact")] manufacturers manufacturer)
        {
            if (id != manufacturer.id)
                return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(manufacturer);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(manufacturer);
        }

        // GET: Manufacturer/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var manufacturer = await _context.manufacturers
                .FirstOrDefaultAsync(m => m.id == id);

            if (manufacturer == null)
                return NotFound();

            return View(manufacturer);
        }

        // POST: Manufacturer/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var manufacturer = await _context.manufacturers.FindAsync(id);
            _context.manufacturers.Remove(manufacturer);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
