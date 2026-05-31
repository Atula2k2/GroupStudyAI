using Microsoft.AspNetCore.Mvc;
using GroupStudyAI.Data;
using GroupStudyAI.Models;

namespace GroupStudyAI.Controllers
{
    public class AIController : Controller
    {
        private readonly AppDbContext _context;

        public AIController(
            AppDbContext context)
        {
            _context = context;
        }

        // AI PAGE
        public IActionResult Index()
        {
            ViewBag.Tasks =
                _context.Tasks.ToList();

            return View();
        }

        // AUTO ASSIGN
        public IActionResult Assign(int id)
        {
            var task =
                _context.Tasks
                .FirstOrDefault(
                    x => x.Id == id);

            if (task == null)
            {
                return RedirectToAction(
                    "Index");
            }

            var users =
                _context.Users
                .ToList();

            if (!users.Any())
            {
                return RedirectToAction(
                    "Index");
            }

            var bestUser =
                users
                .OrderBy(x =>
                    _context.Tasks.Count(
                        t =>
                        t.AssignedTo
                        == x.Id))
                .ThenByDescending(
                    x => x.Skill)
                .First();

            task.AssignedTo =
                bestUser.Id;

            task.User =
                bestUser;

            _context.SaveChanges();

            TempData["AI"] =
                "AI đã phân công cho: "
                + bestUser.FullName
                + " | Skill: "
                + bestUser.Skill;

            return RedirectToAction(
                "Index");
        }
    }
}