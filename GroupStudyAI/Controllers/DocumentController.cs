using Microsoft.AspNetCore.Mvc;
using GroupStudyAI.Data;
using GroupStudyAI.Models;

namespace GroupStudyAI.Controllers
{
    public class DocumentController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public DocumentController(
            AppDbContext context,
            IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // LIST
        public IActionResult Index()
        {
            var docs =
                _context.Documents
                .ToList();

            return View(docs);
        }

        // UPLOAD GET
        public IActionResult Upload()
        {
            ViewBag.Groups =
                _context.Groups.ToList();

            return View();
        }

        // UPLOAD POST
        [HttpPost]
        public IActionResult Upload(
            IFormFile file,
            int GroupId)
        {
            if (file != null)
            {
                string folder =
                    Path.Combine(
                        _env.WebRootPath,
                        "uploads");

                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(
                        folder);
                }

                string fileName =
                    Guid.NewGuid()
                    + "_"
                    + file.FileName;

                string path =
                    Path.Combine(
                        folder,
                        fileName);

                using (var stream =
                    new FileStream(
                        path,
                        FileMode.Create))
                {
                    file.CopyTo(stream);
                }

                Document doc =
                    new Document()
                    {
                        FileName =
                            file.FileName,

                        FilePath =
                            fileName,

                        GroupId =
                            GroupId
                    };

                _context.Documents
                    .Add(doc);

                _context.SaveChanges();
            }

            return RedirectToAction(
                "Index");
        }

        // DOWNLOAD
        public IActionResult Download(int id)
        {
            var doc =
                _context.Documents
                .Find(id);

            if (doc == null)
            {
                return NotFound();
            }

            string path =
                Path.Combine(
                    _env.WebRootPath,
                    "uploads",
                    doc.FilePath);

            byte[] bytes =
                System.IO.File
                .ReadAllBytes(path);

            return File(
                bytes,
                "application/octet-stream",
                doc.FileName);
        }

        // DELETE
        public IActionResult Delete(int id)
        {
            var doc =
                _context.Documents
                .Find(id);

            if (doc != null)
            {
                _context.Documents
                    .Remove(doc);

                _context.SaveChanges();
            }

            return RedirectToAction(
                "Index");
        }
    }
}