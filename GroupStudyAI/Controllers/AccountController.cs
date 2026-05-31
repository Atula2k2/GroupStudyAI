using Microsoft.AspNetCore.Mvc;
using GroupStudyAI.Data;
using GroupStudyAI.Models;
using GroupStudyAI.ViewModels;

namespace GroupStudyAI.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        // REGISTER GET
        public IActionResult Register()
        {
            return View();
        }

        // REGISTER POST
        [HttpPost]
        public IActionResult Register(RegisterVM model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var exist =
                _context.Users.FirstOrDefault(
                    x => x.Email == model.Email);

            if (exist != null)
            {
                ViewBag.Error =
                    "Email đã tồn tại";

                return View(model);
            }

            User user = new User()
            {
                FullName = model.FullName,
                Email = model.Email,
                Skill = model.Skill ?? "",

                PasswordHash =
                    BCrypt.Net.BCrypt.HashPassword(
                        model.Password)
            };

            _context.Users.Add(user);

            _context.SaveChanges();

            TempData["Success"] =
                "Đăng ký thành công!";

            return RedirectToAction("Login");
        }

        // LOGIN GET
        public IActionResult Login()
        {
            return View();
        }

        // LOGIN POST
        [HttpPost]
        public IActionResult Login(LoginVM model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user =
                _context.Users.FirstOrDefault(
                    x => x.Email == model.Email);

            if (user == null)
            {
                ViewBag.Error =
                    "Email không tồn tại";

                return View(model);
            }

            bool checkPassword =
                BCrypt.Net.BCrypt.Verify(
                    model.Password,
                    user.PasswordHash);

            if (!checkPassword)
            {
                ViewBag.Error =
                    "Sai mật khẩu";

                return View(model);
            }

            HttpContext.Session.SetString(
                "UserEmail",
                user.Email);

            return RedirectToAction(
                "Index",
                "Home");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction(
"Index",
"Home");
        }
    }
}