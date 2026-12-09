using Microsoft.AspNetCore.Mvc;
using PRGPatternExample.Models;

namespace PRGPatternExample.Controllers
{
    public class FeedbackController : Controller
    {
        // GET: /Feedback -> Redirects to Create so "Back to Feedback Form" works
        [HttpGet]
        public IActionResult Index()
        {
            return RedirectToAction(nameof(Create));
        }

        // GET: Display the form
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Process the form (PRG: Post -> Redirect -> Get)
        [HttpPost]
        public IActionResult CreatePOST(Feedback feedback)
        {
            if (ModelState.IsValid)
            {
                // Assume the feedback is saved to a database
                TempData["SuccessMessage"] = "Thank you for your feedback!";
                return RedirectToAction(nameof(Confirmation));
            }

            // If model state is not valid, show the form again
            return View("Create", feedback);
        }

        // GET: Confirmation page
        [HttpGet]
        public IActionResult Confirmation()
        {
            return View();
        }
    }
}

