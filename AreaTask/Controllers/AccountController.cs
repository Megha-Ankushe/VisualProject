using AreaTask.Models;
using Microsoft.AspNetCore.Mvc;

namespace AreaTask.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginModel l)
        {
            if (l.userName == "Megha" && l.Password == "1234")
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
                            path = "/Student/Dashboard/Index";
                            break;
                        }
                    default:
                        {
                            ViewBag.msg = "Please enter correct rol name";
                            return View();
                        }
                }
                return Redirect(path);
            }
            else
            {
                ViewBag.msg = "Invalid user name or password";
            }
            return View();
        }
    }
}

    
