using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace Emr_web.Controllers
{
    public class TestMappingController : Controller
    {
        public IActionResult TestMapping()
        {
            return View();
        }
    }
}