using Microsoft.AspNetCore.Mvc;

namespace Emr_web.Controllers
{
    public class SampleController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
