using Dapper;
using DpperProjectMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace dpperproject.Controllers
{
    public class TaskController : Controller
    {
        public IActionResult Index()
        {
            return View(Context.Listeleme<TaskModel>("TaskViewAll"));
        }

        public IActionResult EY(int id = 0)
        {
            ViewBag.Users    = Context.Listeleme<UserModel>("UserViewAll");
            ViewBag.Projects = Context.Listeleme<ProjectModel>("ProjectViewAll");
            ViewBag.Statuses = Context.Listeleme<StatusModel>("StatusViewAll");

            if (id == 0)
            {
                return View();
            }
            else
            {
                DynamicParameters param = new DynamicParameters();
                param.Add("@TaskId", id);

                return View(Context.Listeleme<TaskModel>("TaskViewById", param).FirstOrDefault());
            }
        }

        [HttpPost]
        public IActionResult EY(TaskModel task)
        {
            DynamicParameters param = new DynamicParameters();

            param.Add("@TaskId", task.TaskId);
            param.Add("@TaskTitle", task.TaskTitle);
            param.Add("@TaskDescription", task.TaskDescription);
            param.Add("@UserId", task.UserId);
            param.Add("@ProjectId", task.ProjectId);
            param.Add("@StatusId", task.StatusId);

            Context.ExecuteReturn("TaskEY", param);

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id = 0)
        {
            DynamicParameters param = new DynamicParameters();

            param.Add("@TaskId", id);

            Context.ExecuteReturn("TaskSil", param);

            return RedirectToAction("Index");
        }
    }
}