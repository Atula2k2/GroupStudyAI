using Microsoft.AspNetCore.Mvc;
using GroupStudyAI.Data;
using GroupStudyAI.Models;
using Microsoft.EntityFrameworkCore;

namespace GroupStudyAI.Controllers
{
    public class GroupController : Controller
    {
        private readonly AppDbContext _context;

        public GroupController(
            AppDbContext context)
        {
            _context = context;
        }

        // DANH SÁCH NHÓM + SEARCH
        public IActionResult Index(
            string search)
        {
            var groups =
                _context.Groups
                .Include(x => x.Leader)
                .ToList();

            if (!string.IsNullOrEmpty(
                search))
            {
                groups =
                    groups
                    .Where(x =>
                    x.GroupName
                    .Contains(search))
                    .ToList();
            }

            ViewBag.Search =
                search;

            return View(groups);
        }

        // CHI TIẾT
        public IActionResult Details(
            int id)
        {
            var group =
                _context.Groups
                .Include(x => x.Leader)
                .FirstOrDefault(
                    x => x.Id == id);

            if (group == null)
            {
                return RedirectToAction(
                    "Index");
            }

            ViewBag.Members =
                _context.GroupMembers
                .Include(x => x.User)
                .Where(x =>
                    x.GroupId == id)
                .ToList();

            return View(group);
        }

        // CREATE GET
        public IActionResult Create()
        {
            ViewBag.Users =
                _context.Users
                .ToList();

            return View();
        }

        // CREATE POST
        [HttpPost]
        public IActionResult Create(
            Group model)
        {
            _context.Groups
                .Add(model);

            _context.SaveChanges();

            return RedirectToAction(
                "Index");
        }

        // EDIT GET
        public IActionResult Edit(
            int id)
        {
            var group =
                _context.Groups
                .Find(id);

            ViewBag.Users =
                _context.Users
                .ToList();

            return View(group);
        }

        // EDIT POST
        [HttpPost]
        public IActionResult Edit(
            Group model)
        {
            _context.Groups
                .Update(model);

            _context.SaveChanges();

            return RedirectToAction(
                "Index");
        }

        // DELETE
        public IActionResult Delete(
            int id)
        {
            var group =
                _context.Groups
                .Find(id);

            if (group != null)
            {
                _context.Groups
                    .Remove(group);

                _context.SaveChanges();
            }

            return RedirectToAction(
                "Index");
        }

        // ADD MEMBER GET
        public IActionResult AddMember(
            int id)
        {
            ViewBag.GroupId = id;

            ViewBag.Users =
                _context.Users
                .ToList();

            return View();
        }

        // ADD MEMBER POST
        [HttpPost]
        public IActionResult AddMember(
            GroupMember model)
        {
            _context.GroupMembers
                .Add(model);

            _context.SaveChanges();

            return RedirectToAction(
                "Details",
                new { id = model.GroupId });
        }

        // REMOVE MEMBER
        public IActionResult RemoveMember(
            int id)
        {
            var member =
                _context.GroupMembers
                .Find(id);

            int groupId =
                member.GroupId;

            _context.GroupMembers
                .Remove(member);

            _context.SaveChanges();

            return RedirectToAction(
                "Details",
                new { id = groupId });
        }
    }
}