using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BizLayer.Utilities;
using BizLayer.Interface;
using BizLayer.Domain;
using System.IO;
using System.Globalization;
using Emr_web.Common;

namespace Emr_web.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashBoardApiController : Controller
    {
        private IDBConnection _IDBConnection;
        private IErrorlog _errorlog;
        private IPatientRepo _patientRepo;
        private IHospitalRepo _hospitalRepo;
        private IDashBoardRepo _dashBoardRepo;

        public DashBoardApiController(IDBConnection iDBConnection, IOrderRepo orderRepo, IErrorlog errorlog, IDashBoardRepo dashBoardRepo)
        {
            _IDBConnection = iDBConnection;
            _errorlog = errorlog;
            _dashBoardRepo = dashBoardRepo;
        }
        [HttpGet("GetTotalRevenueByHospitalId")]
        public JsonResult GetTotalRevenueByHospitalId()
        {
            List<DashBoardInfo> OPlstResult = new List<DashBoardInfo>();
            List<DashBoardInfo> IPlstResult = new List<DashBoardInfo>();
            List<DashBoardInfo> OPIPPCountlstResult = new List<DashBoardInfo>();
            List<DashBoardInfo> IPBedCountResult = new List<DashBoardInfo>();
            List<DashBoardInfo> TotalRecivable = new List<DashBoardInfo>();
            List<DashBoardInfo> OPRecivable = new List<DashBoardInfo>();
            List<DashBoardInfo> IPRecivable = new List<DashBoardInfo>();
            List<DashBoardInfo> CompanyRecivable = new List<DashBoardInfo>();
            List<DashBoardInfo> PharmcyRevenue = new List<DashBoardInfo>();
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));

                int UserID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));// add userseqid ticket no 225
                List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");// add userseqid ticket no 225
                long ClinicID = logins[0].ClinicID;// add userseqid ticket no 225



                OPlstResult = _dashBoardRepo.GetTotalRevenueByHospitalId(HospitalID, ClinicID);
                IPlstResult = _dashBoardRepo.GetTotalIPRevenueByHospitalId(HospitalID, ClinicID);
                //OPTlstResult = _dashBoardRepo.GetTotalOPRevenueDetailsByHospitalId(HospitalID);
                OPIPPCountlstResult = _dashBoardRepo.GetOPIPPatientCountByHospitalId(HospitalID, ClinicID);
                IPBedCountResult = _dashBoardRepo.GetIPBedCountBYHospitalID(HospitalID, ClinicID);
                TotalRecivable = _dashBoardRepo.GetTotalRecivableAmountByHospitalId(HospitalID, ClinicID);
                OPRecivable = _dashBoardRepo.GetOPRecivableAmountDetailsByHospitalId(HospitalID, ClinicID);
                IPRecivable = _dashBoardRepo.GetIPRecivableAmountDetailsByHospitalId(HospitalID, ClinicID);
                CompanyRecivable = _dashBoardRepo.GetCompanyRecivableAmountDetailsByHospitalId(HospitalID, ClinicID);
                PharmcyRevenue = _dashBoardRepo.GetPharmacyRevenueByHospitalId(HospitalID);

            }
            catch(Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(new { OPRevenue = OPlstResult , IPRevenue=IPlstResult , PatientCount = OPIPPCountlstResult,
                IPBedCountResult = IPBedCountResult,
                TotalRecivable = TotalRecivable,
                OPRecivable = OPRecivable,
                IPRecivable = IPRecivable,
                CompanyRecivable = CompanyRecivable,
                PharmcyRevenue = PharmcyRevenue
            });

        }
        [HttpGet("GetTotalOPRevenueDetailsByHospitalId")]
        public JsonResult GetTotalOPRevenueDetailsByHospitalId()
        {
            List<DashBoardInfo> OPTotallstResult = new List<DashBoardInfo>();
            List<DashBoardInfo> IPTotallstResult = new List<DashBoardInfo>();
            List<DashBoardInfo> IPTotalOrderlstResult = new List<DashBoardInfo>();
            List<DashBoardInfo> IPBedCountResult = new List<DashBoardInfo>();
            List<DashBoardInfo> TotalRecivable = new List<DashBoardInfo>();
            List<DashBoardInfo> IPTotalOrderBedValuelstResult = new List<DashBoardInfo>();
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));

                int UserID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));// add userseqid ticket no 225
                List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");// add userseqid ticket no 225
               long ClinicID = logins[0].ClinicID;// add userseqid ticket no 225


                OPTotallstResult = _dashBoardRepo.GetTotalOPRevenueDetailsByHospitalId(HospitalID, ClinicID);
                IPTotallstResult = _dashBoardRepo.GetTotalIPRevenueDetailsByHospitalId(HospitalID, ClinicID);
                IPTotalOrderlstResult = _dashBoardRepo.GetIPTotalOrderByHospitalId( HospitalID, ClinicID);
                IPTotalOrderBedValuelstResult = _dashBoardRepo.GetIPTotalOrderBedValueByHospitalId( HospitalID, ClinicID);
               

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(new { OPRevenue = OPTotallstResult, IPRevenue = IPTotallstResult, TotalIPOrder = IPTotalOrderlstResult,
                TotalIPBedOrder = IPTotalOrderBedValuelstResult

            });

        }



        [HttpGet("GetPatientFlowDetailsByHospitalId")]
        public JsonResult GetPatientFlowDetailsByHospitalId()
        {
            List<DashBoardInfo> OPTodayVisitlstResult = new List<DashBoardInfo>();
            List<DashBoardInfo> OPYearVisitlstResult = new List<DashBoardInfo>();
            List<DashBoardInfo> OPPreviousDayOrderlstResult = new List<DashBoardInfo>();
            List<DashBoardInfo> IPAdmissionCountlstResult = new List<DashBoardInfo>();
            List<DashBoardInfo> IPDischargeCountlstResult = new List<DashBoardInfo>();
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));


                int UserID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));// add userseqid ticket no 225
                List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");// add userseqid ticket no 225
               long ClinicID = logins[0].ClinicID;// add userseqid ticket no 225

                OPTodayVisitlstResult = _dashBoardRepo.GetOPPatientsTodayVisitTypeByHospitalId(HospitalID, ClinicID);//add new parameter for multiclinic
                OPYearVisitlstResult = _dashBoardRepo.GetOPPatientsYearVisitTypeByHospitalId(HospitalID, ClinicID);//add new parameter for multiclinic
                OPPreviousDayOrderlstResult = _dashBoardRepo.GetOPPatientsPDayVisitTypeByHospitalId(HospitalID, ClinicID);//add new parameter for multiclinic
                IPAdmissionCountlstResult = _dashBoardRepo.GetIPAdmissionCountBYHospitalId(HospitalID, ClinicID);//add new parameter for multiclinic
                IPDischargeCountlstResult = _dashBoardRepo.GetIPDischargeCountBYHospitalId(HospitalID, ClinicID);//add new parameter for multiclinic

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(new { OPTodayVisit = OPTodayVisitlstResult, OPYearVisit = OPYearVisitlstResult, OPPreviousDayVisit = OPPreviousDayOrderlstResult,
             IPAdmission =  IPAdmissionCountlstResult,
             IPDischarge = IPDischargeCountlstResult
            });

        }


        [HttpGet("GetBedStatusDetailsByHospitalId")]
        public JsonResult GetBedStatusDetailsByHospitalId()
        {
            List<DashBoardInfo> IPTotalBedlstResult = new List<DashBoardInfo>();
            List<DashBoardInfo> IPBedCountResult = new List<DashBoardInfo>();
         
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                int UserID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));// add userseqid ticket no 225
                List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");// add userseqid ticket no 225
                long ClinicID = logins[0].ClinicID;// add userseqid ticket no 225

                IPTotalBedlstResult = _dashBoardRepo.GetIPTotalBedCountBYHospitalID(HospitalID, ClinicID);
                IPBedCountResult = _dashBoardRepo.GetIPBedCountBYHospitalID(HospitalID, ClinicID);

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(new
            {
                TotalBedCount = IPTotalBedlstResult,
                IPBedCount = IPBedCountResult,
       
            });

        }




        [HttpGet("GetTotalRecivableAmountByHospitalId")]
        public JsonResult GetTotalRecivableAmountByHospitalId()
        {
            List<DashBoardInfo> TotalRecivable = new List<DashBoardInfo>();
            List<DashBoardInfo> OPRecivable = new List<DashBoardInfo>();
            List<DashBoardInfo> IPRecivable = new List<DashBoardInfo>();
            List<DashBoardInfo> CompanyRecivable = new List<DashBoardInfo>();

            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));

                int UserID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));// add userseqid ticket no 225
                List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");// add userseqid ticket no 225
                long ClinicID = logins[0].ClinicID;// add userseqid ticket no 225

                TotalRecivable = _dashBoardRepo.GetTotalRecivableAmountByHospitalId(HospitalID, ClinicID);
                 OPRecivable = _dashBoardRepo.GetOPRecivableAmountDetailsByHospitalId(HospitalID, ClinicID); //use this line unhide ticket no 245
                 IPRecivable = _dashBoardRepo.GetIPRecivableAmountDetailsByHospitalId(HospitalID, ClinicID);//use this line unhide ticket no 245
                CompanyRecivable = _dashBoardRepo.GetCompanyRecivableAmountDetailsByHospitalId(HospitalID, ClinicID); //use this line unhide ticket no 245

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(new
            {
                TotalRecivable = TotalRecivable,
                OPRecivable = OPRecivable,
                IPRecivable = IPRecivable,
                CompanyRecivable = CompanyRecivable,

            });

        }

        [HttpGet("GetRevenueSummaryDetailsByHospitalId")]
        public JsonResult GetRevenueSummaryDetailsByHospitalId()
        {
            List<DashBoardInfo> TotalRecivable = new List<DashBoardInfo>();
            List<DashBoardInfo> OPRecivable = new List<DashBoardInfo>();
            List<DashBoardInfo> IPRecivable = new List<DashBoardInfo>();
            List<DashBoardInfo> CompanyRecivable = new List<DashBoardInfo>();
            List<DashBoardInfo> OPTotallstResult = new List<DashBoardInfo>();
            List<DashBoardInfo> IPTotallstResult = new List<DashBoardInfo>();
            List<DashBoardInfo> IPTotalOrderlstResult = new List<DashBoardInfo>();
            List<DashBoardInfo> IPAdvanceAmount = new List<DashBoardInfo>();
            List<DashBoardInfo> IPTotalOrderBedValuelstResult = new List<DashBoardInfo>();

            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));

                int UserID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));// add userseqid ticket no 225
                List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");// add userseqid ticket no 225
                long ClinicID = logins[0].ClinicID;// add userseqid ticket no 225


                OPTotallstResult = _dashBoardRepo.GetTotalOPRevenueDetailsByHospitalId(HospitalID, ClinicID); //hide for  this but we unhide this
                IPTotallstResult = _dashBoardRepo.GetTotalIPRevenueDetailsByHospitalId(HospitalID, ClinicID); //hide for  this but we unhide this
                IPTotalOrderlstResult = _dashBoardRepo.GetIPYearTotalOrderList(HospitalID, ClinicID);  //hide for  this but we unhide this
                OPRecivable = _dashBoardRepo.GetOPRecivableAmountDetailsByHospitalId(HospitalID, ClinicID);  //hide for  this but we unhide this
                IPRecivable = _dashBoardRepo.GetIPRecivableAmountDetailsByHospitalId(HospitalID, ClinicID);  //hide for  this but we unhide this
                CompanyRecivable = _dashBoardRepo.GetCompanyRecivableAmountDetailsByHospitalId(HospitalID, ClinicID);  // company revenue hide for  this but we unhide this
                IPAdvanceAmount = _dashBoardRepo.GetIPYearTotalAdvanceByHospitalId(HospitalID, ClinicID);  //hide for  this but we unhide this
                IPTotalOrderBedValuelstResult = _dashBoardRepo.GetIPTotalOrderBedValueByHospitalId(HospitalID, ClinicID); //hide for  this but we unhide this
                //IPAdvanceAmount = _dashBoardRepo.GetOPPatientsWeekVisitTypeByHospitalId(HospitalID);

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(new
            {
                TotalRecivable = TotalRecivable,
                OPRecivable = OPRecivable,
                IPRecivable = IPRecivable,
                CompanyRecivable = CompanyRecivable,
                OPRevenue = OPTotallstResult,
                IPRevenue = IPTotallstResult,
                TotalIPOrder = IPTotalOrderlstResult,
                IPAdvanceAmount  = IPAdvanceAmount,
                TotalIPBedOrder =  IPTotalOrderBedValuelstResult



            });

        }
        [HttpGet("GetOPPatientFlowDetailsByHospitalId")]
        public JsonResult GetOPPatientFlowDetailsByHospitalId()
        {
            List<DashBoardInfo> OPPatientFlow = new List<DashBoardInfo>();
           
            

            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                OPPatientFlow = _dashBoardRepo.GetOPPatientsWeekVisitTypeByHospitalId(HospitalID);

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(new
            {
                OPPatientFlow = OPPatientFlow
               
            });

        }

        [HttpGet("GetIPBedStatusByHospitalId")]
        public JsonResult GetIPBedStatusByHospitalId()
        {
            List<DashBoardInfo> IPActiveBeds = new List<DashBoardInfo>();
            List<DashBoardInfo> IPOccupiedBed = new List<DashBoardInfo>();



            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                IPActiveBeds = _dashBoardRepo.GetTotalActiveBedsByHospitalId(HospitalID);
                IPOccupiedBed = _dashBoardRepo.GetTotalOccupiedBedsByHospitalID(HospitalID);
                //long TotalOccupiedBeds = IPActiveBeds[0].TotalActiveBed;
                //IPOccupiedBed[0].TotalOccupiedBeds;

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(new
            {
                IPActiveBeds = IPActiveBeds ,
                IPOccupiedBeds  =IPOccupiedBed 

            });

        }

        [HttpGet("GetPharmacyRevenueDetails")]
        public JsonResult GetPharmacyRevenueDetails()
        {
            List<DashBoardInfo> PharmcyPurchase = new List<DashBoardInfo>();
            List<DashBoardInfo> PharmcystockValue = new List<DashBoardInfo>();
            List<DashBoardInfo> PharmcyRevenue = new List<DashBoardInfo>();



            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                PharmcyPurchase = _dashBoardRepo.GetPurchaseValueByHospitalId(HospitalID);
                PharmcystockValue = _dashBoardRepo.GetStockValueByHospitalId(HospitalID);
                PharmcyRevenue = _dashBoardRepo.GetPharmacyRevenueByHospitalId(HospitalID);
                //long TotalOccupiedBeds = IPActiveBeds[0].TotalActiveBed;
                //IPOccupiedBed[0].TotalOccupiedBeds;

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(new
            {
                PharmcyPurchase = PharmcyPurchase,
                PharmcystockValue = PharmcystockValue,
                PharmcyRevenue = PharmcyRevenue

            });

        }


    }

}
