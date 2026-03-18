using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Emr_web.Common;
using Syncfusion.EJ2.Navigations;
using BizLayer.Domain;
using Microsoft.AspNetCore.Http;
using BizLayer.Utilities;
using BizLayer.Interface;
using Emr_web.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using System.IO;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Authorization;
using System.Data;
using System.Net.Http.Headers;


namespace Emr_web.Controllers
{
    public class PickListImageUploadController : Controller
    {
        private IDBConnection _IDBConnection;
        private IPatientDocmentsRepo _patientDocmentsRepo;
        private IConfiguration _configuration;
        private readonly IPatientRepo _patientRepo;
        private readonly IMobileUserRepo _mobileUserRepo;
       
        public PickListImageUploadController(IDBConnection iDBConnection, IPatientDocmentsRepo patientDocmentsRepo, IConfiguration configuration, IPatientRepo patientRepo, IMobileUserRepo mobileUserRepo)
        {
            _IDBConnection = iDBConnection;
            _patientDocmentsRepo = patientDocmentsRepo;
            _configuration = configuration;
            _patientRepo = patientRepo;
            _mobileUserRepo = mobileUserRepo;
           
        }
        public IActionResult PickListImageUpload()
        {
            var myComplexObject = HttpContext.Session.GetObjectFromJsonList<MenuItem>("MenuList");
            ViewBag.mainMenuItems = myComplexObject;
            var myComplexObjectaccount = HttpContext.Session.GetObjectFromJsonList<MenuItem>("AccountList");
            ViewBag.AccountMenuItems = myComplexObjectaccount;

            return View();
        }
        public IActionResult ImageUpload()
        {
            var myComplexObject = HttpContext.Session.GetObjectFromJsonList<MenuItem>("MenuList");
            ViewBag.mainMenuItems = myComplexObject;
            var myComplexObjectaccount = HttpContext.Session.GetObjectFromJsonList<MenuItem>("AccountList");
            ViewBag.AccountMenuItems = myComplexObjectaccount;
            return View();
        }
        [HttpPost]
        [Route("/Upload/RaiologyImage", Name = "Imageupload")]
        public async Task<IActionResult> RaiologyImage([Bind] ImageUpload model)
        {
            try
            {
                TimezoneUtility timezoneUtility = new TimezoneUtility();
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                string UploadPath = _configuration.GetConnectionString("UploadPath");
                //var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Files", model.FilePatientDocment.FileName);
                string urlpath = Path.Combine(UploadPath, model.FilePatientDocment.FileName);
                using (var stream = new FileStream(urlpath, FileMode.Create))
                {
                    await model.FilePatientDocment.CopyToAsync(stream);
                }
               
                PatientDocments patientDocments = new PatientDocments
                {
                    PatientId = model.PatientID,
                    PatientVisitId = "",
                    DoctorID = 0,
                    TagName = model.TagName,
                    DescriptionID = 0,
                    PatientScanDocments = null,
                    PatientDocmentsPath = model.FilePatientDocment.FileName,
                    FileName = model.FilePatientDocment.FileName,
                    ContentType = model.FilePatientDocment.ContentType,
                    ContentDisposition = model.FilePatientDocment.ContentDisposition,
                    CreateUser = HttpContext.Session.GetString("Userseqid"),
                    CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid),
                    ModifieDatetime = timezoneUtility.Gettimezone(Timezoneid),
                    ModifiedUser = HttpContext.Session.GetString("Userseqid"),
                    MobileUserSeqID = 0,
                    FamilyMemberSeqID = 0,
                    DescriptionName=model.DescriptionName,
                    OrderID=model.OrderID
                };
                int Result = _patientDocmentsRepo.CreateNewPatientDocment(patientDocments);
                TempData["Upload"] = "Upload Successfull";
            }
            catch
            {
                TempData["Upload"] = "Upload Successfull";
            }
            return RedirectToAction("ImageUpload", "PickListImageUpload");
        }
        [HttpGet]
        public JsonResult GetLabPatientDocumentsByPatientID(string PatientId)
        {
            List<PatientDocments> lstResult = new List<PatientDocments>();
            try
            {
                lstResult = _patientDocmentsRepo.GetLabPatientDocumentsByPatientID(PatientId);
            }
            catch (Exception)
            {
            }
            return Json(new
            {
                PatDoc = lstResult
            });
        }
        [AcceptVerbs("Post")]
        public  void SaveImage(IList<IFormFile> UploadFiles)
        {
            try
            {
                foreach (IFormFile file in UploadFiles)
                {
                    if (UploadFiles != null)
                    {
                        string filename = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"');
                        string UploadPath = _configuration.GetConnectionString("UploadPath");
                        string urlpath = Path.Combine(UploadPath, filename);
                        using (FileStream fs = System.IO.File.Create(urlpath))
                        {
                            file.CopyTo(fs);
                            fs.Flush();
                        }
                        Response.StatusCode = 200;
                       
                    }
                }
            }
            catch (Exception ex)
            {
                Response.StatusCode = 204;
            }
        }
        [HttpGet]
        public JsonResult GetRaiologyTestByPatientID(string PatientId)
        {
            List<RadiologyOrderInfo> lstResult = new List<RadiologyOrderInfo>();
            try
            {
                lstResult = _patientDocmentsRepo.GetRaiologyTestByPatientID(PatientId);
            }
            catch (Exception)
            {
            }
            return Json(lstResult);
        }

        [HttpPost]
        public async Task<IActionResult> RaiologyWorkFlowImage([Bind] ImageUpload model)
        {
            try
            {
                TimezoneUtility timezoneUtility = new TimezoneUtility();
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                string UploadPath = _configuration.GetConnectionString("UploadPath");
                //var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Files", model.FilePatientDocment.FileName);
                string urlpath = Path.Combine(UploadPath, model.FilePatientDocment.FileName);
                using (var stream = new FileStream(urlpath, FileMode.Create))
                {
                    await model.FilePatientDocment.CopyToAsync(stream);
                }

                PatientDocments patientDocments = new PatientDocments
                {
                    PatientId = model.PatientID,
                    PatientVisitId = "",
                    DoctorID = 0,
                    TagName = model.TagName,
                    DescriptionID = 0,
                    PatientScanDocments = null,
                    PatientDocmentsPath = model.FilePatientDocment.FileName,
                    FileName = model.FilePatientDocment.FileName,
                    ContentType = model.FilePatientDocment.ContentType,
                    ContentDisposition = model.FilePatientDocment.ContentDisposition,
                    CreateUser = HttpContext.Session.GetString("Userseqid"),
                    CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid),
                    ModifieDatetime = timezoneUtility.Gettimezone(Timezoneid),
                    ModifiedUser = HttpContext.Session.GetString("Userseqid"),
                    MobileUserSeqID = 0,
                    FamilyMemberSeqID = 0,
                    DescriptionName = model.DescriptionName,
                    OrderID = model.OrderID
                };
                int Result = _patientDocmentsRepo.CreateNewPatientDocment(patientDocments);
                TempData["Upload"] = "Upload Successfull";
            }
            catch
            {
                TempData["Upload"] = "Upload Successfull";
            }
            return RedirectToAction("ImageUpload", "PickListImageUpload");
        }
    }
}