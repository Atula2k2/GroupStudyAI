using Microsoft.AspNetCore.Mvc;
using GroupStudyAI.Data;
using GroupStudyAI.Models;
using Microsoft.EntityFrameworkCore;

namespace GroupStudyAI.Controllers
{
    public class TaskController : Controller
    {
        private readonly AppDbContext _context;

        public TaskController(
            AppDbContext context)
        {
            _context = context;
        }

        // TASK LIST
        public IActionResult Index()
        {
            var tasks =
                _context.Tasks
                .Include(x => x.User)
                .ToList();

            return View(tasks);
        }

        // DETAILS
        public IActionResult Details(int id)
        {
            var task =
                _context.Tasks
                .Include(x => x.User)
                .FirstOrDefault(
                    x => x.Id == id);

            if (task == null)
            {
                return RedirectToAction(
                    "Index");
            }

            return View(task);
        }

        // CREATE GET
        public IActionResult Create()
        {
            ViewBag.Users =
                _context.Users.ToList();

            return View();
        }

        // CREATE POST
        [HttpPost]
        public IActionResult Create(
            TaskItem model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Users =
                    _context.Users.ToList();

                return View(model);
            }

            _context.Tasks.Add(model);

            _context.SaveChanges();

            return RedirectToAction(
                "Index");
        }

        // EDIT GET
        public IActionResult Edit(int id)
        {
            var task =
                _context.Tasks.Find(id);

            ViewBag.Users =
                _context.Users.ToList();

            return View(task);
        }

        // EDIT POST
        [HttpPost]
        public IActionResult Edit(
            TaskItem model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Users =
                    _context.Users.ToList();

                return View(model);
            }

            _context.Tasks.Update(model);

            _context.SaveChanges();

            return RedirectToAction(
                "Index");
        }

        // DELETE
        public IActionResult Delete(int id)
        {
            var task =
                _context.Tasks.Find(id);

            if (task != null)
            {
                _context.Tasks.Remove(task);

                _context.SaveChanges();
            }

            return RedirectToAction(
                "Index");
        }
    }
}