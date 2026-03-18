using BizLayer.Domain;
using BizLayer.Interface;
using BizLayer.Utilities;
using Emr_web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Net.Mail;
using Viyal.HIS.Communication.Mail.Model;
using Viyal.HIS.Communication.Mail.Services;

namespace Emr_web.Controllers.Api
{
    [Produces("application/json")]
    [Route("api/[controller]")]
    [ApiController]
    public class ControlPanelController : Controller
    {
        private IDBConnection _IDBConnection;
        private IControlPanelRepo _controlPanelRepo;
        private IErrorlog _errorlog;
        private IDoctorRepo _doctorRepo;
        private ILicenceRepo _licenceRepo;
        private ILoginRepo _loginRepo;
        private readonly IEmailService _emailService;
        public ControlPanelController(IDBConnection iDBConnection, IControlPanelRepo controlPanelRepo, IErrorlog errorlog, IDoctorRepo doctorRepo, ILicenceRepo licenceRepo, ILoginRepo loginRepo, IEmailService emailService)
        {
            _IDBConnection = iDBConnection;
            _controlPanelRepo = controlPanelRepo;
            _errorlog = errorlog;
            _doctorRepo = doctorRepo;
            _licenceRepo = licenceRepo;
            _loginRepo = loginRepo;
            _emailService = emailService;
        }

