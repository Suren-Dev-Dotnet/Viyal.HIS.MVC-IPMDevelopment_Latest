using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Emr_web.Models;
using BizLayer.Utilities;
using BizLayer.Interface;
using BizLayer.Domain;
using Microsoft.AspNetCore.Http;
using Syncfusion.EJ2.Navigations;
using Emr_web.Common;
using Microsoft.AspNetCore.Authorization;
using System.Data;
using Microsoft.Extensions.Configuration;
using System.Text;
using System.Globalization;
using Syncfusion.DocIO.DLS;
using System.Security.Cryptography.X509Certificates;
using Syncfusion.XlsIO;
using BizLayer.Domain.EVitalRx.Response;
using Microsoft.AspNetCore.DataProtection.KeyManagement.Internal;
using BizLayer.Repo;

namespace Viyal.HIS.MVC.Controllers
{

    public class IPPackageMasterController : Controller
    {
        private readonly IDBConnection _IDBConnection;
        private readonly IErrorlog _errorlog;
        private readonly IPackageRepo _packageRepo;
        private readonly ILoginRepo _loginRepo;
        private readonly IHospitalRepo _hospitalRepo;
        public IPPackageMasterController(IDBConnection dBConnection, IErrorlog errorlog, IPackageRepo packageRepo, ILoginRepo loginRepo, IHospitalRepo hospitalRepo)
        {
            _IDBConnection = dBConnection;
            _errorlog = errorlog;
            _packageRepo = packageRepo;
            _loginRepo = loginRepo;
            _hospitalRepo = hospitalRepo;
        }
        public IActionResult IPPackageMaster()
        {
            return View();
        }
        //Save Package Name Master
        [HttpGet]
        public JsonResult SavePackageName(string? PackageName)
        {
            string Result = "";
            try
            {
                if (!string.IsNullOrEmpty(PackageName))
                {
                    IPPackageNameMaster iPPackageNameMaster = new()
                    {
                        PackageName = PackageName,
                        CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                        CreatedDatetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        ClinicId = Convert.ToInt32(HttpContext.Session.GetString("Clinicid")),
                        HospitalId = Convert.ToInt32(HttpContext.Session.GetString("Hospitalid")),
                        IsActive = true
                    };
                    int count = _packageRepo.CreateNewPackageNameMaster(iPPackageNameMaster);
                    if (count > 0) { Result = "Save Success"; }
                    else
                        Result = "Already Exists";
                }
                else
                    Result = "Please Enter PackageName";
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(Result);
        }
        [HttpGet]
        public JsonResult SaveProcedureName(string? ProcedureName)
        {
            string Result = "";
            try
            {
                if (!string.IsNullOrEmpty(ProcedureName))
                {
                    ProcedureNameMaster procedureNameMaster = new()
                    {
                        ProcedureName = ProcedureName,
                        CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                        CreatedDatetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        ClinicId = Convert.ToInt32(HttpContext.Session.GetString("Clinicid")),
                        HospitalId = Convert.ToInt32(HttpContext.Session.GetString("Hospitalid")),
                        IsActive = true
                    };
                    int count = _packageRepo.CreateNewProcedureNameMaster(procedureNameMaster);
                    if (count > 0) { Result = "Save Success"; }
                    else
                        Result = "Already Exists";
                }
                else
                    Result = "Please Enter Procedure Name";
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(Result);
        }
        [HttpGet]
        public JsonResult SaveSpecilityName(string SpeciltyName)
        {
            string Result = "";
            try
            {
                if (!string.IsNullOrEmpty(SpeciltyName))
                {
                    SpecialityMaster specialityMaster = new()
                    {
                        Speciality_Name = SpeciltyName,
                        CreatedUser = HttpContext.Session.GetString("Userseqid").ToString(),
                        CreatedDatetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        Isactive = true
                    };
                    int count = _loginRepo.InsertNewSpeciality(specialityMaster);
                    if (count > 0) { Result = "Save Success"; }
                    else
                        Result = "Already Exists";
                }
                else
                    Result = "Please Enter Specilty";
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(Result);
        }
        [HttpGet]
        public JsonResult GetSpecilityAutocomplete(string? Search)
        {
            List<SpecialityMaster> lstSpecility = new List<SpecialityMaster>();
            try
            {
                if (Search == null)
                    Search = "";
                lstSpecility = _packageRepo.GetSpecilityAutocomplete(Search);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(lstSpecility);
        }
        [HttpGet]
        public JsonResult GetProcedureAutocomplete(string? Search)
        {
            List<ProcedureNameMaster> lstProcedure = new List<ProcedureNameMaster>();
            try
            {
                int ClinicId = Convert.ToInt32(HttpContext.Session.GetString("Clinicid"));
                int HospitalId = Convert.ToInt32(HttpContext.Session.GetString("Hospitalid"));
                lstProcedure = _packageRepo.GetProcedureAutocomplete(Search, ClinicId, HospitalId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(lstProcedure);
        }
        [HttpGet]
        public JsonResult GetPackageAutocomplete(string? Search)
        {
            List<IPPackageNameMaster> lstPackage = new List<IPPackageNameMaster>();
            try
            {
                int ClinicId = Convert.ToInt32(HttpContext.Session.GetString("Clinicid"));
                int HospitalId = Convert.ToInt32(HttpContext.Session.GetString("Hospitalid"));
                lstPackage = _packageRepo.GetPackageAutocomplete(Search, ClinicId, HospitalId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(lstPackage);
        }
        [HttpGet]
        public JsonResult GetPackageCodeAutocomplete(string? Search)
        {
            List<PackageCodeMaster> lstPackage = new List<PackageCodeMaster>();
            try
            {
                int ClinicId = Convert.ToInt32(HttpContext.Session.GetString("Clinicid"));
                int HospitalId = Convert.ToInt32(HttpContext.Session.GetString("Hospitalid"));
                lstPackage = _packageRepo.GetPackageCodeAutocomplete(Search, ClinicId, HospitalId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(lstPackage);
        }
        [HttpGet]
        public JsonResult GetProcedureCodeAutocomplete(string? Search)
        {
            List<ProcedureCodeMaster> lstPackage = new List<ProcedureCodeMaster>();
            try
            {
                int ClinicId = Convert.ToInt32(HttpContext.Session.GetString("Clinicid"));
                int HospitalId = Convert.ToInt32(HttpContext.Session.GetString("Hospitalid"));
                lstPackage = _packageRepo.GetProcedureCodeAutocomplete(Search, ClinicId, HospitalId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstPackage);
        }

        [HttpPost]
        public JsonResult CreateNewPackageMaster([FromBody] IPPackaageMasterInfo iPPackaageMasterInfo)
        {
            string Result = "";
            try
            {
                BizLayer.Domain.IPPackageMaster iPPackageMaster = new()
                {
                    PackageNameseqId = iPPackaageMasterInfo.PackageNameseqId,
                    PackageCodeSeqId = iPPackaageMasterInfo.PackageCodeSeqId,
                    ProcedureSeqId = iPPackaageMasterInfo.ProcedureSeqId,
                    ProcedureCodeSeqId = iPPackaageMasterInfo.ProcedureCodeSeqId,
                    Price = iPPackaageMasterInfo.Price,
                    SepicaltyId = iPPackaageMasterInfo.SepicaltyId,
                    GroupTypeId = iPPackaageMasterInfo.GroupTypeId,
                    GroupNameSeqId = iPPackaageMasterInfo.GroupNameSeqId,
                    ReasonAdmissionID = 0,
                    StayDays = 0,
                    StatusID = 2,
                    Discount = 0,
                    CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                    CreatedDatetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    ClinicID = Convert.ToInt32(HttpContext.Session.GetString("Clinicid")),
                    HospitalID = Convert.ToInt32(HttpContext.Session.GetString("Hospitalid")),
                    IsActive = true,
                    CategoryID = iPPackaageMasterInfo.CategoryID
                };
                string PackageCode = _packageRepo.GetNewPackageCodeBySeqId(iPPackaageMasterInfo.PackageNameseqId, iPPackageMaster.ClinicID, iPPackageMaster.HospitalID);
                string ProcedureCode = _packageRepo.GetNewProcedureCodeBySeqId(iPPackaageMasterInfo.ProcedureSeqId, iPPackageMaster.ClinicID, iPPackageMaster.HospitalID);
                iPPackageMaster.PackageCode = iPPackaageMasterInfo.SepicaltyCode + PackageCode;
                iPPackageMaster.ProcedureCode = iPPackaageMasterInfo.SepicaltyCode + PackageCode + ProcedureCode;
                if (iPPackaageMasterInfo.GroupNameSeqId > 0)
                    iPPackageMaster.CategoryCode = iPPackaageMasterInfo.GroupCode + iPPackageMaster.ProcedureCode + iPPackaageMasterInfo.CategoryText;
                else
                    iPPackageMaster.CategoryCode = "SF" + iPPackageMaster.ProcedureCode + iPPackaageMasterInfo.CategoryText;
                bool isSuccess = _packageRepo.CreateNewPackageMaster(iPPackageMaster);
                if (isSuccess) { Result = "Save Success"; }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(Result);
        }
        [HttpGet]
        public JsonResult GetSavedPackage()
        {

            List<IPPackaageMasterInfo> lstPackage = new List<IPPackaageMasterInfo>();
            try
            {
                int ClinicId = Convert.ToInt32(HttpContext.Session.GetString("Clinicid"));
                int HospitalId = Convert.ToInt32(HttpContext.Session.GetString("Hospitalid"));
                lstPackage = _packageRepo.GetSavedPackage(ClinicId, HospitalId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstPackage);
        }
        [HttpPost]
        public JsonResult UpdateNewPackageMaster([FromBody] IPPackaageMasterInfo iPPackaageMasterInfo)
        {
            string Result = "";
            try
            {
                BizLayer.Domain.IPPackageMaster iPPackageMaster = new BizLayer.Domain.IPPackageMaster
                {
                    SeqId = iPPackaageMasterInfo.SeqId,
                    PackageCodeSeqId = iPPackaageMasterInfo.PackageCodeSeqId,
                    ProcedureSeqId = iPPackaageMasterInfo.ProcedureSeqId,
                    ProcedureCodeSeqId = iPPackaageMasterInfo.ProcedureCodeSeqId,
                    Price = iPPackaageMasterInfo.Price,
                    SepicaltyId = iPPackaageMasterInfo.SepicaltyId,
                    GroupTypeId = iPPackaageMasterInfo.GroupTypeId,
                    GroupNameSeqId = iPPackaageMasterInfo.GroupNameSeqId,
                    ModifiedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                    ModifiedDatetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    ClinicID = Convert.ToInt32(HttpContext.Session.GetString("Clinicid")),
                    HospitalID = Convert.ToInt32(HttpContext.Session.GetString("Hospitalid")),
                    IsActive = true
                };
                int isSuccess = _packageRepo.UpdateNewPackageMasterOnly(iPPackageMaster);
                if (isSuccess > 0) { Result = "Save Success"; }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(Result);
        }
        [HttpGet]
        public JsonResult GetClinicDetails()
        {
            List<HospitalMaster> lstHospital = new List<HospitalMaster>();
            try
            {
                int ClinicId = Convert.ToInt32(HttpContext.Session.GetString("Clinicid"));
                int HospitalId = Convert.ToInt32(HttpContext.Session.GetString("Hospitalid"));
                lstHospital = _hospitalRepo.GetClinicByClinicID(ClinicId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstHospital);
        }

    }
}
