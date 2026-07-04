using Dapper;
using DpperProjectMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace dpperproject.Controllers
{
    public class ProjectController : Controller
    {
        public IActionResult Index()
        {
            return View(Context.Listeleme<ProjectModel>("ProjectViewAll"));
        }

        public IActionResult EY(int id = 0)
        {
            if (id == 0)
            {
                return View();
            }
            else
            {
                DynamicParameters param = new DynamicParameters();
                param.Add("@ProjectId", id);

                return View(Context.Listeleme<ProjectModel>("ProjectViewById", param).FirstOrDefault());
            }
        }

        [HttpPost]
        public IActionResult EY(ProjectModel project)
        {
            DynamicParameters param = new DynamicParameters();

            param.Add("@ProjectId", project.ProjectId);
            param.Add("@ProjectName", project.ProjectName);
            param.Add("@Description", project.Description);

            Context.ExecuteReturn("ProjectEY", param);

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id = 0)
        {
            DynamicParameters param = new DynamicParameters();

            param.Add("@ProjectId", id);

            Context.ExecuteReturn("ProjectSil", param);

            return RedirectToAction("Index");
        }
    }
}