        [HttpGet("GetDoctorforControlpanel")]
        public JsonResult GetDoctorforControlpanel()
        {
            List<DoctorControlPanel> _lstPat = new List<DoctorControlPanel>();
            try
            {
                _lstPat = _controlPanelRepo.GetControlPanelDoctors();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(_lstPat);
        }

        [HttpGet("GetDoctorControlpanelSearch")]
        public JsonResult GetDoctorControlpanelSearch(string search, string statussearch, string datefrom, string dateto)
        {
            List<DoctorControlPanel> _lstPat = new List<DoctorControlPanel>();
            try
            {
                _lstPat = _controlPanelRepo.GetControlPanelDoctorsSearch(search, statussearch, datefrom, dateto);

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(_lstPat);
        }

        [HttpGet("ApproveDoctor")]
        public async Task<JsonResult> ApproveDoctor(long DoctorID, string ApprovedBy)
        {
            List<DoctorMaster> lstdoctor = new List<DoctorMaster>();
            List<Config> Config = new List<Config>();
            string Result = "";
            try
            {
                bool isApproved = _controlPanelRepo.ApproveDoctor(DoctorID, ApprovedBy);
                if (isApproved)
                {
                    lstdoctor = _controlPanelRepo.GetDoctorDetails(DoctorID);
                    Result = await ApprovedMailToDoctor(lstdoctor);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(Result);
        }
        private async Task<string> ApprovedMailToDoctor(List<DoctorMaster> lstdoctor)
        {
            string result = "Something went wrong in code .Doctor verification not completed.";
            string Identifier = "Doctor Profile Activation";
            List<MessageMaster> lst = new List<MessageMaster>();
            string MsgContent = "";
            try
            {
                List<Config> licenceconfig = _licenceRepo.GetConfigDetails();
                if (licenceconfig.Count > 0)
                {
                    string Email = Encrypt_Decrypt.Decrypt(licenceconfig[0].LicenceToEmail.ToString());
                    string sendmail = Encrypt_Decrypt.Decrypt(licenceconfig[0].LicenceFromEmail.ToString());
                    string Passwordd = Encrypt_Decrypt.Decrypt(licenceconfig[0].LicenceFromPwd.ToString());
                    string EmailSubject = "";
                    string content = "";
                    string linksmp = "";
                    string addr1 = lstdoctor[0].DoctorAddress1;
                    string addr2 = lstdoctor[0].DoctorAddress2;
                    if (addr2 == null)
                        addr2 = "";
                    else
                        addr2 += ", ";
                    if (lstdoctor[0].Alternative_Number == null)
                        lstdoctor[0].Alternative_Number = "";
                    if (lstdoctor[0].PostGraduationDegree == null)
                        lstdoctor[0].PostGraduationDegree = "";
                    if (lstdoctor[0].SuperSpecialityDegree == null)
                        lstdoctor[0].SuperSpecialityDegree = "";
                    if (lstdoctor[0].Speciality_Name == null)
                        lstdoctor[0].Speciality_Name = "";
                    if (lstdoctor[0].SpecialityExperience == null)
                        lstdoctor[0].SpecialityExperience = "";
                    if (lstdoctor[0].Resume == null)
                        lstdoctor[0].Resume = "";

                    string EmailTitle = "DoctorApproval";
                    List<EmailMaster> emailMaster = _controlPanelRepo.GetEmailByTitle(EmailTitle);
                    if (emailMaster.Count > 0)
                    {
                        EmailSubject = emailMaster[0].EmailSubject;
                        content = emailMaster[0].EmailBody;

                        content = content.Replace("&lt;Dr Name&gt;", lstdoctor[0].DoctorName)
                                .Replace("&lt;Gender&gt;", lstdoctor[0].GenderName)
                                .Replace("&lt;Email&gt;", lstdoctor[0].EmailId)
                                .Replace("&lt;Country Code&gt;", lstdoctor[0].CountryCode)
                                .Replace("&lt;Mobile No&gt;", lstdoctor[0].MobileNumber.ToString())
                                .Replace("&lt;Clinic Name&gt;", lstdoctor[0].Clinic_HospitalName)
                                .Replace("&lt;Address 1&gt;", lstdoctor[0].DoctorAddress1)
                                .Replace("&lt;Address 2&gt;", addr2)
                                .Replace("&lt;Area&gt;", lstdoctor[0].Area)
                                .Replace("&lt;City&gt;", lstdoctor[0].CityName)
                                .Replace("&lt;Pincode&gt;", lstdoctor[0].Pincode)
                                .Replace("&lt;Alternate Number&gt;", lstdoctor[0].Alternative_Number)
                                .Replace("&lt;Country&gt;", lstdoctor[0].CountryName)
                                .Replace("&lt;Graduation Degree&gt;", lstdoctor[0].DoctorDegree)
                                .Replace("&lt;Post Graduation&gt;", lstdoctor[0].PostGraduationDegree)
                                .Replace("&lt;Super Specialty&gt;", lstdoctor[0].SuperSpecialityDegree)
                                .Replace("&lt;Specialisation&gt;", lstdoctor[0].Speciality_Name)
                                .Replace("&lt;Specialty Experience&gt;", lstdoctor[0].SpecialityExperience)
                                .Replace("&lt;Over all Experience&gt;", lstdoctor[0].OverallExperience)
                                .Replace("&lt;Medical council No&gt;", lstdoctor[0].RegistrationNumber)
                                .Replace("&lt;Medical council Name&gt;", lstdoctor[0].RegistrationCouncilName)
                                .Replace("&lt;Consulting Fees&gt;", lstdoctor[0].ConsultingFees.ToString())
                                .Replace("&lt;Net Fees&gt;", lstdoctor[0].NetConsultFees.ToString())
                                .Replace("&lt;Bank account No&gt;", lstdoctor[0].BankAccountNumber)
                                .Replace("&lt;IFSC&gt;", lstdoctor[0].IFSC_Code)
                                .Replace("&lt;Profile&gt;", lstdoctor[0].Resume)
                                .Replace("&lt;Signature&gt;", "");

                        linksmp += content;
                        var email = new EMailMessage
                        {
                            From = new MailAddress(sendmail),
                            Recipients = new[] { new MailAddress(lstdoctor[0].EmailId) },
                            Subject = EmailSubject,
                            Body = linksmp,
                            IsBodyHtml = true,
                        };
                        bool IsSuccess = await _emailService.SendSimpleEmailAsync(email);

                        result = "Success";
                    }
                    lst = _loginRepo.GetMessageInfo(Identifier);
                    if (lst.Count() > 0)
                    {
                        MsgContent = lst[0].PushNotification;
                        MsgContent = MsgContent.Replace("<Doctor Name>", lstdoctor[0].DoctorName);
                        _loginRepo.SendPushNotification(lst[0].MsgHeader, MsgContent, Convert.ToInt64(lstdoctor[0].MobileNumber));
                        bool Isupdated = InsertNotification(lst[0].MsgHeader, MsgContent, Convert.ToInt64(lstdoctor[0].MobileNumber), lst[0].UserType);
                    }
                }
            }
            catch (Exception ex)
            {
                result = "Something went wrong in code .Doctor verification not completed.";
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return result;
        }

        [HttpGet("ProfileReject")]
        public async Task<JsonResult> ProfileReject(long DoctorID, string Reason, string Email, long MobileNo, string DoctorName, string RejectedBy)
        {
            string Status = "0";
            string EmailSubject = "";
            string content = "";
            string linksmp = "";
            string Identifier = "Profile not Activated";
            List<MessageMaster> lst = new List<MessageMaster>();
            string MsgContent = "";
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            try
            {
                //string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                //if (Timezoneid == "" || Timezoneid == null)
                string Timezoneid = "India Standard Time";
                //long UserID = Convert.ToInt64(HttpContext.Session.GetString("Userseqid"));
                string UserID = RejectedBy;
                string CreatedTime = timezoneUtility.Gettimezone(Timezoneid);
                bool IsUpdated = _controlPanelRepo.UpdateProfileRejection(DoctorID, Reason, UserID, CreatedTime);
                if (IsUpdated == true)
                {
                    List<Config> licenceconfig = _licenceRepo.GetConfigDetails();
                    if (licenceconfig.Count > 0)
                    {
                        string sendmail = Encrypt_Decrypt.Decrypt(licenceconfig[0].LicenceFromEmail.ToString());
                        string Passwordd = Encrypt_Decrypt.Decrypt(licenceconfig[0].LicenceFromPwd.ToString());
                        string EmailTitle = "Profile not Activated";
                        List<EmailMaster> emailMaster = _controlPanelRepo.GetEmailByTitle(EmailTitle);
                        if (emailMaster.Count > 0)
                        {
                            EmailSubject = emailMaster[0].EmailSubject;
                            content = emailMaster[0].EmailBody;
                            content = content.Replace("Text message", Reason);
                            linksmp += content;
                            var email = new EMailMessage
                            {
                                From = new MailAddress(sendmail),
                                Recipients = new[] { new MailAddress(Email) },
                                Subject = EmailSubject,
                                Body = linksmp,
                                IsBodyHtml = true,
                            };
                            bool IsSuccess = await _emailService.SendSimpleEmailAsync(email);

                        }
                        lst = _loginRepo.GetMessageInfo(Identifier);
                        if (lst.Count() > 0)
                        {
                            MsgContent = lst[0].PushNotification;
                            MsgContent = MsgContent.Replace("<Doctor Name>", DoctorName);
                            _loginRepo.SendPushNotification(lst[0].MsgHeader, MsgContent, Convert.ToInt64(MobileNo));
                            bool Isupdated = InsertNotification(lst[0].MsgHeader, MsgContent, Convert.ToInt64(MobileNo), lst[0].UserType);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(Status);
        }

        private bool InsertNotification(string MsgHeader, string MsgContent, long MobileNumber, string UserType)
        {
            bool Isupdated = false;
            try
            {
                TimezoneUtility timezoneUtility = new TimezoneUtility();
                //string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                //if (Timezoneid == "" || Timezoneid == null)
                string Timezoneid = "India Standard Time";
                NotificationList notificationList = new NotificationList
                {
                    NotificationHeading = MsgHeader,
                    NotificationContent = MsgContent,
                    MobileNo = MobileNumber,
                    CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid),
                    ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid),
                    IsActive = true,
                    UserType = UserType
                };
                Isupdated = _loginRepo.InsertNewNotification(notificationList);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Isupdated;
        }

        [HttpGet("GetDoctorPaymentDetails")]
        public JsonResult GetDoctorPaymentDetails()
        {
            List<DoctorPayment> _lstPat = new List<DoctorPayment>();
            try
            {
                _lstPat = _controlPanelRepo.GetDoctorPaymentDetails();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(_lstPat);
        }

        [HttpGet("UpdatePaymentDetails")]
        public JsonResult UpdatePaymentDetails(long DoctorID, double Payamt)
        {
            bool Result = false;
            double CurrentAmt = 0;
            List<DoctorPayment> _lstPat = new List<DoctorPayment>();
            try
            {
                _lstPat = _controlPanelRepo.GetDoctorPaymentDetailsByDocID(DoctorID);
                double TotalAmount = Convert.ToDouble(_lstPat[0].AmountPendingtobepaid);
                double TotalPaid = Convert.ToDouble(_lstPat[0].AmountPaid);
                double LastPaymentAmt = Convert.ToDouble(_lstPat[0].LastPaymentAmt);

                CurrentAmt = TotalAmount - Payamt;
                TotalPaid = TotalPaid + Payamt;
                LastPaymentAmt = Payamt;
                string Lastpaydate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                Result = _controlPanelRepo.UpdateDoctorPaymentDetails(DoctorID, CurrentAmt, TotalPaid, LastPaymentAmt, Lastpaydate);
                if (Result)
                {
                    PaymentHistory paymentHistory = new PaymentHistory
                    {
                        DoctorSeqID = DoctorID,
                        PaidAmount = CurrentAmt,
                        CreatedDatetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        CreatedUser = "",
                        IsActive = true
                    };
                    Result = _controlPanelRepo.InsertPaymentHistory(paymentHistory);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(Result);
        }

        [HttpGet("GetAllPendingLicence")]
        public JsonResult GetAllPendingLicence()
        {
            List<LicenceActivation> _lstPat = new List<LicenceActivation>();
            List<LicenceActivation> lstPat = new List<LicenceActivation>();
            //List<LicenceActivation> lstPats = new List<LicenceActivation>();
            try
            {
                _lstPat = _controlPanelRepo.GetAllPendingLicence();
                lstPat = _lstPat.Where(m => m.Rolename == "Administrator" || m.Rolename == null).ToList();
                //lstPats = lstPat.OrderByDescending(c => c.CreatedDatetime).ToList();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstPat);
        }

        [HttpGet("GetUserRequirement")]
        public JsonResult GetUserRequirement()
        {
            long HospitalID = 0;
            List<UserRequirement> lstResult = new List<UserRequirement>();
            try
            {
                lstResult = _controlPanelRepo.GetUserRequirement(HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }

        [HttpGet("GetUserRequirementByLicenceID")]
        public JsonResult GetUserRequirementByLicenceID(long HospitalID, long LicenceID)
        {
            List<UserRequirement> lstResult = new List<UserRequirement>();
            try
            {
                lstResult = _controlPanelRepo.GetUserRequirementByLicenceID(HospitalID, LicenceID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }

        [HttpGet("GetMenus")]
        public string GetMenus()
        {
            DataSet ds = new DataSet();
            try
            {
                if (ModelState.IsValid)
                {
                    ds = _controlPanelRepo.GetAllMenu();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            finally { }
            return ds.GetXml();
        }

        [HttpPost("GetFeaturesByMenus")]
        public JsonResult GetFeaturesByMenus([FromBody] FeaturesInfo[] featuresInfos)
        {
            List<FeaturesInfo> lstfeature = new List<FeaturesInfo>();
            string Menus = "";
            long RoleID = 0;
            try
            {
                if (featuresInfos.Length > 0)
                {
                    RoleID = Convert.ToInt64(featuresInfos[0].RoleID);
                    for (int f = 0; f < featuresInfos.Length; f++)
                    {
                        Menus += featuresInfos[f].MenuId.ToString() + ", ";
                    }
                }
                lstfeature = _controlPanelRepo.GetFeaturesByMenus(Menus, RoleID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstfeature);
        }

        [HttpPost("NewSignupInsert")]
        public async  Task<JsonResult> NewSignupInsert([FromBody] LicenceMasterView data)
        {
            bool issuccess = false;
            try
            {
                issuccess = await CreateNewSignup(data);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(issuccess);
        }
        private async Task<bool> CreateNewSignup(LicenceMasterView data)
        {
            bool isSuccess = false;
            try
            {
                long Liceneid = 0;
                int value = 0;
                int roleid = 0;
                string rdnvalue = "";
                Random rnd = new Random();
                value = rnd.Next(10000, 99999);
                string HospitalPrefix = _licenceRepo.GetHospitalPrefix();
                rdnvalue = HospitalPrefix + value.ToString();
                bool value_ok = false;
                string Requirements = "";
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
                if (data.Roleseqid != 0)
                {
                    roleid = Convert.ToInt32(data.Roleseqid);
                }
                LicenceView licenceMasterView = new LicenceView();
                licenceMasterView.LicenceSeqid = data.LicenceSeqid;
                licenceMasterView.HospitalID = data.HospitalID;
                licenceMasterView.ClinicsCount = data.ClinicsCount;
                licenceMasterView.UsersCount = data.UsersCount;
                licenceMasterView.IsLicenceActivated = true;
                licenceMasterView.LicenceStartDate = data.LicenceStartDate;
                licenceMasterView.LicenceEndDate = data.LicenceEndDate;
                Liceneid = _controlPanelRepo.UpdateLicenceFromControlPanel(licenceMasterView);

                if (data.userReqMappings?.Any() ?? false)
                {
                    _controlPanelRepo.DeleteUserRequirement(data.LicenceSeqid);
                    for (int i = 0; i < data.userReqMappings.Length; i++)
                    {
                        UserReqLicenceMapping userReqMapping = new UserReqLicenceMapping();
                        userReqMapping.UserRequirementID = data.userReqMappings[i].UserRequirementID;
                        userReqMapping.LicenceID = data.LicenceSeqid;
                        userReqMapping.IsActive = data.userReqMappings[i].IsActive;
                        isSuccess = _controlPanelRepo.InsertUserReqLicenceMapping(userReqMapping);
                        if (i != 0 && i != data.userReqMappings.Length)
                        {
                            Requirements += ",";
                        }
                        Requirements += data.userReqMappings[i].RequirementName;
                    }
                }

                if (data.Roleseqid == 0)
                {
                    RoleMasterDetail roleMasterDetail = new RoleMasterDetail();
                    roleMasterDetail.Rolename = "Administrator";
                    roleMasterDetail.HospitalID = data.HospitalID;
                    roleMasterDetail.ClinicID = 0;
                    roleMasterDetail.AllowedDiscount = 0;
                    roleMasterDetail.IsDiscountallowed = null;
                    roleMasterDetail.CreatedByRoleId = 0;
                    roleMasterDetail.IsAdminRole = null;
                    roleMasterDetail.AdminRoleId = 0;
                    roleMasterDetail.MyPatientData = true;
                    roleMasterDetail.AllPatientData = false;
                    roleMasterDetail.AllDoctorData = false;
                    roleMasterDetail.DocumentUpload = false;
                    roleMasterDetail.CreatedDatetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    roleMasterDetail.ModifiedDatetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    roleMasterDetail.CreatedUser = "";
                    roleMasterDetail.ModifiedUser = "";
                    roleMasterDetail.IsActive = data.IsActive;
                    roleid = _controlPanelRepo.CreateNewRole(roleMasterDetail);
                }

                for (int i = 0; i < data.Menugroup.Length; i++)
                {
                    if (data.Roleseqid != 0)
                    {
                        if (i == 0)
                        {
                            _controlPanelRepo.DeleteMenugroup(data.Roleseqid);
                        }
                    }
                    MenuGroupDetail menuGroupDetail = new MenuGroupDetail();
                    menuGroupDetail.G_Roleid = roleid;
                    menuGroupDetail.G_MainMenuid = data.Menugroup[i].G_MainMenuid;
                    menuGroupDetail.G_SubMenuid = data.Menugroup[i].G_SubMenuid;
                    menuGroupDetail.G_IsMainMenu = data.Menugroup[i].G_IsMainMenu;
                    menuGroupDetail.G_Access = data.Menugroup[i].G_Access;
                    menuGroupDetail.G_Add = data.Menugroup[i].G_Add;
                    menuGroupDetail.G_Edit = null;
                    menuGroupDetail.G_Delete = data.Menugroup[i].G_Delete;
                    menuGroupDetail.G_View = data.Menugroup[i].G_View;
                    menuGroupDetail.G_Verify = data.Menugroup[i].G_Verify;
                    menuGroupDetail.G_ModifiedDatetime = DateTime.Now.ToString("yyyy-M-dd HH:mm:ss");
                    menuGroupDetail.G_CreatedUser = null;
                    menuGroupDetail.G_ModifiedUser = null;
                    menuGroupDetail.G_IsActive = true;
                    if (menuGroupDetail.G_Access == false && menuGroupDetail.G_Add == false && menuGroupDetail.G_Delete == false && menuGroupDetail.G_View == false && menuGroupDetail.G_Verify == false)
                    {

                    }
                    else
                    {
                        isSuccess = _controlPanelRepo.InsertMenuGroup(menuGroupDetail);
                    }
                }
                if (data.roleFeaturesMappings.Length > 0)
                {
                    if (data.Roleseqid != 0)
                    {
                        _controlPanelRepo.DeleteRoleFeature(data.Roleseqid);
                    }
                    for (int i = 0; i < data.roleFeaturesMappings.Length; i++)
                    {
                        RoleFeaturesMapping roleFeaturesMapping = new RoleFeaturesMapping();
                        roleFeaturesMapping.FeatureId = data.roleFeaturesMappings[i].FeatureId;
                        roleFeaturesMapping.RoleId = roleid;
                        roleFeaturesMapping.IsActive = data.roleFeaturesMappings[i].IsActive;
                        isSuccess = _controlPanelRepo.InsertRoleFeartureMapping(roleFeaturesMapping);
                    }
                }
                if (data.Roleseqid == 0)
                {
                    Login login = new Login();
                    login.UserName = data.PrimaryUserName;
                    login.Userid = data.EmailID;
                    login.Password = rdnvalue;
                    login.RoleID = roleid;
                    login.DepartmentID = 0;
                    login.SpecialityID = 0;
                    login.UserType = data.UserTypeID;
                    login.HospitalID = data.HospitalID;
                    login.ClinicID = 0;
                    login.ForgotPwdEmail = null;
                    login.ActivationKey = null;
                    login.ModifiedDatetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    login.CreatedUser = "";
                    login.ModifiedUser = "";
                    login.IsActive = true;
                    login.IsPrimaryUser = true;
                    login.LicenceID = data.LicenceSeqid;
                    login.IsTrailUser = true;
                    login.TrailCreateDate = DateTime.Now;
                    login.TrailDays = 60;
                    login.MobileNumber = data.MobileNo;
                    int loginid = _controlPanelRepo.InsertNewLogin(login);
                    if (loginid > 0)
                    {
                        string Terms = _controlPanelRepo.GetTerms();
                        string Privacy = _controlPanelRepo.GetPrivacyPolicy();
                        TermsConditions termsConditions = new TermsConditions();
                        termsConditions.Userid = loginid;
                        termsConditions.TermsandConditions = Terms;
                        termsConditions.PrivacyPolicy = Privacy;
                        termsConditions.IsActive = true;
                        termsConditions.CreatedDttime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        termsConditions.ModifiedDttime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        isSuccess = _controlPanelRepo.InsertNewTerms(termsConditions);
                    }
                    if (isSuccess == true)
                    {
                        List<Config> licenceconfig = _licenceRepo.GetConfigDetails();
                        if (licenceconfig.Count > 0)
                        {
                            string Email = Encrypt_Decrypt.Decrypt(licenceconfig[0].LicenceToEmail.ToString());
                            string sendmail = Encrypt_Decrypt.Decrypt(licenceconfig[0].LicenceFromEmail.ToString());
                            string Password = Encrypt_Decrypt.Decrypt(licenceconfig[0].LicenceFromPwd.ToString());
                            string linksmp = "";
                            linksmp = "";
                            string EmailSubject = "Welcome To Knockdok";
                            linksmp += "Hi " + data.PrimaryUserName + "";
                            linksmp += "<br/>";
                            linksmp += "<br/>";
                            linksmp += "Your Licence has been Activated for Knockdok.We have Activated your licence as per your requirement";
                            linksmp += "<br/>";
                            linksmp += "Please Find your Username and Password below to login.";
                            linksmp += "<br/>";

                            linksmp += "User Name: " + data.EmailID + @"";
                            linksmp += "<br/>";
                            linksmp += "<br/>";
                            linksmp += "Password: " + rdnvalue + @"";
                            linksmp += "<br/>";
                            linksmp += "<br/>";
                            var email = new EMailMessage
                            {
                                From = new MailAddress(sendmail),
                                Recipients = new[] { new MailAddress(data.EmailID) },
                                Subject = EmailSubject,
                                Body = linksmp,
                                IsBodyHtml = true,
                            };
                            bool IsSuccess = await _emailService.SendSimpleEmailAsync(email);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isSuccess;
        }

        [HttpGet("GetMenuGroup")]
        public string GetMenuGroup(long Roleid)
        {
            DataSet ds = new DataSet();
            try
            {
                if (ModelState.IsValid)
                {
                    ds = _controlPanelRepo.GetAllMenuGroup(Roleid);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            finally { }
            return ds.GetXml();
        }


        
        [HttpGet("GetUserRoleFeaturelistbyroleid")]        
            public OTUserRolefeature[] GetUserRoleFeaturelistbyroleid(long UserSeqid)
        {
            List<OTUserRolefeature> lstdoctor = new List<OTUserRolefeature>();
            try
            {              

                lstdoctor = _controlPanelRepo.GetUserRoleFeaturelistbyroleid(UserSeqid);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstdoctor.ToArray();
        }


        

        [HttpGet("GetOTSUserOTInchargeonly")]
        public JsonResult GetOTSUserOTInchargeonly(long HospitalID)
        {
           
            List<OTUserRolefeature> lstResult = new List<OTUserRolefeature>();
            try
            {
                lstResult = _controlPanelRepo.GetOTSUserOTInchargeonly(HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }



        [HttpGet("GetOTSFeaturelistDetails")]       
            public OTSfeaturelist[] GetOTSFeaturelistDetails(string FeatureGroupName)
        {
            List<OTSfeaturelist> lstdoctor = new List<OTSfeaturelist>();
            try
            {

                lstdoctor = _controlPanelRepo.GetOTSFeaturelistDetails(FeatureGroupName);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstdoctor.ToArray();
        }



        [HttpGet("GetOTSRolelists")]        
        public OTSRolelist[] GetOTSRolelists(long HospitalID)
        {
            List<OTSRolelist> lstdoctor = new List<OTSRolelist>();
            try
            {

                lstdoctor = _controlPanelRepo.GetOTSRolelists(HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstdoctor.ToArray();
        }


        [HttpGet("GetIPMUserRoleFeaturelistbyroleid")]
        public OTUserRolefeature[] GetIPMUserRoleFeaturelistbyroleid(long UserSeqid)
        {
            List<OTUserRolefeature> lstdoctor = new List<OTUserRolefeature>();
            try
            {

                lstdoctor = _controlPanelRepo.GetIPMUserRoleFeaturelistbyroleid(UserSeqid);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstdoctor.ToArray();
        }


    }
}
