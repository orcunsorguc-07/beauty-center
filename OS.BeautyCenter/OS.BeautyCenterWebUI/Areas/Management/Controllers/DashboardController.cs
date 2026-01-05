using Microsoft.AspNetCore.Mvc;

namespace OS.BeautyCenterWebUI.Areas.Management.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
