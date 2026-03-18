using BizLayer.Domain;
using BizLayer.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QRCoder;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace Emr_web.Controllers
{
    //[Authorize(AuthenticationSchemes = "Bearer")]
    public class LabWorkflowController : Controller
    {
        private IErrorlog _errorlog;
        private IWorkflowRepo _workflowRepo;
        private ILabsetupRepo _labsetupRepo;
        public LabWorkflowController(IErrorlog errorlog, IWorkflowRepo workflowRepo, ILabsetupRepo labsetupRepo)
        {
            _workflowRepo = workflowRepo;
            _errorlog = errorlog;
            _labsetupRepo = labsetupRepo;
        }
        public IActionResult LabWorkflow()
        {
            //string URL;
            //string strURL= "https://www.knockdok.com/api/LabWorkflowApi/LabReport?LR=373_Visit-11122021-101253"; 
            //URL = "http://tinyurl.com/api-create.php?url=" +
            //   strURL.ToLower();

            //System.Net.HttpWebRequest objWebRequest;
            //System.Net.HttpWebResponse objWebResponse;

            //System.IO.StreamReader srReader;

            //string strHTML;

            //objWebRequest = (System.Net.HttpWebRequest)System.Net
            //   .WebRequest.Create(URL);
            //objWebRequest.Method = "GET";

            //objWebResponse = (System.Net.HttpWebResponse)objWebRequest
            //   .GetResponse();
            //srReader = new System.IO.StreamReader(objWebResponse
            //   .GetResponseStream());

            //strHTML = srReader.ReadToEnd();

            //srReader.Close();
            //objWebResponse.Close();
            //objWebRequest.Abort();

            // return (strHTML);
            //string qrcode = "Raffi";
            //using (MemoryStream ms = new MemoryStream())
            //{
            //    QRCodeGenerator qrGenerator = new QRCodeGenerator();
            //    QRCodeData qrCodeData = qrGenerator.CreateQrCode(qrcode, QRCodeGenerator.ECCLevel.Q);
            //    QRCode qrCode = new QRCode(qrCodeData);
            //    using (Bitmap bitMap = qrCode.GetGraphic(20))
            //    {
            //        bitMap.Save(ms, ImageFormat.Png);
            //        ViewBag.QRCodeImage = "data:image/png;base64," + Convert.ToBase64String(ms.ToArray());
            //    }
            //}
            //}

            //string PageUrl = $"{this.Request.Scheme}://{this.Request.Host}{this.Request.PathBase}";
            //string QRcodeUrl = PageUrl + "/api/LabWorkflowApi/DownloadPDFReport?OrderID=" + OrderID + "&VisitID=" + VisitID;
            //string dtnow = DateTime.Now.ToString("MM-dd-yyyy HH:mm:ss tt");
            //string sms = @"Dear Razik, your report is ready. Please download your report by clicking the below link www.knockdok.com Team Knockdok. Allied Business";
            //var client = new RestClient("http://www.smsintegra.com/api/smsapi.aspx?uid=ALLIEDBUSINESS&pwd=13515&mobile=9444082004&msg=" + sms + "&sid=KNOCDK&type=0&dtTimeNow=" + dtnow + "&entityid=1601100000000004312&tempid=1607100000000168002");
            ////var client = new RestClient(Api);
            //var request = new RestRequest(Method.GET);
            //request.AddHeader("postman-token", "20cd8773-f906-5aad-6fe1-614eba6a5f00");
            //request.AddHeader("cache-control", "no-cache");
            //IRestResponse response = client.Execute(request);
            //var getresponse = response.Content;

            ViewBag.Test = null;
            //GetTestByHospitalID();
            //GetPatientByHospitalID();
            return View();
        }
        public IActionResult Print()
        {
            return View();
        }
        private void GetTestByHospitalID()
        {
            List<TestView> lstPatient = new List<TestView>();
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstPatient = _labsetupRepo.GetAllTestOrderByHospital(HospitalID);
                ViewBag.Test = lstPatient;
                
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
        }
        private void GetPatientByHospitalID()
        {
            List<Patient> lstPatient = new List<Patient>();
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstPatient = _workflowRepo.GetAllPatientListsByHospital(HospitalID);
                ViewBag.PatientName = lstPatient;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
        }
    }
}
