using Microsoft.AspNetCore.Mvc;
using StudentInfoApp.Models;

namespace StudentInfoApp.Controllers
{
    public class StudentController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Display(Student student)
        {
            if (ModelState.IsValid)
            {
                // Send the validated student model to the Display view
                return View(student);
            }

            // If validation fails, return to form
            return View("Index", student);
        }
    }
}