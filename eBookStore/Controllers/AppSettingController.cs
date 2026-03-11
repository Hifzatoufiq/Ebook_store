using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using eBookStore.Models;
using eBookStore.Data;

namespace eBookStore.Controllers
{
    public class AppSettingsController : Controller
    {
        private readonly ContextDB _context;

        public AppSettingsController(ContextDB context)
        {
            _context = context;
        }

        // ===================== INDEX =====================
        // GET: AppSettings
        public async Task<IActionResult> Index()
        {
            var settings = await _context.appSettings.ToListAsync();
            return View(settings);
        }

        // ===================== DETAILS =====================
        // GET: AppSettings/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var setting = await _context.appSettings
                .FirstOrDefaultAsync(m => m.id == id);

            if (setting == null)
                return NotFound();

            return View(setting);
        }

        // ===================== EDIT (GET) =====================
        // GET: AppSettings/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var setting = await _context.appSettings.FindAsync(id);

            if (setting == null)
                return NotFound();

            return View(setting);
        }

        // ===================== EDIT (POST) =====================
        // POST: AppSettings/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, appSetting setting)
        {
            if (id != setting.id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(setting);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SettingExists(setting.id))
                        return NotFound();
                    else
                        throw;
                }

                return RedirectToAction(nameof(Index));
            }

            return View(setting);
        }

        // ===================== DELETE (GET) =====================
        // GET: AppSettings/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var setting = await _context.appSettings
                .FirstOrDefaultAsync(m => m.id == id);

            if (setting == null)
                return NotFound();

            return View(setting);
        }

        // ===================== DELETE (POST) =====================
        // POST: AppSettings/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var setting = await _context.appSettings.FindAsync(id);

            if (setting != null)
            {
                _context.appSettings.Remove(setting);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // ===================== HELPER =====================
        private bool SettingExists(int id)
        {
            return _context.appSettings.Any(e => e.id == id);
        }
    }
}