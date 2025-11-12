using Microsoft.AspNetCore.Mvc;
using PharmacyApp.Data;
using PharmacyApp.Models;
using Microsoft.EntityFrameworkCore;

namespace PharmacyApp.Controllers
{
    public class SuppliersController : Controller
    {
        private readonly AppDbContext _context;

        public SuppliersController(AppDbContext context)
        {
            _context = context;
        }

      
        public async Task<IActionResult> Index()
        {
            var suppliers = await _context.Suppliers.ToListAsync();
            return View(suppliers);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var supplier = await _context.Suppliers
                .Include(s => s.Medicines)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (supplier == null) return NotFound();

            return View(supplier);
        }
    }
}
