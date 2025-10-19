/*Virginia Villalobos
 * COP4813.0M1
 * FAQ Filtering App
 * 
 * *HomeController.cs
 * *Determines routing
 * *Defines actions
 * *This page is what the app loads on & returns to to reset the filter when clicking "All FAQs"
 * */


using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using FAQ.Models;

namespace FAQ.Controllers
{
    public class HomeController : Controller
    {
        //References DB for viewbag to use
        private FAQContext context { get; set; }
        public HomeController(FAQContext ctx)
        {
            context = ctx;
        }

        //This is the index action for the Home/Index.cshtml page
        //Resets the filter
        public IActionResult Index()
        {
            var questions = context.Questions.Include(t => t.Topic).Include(c => c.Category).ToList(); // Assuming _context is your DbContext
            ViewBag.Topics = context.Topics.ToList();
            ViewBag.Categories = context.Categories.ToList();
            return View(questions);
        }

        //The slug changes the URL to match industry standards- lowercase, with hyphens instead of spaces
        [NonAction]
        public string GetSlug(string name)
        {
            return name.Replace(' ', '-').ToLower();
        }
    }
}
