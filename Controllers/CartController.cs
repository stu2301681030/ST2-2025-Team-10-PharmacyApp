using Microsoft.AspNetCore.Mvc;
using PharmacyApp.Data;
using PharmacyApp.Services;
using PharmacyApp.Models;

namespace PharmacyApp.Controllers
{
    public class CartController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ICartService _cartService;

        public CartController(AppDbContext context, ICartService cartService)
        {
            _context = context;
            _cartService = cartService;
        }

        [HttpPost]
        public IActionResult Add(int medicineId)
        {
            var medicine = _context.Medicines.Find(medicineId);
            if (medicine != null)
            {
                _cartService.AddToCart(medicine);
            }
            return RedirectToAction("Index", "Medicines");
        }

        public IActionResult Index()
        {
            var cart = _cartService.GetCart();
            return View(cart);
        }

        [HttpPost]
        public IActionResult Remove(int id)
        {
            var cart = _cartService.GetCart();
            var item = cart.FirstOrDefault(m => m.Id == id);
            if (item != null)
            {
                cart.Remove(item);
                HttpContext.Session.SetString("Cart", System.Text.Json.JsonSerializer.Serialize(cart));
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Clear()
        {
            _cartService.ClearCart();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Checkout()
        {
            var cart = _cartService.GetCart();
            if (!cart.Any())
                return RedirectToAction("Index");

            return View(new CheckoutViewModel());
        }

        [HttpPost]
        public IActionResult Checkout(CheckoutViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            _cartService.ClearCart();
            TempData["Success"] = "✅ Поръчката е приета успешно! Благодарим ви за покупката ❤️";

            return RedirectToAction("Success");
        }

        public IActionResult Success()
        {
            return View();
        }
    }
}
