using Microsoft.AspNetCore.Mvc;
using PetBlog.Models;
using System.Diagnostics;

namespace PetBlog.Controllers
{
    public class HomeController : Controller
    {
        private static List<News> news = new List<News>
        {
            new News { Id = 1, Title = "Як привчити кошеня до лотка",
                Text = "Ставте лоток у тихому місці та хваліть кошеня після кожного вдалого разу.",
                Date = new DateTime(2026, 11, 20) },
            new News { Id = 2, Title = "Скільки гуляти з собакою",
                Text = "Більшості собак потрібно щонайменше дві прогулянки на день по 30–60 хвилин.",
                Date = new DateTime(2026, 11, 25) },
            new News { Id = 3, Title = "Догляд за хом'яком",
                Text = "Міняйте підстилку раз на тиждень і не ставте клітку на протязі.",
                Date = new DateTime(2026, 12, 1) }
        };

        public IActionResult Index()
        {
            return View(news);
        }

        public IActionResult Settings()
        {
            
            string theme = "light";
            if (Request.Cookies.ContainsKey("theme"))
            {
                theme = Request.Cookies["theme"]!;
            }

            ViewBag.Theme = theme;
            return View();
        }

        [HttpPost]
        public IActionResult Settings(string theme)
        {
            Response.Cookies.Append("theme", theme, new CookieOptions
            {
                Expires = DateTimeOffset.Now.AddDays(30)
            });

            return RedirectToAction(nameof(Index));
        }
    }
}
