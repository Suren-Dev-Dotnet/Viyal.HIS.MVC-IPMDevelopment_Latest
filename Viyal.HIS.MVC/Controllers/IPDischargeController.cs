using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace Emr_web.Controllers
{
    public class IPDischargeController : Controller
    {
        public IActionResult IPDischarge()
        {
            return View();
        }
        public IActionResult IPDischargeReprint()
        {
            return View();
        }
        public IActionResult IPDisReprintView()
        {
            return View();
        }
    }
}