using Microsoft.AspNetCore.Mvc;

namespace AreaTask.Areas.Student.Controllers
{
    [Area("Student")]
    public class LeavesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
