using eBookStore.Data;
using eBookStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata.Ecma335;
using System.Security.Claims;

namespace eBookStore.Controllers
{
    public class productController : Controller
    {
        private readonly ContextDB _context;
        private readonly string _imageFolder;
        public productController(ContextDB context, IWebHostEnvironment env)
        {
            _context = context;
            _imageFolder = Path.Combine(env.WebRootPath, "uploads");
        }

        public async Task<IActionResult> Index()
        {
            var products = await _context.products
        .Include(p => p.category)
        .Include(p => p.subCategory)
        .Include(p => p.manufacturer)
        .OrderBy(p => p.id) // optional: order by id, or by name, etc.
        .Take(8)            // only take the first 8 products
        .ToListAsync();


            return View(products);
        }
        // =========================
        // LIST VIEW
        // =========================
        public async Task<IActionResult> List()
        {
            var products = await _context.products
        .Include(p => p.category)
        .Include(p => p.manufacturer)
        .Include(p => p.subCategory)
        .ToListAsync();
            ViewBag.NewOrdersCount = _context.Orderss
.Count(o => o.OrderStatus == "Pending");

            return View(products);
        }
        // =========================
        // CREATE - GET
        // =========================
        public IActionResult Create()
        {
            ViewBag.categoryId = new SelectList(_context.Categories, "Id", "CategoryName");
            ViewBag.manufacturerId = new SelectList(_context.manufacturers, "id", "name");
            ViewBag.subCategoryId = new SelectList(_context.subcategories, "Id", "SubName");

            ViewBag.Categories = _context.Categories.ToList();
            ViewBag.SubCategories = _context.subcategories.ToList();
            ViewBag.Manufacturers = _context.manufacturers.ToList();
            return View();
        }
        // =========================
        // CREATE - POST
        // =========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(productVM model)
        {
            ViewBag.Categories = _context.Categories.ToList();
            ViewBag.SubCategories = _context.subcategories.ToList();
            ViewBag.Manufacturers = _context.manufacturers.ToList();
            if (!ModelState.IsValid)
            {
                ViewBag.categoryId = new SelectList(_context.Categories, "Id", "CategoryName");
                ViewBag.manufacturerId = new SelectList(_context.manufacturers, "id", "name");
                ViewBag.subCategoryId = new SelectList(_context.subcategories, "Id", "SubName");
                return View(model);
            }

            if (model.image == null || model.image.Length == 0)
            {
                ModelState.AddModelError("Image", "Please select an image");
                ViewBag.categoryId = new SelectList(_context.Categories, "Id", "CategoryName");
                ViewBag.manufacturerId = new SelectList(_context.manufacturers, "id", "name");
                ViewBag.subCategoryId = new SelectList(_context.subcategories, "Id", "SubName");
                return View(model);
            }

            // Ensure image folder exists
            if (!Directory.Exists(_imageFolder))
            {
                Directory.CreateDirectory(_imageFolder);
            }

            // Generate unique file name
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(model.image.FileName);
            var filePath = Path.Combine(_imageFolder, fileName);

            // Save image
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await model.image.CopyToAsync(stream);
            }

            // Save product in database
            // 🔥 Generate Product Code from Category + Manufacturer
            var category = await _context.Categories.FindAsync(model.categoryId);
            var manufacturer = await _context.manufacturers.FindAsync(model.manufacturerId);
            var subcategory = await _context.subcategories.FindAsync(model.subCategoryId);

            if (category == null || manufacturer == null)
            {
                ModelState.AddModelError("", "Invalid category or manufacturer selected.");

                ViewBag.categoryId = new SelectList(_context.Categories, "Id", "CategoryName");
                ViewBag.manufacturerId = new SelectList(_context.manufacturers, "id", "name");
                ViewBag.subCategoryId = new SelectList(_context.subcategories, "Id", "SubName");

                return View(model);
            }

            var generatedCode = category.code + manufacturer.code + subcategory.Id;

            // Save product in database
            var product = new product
            {
                name = model.name,
                description = model.description,
                price = model.price,
                quantity = model.quantity,
                imagepath = fileName,
                categoryId = model.categoryId,
                manufacturerId = model.manufacturerId,
                subCategoryId = model.subCategoryId,
                productCode = generatedCode
            };

