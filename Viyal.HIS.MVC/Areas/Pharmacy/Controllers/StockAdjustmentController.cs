using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace Emr_web.Areas.Pharmacy.Controllers
{
    [Area("Pharmacy")]
    public class StockAdjustmentController : Controller
    {
        public IActionResult StockAdjustment()
        {
            return View();
        }
        public IActionResult StockAdjustmentHistory()
        {
            // Logic for StockAdjustmentHistory (maybe fetch data, etc.)
            return View();  // This will return Views/StockAdjustment/StockAdjustmentHistory.cshtml
        }
    }
}