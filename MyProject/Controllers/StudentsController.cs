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

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Student std)
        {
           if(ModelState.IsValid)
            {
                _context.Students.Add(std);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View();

        }


        [HttpGet]
        public IActionResult Edit(int id)
        {
            var std = _context.Students.FirstOrDefault(s => s.Id == id);
            if (std == null)
            {
                return NotFound();
            }
            return View(std);
        }

        [HttpPost]
        public IActionResult Edit(Student std)
        {
            if (ModelState.IsValid)
            {
                _context.Students.Update(std);
                _context.SaveChanges();
                return RedirectToAction("Index");

            }
            return View();
        }

        public IActionResult Delete(int id)
        {
            var std = _context.Students.FirstOrDefault(s => s.Id == id);
            if (std == null)
            {
                return NotFound();
            }
            _context.Students.Remove(std);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
}}
