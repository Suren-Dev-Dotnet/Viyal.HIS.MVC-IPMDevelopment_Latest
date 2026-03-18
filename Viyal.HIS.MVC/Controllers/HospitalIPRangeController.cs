using Microsoft.AspNetCore.Mvc;
using Viyal.HIS.DataAccess.DataServices.DataSource;
using Viyal.HIS.DataAccess.Entities;
using Viyal.HIS.MVC.Common;

namespace Viyal.HIS.MVC.Controllers
{
    public class HospitalIPRangeController : Controller
    {
        private readonly IHospitalIprangeDataService _hospitalIprangeDataService;

        public HospitalIPRangeController(IHospitalIprangeDataService hospitalIprangeDataService)
        {
            _hospitalIprangeDataService = hospitalIprangeDataService;
        }

        public IActionResult IPRange()
        {
            return View();
        }
        //[HttpPost]
        //public  IActionResult OnPostAsync([Bind] HospitalIPRange hospitalIPRange)
        //{
        //    HospitalIprange hospitalIprange = new HospitalIprange()
        //    {
        //        HospitalId = (int)hospitalIPRange.HospitalId,
        //        RuleName = "New",
        //        StartIp = IPAddressUtils.ConvertIPToBytes(hospitalIPRange.StartIP!).Reverse().ToArray(),
        //        EndIp = IPAddressUtils.ConvertIPToBytes(hospitalIPRange.EndIP!).Reverse().ToArray(),
        //    };
        //   _hospitalIprangeDataService.CreateAsync(hospitalIprange);
        //    return View();
        //}
        [HttpGet]
        public async Task<ActionResult<JsonResult>> SaveIPRange(int HospitalID, string StartIP, string EndIP)
        {
            string Result = "";
            try
            {
                var obj = await _hospitalIprangeDataService.GetAsync(HospitalID);
                if (obj == null)
                {
                    HospitalIprange hospitalIprange = new()
                    {
                        HospitalId = (int)HospitalID,
                        RuleName = "New",
                        StartIp = IPAddressUtils.ConvertIPToBytes(StartIP!).Reverse().ToArray(),
                        EndIp = IPAddressUtils.ConvertIPToBytes(EndIP!).Reverse().ToArray(),
                    };
                    await _hospitalIprangeDataService.CreateAsync(hospitalIprange);
                    Result = "Save success";
                }
                else
                {
                    HospitalIprange hospitalIprange = new()
                    {
                        Id = obj.Id,
                        HospitalId = (int)HospitalID,
                        RuleName = "Update",
                        StartIp = IPAddressUtils.ConvertIPToBytes(StartIP!).Reverse().ToArray(),
                        EndIp = IPAddressUtils.ConvertIPToBytes(EndIP!).Reverse().ToArray(),
                    };
                    await _hospitalIprangeDataService.UpdateAsync(hospitalIprange);
                }
                Result = "Save success";
            }
            catch (Exception ex)
            {
                Result = ex.Message;
            }
            return Json(Result);
        }
    }
}
