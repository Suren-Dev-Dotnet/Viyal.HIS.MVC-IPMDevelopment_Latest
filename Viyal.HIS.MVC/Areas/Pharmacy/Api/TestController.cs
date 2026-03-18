using BizLayer.Domain;
using BizLayer.Interface;
using BizLayer.Repo;
using BizLayer.Utilities;
using Dapper;
using DinkToPdf;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.PowerBI.Api.Models;
using Org.BouncyCastle.Cms;
using PharmacyBizLayer.Domain;
using PharmacyBizLayer.Interface;
using Syncfusion.EJ2.Popups;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Net.Mail;
using System.Threading.Tasks;
using Viyal.HIS.Communication.Mail.Model;
using Viyal.HIS.Communication.Mail.Services;
using static System.Net.WebRequestMethods;
using static System.Windows.Forms.AxHost;

namespace Emr_web.Areas.Pharmacy.Api
{
    [Produces("application/json")]
    [Area("Pharmacy")]
    [Route("api/TestApi")]
    [ApiController]
    public class TestController : Controller
    {
        private readonly IDBConnection _dBConnection;
        private readonly IErrorlog _errorlog;
        private readonly ISupplierMasterRepo _supplierMasterRepo;
        private readonly ICountryRepo _ICountryRepo;
        private readonly IStateRepo _IStateRepo;
        private readonly ICityRepo _cityRepo;
        private ILicenceRepo _licenceRepo;
        private IHospitalRepo _hospitalRepo;
        private IConfiguration _configuration;
        private ILoginRepo _loginRepo;
        private IClinicRepo _clinicRepo;
        private IGroupRepo _groupRepo;
        private readonly IEmailService _emailService;


