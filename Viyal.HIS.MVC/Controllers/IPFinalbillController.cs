using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Emr_web.Controllers
{
    public class IPFinalbillController : Controller
    {
        public IActionResult IPFinalbill()
        {
            return View();
        }
        public IActionResult IPFinalbillView()
        {
            return View();
        }
        public IActionResult FinalBillReprint()
        {
            return View();
        }
        public IActionResult Print()
        {
            ViewData["Message"] = "Your contact page.";

            return View();
        }
        public IActionResult FinalBillCancel()
        {
            return View();
        }
    }
}
