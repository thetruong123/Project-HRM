using Microsoft.AspNetCore.Mvc;

namespace SEP490_G161_Fall2025_HRMS_FE.Controllers
{
    public class AdminDashboardController : Controller
    {

        public IActionResult Index()
        {
            return View();
        }
    }
}
