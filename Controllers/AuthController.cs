using Humanizer;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Threading.Tasks;
using WebApplicationOdev.App_Data;
using WebApplicationOdev.Models.Db_Models;
using WebApplicationOdev.Models.Login;
using WebApplicationOdev.Models.ViewModels;

namespace WebApplicationOdev.Controllers
{
    [AllowAnonymous]
    public class AuthController : Controller
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }
        private async Task SignIn(User user, string role)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, role)
            };

            var identity = new ClaimsIdentity(claims, "CookieAuth");
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(principal);
        }


        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterPageVM model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var checkedUser = await _context.Users
                .FirstOrDefaultAsync(x =>
                    x.Email == model.Email &&
                    x.IsActive
                );

            if (checkedUser != null)
            {
                ModelState.AddModelError("", "Bu hesap zaten kayıtlı.");
                return View(model);
            }

            try
            {
                var userCode = "UC" + DateTime.UtcNow.ToString("yyMMddHHmmssfff");

                var newUser = new User
                {
                    Id = userCode,
                    Email = model.Email,
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    Password = model.Password,
                    Phone = model.Phone ?? "",
                    IsActive = true,
                    IsAdmin = false
                };

                _context.Users.Add(newUser);
                await _context.SaveChangesAsync();

                await SignIn(newUser, "Customer");

                return RedirectToAction("Index", "Customer");
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "Kayıt sırasında bir hata oluştu. Lütfen tekrar deneyin.");
                return View(model);
            }
        }


        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                if (User.IsInRole("Admin"))
                    return RedirectToAction("Index", "Admin");
                else if (User.IsInRole("Employee"))
                    return RedirectToAction("Index", "Employee");
                else if (User.IsInRole("Customer"))
                    return RedirectToAction("Index", "Customer");
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(Login model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _context.Users
                .FirstOrDefaultAsync(x =>
                    x.Email == model.Email &&
                    x.Password == model.Password &&
                    x.IsActive
                );

            if (user == null)
            {
                ModelState.AddModelError("", "E-posta veya şifre hatalı");
                return View(model);
            }

            if (user.IsAdmin)
            {
                await SignIn(user, "Admin");
                return RedirectToAction("Index", "Admin");
            }

            bool isEmployee = await _context.Employees
                .AnyAsync(x => x.EmployeeCode == user.Id);

            if (isEmployee)
            {
                await SignIn(user, "Employee");
                return RedirectToAction("Index", "Employee");
            }
            else
            {
                await SignIn(user, "Customer");
                return RedirectToAction("Index", "Customer");
            }
        }


        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync();
            return RedirectToAction("Login", "Auth");
        }
    }
}
