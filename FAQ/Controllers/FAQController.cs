/*Virginia Villalobos
 * COP4813.0M1
 * FAQ Filtering App
 * 
 * *FAQController.cs
 * *Determines routing
 * *Defines actions
 * */


using FAQ.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace FAQ.Controllers
{
    public class FAQController : Controller
    {
        //References DB for viewbag to use
        private FAQContext context { get; set; }
        public FAQController(FAQContext ctx)
        {
            context = ctx;
        }

        //The Index action is used to pass the filter ids to a Queryable object for the Where clause
        public IActionResult Index(string topicId, string categoryId)
        {
            var questions = context.Questions.Include(q => q.Topic).Include(q => q.Category).AsQueryable();

            if (!string.IsNullOrEmpty(topicId))
                questions = questions.Where(q => q.TopicId == topicId);

            if (!string.IsNullOrEmpty(categoryId))
                questions = questions.Where(q => q.CategoryId == categoryId);

            ViewBag.SelectedTopic = topicId;
            ViewBag.SelectedCategory = categoryId;

            ViewBag.Topics = context.Topics.ToList();
            ViewBag.Categories = context.Categories.ToList();

            return View(questions.ToList());
        }

        //The slug changes the URL to match industry standards- lowercase, with hyphens instead of spaces
        [NonAction]
        public string GetSlug(string name)
        {
            return name.Replace(' ', '-').ToLower();
        }
        
    }
}