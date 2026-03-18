using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Emr_web.Controllers
{
    public class Bedmanagement : Controller
    {
        public IActionResult IPBedmanagement()
        {
            return View();
        }
        public IActionResult IPBedPatientView()
        {
            return View();
        }
    }
}
