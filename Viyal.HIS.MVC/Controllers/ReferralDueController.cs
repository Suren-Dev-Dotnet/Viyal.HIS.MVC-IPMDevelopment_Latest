using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Emr_web.Controllers
{
    public class ReferralDueController : Controller
    {
        public IActionResult ReferralDue()
        {
            return View();
        }
        public IActionResult ReferralSavedInvoice()
        {
            return View();
        }
        public IActionResult ClaimBillSettlement()
        {
            return View();
        }

    }
}
