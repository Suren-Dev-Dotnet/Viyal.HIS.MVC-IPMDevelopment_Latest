using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Emr_web.Controllers
{
    public class PatientConvertController : Controller
    {
        public IActionResult ConvertPatientView()
        {
            return View();
        }
        public IActionResult ConvertToCompany()
        {
            return View();
        }
        public IActionResult ConvertToInsurance()
        {
            return View();
        }
    }
}
