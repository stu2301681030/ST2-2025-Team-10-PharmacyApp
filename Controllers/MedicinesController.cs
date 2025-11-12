using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmacyApp.Data;
using System.Globalization;
using System.Linq;
using System.Text;

namespace PharmacyApp.Controllers
{
    public class MedicinesController : Controller
    {
        private readonly AppDbContext _context;

        public MedicinesController(AppDbContext context) => _context = context;

        public IActionResult Index()
        {
            var medicines = _context.Medicines.AsNoTracking().ToList();
            return View(medicines);
        }

        [HttpGet]
        public IActionResult Search(string query, string q, string term)
        {
            
            var raw = !string.IsNullOrWhiteSpace(query) ? query
                    : !string.IsNullOrWhiteSpace(q)     ? q
                    : term;

            if (string.IsNullOrWhiteSpace(raw))
                return RedirectToAction(nameof(Index));

            string needle = Normalize(raw);

           
            var data = _context.Medicines.AsNoTracking().ToList();

            var results = data.Where(m =>
            {
                var n = Normalize(m.Name ?? "");
                var d = Normalize(m.Description ?? "");
                return n.Contains(needle) || d.Contains(needle);
            }).ToList();

            ViewBag.SearchQuery = raw;
            return View("Index", results);
        }

        public IActionResult Details(int id)
        {
            var medicine = _context.Medicines.AsNoTracking().FirstOrDefault(m => m.Id == id);
            if (medicine == null) return NotFound();
            return View(medicine);
        }

       
        private static string Normalize(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return string.Empty;

            var s = input.Trim().ToLower(new CultureInfo("bg-BG"));
     
            var formD = s.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder(formD.Length);
            foreach (var ch in formD)
            {
                var uc = CharUnicodeInfo.GetUnicodeCategory(ch);
                if (uc != UnicodeCategory.NonSpacingMark)
                    sb.Append(ch);
            }
            s = sb.ToString().Normalize(NormalizationForm.FormC);

        
            s = s.Replace("mg", "").Replace("-", " ").Replace("_", " ");
            while (s.Contains("  "))
                s = s.Replace("  ", " ");

            return s;
        }
    }
}
