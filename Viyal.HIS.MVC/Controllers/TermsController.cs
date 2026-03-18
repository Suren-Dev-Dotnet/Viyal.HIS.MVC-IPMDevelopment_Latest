using BizLayer.Domain;
using BizLayer.Interface;
using BizLayer.Utilities;
using Emr_web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mail;
using Viyal.HIS.Communication.Mail.Model;
using Viyal.HIS.Communication.Mail.Services;
using Viyal.HIS.Resource;

namespace Emr_web.Controllers
{
    public class TermsController : Controller
    {
        private IDBConnection _IDBConnection;
        private IErrorlog _errorlog;
        private IPatientRepo _patientRepo;
        private ILicenceRepo _licenceRepo;
        private readonly IEmailService _emailService;
        public TermsController(IDBConnection iDBConnection, IErrorlog errorlog, IPatientRepo patientRepo, ILicenceRepo licenceRepo, IEmailService emailService)
        {
            _IDBConnection = iDBConnection;
            _errorlog = errorlog;
            _patientRepo = patientRepo;
            _licenceRepo = licenceRepo;
            _emailService = emailService;
        }
        public IActionResult Terms()
        {
            return View();
        }
        public IActionResult PrivacyPolicy()
        {
            return View();
        }
        public IActionResult Contactus()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> InsertSuggestion([Bind] ContactusView model)
        {
            int result = 0;
            try
            {
                string Userid = HttpContext.Session.GetString("Userid");
                string Username = HttpContext.Session.GetString("UserName");
                string Mobileno = HttpContext.Session.GetString("MobileNumber");
                TimezoneUtility timezoneUtility = new TimezoneUtility();
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                if (Mobileno == null || Mobileno == "")
                    Mobileno = "0";
                ContactUs contactUs = new ContactUs();
                contactUs.CustomerName = Username;
                contactUs.CustomerEmail = Userid;
                contactUs.CustomerMobileNo = Convert.ToInt64(Mobileno);
                contactUs.Description = model.Description;
                contactUs.IsActive = true;
                contactUs.CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid);

                result = _patientRepo.CreateNewSuggestion(contactUs);
                if (result > 0)
                {
                    List<Config> licenceconfig = _licenceRepo.GetConfigDetails();
                    if (licenceconfig.Count > 0)
                    {
                        string MsgSubject = "";
                        string Email = Encrypt_Decrypt.Decrypt(licenceconfig[0].LicenceToEmail.ToString());
                        string sendmail = Encrypt_Decrypt.Decrypt(licenceconfig[0].LicenceFromEmail.ToString());
                        string Password = Encrypt_Decrypt.Decrypt(licenceconfig[0].LicenceFromPwd.ToString());

                        MsgSubject = "New Request/Compliant From Client";

                        string linksmp = "";
                        linksmp += "Customer Name : " + contactUs.CustomerName + "";
                        linksmp += "<br/>";
                        linksmp += "<br/>";
                        linksmp += "Customer Email : " + contactUs.CustomerEmail + " ";
                        linksmp += "<br/>";
                        linksmp += "<br/>";
                        linksmp += "Customer Mobile : " + contactUs.CustomerMobileNo + " ";
                        linksmp += "<br/>";
                        linksmp += "<br/>";
                        linksmp += "Request/Complaint : " + contactUs.Description + "</b>";
                        linksmp += "<br/>";
                        var email = new EMailMessage
                        {
                            From = new MailAddress(sendmail),
                            Recipients = new[] { new MailAddress(Email) },
                            Subject = MsgSubject,
                            Body = linksmp,
                            IsBodyHtml = true,
                        };
                        bool IsSuccess = await _emailService.SendSimpleEmailAsync(email);
                    }
                    TempData["UserFailed"] = "Request Send Successfully.";
                }
                else
                {
                    TempData["UserFailed"] = string.Format(ErrorResource.Login_Request_Failed, BusinessResource.Entity_Name); 
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return RedirectToAction("Contactus", "Terms");
        }
    }
}