using Microsoft.AspNetCore.Mvc;

namespace AreaTask.Areas.Student.Controllers
{
    [Area("Student")]

    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
