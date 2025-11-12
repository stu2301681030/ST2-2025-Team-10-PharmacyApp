using Microsoft.AspNetCore.Mvc;

namespace PharmacyApp.Controllers
{
    public class AboutController : Controller
    {
        public IActionResult Index() => View();

        public IActionResult More() => View();
    }
}
