using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BizLayer.Utilities;
using BizLayer.Interface;
using BizLayer.Domain;
using BizLayer.Repo;
using Emr_web.Common;
using System.Text.RegularExpressions;
using Emr_web.Models;
using System.Data;
using System.Data.SqlClient;
using Syncfusion.EJ2.Base;
using System.Globalization;
using System.Text;

namespace Emr_web.Controllers.Api
{
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class IPAdvanceApiController : Controller
    {
        private IDBConnection _IDBConnection;
        
        private IPatientRepo _patientRepo;
        private IHISPatientRepo _HISPatientRepo;
        private IUserRoleRepo _userRoleRepo;
        private ILoginRepo _loginRepo;
        private IErrorlog _errorlog;
        private ILicenceRepo _licenceRepo;
        private IHospitalRepo _hospitalRepo;
        private ICountryRepo _countryRepo;
        private IStateRepo _stateRepo;
        private ICityRepo _cityRepo;
        private IInvestRepo _investRepo;
        private IDiagnosisRepo _diagnosisRepo;
        private IPatientDashboardRepo _patientdashboardrepo;
        private IDepartmentRepo _departmentRepo;
        private IEmrRepo _emrRepo;
        private IVitlasRepo _vitalsRepo;
        private IPatientDocmentsRepo _patientDocmentsRepo;
        private IDoctorRepo _doctorRepo;
        private IAdvanceRepo _advanceRepo;
        private IBedMasterRepo _bedMasterRepo;
        public IPAdvanceApiController(IDBConnection iDBConnection,  IPatientRepo patientRepo, IHISPatientRepo HISPatientRepo,
            IUserRoleRepo userRoleRepo, ILoginRepo loginRepo, IErrorlog errorlog, ILicenceRepo licenceRepo, IHospitalRepo hospitalRepo,
            ICountryRepo countryRepo, IStateRepo stateRepo, ICityRepo cityRepo, IInvestRepo investRepo, IDiagnosisRepo diagnosisRepo,
            IPatientDashboardRepo patientdashboardrepo, IDepartmentRepo departmentRepo, IEmrRepo emrRepo, IVitlasRepo vitalsRepo,
            IPatientDocmentsRepo patientDocmentsRepo, IDoctorRepo doctorRepo,IAdvanceRepo advanceRepo,IBedMasterRepo bedMasterRepo)
        {
            _IDBConnection = iDBConnection;
            _patientRepo = patientRepo;
            _HISPatientRepo = HISPatientRepo;
            _userRoleRepo = userRoleRepo;
            _loginRepo = loginRepo;
            _errorlog = errorlog;
            _licenceRepo = licenceRepo;
            _hospitalRepo = hospitalRepo;
            _countryRepo = countryRepo;
            _stateRepo = stateRepo;
            _cityRepo = cityRepo;
            _investRepo = investRepo;
            _diagnosisRepo = diagnosisRepo;
            _patientdashboardrepo = patientdashboardrepo;
            _departmentRepo = departmentRepo;
            _emrRepo = emrRepo;
            _vitalsRepo = vitalsRepo;
            _patientDocmentsRepo = patientDocmentsRepo;
            _doctorRepo = doctorRepo;
            _advanceRepo = advanceRepo;
            _bedMasterRepo = bedMasterRepo;
        }
        [HttpPost("CreateNewOPIPAdvanceEntry")]
        public JsonResult CreateNewOPIPAdvanceEntry([FromBody] AdvanceInfo advanceInfo)
        {
            string Status = "";
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
            long ClinicID = logins[0].ClinicID;
            
            try
            {
                List<ClinicConfig> lstConfig = _patientRepo.GetClinicConfigByID("Advance", ClinicID, HospitalID);

                string NameSpace = _patientRepo.GetNameSpace("Advance");
                if(lstConfig == null || lstConfig.Count > 0)
                {
                    byte[] LastTimeStamp = lstConfig[0].LastTimeStamp;
                    lstConfig = _patientRepo.GetClinicConfigTimeStamp("Advance", ClinicID, HospitalID, LastTimeStamp);
                    if (lstConfig.Count > 0)
                    {
                        long MaxCount = lstConfig[0].MaxCount + 1;
                        advanceInfo.AdvanceVoucherNo = lstConfig[0].Prefix + NameSpace + MaxCount;
                    }
                    else
                    {
                        lstConfig = _patientRepo.GetClinicConfigByID("Advance", ClinicID, HospitalID);
                        long MaxCount = lstConfig[0].MaxCount + 1;
                        advanceInfo.AdvanceVoucherNo = lstConfig[0].Prefix + NameSpace + MaxCount;
                    }
                    advanceInfo.ClinicID= ClinicID;
                    advanceInfo.HospitalID = HospitalID;
                    advanceInfo.HIS_OPIP_CollectedDt= DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    advanceInfo.HIS_OPIP_CollectedUsercode= HttpContext.Session.GetString("Userseqid");
                    long Count = _advanceRepo.CreateNewOPIPAdvanceEntry(advanceInfo);
                    if (Count > 0)
                        Status = Convert.ToString(Count);
                }
                //else
                //    Status = "Logical Error";
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
                Status = "Logical Error";
            }
            return Json(new
            {
                status = Status,
                HospitalId=HospitalID,
                ClinicID =ClinicID
            });
            }
        [HttpGet("GetPrintAdavnceDetailsByAdvanceId")]
        public JsonResult  GetPrintAdavnceDetailsByAdvanceId(long AdvanceId)
        {
            List<AdvanceInfo> lstResult = new List<AdvanceInfo>();
            List<HospitalMaster> lstHospital = new List<HospitalMaster>();
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
            long ClinicID = logins[0].ClinicID;
            try
            {
                lstHospital = _hospitalRepo.GetClinicByClinicID(ClinicID);
                lstResult = _advanceRepo.GetPrintAdavnceDetailsByAdvanceId(AdvanceId, HospitalID);
                decimal CollectedAmount = lstResult[0].HIS_OPIP_RecvdAmt;
                long collected =  Convert.ToInt64(CollectedAmount);
                string RecivedAmountinWords = NumberToWords.Amounttowords(collected);
                lstResult[0].RecivedAmountinWords = RecivedAmountinWords;
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(new { patientdetails = lstResult , Hospital = lstHospital  });
        }

        [HttpGet("GetTotalAdvanceCollected")]
        public JsonResult GetTotalAdvanceCollected(string PatientID,int AdmitID)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            long Result = 0;
            try
            {

                Result = _advanceRepo.GetTotalAdvanceCollected(PatientID, AdmitID,HospitalID);
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(Result);
        }

        [HttpGet("GetBedDetailsByHospitalId")]
        public JsonResult GetBedDetailsByHospitalId()
        {
            List<BedMasterInfo> lstBedDetails = new List<BedMasterInfo>();
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            try
            {
                lstBedDetails = _bedMasterRepo.GetBedDetailsByHospitalId(HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(lstBedDetails);
        }
    }
}
