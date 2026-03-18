using Microsoft.AspNetCore.Mvc;

namespace Emr_web.Areas.Pharmacy.Controllers
{
    [Area("Pharmacy")]
    public class PrescriptionReportController : Controller
    {
        public IActionResult PrescriptionReport()
        {
            return View();
        }
        public IActionResult ReportPrint()
        {
            return View();

        }
    }
}
