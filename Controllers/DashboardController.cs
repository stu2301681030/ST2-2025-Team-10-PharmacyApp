using Microsoft.AspNetCore.Mvc;
using PharmacyApp.Data;

namespace PharmacyApp.Controllers
{
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.MedicineCount = _context.Medicines.Count();
            ViewBag.CustomerCount = _context.Customers.Count();
            ViewBag.SupplierCount = _context.Suppliers.Count();
            ViewBag.OrderCount = _context.Orders.Count();
            return View();
        }
    }
}
