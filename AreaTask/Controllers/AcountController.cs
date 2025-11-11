using AreaTask.Models;
using Microsoft.AspNetCore.Mvc;

namespace AreaTask.Controllers
{
    public class AcountController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Login(LoginModel l)
        {
            if(l.userName=="Megha" && l.Password=="1234")
            {
                string path = "";
                switch (l.RoleName) 
                {
                    case "teacher":
                        {
                            path = "/Teacher/Dashboard/Index";
                            break;
                        }

                    case "Student":
                        {
                            path = "/Teacher/Dashboard/Index";
                            break;
                        }
                    default:
                        {
                           ViewBag.msg = "Please enter correct rol name";
                           return View();
                        }
                }
                return RedirectToAction(path);
            }
            else
            {
                ViewBag.msg = "Invalid user name or password";
            }
            return View();
        }
    }
}
