using BizLayer.Domain;
using BizLayer.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Emr_web.Controllers
{
    //[Authorize(AuthenticationSchemes = "Bearer")]
    public class LabSetUpController : Controller
    {
        private IErrorlog _errorlog;
        private IWorkflowRepo _workflowRepo;
        private ILabsetupRepo _labsetupRepo;
        private readonly IEmrRepo _emrRepo;
        public LabSetUpController(IErrorlog errorlog, IWorkflowRepo workflowRepo, ILabsetupRepo labsetupRepo, IEmrRepo emrRepo)
        {
            _workflowRepo = workflowRepo;
            _errorlog = errorlog;
            _labsetupRepo = labsetupRepo;
            _emrRepo = emrRepo;
        }
        public IActionResult LabSetUp()
        {
            List<CommonHISTest> lstCommonHISInvestigation = _labsetupRepo.GetAllCommonHISInvestigation();
            ViewBag.CommonHISInvestigation = lstCommonHISInvestigation;
            GetAllProfile();
            GetAllTestList();
            GetAllPicklistTestList();
            GetAllPackage();
            GetAllPackTestList();
            GetPickListDeatilsTestNameByHospita();

            string hostUrl = "https://ej2-aspcore-service.azurewebsites.net/";
            ViewBag.ajaxSettings = new
            {
                url = hostUrl + "api/FileManager/FileOperations",
                getImageUrl = hostUrl + "api/FileManager/GetImage",
                uploadUrl = hostUrl + "api/FileManager/Upload",
                downloadUrl = hostUrl + "api/FileManager/Download"
            };
            //ViewBag.tools = new[] { "Bold", "Italic", "Underline", "StrikeThrough",
            //    "FontName", "FontSize", "FontColor", "BackgroundColor",
            //    "LowerCase", "UpperCase","SuperScript", "SubScript", "|",
            //    "Formats", "Alignments", "NumberFormatList", "BulletFormatList",
            //    "Outdent", "Indent", "|",
            //    "CreateTable", "CreateLink", "Image", "FileManager", "|", "ClearFormat", "Print",
            //    "SourceCode", "FullScreen", "|", "Undo", "Redo"
            //};

            ViewBag.tools = new[] { "Bold", "Italic", "Underline","StrikeThrough",
                "FontName", "FontSize", "FontColor", "BackgroundColor",
                "LowerCase", "UpperCase", "|",
                "Formats", "Alignments", "NumberFormatList", "BulletFormatList",
                "Outdent", "Indent", "|",
                "CreateTable", "CreateLink", "Image", "|", "ClearFormat",
                "SourceCode", "FullScreen", "Undo", "Redo"
            };

            ViewBag.table = new[] {
                "TableHeader", "TableRows", "TableColumns", "TableCell", "-", "BackgroundColor", "TableRemove", "TableCellVerticalAlign", "Styles"
            };

            return View();
        }
        public IActionResult Services()
        {
            return View();
        }
        public IActionResult PickList()
        {
          
            string hostUrl = "https://ej2-aspcore-service.azurewebsites.net/";
            ViewBag.ajaxSettings = new
            {
                url = hostUrl + "api/FileManager/FileOperations",
                getImageUrl = hostUrl + "api/FileManager/GetImage",
                uploadUrl = hostUrl + "api/FileManager/Upload",
                downloadUrl = hostUrl + "api/FileManager/Download"
            };
            ViewBag.tools = new[] { "Bold", "Italic", "Underline", "StrikeThrough",
                "FontName", "FontSize", "FontColor", "BackgroundColor",
                "LowerCase", "UpperCase","SuperScript", "SubScript", "|",
                "Formats", "Alignments", "NumberFormatList", "BulletFormatList",
                "Outdent", "Indent", "|",
                "CreateTable", "CreateLink", "Image", "FileManager", "|", "ClearFormat", "Print",
                "SourceCode", "FullScreen", "|", "Undo", "Redo"
            };

            ViewBag.table = new[] {
                "TableHeader", "TableRows", "TableColumns", "TableCell", "-", "BackgroundColor", "TableRemove", "TableCellVerticalAlign", "Styles"
            };

            return View();
        }
        public void GetPickListDeatilsTestNameByHospita()
        {
            List<TestView> lstResult = new List<TestView>();
            try
            {
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _labsetupRepo.GetPickListTestNameByHospita(Hospitalid);
                ViewBag.TestName = lstResult;
            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }
      
        }
        private void GetAllProfile()
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<ProfileMaster> lstResult = new List<ProfileMaster>();
            try
            {
                string Search = "";
                lstResult = _labsetupRepo.GetAllProfile(HospitalID, Search);
                ViewBag.Profile = lstResult;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

        }
        private void GetAllTestList()
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<TestParameter> lstResult = new List<TestParameter>();
            try
            {
                lstResult = _labsetupRepo.GetAllTestList(HospitalID);
                ViewBag.Service = lstResult;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
        }
        private void GetAllPicklistTestList()
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<PickList> lstResult = new List<PickList>();
            try
            {
                lstResult = _labsetupRepo.GetPickListNameDetails(HospitalID);
                ViewBag.TestDetail = lstResult;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
        }
        #region Abdullah
        private void GetAllPackage()
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<PackageMaster> lstResult = new List<PackageMaster>();
            try
            {
                lstResult = _labsetupRepo.GetAllPackage(HospitalID);
                ViewBag.Package = lstResult;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

        }

        private void GetAllPackTestList()
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<TestParameter> lstResult = new List<TestParameter>();
            try
            {
                lstResult = _labsetupRepo.GetAllPackTestList(HospitalID);
                ViewBag.PackageService = lstResult;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
        }
        #endregion

    }
}
