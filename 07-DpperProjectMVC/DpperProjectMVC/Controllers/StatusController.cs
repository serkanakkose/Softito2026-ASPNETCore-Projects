using Dapper;
using Microsoft.AspNetCore.Mvc;
using DpperProjectMVC.Models;

namespace DpperProjectMVC.Controllers
{
    public class StatusController : Controller
    {
        public IActionResult Index()
        {
            return View(Context.Listeleme<StatusModel>("StatusViewAll"));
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
                param.Add("@StatusId", id);

                var data = Context.Listeleme<StatusModel>("StatusViewById", param)
                                  .FirstOrDefault();

                return View(data);
            }
        }

        [HttpPost]
        public IActionResult EY(StatusModel status)
        {
            DynamicParameters param = new DynamicParameters();

            param.Add("@StatusId", status.StatusId);
            param.Add("@StatusName", status.StatusName);

            Context.ExecuteReturn("StatusEY", param);

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id = 0)
        {
            DynamicParameters param = new DynamicParameters();

            param.Add("@StatusId", id);

            Context.ExecuteReturn("StatusSil", param);

            return RedirectToAction("Index");
        }
    }
}