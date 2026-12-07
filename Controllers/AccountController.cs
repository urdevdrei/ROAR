using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ROAR.Data;
using ROAR.Models;
using ROAR.Models.ViewModels;

namespace ROAR.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly PasswordHasher<User> _passwordHasher = new();

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Items");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Look up user in 'users' table along with role and status
            var user = await _context.Users
                .Include(u => u.Role)
                .Include(u => u.AccountStatus)
                .FirstOrDefaultAsync(u => u.UstEmail == model.UstEmail);

            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid UST Email or Password.");
                return View(model);
            }

            // Verify password against PasswordHash column
            var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, model.Password);
            if (result == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError(string.Empty, "Invalid UST Email or Password.");
                return View(model);
            }

            // Optional: Check AccountStatusID (e.g., block if Suspended/Banned)
            if (user.AccountStatus?.StatusName == "Suspended")
            {
                ModelState.AddModelError(string.Empty, "Your account is currently suspended.");
                return View(model);
            }

            // Create authentication cookie claims
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserID.ToString()),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Email, user.UstEmail),
                new Claim(ClaimTypes.Role, user.Role?.RoleName ?? "Student")
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            return RedirectToAction("Index", "Items");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Account");
        }
    }
}