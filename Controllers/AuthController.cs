using Microsoft.AspNetCore.Mvc;
using PharmacyApp.Data;
using PharmacyApp.Models;
using System.Linq;
using Microsoft.AspNetCore.Identity;

namespace PharmacyApp.Controllers
{
    public class AuthController : Controller
    {
        private readonly AppDbContext _context;
        private readonly PasswordHasher<User> _passwordHasher;

        public AuthController(AppDbContext context)
        {
            _context = context;
            _passwordHasher = new PasswordHasher<User>();
        }

        // 🔹 Вход
        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Моля, въведете потребителско име и парола.";
                return View();
            }

            var user = _context.Users.FirstOrDefault(u => u.Username == username);

            if (user != null)
            {
                var verify = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);
                if (verify == PasswordVerificationResult.Success)
                {
                    TempData["Username"] = user.Username;
                    return RedirectToAction("Index", "Dashboard");
                }

                if (user.PasswordHash == password) // fallback plain
                {
                    TempData["Username"] = user.Username;
                    return RedirectToAction("Index", "Dashboard");
                }
            }

            ViewBag.Error = "Невалидно потребителско име или парола.";
            return View();
        }

        // 🔹 Регистрация
        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(string username, string email, string password, string confirmPassword)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(confirmPassword))
            {
                ViewBag.Error = "Моля, попълнете всички полета.";
                return View();
            }

            if (password != confirmPassword)
            {
                ViewBag.Error = "Паролите не съвпадат.";
                return View();
            }

            if (_context.Users.Any(u => u.Username == username))
            {
                ViewBag.Error = "Потребителското име вече съществува.";
                return View();
            }

            if (_context.Users.Any(u => u.Email == email))
            {
                ViewBag.Error = "Имейлът вече се използва.";
                return View();
            }

            var newUser = new User
            {
                Username = username,
                Email = email
            };

            newUser.PasswordHash = _passwordHasher.HashPassword(newUser, password);

            _context.Users.Add(newUser);
            _context.SaveChanges();

            ViewBag.Success = "Регистрацията беше успешна! Може да влезете.";
            return View();
        }

        // 🔹 Забравена парола
        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        // 🔹 Нулиране на парола (GET)
        [HttpGet]
        public IActionResult ResetPassword()
        {
            return View();
        }

        // 🔹 Нулиране на парола (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ResetPassword(string emailOrUsername)
        {
            if (string.IsNullOrEmpty(emailOrUsername))
            {
                ViewBag.Error = "Моля, въведете имейл или потребителско име.";
                return View();
            }

            // Тук можем да симулираме изпращане на имейл
            var user = _context.Users.FirstOrDefault(u => u.Email == emailOrUsername || u.Username == emailOrUsername);

            if (user == null)
            {
                ViewBag.Error = "Няма намерен потребител с такъв имейл или име.";
                return View();
            }

            ViewBag.Success = $"Изпратен е линк за нулиране на паролата към {emailOrUsername} (симулация).";
            return View();
        }

        // 🔹 Изход
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            Response.Cookies.Delete(".AspNetCore.Cookies");
            return RedirectToAction("Login", "Auth");
        }
    }
}
