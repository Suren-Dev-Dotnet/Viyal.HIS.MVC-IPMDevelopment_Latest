using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Emr_web.Controllers
{
    public class InsuranceController : Controller
    {
        public IActionResult InsuranceInvoice()
        {
            return View();
        }
        public IActionResult BillSettlement()
        {
            return View();
        }
    }
}
