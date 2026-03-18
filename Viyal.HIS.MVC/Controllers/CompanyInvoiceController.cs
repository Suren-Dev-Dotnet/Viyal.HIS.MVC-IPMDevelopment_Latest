using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Emr_web.Controllers
{
    public class CompanyInvoiceController : Controller
    {
        public IActionResult CompanyInvoice()
        {
            return View();
        }
        public IActionResult CompanyDue()
        {
            return View();
        }
        public IActionResult CompanySavedInvoice()
        {
            return View();
        }
        public IActionResult ClaimBillSettlement()
        {
            return View();
        }

        public IActionResult CompanyReverseClaim()
        {
            return View();
        }
    }
}
