using Dapper;
using DpperProjectMVC.Models;
using DpperProjectMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace dpperproject.Controllers
{
    public class UserController : Controller
    {
        public IActionResult Index()
        {
            return View(Context.Listeleme<UserModel>("UserViewAll"));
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
                param.Add("@UserId", id);

                return View(Context.Listeleme<UserModel>("UserViewById", param).FirstOrDefault());
            }
        }

        [HttpPost]
        public IActionResult EY(UserModel user)
        {
            DynamicParameters param = new DynamicParameters();

            param.Add("@UserId", user.UserId);
            param.Add("@FullName", user.FullName);
            param.Add("@Email", user.Email);
            param.Add("@Phone", user.Phone);

            Context.ExecuteReturn("UserEY", param);

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id = 0)
        {
            DynamicParameters param = new DynamicParameters();

            param.Add("@UserId", id);

            Context.ExecuteReturn("UserSil", param);

            return RedirectToAction("Index");
        }
    }
}