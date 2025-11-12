using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmacyApp.Data;
using PharmacyApp.Models;

namespace PharmacyApp.Controllers
{
    public class OrdersController : Controller
    {
        private readonly AppDbContext _context;

        public OrdersController(AppDbContext context)
        {
            _context = context;
        }

      
        public async Task<IActionResult> Index()
        {
            var orders = await _context.Orders
                .Include(o => o.Customer)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            return View(orders);
        }

      
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Customers = _context.Customers.ToList();
            ViewBag.Medicines = _context.Medicines.ToList();
            return View();
        }

      
        [HttpPost]
        public async Task<IActionResult> Create(int? customerId, string? customCustomerName,
                                               int? medicineId, string? customMedicineName, int quantity)
        {
            if (quantity <= 0)
                ModelState.AddModelError("", "Количество трябва да е положително число.");

            Customer customer;
            if (!string.IsNullOrWhiteSpace(customCustomerName))
            {
                customer = new Customer { FullName = customCustomerName, Email = "unknown@example.com" };
                _context.Customers.Add(customer);
                await _context.SaveChangesAsync();
            }
            else
            {
                customer = await _context.Customers.FindAsync(customerId);
            }

            Medicine medicine;
            if (!string.IsNullOrWhiteSpace(customMedicineName))
            {
                medicine = new Medicine { Name = customMedicineName, Price = 0m, Stock = 0 };
                _context.Medicines.Add(medicine);
                await _context.SaveChangesAsync();
            }
            else
            {
                medicine = await _context.Medicines.FindAsync(medicineId);
            }

            if (customer == null || medicine == null)
                ModelState.AddModelError("", "Невалидни данни за клиент или лекарство.");

            if (ModelState.IsValid)
            {
                var order = new Order
                {
                    CustomerId = customer!.Id,
                    CreatedAt = DateTime.Now,
                    OrderItems = new List<OrderItem>
                    {
                        new OrderItem
                        {
                            MedicineId = medicine!.Id,
                            Quantity = quantity,
                            UnitPrice = medicine.Price
                        }
                    }
                };

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            ViewBag.Customers = _context.Customers.ToList();
            ViewBag.Medicines = _context.Medicines.ToList();
            return View();
        }

     
        public async Task<IActionResult> Details(int id)
        {
            var order = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderItems)
                .ThenInclude(i => i.Medicine)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
                return NotFound();

            return View(order);
        }

       
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(i => i.Medicine)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
                return NotFound();

            ViewBag.Customers = _context.Customers.ToList();
            ViewBag.Medicines = _context.Medicines.ToList();

            return View(order);
        }

     
        [HttpPost]
        public async Task<IActionResult> Edit(int id, int customerId, int medicineId, int quantity)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
                return NotFound();

            var medicine = await _context.Medicines.FindAsync(medicineId);
            if (medicine == null)
                ModelState.AddModelError("", "Невалидно лекарство.");

            if (ModelState.IsValid)
            {
                order.CustomerId = customerId;

                var item = order.OrderItems.FirstOrDefault();
                if (item != null)
                {
                    item.MedicineId = medicineId;
                    item.Quantity = quantity;
                    item.UnitPrice = medicine!.Price;
                }

                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            ViewBag.Customers = _context.Customers.ToList();
            ViewBag.Medicines = _context.Medicines.ToList();
            return View(order);
        }

      
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var order = await _context.Orders
                .Include(o => o.Customer)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
                return NotFound();

            return View(order);
        }

     
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
                return NotFound();

            _context.OrderItems.RemoveRange(order.OrderItems);
            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }
    }
}
