using Microsoft.AspNetCore.Mvc;
using StudentManagement.IRepository;
using StudentManagement.Models;
using StudentManagement.Repository;

namespace StudentManagement.Controllers
{
    public class StudentController : Controller
    {
        private readonly IStudentRepository _repo;

        public StudentController(IStudentRepository repo)
        {
            _repo = repo;
        }

        public IActionResult Index()
        {
            var students = _repo.GetAll();
            ViewBag.Title = "Student List";
            return View(students);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Student student, string City, string Country)
        {
            if (!string.IsNullOrEmpty(City) || !string.IsNullOrEmpty(Country))
            {
                student.Address = new Address { City = City, Country = Country };
            }

            _repo.Add(student);
            TempData["Success"] = "Student added successfully!";
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var student = _repo.GetById(id);
            if (student == null) return NotFound();
            return View(student);
        }

        [HttpPost]
        public IActionResult Edit(Student student)
        {
            _repo.Update(student);
            TempData["Success"] = "Student updated successfully!";
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            _repo.Delete(id);
            TempData["Success"] = "Student deleted successfully!";
            return RedirectToAction("Index");
        }
    }

}
