using Microsoft.AspNetCore.Mvc;

namespace Emr_web.Areas.Pharmacy.Controllers
{
    [Area("Pharmacy")]
    public class ProfitMarginController : Controller
    {
        public IActionResult ProfitMarginReport()
        {
            return View();
        }
        public IActionResult ProfitMarginPrint()
        {
            return View();

        }
   
    }
}
