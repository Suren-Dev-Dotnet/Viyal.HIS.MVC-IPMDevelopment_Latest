using Microsoft.AspNetCore.Mvc;

namespace Viyal.HIS.MVC.Controllers
{
    public class PrintController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult DefaultPrintLayout()
        {
            return View();
        }

        public IActionResult OrderPrint()
        {
            return View();
        }
    }
}
