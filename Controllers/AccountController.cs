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

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Account/Login
        [HttpGet]
        public IActionResult Login()
        {
            return View("~/Views/Login.cshtml");
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.UstEmail == model.UstEmail && u.PasswordHash == model.Password);

                if (user != null)
                {
                    if (user.AccountStatusID == 2)
                    {
                        ModelState.AddModelError(string.Empty, "Your account is currently suspended.");
                        return View("~/Views/Login.cshtml", model);
                    }

                    // Store basic user session info
                    HttpContext.Session.SetInt32("UserID", user.UserID);
                    HttpContext.Session.SetString("FullName", user.FullName);

                    return RedirectToAction("Index", "ItemListings");
                }

                ModelState.AddModelError(string.Empty, "Invalid UST Email or Password.");
            }

            return View("~/Views/Login.cshtml", model);
        }

        // GET: /Account/Register
        [HttpGet]
        public IActionResult Register()
        {
            return View("~/Views/Register.cshtml");
        }

        // POST: /Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var emailExists = await _context.Users.AnyAsync(u => u.UstEmail == model.UstEmail);
                if (emailExists)
                {
                    ModelState.AddModelError("UstEmail", "This UST Email is already registered.");
                    return View("~/Views/Register.cshtml", model);
                }

                var newUser = new User
                {
                    FullName = model.FullName,
                    UstEmail = model.UstEmail,
                    StudentNumber = model.StudentNumber,
                    PasswordHash = model.Password, // Plain for demo/lab; hash in production
                    RoleID = 1, // Student
                    AccountStatusID = 1, // Active
                    CreatedAt = DateTime.Now
                };

                _context.Users.Add(newUser);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Login));
            }

            return View("~/Views/Register.cshtml", model);
        }

        // GET: /Account/Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction(nameof(Login));
        }
    }
}