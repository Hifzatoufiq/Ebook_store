using eBookStore.Data;
using eBookStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace eBookStore.Controllers
{
    public class OrderController : Controller
    {
        private readonly ContextDB _context;
        public OrderController(ContextDB context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }
        [Authorize]
        public async Task<IActionResult> Checkout()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            //var cart = await _context.addtocart
            //            .Where(x => x.userid == userId)
            //            .Include(x => x.product)
            //            .ToListAsync();

            //ViewBag.Cart = cart;

            //decimal subtotal = cart.Sum(x => x.totalPrice);
            //ViewBag.Subtotal = subtotal;

            var cart = _context.addtocart
    .Where(x => x.userid == userId)
    .Include(x => x.product)
    .ToList();

            var subtotal = cart.Sum(x => x.unitPrice * x.quantity);

            ViewBag.Cart = cart;
            ViewBag.Subtotal = subtotal;
            return View();
        }
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> PlaceOrder(Order model)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            var cart = await _context.addtocart
                        .Where(x => x.userid == userId)
                        .Include(x => x.product)
                        .ToListAsync();

            if (!cart.Any())
                return RedirectToAction("cart", "product");

            decimal subtotal = cart.Sum(x => x.totalPrice);

            decimal deliveryCharges = model.Distance <= 3 ? 0 : 5;

            var order = new Order
            {
                UserId = userId,
                CustomerName = model.CustomerName,
                Email = model.Email,
                Phone = model.Phone,
                Address = model.Address,
                Distance = model.Distance,
                DeliveryCharges = deliveryCharges,
                TotalAmount = cart.Sum(x => x.unitPrice * x.quantity) + deliveryCharges, // ignore model.TotalAmount
                PaymentType = model.PaymentType,
                OrderDate = DateTime.Now
            };

            _context.Orderss.Add(order);
            await _context.SaveChangesAsync();

            foreach (var item in cart)
            {
                var orderItem = new OrderItem
                {
                    OrderId = order.Id,
                    ProductId = item.productid,
                    Quantity = item.quantity,
                    UnitPrice = item.unitPrice,
                    TotalPrice = item.unitPrice * item.quantity
                };

                _context.OrderItemss.Add(orderItem);
            }

            await _context.SaveChangesAsync();

            // clear cart
            _context.addtocart.RemoveRange(cart);
            await _context.SaveChangesAsync();

            return RedirectToAction("MyOrders");
        }
        [Authorize]
        public async Task<IActionResult> MyOrders()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            var orders = await _context.Orderss
                .Where(x => x.UserId == userId)
                .OrderByDescending(x => x.OrderDate)
                .ToListAsync();

            return View(orders);
        }

        public async Task<IActionResult> CancelOrder(int id)
        {
            var order = await _context.Orderss.FindAsync(id);

            if (order == null)
            {
                return NotFound();
            }

            if (order.OrderStatus == "Processing" || order.OrderStatus == "Pending")
            {
                order.OrderStatus = "Cancelled";
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("MyOrders");
        }



        public async Task<IActionResult> NewOrders()
        {
            var orders = await _context.Orderss
                .Where(o => o.OrderStatus == "Pending")
                .Include(o => o.OrderItems)
                .ThenInclude(i => i.Product)
                .ToListAsync();
            ViewBag.NewOrdersCount = _context.Orderss
.Count(o => o.OrderStatus == "Pending");

            return View(orders);
        }

        // ACCEPT ORDER
        public async Task<IActionResult> AcceptOrder(int id)
        {
            var order = await _context.Orderss.FindAsync(id);

            order.OrderStatus = "Processing";

            await _context.SaveChangesAsync();

            return RedirectToAction("NewOrders");
        }

        // ALL ORDERS
        public async Task<IActionResult> AllOrders(string search, string status)
        {
            var orders = _context.Orderss
                .Include(o => o.OrderItems)
                .ThenInclude(i => i.Product)
                .AsQueryable();

            orders = orders.Where(o =>
                o.OrderStatus == "Processing" ||
                o.OrderStatus == "Shipped" ||
                o.OrderStatus == "Delivered");

            if (!string.IsNullOrEmpty(search))
            {
                orders = orders.Where(o =>
                    o.CustomerName.Contains(search) ||
                    o.Id.ToString().Contains(search));
            }

            if (!string.IsNullOrEmpty(status))
            {
                orders = orders.Where(o => o.OrderStatus == status);
            }

            orders = orders.OrderByDescending(o => o.OrderDate);
            ViewBag.NewOrdersCount = _context.Orderss
.Count(o => o.OrderStatus == "Pending");

            return View(await orders.ToListAsync());
        }

        // CHANGE STATUS
        public async Task<IActionResult> ChangeStatus(int id, string status)
        {
            var order = await _context.Orderss.FindAsync(id);

            order.OrderStatus = status;

            await _context.SaveChangesAsync();

            return RedirectToAction("AllOrders");
        }




        public int GetNewOrdersCount()
        {
            return _context.Orderss.Count(o => o.OrderStatus == "Pending");
        }
    }
}