        public TestController(IDBConnection dBConnection, IErrorlog errorlog, ISupplierMasterRepo supplierMasterRepo, ICountryRepo iCountryRepo, IStateRepo iStateRepo, ICityRepo cityRepo, ILicenceRepo licenceRepo, IHospitalRepo hospitalRepo, IConfiguration configuration, ILoginRepo loginRepo, IClinicRepo clinicRepo, IEmailService emailService, IGroupRepo groupRepo)
        {

            _dBConnection = dBConnection;
            _errorlog = errorlog;
            _supplierMasterRepo = supplierMasterRepo;
            _ICountryRepo = iCountryRepo;
            _IStateRepo = iStateRepo;
            _cityRepo = cityRepo;
            _licenceRepo = licenceRepo;
            _hospitalRepo = hospitalRepo;
            _configuration = configuration;
            _loginRepo = loginRepo;
            _clinicRepo = clinicRepo;
            _emailService = emailService;
            _groupRepo = groupRepo;
        }
        [HttpPost("CreateSupplierMaster")]
        public long CreateSupplierMaster([FromBody] SupplierMaster supplierMaster)
        {
            long retvalue = 0;
            List<SupplierMaster> lstResult = new List<SupplierMaster>();
            List<CountryMaster> CountryResult = new List<CountryMaster>();
            List<StateMaster> StateResult = new List<StateMaster>();
            List<CityMaster> CityResult = new List<CityMaster>();


            try
            {
                supplierMaster.CountryName = supplierMaster.CountryName.Trim().ToUpper();
                string Country = supplierMaster.CountryName;
                CountryResult = _supplierMasterRepo.GetCountryByName(Country);

                if (CountryResult.Count == 0)
                {
                    try
                    {
                        TimezoneUtility timezoneUtility = new TimezoneUtility();
                        string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                        if (Timezoneid == "" || Timezoneid == null)
                            Timezoneid = "India Standard Time";
                        CountryMaster countryMaster = new CountryMaster();
                        countryMaster.CountryName = supplierMaster.CountryName;
                        countryMaster.CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                        countryMaster.ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                        countryMaster.Isactive = true;
                        int Result = _ICountryRepo.CreateNewCountry(countryMaster);
                        supplierMaster.PH_Supplier_CountryId = Result;

                    }
                    catch (Exception ex)
                    {
                        _errorlog.WriteErrorLog(ex.ToString());
                    }
                }
                else
                {
                    long CountrySeqId = CountryResult[0].CountrySeqId;
                    supplierMaster.PH_Supplier_CountryId = CountrySeqId;

                }
                supplierMaster.PH_Supplier_State = supplierMaster.PH_Supplier_State.Trim().ToUpper();
                string State = supplierMaster.PH_Supplier_State;
                StateResult = _supplierMasterRepo.GetStateByName(State);
                if (StateResult.Count == 0)
                {
                    try
                    {
                        TimezoneUtility timezoneUtility = new TimezoneUtility();
                        string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                        if (Timezoneid == "" || Timezoneid == null)
                            Timezoneid = "India Standard Time";
                        StateMaster stateMaster = new StateMaster();
                        stateMaster.StateName = supplierMaster.PH_Supplier_State;
                        stateMaster.CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                        stateMaster.ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                        stateMaster.Isactive = true;
                        int result = _IStateRepo.CreateNewState(stateMaster);
                        supplierMaster.PH_Supplier_StateId = result;
                    }

                    catch (Exception ex)
                    {
                        _errorlog.WriteErrorLog(ex.ToString());
                    }
                }
                else
                {
                    long StateSeqID = StateResult[0].StateSeqID;
                    supplierMaster.PH_Supplier_StateId = StateSeqID;

                }

                supplierMaster.CityName = supplierMaster.CityName.Trim().ToUpper();
                string City = supplierMaster.CityName;
                CityResult = _supplierMasterRepo.GetCityByName(City);
                if (CityResult.Count == 0)
                {
                    try
                    {
                        TimezoneUtility timezoneUtility = new TimezoneUtility();
                        string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                        if (Timezoneid == "" || Timezoneid == null)
                        {
                            Timezoneid = "India Standard Time";
                        }
                        CityMaster cityMaster = new CityMaster();
                        cityMaster.CityName = supplierMaster.CityName;
                        cityMaster.CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                        cityMaster.ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                        cityMaster.CreatedUser = HttpContext.Session.GetString("Userseqid");
                        cityMaster.ModifiedUser = HttpContext.Session.GetString("Userseqid");
                        cityMaster.Isactive = true;
                        int result = _cityRepo.CreateNewCity(cityMaster);
                        supplierMaster.PH_Supplier_CityId = result;


                    }
                    catch (Exception ex)
                    {
                        _errorlog.WriteErrorLog(ex.ToString());
                    }

                }
                else
                {
                    long CitySeqID = CityResult[0].CitySeqID;
                    supplierMaster.PH_Supplier_CityId = CitySeqID;

                }
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                supplierMaster.PH_SupplierName = supplierMaster.PH_SupplierName.Trim().ToUpper();
                retvalue = _supplierMasterRepo.CreateSupplierMaster(supplierMaster, Hospitalid);
                //supplierMaster.PH_SupplierID = retvalue;
                //long value = _supplierMasterRepo.CreateContactDetails(supplierMaster);


            }

            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
        }
        [HttpGet("GetSupplierDetails")]
        public List<SupplierMaster> GetSupplierDetails()
        {
            List<SupplierMaster> lstResult = new List<SupplierMaster>();
            try
            {
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _supplierMasterRepo.GetSupplierDetails(Hospitalid);

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        [HttpGet("GetSupplierDetailsBySeqId")]
        public List<SupplierMaster> GetSupplierDetailsBySeqId(long SupplierId)
        {
            List<SupplierMaster> lstResult = new List<SupplierMaster>();
            try
            {

                lstResult = _supplierMasterRepo.GetSupplierDetailsBySeqId(SupplierId);

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        [HttpPost("UpdateSupplierMaster")]
        public long UpdateSupplierMaster([FromBody] SupplierMaster supplierMaster)
        {
            long retvalue = 0;

            List<SupplierMaster> lstResult = new List<SupplierMaster>();
            List<CountryMaster> CountryResult = new List<CountryMaster>();
            List<StateMaster> StateResult = new List<StateMaster>();
            List<CityMaster> CityResult = new List<CityMaster>();


            try
            {
                supplierMaster.CountryName = supplierMaster.CountryName.Trim().ToUpper();
                string Country = supplierMaster.CountryName;
                CountryResult = _supplierMasterRepo.GetCountryByName(Country);

                if (CountryResult.Count == 0)
                {
                    try
                    {
                        TimezoneUtility timezoneUtility = new TimezoneUtility();
                        string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                        if (Timezoneid == "" || Timezoneid == null)
                            Timezoneid = "India Standard Time";
                        CountryMaster countryMaster = new CountryMaster();
                        countryMaster.CountryName = supplierMaster.CountryName;
                        countryMaster.CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                        countryMaster.ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                        countryMaster.Isactive = true;
                        int Result = _ICountryRepo.CreateNewCountry(countryMaster);
                        supplierMaster.PH_Supplier_CountryId = Result;

                    }
                    catch (Exception ex)
                    {
                        _errorlog.WriteErrorLog(ex.ToString());
                    }
                }
                else
                {
                    long CountrySeqId = CountryResult[0].CountrySeqId;
                    supplierMaster.PH_Supplier_CountryId = CountrySeqId;

                }
                supplierMaster.PH_Supplier_State = supplierMaster.PH_Supplier_State.Trim().ToUpper();
                string State = supplierMaster.PH_Supplier_State;
                StateResult = _supplierMasterRepo.GetStateByName(State);
                if (StateResult.Count == 0)
                {
                    try
                    {
                        TimezoneUtility timezoneUtility = new TimezoneUtility();
                        string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                        if (Timezoneid == "" || Timezoneid == null)
                            Timezoneid = "India Standard Time";
                        StateMaster stateMaster = new StateMaster();
                        stateMaster.StateName = supplierMaster.PH_Supplier_State;
                        stateMaster.CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                        stateMaster.ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                        stateMaster.Isactive = true;
                        int result = _IStateRepo.CreateNewState(stateMaster);
                        supplierMaster.PH_Supplier_StateId = result;
                    }

                    catch (Exception ex)
                    {
                        _errorlog.WriteErrorLog(ex.ToString());
                    }
                }
                else
                {
                    long StateSeqID = StateResult[0].StateSeqID;
                    supplierMaster.PH_Supplier_StateId = StateSeqID;

                }

                supplierMaster.CityName = supplierMaster.CityName.Trim().ToUpper();
                string City = supplierMaster.CityName;
                CityResult = _supplierMasterRepo.GetCityByName(City);
                if (CityResult.Count == 0)
                {
                    try
                    {
                        TimezoneUtility timezoneUtility = new TimezoneUtility();
                        string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                        if (Timezoneid == "" || Timezoneid == null)
                        {
                            Timezoneid = "India Standard Time";
                        }

                        CityMaster cityMaster = new CityMaster();
                        cityMaster.CityName = supplierMaster.CityName;
                        cityMaster.CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                        cityMaster.ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                        cityMaster.CreatedUser = HttpContext.Session.GetString("Userseqid");
                        cityMaster.ModifiedUser = HttpContext.Session.GetString("Userseqid");
                        cityMaster.Isactive = true;
                        int result = _cityRepo.CreateNewCity(cityMaster);
                        supplierMaster.PH_Supplier_CityId = result;

                    }
                    catch (Exception ex)
                    {
                        _errorlog.WriteErrorLog(ex.ToString());
                    }

                }
                else
                {
                    long CitySeqID = CityResult[0].CitySeqID;
                    supplierMaster.PH_Supplier_CityId = CitySeqID;

                }
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                supplierMaster.PH_SupplierName = supplierMaster.PH_SupplierName.Trim().ToUpper();
                retvalue = _supplierMasterRepo.UpdateSupplierMaster(supplierMaster, Hospitalid);

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
        }
        [HttpPost("CreateContactDetails")]
        public long CreateContactDetails(SupplierMaster supplierMaster)
        {
            long retvalue = 0;
            try
            {
                retvalue = _supplierMasterRepo.CreateContactDetails(supplierMaster);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return retvalue;
        }
        [HttpGet("GetSupplierContactDetails")]
        public List<SupplierMaster> GetSupplierContactDetails(long SupplierId)
        {
            List<SupplierMaster> lstresult = new List<SupplierMaster>();

            try
            {
                lstresult = _supplierMasterRepo.GetSupplierContactDetails(SupplierId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());

            }
            return lstresult;
        }
        [HttpGet("GetSupplierContactDetailsById")]
        public List<SupplierMaster> GetSupplierContactDetailsById(long PH_ContactDetailId)
        {
            List<SupplierMaster> lstresult = new List<SupplierMaster>();

            try
            {
                lstresult = _supplierMasterRepo.GetSupplierContactDetailsById(PH_ContactDetailId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());

            }
            return lstresult;
        }
        [HttpPost("UpdateContactDetails")]
        public long UpdateContactDetails(SupplierMaster supplierMaster)
        {
            long retvalue = 0;
            try
            {
                retvalue = _supplierMasterRepo.UpdateContactDetails(supplierMaster);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return retvalue;
        }
        [HttpPost("DeletSupplierDetail")]

        public int DeletSupplierDetail(long PH_SupplierID)
        {
            int retValue = 0;
            try
            {
                retValue = _supplierMasterRepo.DeletSupplierDetail(PH_SupplierID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return retValue;
        }
        [HttpPost("DeletContactDetail")]
        public int DeletContactDetail(long PH_ContactDetailId)
        {
            int retValue = 0;
            try
            {
                retValue = _supplierMasterRepo.DeletContactDetail(PH_ContactDetailId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return retValue;
        }
        [HttpGet("SearchSupplierBySupplierName")]
        public List<SupplierMaster> SearchSupplierBySupplierName(string? Search)
        {
            List<SupplierMaster> lstresult = new List<SupplierMaster>();

            try
            {
                if (Search == null)
                {
                    Search = "";
                }
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstresult = _supplierMasterRepo.SearchSupplierBySupplierName(Search, Hospitalid);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());

            }
            return lstresult;
        }

        #region Habib
        [HttpGet("IsSupplierExists")]
        public bool IsSupplierExists(string? SupplierName, string? CityName, string? GstNo, string? Address1,string? Address2,long SupplierId)
        {
            bool result = false;
            List<SupplierMaster> lstSupplier = new List<SupplierMaster>();
            try
            {
                if (Address1 == null)
                {
                    Address1 = "";
                }
                if (Address2 == null)
                {
                    Address2 = "";
                }
                lstSupplier = _supplierMasterRepo.IsSupplierExists(SupplierName, CityName, GstNo,Address1,Address2,SupplierId);
                if (lstSupplier.Count > 0)
                {
                    result = true;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog("IsSupplierExists " + ex.ToString());
            }

            return result;
        }
        #endregion
        [HttpPost("GenerateOtpforSupplierMaster")]
        public long GenerateOtpforSupplierMaster([FromBody] SupplierMaster supplierMaster)
        {
            //List<SupplierMaster> retValue = new List<SupplierMaster>();
            long retValue = 0;
            bool isActive = true;
            string Timezoneid = HttpContext.Session.GetString("TimezoneID");
            if (Timezoneid == "" || Timezoneid == null)
                Timezoneid = "India Standard Time";
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            try
            {
                int UserId = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));
                string CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                SupplierOtpInfo supplierOtpInfo = new SupplierOtpInfo
                {
                    Otp = supplierMaster.OTP,
                    CreatedBy = UserId,
                    CreatedDateTime = CreatedDatetime,
                    HospitalId = HospitalID,
                    IsActive = isActive
                };
                SupplierMaster SupplierInfo = new SupplierMaster
                {
                    OTP=supplierMaster.OTP,
                    Type= supplierMaster.Type,
                    ButtonType= supplierMaster.ButtonType,
                    PH_SupplierID= supplierMaster.PH_SupplierID,
                    PH_SupplierName= supplierMaster.PH_SupplierName,
                    PH_Supplier_Address1= supplierMaster.PH_Supplier_Address1,
                    PH_Supplier_Address2= supplierMaster.PH_Supplier_Address2,
                    PH_Supplier_State= supplierMaster.PH_Supplier_State,
                    PH_Supplier_Office_Contact1= supplierMaster.PH_Supplier_Office_Contact1,
                    PH_Supplier_Office_Contact2= supplierMaster.PH_Supplier_Office_Contact2,
                    PH_Supplier_EmailId= supplierMaster.PH_Supplier_EmailId,
                    PH_Supplier_GSTRegNo= supplierMaster.PH_Supplier_GSTRegNo,
                    PH_Supplier_Url= supplierMaster.PH_Supplier_Url,
                    CountryName= supplierMaster.CountryName,
                    CityName= supplierMaster.CityName
                };
                if (supplierMaster.Type == "Resend")
                {
                    int ExistsOtp = _supplierMasterRepo.CheckSupplierMasterOTPExists(supplierOtpInfo);
                    if (ExistsOtp > 0)
                    {
                        CreateEmailforSupplierOtpGeneration(SupplierInfo,ExistsOtp);
                    }
                    else
                    {
                        CreateEmailforSupplierOtpGeneration(SupplierInfo,supplierMaster.OTP);
                        retValue = _supplierMasterRepo.GenerateOtpforSupplierMaster(supplierOtpInfo);
                    }
                }
                else
                {
                    CreateEmailforSupplierOtpGeneration(SupplierInfo, supplierMaster.OTP);
                    retValue = _supplierMasterRepo.GenerateOtpforSupplierMaster(supplierOtpInfo);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }

        private async Task<IActionResult> CreateEmailforSupplierOtpGeneration(SupplierMaster supplierMaster, long OTP)
        {
            List<Patient> lstPatient = new List<Patient>();
            List<HospitalMaster> lst = new List<HospitalMaster>();
            List<ClinicMaster> Cliniclst = new List<ClinicMaster>();
            List<GroupMaster> Grouplst = new List<GroupMaster>();
            List<SupplierMaster> supplierDtls = new List<SupplierMaster>();
            List<SupplierMaster> lstResult = new List<SupplierMaster>();
            List<string> lstUpdatedFields = new List<string>();

            try
            {
                List<Config> licenceconfig = _licenceRepo.GetConfigDetails();
                string Email = Encrypt_Decrypt.Decrypt(licenceconfig[0].LicenceToEmail.ToString());
                string sendmail = Encrypt_Decrypt.Decrypt(licenceconfig[0].LicenceFromEmail.ToString());
                string Password = Encrypt_Decrypt.Decrypt(licenceconfig[0].LicenceFromPwd.ToString());
                string urlpath = _configuration.GetSection("ConnectionStrings").GetSection("PdfReportPath").Value;
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                long Clincid = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
                int UserID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));
                lst = _hospitalRepo.GetHospitalDetails(Hospitalid);
                string CurrentDatetime = "";
                List<Login> logins = new List<Login>();
                logins = _loginRepo.GetUserDetailsByID(UserID, CurrentDatetime);
                
                string html = HttpContext.Session.GetString("html");

                var globalSettings = new GlobalSettings
                {
                    ColorMode = DinkToPdf.ColorMode.Color,
                    Orientation = Orientation.Portrait,
                    PaperSize = PaperKind.A4,
                    Margins = new MarginSettings { Top = 10, Right = 12, Left = 12 }
                };
                var objectSettings = new ObjectSettings
                {
                    PagesCount = true,
                    HtmlContent = html,
                    //Page = "https://code-maze.com/", //USE THIS PROPERTY TO GENERATE PDF CONTENT FROM AN HTML PAGE
                    WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = Path.Combine(Directory.GetCurrentDirectory(), "assets", "styles.css") },
                    HeaderSettings = { FontName = "Calibri (Body)" },
                    FooterSettings = { FontName = "Calibri (Body)" }
                };

                var pdf = new HtmlToPdfDocument()
                {
                    GlobalSettings = globalSettings,
                    Objects = { objectSettings }


                };
                long PatSeqID = 0;
                string EmailTitle = "";
                string Title = "";
                string FirstName = "";
                string LastName = "";
                string PatientEmail = "";
                string emailSubject = "";
                string linksmp = "";
                string ClinicMail = "";
                string ClinicPassword = "";
                string SecondaryMail = "";
                //string[] paths = [] ;
                string[] paths;
                string content = "";
                string otp = Convert.ToString(OTP);
                Cliniclst = _clinicRepo.GetClinicDetails(Hospitalid, Clincid);
                ClinicMail = Cliniclst[0].PrimaryEmailAddress;
                SecondaryMail=Cliniclst[0].SecondaryEmailAddress;

                supplierDtls = _supplierMasterRepo.GetSupplierDetailsBySeqId(supplierMaster.PH_SupplierID);
                if (supplierMaster.ButtonType == "SaveSupplier")
                {
                    EmailTitle = "OTP For Adding Supplier";
                    emailSubject = "Reg:OTP For Adding Supplier";
                    content = "<p>The user <User Name> has requested to add a new supplier to the Supplier Master List. If you would like to authorize this action, please share the OTP for verification.</p></br><p>The OTP is valid for 30 minutes only. The user has to resubmit if the OTP expires.</p></br><p>OTP is <####>.</p>";
                    content = content.Replace("<User Name>", Encrypt_Decrypt.Decrypt(logins[0].UserName));
                    content = content.Replace("<####>", otp);
                    linksmp = content;
                }
                else if(supplierMaster.ButtonType == "UpdateSupplier")
                {
                    if (supplierDtls[0].PH_SupplierName!=supplierMaster.PH_SupplierName)
                    {
                        lstUpdatedFields.Add("Supplier Name");
                    }
                    if (supplierDtls[0].PH_Supplier_Address1 != supplierMaster.PH_Supplier_Address1)
                    {
                        lstUpdatedFields.Add("Address1");
                    }
                    if (supplierDtls[0].PH_Supplier_Address2 != supplierMaster.PH_Supplier_Address2)
                    {
                        lstUpdatedFields.Add("Address2");
                    }
                    if (supplierDtls[0].CityName != supplierMaster.CityName)
                    {
                        lstUpdatedFields.Add("City");
                    }
                    if (supplierDtls[0].StateName != supplierMaster.PH_Supplier_State)
                    {
                        lstUpdatedFields.Add("State");
                    }
                    if (supplierDtls[0].CountryName != supplierMaster.CountryName)
                    {
                        lstUpdatedFields.Add("Country");
                    }
                    if (supplierDtls[0].PH_Supplier_Office_Contact1 != supplierMaster.PH_Supplier_Office_Contact1)
                    {
                        lstUpdatedFields.Add("Telephone No1");
                    }
                    if (supplierDtls[0].PH_Supplier_Office_Contact2 != supplierMaster.PH_Supplier_Office_Contact2)
                    {
                        lstUpdatedFields.Add("Telephone No2");
                    }
                    if (supplierDtls[0].PH_Supplier_EmailId != supplierMaster.PH_Supplier_EmailId)
                    {
                        lstUpdatedFields.Add("Email Id");
                    }
                    if (supplierDtls[0].PH_Supplier_GSTRegNo!=supplierMaster.PH_Supplier_GSTRegNo)
                    {
                        lstUpdatedFields.Add("Supplier GST Regn No");
                    }
                    if (supplierDtls[0].PH_Supplier_Url != supplierMaster.PH_Supplier_Url)
                    {
                        lstUpdatedFields.Add("Url");
                    }
                    //lstResult.AddRange(lstUpdatedFields);
                    var updated = "";
                    EmailTitle = "OTP For Updating Supplier";
                    emailSubject = "Reg:OTP For Updating Supplier";
                    content = "<p>A request has been made by <User Name> to update the following field(s): [Changed field name] under <Supplier Name> in the Supplier Master List.</p></br><p>If you approve of this update, please provide the OTP for verification.</p></br><p>The OTP is valid for 30 minutes only. The user has to resubmit if the OTP expires.</p></br><p>OTP is <####>.";
                    content = content.Replace("<User Name>", Encrypt_Decrypt.Decrypt(logins[0].UserName));
                    if(lstUpdatedFields.Count > 0)
                    {
                        for(int i = 0;i < lstUpdatedFields.Count; i++)
                        {
                            updated = updated + lstUpdatedFields[i];
                            if (i!=lstUpdatedFields.Count-1)
                            {
                                updated = updated + ", ";
                            }
                        }
                    }
                    else
                    {
                        
                    }
                    content = content.Replace("[Changed field name]", updated);
                    content = content.Replace("<Supplier Name>", supplierDtls[0].PH_SupplierName);
                    content = content.Replace("<####>", otp);
                    linksmp = content;
                }
                else if(supplierMaster.ButtonType == "DeleteSupplier")
                {
                    EmailTitle = "OTP For Deleting Supplier";
                    emailSubject = "Reg:OTP For Deleting Supplier";
                    content = "<p>The user <User Name> has requested to delete <Supplier Name> from the Supplier Master List. If you would like to authorize this action, please share the OTP for verification.</p></br><p>The OTP is valid for 30 minutes only. The user has to resubmit if the OTP expires.</p></br><p>OTP is <####>.<p>";
                    content = content.Replace("<User Name>", Encrypt_Decrypt.Decrypt(logins[0].UserName));
                    content = content.Replace("<Supplier Name>", supplierDtls[0].PH_SupplierName);
                    content = content.Replace("<####>", otp);
                    linksmp = content;
                }

                //var email = new EMailMessage();
                //string[] separateEmailIds = ClinicMail.Split(',');
                //for (int i = 0; i < separateEmailIds.Length; i++)
                //{
                //    email.From = new MailAddress(sendmail);
                //    email.Recipients = new[] { new MailAddress(separateEmailIds[i].Trim()) };
                //    email.Subject = emailSubject;
                //    email.Body = linksmp;
                //    email.IsBodyHtml = true;
                //    bool IsSuccess = await _emailService.SendSimpleEmailAsync(email);
                //}

                var email = new EMailMessage
                {
                    From = new MailAddress(sendmail),
                    cc = !string.IsNullOrEmpty(SecondaryMail) ? new[] { new MailAddress(SecondaryMail) } : Array.Empty<MailAddress>(), // Use empty array instead of null
                    Recipients = new[] { new MailAddress(ClinicMail) },
                    Subject = emailSubject,
                    Body = linksmp,
                    IsBodyHtml = true,
                };
                bool IsSuccess = await _emailService.SendSimpleEmailAsync(email);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new { ret = "Success" });

        }
        [HttpGet("SubmitSupplierMasterOTP")]
        public long SubmitSupplierMasterOTP(int OTP)
        {
            string Timezoneid = HttpContext.Session.GetString("TimezoneID");
            if (Timezoneid == "" || Timezoneid == null)
                Timezoneid = "India Standard Time";
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            long result = 0;
            try
            {
                int UserId = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));
                string CurrentDatetime = timezoneUtility.Gettimezone(Timezoneid);
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                SupplierOtpInfo supplierOtpInfo = new SupplierOtpInfo
                {
                    Otp = OTP,
                    CreatedBy = UserId,
                    CreatedDateTime = CurrentDatetime,
                    HospitalId = HospitalID
                };
                result = _supplierMasterRepo.ValidateSupplierOTP(supplierOtpInfo);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return result;
        }

        [HttpPost("GetClinicMailID")]
        public List<ClinicMaster> GetClinicMailID()
        {
            List<ClinicMaster> Cliniclst = new List<ClinicMaster>();
            long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            long Clincid = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));            
            try
            {
                Cliniclst = _clinicRepo.GetClinicDetails(Hospitalid, Clincid);
                //ClinicMail = Cliniclst[0].EmailAddress;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Cliniclst;
        }
    }
}
