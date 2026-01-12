using AppSurvey.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace AppSurvey.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<User> _signInManager;
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AccountController(SignInManager<User> signInManager,
                                 UserManager<User> userManager,
                                 RoleManager<IdentityRole> roleManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // ---------- LOGIN ----------
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            var result = await _signInManager.PasswordSignInAsync(email, password, false, false);

            if (result.Succeeded)
                return RedirectToAction("Index", "Home");

            ViewBag.Error = "Błędne dane logowania";
            return View();
        }

        // ---------- REJESTRACJA ADMINA ----------
        public IActionResult Register() => View();

        [HttpPost]
        public async Task<IActionResult> Register(string email, string password)
        {
            // 1. Tworzymy użytkownika
            var user = new User { UserName = email, Email = email };

            // 2. Tworzymy użytkownika w Identity
            var result = await _userManager.CreateAsync(user, password);

            if (result.Succeeded)
            {
                // 3. Sprawdzamy, czy rola Admin istnieje, jeśli nie – tworzymy ją
                if (!await _roleManager.RoleExistsAsync("Admin"))
                {
                    await _roleManager.CreateAsync(new IdentityRole("Admin"));
                }

                // 4. Przypisujemy rolę Admin do użytkownika
                await _userManager.AddToRoleAsync(user, "Admin");

                return RedirectToAction("Login");
            }

            // 5. Jeśli coś poszło nie tak – pokazujemy wszystkie błędy
            ViewBag.Error = string.Join("; ", result.Errors.Select(e => e.Description));
            return View();
        }

        // ---------- LOGOUT ----------
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
    }
}

