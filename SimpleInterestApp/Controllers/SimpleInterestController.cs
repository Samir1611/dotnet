using Microsoft.AspNetCore.Mvc;
using SimpleInterestApp.Models;

namespace SimpleInterestApp.Controllers
{
    public class SimpleInterestController : Controller
    {
        // Step 1: Display input form
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        // Step 2: Calculate and display result
        [HttpPost]
        public IActionResult Calculate(SimpleInterest model)
        {
            if (ModelState.IsValid)
            {
                return View("Result", model); // send model to Result page
            }
            return View("Index", model);
        }
    }
}