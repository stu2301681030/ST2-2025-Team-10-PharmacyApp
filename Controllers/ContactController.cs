using Microsoft.AspNetCore.Mvc;
using PharmacyApp.Models;

namespace PharmacyApp.Controllers
{
    public class ContactController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View(new ContactFormModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(ContactFormModel model)
        {
            if (!ModelState.IsValid)
            {
             
                return View(model);
            }

         
            TempData["ContactSuccess"] = "Благодарим! Съобщението е изпратено. Ще се свържем с Вас скоро.";

         
            return RedirectToAction("Index");
        }
    }
}
