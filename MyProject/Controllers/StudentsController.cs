using Microsoft.AspNetCore.Mvc;
using MyProject.Data;
using MyProject.Models;

namespace MyProject.Controllers
{
    public class StudentsController : Controller
    {
        private readonly AppDbContext _context;
        public StudentsController(AppDbContext context)
        {
            _context = context;
        }

       

        public IActionResult Index()
        {
            var stds = _context.Students.ToList();
            return View(stds);
        }

       

        [HttpGet]
        public IActionResult AddStudents()
        {
            return View();
        }
        [HttpPost]
        public IActionResult AddStudents(Student std)
        {
            if(ModelState.IsValid)
            {
                ViewBag.Message = "Student Added " + std.Name;
                ModelState.Clear();
                return View();

            }
            return View();
        }

 

        
    }
}
