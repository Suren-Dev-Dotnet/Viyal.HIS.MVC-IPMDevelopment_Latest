using Microsoft.AspNetCore.Mvc;
using BizLayer.Utilities;
using BizLayer.Interface;
using BizLayer.Domain;
using Viyal.HIS.Communication.Mail.Services;
using System.Net.Mail;
using Viyal.HIS.Communication.Mail.Model;

namespace Emr_web.Controllers
{
    public class ForgotPasswordController : Controller
    {
        private IDBConnection _IDBConnection;
        private ILoginRepo _loginrepo;
        private IErrorlog _errorlog;
        private IInvestigationRepo _investigationRepo;
        private IHospitalRepo _hospitalRepo;
        private ILicenceRepo _licenceRepo;
        private readonly IEmailService _emailService;

        public ForgotPasswordController(IDBConnection iDBConnection, ILoginRepo loginrepo, IErrorlog errorlog, IInvestigationRepo investigationRepo, IHospitalRepo hospitalRepo, ILicenceRepo licenceRepo, IEmailService emailService)
        {
            _IDBConnection = iDBConnection;
            _loginrepo = loginrepo;
            _errorlog = errorlog;
            _investigationRepo = investigationRepo;
            _hospitalRepo = hospitalRepo;
            _licenceRepo = licenceRepo;
            _emailService = emailService;
        }
        public IActionResult ForgotPassword()
        {
            return View();
        }
        [HttpGet]
        public async Task<JsonResult> SentEmail(string Userid)
        {
            bool isresult = false;
            string rdnvalue = "";
            try
            {
                bool value_ok = false;
                int value = 0;
                Random rnd = new Random();
                value = rnd.Next(10000, 99999);
                string HospitalPrefix = _licenceRepo.GetHospitalPrefix();
                rdnvalue = HospitalPrefix + value.ToString();
                while (!value_ok)
                {
                    string CheckRdnexist = _licenceRepo.RandomvalExist(rdnvalue);
                    if (CheckRdnexist != null && CheckRdnexist != "")
                    {
                        value = rnd.Next(10000, 99999);
                        rdnvalue = HospitalPrefix + value.ToString();
                    }
                    else
                        value_ok = true;
                }
                isresult = _loginrepo.UpdateActivationKey(Userid, rdnvalue);
                if (isresult == true)
                {
                    List<Config> licenceconfig = _licenceRepo.GetConfigDetails();
                    if (licenceconfig.Count > 0)
                    {
                        string Email = Userid;
                        string sendmail = Encrypt_Decrypt.Decrypt(licenceconfig[0].LicenceFromEmail.ToString());
                        string Password = Encrypt_Decrypt.Decrypt(licenceconfig[0].LicenceFromPwd.ToString());
                        string MsgSubject = "Change Password for Jeenah EMR";
                        string linksmp = "";
                        linksmp += "User ID : " + Userid + @"";
                        linksmp += "<br/>";
                        linksmp += "<br/>";
                        linksmp += "Your Temporary Password : " + rdnvalue + @"";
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
                }
                else
                    rdnvalue = "";
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(rdnvalue);
        }
        [HttpGet]
        public JsonResult UpdatePassword(string Userid,string Password,string TempPassword)
        {
            bool isresult = false;
            try
            {
                isresult = _loginrepo.UpdateTempPassword(Userid, Password, TempPassword);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(isresult);
        }
    }
}