            _context.products.Add(product);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(List));
        }

        //==================
        //     CART
        //=================

        [HttpPost]
        //public async Task<IActionResult> addTocart(addtocartVM model)
        //{

        //    if (ModelState.IsValid)
        //    {
        //        var addCart = new Models.addtocart();
        //        addCart.productid = model.productid;
        //        addCart.userid = model.userid;
        //        addCart.quantity = model.quantity;
        //        addCart.unitPrice = model.unitPrice;
        //        addCart.addedAt = model.addedAt;
        //        addCart.totalPrice = model.totalPrice;

        //        _context.addtocart.Add(addCart);
        //        _context.SaveChanges();
        //    }
        //    return RedirectToAction("cart");
        //}
        [HttpPost]
        public async Task<IActionResult> addTocart(int productid, int quantity)
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login", "Auth");
            }

            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            var product = await _context.products.FindAsync(productid);

            if (product == null)
                return NotFound();

            var cartItem = new Models.addtocart
            {
                productid = productid,
                userid = userId,
                quantity = quantity,
                unitPrice = product.price,
                totalPrice = quantity * product.price,
                addedAt = DateTime.Now
            };

            _context.addtocart.Add(cartItem);
            await _context.SaveChangesAsync();

            return RedirectToAction("cart");
        }
        [Authorize]
        public async Task<IActionResult> cart()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            var cart = await _context.addtocart
                        .Where(x => x.userid == userId)
                        .Include(x => x.product)
                        .ToListAsync();

            return View(cart);
        }

        // =========================
        // DETAILS
        // =========================
        public async Task<IActionResult> Details(int id)
        {
            var product = await _context.products
                .Include(p => p.category)
                .Include(p => p.manufacturer)
                .Include(p => p.subCategory)
                .FirstOrDefaultAsync(p => p.id == id);

            if (product == null)
                return NotFound();

            return View(product);
        }

        // =========================
        // DELETE
        // =========================
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.products
                .Include(p => p.category)
                .Include(p => p.manufacturer)
                .Include(p => p.subCategory)
                .FirstOrDefaultAsync(p => p.id == id);

            if (product == null)
                return NotFound();

            return View(product);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.products.FindAsync(id);
            if (product == null)
                return NotFound();

            // Delete image from folder
            if (!string.IsNullOrEmpty(product.imagepath))
            {
                var imagePath = Path.Combine(_imageFolder, product.imagepath);
                if (System.IO.File.Exists(imagePath))
                {
                    System.IO.File.Delete(imagePath);
                }
            }

            _context.products.Remove(product);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // EDIT - GET
        //public async Task<IActionResult> Edit(int id)
        //{
        //    var product = await _context.products
        //        .Include(p => p.category)
        //        .Include(p => p.manufacturer)
        //        .Include(p => p.subCategory)
        //        .FirstOrDefaultAsync(p => p.id == id);

        //    if (product == null)
        //        return NotFound();

        //    ViewBag.category = _context.Categories.ToList();

        //    // Map to productVM for editing
        //    var model = new productVM
        //    {
        //        id = product.id,
        //        name = product.name,
        //        description = product.description,
        //        price = product.price,
        //        categoryId = product.categoryId
        //    };

        //    // Store current image in TempData/ViewBag for display
        //    ViewBag.CurrentImage = product.imagepath;

        //    return View(model);
        //}



        //public async Task<IActionResult> Edit(int id)
        //{
        //    var product = await _context.products
        //        .Include(p => p.category)
        //        .Include(p => p.manufacturer)
        //        .Include(p => p.subCategory)
        //        .FirstOrDefaultAsync(p => p.id == id);

        //    if (product == null)
        //        return NotFound();

        //    // Map to productVM for editing
        //    var model = new productVM
        //    {
        //        id = product.id,
        //        name = product.name,
        //        description = product.description,
        //        price = product.price,
        //        quantity = product.quantity,
        //        categoryId = product.categoryId,
        //        manufacturerId = product.manufacturerId,
        //        subCategoryId = product.subCategoryId,
        //        existingImagePath = product.imagepath // store current image path
        //    };

        //    // Dropdown lists
        //    ViewBag.Categories = new SelectList(_context.Categories, "Id", "CategoryName", product.categoryId);
        //    ViewBag.Manufacturers = new SelectList(_context.manufacturers, "id", "name", product.manufacturerId);
        //    ViewBag.SubCategories = new SelectList(_context.subcategories, "Id", "SubName", product.subCategoryId);

        //    return View(model);
        //}






        //// EDIT - POST
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Edit(productVM model)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        ViewBag.category = _context.Categories.ToList();
        //        return View(model);
        //    }

        //    var product = await _context.products.FindAsync(model.id);
        //    if (product == null)
        //        return NotFound();

        //    // Update fields
        //    product.name = model.name;
        //    product.description = model.description;
        //    product.price = model.price;
        //    product.quantity = model.quantity;
        //    product.categoryId = model.categoryId;
        //    product.manufacturerId = model.manufacturerId;
        //    product.subCategoryId = model.subCategoryId;

        //    // If new image uploaded
        //    if (model.image != null && model.image.Length > 0)
        //    {
        //        // Delete old image
        //        if (!string.IsNullOrEmpty(product.imagepath))
        //        {
        //            var oldPath = Path.Combine(_imageFolder, product.imagepath);
        //            if (System.IO.File.Exists(oldPath))
        //                System.IO.File.Delete(oldPath);
        //        }

        //        // Save new image
        //        var fileName = Guid.NewGuid().ToString() + Path.GetExtension(model.image.FileName);
        //        var filePath = Path.Combine(_imageFolder, fileName);

        //        using (var stream = new FileStream(filePath, FileMode.Create))
        //        {
        //            await model.image.CopyToAsync(stream);
        //        }

        //        product.imagepath = fileName;
        //    }

        //    _context.products.Update(product);
        //    await _context.SaveChangesAsync();

        //    return RedirectToAction(nameof(List));
        //}

        // =========================
        // EDIT - GET
        // =========================
        // =========================
        // EDIT - GET
        // =========================
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var product = await _context.products.FindAsync(id);
            if (product == null)
                return NotFound();

            var model = new productVM
            {
                id = product.id,
                name = product.name,
                description = product.description,
                price = product.price,
                quantity = product.quantity,
                categoryId = product.categoryId,
                manufacturerId = product.manufacturerId,
                subCategoryId = product.subCategoryId,
                existingImagePath = product.imagepath
            };

            ViewBag.categoryId = new SelectList(_context.Categories, "Id", "CategoryName", product.categoryId);
            ViewBag.manufacturerId = new SelectList(_context.manufacturers, "id", "name", product.manufacturerId);
            ViewBag.subCategoryId = new SelectList(_context.subcategories, "Id", "SubName", product.subCategoryId);

            return View(model);
        }

        // =========================
        // EDIT - POST
        // =========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, productVM model)
        {
            if (id != model.id)
                return NotFound();

            ViewBag.categoryId = new SelectList(_context.Categories, "Id", "CategoryName", model.categoryId);
            ViewBag.manufacturerId = new SelectList(_context.manufacturers, "id", "name", model.manufacturerId);
            ViewBag.subCategoryId = new SelectList(_context.subcategories, "Id", "SubName", model.subCategoryId);

            if (!ModelState.IsValid)
                return View(model);

            var product = await _context.products.FindAsync(id);
            if (product == null)
                return NotFound();

            // 🔥 Update image if new image selected
            if (model.image != null && model.image.Length > 0)
            {
                if (!Directory.Exists(_imageFolder))
                    Directory.CreateDirectory(_imageFolder);

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(model.image.FileName);
                var filePath = Path.Combine(_imageFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await model.image.CopyToAsync(stream);
                }

                // delete old image
                if (!string.IsNullOrEmpty(product.imagepath))
                {
                    var oldPath = Path.Combine(_imageFolder, product.imagepath);
                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);
                }

                product.imagepath = fileName;
            }

            // 🔥 Regenerate Product Code
            var category = await _context.Categories.FindAsync(model.categoryId);
            var manufacturer = await _context.manufacturers.FindAsync(model.manufacturerId);
            var subcategory = await _context.subcategories.FindAsync(model.subCategoryId);

            var generatedCode = category.code + manufacturer.code + subcategory.Id;

            // Update fields
            product.name = model.name;
            product.description = model.description;
            product.price = model.price;
            product.quantity = model.quantity;
            product.categoryId = model.categoryId;
            product.manufacturerId = model.manufacturerId;
            product.subCategoryId = model.subCategoryId;
            product.productCode = generatedCode;

            _context.products.Update(product);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }



        [Authorize]
        public async Task<IActionResult> ProductDetail(int id)
        {
            var product = await _context.products
                .Include(p => p.category)
                .Include(p => p.manufacturer)
                .Include(p => p.subCategory)
                .FirstOrDefaultAsync(p => p.id == id);

            if (product == null)
                return NotFound();

            var randomProducts = await _context.products
                .Where(p => p.id != id)
                .OrderBy(x => Guid.NewGuid())
                .Take(3)
                .Include(p => p.category)
                .Include(p => p.subCategory)
                .Include(p => p.manufacturer)
                .ToListAsync();

            ViewBag.RandomProducts = randomProducts;

            return View(product);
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

        [Authorize]
        public async Task<IActionResult> RemoveCartItem(int id)
        {
            var cartItem = await _context.addtocart.FindAsync(id);

            if (cartItem != null)
            {
                _context.addtocart.Remove(cartItem);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("cart");
        }

        [HttpPost]
        public IActionResult UpdateCartQuantity([FromBody] CartUpdateVM model)
        {
            var cartItem = _context.addtocart.FirstOrDefault(x => x.id == model.id);

            if (cartItem != null)
            {
                cartItem.quantity = model.quantity;
                _context.SaveChanges();
            }   

            return Json(new { success = true });
        
        }


    }
}
