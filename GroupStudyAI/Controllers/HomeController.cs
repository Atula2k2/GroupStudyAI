using Microsoft.AspNetCore.Mvc;
using GroupStudyAI.Data;
using Microsoft.EntityFrameworkCore;

namespace GroupStudyAI.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(
            AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.TotalUsers =
                _context.Users.Count();

            ViewBag.TotalGroups =
                _context.Groups.Count();

            ViewBag.TotalTasks =
                _context.Tasks.Count();

            ViewBag.TotalDocuments =
                _context.Documents.Count();

            ViewBag.DoneTasks =
                _context.Tasks
                .Count(x =>
                    x.Status == "Done");

            ViewBag.RecentTasks =
                _context.Tasks
                .Include(x => x.User)
                .OrderByDescending(
                    x => x.Id)
                .Take(5)
                .ToList();

            ViewBag.UpcomingTasks =
                _context.Tasks
                .Where(x =>
                    x.Deadline
                    >= DateTime.Now)
                .OrderBy(
                    x => x.Deadline)
                .Take(5)
                .ToList();

            ViewBag.RecentDocs =
                _context.Documents
                .OrderByDescending(
                    x => x.Id)
                .Take(5)
                .ToList();

            return View();
        }
    }
}