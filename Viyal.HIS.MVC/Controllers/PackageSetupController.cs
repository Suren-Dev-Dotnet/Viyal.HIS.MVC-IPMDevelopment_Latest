using BizLayer.Domain;
using BizLayer.Interface;
using BizLayer.Repo;
using BizLayer.Utilities;
using Emr_web.Common;
using Microsoft.AspNetCore.Mvc;

namespace Viyal.HIS.MVC.Controllers
{
    public class PackageSetupController : Controller
    {
        private readonly IDBConnection _IDBConnection;
        private readonly IErrorlog _errorlog;
        private readonly IOrderRepo _orderRepo;
        private readonly IEmrRepo _emrRepo;
        private readonly IPackageRepo _packageRepo;

        public PackageSetupController(IDBConnection dBConnection, IErrorlog errorlog, IOrderRepo orderRepo, IEmrRepo emrRepo, IPackageRepo packageRepo)
        {
            _IDBConnection = dBConnection;
            _errorlog = errorlog;
            _orderRepo = orderRepo;
            _emrRepo = emrRepo;
            _packageRepo = packageRepo;
        }
        public IActionResult PackageSetup()
        {
            return View();
        }
        [HttpGet]
        public JsonResult GetIPOrderTestByTestID(long TestId, string Gender, bool IsInsurance, string Insurance_Id,
           bool IsCompany, long CompanyID)
        {
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
            List<TestOrderBinding> lstResult = new List<TestOrderBinding>();
            List<TestOrderBinding> lstClincResult = new List<TestOrderBinding>();
            try
            {
                string Startdate = DateTime.Now.ToString("yyyy-MM-dd 00:00:00");
                string Enddate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                if (IsInsurance)
                {
                    long InsuranceID = Convert.ToInt64(Insurance_Id);
                    lstResult = _orderRepo.GetInsuranceTestTestID(TestId, HospitalId, Gender, InsuranceID, ClinicID);
                    if (lstResult.Count > 0)
                    {
                        lstResult[0].IsInsurance = true;
                        lstResult[0].InsuranceID = Convert.ToInt32(Insurance_Id);
                    }
                }
                else if (IsCompany)
                {
                    if (CompanyID > 0)
                    {
                        lstResult = _orderRepo.GetGroupOrderTestByTestID(TestId, HospitalId, Gender, CompanyID, ClinicID);
                        if (lstResult.Count > 0)
                        {
                            lstResult[0].IsCompany = true;
                            lstResult[0].CompanyID = CompanyID;
                        }
                    }
                }
                else
                {
                    lstResult = _orderRepo.GetOrderTestByTestID(TestId, HospitalId, Gender);
                    List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
                    ClinicID = logins[0].ClinicID;
                    lstClincResult = _orderRepo.GetClinicRateByTestId(TestId, HospitalId, ClinicID);
                    if (lstClincResult.Count > 0)
                    {
                        lstResult[0].TestRateCommon = lstClincResult[0].IPRate;
                        lstResult[0].IPRate = lstClincResult[0].IPRate;
                    }
                    else
                    {
                        lstResult[0].TestRateCommon = 0;
                        lstResult[0].IPRate = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new { Test = lstResult });
        }
        [HttpGet]
        public JsonResult AddDisease(string Diseases)
        {
            string Result = "SaveResult";
            try
            {
                TimezoneUtility timezoneUtility = new TimezoneUtility();
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                Diseases master = new Diseases
                {
                    DiseasesName = Diseases,
                    CreateDatetime = timezoneUtility.Gettimezone(Timezoneid),
                    ModifieDatetime = timezoneUtility.Gettimezone(Timezoneid),
                    CreatedUser = HttpContext.Session.GetString("Userseqid"),
                    ModifiedUser = HttpContext.Session.GetString("Userseqid"),
                    HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid")),
                    IsActive = true
                };
                int isSuccess = _emrRepo.CreateNewDiseases(master);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(Result);
        }
        [HttpGet]
        public JsonResult GetDiseasesAutocomplete(string? Search)
        {
            List<Diseases> lstPackage = new();
            try
            {
                int ClinicId = Convert.ToInt32(HttpContext.Session.GetString("Clinicid"));
                int HospitalId = Convert.ToInt32(HttpContext.Session.GetString("Hospitalid"));
                lstPackage = _packageRepo.GetDiseasesAutocomplete(Search, HospitalId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(lstPackage);
        }
        [HttpGet]
        public JsonResult SavePackageCode(string? PackageCode)
        {
            string Result = "";
            try
            {
                if (!string.IsNullOrEmpty(PackageCode))
                {
                    PackageCodeMaster packageCodeMaster = new()
                    {
                        PackageCode = PackageCode,
                        CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                        CreatedDatetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        ClinicId = Convert.ToInt32(HttpContext.Session.GetString("Clinicid")),
                        HospitalId = Convert.ToInt32(HttpContext.Session.GetString("Hospitalid")),
                        IsActive = true
                    };
                    int count = _packageRepo.CreateNewPackageCodeMaster(packageCodeMaster);
                    if (count > 0) { Result = "Save Success"; }
                    else
                        Result = "Already Exists";
                }
                else
                    Result = "Please Enter Package Code";
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(Result);
        }
        [HttpGet]
        public JsonResult SaveProcedureCode(string? ProcedureCode)
        {
            string Result = "";
            try
            {
                if (!string.IsNullOrEmpty(ProcedureCode))
                {
                    ProcedureCodeMaster procedureCode = new()
                    {
                        ProcedureCode = ProcedureCode,
                        CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                        CreatedDatetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        ClinicId = Convert.ToInt32(HttpContext.Session.GetString("Clinicid")),
                        HospitalId = Convert.ToInt32(HttpContext.Session.GetString("Hospitalid")),
                        IsActive = true
                    };
                    int count = _packageRepo.CreateNewProcedureCodeMaster(procedureCode);
                    if (count > 0) { Result = "Save Success"; }
                    else
                        Result = "Already Exists";
                }
                else
                    Result = "Please Enter Procedure Code";
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(Result);
        }
        [HttpGet]
        public JsonResult GetSavedPackageByPackegeId(int PackageNameSeqId)
        {
            List<IPPackaageMasterInfo> lstPackage = new List<IPPackaageMasterInfo>();
            List<PackageServiceDetails> lstDtl = new List<PackageServiceDetails>();
            try
            {
                int ClinicId = Convert.ToInt32(HttpContext.Session.GetString("Clinicid"));
                int HospitalId = Convert.ToInt32(HttpContext.Session.GetString("Hospitalid"));
                lstPackage = _packageRepo.GetSavedPackageByPackegeId(PackageNameSeqId, ClinicId, HospitalId);
                lstDtl = _packageRepo.GetPackageServiceDtlByPackageSeqID(PackageNameSeqId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new { Header = lstPackage, Details = lstDtl });
        }
        [HttpGet]
        public JsonResult GetBedCategoryAutocomplete(string Search)
        {
            List<BedCategoryMasterInfo> lstResult = new List<BedCategoryMasterInfo>();
            try
            {
                int ClinicId = Convert.ToInt32(HttpContext.Session.GetString("Clinicid"));
                int HospitalId = Convert.ToInt32(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _packageRepo.GetBedCategoryAutocomplete(Search, ClinicId, HospitalId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpPost]
        public JsonResult CreateNewPackageMaster([FromBody] IPPackaageMasterInfo iPPackaageMasterInfo)
        {
            string Result = "";
            try
            {
                BizLayer.Domain.IPPackageMaster iPPackageMaster;
                iPPackageMaster = new IPPackageMaster
                {
                    SeqId = iPPackaageMasterInfo.SeqId,
                    PackageCodeSeqId = iPPackaageMasterInfo.PackageCodeSeqId,
                    ProcedureSeqId = iPPackaageMasterInfo.ProcedureSeqId,
                    ProcedureCodeSeqId = iPPackaageMasterInfo.ProcedureCodeSeqId,
                    Price = iPPackaageMasterInfo.Price,
                    SepicaltyId = iPPackaageMasterInfo.SepicaltyId,
                    GroupTypeId = iPPackaageMasterInfo.GroupTypeId,
                    GroupNameSeqId = iPPackaageMasterInfo.GroupNameSeqId,
                    ReasonAdmissionID = iPPackaageMasterInfo.ReasonAdmissionID,
                    StayDays = iPPackaageMasterInfo.StayDays,
                    StatusID = iPPackaageMasterInfo.StatusID,
                    Discount = iPPackaageMasterInfo.Discount,
                    ModifiedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                    ModifiedDatetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    ClinicID = Convert.ToInt32(HttpContext.Session.GetString("Clinicid")),
                    HospitalID = Convert.ToInt32(HttpContext.Session.GetString("Hospitalid")),
                    IsActive = true,
                    OutsidePackage = iPPackaageMasterInfo.OutsidePackage,
                    DrugPackageInclude = iPPackaageMasterInfo.DrugPackageInclude,
                    DrugPackageValue = iPPackaageMasterInfo.DrugPackageValue,
                    CategoryCode = iPPackaageMasterInfo.CategoryCode
                };
                int isSuccess = _packageRepo.UpdateNewPackageMaster(iPPackageMaster);
                if (isSuccess > 0)
                {
                    int DeleteDtl = _packageRepo.DeletePackageSeriveDtl(iPPackageMaster.SeqId);
                    if (iPPackaageMasterInfo.packageServiceDetails!.Length > 0)
                    {
                        for (int i = 0; i < iPPackaageMasterInfo.packageServiceDetails.Length; i++)
                        {
                            iPPackaageMasterInfo.packageServiceDetails[i].PackageSeqId = iPPackaageMasterInfo.SeqId;
                            iPPackaageMasterInfo.packageServiceDetails[i].DiscountRate =
                                iPPackaageMasterInfo.packageServiceDetails[i].PackageRate / iPPackaageMasterInfo.packageServiceDetails[i].Qty;
                            int count = _packageRepo.CreateNewPackageServiceDtl(iPPackaageMasterInfo.packageServiceDetails[i]);
                        }
                    }
                    if (isSuccess > 0) { Result = "Save Success"; }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(Result);
        }
        [HttpGet]
        public JsonResult GetOutsidePack()
        {
            List<OutSidePackage> lstResult = new List<OutSidePackage>();
            try
            {

                lstResult = _packageRepo.GetOutsidePack();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpGet]
        public JsonResult GetPatientCategoryDrp()
        {

            long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<PatientCategoryInfo> lstResult = new List<PatientCategoryInfo>();
            try
            {
                lstResult = _packageRepo.GetAllPatientCategory(HospitalID, ClinicID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
    }
}
