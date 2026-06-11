using Microsoft.AspNetCore.Mvc;
using MyProject.Models;

namespace MyProject.Controllers
{
    public class StudentsController : Controller
    {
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

        public IActionResult Index()
        {
            return View();
        }
    }
}
