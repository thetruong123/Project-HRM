using Microsoft.AspNetCore.Mvc;

namespace SEP490_G161_Fall2025_HRMS_FE.Controllers
{
    public class OvertimesController : Controller
    {
        public IActionResult OvertimesRequest()
        {
            return View();
        }
    }
}
