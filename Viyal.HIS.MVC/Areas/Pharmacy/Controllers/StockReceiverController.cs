using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Emr_web.Areas.Pharmacy.Controllers
{
    public class StockReceiverController : Controller
    {
        public IActionResult StockReceiver()
        {
            return View();
        }
    }
}
