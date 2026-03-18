using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Emr_web.Common;
using Microsoft.AspNetCore.Mvc;
using Syncfusion.EJ2.Navigations;

namespace Emr_web.Areas.Pharmacy.Controllers
{
    [Area("Pharmacy")]
    public class ScheduleTypeReportController : Controller
    {
        public IActionResult ScheduleTypeReport()
        {
            return View();
        }
        public IActionResult SchedulePrint()
        {
            return View();

        }
    }
    
}
