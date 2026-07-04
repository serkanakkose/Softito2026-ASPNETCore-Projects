using Dapper;
using Microsoft.AspNetCore.Mvc;
using DpperProjectMVC.Models;

namespace DpperProjectMVC.Controllers
{
    public class RaporController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.Users    = Context.Listeleme<UserModel>("UserViewAll");
            ViewBag.Projects = Context.Listeleme<ProjectModel>("ProjectViewAll");
            ViewBag.Statuses = Context.Listeleme<StatusModel>("StatusViewAll");
            return View();
        }

        public IActionResult TumGorevler()
        {
            var data = Context.Listeleme<TaskModel>("RaporTumGorevler");
            return View(data);
        }

        public IActionResult UserGorev(int id)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@UserId", id);

            var data = Context.Listeleme<TaskModel>("RaporUserGorev", param);
            return View(data);
        }

        public IActionResult ProjectGorev(int id)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@ProjectId", id);

            var data = Context.Listeleme<TaskModel>("RaporProjectGorev", param);
            return View(data);
        }

        public IActionResult StatusGorev(int id)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@StatusId", id);

            var data = Context.Listeleme<TaskModel>("RaporStatusGorev", param);
            return View(data);
        }

        public IActionResult Completed()
        {
            var data = Context.Listeleme<TaskModel>("RaporCompletedTasks");
            return View(data);
        }
    }
}