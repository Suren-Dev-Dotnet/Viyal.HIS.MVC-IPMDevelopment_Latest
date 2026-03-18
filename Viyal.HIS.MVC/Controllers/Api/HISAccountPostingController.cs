using BizLayer.Domain;
using BizLayer.Interface;
using BizLayer.Repo;
using Emr_web.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Emr_web.Controllers.Api
{
    [Route("api/HISAccountPosting")]
    [ApiController]
    public class HISAccountPostingController : Controller
    {
        private readonly IErrorlog _errorlog;
        private readonly IPatientRepo _patientRepo;
        private readonly IDoctorPaymentRepo _doctorPaymentRepo;
        private readonly IHospitalRepo _hospitalRepo;
        private readonly IHISAccountPostingRepo _hISAccountPostingRepo;
        private readonly IConfiguration _configuration;
        private readonly IFinalBillRepo _finalBillRepo;
        private readonly IUserRoleRepo _userRoleRepo;
        public HISAccountPostingController(IErrorlog errorlog, IPatientRepo patientRepo, IDoctorPaymentRepo doctorPaymentRepo, 
            IHospitalRepo hospitalRepo, IHISAccountPostingRepo hISAccountPostingRepo, IConfiguration configuration, IFinalBillRepo finalBillRepo, IUserRoleRepo userRoleRepo)
        {
            _errorlog = errorlog;
            _patientRepo = patientRepo;
            _doctorPaymentRepo = doctorPaymentRepo;
            _hospitalRepo = hospitalRepo;
            _hISAccountPostingRepo = hISAccountPostingRepo;
            _configuration = configuration;
            _finalBillRepo = finalBillRepo;
            _userRoleRepo = userRoleRepo;
        }
        [HttpGet("GetOPAccountPostingByDate")]
        public JsonResult GetOPAccountPostingByDate(string FromDate, string ToDate)
        {
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<OPAccountPosting> lstOpAccountPosting = new List<OPAccountPosting>();
            DateTime ExDate = DateTime.Now;
            DateTime StDate = GetDataformat(FromDate, ExDate);
            FromDate = StDate.ToString("yyyy-MM-dd 00:00:00");
            StDate = GetDataformat(ToDate, ExDate);
            ToDate = StDate.ToString("yyyy-MM-dd 23:59:59");
            try
            {
                lstOpAccountPosting = _hISAccountPostingRepo.GetOPAccountPostingByDate(FromDate, ToDate, HospitalId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstOpAccountPosting);
        }
        [HttpGet("GetIPAccountPostingByDate")]
        public JsonResult GetIPAccountPostingByDate(string FromDate, string ToDate)
        {
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<IPAccountPosting> lstOpAccountPosting = new List<IPAccountPosting>();
            DateTime ExDate = DateTime.Now;
            DateTime StDate = GetDataformat(FromDate, ExDate);
            FromDate = StDate.ToString("yyyy-MM-dd 00:00:00");
            StDate = GetDataformat(ToDate, ExDate);
            ToDate = StDate.ToString("yyyy-MM-dd 23:59:59");
            try
            {
                lstOpAccountPosting = _hISAccountPostingRepo.GetIPAccountPostingByDate(FromDate, ToDate, HospitalId,0);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstOpAccountPosting);
        }
        [HttpPost("CreateSalesLedger")]
        public long CreateSalesLedger([FromBody] OPAccountPosting oPAccountPosting)
        {
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            long retvalue = 0;
            try
            {
                string Date = "";

                string FileName = "";
                if (oPAccountPosting.TRANS_DATE != "")
                {
                    string[] Datesplit = oPAccountPosting.TRANS_DATE.Split('/');
                    Date = Datesplit[2].ToString() + Datesplit[1].ToString() + Datesplit[0].ToString();
                    FileName = "OP-" + Datesplit[0].ToString() + Datesplit[1].ToString() + Datesplit[2].ToString();
                }
                string XMLs = _hISAccountPostingRepo.GetTallyXmlByName("OPTALLYPOSTING", HospitalId);
                string Vouchernumber = MasterOriginal_BIASED(2);
               

                string ReplaceXMl = XMLs.Replace("Datevalue", Date.ToString());

                decimal OPIncom = oPAccountPosting.TotalAmount - oPAccountPosting.DoctorAmt;
                ReplaceXMl = ReplaceXMl.Replace("INCOMEFROMOPDvalue", OPIncom.ToString());

                ReplaceXMl = ReplaceXMl.Replace("VoucherNumberValue", Vouchernumber);
                ReplaceXMl = ReplaceXMl.Replace("DOCTORSFEESOPSCANvalue", oPAccountPosting.DoctorAmt.ToString());

                ReplaceXMl = ReplaceXMl.Replace("FREETREATMENTOPDvalue", "-" + oPAccountPosting.Discount);

                ReplaceXMl = ReplaceXMl.Replace("CashValue", "-" + oPAccountPosting.ReceviedAmt.ToString());

                XmlDocument xd = new XmlDocument();
                xd.LoadXml(ReplaceXMl);

                string Dir = _configuration.GetConnectionString("PharmacyAccountDir");
                Dir = Dir + FileName + ".xml";
                xd.Save(Dir);
                retvalue = 1;
            }
            catch (Exception ex)
            {
                retvalue = 0;
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
        }
        [HttpPost("CreateIPSalesLedger")]
        public long CreateIPSalesLedger([FromBody] IPAccountPosting iPAccountPosting)
        {
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            long retvalue = 0;
            try
            {
                string Date = "";

                string FileName = "";
                if (iPAccountPosting.TRANS_DATE != "")
                {
                    string[] Datesplit = iPAccountPosting.TRANS_DATE.Split('/');
                    Date = Datesplit[2].ToString() + Datesplit[1].ToString() + Datesplit[0].ToString();
                    FileName = "IP-" + Datesplit[0].ToString() + Datesplit[1].ToString() + Datesplit[2].ToString();
                }
                string XMLs = _hISAccountPostingRepo.GetTallyXmlByName("IPTALLYPOSTING", HospitalId);
                string Vouchernumber = MasterOriginal_BIASED(2);


                string ReplaceXMl = XMLs.Replace("Datevalue", Date.ToString());

                decimal IPIncom = iPAccountPosting.IPBillAmount - iPAccountPosting.DoctorAmt;
               // ReplaceXMl = ReplaceXMl.Replace("INCOMEFROMOPDvalue", OPIncom.ToString());

                 ReplaceXMl = ReplaceXMl.Replace("VoucherNumberValue", Vouchernumber);
                ReplaceXMl = ReplaceXMl.Replace("ADVANCEFROMPATIENTSvalue", iPAccountPosting.AdvanceAmt.ToString());

                ReplaceXMl = ReplaceXMl.Replace("DOCTORSFEESIP", iPAccountPosting.DoctorAmt.ToString());

                ReplaceXMl = ReplaceXMl.Replace("INCOMEFROMIP", IPIncom.ToString());
                ReplaceXMl = ReplaceXMl.Replace("ADVANCEADJUSMENTPATIENTS", "-" + iPAccountPosting.AdvanceAdjusted.ToString());
                decimal CashValue = iPAccountPosting.IPReceviedAmt + iPAccountPosting.AdvanceAmt;
                CashValue = CashValue - iPAccountPosting.RefundAmt;
                ReplaceXMl = ReplaceXMl.Replace("FREETREATMENTIP", "-" + iPAccountPosting.Discount);
                ReplaceXMl = ReplaceXMl.Replace("CashValue", "-" + CashValue.ToString());
                ReplaceXMl = ReplaceXMl.Replace("ONGCAMT", "-" + iPAccountPosting.CompanyBill);//
                ReplaceXMl = ReplaceXMl.Replace("RefundValue", "-" + iPAccountPosting.RefundAmt.ToString());

                //decimal CardAmout = iPAccountPosting.DebitCard + iPAccountPosting.CreditCard;

                //ReplaceXMl = ReplaceXMl.Replace("CRDAMT", "-" + CardAmout);
                //ReplaceXMl = ReplaceXMl.Replace("CRDTAX", "0");
                //ReplaceXMl = ReplaceXMl.Replace("ChequeValue", "-" + iPAccountPosting.Cheque.ToString());
                XmlDocument xd = new XmlDocument();
                xd.LoadXml(ReplaceXMl);

                string Dir = _configuration.GetConnectionString("PharmacyAccountDir");
                Dir = Dir + FileName + ".xml";
                xd.Save(Dir);
                retvalue = 1;
            }
            catch (Exception ex)
            {
                retvalue = 0;
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
        }
        public static DateTime GetDataformat(string DateValue, DateTime date)
        {
            string sysFormat = CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern;
            try
            {
                if (DateValue != null || DateValue != "")
                {
                    IFormatProvider cultureDDMMYYYY = new CultureInfo("fr-Fr", true);
                    IFormatProvider cultureMMDDYYYY = new CultureInfo("en-US", true);
                    DateTime currentDate = DateTime.Now;
                    IFormatProvider culture = cultureDDMMYYYY;
                    DateTime.TryParse(DateValue, culture, DateTimeStyles.NoCurrentDateDefault, out date);
                }
            }
            catch (Exception ex)
            {


            }
            return date;
        }
        public static string MasterOriginal_BIASED(int size)
        {
            char[] chars =
                "1234567890".ToCharArray();
            byte[] data = new byte[size];
            using (RNGCryptoServiceProvider crypto = new RNGCryptoServiceProvider())
            {
                crypto.GetBytes(data);
            }
            StringBuilder result = new StringBuilder(size);
            foreach (byte b in data)
            {
                result.Append(chars[b % (chars.Length)]);
            }
            return result.ToString();
        }
        [HttpGet("GetIPSummaryCollection")]
        public JsonResult GetIPSummaryCollection(string FromDate, string ToDate,long ClinicID,long UserID)
        {
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<IPAccountPosting> lstIPAccountPosting = new List<IPAccountPosting>();
            DateTime ExDate = DateTime.Now;
            DateTime StDate = GetDataformat(FromDate, ExDate);
            FromDate = StDate.ToString("yyyy-MM-dd 00:00:00");
            StDate = GetDataformat(ToDate, ExDate);
            ToDate = StDate.ToString("yyyy-MM-dd 23:59:59");
            List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");// add userseqid ticket no 225
            long RoleID = Convert.ToInt64(HttpContext.Session.GetString("Roleid"));
            bool isFeaturesExists = _userRoleRepo.GetFeaturesByFeatureName(RoleID, "Order", "View All Clinic Report");
            if (!isFeaturesExists)
                ClinicID = logins[0].ClinicID;
            try
            {
                if (ClinicID > 0)
                    lstIPAccountPosting = _hISAccountPostingRepo.GetIPAccountPostingByDateByClinicID(FromDate, ToDate, HospitalId, ClinicID, UserID);
                else
                    lstIPAccountPosting = _hISAccountPostingRepo.GetIPAccountPostingByDate(FromDate, ToDate, HospitalId, UserID);
                if (lstIPAccountPosting.Count > 0)
                {
                    IPAccountPosting accountPosting = new IPAccountPosting()
                    {
                        IPBillAmount = lstIPAccountPosting.Sum(x => x.IPBillAmount),
                        Discount = lstIPAccountPosting.Sum(x => x.Discount),
                        AdvanceAmt = lstIPAccountPosting.Sum(x => x.AdvanceAmt),
                        AdvanceAdjusted = lstIPAccountPosting.Sum(x => x.AdvanceAdjusted),
                        //IPReceviedAmt = lstIPAccountPosting.Sum(x => x.IPReceviedAmt),
                        //IPInsReceviedAmt = lstIPAccountPosting.Sum(x => x.IPInsReceviedAmt),
                        RefundAmt = lstIPAccountPosting.Sum(x => x.RefundAmt),
                        DueAmt = lstIPAccountPosting.Sum(x => x.DueAmt),
                        IPReceviedAmt = lstIPAccountPosting.Sum(x => x.IPReceviedAmt) + lstIPAccountPosting.Sum(x => x.IPInsReceviedAmt)
                    };
                    lstIPAccountPosting.Clear();
                    lstIPAccountPosting.Add(accountPosting);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstIPAccountPosting);
        }
        [HttpGet("GetIPFinalBillCollectionByHospital")]
        public JsonResult GetIPFinalBillCollectionByHospital(string FromDate, string ToDate,int UserID, long ClinicID)
        {
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<IPCollectionInfo> IPCollectionReport = new List<IPCollectionInfo>();
            DateTime ExDate = DateTime.Now;
            DateTime StDate = GetDataformat(FromDate, ExDate);
            FromDate = StDate.ToString("yyyy-MM-dd 00:00:00");
            StDate = GetDataformat(ToDate, ExDate);
            ToDate = StDate.ToString("yyyy-MM-dd 23:59:59");
            List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");// add userseqid ticket no 225
            long RoleID = Convert.ToInt64(HttpContext.Session.GetString("Roleid"));
            bool isFeaturesExists = _userRoleRepo.GetFeaturesByFeatureName(RoleID, "Order", "View All Clinic Report");
            if (!isFeaturesExists)
                ClinicID = logins[0].ClinicID;
            try
            {
                if (ClinicID > 0)
                    IPCollectionReport = _hISAccountPostingRepo.GetIPFinalBillCollectionByClinicID(FromDate, ToDate, HospitalId, UserID, ClinicID);
                else
                    IPCollectionReport = _hISAccountPostingRepo.GetIPFinalBillCollectionByHospital(FromDate, ToDate, HospitalId, UserID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(IPCollectionReport);
        }
        [HttpGet("GetAdvanceCollectionByHospitalAndUser")]
        public JsonResult GetAdvanceCollectionByHospitalAndUser(string FromDate, string ToDate, int UserID, long ClinicID)
        {
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<IPAdvanceCollectionInfo> lstIPAdvance = new List<IPAdvanceCollectionInfo>();
            DateTime ExDate = DateTime.Now;
            DateTime StDate = GetDataformat(FromDate, ExDate);
            FromDate = StDate.ToString("yyyy-MM-dd 00:00:00");
            StDate = GetDataformat(ToDate, ExDate);
            ToDate = StDate.ToString("yyyy-MM-dd 23:59:59");
            List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");// add userseqid ticket no 225
            long RoleID = Convert.ToInt64(HttpContext.Session.GetString("Roleid"));
            bool isFeaturesExists = _userRoleRepo.GetFeaturesByFeatureName(RoleID, "Order", "View All Clinic Report");
            if (!isFeaturesExists)
                ClinicID = logins[0].ClinicID;
            try
            {
                if (ClinicID > 0)
                    lstIPAdvance = _hISAccountPostingRepo.GetAdvanceCollectionByHospitalAndUserAndClinicID(FromDate, ToDate, HospitalId, UserID, ClinicID);
                else
                    lstIPAdvance = _hISAccountPostingRepo.GetAdvanceCollectionByHospitalAndUser(FromDate, ToDate, HospitalId, UserID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstIPAdvance);
        }
        [HttpGet("GetIPRefundByHospitalAndUser")]
        public JsonResult GetIPRefundByHospitalAndUser(string FromDate, string ToDate, int UserID, long ClinicID)
        {
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<RefundCollectionInfo> lstIPRefund = new List<RefundCollectionInfo>();
            DateTime ExDate = DateTime.Now;
            DateTime StDate = GetDataformat(FromDate, ExDate);
            FromDate = StDate.ToString("yyyy-MM-dd 00:00:00");
            StDate = GetDataformat(ToDate, ExDate);
            ToDate = StDate.ToString("yyyy-MM-dd 23:59:59");
            List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");// add userseqid ticket no 225
            long RoleID = Convert.ToInt64(HttpContext.Session.GetString("Roleid"));
            bool isFeaturesExists = _userRoleRepo.GetFeaturesByFeatureName(RoleID, "Order", "View All Clinic Report");
            if (!isFeaturesExists)
                ClinicID = logins[0].ClinicID;
            try
            {
                if(ClinicID>0)
                    lstIPRefund = _hISAccountPostingRepo.GetIPRefundByHospitalAndUserAndClinicID(FromDate, ToDate, HospitalId, UserID,ClinicID);
                else
                   lstIPRefund = _hISAccountPostingRepo.GetIPRefundByHospitalAndUser(FromDate, ToDate, HospitalId, UserID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstIPRefund);
        }
        [HttpGet("GetIPDueByHospitalAndUser")]
        public JsonResult GetIPDueByHospitalAndUser(string FromDate, string ToDate, int UserID, long ClinicID)
        {

            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<DueHeader> lstIPDueCollection = new List<DueHeader>();
            DateTime ExDate = DateTime.Now;
            DateTime StDate = GetDataformat(FromDate, ExDate);
            FromDate = StDate.ToString("yyyy-MM-dd 00:00:00");
            StDate = GetDataformat(ToDate, ExDate);
            ToDate = StDate.ToString("yyyy-MM-dd 23:59:59");
            List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");// add userseqid ticket no 225
            long RoleID = Convert.ToInt64(HttpContext.Session.GetString("Roleid"));
            bool isFeaturesExists = _userRoleRepo.GetFeaturesByFeatureName(RoleID, "Order", "View All Clinic Report");
            if (!isFeaturesExists)
                ClinicID = logins[0].ClinicID;
            try
            {
                if(ClinicID>0)
                    lstIPDueCollection = _hISAccountPostingRepo.GetIPDueByHospitalAndUserAndClinicID(FromDate, ToDate, HospitalId, UserID,ClinicID);
                else
                   lstIPDueCollection = _hISAccountPostingRepo.GetIPDueByHospitalAndUser(FromDate, ToDate, HospitalId, UserID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstIPDueCollection);
        }
        [HttpGet("GetIPPrintDetailsByDate")]
        public JsonResult GetIPPrintDetailsByDate(string FromDate, string ToDate, int UserID,long ClinicID)
        {
            List<IPCollectionInfo> IPCollectionReport = new List<IPCollectionInfo>();
            List<IPAdvanceCollectionInfo> lstIPAdvance = new List<IPAdvanceCollectionInfo>();
            List<RefundCollectionInfo> lstIPRefund = new List<RefundCollectionInfo>();
            List<DueHeader> lstIPDueCollection = new List<DueHeader>();
            List<HospitalMaster> lstHospital = new List<HospitalMaster>();
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            DateTime ExDate = DateTime.Now;
            DateTime StDate = GetDataformat(FromDate, ExDate);
            FromDate = StDate.ToString("yyyy-MM-dd 00:00:00");
            StDate = GetDataformat(ToDate, ExDate);
            ToDate = StDate.ToString("yyyy-MM-dd 23:59:59");
            List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");// add userseqid ticket no 225
            long RoleID = Convert.ToInt64(HttpContext.Session.GetString("Roleid"));
            bool isFeaturesExists = _userRoleRepo.GetFeaturesByFeatureName(RoleID, "Order", "View All Clinic Report");

            if (!isFeaturesExists)
                ClinicID = logins[0].ClinicID;
            try
            {
                if (ClinicID > 0)
                {
                    IPCollectionReport = _hISAccountPostingRepo.GetIPFinalBillCollectionByClinicID(FromDate, ToDate, HospitalId, UserID, ClinicID);
                    lstIPAdvance = _hISAccountPostingRepo.GetAdvanceCollectionByHospitalAndUserAndClinicID(FromDate, ToDate, HospitalId, UserID,ClinicID);
                    lstIPDueCollection = _hISAccountPostingRepo.GetIPDueByHospitalAndUserAndClinicID(FromDate, ToDate, HospitalId, UserID,ClinicID);
                    lstIPRefund = _hISAccountPostingRepo.GetIPRefundByHospitalAndUserAndClinicID(FromDate, ToDate, HospitalId, UserID,ClinicID);
                }
                else
                {
                    IPCollectionReport = _hISAccountPostingRepo.GetIPFinalBillCollectionByHospital(FromDate, ToDate, HospitalId, UserID);
                    lstIPAdvance = _hISAccountPostingRepo.GetAdvanceCollectionByHospitalAndUser(FromDate, ToDate, HospitalId, UserID);
                    lstIPDueCollection = _hISAccountPostingRepo.GetIPDueByHospitalAndUser(FromDate, ToDate, HospitalId, UserID);
                    lstIPRefund = _hISAccountPostingRepo.GetIPRefundByHospitalAndUser(FromDate, ToDate, HospitalId, UserID);
                }
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstHospital = _hospitalRepo.GetHospitalDetails(HospitalID);
            }
            catch(Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new { CollectionReport = IPCollectionReport, IPAdvance = lstIPAdvance, IPDueCollection = lstIPDueCollection,
            IPRefund = lstIPRefund, Hospital= lstHospital
            });
            
        }
        [HttpGet("GetServicewiseAmount")]
        public JsonResult GetServicewiseAmount(string FromDate, string ToDate, int ServiceID,string Type, long ClinicID)
        {
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<ServiceWiseInfo> lstIPService = new List<ServiceWiseInfo>();
            List<OPServicewiseInfo> lstOPService = new List<OPServicewiseInfo>();
            DateTime ExDate = DateTime.Now;
            DateTime StDate = GetDataformat(FromDate, ExDate);
            FromDate = StDate.ToString("yyyy-MM-dd 00:00:00");
            StDate = GetDataformat(ToDate, ExDate);
            ToDate = StDate.ToString("yyyy-MM-dd 23:59:59");
            List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");// add userseqid ticket no 225
            long RoleID = Convert.ToInt64(HttpContext.Session.GetString("Roleid"));
            bool isFeaturesExists = _userRoleRepo.GetFeaturesByFeatureName(RoleID, "Order", "View All Clinic Report");
            if (!isFeaturesExists)
                ClinicID = logins[0].ClinicID;
            try
            {
                if(ClinicID>0)
                    lstIPService = _finalBillRepo.GetServiceWiseCountByDateByClinicID(ServiceID, FromDate, ToDate, HospitalId, Type,ClinicID);
                else
                   lstIPService = _finalBillRepo.GetServiceWiseCountByDate(ServiceID, FromDate, ToDate, HospitalId, Type);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new { Service = lstIPService});
        }
        [HttpGet("GetWeekServiceWiseCountByDate")]
       // public JsonResult GetWeekServiceWiseCountByDate(string FromDate,string ToDate, int ServiceID, string Type)
        public JsonResult GetWeekServiceWiseCountByDate(int ServiceID, string Type, long ClinicID)        
        {
            // CultureInfo culture = new CultureInfo("es_ES");
            // DateTime FromDates = DateTime.Parse(FromDate, culture);
            //DateTime ToDates = DateTime.Parse(ToDate, culture);
            //FromDate = FromDates.ToString("yyyy-MM-dd 00:00:00");
            //ToDate = ToDates.ToString("yyyy-MM-dd 23:59:59");
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<ServiceWiseInfo> lstIPService = new List<ServiceWiseInfo>();
            List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");// add userseqid ticket no 225
            long RoleID = Convert.ToInt64(HttpContext.Session.GetString("Roleid"));
            bool isFeaturesExists = _userRoleRepo.GetFeaturesByFeatureName(RoleID, "Order", "View All Clinic Report");
            if (!isFeaturesExists)
                ClinicID = logins[0].ClinicID;
            try
            {
                if (ClinicID>0)
                    lstIPService = _finalBillRepo.GetWeekServiceWiseCountByDateByClinicID(ServiceID, HospitalId, Type,ClinicID);
                else
                   lstIPService = _finalBillRepo.GetWeekServiceWiseCountByDate(ServiceID,HospitalId, Type);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new { Service = lstIPService });
        }
        [HttpGet("GetMonthServiceWiseCountByDate")]
        public JsonResult GetMonthServiceWiseCountByDate(int ServiceID, string Type, long ClinicID)
        {
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<ServiceWiseInfo> lstIPService = new List<ServiceWiseInfo>();
            List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");// add userseqid ticket no 225
            long RoleID = Convert.ToInt64(HttpContext.Session.GetString("Roleid"));
            bool isFeaturesExists = _userRoleRepo.GetFeaturesByFeatureName(RoleID, "Order", "View All Clinic Report");
            if (!isFeaturesExists)
                ClinicID = logins[0].ClinicID;
            try
            {
                if (ClinicID > 0)
                    lstIPService = _finalBillRepo.GetMonthServiceWiseCountByDateByClinicID(ServiceID, HospitalId, Type, ClinicID);
                else
                    lstIPService = _finalBillRepo.GetMonthServiceWiseCountByDate(ServiceID, HospitalId, Type);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new { Service = lstIPService });
        }
        [HttpGet("GetDetailedServicewiseAmount")]
        public JsonResult GetDetailedServicewiseAmount(string FromDate, string ToDate, int ServiceID, string Type, long ClinicID, string ServiceName)
        {
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<ServiceWiseInfo> lstIPService = new List<ServiceWiseInfo>();
            List<OPServicewiseInfo> lstOPService = new List<OPServicewiseInfo>();
            DateTime ExDate = DateTime.Now;
            DateTime StDate = GetDataformat(FromDate, ExDate);
            FromDate = StDate.ToString("yyyy-MM-dd 00:00:00");
            StDate = GetDataformat(ToDate, ExDate);
            ToDate = StDate.ToString("yyyy-MM-dd 23:59:59");
            List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");// add userseqid ticket no 225
            long RoleID = Convert.ToInt64(HttpContext.Session.GetString("Roleid"));
            bool isFeaturesExists = _userRoleRepo.GetFeaturesByFeatureName(RoleID, "Order", "View All Clinic Report");
            if (!isFeaturesExists)
                ClinicID = logins[0].ClinicID;
            try
            {
                if (ClinicID > 0)
                    lstIPService = _finalBillRepo.GetServiceDetailsByClinicAndDate(ServiceID, FromDate, ToDate, HospitalId, Type,ServiceName, ClinicID);

                else
                    lstIPService = _finalBillRepo.GetServicewiseDetailsByDate(ServiceID, FromDate, ToDate, HospitalId, Type,ServiceName);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new { Service = lstIPService });
        }

        [HttpGet("GetDetailedServicewiseForExcel")]
        public JsonResult GetDetailedServicewiseForExcel(string FromDate, string ToDate, int ServiceID, string Type, long ClinicID)
        {
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<ServiceWiseInfo> lstIPService = new List<ServiceWiseInfo>();
            List<OPServicewiseInfo> lstOPService = new List<OPServicewiseInfo>();
            DateTime ExDate = DateTime.Now;
            DateTime StDate = GetDataformat(FromDate, ExDate);
            FromDate = StDate.ToString("yyyy-MM-dd 00:00:00");
            StDate = GetDataformat(ToDate, ExDate);
            ToDate = StDate.ToString("yyyy-MM-dd 23:59:59");
            List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");// add userseqid ticket no 225
            long RoleID = Convert.ToInt64(HttpContext.Session.GetString("Roleid"));
            bool isFeaturesExists = _userRoleRepo.GetFeaturesByFeatureName(RoleID, "Order", "View All Clinic Report");
            if (!isFeaturesExists)
                ClinicID = logins[0].ClinicID;
            try
            {
                if (ClinicID > 0)
                    lstIPService = _finalBillRepo.GetServiceDetailsForExcelByClinic(ServiceID, FromDate, ToDate, HospitalId, Type, ClinicID);
                else
                    lstIPService = _finalBillRepo.GetServiceDetailsForExcel(ServiceID, FromDate, ToDate, HospitalId, Type);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new { Service = lstIPService });
        }


        ///List<ServiceWiseInfo> GetServiceDetailsForExcel(int ServiceId, string FromDate, string ToDate, long HospitalID, string Type)


    }
}
