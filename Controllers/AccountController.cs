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
        private readonly AppDbContext _context;
        private readonly PasswordHasher<User> _passwordHasher = new();

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Account/Register
        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "ItemListings");

            return View();
        }

        // POST: /Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Check if UST Email is already registered
            var emailExists = await _context.Users.AnyAsync(u => u.UstEmail == model.UstEmail);
            if (emailExists)
            {
                ModelState.AddModelError("UstEmail", "This UST Email is already registered.");
                return View(model);
            }

            // Check if Student Number is already registered
            var studentNumExists = await _context.Users.AnyAsync(u => u.StudentNumber == model.StudentNumber);
            if (studentNumExists)
            {
                ModelState.AddModelError("StudentNumber", "This Student Number is already registered.");
                return View(model);
            }

            var newUser = new User
            {
                FullName = model.FullName,
                UstEmail = model.UstEmail,
                StudentNumber = model.StudentNumber,
                RoleID = 1, // Student
                AccountStatusID = 1, // Active
                CreatedAt = DateTime.Now
            };

            // Hash password so VerifyHashedPassword in Login succeeds
            newUser.PasswordHash = _passwordHasher.HashPassword(newUser, model.Password);

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Account created successfully! Please log in.";
            return RedirectToAction(nameof(Login));
        }

        // GET: /Account/Login
        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "ItemListings");

            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.UstEmail == model.UstEmail);

            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid UST Email or Password.");
                return View(model);
            }

            var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, model.Password);
            if (result == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError(string.Empty, "Invalid UST Email or Password.");
                return View(model);
            }

            if (user.AccountStatusID == 2)
            {
                ModelState.AddModelError(string.Empty, "Your account is currently suspended.");
                return View(model);
            }

            string roleName = user.RoleID == 2 ? "Admin" : "Student";

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserID.ToString()),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Email, user.UstEmail),
                new Claim(ClaimTypes.Role, roleName)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            return RedirectToAction("Index", "ItemListings");
        }

        // POST: /Account/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(Login));
        }
    }
}