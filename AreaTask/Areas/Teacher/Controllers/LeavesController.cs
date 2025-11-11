using Microsoft.AspNetCore.Mvc;

namespace AreaTask.Areas.Teacher.Controllers
{
    [Area("Teacher")]
    public class LeavesController : Controller
    {
       
        public IActionResult Index()
        {
            return View();
        }
    }
}
