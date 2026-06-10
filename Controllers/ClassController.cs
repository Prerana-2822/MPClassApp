using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MPClassApp.Data;
using MPClassApp.Models;

namespace MPClassApp.Controllers
{
    public class ClassController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ClassController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View(_context.GSUClasses.ToList());
        }

        public IActionResult AddEdit(int id = 0)
        {
            ViewBag.Departments = new List<SelectListItem>
            {
                new SelectListItem { Text = "Computer Science", Value = "Computer Science" },
                new SelectListItem { Text = "Health Informatica", Value = "Health Informatica" },
                new SelectListItem { Text = "Math", Value = "Math" },
                new SelectListItem { Text = "Chemistry", Value = "Chemistry" }
            };

            if (id == 0)
                return View(new GSUClass());

            var course = _context.GSUClasses.Find(id);

            if (course == null)
                return NotFound();

            return View(course);
        }

        [HttpPost]
        public IActionResult AddEdit(GSUClass course)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Departments = new List<SelectListItem>
                {
                    new SelectListItem { Text = "Computer Science", Value = "Computer Science" },
                    new SelectListItem { Text = "Health Informatica", Value = "Health Informatica" },
                    new SelectListItem { Text = "Math", Value = "Math" },
                    new SelectListItem { Text = "Chemistry", Value = "Chemistry" }
                };

                return View(course);
            }

            if (course.CourseId == 0)
                _context.GSUClasses.Add(course);
            else
                _context.GSUClasses.Update(course);

            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
}

public IActionResult Delete(int id)
{
    var gsuClass = _context.GSUClasses.Find(id);

    if (gsuClass != null)
    {
        _context.GSUClasses.Remove(gsuClass);
        _context.SaveChanges();
    }

    return RedirectToAction(nameof(Index));
}
}
}