using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BizLayer.Utilities;
using BizLayer.Interface;
using BizLayer.Domain;
using System.Text.RegularExpressions;
using System.Data;
using Emr_web.Common;
using Syncfusion.DocIO.ReaderWriter.DataStreamParser.Escher;
using System.Globalization;
using System.IO;

namespace Emr_web.Controllers.Api
{
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class TestMapApiController : Controller
    {
        private IDBConnection _IDBConnection;
        private IErrorlog _errorlog;
        private ILabsetupRepo _labsetupRepo;
        private IPatientRepo _patientRepo;
        private IHospitalRepo _hospitalRepo;
        private IBedMasterRepo _bedMasterRepo;
        public TestMapApiController(IDBConnection iDBConnection, IErrorlog errorlog, ILabsetupRepo labsetupRepo, IPatientRepo patientRepo, IHospitalRepo hospitalRepo, IBedMasterRepo bedMasterRepo)
        {
            _IDBConnection = iDBConnection;
            _labsetupRepo = labsetupRepo;
            _errorlog = errorlog;
            _patientRepo = patientRepo;
            _hospitalRepo = hospitalRepo;
            _bedMasterRepo = bedMasterRepo;
        }
        [HttpGet("GetServicesByHospitalID")]
        public JsonResult GetServicesByHospitalID()
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<TestView> lstResult = new List<TestView>();
            try
            {
                lstResult = _labsetupRepo.GetServicesByHospitalID(HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpGet("GetCorporateMasterByHospital")]
        public JsonResult GetCorporateMasterByHospital()
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<CorporateMasterDropdown> lstResult = new List<CorporateMasterDropdown>();
            try
            {
                lstResult = _labsetupRepo.GetCorporateMasterByHospital(HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpGet("GetCorporateMasterSearchByHospital")]
        public JsonResult GetCorporateMasterSearchByHospital(string Search)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<CorporateMasterDropdown> lstResult = new List<CorporateMasterDropdown>();
            try
            {
                if (Search == null)
                    Search = "";
                lstResult = _labsetupRepo.GetCorporateMasterSearchByHospital(Search, HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpPost("CreateNewCorporateTestMap")]
        public JsonResult CreateNewCorporateTestMap([FromBody] CorporateTestMapInfo corporateTestMapInfo)
        {
            string Status = "";
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                if (HospitalID > 0)
                {
                    long isCatExists = _labsetupRepo.IsCorporateTestExists(corporateTestMapInfo.TestId, corporateTestMapInfo.CorporateId);
                    if (isCatExists > 0)
                    {
                        corporateTestMapInfo.CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));
                        corporateTestMapInfo.ModifiedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));
                        corporateTestMapInfo.CreatedDatetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        corporateTestMapInfo.ModifiedDatetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        int Result = _labsetupRepo.CreateNewCorporateTestMap(corporateTestMapInfo);
                        if (Result > 0)
                            Status = "Save Success";
                        else
                            Status = "Error";
                    }
                    else
                    {
                        int Result = _labsetupRepo.UpdateCorporateTestMapbyTestID(corporateTestMapInfo);
                        if (Result > 0)
                            Status = "Save Success";
                        else
                            Status = "Error";
                    }
                }
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(Status);
        }
        [HttpGet("GetTestMappingByCompamyID")]
        public JsonResult GetTestMappingByCompamyID(long CompanyID)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<TestView> lstResult = new List<TestView>();
            try
            {
                lstResult = _labsetupRepo.GetTestMappingByCompamyID(HospitalID, CompanyID);
                lstResult = lstResult.GroupBy(c => new { c.TestName, c.TestId }).Select(c => c.Last()).ToList();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpGet("DeleteCorporateService")]
        public JsonResult DeleteCorporateService(long CompanyID, long TestId)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<TestView> lstResult = new List<TestView>();
            try
            {
                int Result = _labsetupRepo.DeleteCorporateService(CompanyID, TestId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
    }
}