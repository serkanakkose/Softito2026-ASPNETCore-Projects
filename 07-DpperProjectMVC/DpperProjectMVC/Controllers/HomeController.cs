using DpperProjectMVC.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace DpperProjectMVC.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var users    = Context.Listeleme<UserModel>("UserViewAll").ToList();
            var projects = Context.Listeleme<ProjectModel>("ProjectViewAll").ToList();
            var statuses = Context.Listeleme<StatusModel>("StatusViewAll").ToList();
            var tasks    = Context.Listeleme<TaskModel>("TaskViewAll").ToList();

            ViewBag.UserCount    = users.Count;
            ViewBag.ProjectCount = projects.Count;
            ViewBag.StatusCount  = statuses.Count;
            ViewBag.TaskCount    = tasks.Count;

            ViewBag.CompletedCount = tasks.Count(t => t.StatusName == "Tamamlandi");
            ViewBag.InProgressCount = tasks.Count(t => t.StatusName == "Devam Ediyor");
            ViewBag.WaitingCount = tasks.Count(t => t.StatusName == "Bekliyor");
            ViewBag.CancelledCount = tasks.Count(t => t.StatusName == "Iptal Edildi");

            ViewBag.RecentTasks = tasks.OrderByDescending(t => t.TaskId).Take(5).ToList();

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
