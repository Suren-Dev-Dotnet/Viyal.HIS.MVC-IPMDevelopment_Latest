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
using BoldReports.RDL.DOM;
using System.Collections;
using Microsoft.Extensions.Primitives;
using System.ServiceProcess;
using BizLayer.Domain.EVitalRx.Request;

////whatsapp entity frame work using code
using Microsoft.EntityFrameworkCore;
using Viyal.HIS.DataAccess.Context.DataSource;
using Viyal.HIS.DataAccess.Context.Entities.WhatsApp;
using Viyal.HIS.DataAccess.Context.SQL;
using Viyal.HIS.Core.Constants;
using Viyal.HIS.Resource;
using BizLayer.Repo;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static Viyal.HIS.Core.Constants.Constants.WhatsApp;
using Viyal.HIS.DataAccess.Context.Entities.Knockdok;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Xml.Linq;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using MailKit.Search;
//using Viyal.HIS.DataAccess.Entities.Knockdok.Order;


//using Viyal.HIS.Core;
//using Windows.UI;
//using System;

namespace Emr_web.Controllers
{
    //[Authorize(AuthenticationSchemes = "Bearer")]
    public class OrderController : Controller
    {
        private readonly IDBConnection _IDBConnection;
        private readonly IErrorlog _errorlog;
        private readonly IOrderRepo _orderRepo;
        private readonly IInvestRepo _investrepo;
        private readonly IHospitalRepo _hospitalRepo;
        private readonly IClinicRepo _clinicRepo;
        private readonly IUserRoleRepo _userRoleRepo;
        private readonly IWorkflowRepo _workflowRepo;
        private readonly ILabsetupRepo _labsetupRepo;
        List<OrderPatient> _lstOrd = null;
        private readonly IPatientRepo _patientRepo;
        private readonly IFinalBillRepo _finalBillRepo;
        private readonly ICorporateMasterRepo _corporateMasterRepo;
        private readonly IBedMasterRepo _bedMasterRepo;
        private readonly ILoginRepo _loginRepo;
        private readonly IEVitalRxRepo _eVitalRxRepo;
        private readonly IEmrSqlDataSource _context;
        private readonly IConfiguration _configuration;

        public OrderHeaderEntity[] W_Orders { get; set; }
        public int? TemplateId { get; set; }
        public OrderController(IDBConnection dBConnection, IErrorlog errorlog, IOrderRepo orderRepo,
            IInvestRepo investRepo, IHospitalRepo hospitalRepo, IClinicRepo clinicRepo, IUserRoleRepo userRoleRepo,
            IWorkflowRepo workflowRepo, ILabsetupRepo labsetupRepo, IPatientRepo patientRepo, IFinalBillRepo finalBillRepo,
            ICorporateMasterRepo corporateMasterRepo, IBedMasterRepo bedMasterRepo, ILoginRepo loginRepo, IEVitalRxRepo eVitalRxRepo, IEmrSqlDataSource context, IConfiguration configuration)
        {
            _IDBConnection = dBConnection;
            _errorlog = errorlog;
            _orderRepo = orderRepo;
            _investrepo = investRepo;
            _clinicRepo = clinicRepo;
            _hospitalRepo = hospitalRepo;
            _userRoleRepo = userRoleRepo;
            _workflowRepo = workflowRepo;
            _labsetupRepo = labsetupRepo;
            _patientRepo = patientRepo;
            _finalBillRepo = finalBillRepo;
            _corporateMasterRepo = corporateMasterRepo;
            _bedMasterRepo = bedMasterRepo;
            _loginRepo = loginRepo;
            _eVitalRxRepo = eVitalRxRepo;
            _context = context;
            _configuration = configuration;
        }
        public IActionResult Order()
        {
            return View();
        }

        public IActionResult Orders()
        {
            var myComplexObject = HttpContext.Session.GetObjectFromJsonList<MenuItem>("MenuList");
            ViewBag.mainMenuItems = myComplexObject;
            var myComplexObjectaccount = HttpContext.Session.GetObjectFromJsonList<MenuItem>("AccountList");
            ViewBag.AccountMenuItems = myComplexObjectaccount;
            return View();
        }
        [HttpGet]
        public JsonResult GetTodayPatients(long ClinicId, string Search, long StatusID,long Speciality,long Department, string PatType, int PageIndex, int PageSize) // SS Add New
        {
            List<OrderPatient> orderPatient = new List<OrderPatient>();
            TimezoneUtility timezoneUtility = new TimezoneUtility();      
            List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
            ClinicId = logins[0].ClinicID;       
            try
            {
                int i = 0;// SS Add New
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                string StartDatetime = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + "00:00:00";
                string EndDatetime = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + "23:59:59";
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));


                if (Search == null)
                {
                    Search = "";
                }                
                if (PatType == "OP")
                {
                    orderPatient = _orderRepo.GetTodayPatients(StartDatetime, EndDatetime, HospitalID, ClinicId, StatusID, Search, PageIndex, PageSize, out i, Speciality, Department);                   
                }
                else if (PatType == "IP")
                {
                    orderPatient = _orderRepo.GetIPPatients(HospitalID, ClinicId, StatusID, Search, PageIndex, PageSize, out i, Speciality, Department);
                }
                else if (PatType == "All")
                {
                    orderPatient = _orderRepo.GetTodayPatients(StartDatetime, EndDatetime, HospitalID, ClinicId, StatusID, Search, PageIndex, PageSize, out i,Speciality,Department);// SS Add New
                    orderPatient.AddRange(_orderRepo.GetIPPatients(HospitalID, ClinicId, StatusID, Search, PageIndex, PageSize, out i, Speciality, Department));
                }

                _lstOrd = orderPatient as List<OrderPatient>;// SS Add New
                                                             //  _lstOrd = _lstOrd.Take(RowCount).ToList();
                                                             //  _lstOrd = _lstOrd.Take(PageSize).ToList();
                if (_lstOrd.Count > 0)// SS Add New
                {
                    _lstOrd[0].CurrentIndex = PageIndex;
                    double pageCount = (double)(i / Convert.ToDecimal(PageSize));
                    _lstOrd[0].TotalPageCount = (int)Math.Ceiling(pageCount);
                    _lstOrd[0].TotalRecordCount = i;


                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(_lstOrd);
        }
        [HttpGet]
        public JsonResult GetTodayPatientsByStatus(long StatusID, long ClinicId)
        {
            List<OrderPatient> orderPatient = new List<OrderPatient>();
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            try
            {
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                string StartDatetime = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + "00:00:00";
                string EndDatetime = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + "23:59:59";
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                orderPatient = _orderRepo.GetTodayPatientsByStatus(StartDatetime, EndDatetime, HospitalID, StatusID, ClinicId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(orderPatient);
        }
        [HttpGet]
        public JsonResult GetTodayPatientsByRowCount(long RowCount, long ClinicId)
        {
            List<OrderPatient> orderPatient = new List<OrderPatient>();
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            try
            {
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                string StartDatetime = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + "00:00:00";
                string EndDatetime = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + "23:59:59";
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                orderPatient = _orderRepo.GetTodayPatientsByRowCount(StartDatetime, EndDatetime, HospitalID, RowCount, ClinicId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(orderPatient);
        }
        [HttpGet]
        public JsonResult GetTodayPatientsBySearch(string Search, long ClinicId, int PageIndex, int PageSize)// SS Add New
        {
            List<OrderPatient> orderPatient = new List<OrderPatient>();
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            long StatusID = 4;
            long Speciality = 0;
            long Department = 0;
            try
            {
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                string StartDatetime = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + "00:00:00";
                string EndDatetime = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + "23:59:59";
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                if (Search == null || Search == "")
                    orderPatient = _orderRepo.GetTodayPatients(StartDatetime, EndDatetime, HospitalID, ClinicId, StatusID, Search, PageIndex, PageSize, out int RecordCount,Speciality,Department);// SS Add New
                else
                    orderPatient = _orderRepo.GetTodayPatientsBySearch(StartDatetime, EndDatetime, HospitalID, Search, ClinicId, PageIndex, PageSize);// SS Add New
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(orderPatient);
        }
        [HttpGet]
        public JsonResult GetTodayOrderCancelPatients()
        {
            List<OrderCancel> orderPatient = new List<OrderCancel>();
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            try
            {
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                string StartDatetime = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + "00:00:00";
                string EndDatetime = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + "23:59:59";
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                orderPatient = _orderRepo.GetTodayOrderCancelPatients(StartDatetime, EndDatetime, HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(orderPatient);
        }
        [HttpGet]
        public JsonResult GetTodayOrderCancelPatientsSearch(string Fromdate, string Todate, string Search, string Days, string PatientType, string RowCount, int PageIndex,long ClinicID)
        {
            List<OrderCancel> orderPatient = new List<OrderCancel>();
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            try
            {
                int i = 0;
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                if (Fromdate != null && Todate != null)
                {
                    string[] FromDatesplit = Fromdate.Split("/");
                    string[] ToDatesplit = Todate.Split("/");
                    Fromdate = FromDatesplit[2] + "-" + FromDatesplit[1] + "-" + FromDatesplit[0] + " " + "00:00:00";
                    Todate = ToDatesplit[2] + "-" + ToDatesplit[1] + "-" + ToDatesplit[0] + " " + "23:59:59";
                }
                if (Fromdate == null && Todate == null)
                {
                    if (Days == "Today")
                    {
                        Fromdate = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + "00:00:00";
                        Todate = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + "23:59:59";
                    }
                    else if (Days == "2 Days")
                    {
                        Fromdate = timezoneUtility.GetDateBytimezonetwodays(Timezoneid) + " " + "00:00:00";
                        Todate = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + "23:59:59";
                    }
                    else if (Days == "7 Days")
                    {
                        Fromdate = timezoneUtility.GetDateBytimezonesevendays(Timezoneid) + " " + "00:00:00";
                        Todate = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + "23:59:59";
                    }
                }
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                int UserID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));// add userseqid ticket no 225
                List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");// add userseqid ticket no 225
                ClinicID = logins[0].ClinicID;// add userseqid ticket no 225

                orderPatient = _orderRepo.GetTodayOrderCancelPatientsSearch(Fromdate, Todate, Search, Days, PatientType, RowCount, PageIndex, out i, HospitalID, ClinicID);
                if (orderPatient.Count > 0)
                {
                    orderPatient[0].CurrentIndex = PageIndex;
                    double pageCount = (double)((decimal)i / Convert.ToDecimal(RowCount));
                    orderPatient[0].TotalPageCount = (int)Math.Ceiling(pageCount);
                    orderPatient[0].TotalRecordCount = i;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(orderPatient);
        }
        [HttpGet]
        public JsonResult GetTodayOrderReprintPatients(long ClinicID)
        {
            List<OrderCancel> orderPatient = new List<OrderCancel>();
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            List<FeaturesInfo> lstfeatures = new List<FeaturesInfo>();
            bool isWhatsappFeaturePresent=false;
            try
            {
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                string StartDatetime = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + "00:00:00";
                string EndDatetime = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + "23:59:59";
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                int UserID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));// add userseqid ticket no 225
                List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");// add userseqid ticket no 225
                ClinicID = logins[0].ClinicID;// add userseqid ticket no 225
                long RoleID = Convert.ToInt64(HttpContext.Session.GetString("Roleid"));

                lstfeatures = _userRoleRepo.GetAllFeaturesByRoleID(RoleID);
                 isWhatsappFeaturePresent = lstfeatures.Any(f => f.FeatureName == "Order Reprint Whatsapp");
                orderPatient = _orderRepo.GetTodayOrderReprintPatients(StartDatetime, EndDatetime, HospitalID, ClinicID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return new JsonResult(new
            {
                orderPatient = orderPatient,
                isWhatsappFeaturePresent = isWhatsappFeaturePresent
            });
        }
        [HttpGet]
        public JsonResult GetTodayOrderReprintPatientsSearch(string Fromdate, string Todate, string Search, string Days, string PatientType, string RowCount, int pageIndex, long ClinicID)
        {
            List<OrderCancel> orderPatient = new List<OrderCancel>();
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            List<FeaturesInfo> lstfeatures = new List<FeaturesInfo>();
            bool isWhatsappFeaturePresent = false;
            try
            {
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                if (Fromdate != null && Todate != null)
                {
                    string[] FromDatesplit = Fromdate.Split("/");
                    string[] ToDatesplit = Todate.Split("/");
                    Fromdate = FromDatesplit[2] + "-" + FromDatesplit[1] + "-" + FromDatesplit[0] + " " + "00:00:00";
                    Todate = ToDatesplit[2] + "-" + ToDatesplit[1] + "-" + ToDatesplit[0] + " " + "23:59:59";
                }
                if (Fromdate == null && Todate == null)
                {
                    if (Days == "Today")
                    {
                        Fromdate = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + "00:00:00";
                        Todate = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + "23:59:59";
                    }
                    else if (Days == "2 Days")
                    {
                        Fromdate = timezoneUtility.GetDateBytimezonetwodays(Timezoneid) + " " + "00:00:00";
                        Todate = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + "23:59:59";
                    }
                    else if (Days == "7 Days")
                    {
                        Fromdate = timezoneUtility.GetDateBytimezonesevendays(Timezoneid) + " " + "00:00:00";
                        Todate = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + "23:59:59";
                    }
                }

                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                int UserID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));// add userseqid ticket no 225
                List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");// add userseqid ticket no 225
                ClinicID = logins[0].ClinicID;// add userseqid ticket no 225
                long RoleID = Convert.ToInt64(HttpContext.Session.GetString("Roleid"));

                lstfeatures = _userRoleRepo.GetAllFeaturesByRoleID(RoleID);
                isWhatsappFeaturePresent = lstfeatures.Any(f => f.FeatureName == "Order Reprint Whatsapp");

                orderPatient = _orderRepo.GetTodayOrderReprintPatientsSearch(Fromdate, Todate, Search, Days, PatientType, RowCount, HospitalID, pageIndex, out int i, ClinicID);
                if (orderPatient.Count > 0)
                {
                    orderPatient[0].CurrentIndex = pageIndex;
                    double pageCount = (double)((decimal)i / Convert.ToDecimal(RowCount));
                    orderPatient[0].TotalPageCount = (int)Math.Ceiling(pageCount);
                    orderPatient[0].TotalRecordCount = i;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            //return Json(orderPatient);
            return new JsonResult(new
            {
                orderPatient = orderPatient,
                isWhatsappFeaturePresent = isWhatsappFeaturePresent
            });
        }
        [HttpGet]
        public JsonResult GetOrderReprint(long OrderID, string Patid)
        {
            string PrintResult = "";
            StringBuilder sb = new StringBuilder();
            List<MyPatient> lstresult = new List<MyPatient>();
            List<HospitalMaster> lstHospital = new List<HospitalMaster>();
            List<OrderReprint> lstorder = new List<OrderReprint>();
            List<OrderReprint> lstrefundprint = new List<OrderReprint>();
            List<DueHeader> lstdue = new List<DueHeader>();
            List<OrderReprint> lstorderCancel = new List<OrderReprint>();
            List<TestView> lstPackageTest = new List<TestView>();
            List<Refund> lstrefund = new List<Refund>();
            bool overalldis = false;
            try
            {
                long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                                
                lstresult = _orderRepo.GetOrderPatientlist(OrderID, HospitalID);

                if (lstresult != null && lstresult.Count > 0)
                {                   
                    var firstResult = lstresult.FirstOrDefault();
                    if (firstResult != null)
                    {
                        //var ClinicID = firstResult.ClinicID;                        
                        lstHospital = _hospitalRepo.GetClinicByClinicID(ClinicID);
                    }
                    else
                    {
                        lstHospital = _hospitalRepo.GetHospitalDetails(HospitalID);
                        //lstHospital = _hospitalRepo.GetClinicByClinicID(ClinicID);
                    }
                }



                //lstresult = _orderRepo.GetOrderPatientlist(OrderID, HospitalID);
                //if (lstresult[0].PatientID != null)
                //{
                //    //lstHospital = _hospitalRepo.GetHospitalDetails(HospitalID, lstresult[0].PatientID);
                //    lstHospital = _hospitalRepo.GetClinicByClinicID(ClinicID);
                //}
                //else
                //{
                //    lstHospital = _hospitalRepo.GetHospitalDetails(HospitalID);
                //    //lstHospital = _hospitalRepo.GetClinicByClinicID(ClinicID);
                //}

                

                lstorder = _orderRepo.GetOrderslist(OrderID, HospitalID);
                lstdue = _orderRepo.GetDueOrderslist(OrderID, HospitalID);
                lstorderCancel = _orderRepo.GetCancelledOrderlist(OrderID, HospitalID);
                lstrefund = _orderRepo.GetRefundOrderslist(OrderID, HospitalID);
                overalldis = _orderRepo.GetOverallDiscountPrint(OrderID, HospitalID, ClinicID);
                //lstorderCancel = lstorder.Where(a => a.IsCancelled).ToList();
                var imageString = "";


                if (lstHospital[0].HospitalLogo != null)
                {
                    imageString = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(lstHospital[0].HospitalLogo));
                }
                sb.Append("<table style='width:95%;'");
                sb.Append("<tr>");
                sb.Append("<td style = 'width:65%'>");
                sb.Append("<table ");
                sb.Append("<tr>");
                sb.Append("<td style='text-align:left;font-size:20px;'>" + lstHospital[0].ClinicName + "</td>"); //HospitalName
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='text-align:left;font-size:12px;'>" + lstHospital[0].ClinicAddress + "</td>"); //HospitalAddress
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='text-align:left;font-size:12px;'>" + lstHospital[0].ClinicAddress1 +", "+ lstHospital[0].ClinicAddress2 +  "</td>"); //HospitalAddress // suren code 
                sb.Append("</tr>");
                sb.Append("<tr>");
                //  sb.Append("<td style='text-align:left;font-size:12px;'>" + lstHospital[0].ClinicAddress2 + "</td>");//HospitalAddress1 // suren command
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='text-align:left;font-size:12px;'>" + lstHospital[0].City +"-" +lstHospital[0].ClinicPin + "</td>");
                sb.Append("</tr>");
                //sb.Append("<tr>");
                //sb.Append("<td style='text-align:left;font-size:12px;'>" + lstHospital[0].Pin + "</td> ");
                //sb.Append("</tr>");

                sb.Append("</table>");
                sb.Append("</td>");
                sb.Append("<td style = 'width:20%;' >");
                sb.Append("<table ");
                sb.Append("<tr>");
                sb.Append("<td style='text-align:left;font-size:12px;'>Tel:" + lstHospital[0].ClinicLandlineNo + "," + lstHospital[0].ClinicLandlineNo1 + "</td>");//HospitalMobileNo
                sb.Append("</tr>");

                if (lstHospital[0].ClinicMobileNo!="" )
                {
                    sb.Append("<tr>");
                    sb.Append("<td style='text-align:left;font-size:12px;'>Mobile:" + lstHospital[0].ClinicMobileNo + "</td>");//HospitalMobileNo
                    sb.Append("</tr>");
                }

                if (lstHospital[0].EmailAddress != "")//HospitalEmail
                {
                    sb.Append("<tr>");
                    sb.Append("<td style='text-align:left;font-size:12px;'>" + lstHospital[0].EmailAddress + "</td>");//HospitalEmail
                    sb.Append("</tr>");
                }

                if (lstHospital[0].HospitalWebsite1 != "")
                {
                    sb.Append("<tr>");
                    sb.Append("<td style='text-align:left;font-size:12px;'>" + lstHospital[0].HospitalWebsite1 + "</td>"); // suren code changes alignment
                    sb.Append("</tr>");
                }
                sb.Append("</table>");
                sb.Append("</td>");
                //sb.Append("<td style = 'width:10%'>");
                //sb.Append("<table ");
                //sb.Append("<tr>");
                //sb.Append("<td  style='border-left-color: white;border-right-color: white;border-top-color: white;'><img src='" + imageString + "' width='90%' style='margin-left: 25px;'></td>");
                //sb.Append("</tr>");
                //sb.Append("</table>");
                //sb.Append("</td>");
                sb.Append("</tr>");

                if (lstresult.Count > 0 && lstresult[0].IsCompanyBill)
                {
                    sb.Append("  <tr>");
                    sb.Append(" <td colspan='3' style='font-size:12px;font-weight: bold;text-align:center;'>(Credit Bill)</td>");
                    sb.Append("</tr>");
                }
                sb.Append("  <tr>");
                sb.Append(" <td colspan='10' style='font-weight: bold;border-top: solid 1px black;'></td>");
                sb.Append("  </tr>");
                sb.Append("</table>");

                #region table1

                sb.Append("   <table style='float:left;font-size:10px;width:50%;' class='OrederReprint'>");
                sb.Append(" <tr><td>UHID No</td>");
                sb.Append("    <td>:</td>");
                sb.Append(" <td style='font-size:10px;'>" + lstresult[0].PatientID + "</td> </tr>");
                sb.Append(" <tr><td>Patient Name</td> ");
                sb.Append("    <td>:</td>");
                sb.Append(" <td style='font-size:10px;'>" + lstresult[0].FirstName + " " + lstresult[0].SecondName + "</td> </tr>");
                sb.Append("      <td>Age  </td>");
                sb.Append("      <td>:</td>");
                sb.Append("     <td style='font-size:10px;'>" + lstresult[0].Age + "</td>");
                sb.Append(" </tr>  <tr>");
                sb.Append("      <td>Gender  </td>");
                sb.Append("      <td>:</td>");
                sb.Append("     <td style='font-size:10px;'>" + lstresult[0].Gender + " </td>");
                sb.Append("  </tr>");
                sb.Append("  <tr>");
                sb.Append("      <td>Mobile No  </td>");
                sb.Append("      <td>:</td>");
                sb.Append("     <td style='font-size:10px;'>" + lstresult[0].MobileNumber + " </td>");
                sb.Append("  </tr>");

                if (lstresult[0].CancelStatus == 2)
                {
                    sb.Append("   <tr>");
                    sb.Append("      <td style='font-weight:bold;'> (Cancelled) </td>");
                    sb.Append("      <td></td>");
                    sb.Append("     <td style='font-size:10px;'></td>");
                    sb.Append("  </tr>");
                }

                if (lstresult[0].IsCompanyBill)
                {
                    sb.Append("   <tr>");
                    sb.Append("      <td>Company</td>");
                    sb.Append("      <td>:</td>");
                    sb.Append("     <td style='font-size:10px;'>" + lstresult[0].GroupName + "</td>");
                    sb.Append("  </tr>");
                }
                //else
                //{
                //    sb.Append("   <tr>");
                //    sb.Append("      <td>  </td>");
                //    sb.Append("      <td></td>");
                //    sb.Append("     <td style='font-size:10px;'></td>");
                //    sb.Append("  </tr>");
                //}


                //if (sefcmp == "Y")
                //{
                //    sb.Append(" <tr><td>Staff ID</td> ");
                //    sb.Append("    <td>:</td>");
                //    sb.Append(" <td style='font-size:10px;'>" + ds.Tables[1].Rows[0]["HIS_StaffCode"] + "</td> </tr>");

                //    sb.Append(" <tr><td>Company</td> ");
                //    sb.Append("    <td>:</td>");
                //    sb.Append(" <td colspan='3' style='font-size:10px;width:250px;'>" + ds.Tables[1].Rows[0]["HIS_PanelName"] + "</td> </tr>");
                //}
                sb.Append(" </table>");
                #endregion

                #region table2

                string font1 = "\"Bar-Code 39\"";
                sb.Append("   <table style='float: right;font-size:10px;width:50%;' class='OrederReprint'>");
                sb.Append("       <tr>");
                sb.Append("        <td colspan='3' style='font: bold; margin-top:-20px; font-size: 16px;font-family:" + font1 + ";'>*" + lstresult[0].PatientID + "*</td> "); //+ ds.Tables[0].Rows[0]["Lis_Patient_Id"].ToString() +
                sb.Append("    </tr>");
                sb.Append("       <tr>");
                sb.Append("         <td>Bill No</td>");
                sb.Append("        <td>:</td>");
                //sb.Append("        <td style='font-size:10px;'>" + lstresult[0].BillNo + " </td>");
                sb.Append("        <td style='font-size:10px;'>" + lstresult[0].PatOrderID + " </td>");
                sb.Append("    </tr>");
                sb.Append("     <tr>");
                sb.Append("        <td>Bill Date </td>");
                sb.Append("       <td>:</td>");
                sb.Append("     <td style='font-size:10px;'>" + lstresult[0].BillDate + "</td>");
                sb.Append("   </tr>");
                if (lstresult[0].OPDoctorName != "")
                {
                    sb.Append("   <tr>");
                    sb.Append("    <td>Consultant Name</td>");
                    sb.Append("    <td>:</td>");
                    sb.Append("   <td style='font-size:10px;'>" + lstresult[0].OPDoctorName + "</td>");
                    sb.Append("  </tr>");
                }


                if (lstresult[0].CorporateName != "")
                {
                    sb.Append("   <tr>");
                    sb.Append("    <td>Referral</td>");
                    sb.Append("    <td>:</td>");
                    if (lstresult[0].CorporateMobileNo != 0)
                        sb.Append("   <td style='font-size:10px;'>" + lstresult[0].CorporateName + " (" + lstresult[0].CorporateMobileNo + ")</td>");
                    else
                        sb.Append("   <td style='font-size:10px;'>" + lstresult[0].CorporateName + "</td>");
                    sb.Append("  </tr>");
                }
                else if (lstresult[0].IsCompanyBill)
                {
                    sb.Append("   <tr>");
                    sb.Append("      <td>Staff ID</td>");
                    sb.Append("      <td>:</td>");
                    sb.Append("     <td style='font-size:10px;'>" + lstresult[0].StaffID + "</td>");
                    sb.Append("  </tr>");
                    sb.Append("   <tr>");
                    sb.Append("      <td>Staff Department</td>");
                    sb.Append("      <td>:</td>");
                    sb.Append("     <td style='font-size:10px;'>" + lstresult[0].StaffDepartment + "</td>");
                    sb.Append("  </tr>");
                    //sb.Append("   <tr>");
                    //sb.Append("      <td> (Credit Bill) </td>");
                    //sb.Append("      <td></td>");
                    //sb.Append("     <td style='font-size:10px;'></td>");
                    //sb.Append("  </tr>");
                }

                //if (sefcmp == "Y")
                //{
                //    sb.Append(" <tr><td>Department</td> ");
                //    sb.Append("    <td>:</td>");
                //    sb.Append(" <td style='font-size:10px;'>" + ds.Tables[1].Rows[0]["HIS_DepartmentCode"] + "</td> </tr>");
                //}

                sb.Append("</table>");
                #endregion

                sb.Append("<table style='width:95%' class='OrederReprint'>");
                sb.Append("<tr>");
                sb.Append("<td colspan='10' style='border-top:1px solid black'></td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='font-size:10px;'>SNo</td>");
                sb.Append("<td colspan='1' style='font-size:10px;' >SERVICE</td>");
                sb.Append("<td colspan='2' style='font-size:10px;text-align: left;' >DOCTOR</td>");
                sb.Append("<td style='font-size:10px;width:40px;text-align: right;' >QTY</td>");
                sb.Append("<td style='font-size:10px;width:60px;text-align: right;' >RATE</td>");
                bool hasDiscount = lstorder.Any(order => order.Orddiscount > 0);
                if (hasDiscount)
                {
                    sb.Append("<td style='font-size:10px;text-align: right;'> <span style='color:red;font-weight:bold;'>*</span> DISCOUNT</td>");
                }
                else
                {
                    sb.Append("<td style='font-size:10px;text-align: right;'></td>");
                }
                sb.Append("<td style='font-size:10px;text-align: right;' >AMOUNT (Rs)</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append(" <td colspan='10' style='border-top:1px solid black'></td>");
                sb.Append("</tr>");
                sb.Append("<tbody>");

                for (int i = 0; i < lstorder.Count; i++)
                {
                    int PackageID = lstorder[i].PackageID;
                    if (PackageID > 0)
                    {
                        lstPackageTest = _orderRepo.GetPackageTestDetails(PackageID, HospitalID);
                    }
                    sb.Append("<tr style='height:1px'>");
                    sb.Append("<td style='width:10px;font-size:10px;' >" + lstorder[i].SNO + "</td>");
                    sb.Append("<td colspan='1' style='font-size:10px;'>" + lstorder[i].TestName + "</td>");
                    sb.Append("<td colspan='2' style='font-size:10px;text-align: left;'>" + lstorder[i].DoctorName + "</td>");
                    sb.Append("<td style='width:10px;font-size:10px;text-align: right;'>" + lstorder[i].Ordqty + " " + lstorder[i].ServiceUom + "</td>");
                    sb.Append("<td style='width:10px;font-size:10px;text-align: right;'>" + lstorder[i].Ordprice + "</td>");
                    if (lstorder[i].Orddiscount > 0)
                    {
                        sb.Append("<td style='font-size:10px;text-align: right;'>" + lstorder[i].Orddiscount + "</td>");
                    }
                    else
                    {
                        sb.Append("<td style='font-size:10px;text-align: right;'></td>");
                    }
                    sb.Append("<td style='font-size:10px;text-align: right;' >" + lstorder[i].Ordtotal + "</td>");
                    sb.Append("</tr>");
                    if (lstPackageTest.Count > 0)
                    {
                        for(int count = 0; count < lstPackageTest.Count; count++)
                        {
                            sb.Append("<tr style='height:1px'>");
                            sb.Append("<td style='width:10px;font-size:10px;' ></td>");
                            sb.Append("<td colspan='2' style='font-size:10px;'>" + lstPackageTest[count].TestName + "</td>");
                            sb.Append("<td style='width:10px;font-size:10px;text-align: right;'></td>");
                            sb.Append("<td style='width:10px;font-size:10px;text-align: right;'></td>");
                            sb.Append("<td style='font-size:10px;text-align: right;'></td>");
                            sb.Append("<td style='font-size:10px;text-align: right;' ></td>");
                            sb.Append("</tr>");
                        }
                        lstPackageTest.Clear();
                    }
                }
                sb.Append("<tr>");
                sb.Append("<td colspan='10' style='border-top:1px solid black'></td>");
                sb.Append("</tr>");
                sb.Append("<tr>");

                double cashamount = Convert.ToDouble(lstorder[0].CashReceivedAmt);
                double grandtotal = Convert.ToDouble(lstorder[0].Ord_Grandtotal);
                double chequeamount = Convert.ToDouble(lstorder[0].ChequeAmt);
                double cardamount = Convert.ToDouble(lstorder[0].CreditCardAmt) + Convert.ToDouble(lstorder[0].DebitCardAmt);
                double granddiscount = Convert.ToDouble(lstorder[0].Ord_Granddiscount);
                decimal collectedamount = Convert.ToDecimal(lstorder[0].RECIEVEDAMT);
                double pendingamount = Convert.ToDouble(lstorder[0].Currentpendingamount);
                double ordnettotal = Convert.ToDouble(lstorder[0].Ord_nettotal);
                double totalrecieved = (ordnettotal - pendingamount);
                double bankamount = Convert.ToDouble(lstorder[0].ThroughBankAmt);
                double RefundAmt = Convert.ToDouble(lstorder[0].OP_Current_Refund);

                if (lstdue != null && lstdue.Count > 0)
                {
                    foreach(var due in lstdue)
                    {
                        cashamount += Convert.ToDouble(due.Due_Bycash);
                        chequeamount += Convert.ToDouble(due.Due_ByCheque);
                        cardamount += Convert.ToDouble(due.Due_ByCCard) + Convert.ToDouble(due.Due_ByDCard);
                        bankamount += Convert.ToDouble(due.Due_ByBank);
                    }         
                }
                if (!lstresult[0].IsCompanyBill && lstorder[0].IsCreditBill == false && cashamount != 0.00)
                {
                    //if (cashamount == 0.00)
                    //{
                    //    sb.Append("<td></td>");
                    //    sb.Append("<td></td>");
                    //    sb.Append("<td></td>");
                    //    sb.Append("<td></td>");
                    //    sb.Append("<td></td>");
                    //}
                    //else
                    //{
                    sb.Append("<td colspan='2' style='font-weight:bold;font-size:10px;'>Cash  Amt</td>");
                    sb.Append("<td style='font-weight:bold;font-size:10px;;text-align: right;'>" + cashamount.ToString("0.00") + "</td>");
                    sb.Append("<td colspan='2'></td>");
                    //}
                }
                else
                {
                    sb.Append("<td></td>");
                    sb.Append("<td></td>");
                    sb.Append("<td></td>");
                    sb.Append("<td></td>");
                    sb.Append("<td></td>");
                }
                sb.Append("<td colspan='1'></td>");
                sb.Append("<td style='font-size:10px;text-align: right;'>Total Bill Amt</td>");
                sb.Append("<td style='font-size:10px;text-align: right;'>" + grandtotal.ToString("0.00") + "</td>");
                sb.Append("</tr>");
                if (!lstresult[0].IsCompanyBill && lstorder[0].IsCreditBill == false)
                {
                    sb.Append("<tr>");

                    if (chequeamount != 0)
                    {
                        sb.Append("<td colspan='2' style='font-weight:bold;font-size:10px;'>Cheque/Other Cards Amt </td>");
                        sb.Append("<td style='font-weight:bold;font-size:10px;;text-align: right;'>" + chequeamount.ToString("0.00") + "</td>");
                        sb.Append("<td colspan='2'></td>");
                    }
                    else
                    {
                        sb.Append("<td></td>");
                        sb.Append("<td></td>");
                        sb.Append("<td></td>");
                        sb.Append("<td></td>");
                        sb.Append("<td></td>");
                    }
                    if (granddiscount > 0)
                    {
                        sb.Append("<td colspan='1'></td>");
                        sb.Append("<td style='font-size:10px;text-align: right;'>Discount</td>");
                        sb.Append("<td style='font-size:10px;text-align: right;'>" + granddiscount.ToString("0.00") + "</td>");
                    }
                    else
                    {
                        sb.Append("<td></td>");
                        sb.Append("<td></td>");
                    }
                    sb.Append("</tr>   ");
                }

                if (!lstresult[0].IsCompanyBill && lstorder[0].IsCreditBill == false)
                {
                    sb.Append("<tr>   ");
                    if (cardamount != 0.00)
                    {
                        sb.Append("<td colspan='2' style='font-weight:bold;font-size:10px;'>Card Amt</td>");
                        sb.Append("<td style='font-weight:bold;font-size:10px;text-align: right;'>" + cardamount.ToString("0.00") + "</td>");
                        sb.Append("<td colspan='2'></td>");
                    }
                    else
                    {
                        sb.Append("<td></td>");
                        sb.Append("<td></td>");
                        sb.Append("<td></td>");
                        sb.Append("<td></td>");
                        sb.Append("<td></td>");
                    }

                    sb.Append("</tr>");

                }

                if (!lstresult[0].IsCompanyBill && lstorder[0].IsCreditBill == false)
                {
                    sb.Append("<tr>");

                    if (bankamount == 0.00)
                    {
                        sb.Append("<td></td>");
                        sb.Append("<td></td>");
                        sb.Append("<td></td>");
                        sb.Append("<td></td>");
                        sb.Append("<td></td>");
                    }
                    else
                    {
                        sb.Append("<td colspan='2' style='font-weight:bold;font-size:10px;'>Bank/UPI Amt </td>");
                        sb.Append("<td style='font-weight:bold;font-size:10px;text-align: right;'>" + bankamount.ToString("0.00") + "</td>");
                        sb.Append("<td colspan='2'></td>");
                    }
                   sb.Append("<td colspan='1'></td>");
                    sb.Append("<td style='font-size:10px;text-align: right;'>Collected Amt</td>");
                    sb.Append("<td style='font-size:10px;text-align: right;text-align: right;'>" + collectedamount.ToString("0.00") + "</td>");
                    //sb.Append(" <td style='font-size:10px;text-align: right;'>" + totalrecieved + ".00/-</td>   ");

                    sb.Append("</tr>");
                }

                if (!lstresult[0].IsCompanyBill && lstorder[0].IsCreditBill == false)
                {
                    if (lstdue.Count > 0)
                    {
                        for (int due = 0; due < lstdue.Count; due++)
                        {
                            sb.Append("<tr>");
                            sb.Append("<td colspan='6'></td>");
                            sb.Append("<td style='font-size:10px;text-align: right; white-space: nowrap;'>Due Collected (Voucher No): " + lstdue[due].Due_VoucherID + "</td>");
                            sb.Append("<td style='font-size:10px;text-align: right;'>" + lstdue[due].Due_NetAmt + "</td>");
                            sb.Append("</tr>");
                        }
                    }

                    sb.Append("<tr>");
                    sb.Append("<td colspan='2'></td>");
                    sb.Append("<td></td>");
                    sb.Append("<td colspan='2'></td>");
                    if (pendingamount != 0)
                    {
                        sb.Append("<td colspan='1'></td>");
                        sb.Append("<td style='font-size:10px;font-weight:bold;text-align: right;'>Due Amt</td>");
                        sb.Append("<td style='font-size:10px;text-align: right;'>" + pendingamount.ToString("0.00") + "</td>");
                    }
                    sb.Append("</tr>");

                    sb.Append("<tr>");
                    sb.Append("<td colspan='2'></td>");
                    sb.Append("<td></td>");
                    sb.Append("<td colspan='2'></td>");
                  
                    sb.Append("</tr>");
                }
                decimal duecollect = 0;
                for (int due = 0; due < lstdue.Count; due++)
                {
                    duecollect += lstdue[due].Due_NetAmt;
                }
                decimal totalReceived = Convert.ToDecimal(collectedamount) + duecollect;

                if (!lstresult[0].IsCompanyBill && lstorder[0].IsCreditBill == false)
                {
                    sb.Append("<tr>");
                   ////// sb.Append("<td></td>");
                    sb.Append("<td colspan='2' style='font-weight:bold;font-size:12px;'>Rupees &nbsp;&nbsp;&nbsp;" + NumberToWords.Amounttowords(Convert.ToDouble(totalReceived)) + " only </td>   ");
                    sb.Append("</tr>");
                }
                else if (lstresult[0].IsCompanyBill)
                {
                    sb.Append("<tr>");
                    sb.Append("<td style='font-size:10px;' colspan='4'>Credited to :  " + lstresult[0].GroupName + " <br /> ");
                    sb.Append("Staff Name : " + lstresult[0].FirstName + " " + lstresult[0].SecondName);
                    sb.Append("&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Staff ID : " + lstresult[0].StaffID + "</td>");
                    sb.Append("<td></td>");
                    sb.Append("<td></td>");
                    sb.Append("<td></td>");
                    sb.Append("</tr>");

                    //sb.Append("<tr>");
                    //sb.Append("<td></td>");
                    //sb.Append("<td style='font-size:10px;'>");
                    //sb.Append("Staff Name : " + lstresult[0].FirstName + " " + lstresult[0].SecondName);
                    //sb.Append("</td>");
                    //sb.Append("<td style='font-size:10px;'>Staff ID : " + lstresult[0].StaffID + "</td>");
                    //sb.Append("<td></td>");
                    //sb.Append("<td></td>");
                    //sb.Append("<td></td>");
                    //sb.Append("<td></td>");
                    //sb.Append("</tr>");

                }

                sb.Append("<tr>");
                sb.Append("<td colspan='10' style='border-top:1px solid black'></td>");
                sb.Append("</tr>");

                sb.Append("</tbody>");
                sb.Append("</table>");

                if (lstorderCancel.Count > 0)
                {
                    double totalcancelledamount = 0;
                    double Discount = 0;
                    sb.Append("<table style='width:95%' class='OrederReprint'>");
                    sb.Append("<tr>");
                    sb.Append("<td style='font-size:12px;font-weight:bold;'>Cancellation</td>");
                    sb.Append("</tr>");
                    sb.Append("<td colspan='10' style='border-top:1px solid black'></td>");
                    sb.Append("</tr>");
                    sb.Append("<tr>");
                    sb.Append("<td style='font-size:10px;'>SNo</td>");
                    sb.Append("<td colspan='2' style='font-size:10px;' >SERVICE</td>");
                    sb.Append("<td style='font-size:10px;width:40px;text-align: right;' >QTY</td>");
                    sb.Append("<td style='font-size:10px;padding-left:20px;' >REASON</td>");
                    sb.Append("<td style='font-size:10px;' >CANCELLED BY</td>");
                    sb.Append("<td style='font-size:10px;text-align:right;' >AMOUNT (Rs)</td>");
                    sb.Append("</tr>");
                    sb.Append("<tr>");
                    sb.Append(" <td colspan='10' style='border-top:1px solid black'></td>");
                    sb.Append("</tr>");
                    sb.Append("<tbody>");

                    for (int i = 0; i < lstorderCancel.Count; i++)
                    {
                        sb.Append("<tr style='height:1px'>");
                        sb.Append("<td style='width:10px;font-size:10px;' >" + (i + 1) + "</td>");
                        sb.Append("<td colspan='2' style='font-size:10px;'>" + lstorderCancel[i].TestName + "</td>");
                        sb.Append("<td style='width:10px;font-size:10px;text-align: right;'>" + lstorderCancel[i].Ordqty + " " + lstorderCancel[i].ServiceUom + "</td>");
                        sb.Append("<td style='font-size:10px;padding-left:20px;'>" + lstorderCancel[i].CancelReason + "</td>");
                        sb.Append("<td style='font-size:10px;'>" + Encrypt_Decrypt.Decrypt(lstorderCancel[i].UserName) + "</td>");
                        sb.Append("<td style='font-size:10px;text-align: right;' >" + lstorderCancel[i].Ordtotal + "</td>");
                        sb.Append("</tr>");

                    }

                    totalcancelledamount = Convert.ToDouble(lstorderCancel.Sum(a => a.Ordtotal));
                    Discount = Convert.ToDouble(lstorderCancel.Sum(a => a.Orddiscount));
                    double refund = Convert.ToDouble(lstorder[0].OP_Current_Refund);
                    double Overalldiscount = Convert.ToDouble(lstorder[0].Ord_Granddiscount);
                    sb.Append("<tr>");
                    sb.Append("<td colspan='10' style='border-top:1px solid black'></td>");
                    sb.Append("</tr>");

                    sb.Append("<tr>");
                    sb.Append("<td colspan='5' ></td>");
                    sb.Append("<td style='font-size:10px;'>Total Cancelled Amount </td>");
                    sb.Append("<td style='font-size:10px;text-align: right;'>" + totalcancelledamount + "/-</td>");                  
                    sb.Append("</tr>");
                    if (overalldis == true)
                    {
                        sb.Append("<tr>");
                        sb.Append("<td colspan='5' ></td>");
                        sb.Append("<td style='font-size:10px;'>Discount </td>");
                        sb.Append("<td style='font-size:10px;text-align: right;'>" + Overalldiscount + "/-</td>");
                        sb.Append("</tr>");
                    }
                    else if(Discount > 0)
                    {
                        sb.Append("<tr>");
                        sb.Append("<td colspan='5' ></td>");
                        sb.Append("<td style='font-size:10px;'>Discount </td>");
                        sb.Append("<td style='font-size:10px;text-align: right;'>" + Discount + "/-</td>");
                        sb.Append("</tr>");
                    }


                    //sb.Append("<tr>");
                    //sb.Append("<td colspan='5' ></td>");
                    //sb.Append("<td style='font-size:10px;'>Refund Amt </td>");
                    //sb.Append("<td style='font-size:10px;text-align: right;'>" + refund + "/-</td>");
                    //sb.Append("</tr>");
                    lstrefundprint = _orderRepo.GetRefundamtforReprint(lstresult[0].PatientID, OrderID, HospitalID,ClinicID);
                    if (RefundAmt != 0)
                    {
                       
                        if (lstrefund.Count > 0)
                        {
                            var latestRefund = lstrefund.OrderByDescending(r => r.RefundVoucherID).FirstOrDefault();

                            for (int i = 0; i < lstrefund.Count; i++)
                            {
                                sb.Append("<tr>");
                                sb.Append("<td></td>");
                                sb.Append("<td></td>");
                                sb.Append("<td></td>");
                                sb.Append("<td></td>");
                                sb.Append("<td></td>");
                                sb.Append("<td style='font-size:10px;'>Refunded Amount (Voucher No:" + lstrefund[i].RefundVoucherID + ")</td>");
                                sb.Append("<td style='font-size:10px;text-align: right;'>" + lstrefund[i].Refund_CollectedAmt + "</td>");
                                sb.Append("</tr>");
                            }
                            if (lstrefundprint[0].refundamt > 0)
                            {
                                sb.Append("<tr>");
                                sb.Append("<td></td>");
                                sb.Append("<td></td>");
                                sb.Append("<td></td>");
                                sb.Append("<td></td>");
                                sb.Append("<td></td>");
                                sb.Append("<td style='font-size:10px;'>Remaining Refund Amount</td>");
                                sb.Append("<td style='font-size:10px;text-align: right;'>" + lstrefundprint[0].refundamt.ToString("0.00") + "</td>");
                                sb.Append("</tr>");
                            }
                        }
                    }
                    if (lstresult[0].IsCompanyBill)
                    {
                        sb.Append("<tr>");
                        sb.Append("<td style='font-size:10px;' colspan='3'>Debited to :  " + lstresult[0].GroupName + " <br />");
                        //sb.Append(" Rupees &nbsp;&nbsp;&nbsp;" + NumberToWords.Amounttowords(totalcancelledamount) + " only. <br /> ");
                        sb.Append("Staff Name : " + lstresult[0].FirstName + " " + lstresult[0].SecondName);
                        sb.Append("&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Staff ID : " + lstresult[0].StaffID + "</td>");
                        sb.Append("<td></td>");
                        sb.Append("<td></td>");
                        sb.Append("<td></td>");
                        sb.Append("<td></td>");
                        sb.Append("</tr>");
                    }

                }
                //add new ticket no 315
                sb.Append("<table style='float: left;font-size:14px;width:60%' >");
                sb.Append("</tr>");
                if (hasDiscount)
                {
                    sb.Append("<td colspan='2' style='font-size:12px;text-align:left;'><span style='color:red;font-weight:bold;'>*</span>&nbsp; The amount is only indicative and not directly applied to the line item</td>");
                }                   
                sb.Append("<tr>");
                sb.Append("</table>");


                sb.Append("<table style='float: right;font-weight:bold;font-size:14px;width:30%' >");
                sb.Append("<tr>");
                sb.Append("<td></td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td></td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td></td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td></td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td></td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td></td>");
                sb.Append("</tr>");
                sb.Append("<tr>");

                sb.Append("<td style='text-align:center'>" + Encrypt_Decrypt.Decrypt(lstorder[0].UserName) + "</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='text-align:center'>Bill Prepared By</td>");
                sb.Append("</tr>");
                sb.Append("</table>");

                PrintResult = sb.ToString();

                 //whatsapp ticket work 525
            //List<PatientView> lstPatview = new List<PatientView>();
            //lstPatview.Add(model);
            //HttpContext.Session.SetObjectAsJsonLsit("PatientViewData", lstPatview.ToArray());
            //// HttpContext.Session.SetObjectAsJson("PatientViewData", model);
            //// TempData["Patient"] = model;
            //return RedirectToAction("WhatsappSend", "Patient");


            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(PrintResult);
        }

        private async Task<WhatsAppParameterEntity> Create(WhatsAppParameterEntity parameter)
        {
            await _context.WhatsAppParameter.AddAsync(parameter);
            await _context.SaveChangesAsync();
            return parameter;
        }

        [HttpGet]
        public async Task<IActionResult> Get(int? templateId, long key)
        {
            var entity = await _context.WhatsAppParameter.Where(p => p.TemplateKeyId == templateId && p.ForeignKey == key)
            .FirstOrDefaultAsync() ?? await Create(new WhatsAppParameterEntity
            {
                TemplateKeyId = templateId,
                ForeignKey = key,

            });

            return new JsonResult(new { Id = entity.RowGuid, Path = "/StaticView" });
        }

        [HttpGet]
        public async Task<IActionResult> GetOPOrderWhatsapp(long OrderID, string PatientID, string PatientName)
        {
            var WhatsappDesc = "";
            DataTable dtResult = new DataTable();
            string MobileNumber = "";
            string Ccode = "";
            string FeatureName = "";
            List<FeaturesInfo> lstfeatures = new List<FeaturesInfo>();

            var siteName = _configuration.GetValue<string>("WhatsApp:WhatsAppport");

            // string serverName = Environment.MachineName;
            //string serverName = Dns.GetHostName();
            //IPAddress[] addresses = Dns.GetHostAddresses(serverName);
            long RoleID = Convert.ToInt64(HttpContext.Session.GetString("Roleid"));
            
            lstfeatures = _userRoleRepo.GetAllFeaturesByRoleID(RoleID);

            bool isWhatsappFeaturePresent = lstfeatures.Any(f => f.FeatureName == "OP order Whatsapp");

            if (isWhatsappFeaturePresent)
            {
                try
                {
                    long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                    long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));


                    dtResult = _patientRepo.GetPatientByID(PatientID, HospitalID);
                    MobileNumber = dtResult.Rows[0]["MobileNumber"].ToString();
                    Ccode = dtResult.Rows[0]["CountryCode"].ToString();

                    int? TemplateId = (await _context.WhatsAppTemplateHeader.FirstOrDefaultAsync(p => p.Key == Constants.WhatsApp.Templates.Order))?.Id;

                    var entity = await _context.WhatsAppParameter.Where(p => p.TemplateKeyId == TemplateId && p.ForeignKey == OrderID)
                            .FirstOrDefaultAsync() ?? await Create(new WhatsAppParameterEntity
                            {
                                TemplateKeyId = TemplateId,
                                ForeignKey = OrderID,
                            });

                    var order = await _context.OrderHeader.Where(p => p.OrderId == OrderID).FirstOrDefaultAsync();

                    var template = await _context.WhatsAppTemplate.FirstOrDefaultAsync(p => p.TemplateKeyId == TemplateId && p.HospitalId == (order!.HospitalId ?? 0) && p.ClinicId == (order.ClinicId ?? 0));

                    var fmtString = template == null ? BusinessResource.template_order_bill : (template.FormatString ?? string.Empty);

                    //var url = $"https://localhost:7029/static?templateId={TemplateId}&id={entity.RowGuid} | https://192.168.0.230:8080/static?templateId={TemplateId}&id={entity.RowGuid}";
                    //var url = $"https://localhost:7029/static?templateId={TemplateId}&id={entity.RowGuid} ";

                    // var url = $"https://localhost:7029/static?templateId={TemplateId}&id={entity.RowGuid} |  {siteName}/static?templateId={TemplateId}&id={entity.RowGuid}";

                    var url = $"{siteName}/static?templateId={TemplateId}&id={entity.RowGuid}";



                    //WhatsappDesc = string.Format(fmtString, PatientName, PatientID, "", url);
                    if (template != null)
                    {
                        WhatsappDesc = string.Format(fmtString, PatientName, PatientID, "", url);
                    }
                    else
                    {
                        WhatsappDesc = string.Empty;
                    }
                }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

        }
            return new JsonResult(new
            {
                Ccode = Ccode,
                MobileNumber = MobileNumber,
                Message = WhatsappDesc
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetIPOrderWhatsapp(long OrderID, string PatientID, string PatientName)
        {
            var WhatsappDesc = "";
            DataTable dtResult = new DataTable();
            string MobileNumber = "";
            string FeatureName = "";
            string Ccode = "";
            List<FeaturesInfo> lstfeatures = new List<FeaturesInfo>();

            var siteName = _configuration.GetValue<string>("WhatsApp:WhatsAppport");

            long RoleID = Convert.ToInt64(HttpContext.Session.GetString("Roleid"));
            lstfeatures = _userRoleRepo.GetAllFeaturesByRoleID(RoleID);
            bool isWhatsappFeaturePresent = lstfeatures.Any(f => f.FeatureName == "IP order Whatsapp");
            if (isWhatsappFeaturePresent)
            {

                try
                {
                    long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                    long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));


                    dtResult = _patientRepo.GetPatientByID(PatientID, HospitalID);
                    MobileNumber = dtResult.Rows[0]["MobileNumber"].ToString();
                    Ccode = dtResult.Rows[0]["CountryCode"].ToString();
                    int? TemplateId = (await _context.WhatsAppTemplateHeader.FirstOrDefaultAsync(p => p.Key == Constants.WhatsApp.Templates.IPOrder))?.Id;

                    var entity = await _context.WhatsAppParameter.Where(p => p.TemplateKeyId == TemplateId && p.ForeignKey == OrderID)
                            .FirstOrDefaultAsync() ?? await Create(new WhatsAppParameterEntity
                            {
                                TemplateKeyId = TemplateId,
                                ForeignKey = OrderID,
                            });

                    var order = await _context.OrderHeader.Where(p => p.OrderId == OrderID).FirstOrDefaultAsync();

                    var template = await _context.WhatsAppTemplate.FirstOrDefaultAsync(p => p.TemplateKeyId == TemplateId && p.HospitalId == (order!.HospitalId ?? 0) && p.ClinicId == (order.ClinicId ?? 0));

                    var fmtString = template == null ? BusinessResource.template_order_bill : (template.FormatString ?? string.Empty);

                    // var url = $"https://localhost:7029/static?templateId={TemplateId}&id={entity.RowGuid} | http://test.knockdok.viyaltech.com/static?templateId={TemplateId}&id={entity.RowGuid}";
                    //var url = $"https://localhost:7029/static?templateId={TemplateId}&id={entity.RowGuid} ";

                    var url = $"{siteName}/static?templateId={TemplateId}&id={entity.RowGuid}";
                    //WhatsappDesc = string.Format(fmtString, PatientName, PatientID, "", url);


                    if (template != null)
                    {
                        WhatsappDesc = string.Format(fmtString, PatientName, PatientID, "", url);
                    }
                    else
                    {
                        WhatsappDesc = string.Empty;
                    }

                }
                catch (Exception ex)
                {
                    _errorlog.WriteErrorLog(ex.ToString());
                }
            }
            return new JsonResult(new
            {
                Ccode = Ccode,
                MobileNumber = MobileNumber,
                Message = WhatsappDesc
            });
        }

        [HttpGet]
        public async Task<IActionResult> OrderReprintwhatsapp(long OrderID, string PatientID, string PatientName)
        {
            var WhatsappDesc = "";
            DataTable dtResult = new DataTable();
            string MobileNumber = "";
            string Ccode = "";
            var siteName = _configuration.GetValue<string>("WhatsApp:WhatsAppport");


            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));


                dtResult = _patientRepo.GetPatientByID(PatientID, HospitalID);
                MobileNumber = dtResult.Rows[0]["MobileNumber"].ToString();
                Ccode = dtResult.Rows[0]["CountryCode"].ToString();

                int? TemplateId = (await _context.WhatsAppTemplateHeader.FirstOrDefaultAsync(p => p.Key == Constants.WhatsApp.Templates.Order))?.Id;

                var entity = await _context.WhatsAppParameter.Where(p => p.TemplateKeyId == TemplateId && p.ForeignKey == OrderID)
                        .FirstOrDefaultAsync() ?? await Create(new WhatsAppParameterEntity
                        {
                            TemplateKeyId = TemplateId,
                            ForeignKey = OrderID,
                        });

                var order = await _context.OrderHeader.Where(p => p.OrderId == OrderID).FirstOrDefaultAsync();

                var template = await _context.WhatsAppTemplate.FirstOrDefaultAsync(p => p.TemplateKeyId == TemplateId && p.HospitalId == (order!.HospitalId ?? 0) && p.ClinicId == (order.ClinicId ?? 0));

                var fmtString = template == null ? BusinessResource.template_order_bill : (template.FormatString ?? string.Empty);

               // var url = $"https://localhost:7029/static?templateId={TemplateId}&id={entity.RowGuid} | http://test.knockdok.viyaltech.com/static?templateId={TemplateId}&id={entity.RowGuid}";
               // var url = $"https://localhost:7029/static?templateId={TemplateId}&id={entity.RowGuid} ";

                var url = $"{siteName}/static?templateId={TemplateId}&id={entity.RowGuid}";

                //WhatsappDesc = string.Format(fmtString, PatientName, PatientID, "", url);


                if (template != null)
                {
                    WhatsappDesc = string.Format(fmtString, PatientName, PatientID, "", url);
                }
                else
                {
                    WhatsappDesc = string.Empty; 
                }


            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return new JsonResult(new
            {
                Ccode= Ccode,
                MobileNumber = MobileNumber,
                Message = WhatsappDesc
            });
        }

        [HttpGet]
        public JsonResult GetIPOrderReprint(long OrderID)
        {
            string PrintResult = "";
            StringBuilder sb = new StringBuilder();
            List<MyPatient> lstresult = new List<MyPatient>();
            List<HospitalMaster> lstHospital = new List<HospitalMaster>();
            List<OrderReprint> lstorder = new List<OrderReprint>();
            List<TestView> lstPackageTest = new List<TestView>();
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
                long ClinicID = logins[0].ClinicID;
                lstHospital = _hospitalRepo.GetClinicByClinicID(ClinicID);
                lstresult = _orderRepo.GetOrderPatientlist(OrderID, HospitalID);
                lstorder = _orderRepo.GetOrderslist(OrderID, HospitalID);
                var imageString = "";

                if (lstHospital[0].CliniclLogo != null)
                {
                    imageString = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(lstHospital[0].CliniclLogo));
                }
                sb.Append("<table style='width:95%;'");
                sb.Append("<tr>");
                sb.Append("<td style = 'width:65%'>");
                sb.Append("<table ");
                sb.Append("<tr>");
                sb.Append("<td style='text-align:left;font-size:20px;'>" + lstHospital[0].ClinicName + "</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='text-align:left;font-size:12px;'>" + lstHospital[0].ClinicAddress + "</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='text-align:left;font-size:12px;'>" + lstHospital[0].ClinicAddress1 + "</td>");
                sb.Append("</tr>");
                sb.Append("</table>");
                sb.Append("</td>");
                sb.Append("<td style = 'width:15%;' >");
                sb.Append("<table ");
                sb.Append("<tr>");
                sb.Append("<td style='text-align:right;font-size:12px;'>Phone:" + lstHospital[0].ClinicMobileNo + "</td>");
                sb.Append("</tr>");
                if (lstHospital[0].HospitalEmail != "")
                {
                    sb.Append("<tr>");
                    sb.Append("<td style='text-align:right;font-size:12px;'>Email:" + lstHospital[0].EmailAddress + "</td>");
                    sb.Append("</tr>");
                }

                if (lstHospital[0].HospitalWebsite1 != "")
                {
                    sb.Append("<tr>");
                    sb.Append("<td style='text-align:right;font-size:12px;'>Website:" + lstHospital[0].HospitalWebsite1 + "</td>");
                    sb.Append("</tr>");
                }
                sb.Append("</table>");
                sb.Append("</td>");
                sb.Append("<td style = 'width:20%'>");
                sb.Append("<table ");
                sb.Append("<tr>");
                sb.Append("<td  style='border-left-color: white;border-right-color: white;border-top-color: white;'><img src='" + imageString + "' width='90%' style='margin-left: 25px;'></td>");
                sb.Append("</tr>");
                sb.Append("</table>");
                sb.Append("</td>");
                sb.Append("</tr>");
                sb.Append("  <tr>");
                sb.Append(" <td colspan='3' style='font-weight: bold;border-top: solid 1px black;'></td>");
                sb.Append("  </tr>");
                sb.Append("</table>");

                #region table1

                sb.Append("   <table style='float:left;font-size:10px;width:50%;' class='OrederReprint'>");
                sb.Append(" <tr><td>UHID No</td>");
                sb.Append("    <td>:</td>");
                sb.Append(" <td style='font-size:10px;'>" + lstresult[0].PatientID + "</td> </tr>");
                sb.Append(" <tr><td>Patient Name</td> ");
                sb.Append("    <td>:</td>");
                sb.Append(" <td style='font-size:10px;'>" + lstresult[0].FirstName + " " + lstresult[0].SecondName + "</td> </tr>");
                sb.Append("      <td>Age  </td>");
                sb.Append("      <td>:</td>");
                sb.Append("     <td style='font-size:10px;'>" + lstresult[0].Age + "</td>");
                sb.Append(" </tr>  <tr>");
                sb.Append("      <td>Gender  </td>");
                sb.Append("      <td>:</td>");
                sb.Append("     <td style='font-size:10px;'>" + lstresult[0].Gender + " </td>");
                sb.Append("  </tr>");
                sb.Append("  <tr>");
                sb.Append("      <td>Cell No  </td>");
                sb.Append("      <td>:</td>");
                sb.Append("     <td style='font-size:10px;'>" + lstresult[0].MobileNumber + " </td>");
                sb.Append("  </tr>");
                //if (sefcmp == "Y")
                //{
                //    sb.Append(" <tr><td>Staff ID</td> ");
                //    sb.Append("    <td>:</td>");
                //    sb.Append(" <td style='font-size:10px;'>" + ds.Tables[1].Rows[0]["HIS_StaffCode"] + "</td> </tr>");

                //    sb.Append(" <tr><td>Company</td> ");
                //    sb.Append("    <td>:</td>");
                //    sb.Append(" <td colspan='3' style='font-size:10px;width:250px;'>" + ds.Tables[1].Rows[0]["HIS_PanelName"] + "</td> </tr>");
                //}
                sb.Append(" </table>");
                #endregion

                #region table2

                string font1 = "\"Bar-Code 39\"";
                sb.Append("   <table style='float: right;font-size:10px;width:50%;' class='OrederReprint'>");
                sb.Append("       <tr>");
                sb.Append("        <td colspan='3' style='font: bold; margin-top:-20px; font-size: 16px;font-family:" + font1 + ";'>*" + lstresult[0].PatientID + "*</td> "); //+ ds.Tables[0].Rows[0]["Lis_Patient_Id"].ToString() +
                sb.Append("    </tr>");
                sb.Append("       <tr>");
                sb.Append("         <td>Bill No</td>");
                sb.Append("        <td>:</td>");
                sb.Append("        <td style='font-size:10px;'>" + lstresult[0].PatOrderID + " </td>");
                //sb.Append("        <td style='font-size:10px;'>" + lstresult[0].BillNo + " </td>");
                sb.Append("    </tr>");
                sb.Append("     <tr>");
                sb.Append("        <td>Bill Date </td>");
                sb.Append("       <td>:</td>");
                sb.Append("     <td style='font-size:10px;'>" + lstresult[0].BillDate + "</td>");
                sb.Append("   </tr>");
                sb.Append("   <tr>");
                sb.Append("    <td>Admit Doctor Name</td>");
                sb.Append("    <td>:</td>");
                sb.Append("   <td style='font-size:10px;'>" + lstresult[0].DoctorName + "</td>");
                sb.Append("  </tr>");
                if (lstresult[0].CancelStatus == 2)
                {
                    sb.Append("   <tr>");
                    sb.Append("      <td style='font-weight:bold;'> (Cancelled) </td>");
                    sb.Append("      <td></td>");
                    sb.Append("     <td style='font-size:10px;'></td>");
                    sb.Append("  </tr>");
                }
                else
                {
                    sb.Append("   <tr>");
                    sb.Append("      <td>  </td>");
                    sb.Append("      <td></td>");
                    sb.Append("     <td style='font-size:10px;'></td>");
                    sb.Append("  </tr>");
                }

                //if (sefcmp == "Y")
                //{
                //    sb.Append(" <tr><td>Department</td> ");
                //    sb.Append("    <td>:</td>");
                //    sb.Append(" <td style='font-size:10px;'>" + ds.Tables[1].Rows[0]["HIS_DepartmentCode"] + "</td> </tr>");
                //}

                sb.Append("</table>");
                #endregion

                sb.Append("<table style='width:95%' class='OrederReprint'>");
                sb.Append("<tr>");
                sb.Append("<td colspan='8' style='border-top:1px solid black'></td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='font-size:10px;'>SNo</td>");
                sb.Append("<td colspan='2' style='font-size:10px;' >SERVICE</td>");
                sb.Append("<td style='font-size:10px;text-align: left;' >DOCTOR</td>");
                sb.Append("<td style='font-size:10px;width:40px;text-align: right;' >QTY</td>");
                sb.Append("<td colspan='2' style='font-size:10px;width:60px;text-align: right;' >RATE</td>");
                sb.Append("<td style='font-size:10px;text-align: right;display:none;' >DISCOUNT</td>");
                sb.Append("<td style='font-size:10px;text-align: right;' >AMOUNT (Rs)</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append(" <td colspan='8' style='border-top:1px solid black'></td>");
                sb.Append("</tr>");
                sb.Append("<tbody>");

                for (int i = 0; i < lstorder.Count; i++)
                {
                    int PackageID = lstorder[i].PackageID;
                    if (PackageID > 0)
                    {
                        lstPackageTest = _orderRepo.GetPackageTestDetails(PackageID, HospitalID);
                    }
                    sb.Append("<tr style='height:1px'>   ");
                    sb.Append(" <td style='width:10px;font-size:10px;' >" + lstorder[i].SNO + "</td>   ");
                    sb.Append(" <td colspan='2' style='font-size:10px;'>" + lstorder[i].TestName + "</td>   ");
                    sb.Append(" <td style='font-size:10px;text-align: left;'>" + lstorder[i].DoctorName + "</td>   ");
                    sb.Append(" <td style='width:10px;font-size:10px;text-align: right;'>" + lstorder[i].Ordqty + " " + lstorder[i].ServiceUom + "</td>");
                    sb.Append(" <td colspan='2' style='width:10px;font-size:10px;text-align: right;'>" + lstorder[i].Ordprice + "</td>   ");
                    sb.Append(" <td style='font-size:10px;text-align: right;display:none;'>" + lstorder[i].Orddiscount + "</td>   ");
                    sb.Append(" <td style='font-size:10px;text-align: right;' >" + lstorder[i].Ordtotal + "</td>   ");
                    sb.Append("</tr>   ");
                    if (lstPackageTest.Count > 0)
                    {
                        for (int count = 0; count < lstPackageTest.Count; count++)
                        {
                            sb.Append("<tr style='height:1px'>");
                            sb.Append("<td style='width:10px;font-size:10px;' ></td>");
                            sb.Append("<td colspan='2' style='font-size:10px;'>" + lstPackageTest[count].TestName + "</td>");
                            sb.Append("<td style='width:10px;font-size:10px;text-align: right;'></td>");
                            sb.Append("<td style='width:10px;font-size:10px;text-align: right;'></td>");
                            sb.Append("<td style='font-size:10px;text-align: right;'></td>");
                            sb.Append("<td style='font-size:10px;text-align: right;' ></td>");
                            sb.Append("</tr>");
                        }
                        lstPackageTest.Clear();
                    }
                }
                sb.Append("<tr>");
                sb.Append(" <td colspan='8' style='border-top:1px solid black'></td>");
                sb.Append("</tr>");
                sb.Append("<tr>");

                double cashamount = Convert.ToDouble(lstorder[0].CashReceivedAmt);
                double grandtotal = Convert.ToDouble(lstorder[0].Ord_Grandtotal);
                double chequeamount = Convert.ToDouble(lstorder[0].ChequeAmt);
                double cardamount = Convert.ToDouble(lstorder[0].CreditCardAmt) + Convert.ToDouble(lstorder[0].DebitCardAmt);
                double granddiscount = Convert.ToDouble(lstorder[0].Ord_Granddiscount);
                double collectedamount = Convert.ToDouble(lstorder[0].RECIEVEDAMT);
                double pendingamount = Convert.ToDouble(lstorder[0].Currentpendingamount);
                double bankamount = Convert.ToDouble(lstorder[0].ThroughBankAmt);
                double RefundAmt = Convert.ToDouble(lstorder[0].OP_Current_Refund);

                //if (cashamount == 0.00)
                //{
                sb.Append("<td></td>");
                sb.Append("<td></td>");
                sb.Append("<td></td>");
                sb.Append("<td></td>");
                sb.Append("<td></td>");
                //}
                //else
                //{
                //    sb.Append(" <td colspan='2' style='font-weight:bold;font-size:10px;'>Cash  Amt</td>   ");
                //    sb.Append(" <td style='font-weight:bold;font-size:10px;'>" + cashamount + ".00/-</td>   ");
                //    sb.Append("<td colspan='2'></td>");
                //}

                sb.Append(" <td style='font-weight:bold;font-size:10px;'> </td>   ");
                sb.Append(" <td style='font-weight:bold;font-size:10px;text-align: right;'>Total Bill Amt</td>   ");
                sb.Append(" <td style='font-weight:bold;font-size:10px;text-align: right;'>" + grandtotal.ToString("0.00") + "/-</td>   ");
                sb.Append("</tr>   ");
                sb.Append("<tr>   ");

                //if (chequeamount != 0)
                //{
                //    sb.Append(" <td colspan='2' style='font-weight:bold;font-size:10px;'>Cheque Amt </td>   ");
                //    sb.Append(" <td style='font-weight:bold;font-size:10px;'>" + chequeamount + ".00/-</td>   ");
                //    sb.Append(" <td colspan='2'></td>   ");
                //}
                //else
                //{
                //    sb.Append(" <td></td>   ");
                //    sb.Append(" <td></td>   ");
                //    sb.Append(" <td></td>   ");
                //    sb.Append(" <td></td>   ");
                //    sb.Append(" <td></td>   ");
                //}

                //sb.Append(" <td style='font-size:10px;'>Discount</td>   ");
                //sb.Append(" <td style='font-size:10px;text-align: right;'>" + granddiscount + ".00/-</td>   ");

                //sb.Append("</tr>   ");
                //sb.Append("<tr>   ");
                //if (cardamount != 0.00)
                //{
                //    sb.Append("<td colspan='2' style='font-weight:bold;font-size:10px;'>Card Amt</td>");
                //    sb.Append("<td style='font-weight:bold;font-size:10px;'>" + cardamount + ".00/-</td>");
                //    sb.Append("<td colspan='2'></td>");
                //}
                //else
                //{
                //    sb.Append("<td></td>");
                //    sb.Append("<td></td>");
                //    sb.Append("<td></td>");
                //    sb.Append("<td></td>");
                //    sb.Append("<td></td>");
                //}

                //sb.Append("</tr>   ");
                //sb.Append("<tr>   ");

                //if (bankamount == 0.00)
                //{
                //    sb.Append(" <td></td>   ");
                //    sb.Append(" <td></td>   ");
                //    sb.Append(" <td></td>   ");
                //    sb.Append(" <td></td>   ");
                //    sb.Append(" <td></td>   ");
                //}
                //else
                //{
                //    sb.Append(" <td colspan='2' style='font-weight:bold;font-size:10px;'>Bank Amt </td>   ");
                //    sb.Append(" <td style='font-weight:bold;font-size:10px;'>" + bankamount + ".00/-</td>   ");
                //    sb.Append(" <td colspan='2'></td>   ");
                //}

                //sb.Append(" <td style='font-size:10px;'>Collected Amt</td>   ");
                //sb.Append(" <td style='font-size:10px;text-align: right;'>" + collectedamount + ".00/-</td>   ");

                //sb.Append("</tr>   ");
                //sb.Append("<tr>   ");
                //sb.Append(" <td colspan='2'></td>   ");
                //sb.Append(" <td ></td>   ");
                //sb.Append("<td colspan='2'></td>");
                //if (pendingamount != 0)
                //{
                //    sb.Append(" <td style='font-size:10px;'>Pending Amt</td>   ");
                //    sb.Append(" <td style='font-size:10px;text-align: right;'>" + pendingamount + ".00/-</td>   ");
                //}
                //sb.Append("</tr>   ");

                //sb.Append("<tr>   ");
                //sb.Append(" <td colspan='2'></td>   ");
                //sb.Append(" <td ></td>   ");
                //sb.Append("<td colspan='2'></td>");
                //if (RefundAmt != 0)
                //{
                //    sb.Append(" <td style='font-size:10px;'>Refund Amt</td>   ");
                //    sb.Append(" <td style='font-size:10px;text-align: right;'>" + RefundAmt + ".00/-</td>   ");
                //}
                sb.Append("</tr>   ");

                sb.Append("<tr >   ");
                sb.Append("<td></td>");
                sb.Append(" <td style='font-weight:bold;font-size:12px;'>Rupees &nbsp;&nbsp;&nbsp;" + NumberToWords.Amounttowords(grandtotal) + " only </td>   ");
                sb.Append("</tr>   ");
                sb.Append("<tr>   ");
                sb.Append(" <td colspan='8' style='border-top:1px solid black'></td>   ");
                sb.Append("</tr>   ");
                sb.Append(" </tbody>   ");
                sb.Append("</table>   ");

                sb.Append("<table  style='float: right;font-weight:bold;font-size:14px;width:30%' >");
                sb.Append("<tr>");
                sb.Append("<td></td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td></td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td></td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td></td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td></td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td></td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='text-align:center'>" + Encrypt_Decrypt.Decrypt(lstorder[0].UserName) + "</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='text-align:center'>Bill Prepared By</td>");
                sb.Append("</tr>");
                sb.Append("</table>");

                PrintResult = sb.ToString();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(PrintResult);
        }
        [HttpGet]
        public JsonResult GetTodaDuePatients(string RowCount, int pageIndex,long ClinicID)
        {
            List<DuePatient> orderPatient = new List<DuePatient>();
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            try
            {
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                string StartDatetime = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + "00:00:00";
                string EndDatetime = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + "23:59:59";
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                int UserID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));// add userseqid ticket no 225
                List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");// add userseqid ticket no 225
                ClinicID = logins[0].ClinicID;// add userseqid ticket no 225    

                orderPatient = _orderRepo.GetTodayDuePatients(StartDatetime, EndDatetime, RowCount, pageIndex, out int i, HospitalID, ClinicID);
                if (orderPatient.Count > 0)
                {
                    orderPatient[0].CurrentIndex = pageIndex;
                    double pageCount = (double)((decimal)i / Convert.ToDecimal(RowCount));
                    orderPatient[0].TotalPageCount = (int)Math.Ceiling(pageCount);
                    orderPatient[0].TotalRecordCount = i;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(orderPatient);
        }
        [HttpGet]
        public JsonResult GetTodayDuePatientsSearch(string Fromdate, string Todate, string Search, string Days, string PatientType, string RowCount, int pageIndex,long ClinicID)
        {
            List<DuePatient> orderPatient = new List<DuePatient>();
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            try
            {
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                if (Fromdate != null && Todate != null)
                {
                    string[] FromDatesplit = Fromdate.Split("/");
                    string[] ToDatesplit = Todate.Split("/");
                    Fromdate = FromDatesplit[2] + "-" + FromDatesplit[1] + "-" + FromDatesplit[0] + " " + "00:00:00";
                    Todate = ToDatesplit[2] + "-" + ToDatesplit[1] + "-" + ToDatesplit[0] + " " + "23:59:59";
                }
                if (Fromdate == null && Todate == null)
                {
                    if (Days == "Today")
                    {
                        Fromdate = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + "00:00:00";
                        Todate = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + "23:59:59";
                    }
                    else if (Days == "2 Days")
                    {
                        Fromdate = timezoneUtility.GetDateBytimezonetwodays(Timezoneid) + " " + "00:00:00";
                        Todate = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + "23:59:59";
                    }
                    else if (Days == "7 Days")
                    {
                        Fromdate = timezoneUtility.GetDateBytimezonesevendays(Timezoneid) + " " + "00:00:00";
                        Todate = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + "23:59:59";
                    }
                }
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                int UserID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));// add userseqid ticket no 225
                List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");// add userseqid ticket no 225
                ClinicID = logins[0].ClinicID;// add userseqid ticket no 225
                orderPatient = _orderRepo.GetTodayDuePatientsSearch(Fromdate, Todate, Search, Days, PatientType, RowCount, pageIndex, out int i, HospitalID, ClinicID);
                if (orderPatient.Count > 0)
                {
                    orderPatient[0].CurrentIndex = pageIndex;
                    double pageCount = (double)((decimal)i / Convert.ToDecimal(RowCount));
                    orderPatient[0].TotalPageCount = (int)Math.Ceiling(pageCount);
                    orderPatient[0].TotalRecordCount = i;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(orderPatient);
        }
        //[HttpGet]
        //public JsonResult GetTodayRefundPatients(long ClinicID)
        //{
        //    List<RefundPatient> orderPatient = new List<RefundPatient>();
        //    TimezoneUtility timezoneUtility = new TimezoneUtility();
        //    try
        //    {
        //        string Timezoneid = HttpContext.Session.GetString("TimezoneID");
        //        if (Timezoneid == "" || Timezoneid == null)
        //            Timezoneid = "India Standard Time";
        //        string StartDatetime = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + "00:00:00";
        //        string EndDatetime = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + "23:59:59";
        //        long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
        //        int UserID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));// add userseqid ticket no 225
        //        List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");// add userseqid ticket no 225
        //        ClinicID = logins[0].ClinicID;// add userseqid ticket no 225

        //        orderPatient = _orderRepo.GetTodayRefundPatients(StartDatetime, EndDatetime, HospitalID, ClinicID);
        //    }
        //    catch (Exception ex)
        //    {
        //        _errorlog.WriteErrorLog(ex.ToString());
        //    }
        //    return Json(orderPatient);
        //}
        [HttpGet]
        public JsonResult GetTodayRefundPatientsSearch(string Fromdate, string Todate, string Search, string Days, string PatientType, string RowCount,int pageIndex, long ClinicID)
        {
            List<RefundPatient> orderPatient = new List<RefundPatient>();
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            try
            {
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                if (Fromdate != null && Todate != null)
                {
                    string[] FromDatesplit = Fromdate.Split("/");
                    string[] ToDatesplit = Todate.Split("/");
                    Fromdate = FromDatesplit[2] + "-" + FromDatesplit[1] + "-" + FromDatesplit[0] + " " + "00:00:00";
                    Todate = ToDatesplit[2] + "-" + ToDatesplit[1] + "-" + ToDatesplit[0] + " " + "23:59:59";
                }
                if (Fromdate == null && Todate == null)
                {
                    if (Days == "Today")
                    {
                        Fromdate = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + "00:00:00";
                        Todate = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + "23:59:59";
                    }
                    else if (Days == "2 Days")
                    {
                        Fromdate = timezoneUtility.GetDateBytimezonetwodays(Timezoneid) + " " + "00:00:00";
                        Todate = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + "23:59:59";
                    }
                    else if (Days == "7 Days")
                    {
                        Fromdate = timezoneUtility.GetDateBytimezonesevendays(Timezoneid) + " " + "00:00:00";
                        Todate = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + "23:59:59";
                    }
                }
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                int UserID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));// add userseqid ticket no 225
                List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");// add userseqid ticket no 225
                ClinicID = logins[0].ClinicID;// add userseqid ticket no 225
                orderPatient = _orderRepo.GetTodayRefundPatientsSearch(Fromdate, Todate, Search, Days, PatientType, RowCount, pageIndex, out int i, HospitalID, ClinicID);
                if (orderPatient.Count > 0)
                {
                    orderPatient[0].CurrentIndex = pageIndex;
                    double pageCount = (double)((decimal)i / Convert.ToDecimal(RowCount));
                    orderPatient[0].TotalPageCount = (int)Math.Ceiling(pageCount);
                    orderPatient[0].TotalRecordCount = i;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(orderPatient);
        }
        [HttpGet]
        public JsonResult GetTestDetails(long OrderID,string PatientID)
        {
            List<TestBinding> TestDetails = new List<TestBinding>();
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                TestDetails = _orderRepo.GetTestDetails(HospitalID, OrderID, PatientID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(TestDetails);
        }
        [HttpGet]
        public JsonResult GetClinicIsBedCalc()
        {
            List<ClinicMaster> lst = new List<ClinicMaster>();
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
                lst = _orderRepo.GetClinicIsBedCalc(HospitalID, ClinicID);

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lst);
        }
        [HttpGet]
        public async Task<JsonResult> GetClinicIsactiveDetails(long HospitalID,long ClinicID)
        {
            List<ClinicMaster> lst = new List<ClinicMaster>();
            try
            {               
                lst = _orderRepo.GetClinicIsactiveDetails(HospitalID, ClinicID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lst);
        }
        [HttpGet] 
        public JsonResult GetIpOrderandAdvanceAmtByAdmitID(int AdmitID)
        {
            List<IPBillandAdvDtl> TestDetails = new List<IPBillandAdvDtl>();
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                TestDetails = _orderRepo.GetIpOrderandAdvanceAmtByAdmitID(AdmitID, HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(TestDetails);
        }
        [HttpGet]
        public JsonResult GetAllIporderDtlbyAdmitID(int AdmitID)
        {
            List<IPOrderDtl> TestDetails = new List<IPOrderDtl>();
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                TestDetails = _orderRepo.GetAllIporderDtlbyAdmitID(AdmitID, HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(TestDetails);
        }

        #region Order Entry Screen Function 
        [HttpGet]
        public JsonResult GetPatientAmountDtl(int AdmintID)
        {
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<long> lstResult = new List<long>();
            try
            {
                long AdvanceAmount = _orderRepo.GetAdvanceTotalByAdmitID(AdmintID, HospitalId);
                long OrderAmount = _orderRepo.GetIPTotalOrderAmtByAdmitID(AdmintID, HospitalId);
                lstResult.Add(AdvanceAmount);
                lstResult.Add(OrderAmount);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpGet]
        public JsonResult GetOrderTestByTestID(long TestId, string Gender, string PatientID, bool IsBillCredit, long ReferredByID,
            long GroupId)
        {
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
            List<TestOrderBinding> lstResult = new List<TestOrderBinding>();
            List<TestOrderBinding> lstClincResult = new List<TestOrderBinding>();
            List<CorporateMaster> lstCorporate = new List<CorporateMaster>();
            List<DoctorMaster> lstDoctor = new List<DoctorMaster>();
            try
            {
                string Startdate = DateTime.Now.ToString("yyyy-MM-dd 00:00:00");
                string Enddate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                if (GroupId > 0)
                {
                    lstResult = _orderRepo.GetGroupOrderTestByTestID(TestId, HospitalId, Gender, GroupId, ClinicID);
                }
                else if (!IsBillCredit)
                {
                    if (ReferredByID > 0)
                    {
                        lstCorporate = _corporateMasterRepo.GetCorporateMasterCorpId(HospitalId, ReferredByID);
                        if (lstCorporate.Count > 0)
                        {
                            if (lstCorporate[0].CorporateType == 1)
                            {
                                lstResult = _orderRepo.GetOrderTestByTestID(TestId, HospitalId, Gender);
                            }
                            else if (lstCorporate[0].CorporateType == 2)
                            {
                                lstResult = _orderRepo.GetReferralOrderTestByTestID(TestId, HospitalId, Gender, ReferredByID);
                                if (lstResult.Count == 0)
                                {
                                    lstResult = _orderRepo.GetOrderTestByTestID(TestId, HospitalId, Gender);
                                }
                            }
                        }
                    }
                    else
                    {
                        lstResult = _orderRepo.GetOrderTestByTestID(TestId, HospitalId, Gender);
                        List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
                        ClinicID = logins[0].ClinicID;
                        lstClincResult = _orderRepo.GetClinicRateByTestId(TestId, HospitalId, ClinicID);
                        if (lstClincResult.Count > 0)
                        {
                            lstResult[0].TestRateCommon = lstClincResult[0].TestRateCommon;
                            lstResult[0].IPRate = lstClincResult[0].IPRate;
                        }
                        else
                        {
                            lstResult[0].TestRateCommon = 0;
                            lstResult[0].IPRate = 0;
                        }
                    }
                }
                else
                {
                    if (ReferredByID > 0)
                    {
                        lstResult = _orderRepo.GetReferralOrderTestByTestID(TestId, HospitalId, Gender, ReferredByID);
                        if (lstResult.Count == 0)
                        {
                            lstResult = _orderRepo.GetOrderTestByTestID(TestId, HospitalId, Gender);
                        }
                    }
                }

                bool CheckTestIDExistToday = _orderRepo.CheckTestIDExistToday(TestId, HospitalId, Startdate, Enddate, PatientID);
                if (lstResult.Count > 0)
                {
                    lstResult[0].IsTestExist = CheckTestIDExistToday;
                }
                lstDoctor = _patientRepo.GetDoctorByHospitalID(HospitalId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new { Test = lstResult, Doctor = lstDoctor });
        }
        [HttpGet]
        public JsonResult GetPlaceOrderTestByTestID(long TestId, string Gender, bool IsBillCredit, long ReferredByID, long GroupId)
        {
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
            List<TestOrderBinding> lstResult = new List<TestOrderBinding>();
            List<TestOrderBinding> lstClincResult = new List<TestOrderBinding>();
            List<CorporateMaster> lstCorporate = new List<CorporateMaster>();
            List<DoctorMaster> lstDoctor = new List<DoctorMaster>();
            try
            {
                string Startdate = DateTime.Now.ToString("yyyy-MM-dd 00:00:00");
                string Enddate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                if (GroupId > 0)
                {
                    lstResult = _orderRepo.GetGroupOrderTestByTestID(TestId, HospitalId, Gender, GroupId, ClinicID);
                }
                else if (!IsBillCredit)
                {
                    if (ReferredByID > 0)
                    {
                        lstCorporate = _corporateMasterRepo.GetCorporateMasterCorpId(HospitalId, ReferredByID);
                        if (lstCorporate.Count > 0)
                        {
                            if (lstCorporate[0].CorporateType == 1)
                            {
                                lstResult = _orderRepo.GetOrderTestByTestID(TestId, HospitalId, Gender);
                            }
                            else if (lstCorporate[0].CorporateType == 2)
                            {
                                lstResult = _orderRepo.GetReferralOrderTestByTestID(TestId, HospitalId, Gender, ReferredByID);
                                if (lstResult.Count == 0)
                                {
                                    lstResult = _orderRepo.GetOrderTestByTestID(TestId, HospitalId, Gender);
                                }
                            }
                        }
                    }
                    else
                    {
                        lstResult = _orderRepo.GetOrderTestByTestID(TestId, HospitalId, Gender);
                        List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
                        ClinicID = logins[0].ClinicID;
                        lstClincResult = _orderRepo.GetClinicRateByTestId(TestId, HospitalId, ClinicID);
                        if (lstClincResult.Count > 0)
                        {
                            lstResult[0].TestRateCommon = lstClincResult[0].TestRateCommon;
                            lstResult[0].IPRate = lstClincResult[0].IPRate;
                        }
                        else
                        {
                            lstResult[0].TestRateCommon = 0;
                            lstResult[0].IPRate = 0;
                        }
                    }
                }
                else
                {
                    if (ReferredByID > 0)
                    {
                        lstResult = _orderRepo.GetReferralOrderTestByTestID(TestId, HospitalId, Gender, ReferredByID);
                        if (lstResult.Count == 0)
                        {
                            lstResult = _orderRepo.GetOrderTestByTestID(TestId, HospitalId, Gender);
                        }
                    }
                }
                lstResult[0].IsTestExist = false;
                lstDoctor = _patientRepo.GetDoctorByHospitalID(HospitalId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new { Test = lstResult, Doctor = lstDoctor });
        }
        [HttpGet]
        public JsonResult GetPlaceIPOrderTestByTestID(long TestId, string Gender, string IsInsurance, string Insurance_Id,
            string IsCompany, long CompanyID)
        {
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
            List<TestOrderBinding> lstResult = new List<TestOrderBinding>();
            List<TestOrderBinding> lstClincResult = new List<TestOrderBinding>();
            List<TestOrderBinding> lstActive = new List<TestOrderBinding>();
            List<DoctorMaster> lstDoctor = new List<DoctorMaster>();
            try
            {
                lstActive = _orderRepo.GetHospitalServiceActive(TestId, HospitalId, Gender);
                string Startdate = DateTime.Now.ToString("yyyy-MM-dd 00:00:00");
                string Enddate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                if (IsInsurance.Equals("true"))
                {
                    long InsuranceID = Convert.ToInt64(Insurance_Id);
                    lstResult = _orderRepo.GetInsuranceTestTestID(TestId, HospitalId, Gender, InsuranceID, ClinicID);
                    if (lstResult.Count == 0)
                    {
                        lstResult = _orderRepo.GetOrderTestByTestID(TestId, HospitalId, Gender);
                        if (lstResult.Count > 0)
                        {
                            lstResult[0].IsInsurance = false;
                            lstResult[0].InsuranceID = 0;
                        }
                    }
                    else
                    {
                        lstResult[0].IsInsurance = true;
                        lstResult[0].InsuranceID = Convert.ToInt32(Insurance_Id);
                    }
                }
                else if (IsCompany.Equals("true"))
                {
                    if (CompanyID > 0)
                    {
                        lstResult = _orderRepo.GetGroupOrderTestByTestID(TestId, HospitalId, Gender, CompanyID,ClinicID);
                        if (lstResult.Count > 0)
                        {
                            lstResult[0].IsCompany = true;
                            lstResult[0].CompanyID = CompanyID;
                        }
                        else
                        {
                            lstResult = _orderRepo.GetOrderTestByTestID(TestId, HospitalId, Gender);
                            if (lstResult.Count > 0)
                            {
                                lstResult[0].IsCompany = false;
                                lstResult[0].CompanyID = CompanyID;
                            }
                        }
                    }
                    else
                    {
                        lstResult = _orderRepo.GetOrderTestByTestID(TestId, HospitalId, Gender);
                        if (lstResult.Count > 0)
                        {
                            lstResult[0].IsCompany = false;
                            lstResult[0].CompanyID = CompanyID;
                        }
                    }
                }
                else
                {
                    lstResult = _orderRepo.GetOrderTestByTestID(TestId, HospitalId, Gender);
                    lstClincResult = _orderRepo.GetClinicRateByTestId(TestId, HospitalId, ClinicID);
                    if (lstClincResult.Count > 0)
                    {
                        lstResult[0].TestRateCommon = lstClincResult[0].TestRateCommon;
                        lstResult[0].IPRate = lstClincResult[0].IPRate;
                    }
                    else
                    {
                        lstResult[0].TestRateCommon = 0;
                        lstResult[0].IPRate = 0;
                    }
                }
                if (lstResult.Count > 0)
                {
                    lstResult[0].IsTestExist = false;
                }
                lstDoctor = _patientRepo.GetDoctorByHospitalID(HospitalId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new { Test = lstResult, Doctor = lstDoctor,ISactive = lstActive });
        }
        [HttpPost]
        public JsonResult CreateNewPatOrder([FromBody] PatientTestOrderView patientTestOrder)
        {
            int Status = 0;
            string StausText = "";
            int result = 0;
            long OrderID = 0;
            int SampleCount = 0;
            int RadiologyCount = 0;
            List<LaborderDetails> labtest = new List<LaborderDetails>();
            List<TestView> lsttest = new List<TestView>();
            List<TestView> lstprofiletest = new List<TestView>();
            List<OrderHeader> lstresult = new List<OrderHeader>();
            bool isFeaturesExists = false;
            bool isLabIntegrationFeaturesExists = false;
            long LandingScreen = 0;
            long RoleID = Convert.ToInt64(HttpContext.Session.GetString("Roleid"));
            isFeaturesExists = _userRoleRepo.GetFeaturesByFeatureName(RoleID, "Lab Workflow", "Sample Collection");
            long OPOrderId = 0;
            long ResultCount = 0;
            string PatOrderID = "";
            long validation=0;
            try
            {
                int Departmentid = _investrepo.GetDepartmentid(patientTestOrder.OrderDocCode);
                TimezoneUtility timezoneUtility = new TimezoneUtility();
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                string CurrentDateTime = timezoneUtility.Gettimezone(Timezoneid);
                int HospitalId = Convert.ToInt16(HttpContext.Session.GetString("Hospitalid"));
                int UserID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));
                List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
                long ClinicID = logins[0].ClinicID;
                lstresult = _orderRepo.DuplicateValidation(patientTestOrder.OrderPatID, patientTestOrder.VisitID, UserID, CurrentDateTime, HospitalId, ClinicID);
                if (lstresult.Count > 0)
                {
                    validation = 1;                 
                }
                else
                {
                    if (patientTestOrder.OrderID == 0)
                    {
                        HospitalMaster MaxOPIDHospital = _hospitalRepo.GetMaxIDByHospital(HospitalId);

                        OPOrderId = MaxOPIDHospital.MaxOPOrderID + 1;
                        if (MaxOPIDHospital.OPOrderPrefix == "" || MaxOPIDHospital.OPOrderPrefix == null)
                            MaxOPIDHospital.OPOrderPrefix = "OP";

                        patientTestOrder.PatOrderID = MaxOPIDHospital.OPOrderPrefix + OPOrderId.ToString();

                        OrderHeader orderHeader = new OrderHeader()
                        {
                            PatOrderID = patientTestOrder.PatOrderID,
                            OrderPatID = patientTestOrder.OrderPatID,
                            VisitID = patientTestOrder.VisitID,
                            OrderType = patientTestOrder.OrderType,
                            OrderDocCode = patientTestOrder.OrderDocCode,
                            IsOrderActive = patientTestOrder.IsOrderActive,
                            Ord_Grandtotal = patientTestOrder.Ord_Grandtotal,
                            Ord_Granddiscount = patientTestOrder.Ord_Granddiscount,
                            granddiscount = patientTestOrder.Ord_Granddiscount,
                            Ord_GranddistypeID = patientTestOrder.Ord_GranddistypeID,
                            Ord_nettotal = patientTestOrder.Ord_nettotal,
                            Finyear = patientTestOrder.Finyear,
                            RECIEVEDAMT = patientTestOrder.RECIEVEDAMT,
                            PENDINGTOPAY = patientTestOrder.PENDINGTOPAY,
                            HospitalID = HospitalId,
                            Currentpendingamount = patientTestOrder.Currentpendingamount,
                            IsSentforAuthorise = 1,
                            AuthoriseUserCode = patientTestOrder.AuthoriseUserCode,
                            OP_RefundAmt = patientTestOrder.OP_RefundAmt,
                            OP_Current_Refund = patientTestOrder.OP_Current_Refund,
                            CreateDt = timezoneUtility.Gettimezone(Timezoneid),
                            CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                            ModifyDt = timezoneUtility.Gettimezone(Timezoneid),
                            ModifiedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                            IsCreditBill = patientTestOrder.IsCreditBill,
                            CorporateId = patientTestOrder.CorporateId,
                            IsCompanyBill = patientTestOrder.IsCompanyBill,
                            GroupId = patientTestOrder.GroupId
                        };
                        //HospitalMaster MaxOPIDHospital1 = _hospitalRepo.GetMaxOPOrderIDByTimeStamp(MaxOPIDHospital.LastTimeStamp, HospitalId);
                        List<OrderHeader> IsOPOrderIDExists = _orderRepo.IsOPPatOrderIDExist(orderHeader.PatOrderID, HospitalId);
                        //if (MaxOPIDHospital1.HospitalName == "" || MaxOPIDHospital1.HospitalName == null)
                        //{
                        if (IsOPOrderIDExists.Count > 0)
                        {
                            MaxOPIDHospital = _hospitalRepo.GetMaxIDByHospital(HospitalId);
                            if (MaxOPIDHospital.OPOrderPrefix == "" || MaxOPIDHospital.OPOrderPrefix == null)
                                MaxOPIDHospital.OPOrderPrefix = "OP";

                            OPOrderId = MaxOPIDHospital.MaxOPOrderID + 1;
                            orderHeader.PatOrderID = MaxOPIDHospital.OPOrderPrefix + OPOrderId.ToString();
                        }
                        //}
                        //List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
                        //long ClinicID = logins[0].ClinicID;
                        List<ClinicConfig> lstConfig = _patientRepo.GetClinicConfigByID("OPOrderID", ClinicID, HospitalId);
                        string NameSpace = _patientRepo.GetNameSpace("OPOrderID");
                        if (lstConfig.Count > 0)
                        {
                            byte[] LastTimeStamp = lstConfig[0].LastTimeStamp;
                            lstConfig = _patientRepo.GetClinicConfigTimeStamp("OPOrderID", ClinicID, HospitalId, LastTimeStamp);
                            if (lstConfig.Count > 0)
                            {
                                long MaxCount = lstConfig[0].MaxCount + 1;
                                orderHeader.PatOrderID = lstConfig[0].Prefix + NameSpace + MaxCount;
                            }
                            else
                            {
                                lstConfig = _patientRepo.GetClinicConfigByID("OPOrderID", ClinicID, HospitalId);
                                long MaxCount = lstConfig[0].MaxCount + 1;
                                orderHeader.PatOrderID = lstConfig[0].Prefix + NameSpace + MaxCount;
                            }

                            PatOrderID = orderHeader.PatOrderID;
                            bool isHeaderSuccess = _orderRepo.CreateNewOrderHeader(orderHeader);
                            if (isHeaderSuccess)
                            {
                                _hospitalRepo.UpdateMaxOrderIDByHospital(OPOrderId, HospitalId, "OPOrderID");
                                if (patientTestOrder.OrderDetails.Length > 0)
                                {
                                    OrderID = orderHeader.OrderID;
                                    decimal TotalSum = patientTestOrder.OrderDetails.Sum(x => x.Ordtotal);
                                    if (orderHeader.Ord_Grandtotal.Equals(TotalSum) && !string.IsNullOrWhiteSpace(orderHeader.PatOrderID))
                                    {
                                        lstresult = _orderRepo.ISPatOrderIDExist(OrderID, HospitalId, ClinicID,orderHeader.OrderPatID,TotalSum);
                                        if (lstresult.Count > 0)
                                        {
                                            for (int count = 0; count < patientTestOrder.OrderDetails.Length; count++)
                                            {
                                                string ServiceName = patientTestOrder.OrderDetails[count].ServiceName;
                                                OrderDetails orderDetails = new OrderDetails()
                                                {
                                                    OrderId = orderHeader.OrderID,
                                                    PatOrderID = orderHeader.PatOrderID,
                                                    TestID = patientTestOrder.OrderDetails[count].TestID,
                                                    DoctorID = patientTestOrder.OrderDetails[count].DoctorID,
                                                    DepartmentID = Departmentid,
                                                    IsOrderListActive = patientTestOrder.OrderDetails[count].IsOrderListActive,
                                                    CreatedDt = timezoneUtility.Gettimezone(Timezoneid),
                                                    CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                    ModifiedDt = timezoneUtility.Gettimezone(Timezoneid),
                                                    ModifiedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                    ISStat = patientTestOrder.OrderDetails[count].ISStat,
                                                    Ordqty = patientTestOrder.OrderDetails[count].Ordqty,
                                                    Ordprice = patientTestOrder.OrderDetails[count].Ordprice,
                                                    Orddiscount = patientTestOrder.OrderDetails[count].Orddiscount,
                                                    Ordtotal = patientTestOrder.OrderDetails[count].Ordtotal,
                                                    HospitalID = HospitalId,
                                                    PackageID = patientTestOrder.OrderDetails[count].PackageID,
                                                    RefferalDoctorID = patientTestOrder.OrderDetails[count].RefferalDoctorID,
                                                    RefferalDoctorAmt = patientTestOrder.OrderDetails[count].RefferalDoctorAmt,
                                                    PerformingDoctorAmt = patientTestOrder.OrderDetails[count].PerformingDoctorAmt,
                                                    PerformingDoctorID = patientTestOrder.OrderDetails[count].PerformingDoctorID
                                                };
                                                result = _orderRepo.CreateNewOrderDeatils(orderDetails);
                                                lsttest = _orderRepo.GetTestStatus(patientTestOrder.OrderDetails[count].TestID);
                                                if (lsttest.Count > 0)
                                                {
                                                    long ProfileID = lsttest[0].ProfileID;
                                                    long PackageID = lsttest[0].PackageID;
                                                    if (ProfileID != 0)
                                                    {
                                                        lsttest = _orderRepo.GetProfileTestDetails(ProfileID, HospitalId);
                                                        if (lsttest.Count > 0)
                                                        {
                                                            for (int z = 0; z < lsttest.Count; z++)
                                                            {
                                                                LaborderDetails laborderDetails = new LaborderDetails()
                                                                {
                                                                    LIS_ORDERID = orderHeader.OrderID,
                                                                    LIS_VISITID = patientTestOrder.VisitID,
                                                                    LIS_TESTID = lsttest[z].TestId,
                                                                    LIS_PROFILEID = lsttest[z].ProfileID,
                                                                    LIS_PACKAGEID = 0,
                                                                    LIS_DEPTID = lsttest[0].DeptType,
                                                                    LIS_BARCODEID = "0",
                                                                    LIS_SAMPLETYPEID = lsttest[z].Sampletype,
                                                                    LIS_CONTAINERID = lsttest[z].ContainerType,
                                                                    LIS_SAMPLECOLLECTED = false,
                                                                    LIS_SAMPLECOLLECTEDBY = "",
                                                                    LIS_SAMPLECOLLECTEDDTTM = "",
                                                                    LIS_BARCODEPRINTCOUNT = 0,
                                                                    LIS_SAMPLERECEIVEDBY = "",
                                                                    LIS_SAMPLERECEIVEDDTTM = "",
                                                                    LIS_SAMPLEDISCARD = false,
                                                                    LIS_SAMPLEDISCAREDBY = "",
                                                                    LIS_SAMPLEDISCAREDDTTM = "",
                                                                    LIS_SAMPLEDISCARDCOMMENT = "",
                                                                    LIS_SAMPLESTATUSFLAG = 0,
                                                                    LIS_ISStat = patientTestOrder.OrderDetails[count].ISStat,
                                                                    LIS_ISSAMPLERECOLLECTED = false,
                                                                    LIS_SAMPLERECOLLECTDTTM = "",
                                                                    LIS_SAMPLERECOLLECTEDBY = "",
                                                                    LIS_SAMPLECANCELFLAG = false,
                                                                    HospitalID = HospitalId,
                                                                    LIS_HistoFlag = false,
                                                                    HL7_Generated_Flag = false,
                                                                    LIS_Outsource_Flag = false,
                                                                    LIS_Micro_Flag = false,
                                                                    HIS_CreatDt = timezoneUtility.Gettimezone(Timezoneid),
                                                                    CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                                };
                                                                result = _orderRepo.CreateNewLabOrderDeatils(laborderDetails);

                                                            NumericResult numericResult = new NumericResult()
                                                            {
                                                                LIS_ORDERID = orderHeader.OrderID,
                                                                LIS_TESTID = lsttest[z].TestId,
                                                                LIS_PROFILEID = lsttest[z].ProfileID,
                                                                LIS_PACKAGEID = 0,
                                                                HospitalID = HospitalId,
                                                                LIS_CREATEBY = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                                CREATEDDTTM = timezoneUtility.Gettimezone(Timezoneid),
                                                            };
                                                            result = _orderRepo.CreateNewNumericResultDeatils(numericResult);
                                                            //long ResultCount = 0;
                                                            //if (!isFeaturesExists)
                                                            //    ResultCount = _workflowRepo.UpdateSampleCollectionInNumericResult(lsttest[z].TestId, orderHeader.OrderID, UserID);
                                                            SampleCount = SampleCount + 1;
                                                        }
                                                    }
                                                }
                                                else if (PackageID != 0)
                                                {
                                                    lsttest = _orderRepo.GetPackageTestDetails(PackageID, HospitalId);
                                                    if (lsttest.Count > 0)
                                                    {
                                                        for (int y = 0; y < lsttest.Count; y++)
                                                        {
                                                            lstprofiletest = _orderRepo.GetTestStatus(lsttest[y].TestId);
                                                            if (lstprofiletest.Count > 0)
                                                            {
                                                                long PProfileID = lstprofiletest[0].ProfileID;
                                                                if (PProfileID != 0)
                                                                {
                                                                    lstprofiletest = _orderRepo.GetProfileTestDetails(PProfileID, HospitalId);
                                                                    if (lstprofiletest.Count > 0)
                                                                    {
                                                                        for (int z = 0; z < lstprofiletest.Count; z++)
                                                                        {
                                                                            LaborderDetails laborderDetails = new LaborderDetails()
                                                                            {
                                                                                LIS_ORDERID = orderHeader.OrderID,
                                                                                LIS_VISITID = patientTestOrder.VisitID,
                                                                                LIS_TESTID = lstprofiletest[z].TestId,
                                                                                LIS_PROFILEID = lstprofiletest[z].ProfileID,
                                                                                LIS_PACKAGEID = 0,
                                                                                LIS_DEPTID = lstprofiletest[0].DeptType,
                                                                                LIS_BARCODEID = "0",
                                                                                LIS_SAMPLETYPEID = lstprofiletest[z].Sampletype,
                                                                                LIS_CONTAINERID = lstprofiletest[z].ContainerType,
                                                                                LIS_SAMPLECOLLECTED = false,
                                                                                LIS_SAMPLECOLLECTEDBY = "",
                                                                                LIS_SAMPLECOLLECTEDDTTM = "",
                                                                                LIS_BARCODEPRINTCOUNT = 0,
                                                                                LIS_SAMPLERECEIVEDBY = "",
                                                                                LIS_SAMPLERECEIVEDDTTM = "",
                                                                                LIS_SAMPLEDISCARD = false,
                                                                                LIS_SAMPLEDISCAREDBY = "",
                                                                                LIS_SAMPLEDISCAREDDTTM = "",
                                                                                LIS_SAMPLEDISCARDCOMMENT = "",
                                                                                LIS_SAMPLESTATUSFLAG = 0,
                                                                                LIS_ISStat = patientTestOrder.OrderDetails[count].ISStat,
                                                                                LIS_ISSAMPLERECOLLECTED = false,
                                                                                LIS_SAMPLERECOLLECTDTTM = "",
                                                                                LIS_SAMPLERECOLLECTEDBY = "",
                                                                                LIS_SAMPLECANCELFLAG = false,
                                                                                HospitalID = HospitalId,
                                                                                LIS_HistoFlag = false,
                                                                                HL7_Generated_Flag = false,
                                                                                LIS_Outsource_Flag = false,
                                                                                LIS_Micro_Flag = false,
                                                                                HIS_CreatDt = timezoneUtility.Gettimezone(Timezoneid),
                                                                                CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                                            };
                                                                            result = _orderRepo.CreateNewLabOrderDeatils(laborderDetails);

                                                                            NumericResult numericResult = new NumericResult()
                                                                            {
                                                                                LIS_ORDERID = orderHeader.OrderID,
                                                                                LIS_TESTID = lstprofiletest[z].TestId,
                                                                                LIS_PROFILEID = lstprofiletest[z].ProfileID,
                                                                                LIS_PACKAGEID = Convert.ToInt32(PackageID),
                                                                                HospitalID = HospitalId,
                                                                                LIS_CREATEBY = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                                                CREATEDDTTM = timezoneUtility.Gettimezone(Timezoneid),
                                                                            };
                                                                            result = _orderRepo.CreateNewNumericResultDeatils(numericResult);
                                                                            //long ResultCount = 0;
                                                                            //if (!isFeaturesExists)
                                                                            //    ResultCount = _workflowRepo.UpdateSampleCollectionInNumericResult(lstprofiletest[z].TestId, orderHeader.OrderID, UserID);
                                                                            SampleCount = SampleCount + 1;
                                                                        }
                                                                    }
                                                                }
                                                                else
                                                                {
                                                                    //string Servicename = _orderRepo.GetServiceCategory(patientTestOrder.OrderDetails[count].TestID, HospitalId);
                                                                    string Servicename = _orderRepo.GetServiceCategory(lsttest[y].TestId, HospitalId);
                                                                    NumericResult numericResult = new NumericResult()
                                                                    {
                                                                        LIS_ORDERID = orderHeader.OrderID,
                                                                        LIS_TESTID = lsttest[y].TestId,
                                                                        LIS_PROFILEID = lstprofiletest[0].ProfileID,
                                                                        LIS_PACKAGEID = Convert.ToInt32(PackageID),
                                                                        HospitalID = HospitalId,
                                                                        LIS_CREATEBY = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                                        CREATEDDTTM = timezoneUtility.Gettimezone(Timezoneid),
                                                                    };
                                                                    if (Servicename == "Lab Services")
                                                                    {
                                                                        LaborderDetails laborderDetails = new LaborderDetails()
                                                                        {
                                                                            LIS_ORDERID = orderHeader.OrderID,
                                                                            LIS_VISITID = patientTestOrder.VisitID,
                                                                            LIS_TESTID = lsttest[y].TestId,
                                                                            LIS_PROFILEID = lstprofiletest[0].ProfileID,
                                                                            LIS_PACKAGEID = lstprofiletest[0].PackageID,
                                                                            LIS_DEPTID = lstprofiletest[0].DeptType,
                                                                            LIS_BARCODEID = "0",
                                                                            LIS_SAMPLETYPEID = lstprofiletest[0].Sampletype,
                                                                            LIS_CONTAINERID = lstprofiletest[0].ContainerType,
                                                                            LIS_SAMPLECOLLECTED = false,
                                                                            LIS_SAMPLECOLLECTEDBY = "",
                                                                            LIS_SAMPLECOLLECTEDDTTM = "",
                                                                            LIS_BARCODEPRINTCOUNT = 0,
                                                                            LIS_SAMPLERECEIVEDBY = "",
                                                                            LIS_SAMPLERECEIVEDDTTM = "",
                                                                            LIS_SAMPLEDISCARD = false,
                                                                            LIS_SAMPLEDISCAREDBY = "",
                                                                            LIS_SAMPLEDISCAREDDTTM = "",
                                                                            LIS_SAMPLEDISCARDCOMMENT = "",
                                                                            LIS_SAMPLESTATUSFLAG = 0,
                                                                            LIS_ISStat = patientTestOrder.OrderDetails[count].ISStat,
                                                                            LIS_ISSAMPLERECOLLECTED = false,
                                                                            LIS_SAMPLERECOLLECTDTTM = "",
                                                                            LIS_SAMPLERECOLLECTEDBY = "",
                                                                            LIS_SAMPLECANCELFLAG = false,
                                                                            HospitalID = HospitalId,
                                                                            LIS_HistoFlag = false,
                                                                            HL7_Generated_Flag = false,
                                                                            LIS_Outsource_Flag = false,
                                                                            LIS_Micro_Flag = false,
                                                                            HIS_CreatDt = timezoneUtility.Gettimezone(Timezoneid),
                                                                            CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                                        };
                                                                        result = _orderRepo.CreateNewLabOrderDeatils(laborderDetails);

                                                                        result = _orderRepo.CreateNewNumericResultDeatils(numericResult);
                                                                        //long ResultCount = 0;
                                                                        //if (!isFeaturesExists)
                                                                        //    ResultCount = _workflowRepo.UpdateSampleCollectionInNumericResult(lsttest[y].TestId, orderHeader.OrderID, UserID);
                                                                        SampleCount = SampleCount + 1;
                                                                    }
                                                                    if (Servicename == "Radiology Services")
                                                                    {
                                                                        result = _orderRepo.CreateNewRadiologyNumericResultDeatils(numericResult);
                                                                        RadiologyCount = RadiologyCount + 1;
                                                                    }
                                                                }
                                                            }
                                                            else
                                                            {
                                                                LaborderDetails laborderDetails = new LaborderDetails()
                                                                {
                                                                    LIS_ORDERID = orderHeader.OrderID,
                                                                    LIS_VISITID = patientTestOrder.VisitID,
                                                                    LIS_TESTID = lsttest[y].TestId,
                                                                    LIS_PROFILEID = lsttest[0].ProfileID,
                                                                    LIS_PACKAGEID = lsttest[0].PackageID,
                                                                    LIS_DEPTID = lsttest[0].DeptType,
                                                                    LIS_BARCODEID = "0",
                                                                    LIS_SAMPLETYPEID = lsttest[0].Sampletype,
                                                                    LIS_CONTAINERID = lsttest[0].ContainerType,
                                                                    LIS_SAMPLECOLLECTED = false,
                                                                    LIS_SAMPLECOLLECTEDBY = "",
                                                                    LIS_SAMPLECOLLECTEDDTTM = "",
                                                                    LIS_BARCODEPRINTCOUNT = 0,
                                                                    LIS_SAMPLERECEIVEDBY = "",
                                                                    LIS_SAMPLERECEIVEDDTTM = "",
                                                                    LIS_SAMPLEDISCARD = false,
                                                                    LIS_SAMPLEDISCAREDBY = "",
                                                                    LIS_SAMPLEDISCAREDDTTM = "",
                                                                    LIS_SAMPLEDISCARDCOMMENT = "",
                                                                    LIS_SAMPLESTATUSFLAG = 0,
                                                                    LIS_ISStat = patientTestOrder.OrderDetails[count].ISStat,
                                                                    LIS_ISSAMPLERECOLLECTED = false,
                                                                    LIS_SAMPLERECOLLECTDTTM = "",
                                                                    LIS_SAMPLERECOLLECTEDBY = "",
                                                                    LIS_SAMPLECANCELFLAG = false,
                                                                    HospitalID = HospitalId,
                                                                    LIS_HistoFlag = false,
                                                                    HL7_Generated_Flag = false,
                                                                    LIS_Outsource_Flag = false,
                                                                    LIS_Micro_Flag = false,
                                                                    HIS_CreatDt = timezoneUtility.Gettimezone(Timezoneid),
                                                                    CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                                };
                                                                result = _orderRepo.CreateNewLabOrderDeatils(laborderDetails);
                                                                NumericResult numericResult = new NumericResult()
                                                                {
                                                                    LIS_ORDERID = orderHeader.OrderID,
                                                                    LIS_TESTID = lsttest[y].TestId,
                                                                    LIS_PROFILEID = lsttest[0].ProfileID,
                                                                    LIS_PACKAGEID = lsttest[0].PackageID,
                                                                    HospitalID = HospitalId,
                                                                    LIS_CREATEBY = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                                    CREATEDDTTM = timezoneUtility.Gettimezone(Timezoneid),
                                                                };
                                                                result = _orderRepo.CreateNewNumericResultDeatils(numericResult);
                                                               // long ResultCount = 0;
                                                                //if (!isFeaturesExists)
                                                                //    ResultCount = _workflowRepo.UpdateSampleCollectionInNumericResult(lsttest[y].TestId, orderHeader.OrderID, UserID);
                                                                SampleCount = SampleCount + 1;
                                                            }
                                                        }
                                                    }
                                                }
                                                else
                                                {
                                                    LaborderDetails laborderDetails = new LaborderDetails()
                                                    {
                                                        LIS_ORDERID = orderHeader.OrderID,
                                                        LIS_VISITID = patientTestOrder.VisitID,
                                                        LIS_TESTID = patientTestOrder.OrderDetails[count].TestID,
                                                        LIS_PROFILEID = lsttest[0].ProfileID,
                                                        LIS_PACKAGEID = lsttest[0].PackageID,
                                                        LIS_DEPTID = lsttest[0].DeptType,
                                                        LIS_BARCODEID = "0",
                                                        LIS_SAMPLETYPEID = lsttest[0].Sampletype,
                                                        LIS_CONTAINERID = lsttest[0].ContainerType,
                                                        LIS_SAMPLECOLLECTED = false,
                                                        LIS_SAMPLECOLLECTEDBY = "",
                                                        LIS_SAMPLECOLLECTEDDTTM = "",
                                                        LIS_BARCODEPRINTCOUNT = 0,
                                                        LIS_SAMPLERECEIVEDBY = "",
                                                        LIS_SAMPLERECEIVEDDTTM = "",
                                                        LIS_SAMPLEDISCARD = false,
                                                        LIS_SAMPLEDISCAREDBY = "",
                                                        LIS_SAMPLEDISCAREDDTTM = "",
                                                        LIS_SAMPLEDISCARDCOMMENT = "",
                                                        LIS_SAMPLESTATUSFLAG = 0,
                                                        LIS_ISStat = patientTestOrder.OrderDetails[count].ISStat,
                                                        LIS_ISSAMPLERECOLLECTED = false,
                                                        LIS_SAMPLERECOLLECTDTTM = "",
                                                        LIS_SAMPLERECOLLECTEDBY = "",
                                                        LIS_SAMPLECANCELFLAG = false,
                                                        HospitalID = HospitalId,
                                                        LIS_HistoFlag = false,
                                                        HL7_Generated_Flag = false,
                                                        LIS_Outsource_Flag = false,
                                                        LIS_Micro_Flag = false,
                                                        HIS_CreatDt = timezoneUtility.Gettimezone(Timezoneid),
                                                        CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                    };
                                                    result = _orderRepo.CreateNewLabOrderDeatils(laborderDetails);
                                                    NumericResult numericResult = new NumericResult()
                                                    {
                                                        LIS_ORDERID = orderHeader.OrderID,
                                                        LIS_TESTID = patientTestOrder.OrderDetails[count].TestID,
                                                        LIS_PROFILEID = lsttest[0].ProfileID,
                                                        LIS_PACKAGEID = lsttest[0].PackageID,
                                                        HospitalID = HospitalId,
                                                        LIS_CREATEBY = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                        CREATEDDTTM = timezoneUtility.Gettimezone(Timezoneid),
                                                    };
                                                    if (ServiceName == "Radiology Services")
                                                    {
                                                        result = _orderRepo.CreateNewRadiologyNumericResultDeatils(numericResult);
                                                        RadiologyCount = RadiologyCount + 1;
                                                    }
                                                    else
                                                    {
                                                        result = _orderRepo.CreateNewNumericResultDeatils(numericResult);
                                                        SampleCount = SampleCount + 1;
                                                    }


                                                    //long ResultCount = 0;
                                                    if (!isFeaturesExists)
                                                        if (ServiceName == "Radiology Services")
                                                        {
                                                            //No need of this action in Radiology as of now - 15/02/2022 Habib
                                                            //ResultCount = _workflowRepo.UpdateRadiologySampleCollectionInNumericResult(Convert.ToInt32(patientTestOrder.OrderDetails[count].TestID), orderHeader.OrderID, UserID);
                                                        }
                                                        //else
                                                        //{
                                                        //    ResultCount = _workflowRepo.UpdateSampleCollectionInNumericResult(Convert.ToInt32(patientTestOrder.OrderDetails[count].TestID), orderHeader.OrderID, UserID);
                                                        //}
                                                }
                                            }
                                        }


                                        isLabIntegrationFeaturesExists = _userRoleRepo.GetFeaturesByFeatureName(RoleID, "Lab Workflow", "Lab Workflow Integration");

                                        if (isLabIntegrationFeaturesExists)
                                        {
                                            labtest = _orderRepo.GetTestDetailsForOutsourcedLab(orderHeader.OrderID, HospitalId);
                                            for (int i = 0; i < labtest.Count; i++)
                                            {
                                                long testid = labtest[i].LIS_TESTID;

                                                ResultCount = _workflowRepo.InsertLabOrdersForOutsourcedLab(labtest[i].LIS_TESTID, orderHeader.OrderID);
                                            }
                                        }
                                        else
                                        {
                                            Console.WriteLine("Lab Workflow Integration feature is not enabled.");
                                        }

                                        if (SampleCount > 0)
                                        {
                                            LandingScreen landingScreen = new LandingScreen()
                                            {
                                                LIS_ORDERID = orderHeader.OrderID,
                                                LIS_VISITID = patientTestOrder.VisitID,
                                                LIS_TOTALSAMPLE = SampleCount,
                                                LIS_PENDINGSAMPLE = SampleCount,
                                                HospitalID = HospitalId,
                                                HIS_CreatDt = timezoneUtility.Gettimezone(Timezoneid),
                                                CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                            };

                                                result = _orderRepo.CreateNewLandingScreenDeatils(landingScreen);
                                            }
                                            if (RadiologyCount > 0)
                                            {
                                                LandingScreen landingScreen = new LandingScreen()
                                                {
                                                    LIS_ORDERID = orderHeader.OrderID,
                                                    LIS_VISITID = patientTestOrder.VisitID,
                                                    LIS_TOTALSAMPLE = RadiologyCount,
                                                    LIS_PENDINGSAMPLE = RadiologyCount,
                                                    HospitalID = HospitalId,
                                                    HIS_CreatDt = timezoneUtility.Gettimezone(Timezoneid),
                                                    CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                };

                                                result = _orderRepo.CreateNewRadiologyLandingScreenDeatils(landingScreen);
                                            }
                                            OrderPayments orderPayments = new OrderPayments()
                                            {
                                                OrderID = orderHeader.OrderID,
                                                CashReceivedAmt = patientTestOrder.CashReceivedAmt,
                                                CreditCardAmt = patientTestOrder.CreditCardAmt,
                                                DebitCardAmt = patientTestOrder.DebitCardAmt,
                                                ThroughBankAmt = patientTestOrder.ThroughBankAmt,
                                                ChequeAmt = patientTestOrder.ChequeAmt,
                                                CreditCardNumber = patientTestOrder.CreditCardNumber,
                                                DebitCardNumber = patientTestOrder.DebitCardNumber,
                                                CreditCardTransactionID = patientTestOrder.CreditCardTransactionID,
                                                DebitCardTransactionID = patientTestOrder.DebitCardTransactionID,
                                                BankName = patientTestOrder.BankName,
                                                BankTransactionID = patientTestOrder.BankTransactionID,
                                                ChequeNo = patientTestOrder.ChequeNo,
                                                IsActive = true,
                                            };
                                            int Result = _orderRepo.CreateNewOrderPayment(orderPayments);
                                            Result = _orderRepo.UpdateAfterOrderCreate(1, 0, orderHeader.VisitID);
                                            if (Result > 0)
                                            {

                                                if (!isFeaturesExists)
                                                    LandingScreen = _workflowRepo.UpdateSampleCollection(0, SampleCount, OrderID, UserID);
                                                Status = 1;
                                                StausText = "Save Success";
                                            }


                                            int SampleTestCount = ((int)_workflowRepo.GetSampleOrderCount(OrderID));
                                            LandingScreen = _workflowRepo.UpdateSampleOrder(SampleTestCount, 0, OrderID, UserID);
                                        }
                                        else
                                        {
                                            Status = 0;
                                            StausText = "Logical Error";
                                        }
                                    }
                                    else
                                    {
                                        Status = 0;
                                        StausText = "Logical Error";
                                    }
                                }


                            }
                            else
                            {
                                Status = 0;
                                StausText = "Logical Error";
                            }
                        }
                    }
                    else
                    {
                        OrderHeader orderHeader = new OrderHeader()
                        {
                            OrderID = patientTestOrder.OrderID,
                            PatOrderID = patientTestOrder.PatOrderID,
                            OrderPatID = patientTestOrder.OrderPatID,
                            VisitID = patientTestOrder.VisitID,
                            IsOrderActive = true,
                            Ord_Grandtotal = patientTestOrder.Ord_Grandtotal,
                            Ord_Granddiscount = patientTestOrder.Ord_Granddiscount,
                            Ord_GranddistypeID = patientTestOrder.Ord_GranddistypeID,
                            Ord_nettotal = patientTestOrder.Ord_nettotal,
                            Finyear = patientTestOrder.Finyear,
                            RECIEVEDAMT = patientTestOrder.RECIEVEDAMT,
                            PENDINGTOPAY = patientTestOrder.PENDINGTOPAY,
                            HospitalID = HospitalId,
                            Currentpendingamount = patientTestOrder.Currentpendingamount,
                            IsSentforAuthorise = 1,
                            AuthoriseUserCode = patientTestOrder.AuthoriseUserCode,
                            OP_RefundAmt = patientTestOrder.OP_RefundAmt,
                            OP_Current_Refund = patientTestOrder.OP_Current_Refund,
                            CreateDt = timezoneUtility.Gettimezone(Timezoneid),
                            CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                            ModifyDt = timezoneUtility.Gettimezone(Timezoneid),
                            ModifiedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"))
                        };
                        bool isHeaderSuccess = _orderRepo.UpdateOrderHeader(orderHeader);
                        //List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
                        //long ClinicID = logins[0].ClinicID;
                        if (isHeaderSuccess)
                        {
                            if (patientTestOrder.OrderDetails.Length > 0)
                            {
                                OrderID = patientTestOrder.OrderID;
                                decimal TotalSum = patientTestOrder.OrderDetails.Sum(x => x.Ordtotal);
                                if (orderHeader.Ord_Grandtotal.Equals(TotalSum))
                                {
                                    lstresult = _orderRepo.ISPatOrderIDExist(OrderID, HospitalId, ClinicID, orderHeader.OrderPatID, TotalSum);
                                    if (lstresult.Count > 0)
                                    {
                                        for (int count = 0; count < patientTestOrder.OrderDetails.Length; count++)
                                        {
                                            string ServiceName = patientTestOrder.OrderDetails[count].ServiceName;
                                            OrderDetails orderDetails = new OrderDetails()
                                            {
                                                OrderId = orderHeader.OrderID,
                                                PatOrderID = orderHeader.PatOrderID,
                                                TestID = patientTestOrder.OrderDetails[count].TestID,
                                                DoctorID = patientTestOrder.OrderDetails[count].DoctorID,
                                                DepartmentID = Departmentid,
                                                IsOrderListActive = true,
                                                CreatedDt = timezoneUtility.Gettimezone(Timezoneid),
                                                CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                ModifiedDt = timezoneUtility.Gettimezone(Timezoneid),
                                                ModifiedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                ISStat = patientTestOrder.OrderDetails[count].ISStat,
                                                Ordqty = patientTestOrder.OrderDetails[count].Ordqty,
                                                Ordprice = patientTestOrder.OrderDetails[count].Ordprice,
                                                Orddiscount = patientTestOrder.OrderDetails[count].Orddiscount,
                                                Ordtotal = patientTestOrder.OrderDetails[count].Ordtotal,
                                                HospitalID = HospitalId,
                                                PackageID = patientTestOrder.OrderDetails[count].PackageID,
                                                RefferalDoctorID = patientTestOrder.OrderDetails[count].RefferalDoctorID,
                                                RefferalDoctorAmt = patientTestOrder.OrderDetails[count].RefferalDoctorAmt,
                                                PerformingDoctorAmt = patientTestOrder.OrderDetails[count].PerformingDoctorAmt,
                                                PerformingDoctorID = patientTestOrder.OrderDetails[count].PerformingDoctorID
                                            };
                                            long CheckTestIDExist = _orderRepo.CheckTestIDExist(patientTestOrder.OrderDetails[count].TestID, orderHeader.OrderID);
                                            if (CheckTestIDExist == 0)
                                                result = _orderRepo.CreateNewOrderDeatils(orderDetails);
                                            else
                                                result = _orderRepo.UpdateOrderDeatils(orderDetails);

                                            lsttest = _orderRepo.GetTestStatus(patientTestOrder.OrderDetails[count].TestID);
                                            if (lsttest.Count > 0)
                                            {
                                                //long ProfileID = _orderRepo.GetProfileIDByTestID(patientTestOrder.OrderDetails[count].TestID);
                                                long ProfileID = lsttest[0].ProfileID;
                                                long PackageID = lsttest[0].PackageID;
                                                if (ProfileID != 0)
                                                {
                                                    lsttest = _orderRepo.GetProfileTestDetails(ProfileID, HospitalId);
                                                    if (lsttest.Count > 0)
                                                    {
                                                        for (int z = 0; z < lsttest.Count; z++)
                                                        {
                                                            LaborderDetails laborderDetails = new LaborderDetails()
                                                            {
                                                                LIS_ORDERID = orderHeader.OrderID,
                                                                LIS_VISITID = patientTestOrder.VisitID,
                                                                LIS_TESTID = lsttest[z].TestId,
                                                                LIS_PROFILEID = lsttest[z].ProfileID,
                                                                LIS_PACKAGEID = 0,
                                                                LIS_DEPTID = lsttest[0].DeptType,
                                                                LIS_BARCODEID = "0",
                                                                LIS_SAMPLETYPEID = lsttest[z].Sampletype,
                                                                LIS_CONTAINERID = lsttest[z].ContainerType,
                                                                LIS_SAMPLECOLLECTED = false,
                                                                LIS_SAMPLECOLLECTEDBY = "",
                                                                LIS_SAMPLECOLLECTEDDTTM = "",
                                                                LIS_BARCODEPRINTCOUNT = 0,
                                                                LIS_SAMPLERECEIVEDBY = "",
                                                                LIS_SAMPLERECEIVEDDTTM = "",
                                                                LIS_SAMPLEDISCARD = false,
                                                                LIS_SAMPLEDISCAREDBY = "",
                                                                LIS_SAMPLEDISCAREDDTTM = "",
                                                                LIS_SAMPLEDISCARDCOMMENT = "",
                                                                LIS_SAMPLESTATUSFLAG = 0,
                                                                LIS_ISStat = patientTestOrder.OrderDetails[count].ISStat,
                                                                LIS_ISSAMPLERECOLLECTED = false,
                                                                LIS_SAMPLERECOLLECTDTTM = "",
                                                                LIS_SAMPLERECOLLECTEDBY = "",
                                                                LIS_SAMPLECANCELFLAG = false,
                                                                HospitalID = HospitalId,
                                                                LIS_HistoFlag = false,
                                                                HL7_Generated_Flag = false,
                                                                LIS_Outsource_Flag = false,
                                                                LIS_Micro_Flag = false,
                                                                HIS_CreatDt = timezoneUtility.Gettimezone(Timezoneid),
                                                                CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                            };
                                                            result = _orderRepo.CreateNewLabOrderDeatils(laborderDetails);

                                                        NumericResult numericResult = new NumericResult()
                                                        {
                                                            LIS_ORDERID = orderHeader.OrderID,
                                                            LIS_TESTID = lsttest[z].TestId,
                                                            LIS_PROFILEID = lsttest[z].ProfileID,
                                                            LIS_PACKAGEID = 0,
                                                            HospitalID = HospitalId,
                                                            LIS_CREATEBY = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                            CREATEDDTTM = timezoneUtility.Gettimezone(Timezoneid),
                                                        };
                                                        result = _orderRepo.CreateNewNumericResultDeatils(numericResult);
                                                       // long ResultCount = 0;
                                                        //if (!isFeaturesExists)
                                                        //    ResultCount = _workflowRepo.UpdateSampleCollectionInNumericResult(lsttest[z].TestId, orderHeader.OrderID, UserID);
                                                        SampleCount = SampleCount + 1;
                                                    }
                                                }
                                            }
                                            else if (PackageID != 0)
                                            {
                                                lsttest = _orderRepo.GetPackageTestDetails(PackageID, HospitalId);
                                                if (lsttest.Count > 0)
                                                {
                                                    for (int y = 0; y < lsttest.Count; y++)
                                                    {
                                                        lstprofiletest = _orderRepo.GetTestStatus(lsttest[y].TestId);
                                                        if (lstprofiletest.Count > 0)
                                                        {
                                                            long PProfileID = lstprofiletest[0].ProfileID;
                                                            if (PProfileID != 0)
                                                            {
                                                                lstprofiletest = _orderRepo.GetProfileTestDetails(PProfileID, HospitalId);
                                                                if (lstprofiletest.Count > 0)
                                                                {
                                                                    for (int z = 0; z < lstprofiletest.Count; z++)
                                                                    {
                                                                        LaborderDetails laborderDetails = new LaborderDetails()
                                                                        {
                                                                            LIS_ORDERID = orderHeader.OrderID,
                                                                            LIS_VISITID = patientTestOrder.VisitID,
                                                                            LIS_TESTID = lstprofiletest[z].TestId,
                                                                            LIS_PROFILEID = lstprofiletest[z].ProfileID,
                                                                            LIS_PACKAGEID = 0,
                                                                            LIS_DEPTID = lstprofiletest[0].DeptType,
                                                                            LIS_BARCODEID = "0",
                                                                            LIS_SAMPLETYPEID = lstprofiletest[z].Sampletype,
                                                                            LIS_CONTAINERID = lstprofiletest[z].ContainerType,
                                                                            LIS_SAMPLECOLLECTED = false,
                                                                            LIS_SAMPLECOLLECTEDBY = "",
                                                                            LIS_SAMPLECOLLECTEDDTTM = "",
                                                                            LIS_BARCODEPRINTCOUNT = 0,
                                                                            LIS_SAMPLERECEIVEDBY = "",
                                                                            LIS_SAMPLERECEIVEDDTTM = "",
                                                                            LIS_SAMPLEDISCARD = false,
                                                                            LIS_SAMPLEDISCAREDBY = "",
                                                                            LIS_SAMPLEDISCAREDDTTM = "",
                                                                            LIS_SAMPLEDISCARDCOMMENT = "",
                                                                            LIS_SAMPLESTATUSFLAG = 0,
                                                                            LIS_ISStat = patientTestOrder.OrderDetails[count].ISStat,
                                                                            LIS_ISSAMPLERECOLLECTED = false,
                                                                            LIS_SAMPLERECOLLECTDTTM = "",
                                                                            LIS_SAMPLERECOLLECTEDBY = "",
                                                                            LIS_SAMPLECANCELFLAG = false,
                                                                            HospitalID = HospitalId,
                                                                            LIS_HistoFlag = false,
                                                                            HL7_Generated_Flag = false,
                                                                            LIS_Outsource_Flag = false,
                                                                            LIS_Micro_Flag = false,
                                                                            HIS_CreatDt = timezoneUtility.Gettimezone(Timezoneid),
                                                                            CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                                        };
                                                                        result = _orderRepo.CreateNewLabOrderDeatils(laborderDetails);

                                                                        NumericResult numericResult = new NumericResult()
                                                                        {
                                                                            LIS_ORDERID = orderHeader.OrderID,
                                                                            LIS_TESTID = lstprofiletest[z].TestId,
                                                                            LIS_PROFILEID = lstprofiletest[z].ProfileID,
                                                                            LIS_PACKAGEID = Convert.ToInt32(PackageID),
                                                                            HospitalID = HospitalId,
                                                                            LIS_CREATEBY = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                                            CREATEDDTTM = timezoneUtility.Gettimezone(Timezoneid),
                                                                        };
                                                                        result = _orderRepo.CreateNewNumericResultDeatils(numericResult);
                                                                        //long ResultCount = 0;
                                                                        //if (!isFeaturesExists)
                                                                        //    ResultCount = _workflowRepo.UpdateSampleCollectionInNumericResult(lstprofiletest[z].TestId, orderHeader.OrderID, UserID);
                                                                        SampleCount = SampleCount + 1;
                                                                    }
                                                                }
                                                            }
                                                            else
                                                            {
                                                                string Servicename = _orderRepo.GetServiceCategory(patientTestOrder.OrderDetails[count].TestID, HospitalId);
                                                                NumericResult numericResult = new NumericResult()
                                                                {
                                                                    LIS_ORDERID = orderHeader.OrderID,
                                                                    LIS_TESTID = lsttest[y].TestId,
                                                                    LIS_PROFILEID = lstprofiletest[0].ProfileID,
                                                                    LIS_PACKAGEID = Convert.ToInt32(PackageID),
                                                                    HospitalID = HospitalId,
                                                                    LIS_CREATEBY = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                                    CREATEDDTTM = timezoneUtility.Gettimezone(Timezoneid),
                                                                };
                                                                if (Servicename == "Lab Services")
                                                                {
                                                                    LaborderDetails laborderDetails = new LaborderDetails()
                                                                    {
                                                                        LIS_ORDERID = orderHeader.OrderID,
                                                                        LIS_VISITID = patientTestOrder.VisitID,
                                                                        LIS_TESTID = patientTestOrder.OrderDetails[count].TestID,
                                                                        LIS_PROFILEID = lstprofiletest[0].ProfileID,
                                                                        LIS_PACKAGEID = lstprofiletest[0].PackageID,
                                                                        LIS_DEPTID = lstprofiletest[0].DeptType,
                                                                        LIS_BARCODEID = "0",
                                                                        LIS_SAMPLETYPEID = lstprofiletest[0].Sampletype,
                                                                        LIS_CONTAINERID = lstprofiletest[0].ContainerType,
                                                                        LIS_SAMPLECOLLECTED = false,
                                                                        LIS_SAMPLECOLLECTEDBY = "",
                                                                        LIS_SAMPLECOLLECTEDDTTM = "",
                                                                        LIS_BARCODEPRINTCOUNT = 0,
                                                                        LIS_SAMPLERECEIVEDBY = "",
                                                                        LIS_SAMPLERECEIVEDDTTM = "",
                                                                        LIS_SAMPLEDISCARD = false,
                                                                        LIS_SAMPLEDISCAREDBY = "",
                                                                        LIS_SAMPLEDISCAREDDTTM = "",
                                                                        LIS_SAMPLEDISCARDCOMMENT = "",
                                                                        LIS_SAMPLESTATUSFLAG = 0,
                                                                        LIS_ISStat = patientTestOrder.OrderDetails[count].ISStat,
                                                                        LIS_ISSAMPLERECOLLECTED = false,
                                                                        LIS_SAMPLERECOLLECTDTTM = "",
                                                                        LIS_SAMPLERECOLLECTEDBY = "",
                                                                        LIS_SAMPLECANCELFLAG = false,
                                                                        HospitalID = HospitalId,
                                                                        LIS_HistoFlag = false,
                                                                        HL7_Generated_Flag = false,
                                                                        LIS_Outsource_Flag = false,
                                                                        LIS_Micro_Flag = false,
                                                                        HIS_CreatDt = timezoneUtility.Gettimezone(Timezoneid),
                                                                        CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                                    };
                                                                    result = _orderRepo.CreateNewLabOrderDeatils(laborderDetails);
                                                                    //NumericResult numericResult = new NumericResult()
                                                                    //{
                                                                    //    LIS_ORDERID = orderHeader.OrderID,
                                                                    //    LIS_TESTID = lsttest[y].TestId,
                                                                    //    LIS_PROFILEID = lstprofiletest[0].ProfileID,
                                                                    //    LIS_PACKAGEID = Convert.ToInt32(PackageID),
                                                                    //    HospitalID = HospitalId,
                                                                    //    LIS_CREATEBY = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                                    //    CREATEDDTTM = timezoneUtility.Gettimezone(Timezoneid),
                                                                    //};
                                                                    result = _orderRepo.CreateNewNumericResultDeatils(numericResult);
                                                                   // long ResultCount = 0;
                                                                    //if (!isFeaturesExists)
                                                                    //    ResultCount = _workflowRepo.UpdateSampleCollectionInNumericResult(lsttest[y].TestId, orderHeader.OrderID, UserID);
                                                                    SampleCount = SampleCount + 1;
                                                                }
                                                                if (Servicename == "Radiology Services")
                                                                {
                                                                    result = _orderRepo.CreateNewRadiologyNumericResultDeatils(numericResult);
                                                                    RadiologyCount = RadiologyCount + 1;
                                                                }
                                                            }
                                                        }
                                                        else
                                                        {
                                                            LaborderDetails laborderDetails = new LaborderDetails()
                                                            {
                                                                LIS_ORDERID = orderHeader.OrderID,
                                                                LIS_VISITID = patientTestOrder.VisitID,
                                                                LIS_TESTID = lsttest[y].TestId,
                                                                LIS_PROFILEID = lsttest[0].ProfileID,
                                                                LIS_PACKAGEID = lsttest[0].PackageID,
                                                                LIS_DEPTID = lsttest[0].DeptType,
                                                                LIS_BARCODEID = "0",
                                                                LIS_SAMPLETYPEID = lsttest[0].Sampletype,
                                                                LIS_CONTAINERID = lsttest[0].ContainerType,
                                                                LIS_SAMPLECOLLECTED = false,
                                                                LIS_SAMPLECOLLECTEDBY = "",
                                                                LIS_SAMPLECOLLECTEDDTTM = "",
                                                                LIS_BARCODEPRINTCOUNT = 0,
                                                                LIS_SAMPLERECEIVEDBY = "",
                                                                LIS_SAMPLERECEIVEDDTTM = "",
                                                                LIS_SAMPLEDISCARD = false,
                                                                LIS_SAMPLEDISCAREDBY = "",
                                                                LIS_SAMPLEDISCAREDDTTM = "",
                                                                LIS_SAMPLEDISCARDCOMMENT = "",
                                                                LIS_SAMPLESTATUSFLAG = 0,
                                                                LIS_ISStat = patientTestOrder.OrderDetails[count].ISStat,
                                                                LIS_ISSAMPLERECOLLECTED = false,
                                                                LIS_SAMPLERECOLLECTDTTM = "",
                                                                LIS_SAMPLERECOLLECTEDBY = "",
                                                                LIS_SAMPLECANCELFLAG = false,
                                                                HospitalID = HospitalId,
                                                                LIS_HistoFlag = false,
                                                                HL7_Generated_Flag = false,
                                                                LIS_Outsource_Flag = false,
                                                                LIS_Micro_Flag = false,
                                                                HIS_CreatDt = timezoneUtility.Gettimezone(Timezoneid),
                                                                CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                            };
                                                            result = _orderRepo.CreateNewLabOrderDeatils(laborderDetails);
                                                            NumericResult numericResult = new NumericResult()
                                                            {
                                                                LIS_ORDERID = orderHeader.OrderID,
                                                                LIS_TESTID = lsttest[y].TestId,
                                                                LIS_PROFILEID = lsttest[0].ProfileID,
                                                                LIS_PACKAGEID = lsttest[0].PackageID,
                                                                HospitalID = HospitalId,
                                                                LIS_CREATEBY = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                                CREATEDDTTM = timezoneUtility.Gettimezone(Timezoneid),
                                                            };
                                                            result = _orderRepo.CreateNewNumericResultDeatils(numericResult);
                                                            //long ResultCount = 0;
                                                            //if (!isFeaturesExists)
                                                            //    ResultCount = _workflowRepo.UpdateSampleCollectionInNumericResult(lsttest[y].TestId, orderHeader.OrderID, UserID);
                                                            SampleCount = SampleCount + 1;
                                                        }
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                LaborderDetails laborderDetails = new LaborderDetails()
                                                {
                                                    LIS_ORDERID = orderHeader.OrderID,
                                                    LIS_VISITID = patientTestOrder.VisitID,
                                                    LIS_TESTID = patientTestOrder.OrderDetails[count].TestID,
                                                    LIS_PROFILEID = lsttest[0].ProfileID,
                                                    LIS_PACKAGEID = lsttest[0].PackageID,
                                                    LIS_DEPTID = lsttest[0].DeptType,
                                                    LIS_BARCODEID = "0",
                                                    LIS_SAMPLETYPEID = lsttest[0].Sampletype,
                                                    LIS_CONTAINERID = lsttest[0].ContainerType,
                                                    LIS_SAMPLECOLLECTED = false,
                                                    LIS_SAMPLECOLLECTEDBY = "",
                                                    LIS_SAMPLECOLLECTEDDTTM = "",
                                                    LIS_BARCODEPRINTCOUNT = 0,
                                                    LIS_SAMPLERECEIVEDBY = "",
                                                    LIS_SAMPLERECEIVEDDTTM = "",
                                                    LIS_SAMPLEDISCARD = false,
                                                    LIS_SAMPLEDISCAREDBY = "",
                                                    LIS_SAMPLEDISCAREDDTTM = "",
                                                    LIS_SAMPLEDISCARDCOMMENT = "",
                                                    LIS_SAMPLESTATUSFLAG = 0,
                                                    LIS_ISStat = patientTestOrder.OrderDetails[count].ISStat,
                                                    LIS_ISSAMPLERECOLLECTED = false,
                                                    LIS_SAMPLERECOLLECTDTTM = "",
                                                    LIS_SAMPLERECOLLECTEDBY = "",
                                                    LIS_SAMPLECANCELFLAG = false,
                                                    HospitalID = HospitalId,
                                                    LIS_HistoFlag = false,
                                                    HL7_Generated_Flag = false,
                                                    LIS_Outsource_Flag = false,
                                                    LIS_Micro_Flag = false,
                                                    HIS_CreatDt = timezoneUtility.Gettimezone(Timezoneid),
                                                    CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                };
                                                result = _orderRepo.CreateNewLabOrderDeatils(laborderDetails);

                                                NumericResult numericResult = new NumericResult()
                                                {
                                                    LIS_ORDERID = orderHeader.OrderID,
                                                    LIS_TESTID = patientTestOrder.OrderDetails[count].TestID,
                                                    LIS_PROFILEID = lsttest[0].ProfileID,
                                                    LIS_PACKAGEID = lsttest[0].PackageID,
                                                    HospitalID = HospitalId,
                                                    LIS_CREATEBY = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                    CREATEDDTTM = timezoneUtility.Gettimezone(Timezoneid),
                                                };
                                                //result = _orderRepo.CreateNewNumericResultDeatils(numericResult);
                                                if (ServiceName == "Radiology Services")
                                                {
                                                    result = _orderRepo.CreateNewRadiologyNumericResultDeatils(numericResult);
                                                    RadiologyCount = RadiologyCount + 1;
                                                }
                                                else
                                                {
                                                    result = _orderRepo.CreateNewNumericResultDeatils(numericResult);
                                                    SampleCount = SampleCount + 1;
                                                }
                                                //long ResultCount = 0;
                                                if (!isFeaturesExists)
                                                    if (ServiceName == "Radiology Services")
                                                    {
                                                        //No need of this action in Radiology as of now - 15/02/2022 Habib
                                                        //ResultCount = _workflowRepo.UpdateRadiologySampleCollectionInNumericResult(Convert.ToInt32(patientTestOrder.OrderDetails[count].TestID), orderHeader.OrderID, UserID);
                                                    }
                                                    //else
                                                    //{
                                                    //    ResultCount = _workflowRepo.UpdateSampleCollectionInNumericResult(Convert.ToInt32(patientTestOrder.OrderDetails[count].TestID), orderHeader.OrderID, UserID);
                                                    //}

                                                    //    ResultCount = _workflowRepo.UpdateSampleCollectionInNumericResult(Convert.ToInt32(patientTestOrder.OrderDetails[count].TestID), orderHeader.OrderID, UserID);
                                                    //SampleCount = SampleCount + 1;
                                                }
                                            }
                                        }
                                        if (SampleCount > 0)
                                        {
                                            LandingScreen landingScreen = new LandingScreen()
                                            {
                                                LIS_ORDERID = orderHeader.OrderID,
                                                LIS_VISITID = patientTestOrder.VisitID,
                                                LIS_TOTALSAMPLE = SampleCount,
                                                LIS_PENDINGSAMPLE = SampleCount,
                                                HospitalID = HospitalId,
                                                HIS_CreatDt = timezoneUtility.Gettimezone(Timezoneid),
                                                CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                            };
                                            result = _orderRepo.CreateNewLandingScreenDeatils(landingScreen);
                                        }
                                        if (RadiologyCount > 0)
                                        {
                                            LandingScreen landingScreen = new LandingScreen()
                                            {
                                                LIS_ORDERID = orderHeader.OrderID,
                                                LIS_VISITID = patientTestOrder.VisitID,
                                                LIS_TOTALSAMPLE = RadiologyCount,
                                                LIS_PENDINGSAMPLE = RadiologyCount,
                                                HospitalID = HospitalId,
                                                HIS_CreatDt = timezoneUtility.Gettimezone(Timezoneid),
                                                CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                            };

                                            result = _orderRepo.CreateNewRadiologyLandingScreenDeatils(landingScreen);
                                        }
                                        OrderPayments orderPayments = new OrderPayments()
                                        {
                                            OrderID = orderHeader.OrderID,
                                            CashReceivedAmt = patientTestOrder.CashReceivedAmt,
                                            CreditCardAmt = patientTestOrder.CreditCardAmt,
                                            DebitCardAmt = patientTestOrder.DebitCardAmt,
                                            ThroughBankAmt = patientTestOrder.ThroughBankAmt,
                                            ChequeAmt = patientTestOrder.ChequeAmt,
                                            CreditCardNumber = patientTestOrder.CreditCardNumber,
                                            DebitCardNumber = patientTestOrder.DebitCardNumber,
                                            CreditCardTransactionID = patientTestOrder.CreditCardTransactionID,
                                            DebitCardTransactionID = patientTestOrder.DebitCardTransactionID,
                                            BankName = patientTestOrder.BankName,
                                            BankTransactionID = patientTestOrder.BankTransactionID,
                                            ChequeNo = patientTestOrder.ChequeNo,
                                            IsActive = true,
                                        };
                                        int Result = _orderRepo.UpdateOrderPayment(orderPayments);
                                        Result = _orderRepo.UpdateAfterOrderCreate(1, 0, orderHeader.VisitID);
                                        if (Result > 0)
                                        {


                                            isFeaturesExists = _userRoleRepo.GetFeaturesByFeatureName(RoleID, "Lab Workflow", "Sample Collection");
                                            if (!isFeaturesExists)
                                                LandingScreen = _workflowRepo.UpdateSampleCollection(0, SampleCount, OrderID, UserID);
                                            Status = 1;
                                            StausText = "Save Success";
                                        }
                                        int SampleTestCount = ((int)_workflowRepo.GetSampleOrderCount(OrderID));
                                        LandingScreen = _workflowRepo.UpdateSampleOrder(SampleTestCount, SampleCount, OrderID, UserID);
                                    }
                                    else
                                    {
                                        Status = 0;
                                        StausText = "Logical Error";
                                    }
                                }
                                else
                                {
                                    Status = 0;
                                    StausText = "Logical Error";
                                }

                            }

                        }
                        else
                        {
                            Status = 0;
                            StausText = "Logical Error";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Status = 0;
                StausText = "Error";
                _errorlog.WriteErrorLog(ex.InnerException.ToString());
            }
            return Json(new { status = Status, statusText = StausText, orderID = OrderID, patOrderID = PatOrderID,alert = validation });
        }
        [HttpGet]
        public JsonResult GetOrderDueRefundAmountByPatID(string PatientId)
        {
            List<PatientCurrentPayments> lstResult = new List<PatientCurrentPayments>();
            try
            {
                lstResult = _orderRepo.GetOrderDueRefundAmountByPatID(PatientId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpGet]
        public JsonResult GetOrderTestByPackageID(long PakckageID)
        {
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<TestOrderBinding> lstResult = new List<TestOrderBinding>();
            try
            {
                lstResult = _orderRepo.GetOrderTestByPackageID(PakckageID, HospitalId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }

        [HttpPost]
        public JsonResult CreateNewIPPatOrder([FromBody] PatientTestOrderView patientTestOrder)
        {
            int Status = 0;
            string StausText = "";
            int result = 0;
            long OrderID = 0;
            int SampleCount = 0;
            int RadiologyCount = 0;
            string IPPatOrderID = "";
            List<LaborderDetails> labtest = new List<LaborderDetails>();
            List<TestView> lsttest = new List<TestView>();
            List<TestView> lstprofiletest = new List<TestView>();
            List<OrderHeader> lstresult = new List<OrderHeader>();
            bool isFeaturesExists = false;
            bool isLabIntegrationFeaturesExists = false;
            long LandingScreen = 0;
            long RoleID = Convert.ToInt64(HttpContext.Session.GetString("Roleid"));
            isFeaturesExists = _userRoleRepo.GetFeaturesByFeatureName(RoleID, "Lab Workflow", "Sample Collection");
            long IPOrderID = 0;
            long ResultCount = 0;
            long validation = 0;
            string PatOrderID = "";
            try
            {
                int Departmentid = _investrepo.GetDepartmentid(patientTestOrder.OrderDocCode);
                TimezoneUtility timezoneUtility = new TimezoneUtility();
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                string CurrentDateTime = timezoneUtility.Gettimezone(Timezoneid);
                int HospitalId = Convert.ToInt16(HttpContext.Session.GetString("Hospitalid"));
                int UserID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));
                List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
                long ClinicID = logins[0].ClinicID;
                lstresult = _orderRepo.DuplicateValidation(patientTestOrder.OrderPatID, patientTestOrder.VisitID, UserID, CurrentDateTime, HospitalId, ClinicID);
                if (lstresult.Count > 0)
                {
                    validation = 1;
                }
                else
                {
                    if (patientTestOrder.OrderID == 0)
                    {
                        HospitalMaster MaxIDHospital = _hospitalRepo.GetMaxIDByHospital(HospitalId);

                        IPOrderID = MaxIDHospital.MaxIPOrderID + 1;
                        if (MaxIDHospital.IPOrderPrefix == "" || MaxIDHospital.IPOrderPrefix == null)
                            MaxIDHospital.IPOrderPrefix = "IP";

                        patientTestOrder.IPPatOrderID = MaxIDHospital.IPOrderPrefix + IPOrderID.ToString();
                        List<ClinicConfig> lstConfig = _patientRepo.GetClinicConfigByID("IPOrderID", ClinicID, HospitalId);
                        string NameSpace = _patientRepo.GetNameSpace("IPOrderID");
                        if (lstConfig.Count > 0)
                        {
                            byte[] LastTimeStamp = lstConfig[0].LastTimeStamp;
                            lstConfig = _patientRepo.GetClinicConfigTimeStamp("IPOrderID", ClinicID, HospitalId, LastTimeStamp);
                            if (lstConfig.Count > 0)
                            {
                                long MaxCount = lstConfig[0].MaxCount + 1;
                                patientTestOrder.IPPatOrderID = lstConfig[0].Prefix + NameSpace + MaxCount;
                            }
                            else
                            {
                                lstConfig = _patientRepo.GetClinicConfigByID("IPOrderID", ClinicID, HospitalId);
                                long MaxCount = lstConfig[0].MaxCount + 1;
                                patientTestOrder.IPPatOrderID = lstConfig[0].Prefix + NameSpace + MaxCount;
                            }
                            OrderHeader orderHeader = new OrderHeader()
                            {
                                PatOrderID = patientTestOrder.IPPatOrderID,
                                OrderPatID = patientTestOrder.OrderPatID,
                                VisitID = patientTestOrder.VisitID,
                                OrderType = 1,
                                OrderDocCode = patientTestOrder.OrderDocCode,
                                IsOrderActive = patientTestOrder.IsOrderActive,
                                Ord_Grandtotal = patientTestOrder.Ord_Grandtotal,
                                Ord_Granddiscount = patientTestOrder.Ord_Granddiscount,
                                Ord_GranddistypeID = patientTestOrder.Ord_GranddistypeID,
                                Ord_nettotal = patientTestOrder.Ord_nettotal,
                                Finyear = patientTestOrder.Finyear,
                                RECIEVEDAMT = patientTestOrder.RECIEVEDAMT,
                                PENDINGTOPAY = patientTestOrder.PENDINGTOPAY,
                                HospitalID = HospitalId,
                                Currentpendingamount = patientTestOrder.Currentpendingamount,
                                IsSentforAuthorise = 1,
                                AuthoriseUserCode = patientTestOrder.AuthoriseUserCode,
                                OP_RefundAmt = patientTestOrder.OP_RefundAmt,
                                OP_Current_Refund = patientTestOrder.OP_Current_Refund,
                                CreateDt = timezoneUtility.Gettimezone(Timezoneid),
                                CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                ModifyDt = timezoneUtility.Gettimezone(Timezoneid),
                                ModifiedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                IsCreditBill = patientTestOrder.IsCreditBill,
                                CorporateId = patientTestOrder.CorporateId
                            };
                            IPOrderHeader iPOrderHeader = new IPOrderHeader()
                            {
                                HIS_IP_PatOrderID = patientTestOrder.IPPatOrderID,
                                HIS_IP_ORDERStartDate = timezoneUtility.Gettimezone(Timezoneid),
                                HIS_IP_OrderPatID = patientTestOrder.OrderPatID,
                                HIS_IP_ADMISSIONID = Convert.ToInt32(patientTestOrder.AdmitID),
                                HIS_IP_ORDERTYPE = "",
                                HIS_IP_OrderDt = timezoneUtility.Gettimezone(Timezoneid),
                                HIS_IP_ORDER_PayFlag = false,
                                HIS_IP_FirstAdmitBedID = Convert.ToInt32(patientTestOrder.BedId),
                                HIS_IP_CurrentBedID = Convert.ToInt32(patientTestOrder.BedId),
                                HIS_IP_OrderIsActive = true,
                                PH_Grand_total = patientTestOrder.Ord_nettotal,
                                HospitalID = HospitalId
                            };
                            List<IPOrderHeader> IsIPOrderIDExists = _orderRepo.IsIPPatOrderIDExist(orderHeader.PatOrderID, HospitalId);

                        if (IsIPOrderIDExists.Count > 0)
                        {
                            lstConfig = _patientRepo.GetClinicConfigByID("IPOrderID", ClinicID, HospitalId);
                            long MaxCount = lstConfig[0].MaxCount + 1;
                            patientTestOrder.IPPatOrderID = lstConfig[0].Prefix + NameSpace + MaxCount;
                        }
                        PatOrderID = orderHeader.PatOrderID;
                        IPPatOrderID = iPOrderHeader.HIS_IP_PatOrderID;
                        bool isHeaderSuccess = _orderRepo.CreateNewOrderHeader(orderHeader);
                        bool isIPOrderSuccess = _orderRepo.CreateNewIPOrder(iPOrderHeader);
                        if (isHeaderSuccess && isIPOrderSuccess)
                        {
                            _hospitalRepo.UpdateMaxOrderIDByHospital(IPOrderID, HospitalId, "IPOrderID");
                            if (patientTestOrder.OrderDetails.Length > 0)
                            {
                                OrderID = orderHeader.OrderID;
                                IPOrderID = iPOrderHeader.HIS_IP_ORDERID;
                                for (int count = 0; count < patientTestOrder.OrderDetails.Length; count++)
                                {
                                    string ServiceName = patientTestOrder.OrderDetails[count].ServiceName;
                                    DateTime ExDate = DateTime.Now;
                                    DateTime RunningExpiryDate = GetDataformat(patientTestOrder.OrderDetails[count].CreatedDt, ExDate);
                                    OrderDetails orderDetails = new OrderDetails()
                                    {
                                        OrderId = orderHeader.OrderID,
                                        PatOrderID = orderHeader.PatOrderID,
                                        TestID = patientTestOrder.OrderDetails[count].TestID,
                                        DoctorID = patientTestOrder.OrderDetails[count].DoctorID,
                                        DepartmentID = Departmentid,
                                        IsOrderListActive = patientTestOrder.OrderDetails[count].IsOrderListActive,
                                        CreatedDt = timezoneUtility.Gettimezone(Timezoneid),
                                        CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                        ModifiedDt = timezoneUtility.Gettimezone(Timezoneid),
                                        ModifiedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                        ISStat = patientTestOrder.OrderDetails[count].ISStat,
                                        Ordqty = patientTestOrder.OrderDetails[count].Ordqty,
                                        Ordprice = patientTestOrder.OrderDetails[count].Ordprice,
                                        Orddiscount = patientTestOrder.OrderDetails[count].Orddiscount,
                                        Ordtotal = patientTestOrder.OrderDetails[count].Ordtotal,
                                        HospitalID = HospitalId,
                                        PackageID = patientTestOrder.OrderDetails[count].PackageID,
                                        PerformingDoctorAmt = patientTestOrder.OrderDetails[count].PerformingDoctorAmt,
                                        PerformingDoctorID = patientTestOrder.OrderDetails[count].PerformingDoctorID,
                                        InsuranceID = patientTestOrder.OrderDetails[count].InsuranceID,
                                        IsInsurance = patientTestOrder.OrderDetails[count].IsInsurance,
                                        IsCompany = patientTestOrder.OrderDetails[count].IsCompany,
                                        CompanyID = patientTestOrder.OrderDetails[count].CompanyID
                                    };
                                    IPOrderDtl iPOrderDtl = new IPOrderDtl()
                                    {
                                        HIS_IP_PatAdmissionID = Convert.ToInt32(patientTestOrder.AdmitID),
                                        HIS_IP_ORDERID = iPOrderHeader.HIS_IP_ORDERID,
                                        HIS_IP_PatOrderID = iPOrderHeader.HIS_IP_PatOrderID,
                                        HIS_IP_BedID_whileOrder = 0,
                                        HIS_IP_ORDER_TestID = patientTestOrder.OrderDetails[count].TestID,
                                        HIS_IP_Order_Trans_Dt = patientTestOrder.OrderDetails[count].CreatedDt,
                                        HIS_IP_ORDER_isStat = patientTestOrder.OrderDetails[count].ISStat,
                                        HIS_IP_OrdQty = patientTestOrder.OrderDetails[count].Ordqty,
                                        HIS_IP_OrdPrice = patientTestOrder.OrderDetails[count].Ordprice,
                                        HIS_IP_Ord_RowTotal = patientTestOrder.OrderDetails[count].Ordtotal,
                                        HIS_IP_ORDER_CancelFlag = false,
                                        HIS_IP_OrderCreatedUserCode = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                        HIS_IP_OrderCreatedDttime = timezoneUtility.Gettimezone(Timezoneid),
                                        ISPACKAGE = false,
                                        UPDATE_USER = timezoneUtility.Gettimezone(Timezoneid),
                                        UPDATE_DATETIME = timezoneUtility.Gettimezone(Timezoneid),
                                        HIS_OP_Orderid = Convert.ToInt32(orderHeader.OrderID),
                                        HIS_IP_Order_DocID = Convert.ToInt32(patientTestOrder.OrderDetails[count].DoctorID),
                                        InsuranceID = Convert.ToInt32(patientTestOrder.OrderDetails[count].InsuranceID),
                                        IsInsurance = patientTestOrder.OrderDetails[count].IsInsurance,
                                        IsCompany = patientTestOrder.OrderDetails[count].IsCompany,
                                        CompanyID = patientTestOrder.OrderDetails[count].CompanyID,
                                        DoctorID = patientTestOrder.OrderDetails[count].PerformingDoctorID,
                                        DoctorAmt = patientTestOrder.OrderDetails[count].PerformingDoctorAmt - patientTestOrder.OrderDetails[count].Orddiscount
                                    };
                                    result = _orderRepo.CreateNewOrderDeatils(orderDetails);
                                    result = _orderRepo.CreateNewIP_OrderDtl(iPOrderDtl);
                                    lsttest = _orderRepo.GetTestStatus(patientTestOrder.OrderDetails[count].TestID);

                                   
                                    if (lsttest.Count > 0)
                                    {
                                        long ProfileID = lsttest[0].ProfileID;
                                        long PackageID = lsttest[0].PackageID;
                                        if (ProfileID != 0)
                                        {
                                            lsttest = _orderRepo.GetProfileTestDetails(ProfileID, HospitalId);
                                            if (lsttest.Count > 0)
                                            {
                                                for (int z = 0; z < lsttest.Count; z++)
                                                {
                                                    LaborderDetails laborderDetails = new LaborderDetails()
                                                    {
                                                        LIS_ORDERID = orderHeader.OrderID,
                                                        LIS_VISITID = patientTestOrder.VisitID,
                                                        LIS_TESTID = lsttest[z].TestId,
                                                        LIS_PROFILEID = lsttest[z].ProfileID,
                                                        LIS_PACKAGEID = 0,
                                                        LIS_DEPTID = lsttest[0].DeptType,
                                                        LIS_BARCODEID = "0",
                                                        LIS_SAMPLETYPEID = lsttest[z].Sampletype,
                                                        LIS_CONTAINERID = lsttest[z].ContainerType,
                                                        LIS_SAMPLECOLLECTED = false,
                                                        LIS_SAMPLECOLLECTEDBY = "",
                                                        LIS_SAMPLECOLLECTEDDTTM = "",
                                                        LIS_BARCODEPRINTCOUNT = 0,
                                                        LIS_SAMPLERECEIVEDBY = "",
                                                        LIS_SAMPLERECEIVEDDTTM = "",
                                                        LIS_SAMPLEDISCARD = false,
                                                        LIS_SAMPLEDISCAREDBY = "",
                                                        LIS_SAMPLEDISCAREDDTTM = "",
                                                        LIS_SAMPLEDISCARDCOMMENT = "",
                                                        LIS_SAMPLESTATUSFLAG = 0,
                                                        LIS_ISStat = patientTestOrder.OrderDetails[count].ISStat,
                                                        LIS_ISSAMPLERECOLLECTED = false,
                                                        LIS_SAMPLERECOLLECTDTTM = "",
                                                        LIS_SAMPLERECOLLECTEDBY = "",
                                                        LIS_SAMPLECANCELFLAG = false,
                                                        HospitalID = HospitalId,
                                                        LIS_HistoFlag = false,
                                                        HL7_Generated_Flag = false,
                                                        LIS_Outsource_Flag = false,
                                                        LIS_Micro_Flag = false,
                                                        HIS_CreatDt = timezoneUtility.Gettimezone(Timezoneid),
                                                        CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                    };
                                                    result = _orderRepo.CreateNewLabOrderDeatils(laborderDetails);

                                                    NumericResult numericResult = new NumericResult()
                                                    {
                                                        LIS_ORDERID = orderHeader.OrderID,
                                                        LIS_TESTID = lsttest[z].TestId,
                                                        LIS_PROFILEID = lsttest[z].ProfileID,
                                                        LIS_PACKAGEID = 0,
                                                        HospitalID = HospitalId,
                                                        LIS_CREATEBY = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                        CREATEDDTTM = timezoneUtility.Gettimezone(Timezoneid),
                                                    };
                                                    result = _orderRepo.CreateNewNumericResultDeatils(numericResult);
                                                    ///long ResultCount = 0;
                                                    //if (!isFeaturesExists)
                                                    SampleCount = SampleCount + 1;
                                                }
                                            }
                                        }
                                        else if (PackageID != 0)
                                        {
                                            lsttest = _orderRepo.GetPackageTestDetails(PackageID, HospitalId);
                                            if (lsttest.Count > 0)
                                            {
                                                for (int y = 0; y < lsttest.Count; y++)
                                                {
                                                    lstprofiletest = _orderRepo.GetTestStatus(lsttest[y].TestId);
                                                    if (lstprofiletest.Count > 0)
                                                    {
                                                        long PProfileID = lstprofiletest[0].ProfileID;
                                                        if (PProfileID != 0)
                                                        {
                                                            lstprofiletest = _orderRepo.GetProfileTestDetails(PProfileID, HospitalId);
                                                            if (lstprofiletest.Count > 0)
                                                            {
                                                                for (int z = 0; z < lstprofiletest.Count; z++)
                                                                {
                                                                    LaborderDetails laborderDetails = new LaborderDetails()
                                                                    {
                                                                        LIS_ORDERID = orderHeader.OrderID,
                                                                        LIS_VISITID = patientTestOrder.VisitID,
                                                                        LIS_TESTID = lstprofiletest[z].TestId,
                                                                        LIS_PROFILEID = lstprofiletest[z].ProfileID,
                                                                        LIS_PACKAGEID = 0,
                                                                        LIS_DEPTID = lstprofiletest[0].DeptType,
                                                                        LIS_BARCODEID = "0",
                                                                        LIS_SAMPLETYPEID = lstprofiletest[z].Sampletype,
                                                                        LIS_CONTAINERID = lstprofiletest[z].ContainerType,
                                                                        LIS_SAMPLECOLLECTED = false,
                                                                        LIS_SAMPLECOLLECTEDBY = "",
                                                                        LIS_SAMPLECOLLECTEDDTTM = "",
                                                                        LIS_BARCODEPRINTCOUNT = 0,
                                                                        LIS_SAMPLERECEIVEDBY = "",
                                                                        LIS_SAMPLERECEIVEDDTTM = "",
                                                                        LIS_SAMPLEDISCARD = false,
                                                                        LIS_SAMPLEDISCAREDBY = "",
                                                                        LIS_SAMPLEDISCAREDDTTM = "",
                                                                        LIS_SAMPLEDISCARDCOMMENT = "",
                                                                        LIS_SAMPLESTATUSFLAG = 0,
                                                                        LIS_ISStat = patientTestOrder.OrderDetails[count].ISStat,
                                                                        LIS_ISSAMPLERECOLLECTED = false,
                                                                        LIS_SAMPLERECOLLECTDTTM = "",
                                                                        LIS_SAMPLERECOLLECTEDBY = "",
                                                                        LIS_SAMPLECANCELFLAG = false,
                                                                        HospitalID = HospitalId,
                                                                        LIS_HistoFlag = false,
                                                                        HL7_Generated_Flag = false,
                                                                        LIS_Outsource_Flag = false,
                                                                        LIS_Micro_Flag = false,
                                                                        HIS_CreatDt = timezoneUtility.Gettimezone(Timezoneid),
                                                                        CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                                    };
                                                                    result = _orderRepo.CreateNewLabOrderDeatils(laborderDetails);

                                                                    NumericResult numericResult = new NumericResult()
                                                                    {
                                                                        LIS_ORDERID = orderHeader.OrderID,
                                                                        LIS_TESTID = lstprofiletest[z].TestId,
                                                                        LIS_PROFILEID = lstprofiletest[z].ProfileID,
                                                                        LIS_PACKAGEID = Convert.ToInt32(PackageID),
                                                                        HospitalID = HospitalId,
                                                                        LIS_CREATEBY = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                                        CREATEDDTTM = timezoneUtility.Gettimezone(Timezoneid),
                                                                    };
                                                                    result = _orderRepo.CreateNewNumericResultDeatils(numericResult);
                                                                    //long ResultCount = 0;
                                                                    //if (!isFeaturesExists)
                                                                    //    ResultCount = _workflowRepo.UpdateSampleCollectionInNumericResult(lstprofiletest[z].TestId, orderHeader.OrderID, UserID);
                                                                    SampleCount = SampleCount + 1;
                                                                }
                                                            }
                                                        }
                                                        else
                                                        {
                                                            string Servicename = _orderRepo.GetServiceCategory(lsttest[y].TestId, HospitalId);
                                                            NumericResult numericResult = new NumericResult()
                                                            {
                                                                LIS_ORDERID = orderHeader.OrderID,
                                                                LIS_TESTID = lsttest[y].TestId,
                                                                LIS_PROFILEID = lstprofiletest[0].ProfileID,
                                                                LIS_PACKAGEID = Convert.ToInt32(PackageID),
                                                                HospitalID = HospitalId,
                                                                LIS_CREATEBY = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                                CREATEDDTTM = timezoneUtility.Gettimezone(Timezoneid),
                                                            };
                                                            if (Servicename == "Lab Services")
                                                            {
                                                                LaborderDetails laborderDetails = new LaborderDetails()
                                                                {
                                                                    LIS_ORDERID = orderHeader.OrderID,
                                                                    LIS_VISITID = patientTestOrder.VisitID,
                                                                   // LIS_TESTID = patientTestOrder.OrderDetails[count].TestID,
                                                                    LIS_TESTID = lsttest[y].TestId,
                                                                    LIS_PROFILEID = lstprofiletest[0].ProfileID,
                                                                    LIS_PACKAGEID = lstprofiletest[0].PackageID,
                                                                    LIS_DEPTID = lstprofiletest[0].DeptType,
                                                                    LIS_BARCODEID = "0",
                                                                    LIS_SAMPLETYPEID = lstprofiletest[0].Sampletype,
                                                                    LIS_CONTAINERID = lstprofiletest[0].ContainerType,
                                                                    LIS_SAMPLECOLLECTED = false,
                                                                    LIS_SAMPLECOLLECTEDBY = "",
                                                                    LIS_SAMPLECOLLECTEDDTTM = "",
                                                                    LIS_BARCODEPRINTCOUNT = 0,
                                                                    LIS_SAMPLERECEIVEDBY = "",
                                                                    LIS_SAMPLERECEIVEDDTTM = "",
                                                                    LIS_SAMPLEDISCARD = false,
                                                                    LIS_SAMPLEDISCAREDBY = "",
                                                                    LIS_SAMPLEDISCAREDDTTM = "",
                                                                    LIS_SAMPLEDISCARDCOMMENT = "",
                                                                    LIS_SAMPLESTATUSFLAG = 0,
                                                                    LIS_ISStat = patientTestOrder.OrderDetails[count].ISStat,
                                                                    LIS_ISSAMPLERECOLLECTED = false,
                                                                    LIS_SAMPLERECOLLECTDTTM = "",
                                                                    LIS_SAMPLERECOLLECTEDBY = "",
                                                                    LIS_SAMPLECANCELFLAG = false,
                                                                    HospitalID = HospitalId,
                                                                    LIS_HistoFlag = false,
                                                                    HL7_Generated_Flag = false,
                                                                    LIS_Outsource_Flag = false,
                                                                    LIS_Micro_Flag = false,
                                                                    HIS_CreatDt = timezoneUtility.Gettimezone(Timezoneid),
                                                                    CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                                };
                                                                result = _orderRepo.CreateNewLabOrderDeatils(laborderDetails);

                                                                result = _orderRepo.CreateNewNumericResultDeatils(numericResult);
                                                                //long ResultCount = 0;
                                                                //if (!isFeaturesExists)
                                                                //    ResultCount = _workflowRepo.UpdateSampleCollectionInNumericResult(lsttest[y].TestId, orderHeader.OrderID, UserID);
                                                                SampleCount = SampleCount + 1;
                                                            }
                                                            if (Servicename == "Radiology Services")
                                                            {
                                                                result = _orderRepo.CreateNewRadiologyNumericResultDeatils(numericResult);
                                                                RadiologyCount = RadiologyCount + 1;
                                                            }
                                                        }
                                                    }
                                                    else
                                                    {
                                                        LaborderDetails laborderDetails = new LaborderDetails()
                                                        {
                                                            LIS_ORDERID = orderHeader.OrderID,
                                                            LIS_VISITID = patientTestOrder.VisitID,
                                                            LIS_TESTID = lsttest[y].TestId,
                                                            LIS_PROFILEID = lsttest[0].ProfileID,
                                                            LIS_PACKAGEID = lsttest[0].PackageID,
                                                            LIS_DEPTID = lsttest[0].DeptType,
                                                            LIS_BARCODEID = "0",
                                                            LIS_SAMPLETYPEID = lsttest[0].Sampletype,
                                                            LIS_CONTAINERID = lsttest[0].ContainerType,
                                                            LIS_SAMPLECOLLECTED = false,
                                                            LIS_SAMPLECOLLECTEDBY = "",
                                                            LIS_SAMPLECOLLECTEDDTTM = "",
                                                            LIS_BARCODEPRINTCOUNT = 0,
                                                            LIS_SAMPLERECEIVEDBY = "",
                                                            LIS_SAMPLERECEIVEDDTTM = "",
                                                            LIS_SAMPLEDISCARD = false,
                                                            LIS_SAMPLEDISCAREDBY = "",
                                                            LIS_SAMPLEDISCAREDDTTM = "",
                                                            LIS_SAMPLEDISCARDCOMMENT = "",
                                                            LIS_SAMPLESTATUSFLAG = 0,
                                                            LIS_ISStat = patientTestOrder.OrderDetails[count].ISStat,
                                                            LIS_ISSAMPLERECOLLECTED = false,
                                                            LIS_SAMPLERECOLLECTDTTM = "",
                                                            LIS_SAMPLERECOLLECTEDBY = "",
                                                            LIS_SAMPLECANCELFLAG = false,
                                                            HospitalID = HospitalId,
                                                            LIS_HistoFlag = false,
                                                            HL7_Generated_Flag = false,
                                                            LIS_Outsource_Flag = false,
                                                            LIS_Micro_Flag = false,
                                                            HIS_CreatDt = timezoneUtility.Gettimezone(Timezoneid),
                                                            CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                        };
                                                        result = _orderRepo.CreateNewLabOrderDeatils(laborderDetails);
                                                        NumericResult numericResult = new NumericResult()
                                                        {
                                                            LIS_ORDERID = orderHeader.OrderID,
                                                            LIS_TESTID = lsttest[y].TestId,
                                                            LIS_PROFILEID = lsttest[0].ProfileID,
                                                            LIS_PACKAGEID = lsttest[0].PackageID,
                                                            HospitalID = HospitalId,
                                                            LIS_CREATEBY = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                            CREATEDDTTM = timezoneUtility.Gettimezone(Timezoneid),
                                                        };
                                                        result = _orderRepo.CreateNewNumericResultDeatils(numericResult);
                                                        //long ResultCount = 0;
                                                        //if (!isFeaturesExists)
                                                        //    ResultCount = _workflowRepo.UpdateSampleCollectionInNumericResult(lsttest[y].TestId, orderHeader.OrderID, UserID);
                                                        SampleCount = SampleCount + 1;
                                                    }
                                                }
                                            }
                                        }
                                        else
                                        {
                                            LaborderDetails laborderDetails = new LaborderDetails()
                                            {
                                                LIS_ORDERID = orderHeader.OrderID,
                                                LIS_VISITID = patientTestOrder.VisitID,
                                                LIS_TESTID = patientTestOrder.OrderDetails[count].TestID,
                                                LIS_PROFILEID = lsttest[0].ProfileID,
                                                LIS_PACKAGEID = lsttest[0].PackageID,
                                                LIS_DEPTID = lsttest[0].DeptType,
                                                LIS_BARCODEID = "0",
                                                LIS_SAMPLETYPEID = lsttest[0].Sampletype,
                                                LIS_CONTAINERID = lsttest[0].ContainerType,
                                                LIS_SAMPLECOLLECTED = false,
                                                LIS_SAMPLECOLLECTEDBY = "",
                                                LIS_SAMPLECOLLECTEDDTTM = "",
                                                LIS_BARCODEPRINTCOUNT = 0,
                                                LIS_SAMPLERECEIVEDBY = "",
                                                LIS_SAMPLERECEIVEDDTTM = "",
                                                LIS_SAMPLEDISCARD = false,
                                                LIS_SAMPLEDISCAREDBY = "",
                                                LIS_SAMPLEDISCAREDDTTM = "",
                                                LIS_SAMPLEDISCARDCOMMENT = "",
                                                LIS_SAMPLESTATUSFLAG = 0,
                                                LIS_ISStat = patientTestOrder.OrderDetails[count].ISStat,
                                                LIS_ISSAMPLERECOLLECTED = false,
                                                LIS_SAMPLERECOLLECTDTTM = "",
                                                LIS_SAMPLERECOLLECTEDBY = "",
                                                LIS_SAMPLECANCELFLAG = false,
                                                HospitalID = HospitalId,
                                                LIS_HistoFlag = false,
                                                HL7_Generated_Flag = false,
                                                LIS_Outsource_Flag = false,
                                                LIS_Micro_Flag = false,
                                                HIS_CreatDt = timezoneUtility.Gettimezone(Timezoneid),
                                                CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                            };
                                            result = _orderRepo.CreateNewLabOrderDeatils(laborderDetails);
                                            NumericResult numericResult = new NumericResult()
                                            {
                                                LIS_ORDERID = orderHeader.OrderID,
                                                LIS_TESTID = patientTestOrder.OrderDetails[count].TestID,
                                                LIS_PROFILEID = lsttest[0].ProfileID,
                                                LIS_PACKAGEID = lsttest[0].PackageID,
                                                HospitalID = HospitalId,
                                                LIS_CREATEBY = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                CREATEDDTTM = timezoneUtility.Gettimezone(Timezoneid),
                                            };
                                            if (ServiceName == "Radiology Services")
                                            {
                                                result = _orderRepo.CreateNewRadiologyNumericResultDeatils(numericResult);
                                                RadiologyCount = RadiologyCount + 1;
                                            }
                                            else
                                            {
                                                result = _orderRepo.CreateNewNumericResultDeatils(numericResult);
                                                SampleCount = SampleCount + 1;
                                                //if (ServiceName == "Lab Services")
                                                //{
                                                //labtest = _orderRepo.GetTestDetailsForOutsourcedLab(orderHeader.OrderID, HospitalId);
                                                //if (labtest.Count > 0)  // Ensure there are test details
                                                //{
                                                //    for(int i=0; i<labtest.Count; i++)
                                                //    ResultCount = _workflowRepo.InsertLabOrdersForOutsourcedLab(labtest[i].LIS_TESTID, orderHeader.OrderID);
                                                //}
                                                //}
                                            }
                                            // long ResultCount = 0;
                                            if (!isFeaturesExists)
                                                if (ServiceName == "Radiology Services")
                                                {
                                                    //No need of this action in Radiology as of now - 15/02/2022 Habib
                                                    //ResultCount = _workflowRepo.UpdateRadiologySampleCollectionInNumericResult(Convert.ToInt32(patientTestOrder.OrderDetails[count].TestID), orderHeader.OrderID, UserID);
                                                }
                                            //else
                                            //{
                                            //    ResultCount = _workflowRepo.UpdateSampleCollectionInNumericResult(Convert.ToInt32(patientTestOrder.OrderDetails[count].TestID), orderHeader.OrderID, UserID);
                                            //}
                                           // ResultCount = _workflowRepo.InsertLabOrdersForOutsourcedLab(orderDetails.TestID, orderHeader.OrderID);

                                        }
                                    
                                    }
                                    //if (ServiceName == "Lab Services")
                                    //{
                                    //    labtest = _orderRepo.GetTestDetailsForOutsourcedLab(orderHeader.OrderID, HospitalId);
                                    //    if (labtest.Count > 0)  // Ensure there are test details
                                    //    {
                                    //        HashSet<long> InsertedTestId = new HashSet<long>(); // track inserted test Id
                                    //        List<long> testIdsToInsert = new List<long>();

                                    //        foreach(var test in labtest)
                                    //        {
                                    //            if(InsertedTestId.Add(test.LIS_TESTID))
                                    //            {
                                    //                testIdsToInsert.Add(test.LIS_TESTID);
                                    //            }
                                    //        }

                                    //        foreach (var testid in testIdsToInsert)
                                    //        {
                                    //            ResultCount = _workflowRepo.InsertLabOrdersForOutsourcedLab(testid, orderHeader.OrderID);
                                    //        }

                                    //        //for (int i = 0; i < labtest.Count; i++)
                                    //        //{
                                    //        //    long testid = labtest[i].LIS_TESTID;
                                    //        //    if (!InsertedTestId.Contains(testid))
                                    //        //    {
                                    //        //        ResultCount = _workflowRepo.InsertLabOrdersForOutsourcedLab(labtest[i].LIS_TESTID, orderHeader.OrderID);
                                    //        //        InsertedTestId.Add(testid);
                                    //        //    }

                                    //        //}
                                    //    }
                                    //}
                                }

                                isLabIntegrationFeaturesExists = _userRoleRepo.GetFeaturesByFeatureName(RoleID, "Lab Workflow", "Lab Workflow Integration");
                                
                                if(isLabIntegrationFeaturesExists)
                                {
                                    labtest = _orderRepo.GetTestDetailsForOutsourcedLab(orderHeader.OrderID, HospitalId);
                                    for (int i = 0; i < labtest.Count; i++)
                                    {
                                        long testid = labtest[i].LIS_TESTID;

                                        ResultCount = _workflowRepo.InsertLabOrdersForOutsourcedLab(labtest[i].LIS_TESTID, orderHeader.OrderID);
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("Lab Workflow Integration feature is not enabled.");
                                }

                                
                                if (SampleCount > 0)
                                {
                                    LandingScreen landingScreen = new LandingScreen()
                                    {
                                        LIS_ORDERID = orderHeader.OrderID,
                                        LIS_VISITID = patientTestOrder.VisitID,
                                        LIS_TOTALSAMPLE = SampleCount,
                                        LIS_PENDINGSAMPLE = SampleCount,
                                        HospitalID = HospitalId,
                                        HIS_CreatDt = timezoneUtility.Gettimezone(Timezoneid),
                                        CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                    };
                                    result = _orderRepo.CreateNewLandingScreenDeatils(landingScreen);
                                }
                                if (RadiologyCount > 0)
                                {
                                    LandingScreen landingScreen = new LandingScreen()
                                    {
                                        LIS_ORDERID = orderHeader.OrderID,
                                        LIS_VISITID = patientTestOrder.VisitID,
                                        LIS_TOTALSAMPLE = RadiologyCount,
                                        LIS_PENDINGSAMPLE = RadiologyCount,
                                        HospitalID = HospitalId,
                                        HIS_CreatDt = timezoneUtility.Gettimezone(Timezoneid),
                                        CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                    };

                                    result = _orderRepo.CreateNewRadiologyLandingScreenDeatils(landingScreen);
                                }
                                OrderPayments orderPayments = new OrderPayments()
                                {
                                    OrderID = orderHeader.OrderID,
                                    CashReceivedAmt = patientTestOrder.CashReceivedAmt,
                                    CreditCardAmt = patientTestOrder.CreditCardAmt,
                                    DebitCardAmt = patientTestOrder.DebitCardAmt,
                                    ThroughBankAmt = patientTestOrder.ThroughBankAmt,
                                    ChequeAmt = patientTestOrder.ChequeAmt,
                                    CreditCardNumber = patientTestOrder.CreditCardNumber,
                                    DebitCardNumber = patientTestOrder.DebitCardNumber,
                                    CreditCardTransactionID = patientTestOrder.CreditCardTransactionID,
                                    DebitCardTransactionID = patientTestOrder.DebitCardTransactionID,
                                    BankName = patientTestOrder.BankName,
                                    BankTransactionID = patientTestOrder.BankTransactionID,
                                    ChequeNo = patientTestOrder.ChequeNo,
                                    IsActive = true,
                                };
                                int Result = _orderRepo.CreateNewOrderPayment(orderPayments);
                                Result = _orderRepo.UpdateAfterOrderCreate(1, 0, orderHeader.VisitID);
                                
                                if (Result > 0)
                                {

                                    if (!isFeaturesExists)
                                        LandingScreen = _workflowRepo.UpdateSampleCollection(0, SampleCount, OrderID, UserID);
                                    Status = 1;
                                    StausText = "Save Success";

                                }
                                //ResultCount = _workflowRepo.InsertLabOrdersForOutsourcedLab(orderHeader.TestID, orderHeader.OrderID);

                                int SampleTestCount = ((int)_workflowRepo.GetSampleOrderCount(OrderID));
                                LandingScreen = _workflowRepo.UpdateSampleOrder(SampleTestCount, 0, OrderID, UserID);
                                //string ServiceName = _orderRepo.GetServiceCategory(patientTestOrder.OrderDetails[count].TestID, HospitalId);
                                ///string ServiceName = patientTestOrder.OrderDetails[count].ServiceName;

                                //if (ServiceName == "Lab Services")
                                //{
                                    //labtest = _orderRepo.GetTestDetailsForOutsourcedLab(orderHeader.OrderID, HospitalId);
                                    //if (lsttest.Count > 0)  // Ensure there are test details
                                    //{
                                    //    ResultCount = _workflowRepo.InsertLabOrdersForOutsourcedLab(labtest[0].LIS_TESTID, orderHeader.OrderID);
                                    //}
                                //}
                            }
                        
                        }
                        else
                        {
                            Status = 0;
                            StausText = "Logical Error";
                        }
                    }
                }
                else
                {

                        HospitalMaster MaxIDHospital = _hospitalRepo.GetMaxIDByHospital(HospitalId);

                        IPOrderID = MaxIDHospital.MaxIPOrderID + 1;
                        if (MaxIDHospital.IPOrderPrefix == "" || MaxIDHospital.IPOrderPrefix == null)
                            MaxIDHospital.IPOrderPrefix = "IP";

                        patientTestOrder.IPPatOrderID = _orderRepo.GetPatOrderID(patientTestOrder.OrderID);

                        OrderHeader orderHeader = new OrderHeader()
                        {
                            OrderID = patientTestOrder.OrderID,
                            PatOrderID = patientTestOrder.PatOrderID,
                            OrderPatID = patientTestOrder.OrderPatID,
                            VisitID = patientTestOrder.VisitID,
                            IsOrderActive = true,
                            Ord_Grandtotal = patientTestOrder.Ord_Grandtotal,
                            Ord_Granddiscount = patientTestOrder.Ord_Granddiscount,
                            Ord_GranddistypeID = patientTestOrder.Ord_GranddistypeID,
                            Ord_nettotal = patientTestOrder.Ord_nettotal,
                            Finyear = patientTestOrder.Finyear,
                            RECIEVEDAMT = patientTestOrder.RECIEVEDAMT,
                            PENDINGTOPAY = patientTestOrder.PENDINGTOPAY,
                            HospitalID = HospitalId,
                            Currentpendingamount = patientTestOrder.Currentpendingamount,
                            IsSentforAuthorise = 1,
                            AuthoriseUserCode = patientTestOrder.AuthoriseUserCode,
                            OP_RefundAmt = patientTestOrder.OP_RefundAmt,
                            OP_Current_Refund = patientTestOrder.OP_Current_Refund,
                            CreateDt = timezoneUtility.Gettimezone(Timezoneid),
                            CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                            ModifyDt = timezoneUtility.Gettimezone(Timezoneid),
                            ModifiedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"))
                        };

                        IPOrderHeader iPOrderHeader = new IPOrderHeader()
                        {
                            HIS_IP_PatOrderID = patientTestOrder.IPPatOrderID,
                            HIS_IP_ORDERStartDate = timezoneUtility.Gettimezone(Timezoneid),
                            HIS_IP_OrderPatID = patientTestOrder.OrderPatID,
                            HIS_IP_ADMISSIONID = Convert.ToInt32(patientTestOrder.AdmitID),
                            HIS_IP_ORDERTYPE = "",
                            HIS_IP_OrderDt = timezoneUtility.Gettimezone(Timezoneid),
                            HIS_IP_ORDER_PayFlag = false,
                            HIS_IP_FirstAdmitBedID = Convert.ToInt32(patientTestOrder.BedId),
                            HIS_IP_CurrentBedID = Convert.ToInt32(patientTestOrder.BedId),
                            HIS_IP_OrderIsActive = true,
                            PH_Grand_total = patientTestOrder.Ord_nettotal,
                            HospitalID = HospitalId
                        };

                        List<IPOrderHeader> IsIPOrderIDExists = _orderRepo.IsIPPatOrderIDExist(orderHeader.PatOrderID, HospitalId);
                        if (IsIPOrderIDExists.Count > 0)
                        {
                            MaxIDHospital = _hospitalRepo.GetMaxIDByHospital(HospitalId);
                            if (MaxIDHospital.IPOrderPrefix == "" || MaxIDHospital.IPOrderPrefix == null)
                                MaxIDHospital.IPOrderPrefix = "IP";

                            IPOrderID = MaxIDHospital.MaxIPOrderID + 1;
                            iPOrderHeader.HIS_IP_PatOrderID = MaxIDHospital.IPOrderPrefix + IPOrderID.ToString();
                            orderHeader.PatOrderID = patientTestOrder.PatOrderID;
                        }

                        PatOrderID = orderHeader.PatOrderID;
                        IPPatOrderID = patientTestOrder.PatOrderID;

                        bool isHeaderSuccess = _orderRepo.UpdateOrderHeader(orderHeader);
                        bool isIPOrderSuccess = _orderRepo.CreateNewIPOrder(iPOrderHeader);
                        if (isHeaderSuccess && isIPOrderSuccess)
                        {
                            _hospitalRepo.UpdateMaxOrderIDByHospital(IPOrderID, HospitalId, "IPOrderID");
                            if (patientTestOrder.OrderDetails.Length > 0)
                            {
                                OrderID = orderHeader.OrderID;
                                IPOrderID = iPOrderHeader.HIS_IP_ORDERID;
                                for (int count = 0; count < patientTestOrder.OrderDetails.Length; count++)
                                {
                                    string ServiceName = patientTestOrder.OrderDetails[count].ServiceName;
                                    DateTime ExDate = DateTime.Now;
                                    DateTime RunningExpiryDate = GetDataformat(patientTestOrder.OrderDetails[count].CreatedDt, ExDate);
                                    OrderDetails orderDetails = new OrderDetails()
                                    {
                                        OrderId = orderHeader.OrderID,
                                        PatOrderID = orderHeader.PatOrderID,
                                        TestID = patientTestOrder.OrderDetails[count].TestID,
                                        DoctorID = patientTestOrder.OrderDocCode,
                                        DepartmentID = Departmentid,
                                        IsOrderListActive = true,
                                        CreatedDt = timezoneUtility.Gettimezone(Timezoneid),
                                        CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                        ModifiedDt = timezoneUtility.Gettimezone(Timezoneid),
                                        ModifiedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                        ISStat = patientTestOrder.OrderDetails[count].ISStat,
                                        Ordqty = patientTestOrder.OrderDetails[count].Ordqty,
                                        Ordprice = patientTestOrder.OrderDetails[count].Ordprice,
                                        Orddiscount = patientTestOrder.OrderDetails[count].Orddiscount,
                                        Ordtotal = patientTestOrder.OrderDetails[count].Ordtotal,
                                        HospitalID = HospitalId,
                                        PackageID = patientTestOrder.OrderDetails[count].PackageID,
                                        InsuranceID = patientTestOrder.OrderDetails[count].InsuranceID,
                                        IsInsurance = patientTestOrder.OrderDetails[count].IsInsurance,
                                        IsCompany = patientTestOrder.OrderDetails[count].IsCompany,
                                        CompanyID = patientTestOrder.OrderDetails[count].CompanyID
                                    };
                                    IPOrderDtl iPOrderDtl = new IPOrderDtl()
                                    {
                                        HIS_IP_PatAdmissionID = Convert.ToInt32(patientTestOrder.AdmitID),
                                        HIS_IP_ORDERID = iPOrderHeader.HIS_IP_ORDERID,
                                        HIS_IP_PatOrderID = iPOrderHeader.HIS_IP_PatOrderID,
                                        HIS_IP_BedID_whileOrder = 0,
                                        HIS_IP_ORDER_TestID = patientTestOrder.OrderDetails[count].TestID,
                                        HIS_IP_Order_Trans_Dt = timezoneUtility.Gettimezone(Timezoneid),
                                        HIS_IP_ORDER_isStat = patientTestOrder.OrderDetails[count].ISStat,
                                        HIS_IP_OrdQty = patientTestOrder.OrderDetails[count].Ordqty,
                                        HIS_IP_OrdPrice = patientTestOrder.OrderDetails[count].Ordprice,
                                        HIS_IP_Ord_RowTotal = patientTestOrder.OrderDetails[count].Ordtotal,
                                        HIS_IP_ORDER_CancelFlag = false,
                                        HIS_IP_OrderCreatedUserCode = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                        HIS_IP_OrderCreatedDttime = timezoneUtility.Gettimezone(Timezoneid),
                                        ISPACKAGE = false,
                                        UPDATE_USER = timezoneUtility.Gettimezone(Timezoneid),
                                        UPDATE_DATETIME = timezoneUtility.Gettimezone(Timezoneid),
                                        HIS_OP_Orderid = Convert.ToInt32(orderHeader.OrderID),
                                        HIS_IP_Order_DocID = Convert.ToInt32(patientTestOrder.OrderDetails[count].DoctorID),
                                        InsuranceID = Convert.ToInt32(patientTestOrder.OrderDetails[count].InsuranceID),
                                        IsInsurance = patientTestOrder.OrderDetails[count].IsInsurance,
                                        IsCompany = patientTestOrder.OrderDetails[count].IsCompany,
                                        CompanyID = patientTestOrder.OrderDetails[count].CompanyID,
                                        DoctorID = patientTestOrder.OrderDetails[count].PerformingDoctorID,
                                        DoctorAmt = patientTestOrder.OrderDetails[count].PerformingDoctorAmt - patientTestOrder.OrderDetails[count].Orddiscount
                                    };
                                    long CheckTestIDExist = _orderRepo.CheckTestIDExist(patientTestOrder.OrderDetails[count].TestID, orderHeader.OrderID);
                                    //check this if condition
                                    if (CheckTestIDExist == 0)
                                        result = _orderRepo.CreateNewOrderDeatils(orderDetails);
                                    else
                                        result = _orderRepo.UpdateOrderDeatils(orderDetails);
                                    CheckTestIDExist = _orderRepo.CheckTestIDExist(patientTestOrder.OrderDetails[count].TestID, iPOrderHeader.HIS_IP_ORDERID);
                                    if (CheckTestIDExist == 0)
                                        result = _orderRepo.CreateNewIP_OrderDtl(iPOrderDtl);
                                    else
                                        result = _orderRepo.UpdateIP_OrderDtl(iPOrderDtl);
                                    lsttest = _orderRepo.GetTestStatus(patientTestOrder.OrderDetails[count].TestID);
                                    if (lsttest.Count > 0)
                                    {
                                        //long ProfileID = _orderRepo.GetProfileIDByTestID(patientTestOrder.OrderDetails[count].TestID);
                                        long ProfileID = lsttest[0].ProfileID;
                                        long PackageID = lsttest[0].PackageID;
                                        if (ProfileID != 0)
                                        {
                                            lsttest = _orderRepo.GetProfileTestDetails(ProfileID, HospitalId);
                                            if (lsttest.Count > 0)
                                            {
                                                for (int z = 0; z < lsttest.Count; z++)
                                                {
                                                    LaborderDetails laborderDetails = new LaborderDetails()
                                                    {
                                                        LIS_ORDERID = orderHeader.OrderID,
                                                        LIS_VISITID = patientTestOrder.VisitID,
                                                        LIS_TESTID = lsttest[z].TestId,
                                                        LIS_PROFILEID = lsttest[z].ProfileID,
                                                        LIS_PACKAGEID = 0,
                                                        LIS_DEPTID = lsttest[0].DeptType,
                                                        LIS_BARCODEID = "0",
                                                        LIS_SAMPLETYPEID = lsttest[z].Sampletype,
                                                        LIS_CONTAINERID = lsttest[z].ContainerType,
                                                        LIS_SAMPLECOLLECTED = false,
                                                        LIS_SAMPLECOLLECTEDBY = "",
                                                        LIS_SAMPLECOLLECTEDDTTM = "",
                                                        LIS_BARCODEPRINTCOUNT = 0,
                                                        LIS_SAMPLERECEIVEDBY = "",
                                                        LIS_SAMPLERECEIVEDDTTM = "",
                                                        LIS_SAMPLEDISCARD = false,
                                                        LIS_SAMPLEDISCAREDBY = "",
                                                        LIS_SAMPLEDISCAREDDTTM = "",
                                                        LIS_SAMPLEDISCARDCOMMENT = "",
                                                        LIS_SAMPLESTATUSFLAG = 0,
                                                        LIS_ISStat = patientTestOrder.OrderDetails[count].ISStat,
                                                        LIS_ISSAMPLERECOLLECTED = false,
                                                        LIS_SAMPLERECOLLECTDTTM = "",
                                                        LIS_SAMPLERECOLLECTEDBY = "",
                                                        LIS_SAMPLECANCELFLAG = false,
                                                        HospitalID = HospitalId,
                                                        LIS_HistoFlag = false,
                                                        HL7_Generated_Flag = false,
                                                        LIS_Outsource_Flag = false,
                                                        LIS_Micro_Flag = false,
                                                        HIS_CreatDt = timezoneUtility.Gettimezone(Timezoneid),
                                                        CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                    };
                                                    result = _orderRepo.CreateNewLabOrderDeatils(laborderDetails);

                                                NumericResult numericResult = new NumericResult()
                                                {
                                                    LIS_ORDERID = orderHeader.OrderID,
                                                    LIS_TESTID = lsttest[z].TestId,
                                                    LIS_PROFILEID = lsttest[z].ProfileID,
                                                    LIS_PACKAGEID = 0,
                                                    HospitalID = HospitalId,
                                                    LIS_CREATEBY = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                    CREATEDDTTM = timezoneUtility.Gettimezone(Timezoneid),
                                                };
                                                result = _orderRepo.CreateNewNumericResultDeatils(numericResult);
                                                //long ResultCount = 0;
                                                //if (!isFeaturesExists)
                                                //    ResultCount = _workflowRepo.UpdateSampleCollectionInNumericResult(lsttest[z].TestId, orderHeader.OrderID, UserID);
                                                SampleCount = SampleCount + 1;
                                            }
                                        }
                                    }
                                    else if (PackageID != 0)
                                    {
                                        lsttest = _orderRepo.GetPackageTestDetails(PackageID, HospitalId);
                                        if (lsttest.Count > 0)
                                        {
                                            for (int y = 0; y < lsttest.Count; y++)
                                            {
                                                lstprofiletest = _orderRepo.GetTestStatus(lsttest[y].TestId);
                                                if (lstprofiletest.Count > 0)
                                                {
                                                    long PProfileID = lstprofiletest[0].ProfileID;
                                                    if (PProfileID != 0)
                                                    {
                                                        lstprofiletest = _orderRepo.GetProfileTestDetails(PProfileID, HospitalId);
                                                        if (lstprofiletest.Count > 0)
                                                        {
                                                            for (int z = 0; z < lstprofiletest.Count; z++)
                                                            {
                                                                LaborderDetails laborderDetails = new LaborderDetails()
                                                                {
                                                                    LIS_ORDERID = orderHeader.OrderID,
                                                                    LIS_VISITID = patientTestOrder.VisitID,
                                                                    LIS_TESTID = lstprofiletest[z].TestId,
                                                                    LIS_PROFILEID = lstprofiletest[z].ProfileID,
                                                                    LIS_PACKAGEID = 0,
                                                                    LIS_DEPTID = lstprofiletest[0].DeptType,
                                                                    LIS_BARCODEID = "0",
                                                                    LIS_SAMPLETYPEID = lstprofiletest[z].Sampletype,
                                                                    LIS_CONTAINERID = lstprofiletest[z].ContainerType,
                                                                    LIS_SAMPLECOLLECTED = false,
                                                                    LIS_SAMPLECOLLECTEDBY = "",
                                                                    LIS_SAMPLECOLLECTEDDTTM = "",
                                                                    LIS_BARCODEPRINTCOUNT = 0,
                                                                    LIS_SAMPLERECEIVEDBY = "",
                                                                    LIS_SAMPLERECEIVEDDTTM = "",
                                                                    LIS_SAMPLEDISCARD = false,
                                                                    LIS_SAMPLEDISCAREDBY = "",
                                                                    LIS_SAMPLEDISCAREDDTTM = "",
                                                                    LIS_SAMPLEDISCARDCOMMENT = "",
                                                                    LIS_SAMPLESTATUSFLAG = 0,
                                                                    LIS_ISStat = patientTestOrder.OrderDetails[count].ISStat,
                                                                    LIS_ISSAMPLERECOLLECTED = false,
                                                                    LIS_SAMPLERECOLLECTDTTM = "",
                                                                    LIS_SAMPLERECOLLECTEDBY = "",
                                                                    LIS_SAMPLECANCELFLAG = false,
                                                                    HospitalID = HospitalId,
                                                                    LIS_HistoFlag = false,
                                                                    HL7_Generated_Flag = false,
                                                                    LIS_Outsource_Flag = false,
                                                                    LIS_Micro_Flag = false,
                                                                    HIS_CreatDt = timezoneUtility.Gettimezone(Timezoneid),
                                                                    CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                                };
                                                                result = _orderRepo.CreateNewLabOrderDeatils(laborderDetails);

                                                                NumericResult numericResult = new NumericResult()
                                                                {
                                                                    LIS_ORDERID = orderHeader.OrderID,
                                                                    LIS_TESTID = lstprofiletest[z].TestId,
                                                                    LIS_PROFILEID = lstprofiletest[z].ProfileID,
                                                                    LIS_PACKAGEID = Convert.ToInt32(PackageID),
                                                                    HospitalID = HospitalId,
                                                                    LIS_CREATEBY = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                                    CREATEDDTTM = timezoneUtility.Gettimezone(Timezoneid),
                                                                };
                                                                result = _orderRepo.CreateNewNumericResultDeatils(numericResult);
                                                                //long ResultCount = 0;
                                                                //if (!isFeaturesExists)
                                                                //    ResultCount = _workflowRepo.UpdateSampleCollectionInNumericResult(lstprofiletest[z].TestId, orderHeader.OrderID, UserID);
                                                                SampleCount = SampleCount + 1;
                                                            }
                                                        }
                                                    }
                                                    else
                                                    {
                                                        string Servicename = _orderRepo.GetServiceCategory(patientTestOrder.OrderDetails[count].TestID, HospitalId);
                                                        NumericResult numericResult = new NumericResult()
                                                        {
                                                            LIS_ORDERID = orderHeader.OrderID,
                                                            LIS_TESTID = lsttest[y].TestId,
                                                            LIS_PROFILEID = lstprofiletest[0].ProfileID,
                                                            LIS_PACKAGEID = Convert.ToInt32(PackageID),
                                                            HospitalID = HospitalId,
                                                            LIS_CREATEBY = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                            CREATEDDTTM = timezoneUtility.Gettimezone(Timezoneid),
                                                        };
                                                        if (Servicename == "Lab Services")
                                                        {
                                                            LaborderDetails laborderDetails = new LaborderDetails()
                                                            {
                                                                LIS_ORDERID = orderHeader.OrderID,
                                                                LIS_VISITID = patientTestOrder.VisitID,
                                                                LIS_TESTID = patientTestOrder.OrderDetails[count].TestID,
                                                                LIS_PROFILEID = lstprofiletest[0].ProfileID,
                                                                LIS_PACKAGEID = lstprofiletest[0].PackageID,
                                                                LIS_DEPTID = lstprofiletest[0].DeptType,
                                                                LIS_BARCODEID = "0",
                                                                LIS_SAMPLETYPEID = lstprofiletest[0].Sampletype,
                                                                LIS_CONTAINERID = lstprofiletest[0].ContainerType,
                                                                LIS_SAMPLECOLLECTED = false,
                                                                LIS_SAMPLECOLLECTEDBY = "",
                                                                LIS_SAMPLECOLLECTEDDTTM = "",
                                                                LIS_BARCODEPRINTCOUNT = 0,
                                                                LIS_SAMPLERECEIVEDBY = "",
                                                                LIS_SAMPLERECEIVEDDTTM = "",
                                                                LIS_SAMPLEDISCARD = false,
                                                                LIS_SAMPLEDISCAREDBY = "",
                                                                LIS_SAMPLEDISCAREDDTTM = "",
                                                                LIS_SAMPLEDISCARDCOMMENT = "",
                                                                LIS_SAMPLESTATUSFLAG = 0,
                                                                LIS_ISStat = patientTestOrder.OrderDetails[count].ISStat,
                                                                LIS_ISSAMPLERECOLLECTED = false,
                                                                LIS_SAMPLERECOLLECTDTTM = "",
                                                                LIS_SAMPLERECOLLECTEDBY = "",
                                                                LIS_SAMPLECANCELFLAG = false,
                                                                HospitalID = HospitalId,
                                                                LIS_HistoFlag = false,
                                                                HL7_Generated_Flag = false,
                                                                LIS_Outsource_Flag = false,
                                                                LIS_Micro_Flag = false,
                                                                HIS_CreatDt = timezoneUtility.Gettimezone(Timezoneid),
                                                                CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                            };
                                                            result = _orderRepo.CreateNewLabOrderDeatils(laborderDetails);
                                                            result = _orderRepo.CreateNewNumericResultDeatils(numericResult);
                                                            //long ResultCount = 0;
                                                            //if (!isFeaturesExists)
                                                            //    ResultCount = _workflowRepo.UpdateSampleCollectionInNumericResult(lsttest[y].TestId, orderHeader.OrderID, UserID);
                                                            SampleCount = SampleCount + 1;
                                                        }
                                                        if (Servicename == "Radiology Services")
                                                        {
                                                            result = _orderRepo.CreateNewRadiologyNumericResultDeatils(numericResult);
                                                            RadiologyCount = RadiologyCount + 1;
                                                        }
                                                    }
                                                }
                                                else
                                                {
                                                    LaborderDetails laborderDetails = new LaborderDetails()
                                                    {
                                                        LIS_ORDERID = orderHeader.OrderID,
                                                        LIS_VISITID = patientTestOrder.VisitID,
                                                        LIS_TESTID = lsttest[y].TestId,
                                                        LIS_PROFILEID = lsttest[0].ProfileID,
                                                        LIS_PACKAGEID = lsttest[0].PackageID,
                                                        LIS_DEPTID = lsttest[0].DeptType,
                                                        LIS_BARCODEID = "0",
                                                        LIS_SAMPLETYPEID = lsttest[0].Sampletype,
                                                        LIS_CONTAINERID = lsttest[0].ContainerType,
                                                        LIS_SAMPLECOLLECTED = false,
                                                        LIS_SAMPLECOLLECTEDBY = "",
                                                        LIS_SAMPLECOLLECTEDDTTM = "",
                                                        LIS_BARCODEPRINTCOUNT = 0,
                                                        LIS_SAMPLERECEIVEDBY = "",
                                                        LIS_SAMPLERECEIVEDDTTM = "",
                                                        LIS_SAMPLEDISCARD = false,
                                                        LIS_SAMPLEDISCAREDBY = "",
                                                        LIS_SAMPLEDISCAREDDTTM = "",
                                                        LIS_SAMPLEDISCARDCOMMENT = "",
                                                        LIS_SAMPLESTATUSFLAG = 0,
                                                        LIS_ISStat = patientTestOrder.OrderDetails[count].ISStat,
                                                        LIS_ISSAMPLERECOLLECTED = false,
                                                        LIS_SAMPLERECOLLECTDTTM = "",
                                                        LIS_SAMPLERECOLLECTEDBY = "",
                                                        LIS_SAMPLECANCELFLAG = false,
                                                        HospitalID = HospitalId,
                                                        LIS_HistoFlag = false,
                                                        HL7_Generated_Flag = false,
                                                        LIS_Outsource_Flag = false,
                                                        LIS_Micro_Flag = false,
                                                        HIS_CreatDt = timezoneUtility.Gettimezone(Timezoneid),
                                                        CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                    };
                                                    result = _orderRepo.CreateNewLabOrderDeatils(laborderDetails);
                                                    NumericResult numericResult = new NumericResult()
                                                    {
                                                        LIS_ORDERID = orderHeader.OrderID,
                                                        LIS_TESTID = lsttest[y].TestId,
                                                        LIS_PROFILEID = lsttest[0].ProfileID,
                                                        LIS_PACKAGEID = lsttest[0].PackageID,
                                                        HospitalID = HospitalId,
                                                        LIS_CREATEBY = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                        CREATEDDTTM = timezoneUtility.Gettimezone(Timezoneid),
                                                    };
                                                    result = _orderRepo.CreateNewNumericResultDeatils(numericResult);
                                                    //long ResultCount = 0;
                                                    //if (!isFeaturesExists)
                                                    //    ResultCount = _workflowRepo.UpdateSampleCollectionInNumericResult(lsttest[y].TestId, orderHeader.OrderID, UserID);
                                                    SampleCount = SampleCount + 1;
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {
                                        LaborderDetails laborderDetails = new LaborderDetails()
                                        {
                                            LIS_ORDERID = orderHeader.OrderID,
                                            LIS_VISITID = patientTestOrder.VisitID,
                                            LIS_TESTID = patientTestOrder.OrderDetails[count].TestID,
                                            LIS_PROFILEID = lsttest[0].ProfileID,
                                            LIS_PACKAGEID = lsttest[0].PackageID,
                                            LIS_DEPTID = lsttest[0].DeptType,
                                            LIS_BARCODEID = "0",
                                            LIS_SAMPLETYPEID = lsttest[0].Sampletype,
                                            LIS_CONTAINERID = lsttest[0].ContainerType,
                                            LIS_SAMPLECOLLECTED = false,
                                            LIS_SAMPLECOLLECTEDBY = "",
                                            LIS_SAMPLECOLLECTEDDTTM = "",
                                            LIS_BARCODEPRINTCOUNT = 0,
                                            LIS_SAMPLERECEIVEDBY = "",
                                            LIS_SAMPLERECEIVEDDTTM = "",
                                            LIS_SAMPLEDISCARD = false,
                                            LIS_SAMPLEDISCAREDBY = "",
                                            LIS_SAMPLEDISCAREDDTTM = "",
                                            LIS_SAMPLEDISCARDCOMMENT = "",
                                            LIS_SAMPLESTATUSFLAG = 0,
                                            LIS_ISStat = patientTestOrder.OrderDetails[count].ISStat,
                                            LIS_ISSAMPLERECOLLECTED = false,
                                            LIS_SAMPLERECOLLECTDTTM = "",
                                            LIS_SAMPLERECOLLECTEDBY = "",
                                            LIS_SAMPLECANCELFLAG = false,
                                            HospitalID = HospitalId,
                                            LIS_HistoFlag = false,
                                            HL7_Generated_Flag = false,
                                            LIS_Outsource_Flag = false,
                                            LIS_Micro_Flag = false,
                                            HIS_CreatDt = timezoneUtility.Gettimezone(Timezoneid),
                                            CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                        };
                                        result = _orderRepo.CreateNewLabOrderDeatils(laborderDetails);

                                        NumericResult numericResult = new NumericResult()
                                        {
                                            LIS_ORDERID = orderHeader.OrderID,
                                            LIS_TESTID = patientTestOrder.OrderDetails[count].TestID,
                                            LIS_PROFILEID = lsttest[0].ProfileID,
                                            LIS_PACKAGEID = lsttest[0].PackageID,
                                            HospitalID = HospitalId,
                                            LIS_CREATEBY = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                            CREATEDDTTM = timezoneUtility.Gettimezone(Timezoneid),
                                        };
                                        if (ServiceName == "Radiology Services")
                                        {
                                            result = _orderRepo.CreateNewRadiologyNumericResultDeatils(numericResult);
                                            RadiologyCount = RadiologyCount + 1;
                                        }
                                        else
                                        {
                                            result = _orderRepo.CreateNewNumericResultDeatils(numericResult);
                                            SampleCount = SampleCount + 1;
                                        }
                                        // result = _orderRepo.CreateNewNumericResultDeatils(numericResult);
                                       // long ResultCount = 0;
                                        if (!isFeaturesExists)
                                            if (ServiceName == "Radiology Services")
                                            {
                                                //No need of this action in Radiology as of now - 15/02/2022 Habib
                                                //ResultCount = _workflowRepo.UpdateRadiologySampleCollectionInNumericResult(Convert.ToInt32(patientTestOrder.OrderDetails[count].TestID), orderHeader.OrderID, UserID);
                                            }
                                            //else
                                            //{
                                            //    ResultCount = _workflowRepo.UpdateSampleCollectionInNumericResult(Convert.ToInt32(patientTestOrder.OrderDetails[count].TestID), orderHeader.OrderID, UserID);
                                            //    // SampleCount = SampleCount + 1;

                                            //}
                                    }
                                }
                            }
                            if (SampleCount > 0)
                            {
                                LandingScreen landingScreen = new LandingScreen()
                                {
                                    LIS_ORDERID = orderHeader.OrderID,
                                    LIS_VISITID = patientTestOrder.VisitID,
                                    LIS_TOTALSAMPLE = SampleCount,
                                    LIS_PENDINGSAMPLE = SampleCount,
                                    HospitalID = HospitalId,
                                    HIS_CreatDt = timezoneUtility.Gettimezone(Timezoneid),
                                    CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                };
                                result = _orderRepo.CreateNewLandingScreenDeatils(landingScreen);
                            }
                            if (RadiologyCount > 0)
                            {
                                LandingScreen landingScreen = new LandingScreen()
                                {
                                    LIS_ORDERID = orderHeader.OrderID,
                                    LIS_VISITID = patientTestOrder.VisitID,
                                    LIS_TOTALSAMPLE = RadiologyCount,
                                    LIS_PENDINGSAMPLE = RadiologyCount,
                                    HospitalID = HospitalId,
                                    HIS_CreatDt = timezoneUtility.Gettimezone(Timezoneid),
                                    CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                };

                                    result = _orderRepo.CreateNewRadiologyLandingScreenDeatils(landingScreen);
                                }
                                OrderPayments orderPayments = new OrderPayments()
                                {
                                    OrderID = orderHeader.OrderID,
                                    CashReceivedAmt = patientTestOrder.CashReceivedAmt,
                                    CreditCardAmt = patientTestOrder.CreditCardAmt,
                                    DebitCardAmt = patientTestOrder.DebitCardAmt,
                                    ThroughBankAmt = patientTestOrder.ThroughBankAmt,
                                    ChequeAmt = patientTestOrder.ChequeAmt,
                                    CreditCardNumber = patientTestOrder.CreditCardNumber,
                                    DebitCardNumber = patientTestOrder.DebitCardNumber,
                                    CreditCardTransactionID = patientTestOrder.CreditCardTransactionID,
                                    DebitCardTransactionID = patientTestOrder.DebitCardTransactionID,
                                    BankName = patientTestOrder.BankName,
                                    BankTransactionID = patientTestOrder.BankTransactionID,
                                    ChequeNo = patientTestOrder.ChequeNo,
                                    IsActive = true,
                                };
                                int Result = _orderRepo.UpdateOrderPayment(orderPayments);
                                Result = _orderRepo.UpdateAfterOrderCreate(1, 0, orderHeader.VisitID);
                                if (Result > 0)
                                {


                                    isFeaturesExists = _userRoleRepo.GetFeaturesByFeatureName(RoleID, "Lab Workflow", "Sample Collection");
                                    if (!isFeaturesExists)
                                        LandingScreen = _workflowRepo.UpdateSampleCollection(0, SampleCount, OrderID, UserID);
                                    Status = 1;
                                    StausText = "Save Success";
                                }
                            }
                            int SampleTestCount = ((int)_workflowRepo.GetSampleOrderCount(OrderID));
                            LandingScreen = _workflowRepo.UpdateSampleOrder(SampleTestCount, SampleCount, OrderID, UserID);
                        }
                        else
                        {
                            Status = 0;
                            StausText = "Logical Error";
                        }
                    }
                }      
            }

            catch (Exception ex)
            {
                Status = 0;
                StausText = "Error";
                _errorlog.WriteErrorLog(ex.InnerException.ToString());
            }
            return Json(new { status = Status, statusText = StausText, orderID = OrderID, iporderId = IPOrderID, alert = validation });
        }
        [HttpGet]
        public JsonResult GetAdmissionInfoByPatID(string PatientId)
        {
            List<AdmissionInfo> lstResult = new List<AdmissionInfo>();
            long HospitalId = 0;
            try
            {
                HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _orderRepo.GetAdmissionInfoByPatID(PatientId, HospitalId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        #endregion

        #region Raffi for Due
        [HttpPost]
        public JsonResult CreateNewDue([FromBody] DueHeader patientTestOrder)
        {
            int Status = 0;
            string StausText = "";
            long isHeaderSuccess = 0;
            long DueVoucherId = 0;
            try
            {
                TimezoneUtility timezoneUtility = new TimezoneUtility();
                string Timezoneid = HttpContext.Session.GetString("TimezoneID") ?? "India Standard Time";
                string CurrentDateTime = timezoneUtility.Gettimezone(Timezoneid);
                int HospitalId = Convert.ToInt16(HttpContext.Session.GetString("Hospitalid"));
                List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
                long ClinicID = logins[0].ClinicID;
                List<ClinicConfig> lstConfig = _patientRepo.GetClinicConfigByID("Due", ClinicID, HospitalId);
                string NameSpace = _patientRepo.GetNameSpace("Due");
                if(lstConfig.Count > 0)
                {
                    byte[] LastTimeStamp = lstConfig[0].LastTimeStamp;
                    lstConfig = _patientRepo.GetClinicConfigTimeStamp("Due", ClinicID, HospitalId, LastTimeStamp);
                    if (lstConfig.Count == 0)
                    {
                        lstConfig = _patientRepo.GetClinicConfigByID("Due", ClinicID, HospitalId);
                    }
                    long MaxCount = lstConfig[0].MaxCount + 1;
                    patientTestOrder.Due_VoucherID = lstConfig[0].Prefix + NameSpace + MaxCount;
                     List<DueHeader> IsDueIDExists = _orderRepo.IsDueVoucherIDExist(patientTestOrder.Due_VoucherID, HospitalId);
                    if (IsDueIDExists.Count > 0)
                    {
                        lstConfig = _patientRepo.GetClinicConfigByID("Due", ClinicID, HospitalId);
                        MaxCount = lstConfig[0].MaxCount + 1;
                        patientTestOrder.Due_VoucherID = lstConfig[0].Prefix + NameSpace + MaxCount;
                    }
                    DueHeader dueHeader = new DueHeader()
                    {
                        Due_VoucherID = patientTestOrder.Due_VoucherID,
                        Due_PatientId = patientTestOrder.Due_PatientId,
                        Due_OrderID = patientTestOrder.Due_OrderID,
                        Due_CollectedAmt = patientTestOrder.Due_CollectedAmt,
                        Due_DiscountAmt = patientTestOrder.Due_DiscountAmt,
                        Due_NetAmt = patientTestOrder.Due_NetAmt,
                        Due_PendingAmt = patientTestOrder.Due_PendingAmt,
                        Due_Bycash = patientTestOrder.Due_Bycash,
                        Due_ByCCard = patientTestOrder.Due_ByCCard,
                        Due_ByDCard = patientTestOrder.Due_ByDCard,
                        Due_ByBank = patientTestOrder.Due_ByBank,
                        Due_ByCheque = patientTestOrder.Due_ByCheque,
                        Due_CreditCardNo = patientTestOrder.Due_CreditCardNo,
                        Due_DebitCardNo = patientTestOrder.Due_DebitCardNo,
                        Due_BankTransactionID = patientTestOrder.Due_BankTransactionID,
                        Due_ChequeNo = patientTestOrder.Due_ChequeNo,
                        Due_CollectedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                        Due_CollectedDatetime = timezoneUtility.Gettimezone(Timezoneid),
                        Due_HospitalID = HospitalId,
                        Due_IsActive = true,
                        PatType = patientTestOrder.PatType,
                        Due_PatOrderID = patientTestOrder.Due_PatOrderID // Ensure it's not null
                    };


                    isHeaderSuccess = _orderRepo.CreateNewDueHeader(dueHeader);
                    if (isHeaderSuccess > 0)
                    {
                        _hospitalRepo.UpdateMaxOrderIDByHospital(DueVoucherId, HospitalId, "DueVoucherID");
                        DueDetail dueDetail = new DueDetail()
                        {
                            Due_HeaderID = isHeaderSuccess,
                            Due_VoucherID = dueHeader.Due_VoucherID,
                            Due_OrderID = (long)patientTestOrder.Due_OrderID,
                            Due_CollectAmt = patientTestOrder.Due_CollectedAmt,
                            Due_IsActive = true
                        };
                        _orderRepo.CreateNewDueDetail(dueDetail);
                        decimal CurrentPendingAmt = patientTestOrder.Due_CollectedAmt;
                        decimal due_discount = patientTestOrder.Due_DiscountAmt;

                        if (patientTestOrder.PatType == 0)
                        {
                            _orderRepo.UpdateOrderPendngAmtType(CurrentPendingAmt, due_discount,
                                (long)patientTestOrder.Due_OrderID,
                                patientTestOrder.Due_Bycash,
                                patientTestOrder.Due_ByCCard,
                                patientTestOrder.Due_ByDCard,
                                patientTestOrder.Due_ByBank,
                                patientTestOrder.Due_ByCheque);
                        }
                        else
                        {
                            decimal Collected= patientTestOrder.Due_CollectedAmt;
                            CurrentPendingAmt = patientTestOrder.Due_PendingAmt;
                            _finalBillRepo.UpdateFinalBillDueByBillNo(Convert.ToInt32(patientTestOrder.Due_OrderID),
                                CurrentPendingAmt, due_discount, Collected);
                        }
                        Status = 1;
                        StausText = "Success";
                    }
                }
            }
            catch (Exception ex)
            {
                Status = 0;
                StausText = "Error";
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(new { status = Status, statusText = StausText, DueID = isHeaderSuccess,DueOrderID = patientTestOrder.Due_OrderID  });
        }
    
        [HttpPost]
        public JsonResult CreateIPNewDue([FromBody] DueHeader patientTestOrder)
        {
            int Status = 0;
            string StausText = "";
            long isHeaderSuccess = 0;
            long DueVoucherId = 0;
            try
            {
                TimezoneUtility timezoneUtility = new TimezoneUtility();
                string Timezoneid = HttpContext.Session.GetString("TimezoneID") ?? "India Standard Time";
                string CurrentDateTime = timezoneUtility.Gettimezone(Timezoneid);

                int HospitalId = Convert.ToInt16(HttpContext.Session.GetString("Hospitalid"));
                List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
                long ClinicID = logins[0].ClinicID;

                List<ClinicConfig> lstConfig = _patientRepo.GetClinicConfigByID("Due", ClinicID, HospitalId);
                string NameSpace = _patientRepo.GetNameSpace("Due");
                _orderRepo.UpdateDue_VoucherID(HospitalId, ClinicID);
                if (lstConfig.Count > 0)
                {
                    byte[] LastTimeStamp = lstConfig[0].LastTimeStamp;
                    lstConfig = _patientRepo.GetClinicConfigTimeStamp("Due", ClinicID, HospitalId, LastTimeStamp);
                    if (lstConfig.Count == 0)
                    {
                        lstConfig = _patientRepo.GetClinicConfigByID("Due", ClinicID, HospitalId);
                    }
                    long MaxCount = lstConfig[0].MaxCount + 1;
                    patientTestOrder.Due_VoucherID = lstConfig[0].Prefix + NameSpace + MaxCount;
                    List<DueHeader> IsDueIDExists = _orderRepo.IsDueVoucherIDExist(patientTestOrder.Due_VoucherID, HospitalId);
                    if (IsDueIDExists.Count > 0)
                    {
                        lstConfig = _patientRepo.GetClinicConfigByID("Due", ClinicID, HospitalId);
                        MaxCount = lstConfig[0].MaxCount + 1;
                        patientTestOrder.Due_VoucherID = lstConfig[0].Prefix + NameSpace + MaxCount;
                    }

                        DueHeader dueHeader = new DueHeader()
                    {
                        Due_VoucherID = patientTestOrder.Due_VoucherID,
                        Due_PatientId = patientTestOrder.Due_PatientId,
                        Due_OrderID = patientTestOrder.Due_OrderID,
                        Due_CollectedAmt = patientTestOrder.Due_CollectedAmt,
                        Due_DiscountAmt = patientTestOrder.Due_DiscountAmt,
                        Due_NetAmt = patientTestOrder.Due_NetAmt,
                        Due_PendingAmt = patientTestOrder.Due_PendingAmt,
                        Due_Bycash = patientTestOrder.Due_Bycash,
                        Due_ByCCard = patientTestOrder.Due_ByCCard,
                        Due_ByDCard = patientTestOrder.Due_ByDCard,
                        Due_ByBank = patientTestOrder.Due_ByBank,
                        Due_ByCheque = patientTestOrder.Due_ByCheque,
                        Due_CreditCardNo = patientTestOrder.Due_CreditCardNo,
                        Due_DebitCardNo = patientTestOrder.Due_DebitCardNo,
                        Due_BankTransactionID = patientTestOrder.Due_BankTransactionID,
                        Due_ChequeNo = patientTestOrder.Due_ChequeNo,
                        Due_CollectedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                        Due_CollectedDatetime = timezoneUtility.Gettimezone(Timezoneid),
                        Due_HospitalID = HospitalId,
                        Due_IsActive = true,
                        PatType = patientTestOrder.PatType,
                        Due_PatOrderID = patientTestOrder.Due_PatOrderID // Ensure it's not null
                    };
                    isHeaderSuccess = _orderRepo.CreateNewDueHeader(dueHeader);
                    if (isHeaderSuccess > 0)
                    {
                        _hospitalRepo.UpdateMaxOrderIDByHospital(DueVoucherId, HospitalId, "DueVoucherID");
                        DueDetail dueDetail = new DueDetail()
                        {
                            Due_HeaderID = isHeaderSuccess,
                            Due_VoucherID = dueHeader.Due_VoucherID,
                            Due_OrderID = (long)patientTestOrder.Due_OrderID,
                            Due_CollectAmt = patientTestOrder.Due_CollectedAmt,
                            Due_IsActive = true
                        };
                        _orderRepo.CreateNewDueDetail(dueDetail);

                        decimal CurrentPendingAmt = patientTestOrder.Due_CollectedAmt;
                        decimal due_discount = patientTestOrder.Due_DiscountAmt;

                        if (patientTestOrder.PatType == 0)
                        {
                            _orderRepo.UpdateOrderPendngAmtType(CurrentPendingAmt, due_discount,
                                (long)patientTestOrder.Due_OrderID,
                                patientTestOrder.Due_Bycash,
                                patientTestOrder.Due_ByCCard,
                                patientTestOrder.Due_ByDCard,
                                patientTestOrder.Due_ByBank,
                                patientTestOrder.Due_ByCheque);
                        }
                        else
                        {
                            decimal Collected= patientTestOrder.Due_CollectedAmt;
                            CurrentPendingAmt = patientTestOrder.Due_PendingAmt;
                            _finalBillRepo.UpdateFinalBillDueByBillNo(Convert.ToInt32(patientTestOrder.Due_OrderID),
                                CurrentPendingAmt,due_discount,Collected);
                            var OrderID = patientTestOrder.OrderID;
                            var Due_OrderID = patientTestOrder.Due_OrderID.Value;
                          
                            /////GetIPDueReprint(patientTestOrder.OrderID, Convert.ToInt32(patientTestOrder.Due_OrderID));
                      
                        }
                        Status = 1;
                        StausText = "Success";
                    }
                }
            }
            catch (Exception ex)
            {
                Status = 0;
                StausText = "Error";
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(new { status = Status, statusText = StausText, DueID = isHeaderSuccess, DueOrderID = patientTestOrder.Due_OrderID,PatientId = patientTestOrder.Due_PatientId });
        }
        [HttpGet]
        public JsonResult GetDueReprint(long OrderID)
        {
            string PrintResult = "";
            StringBuilder sb = new StringBuilder();
            List<MyPatient> lstresult = new List<MyPatient>();
            List<HospitalMaster> lstHospital = new List<HospitalMaster>();
            //List<OrderReprint> list = new List<OrderReprint>();
            List<DueHeader> lstorder = new List<DueHeader>();
            try
            {
                //var ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstresult = _orderRepo.GetOrderPatientlist(OrderID, HospitalID);
                if (lstresult[0].PatientID!=null)
                {
                    lstHospital = _hospitalRepo.GetHospitalDetails(HospitalID,lstresult[0].PatientID);
                }
                else
                {
                    lstHospital = _hospitalRepo.GetHospitalDetails(HospitalID);
                }
                //list = _orderRepo.GetOrderslist(OrderID, HospitalID);
                lstorder = _orderRepo.GetOPDueOrderslist(OrderID, HospitalID);
                var imageString = "";
                //int Sno = 1;
                int Sno = 0;
                if (lstHospital[0].HospitalLogo != null)
                {
                    imageString = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(lstHospital[0].HospitalLogo));
                }
                sb.Append("<table style='width:95%;'");
                sb.Append("<tr>");
                sb.Append("<td style = 'width:65%'>");
                sb.Append("<table ");
                sb.Append("<tr>");
                if (lstHospital[0].ClinicName != null)
                {
                    sb.Append("<td style='text-align:left;font-size:20px;'>" + lstHospital[0].ClinicName + "</td>");
                }
                else
                {
                    sb.Append("<td style='text-align:left;font-size:20px;'></td>");
                }
                sb.Append("</tr>");
                sb.Append("<tr>");
                if (lstHospital[0].ClinicAddress != null)
                {
                    sb.Append("<td style='text-align:left;font-size:12px;'>" + lstHospital[0].ClinicAddress + "</td>");
                }
                else
                {
                    sb.Append("<td style='text-align:left;font-size:12px;'></td>");
                }
                sb.Append("</tr>");
                sb.Append("<tr>");
                if (lstHospital[0].ClinicAddress1 != null)
                {
                    sb.Append("<td style='text-align:left;font-size:12px;'>" + lstHospital[0].ClinicAddress1 + "," + lstHospital[0].ClinicAddress2 + "</td>"); // suren code added 
                }
                else
                {
                    sb.Append("<td style='text-align:left;font-size:12px;'></td>");
                }
                sb.Append("</tr>");
                sb.Append("<tr>");
                if (lstHospital[0].ClinicPin != null)
                {
                    sb.Append("<td style='text-align:left;font-size:12px;'>" + lstHospital[0].ClinicCity + "-" + lstHospital[0].ClinicPin + "</td>");
                }
                else
                {
                    sb.Append("<td style='text-align:left;font-size:12px;'></td>");
                }
                sb.Append("</tr>");
                sb.Append("</table>");
                sb.Append("</td>");
                sb.Append("<td style = 'width:20%;' >"); // suren code added for alignment
                sb.Append("<table ");
                sb.Append("<tr>");
                if (lstHospital[0].ClinicLandlineNo != null)
                {
                    sb.Append("<td style='text-align:left;font-size:12px;'>Tel:" + lstHospital[0].ClinicLandlineNo + "," + lstHospital[0].ClinicLandlineNo1  + "</td>"); // suren added alignment 
                }
                else
                {
                    sb.Append("<td style='text-align:left;font-size:12px;'></td>");
                }
                sb.Append("</tr>");

                sb.Append("<tr>");
                if (lstHospital[0].ClinicMobileNo != null)
                {
                    sb.Append("<td style='text-align:left;font-size:12px;'>Mobile:" + lstHospital[0].ClinicMobileNo + "</td>"); // suren added alignment 
                }
                else
                {
                    sb.Append("<td style='text-align:left;font-size:12px;'></td>");
                }
                sb.Append("</tr>");





                //if (lstHospital[0].HospitalEmail != "")
                //{
                sb.Append("<tr>");
                if (lstHospital[0].EmailAddress != null && lstHospital[0].ClinicAddress1 != null)
                {
                    sb.Append("<td style='text-align:left;font-size:12px;'>" + lstHospital[0].EmailAddress + "</td>");
                }
                else
                {
                    sb.Append("<td style='text-align:left;font-size:12px;'></td>");
                }
                sb.Append("</tr>");
                // }

                if (lstHospital[0].HospitalWebsite1 != "")
                {
                    sb.Append("<tr>");
                    sb.Append("<td style='text-align:left;font-size:12px;'>" + lstHospital[0].HospitalWebsite1 + "</td>");
                    sb.Append("</tr>");
                }

                sb.Append("</table>");
                sb.Append("</td>");
                //sb.Append("<td style = 'width:10%'>");
                //sb.Append("<table ");
                //sb.Append("<tr>");
                //sb.Append("<td  style='border-left-color: white;border-right-color: white;border-top-color: white;'><img src='" + imageString + "' width='90%' style='margin-left: 25px;'></td>");
                //sb.Append("</tr>");
                //sb.Append("</table>");
                //sb.Append("</td>");
                sb.Append("</tr>");
                sb.Append("  <tr>");
                sb.Append(" <td colspan='3' style='font-weight: bold;border-top: solid 1px black;'></td>");
                sb.Append("  </tr>");
                sb.Append("</table>");

                #region table1

                sb.Append("   <table style='float:left;font-size:10px;width:50%;' class='OrederReprint'>");
                sb.Append(" <tr><td>UHID No</td>");
                sb.Append("    <td>:</td>");
                sb.Append(" <td style='font-size:10px;'>" + lstresult[0].PatientID + "</td> </tr>");
                sb.Append(" <tr><td>Patient Name</td> ");
                sb.Append("    <td>:</td>");
                sb.Append(" <td style='font-size:10px;'>" + lstresult[0].FirstName + "</td> </tr>");
                sb.Append("      <td>Age  </td>");
                sb.Append("      <td>:</td>");
                sb.Append("     <td style='font-size:10px;'>" + lstresult[0].Age + "</td>");
                sb.Append(" </tr>  <tr>");
                sb.Append("      <td>Gender  </td>");
                sb.Append("      <td>:</td>");
                sb.Append("     <td style='font-size:10px;'>" + lstresult[0].Gender + " </td>");
                sb.Append("  </tr>");
                sb.Append("  <tr>");
                sb.Append("      <td>Cell No  </td>");
                sb.Append("      <td>:</td>");
                sb.Append("     <td style='font-size:10px;'>" + lstresult[0].MobileNumber + " </td>");
                sb.Append("  </tr>");
                if (lstresult[0].OPDoctorName != "" && lstresult[0].OPDoctorName != null)
                {
                    sb.Append("   <tr>");
                    sb.Append("    <td>Consultant Name</td>");
                    sb.Append("    <td>:</td>");
                    sb.Append("   <td style='font-size:10px;'>" + lstresult[0].OPDoctorName + "</td>");
                    sb.Append("  </tr>");
                }
                sb.Append(" </table>");
                #endregion

                #region table2

                string font1 = "\"Bar-Code 39\"";
                sb.Append("   <table style='float: right;font-size:10px;width:50%;' class='OrederReprint'>");
                sb.Append("       <tr>");
                sb.Append("         <td>Bill No</td>");
                sb.Append("        <td>:</td>");
                //sb.Append("        <td style='font-size:10px;'>" + lstresult[0].BillNo + " </td>");
                sb.Append("        <td style='font-size:10px;'>" + lstresult[0].PatOrderID + " </td>");
                sb.Append("    </tr>");
                sb.Append("     <tr>");
                sb.Append("        <td>Bill Date </td>");
                sb.Append("       <td>:</td>");
                sb.Append("     <td style='font-size:10px;'>" + lstresult[0].BillDate + "</td>");
                sb.Append("   </tr>");
                sb.Append("     <tr>");
                sb.Append("        <td>Patient Type</td>");
                sb.Append("       <td>:</td>");
                sb.Append("     <td style='font-size:10px;'>" + "OP" + "</td>");
                sb.Append("   </tr>");


                if (lstresult[0].CorporateName != "")
                {
                    sb.Append("   <tr>");
                    sb.Append("    <td>Referral</td>");
                    sb.Append("    <td>:</td>");
                    if (lstresult[0].CorporateMobileNo != 0)
                        sb.Append("   <td style='font-size:10px;'>" + lstresult[0].CorporateName + " (" + lstresult[0].CorporateMobileNo + ")</td>");
                    else
                        sb.Append("   <td style='font-size:10px;'>" + lstresult[0].CorporateName + "</td>");
                    sb.Append("  </tr>");
                }
                else
                {
                    sb.Append("   <tr>");
                    sb.Append("      <td>  </td>");
                    sb.Append("      <td></td>");
                    sb.Append("     <td style='font-size:10px;'></td>");
                    sb.Append("  </tr>");
                }

                sb.Append("</table>");
                #endregion

                sb.Append("<table style='width:95%' class='OrederReprint'>");
                sb.Append("<tr>");
                //sb.Append("<td colspan='12' style='border-top:1px solid black'></td>");
                sb.Append("<td colspan='12' style='border-top:1px solid black'></td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='font-size:10px;'>SNo</td>");
                sb.Append("<td colspan='2' style='font-size:10px;width:40px;' >Voucher Date & Time</td>");
                sb.Append("<td  colspan='1'style='font-size:10px;width:40px;' >Voucher No</td>");
                //sb.Append("<td style='font-size:10px;width:40px;' >Bill Type</td>");
                //sb.Append("<td style='font-size:10px;width:40px;text-align: right;' >Bill Amount</td>");
                sb.Append("<td style='font-size:10px;width:60px;text-align: right;' >Bill Amount</td>");
                sb.Append("<td style='font-size:10px;width:60px;text-align: right;' >Discount</td>");
                sb.Append("<td style='font-size:10px;text-align: right;' >Paid Amount</td>");
                sb.Append("<td style='font-size:10px;text-align: right;' >Mode of Payment</td>");
                sb.Append("<td style='font-size:10px;text-align: right;' >Due Pending Amount</td>");
                sb.Append("<td style='font-size:10px;text-align: right;' >Collected by</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append(" <td colspan='12' style='border-top:1px solid black'></td>");
                //sb.Append(" <td colspan='12' style='border-top:1px solid black'></td>");
                sb.Append("</tr>");
                sb.Append("<tbody>");
                //sb.Append("<tr style='height:1px'>");
                //sb.Append(" <td style='width:10px;font-size:10px;' > 1 </td>   ");
                //sb.Append(" <td colspan='2' style='font-size:10px;'>" + list[0].VisitDt + "</td>   ");
                //sb.Append(" <td colspan='1'style='width:10px;font-size:10px;text-align: right;'> </td>   ");
                //sb.Append(" <td style='width:10px;font-size:10px;text-align: right;'>OP</td>   ");
                //sb.Append(" <td style='width:10px;font-size:10px;text-align: right;'>" + list[0].Ord_Grandtotal + "</td>   ");
                //sb.Append(" <td style='font-size:10px;text-align: right;'>" + list[0].RECIEVEDAMT + "</td>   ");
                //sb.Append(" <td style='font-size:10px;text-align: right;' >" + (list[0].Ord_Grandtotal - list[0].RECIEVEDAMT )+ "</td>   ");
                //sb.Append(" <td style='font-size:10px;text-align: right;' >" + Encrypt_Decrypt.Decrypt(list[0].UserName) + "</td>   ");
                //sb.Append("</tr'>   ");
                for(int i = 0; i < lstresult.Count; i++ )
                {
                    Sno = Sno + 1;
                    sb.Append("<tr style='height:1px'>   ");
                    sb.Append(" <td style='width:10px;font-size:10px;' >" + Sno + "</td>   ");
                    sb.Append(" <td colspan='2' style='font-size:10px;padding-left:42px;'>" + "-" + "</td>   ");
                    sb.Append(" <td colspan='1'style='width:10px;font-size:10px;padding-left:42px;'>" + "-" + "</td>   ");
                    ////// sb.Append(" <td style='width:10px;font-size:10px;text-align: right;'>OP</td>   ");
                  
                    sb.Append(" <td style='width:10px;font-size:10px;text-align: right;'>" + lstorder[0].Ord_Grandtotal /*==null ? "-": lstorder[0].Ord_Grandtotal.ToString()*/ + "</td>   ");
                    if (lstresult[0].Ord_Granddiscount > 0)
                        sb.Append(" <td style='width:10px;font-size:10px;text-align: right;'>" + lstresult[i].granddiscount /*== null ? "-": lstresult[i].Ord_Granddiscount.ToString()*/ + "</td>");
                    else
                        sb.Append(" <td style='width:10px;font-size:10px;padding-left:42px;'>" + "-" /*==null ? "-": lstorder[0].Ord_Grandtotal.ToString()*/ + "</td>   ");
                    sb.Append(" <td style='font-size:10px;text-align: right;'>" + lstresult[i].Payment_Amounts /*== null ? "-": lstresult[i].Payment_Amounts.ToString()*/ + "</td>   ");
                    sb.Append(" <td style='font-size:10px;text-align: right;'>" + lstresult[i].Payment_Mode /*== null ? "-": lstresult[i].Payment_Mode.ToString()*/ + "</td>   ");
                    sb.Append(" <td style='font-size:10px;text-align: right;' >" + lstresult[i].PENDINGTOPAY /*== null ? "-": lstresult[i].PENDINGTOPAY.ToString()*/ + "</td>   ");
                    sb.Append(" <td style='font-size:10px;text-align: right;' >" + Encrypt_Decrypt.Decrypt(lstresult[i].UserName) + "</td>   ");
                    sb.Append("</tr>   ");
                }
                for (int i = 0; i < lstorder.Count; i++)
                {
                    Sno = Sno + 1;
                    sb.Append("<tr style='height:1px'>   ");
                    sb.Append(" <td style='width:10px;font-size:10px;' >" + Sno + "</td>   ");
                    sb.Append(" <td colspan='2' style='font-size:10px;'>" + lstorder[i].Due_CollectedDatetime + "</td>   ");
                    sb.Append(" <td colspan='1'style='width:10px;font-size:10px;text-align: right;'>" + lstorder[i].Due_VoucherID + "</td>   ");
                    ////// sb.Append(" <td style='width:10px;font-size:10px;text-align: right;'>OP</td>   ");
                        sb.Append(" <td style='width:10px;font-size:10px;text-align: right;'>" + lstorder[0].Ord_Grandtotal /*==null ? "-": lstorder[0].Ord_Grandtotal.ToString()*/ + "</td>   ");
                    if (lstorder[i].Due_DiscountAmt >0)
                    sb.Append(" <td style='width:10px;font-size:10px;text-align: right;'>" + lstorder[i].Due_DiscountAmt + "</td>   ");
                    else
                        sb.Append(" <td style='width:10px;font-size:10px;padding-left:42px;'>" + "-" /*==null ? "-": lstorder[0].Ord_Grandtotal.ToString()*/ + "</td>   ");
                    sb.Append(" <td style='font-size:10px;text-align: right;'>" + lstorder[i].Payment_Amounts + "</td>   ");
                    sb.Append(" <td style='font-size:10px;text-align: right;'>" + lstorder[i].Payment_Mode + "</td>   ");
                    sb.Append(" <td style='font-size:10px;text-align: right;' >" + lstorder[i].Due_PendingAmt + "</td>   ");
                    sb.Append(" <td style='font-size:10px;text-align: right;' >" + Encrypt_Decrypt.Decrypt(lstorder[i].UserName) + "</td>   ");
                    sb.Append("</tr>   ");
                }
                 
                sb.Append("<tr>   ");
                sb.Append(" <td colspan='12' style='border-top:1px solid black'></td>   ");
                //sb.Append(" <td colspan='12' style='border-top:1px solid black'></td>   ");
                sb.Append("</tr>   ");
                sb.Append(" </tbody>   ");
                sb.Append("</table>   ");

                PrintResult = sb.ToString();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(PrintResult);
        }


        [HttpGet]
        public JsonResult GetIPDueReprint(string PatientId, long DueOrderID)
        {
            string PrintResult="";
            StringBuilder sb = new StringBuilder();
            List<MyPatient> lstresult = new List<MyPatient>();
            List<HospitalMaster> lstHospital = new List<HospitalMaster>();
            List<DueHeader> lstorder = new List<DueHeader>();
            List<IPFinalBillDeatils> lstFinalBillDeatils = new List<IPFinalBillDeatils>();
            List<IPFinalBillHeader> lstFinalHdr = new List<IPFinalBillHeader>();

            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstresult = _orderRepo.GetIPPatientlist(PatientId, HospitalID);
                //lstorder = _orderRepo.GetDueOrderslist(DueOrderID, HospitalID);
                lstorder = _orderRepo.GetIPDueOrderPrintlist(DueOrderID, HospitalID);
                lstFinalBillDeatils = _finalBillRepo.GetFinalBillDetailsByBillNo(DueOrderID, HospitalID);
                long AdmitID = lstFinalBillDeatils[0].HIS_IP_FINALADMISSIONID;
                lstFinalHdr = _finalBillRepo.GetFinalBillHeaderByAdmintID(Convert.ToInt32(AdmitID), HospitalID);

                if (lstresult.Count > 0 && lstresult[0].PatientID != null)
                {
                    lstHospital = _hospitalRepo.GetHospitalDetails(HospitalID, lstresult[0].PatientID);
                }
                else
                {
                    lstHospital = _hospitalRepo.GetHospitalDetails(HospitalID);
                }
                if (lstHospital.Count > 0 && lstHospital[0].HospitalLogo != null)
                {
                   var imageString = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(lstHospital[0].HospitalLogo));
                }
                int Sno = 0;
                sb.Append("<table style='width:95%;'>");
                sb.Append("<tr>");
                sb.Append("<td style='width:65%'>");
                sb.Append("<table>");
                sb.Append("<tr><td style='text-align:left;font-size:20px;'>" + (lstHospital.Count > 0 ? lstHospital[0].ClinicName : "") + "</td></tr>");
                sb.Append("<tr><td style='text-align:left;font-size:12px;'>" + (lstHospital.Count > 0 ? lstHospital[0].ClinicAddress : "") + "</td></tr>");
                sb.Append("<tr><td style='text-align:left;font-size:12px;'>" + (lstHospital.Count > 0 ? lstHospital[0].ClinicAddress1 + ", " + lstHospital[0].ClinicAddress2 : "") + "</td></tr>");
                sb.Append("<tr><td style='text-align:left;font-size:12px;'>" + (lstHospital.Count > 0 ? lstHospital[0].ClinicCity + "-" + lstHospital[0].ClinicPin : "") + "</td></tr>");
                sb.Append("</table>");
                sb.Append("</td>");
                sb.Append("<td style='width:20%;'>");
                sb.Append("<table>");
                sb.Append("<tr><td style='text-align:left;font-size:12px;'>Tel:" + (lstHospital.Count > 0 ? lstHospital[0].ClinicLandlineNo + ", " + lstHospital[0].ClinicLandlineNo1 : "") + "</td></tr>");
                sb.Append("<tr><td style='text-align:left;font-size:12px;'>Mobile:" + (lstHospital.Count > 0 ? lstHospital[0].ClinicMobileNo : "") + "</td></tr>");
                sb.Append("<tr><td style='text-align:left;font-size:12px;'>" + (lstHospital.Count > 0 ? lstHospital[0].EmailAddress : "") + "</td></tr>");
                if (!string.IsNullOrEmpty(lstHospital[0].HospitalWebsite1))
                {
                    sb.Append("<tr><td style='text-align:left;font-size:12px;'>" + lstHospital[0].HospitalWebsite1 + "</td></tr>");
                }
                sb.Append("</table>");
                sb.Append("</td>");
                sb.Append("</tr>");
                sb.Append("<tr><td colspan='3' style='font-weight: bold;border-top: solid 1px black;'></td></tr>");
                sb.Append("</table>");
                #region Patient Details
                sb.Append("<table style='float:left;font-size:10px;width:50%;' class='OrderReprint'>");
                sb.Append("<tr><td>UHID No</td><td>:</td><td style='font-size:10px;'>" + lstresult[0].PatientID + "</td></tr>");
                sb.Append("<tr><td>Patient Name</td><td>:</td><td style='font-size:10px;'>" + lstresult[0].FirstName + "</td></tr>");
                sb.Append("<tr><td>Age</td><td>:</td><td style='font-size:10px;'>" + lstresult[0].Age + "</td></tr>");
                sb.Append("<tr><td>Gender</td><td>:</td><td style='font-size:10px;'>" + lstresult[0].Gender + "</td></tr>");
                sb.Append("<tr><td>Cell No</td><td>:</td><td style='font-size:10px;'>" + lstresult[0].MobileNumber + "</td></tr>");
                if (!string.IsNullOrEmpty(lstresult[0].DoctorName))
                {
                    sb.Append("<tr><td>Admitting Doctor</td><td>:</td><td style='font-size:10px;'>" + lstresult[0].DoctorName + "</td></tr>");
                }
                sb.Append("</table>");
                #endregion

                string font1 = "\"Bar-Code 39\"";
                sb.Append("<table style='float: right;font-size:10px;width:50%;' class='OrederReprint'>");
                sb.Append("<tr><td>Bill No</td><td>:</td><td style='font-size:10px;'>" + lstresult[0].PatOrderID + " </td></tr>");
                sb.Append("<tr><td>Bill Date</td><td>:</td><td style='font-size:10px;'>" + lstresult[0].BillDate + "</td></tr>");
                sb.Append("<tr><td>Patient Type</td><td>:</td><td style='font-size:10px;'>IP</td></tr>");
                if (lstresult[0].CorporateName != "")
                {
                    sb.Append("<tr><td>Referral</td><td>:</td>");
                    if (lstresult[0].CorporateMobileNo != 0)
                        sb.Append("<td style='font-size:10px;'>" + lstresult[0].CorporateName + " (" + lstresult[0].CorporateMobileNo + ")</td>");
                    else
                        sb.Append("<td style='font-size:10px;'>" + lstresult[0].CorporateName + "</td>");
                    sb.Append("</tr>");
                }
                sb.Append("</table>");

                sb.Append("<table style='width:95%' class='OrederReprint'>");
                sb.Append("<tr><td colspan='14' style='border-top:1px solid black'></td></tr>");
                sb.Append("<tr>");
                sb.Append("<td style='font-size:10px;'>SNo</td>");
                sb.Append("<td colspan='2' style='font-size:10px;width:40px;'>Voucher Date & Time</td>");
                sb.Append("<td colspan='1' style='font-size:10px;width:40px;'>Voucher No</td>");
                sb.Append("<td style='font-size:10px;width:60px;text-align: right;'>Bill Amount</td>");
                sb.Append("<td style='font-size:10px;width:60px;text-align: right;'>Discount</td>");
                sb.Append("<td style='font-size:10px;text-align: right;'>Bill after discount</td>");
                sb.Append("<td style='font-size:10px;text-align: right;'>Pending Amount</td>");
                sb.Append("<td style='font-size:10px;width:60px;text-align: right;'>Advance</td>");
                sb.Append("<td style='font-size:10px;text-align: right;'>Paid Amount</td>");
                sb.Append("<td style='font-size:10px;text-align: right;'>Mode of Payment</td>");
                sb.Append("<td style='font-size:10px;text-align: right;'>Due Pending Amount</td>");
                sb.Append("<td style='font-size:10px;text-align: right;'>Collected by</td>");
                sb.Append("</tr>");
                sb.Append("<tr><td colspan='14' style='border-top:1px solid black'></td></tr>");
                sb.Append("<tbody>");

                for (int i = 0; i < lstFinalHdr.Count; i++)
                {
                    Sno = Sno + 1;
                    sb.Append("<tr style='height:1px'>   ");
                    sb.Append(" <td style='width:10px;font-size:10px;' >" + Sno + "</td>   ");
                    sb.Append(" <td colspan='2' style='font-size:10px;padding-left:42px;'>" + "-" + "</td>   ");
                    sb.Append(" <td colspan='1'style='width:10px;font-size:10px;padding-left:42px;'>" + "-" + "</td>   ");
                    ////// sb.Append(" <td style='width:10px;font-size:10px;text-align: right;'>OP</td>   ");
                    sb.Append(" <td style='width:10px;font-size:10px;text-align: right;'>" + lstFinalHdr[0].HIS_IP_Final_Amount /*==null ? "-": lstorder[0].Ord_Grandtotal.ToString()*/ + "</td>   ");
                    if (lstFinalHdr[0].HIS_Granddiscount > 0)
                    sb.Append(" <td style='width:10px;font-size:10px;text-align: right;'>" + lstFinalHdr[0].HIS_Granddiscount /*== null ? "-": lstresult[i].Ord_Granddiscount.ToString()*/ + "</td>");
                    else
                    sb.Append(" <td style='width:10px;font-size:10px;padding-left:42px;'>" + "-" /*==null ? "-": lstorder[0].Ord_Grandtotal.ToString()*/ + "</td>   ");
                    sb.Append(" <td style='font-size:10px;text-align: right;'>" + lstFinalHdr[0].HIS_IP_Final_NetAmt /*== null ? "-": lstresult[i].Payment_Amounts.ToString()*/ + "</td>   ");
                    sb.Append(" <td style='font-size:10px;text-align: right;'>" + lstFinalHdr[0].HIS_IP_Final_NetAmt /*== null ? "-": lstresult[i].Payment_Amounts.ToString()*/ + "</td>   ");
                    sb.Append(" <td style='font-size:10px;text-align: right;'>" + lstFinalHdr[0].HIS_ADVANCEADJUSTED /*== null ? "-": lstresult[i].Payment_Amounts.ToString()*/ + "</td>   ");
                    sb.Append(" <td style='font-size:10px;text-align: right;'>" + lstFinalHdr[0].Payment_Amounts /*== null ? "-": lstresult[i].Payment_Amounts.ToString()*/ + "</td>   ");
                    sb.Append(" <td style='font-size:10px;text-align: right;'>" + lstFinalHdr[0].Payment_Mode /*== null ? "-": lstresult[i].Payment_Mode.ToString()*/ + "</td>   ");
                    sb.Append(" <td style='font-size:10px;text-align: right;' >" + lstFinalHdr[0].HIS_PENDINGTOPAY /*== null ? "-": lstresult[i].PENDINGTOPAY.ToString()*/ + "</td>   ");
                    sb.Append(" <td style='font-size:10px;text-align: right;' >" + Encrypt_Decrypt.Decrypt(lstFinalHdr[0].UserName) + "</td>   ");
                    sb.Append("</tr>   ");
                }

                for (int i = 0; i < lstorder.Count; i++)
                {
                    Sno = Sno + 1;
                    sb.Append("<tr style='height:1px'>");
                    sb.Append("<td style='width:10px;font-size:10px;'>" + Sno + "</td>");
                    sb.Append("<td colspan='2' style='font-size:10px;'>" + lstorder[i].Due_CollectedDatetime + "</td>");
                    sb.Append("<td colspan='1'style='width:10px;font-size:10px;text-align: right;'>" + lstorder[i].Due_VoucherID + "</td>");
                    sb.Append("<td style='width:10px;font-size:10px;text-align: right;'>" + lstFinalHdr[0].HIS_IP_Final_Amount + "</td>");
                    if (lstorder[i].Due_DiscountAmt > 0)
                        sb.Append(" <td style='width:10px;font-size:10px;text-align: right;'>" + lstorder[i].Due_DiscountAmt /*== null ? "-": lstresult[i].Ord_Granddiscount.ToString()*/ + "</td>");
                    else
                        sb.Append(" <td style='width:10px;font-size:10px;padding-left:42px;'>" + "-" /*==null ? "-": lstorder[0].Ord_Grandtotal.ToString()*/ + "</td>   ");
                    sb.Append("<td style='font-size:10px;text-align: right;'>" + lstorder[i].Billafterdiscount + "</td>");
                    sb.Append("<td style='font-size:10px;text-align: right;'>" + lstorder[i].pendingamt + "</td>");
                    sb.Append("<td style='width:10px;font-size:10px;padding-left:42px;'>" + "-" + "</td>");
                    sb.Append("<td style='font-size:10px;text-align: right;'>" + lstorder[i].Payment_Amounts + "</td>");
                    sb.Append("<td style='font-size:10px;text-align: right;'>" + lstorder[i].Payment_Mode + "</td>");
                    sb.Append("<td style='font-size:10px;text-align: right;'>" + lstorder[i].Due_PendingAmt + "</td>");
                    sb.Append("<td style='font-size:10px;text-align: right;'>" + Encrypt_Decrypt.Decrypt(lstorder[i].UserName) + "</td>");
                    sb.Append("</tr>");
                }

                sb.Append("<tr><td colspan='14' style='border-top:1px solid black'></td></tr>");
                sb.Append("</tbody>");
                sb.Append("</table>");

                

                sb.Append("<table style='width:95%' class='OrederReprint'>");
                sb.Append("<td colspan='1' style='font-size:20px;width:120px;font-weight:bold;'>Bill Summary</td>");
                sb.Append("<table border='1' style='font-family:sans-serif;font-size:12px;font-weight:500;border-collapse:collapse;float:left;'>");
                sb.Append("<thead style='font-weight:bold;'>");
                sb.Append("<tr>");
                sb.Append("<td>S.No</td>");
                sb.Append("<td>Bill Amount</td>");
                sb.Append("<td>Total Discount</td>");
                sb.Append("<td>Final bill amount</td>");
                sb.Append("<td>Advance</td>");
                sb.Append("<td>Paid Amount</td>");
                sb.Append("<td>Due Pending Amount</td>");
                sb.Append("</tr>");
                sb.Append("</thead>");

                sb.Append("<tbody>");

                sb.Append("<tr style='height:1px'>");
                sb.Append("<td style='font-size:10px;'>" + 1 + "</td>");
                sb.Append("<td style='font-size:10px;width: 90px;'>" + lstorder[0].Billamount + "</td>");
                sb.Append("<td style='font-size:10px;width: 90px;'>" + lstorder[0].Totaldiscount + "</td>");                
                sb.Append("<td style='font-size:10px;width: 100px;'>" + lstorder[0].Finalbillamt + "</td>");
                sb.Append("<td style='font-size:10px;width: 80px;'>" + lstorder[0].TotalAdvanceAmt + "</td>");
                sb.Append("<td style='font-size:10px;width: 80px;'>" + lstorder[0].Paidamt + "</td>");
                sb.Append("<td style='font-size:10px;'>" + lstorder[0].Totalpendingamt + "</td>");
                sb.Append("</tr>");
                sb.Append("</tbody>");
                sb.Append("</table>");
                PrintResult = sb.ToString();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(PrintResult);
        }

        [HttpGet]
        public JsonResult GetIPDueOrderReprint(string PatientId, long DueOrderID)
        {
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<TestOrderBinding> lstResult = new List<TestOrderBinding>();
            List<DoctorMaster> lstDoctor = new List<DoctorMaster>();
            StringBuilder sb = new StringBuilder();
            string printHtml = string.Empty;

            try
            {
                
                GetIPDueReprint(PatientId, DueOrderID);

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new { Test = lstResult, Doctor = lstDoctor });
        }
        [HttpGet]
        public JsonResult GetDuePatients(string Fromdate, string Todate,string Search,string PatType,string RowCount,int pageIndex,long ClinicID)
        {
            List<DuePatient> orderPatient = new List<DuePatient>();
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            DateTime ExDate = DateTime.Now;
            DateTime StartDate = GetDataformat(Fromdate, ExDate);
            DateTime EndDate = GetDataformat(Todate, ExDate);
            Fromdate = StartDate.ToString("yyyy-MM-dd 00:00:00");
            Todate = EndDate.ToString("yyyy-MM-dd 23:59:59");
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                int UserID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));// add userseqid ticket no 225
                List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");// add userseqid ticket no 225
                ClinicID = logins[0].ClinicID;// add userseqid ticket no 225

                orderPatient = _orderRepo.GetDuePatients(Fromdate,Todate,HospitalID, ClinicID, PatType, RowCount, pageIndex, out int i, Search);
                if (orderPatient.Count > 0)
                {
                    orderPatient[0].CurrentIndex = pageIndex;
                    double pageCount = (double)((decimal)i / Convert.ToDecimal(RowCount));
                    orderPatient[0].TotalPageCount = (int)Math.Ceiling(pageCount);
                    orderPatient[0].TotalRecordCount = i;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(orderPatient);
        }
        [HttpGet]
        public JsonResult GetDuePatientsSearch(string Fromdate, string Todate, string SearchTerm, long ClinicID)
        {
            List<DuePatient> orderPatient = new List<DuePatient>();
            DateTime ExDate = DateTime.Now;
            DateTime StartDate = GetDataformat(Fromdate, ExDate);
            DateTime EndDate = GetDataformat(Todate, ExDate);
            Fromdate = StartDate.ToString("yyyy-MM-dd 00:00:00");
            Todate = EndDate.ToString("yyyy-MM-dd 23:59:59");
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                int UserID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));// add userseqid ticket no 225
                List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");// add userseqid ticket no 225
                ClinicID = logins[0].ClinicID;// add userseqid ticket no 225

                orderPatient = _orderRepo.GetDuePatientsSearch(Fromdate, Todate, HospitalID, SearchTerm, ClinicID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(orderPatient);
        }
        #endregion

        #region Raffi for Refund
        [HttpGet]
        public JsonResult GetTodaRefundPatients(string RowCount, int pageIndex,long ClinicID)
        {
            List<RefundPatient> orderPatient = new List<RefundPatient>();
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            try
            {
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                string StartDatetime = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + "00:00:00";
                string EndDatetime = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + "23:59:59";
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                int UserID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));// add userseqid ticket no 225
                List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");// add userseqid ticket no 225
                ClinicID = logins[0].ClinicID;// add userseqid ticket no 225
                orderPatient = _orderRepo.GetTodayRefundPatients(StartDatetime, EndDatetime, HospitalID, ClinicID, RowCount, pageIndex, out int i);
                if (orderPatient.Count > 0)
                {
                    orderPatient[0].CurrentIndex = pageIndex;
                    double pageCount = (double)((decimal)i / Convert.ToDecimal(RowCount));
                    orderPatient[0].TotalPageCount = (int)Math.Ceiling(pageCount);
                    orderPatient[0].TotalRecordCount = i;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(orderPatient);
        }
        [HttpPost]
        public JsonResult CreateNewRefund([FromBody] Refund patientTestOrder)
        {
            int Status = 0;
            string StausText = "";
            long isHeaderSuccess = 0;
            long RefundVoucherId = 0;
            try
            {
                TimezoneUtility timezoneUtility = new TimezoneUtility();
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                string CurrentDateTime = timezoneUtility.Gettimezone(Timezoneid);
                int HospitalId = Convert.ToInt16(HttpContext.Session.GetString("Hospitalid"));

                HospitalMaster MaxIDHospital = _hospitalRepo.GetMaxIDByHospital(HospitalId);
                if (MaxIDHospital.RefundVoucherPrefix == "" || MaxIDHospital.RefundVoucherPrefix == null)
                    MaxIDHospital.RefundVoucherPrefix = "RE";

                RefundVoucherId = MaxIDHospital.MaxRefundVoucherID + 1;
                patientTestOrder.RefundVoucherID = MaxIDHospital.RefundVoucherPrefix + RefundVoucherId.ToString();

                List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
                long ClinicID = logins[0].ClinicID;
                List<ClinicConfig> lstConfig = _patientRepo.GetClinicConfigByID("Refund", ClinicID, HospitalId);
                string NameSpace = _patientRepo.GetNameSpace("Refund");
                if (lstConfig.Count > 0)
                {
                    byte[] LastTimeStamp = lstConfig[0].LastTimeStamp;
                    lstConfig = _patientRepo.GetClinicConfigTimeStamp("Refund", ClinicID, HospitalId, LastTimeStamp);

                    if (lstConfig.Count > 0)
                    {
                        long MaxCount = lstConfig[0].MaxCount + 1;
                        patientTestOrder.RefundVoucherID = lstConfig[0].Prefix + NameSpace + MaxCount;
                    }
                    else
                    {
                        lstConfig = _patientRepo.GetClinicConfigByID("Refund", ClinicID, HospitalId);
                        long MaxCount = lstConfig[0].MaxCount + 1;
                        patientTestOrder.RefundVoucherID = lstConfig[0].Prefix + NameSpace + MaxCount;
                    }
                    Refund refund = new Refund()
                    {
                        PatientId = patientTestOrder.PatientId,
                        OrderID = patientTestOrder.OrderID,
                        Refund_CollectedAmt = patientTestOrder.Refund_CollectedAmt,
                        Refund_DiscountAmt = patientTestOrder.Refund_DiscountAmt,
                        Refund_NetAmt = patientTestOrder.Refund_NetAmt,
                        RefundAmt = patientTestOrder.RefundAmt,
                        Refund_PendingAmt = patientTestOrder.Refund_PendingAmt,
                        CASH_Payed = patientTestOrder.CASH_Payed,
                        CCARD_Payed = patientTestOrder.CCARD_Payed,
                        DCARD_Payed = patientTestOrder.DCARD_Payed,
                        Bank_Payed = patientTestOrder.Bank_Payed,
                        Cheque_Payed = patientTestOrder.Cheque_Payed,
                        CreditCardNo = patientTestOrder.CreditCardNo,
                        DebitCardNo = patientTestOrder.DebitCardNo,
                        BankTransanctionID = patientTestOrder.BankTransanctionID,
                        ChequeNo = patientTestOrder.ChequeNo,
                        CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                        CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid),
                        HospitalID = HospitalId,
                        IsActive = true,
                        PatOrderID = patientTestOrder.PatOrderID,
                        PatType = patientTestOrder.PatType,
                        RefundVoucherID = patientTestOrder.RefundVoucherID
                    };
                    string RefundDate = _finalBillRepo.GetFinalBillDateByFinalNo((int)patientTestOrder.OrderID);
                    //if (RefundDate != "")
                    //    refund.CreatedDatetime = RefundDate;
                    List<Refund> IsRefundIDExists = _orderRepo.IsRefundVoucherIDExist(refund.RefundVoucherID, HospitalId);
                    if (IsRefundIDExists.Count > 0)
                    {
                        lstConfig = _patientRepo.GetClinicConfigByID("Refund", ClinicID, HospitalId);
                        long MaxCount = lstConfig[0].MaxCount + 1;
                        patientTestOrder.RefundVoucherID = lstConfig[0].Prefix + NameSpace + MaxCount;
                    }
                    isHeaderSuccess = _orderRepo.CreateNewRefund(refund);
                    if (isHeaderSuccess > 0)
                    {
                        _hospitalRepo.UpdateMaxOrderIDByHospital(RefundVoucherId, HospitalId, "RefundVoucherID");
                        decimal CurrentPendingAmt = patientTestOrder.Refund_PendingAmt;
                        if (patientTestOrder.PatType == 0)
                            _orderRepo.UpdateRefundAmountInOrdHeader(patientTestOrder.OrderID, patientTestOrder.Refund_CollectedAmt);
                        else
                            _finalBillRepo.UpdateFinalBillRefundByBillNo(Convert.ToInt32(patientTestOrder.OrderID), CurrentPendingAmt);
                    }
                }
            }
            catch (Exception ex)
            {
                Status = 0;
                StausText = "Error";
                _errorlog.WriteErrorLog(ex.InnerException.ToString());
            }
            return Json(new { status = Status, statusText = StausText, RefundID = isHeaderSuccess });
        }
        //  ------- OP EC Refund
        /*[HttpGet]
        public JsonResult GetRefundList(long OrderID)
        {
            List<Refund> lstorder = new List<Refund>(); 
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstorder = _orderRepo.GetRefundlist(OrderID, HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstorder);
        }*/

        [HttpGet]
        public JsonResult GetRefundReprint(long OrderID)
        {
            string PrintResult = "";
            StringBuilder sb = new StringBuilder();
            List<MyPatient> lstresult = new List<MyPatient>();
            List<HospitalMaster> lstHospital = new List<HospitalMaster>();
            //List<OrderReprint> list = new List<OrderReprint>();
            List<Refund> lstorder = new List<Refund>();
            List<Refund> lstorderFinalBill = new List<Refund>();
            List<Refund> Lstcancelamt = new List<Refund>();
            List<OrderReprint> lstrefundprint = new List<OrderReprint>();
            bool overalldis = false;                                          
            try
            {
                //var ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
                lstresult = _orderRepo.GetOrderPatientlist(OrderID, HospitalID);
                lstrefundprint = _orderRepo.GetRefundamtforReprint(lstresult[0].PatientID, OrderID, HospitalID, ClinicID);
                if (lstresult[0].PatientID != null)
                {
                    lstHospital = _hospitalRepo.GetHospitalDetails(HospitalID, lstresult[0].PatientID);
                }
                else
                {
                    lstHospital = _hospitalRepo.GetHospitalDetails(HospitalID);
                }
                //list = _orderRepo.GetOrderslist(OrderID, HospitalID);
                //lstorder = _orderRepo.GetRefundlist(OrderID, HospitalID);
                overalldis = _orderRepo.GetOverallDiscountPrint(OrderID, HospitalID, ClinicID);
                if (overalldis)
                {
                    lstorder = _orderRepo.GetOverallRefundOrderslist(OrderID, HospitalID);
                }
                else
                {
                    lstorder = _orderRepo.GetRefundOrderslist(OrderID, HospitalID);
                }
                Lstcancelamt = _orderRepo.GetCanelledRefundOrderslist(OrderID, HospitalID);

                lstorderFinalBill = _orderRepo.GetIPFinalBillRefundOrderslist(OrderID, HospitalID);
                var imageString = "";
                int Sno = 0;
                if (lstHospital[0].HospitalLogo != null)
                {
                    imageString = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(lstHospital[0].HospitalLogo));
                }
                sb.Append("<table style='width:95%;'");
                sb.Append("<tr>");
                sb.Append("<td style = 'width:65%'>");
                sb.Append("<table ");
                sb.Append("<tr>");
                if (lstHospital[0].ClinicName != null)
                {
                    sb.Append("<td style='text-align:left;font-size:20px;'>" + lstHospital[0].ClinicName + "</td>");
                }
                else
                {
                    sb.Append("<td style='text-align:left;font-size:20px;'></td>");
                }
                sb.Append("</tr>");
                sb.Append("<tr>");
                if (lstHospital[0].ClinicAddress != null)
                {
                    sb.Append("<td style='text-align:left;font-size:12px;'>" + lstHospital[0].ClinicAddress + "</td>");
                }
                else
                {
                    sb.Append("<td style='text-align:left;font-size:12px;'></td>");
                }

                sb.Append("</tr>");
                sb.Append("<tr>");
                if (lstHospital[0].ClinicAddress1 != null)
                {
                    sb.Append("<td style='text-align:left;font-size:12px;'>" + lstHospital[0].ClinicAddress1 + "," + lstHospital[0].ClinicAddress2 + "</td>"); // suren code added 
                }
                else
                {
                    sb.Append("<td style='text-align:left;font-size:12px;'></td>");
                }
                sb.Append("</tr>");
                sb.Append("<tr>");
                if (lstHospital[0].ClinicPin != null)
                {
                    sb.Append("<td style='text-align:left;font-size:12px;'>" + lstHospital[0].ClinicCity + "-" + lstHospital[0].ClinicPin + "</td>");
                }
                else
                {
                    sb.Append("<td style='text-align:left;font-size:12px;'></td>");
                }
                sb.Append("</tr>");
                sb.Append("</table>");
                sb.Append("</td>");
                sb.Append("<td style = 'width:20%;' >"); // suren code 
                sb.Append("<table ");
                sb.Append("<tr>");
                if (lstHospital[0].ClinicLandlineNo != null)
                {
                    sb.Append("<td style='text-align:left;font-size:12px;'>Tel:" + lstHospital[0].ClinicLandlineNo + "," + lstHospital[0].ClinicLandlineNo1 + "</td>");
                }
                else
                {
                    sb.Append("<td style='text-align:left;font-size:12px;'></td>");
                }



                sb.Append("</tr>");
                sb.Append("<tr>");
                if (lstHospital[0].ClinicMobileNo != null)
                {
                    sb.Append("<td style='text-align:left;font-size:12px;'>Mobile:" + lstHospital[0].ClinicMobileNo + "</td>");
                }
                else
                {
                    sb.Append("<td style='text-align:left;font-size:12px;'></td>");
                }
                sb.Append("</tr>");

                //if (lstHospital[0].HospitalEmail != "")
                //{
                sb.Append("<tr>");
                if (lstHospital[0].EmailAddress != null && lstHospital[0].ClinicAddress1 != null)
                {
                    sb.Append("<td style='text-align:left;font-size:12px;'>" + lstHospital[0].EmailAddress + "</td>"); // suren code 
                }
                else
                {
                    sb.Append("<td style='text-align:left;font-size:12px;'></td>");
                }
                sb.Append("</tr>");
                //  }

                if (lstHospital[0].HospitalWebsite1 != "")
                {
                    sb.Append("<tr>");
                    sb.Append("<td style='text-align:left;font-size:12px;'>" + lstHospital[0].HospitalWebsite1 + "</td>");
                    sb.Append("</tr>");
                }
                sb.Append("</table>");
                sb.Append("</td>");
                //sb.Append("<td style = 'width:10%'>");
                //sb.Append("<table ");
                //sb.Append("<tr>");
                //sb.Append("<td  style='border-left-color: white;border-right-color: white;border-top-color: white;'><img src='" + imageString + "' width='90%' style='margin-left: 25px;'></td>");
                //sb.Append("</tr>");
                //sb.Append("</table>");
                //sb.Append("</td>");
                sb.Append("</tr>");
                sb.Append("  <tr>");
                sb.Append(" <td colspan='3' style='font-weight: bold;border-top: solid 1px black;'></td>");
                sb.Append("  </tr>");
                sb.Append("</table>");

                #region table1

                sb.Append("   <table style='float:left;font-size:10px;width:50%;' class='OrederReprint'>");
                sb.Append(" <tr><td>UHID No</td>");
                sb.Append("    <td>:</td>");
                sb.Append(" <td style='font-size:10px;'>" + lstresult[0].PatientID + "</td> </tr>");
                sb.Append(" <tr><td>Patient Name</td> ");
                sb.Append("    <td>:</td>");
                sb.Append(" <td style='font-size:10px;'>" + lstresult[0].FirstName + "</td> </tr>");
                sb.Append("      <td>Age  </td>");
                sb.Append("      <td>:</td>");
                sb.Append("     <td style='font-size:10px;'>" + lstresult[0].Age + "</td>");
                sb.Append(" </tr>  <tr>");
                sb.Append("      <td>Gender  </td>");
                sb.Append("      <td>:</td>");
                sb.Append("     <td style='font-size:10px;'>" + lstresult[0].Gender + " </td>");
                sb.Append("  </tr>");
                sb.Append("  <tr>");
                sb.Append("      <td>Cell No  </td>");
                sb.Append("      <td>:</td>");
                sb.Append("     <td style='font-size:10px;'>" + lstresult[0].MobileNumber + " </td>");
                sb.Append("  </tr>");
                if (lstresult[0].OPDoctorName != "" && lstresult[0].OPDoctorName != null)
                {
                    sb.Append("   <tr>");
                    sb.Append("    <td>Consultant Name</td>");
                    sb.Append("    <td>:</td>");
                    sb.Append("   <td style='font-size:10px;'>" + lstresult[0].OPDoctorName + "</td>");
                    sb.Append("  </tr>");
                }
                sb.Append(" </table>");
                #endregion

                #region table2

                string font1 = "\"Bar-Code 39\"";
                sb.Append("   <table style='float: right;font-size:10px;width:50%;' class='OrederReprint'>");
            
                sb.Append("       <tr>");
                sb.Append("         <td>Bill No</td>");
                sb.Append("        <td>:</td>");
                //sb.Append("        <td style='font-size:10px;'>" + lstresult[0].BillNo + " </td>");
                sb.Append("        <td style='font-size:10px;'>" + lstresult[0].PatOrderID + " </td>");
                sb.Append("    </tr>");
                sb.Append("     <tr>");
                sb.Append("        <td>Bill Date </td>");
                sb.Append("       <td>:</td>");
                sb.Append("     <td style='font-size:10px;'>" + lstresult[0].BillDate + "</td>");
                sb.Append("   </tr>");
                sb.Append("     <tr>");
                sb.Append("        <td>Patient Type </td>");
                sb.Append("       <td>:</td>");
                sb.Append("     <td style='font-size:10px;'>OP</td>");
                sb.Append("   </tr>");
                sb.Append("   <tr>");
                sb.Append("      <td>Total Cancelled Amount</td>");
                sb.Append("       <td>:</td>");
                sb.Append("     <td style='font-size:10px;'>" + lstorder[0].Ord_Grandtotal + "</td>");
                sb.Append("     <td style='font-size:10px;'></td>");
                sb.Append("  </tr>");
                sb.Append("   <tr>");
                sb.Append("      <td>Pending to Refund</td>");
                sb.Append("       <td>:</td>");
                sb.Append("     <td style='font-size:10px;'>" + lstrefundprint[0].refundamt + "</td>");
                sb.Append("     <td style='font-size:10px;'></td>");
                sb.Append("  </tr>");

                sb.Append("</table>");
                #endregion

                sb.Append("<table style='width:95%' class='OrederReprint'>");
                sb.Append("<tr>");
                sb.Append("<td colspan='10' style='border-top:1px solid black'></td>");
                //sb.Append("<td colspan='10' style='border-top:1px solid black'></td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='font-size:10px;'>SNo</td>");
                sb.Append("<td colspan='2' style='font-size:10px;' >Voucher Date & Time</td>");
                sb.Append("<td colspan='1' style='font-size:10px;width:40px;' >Voucher No</td>");
                sb.Append("<td style='font-size:10px;text-align: right;' >Cancelled Order Amount</td>");
                sb.Append("<td style='font-size:10px;text-align: right;' >Refunded Amount</td>");
                sb.Append("<td style='font-size:10px;text-align: right;' >Mode of Refund</td>");
                sb.Append("<td style='font-size:10px;text-align: right;' >Pending to refund</td>");
                sb.Append("<td style='font-size:10px;text-align: right;' >Refunded By</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append(" <td colspan='10' style='border-top:1px solid black'></td>");
                //sb.Append(" <td colspan='10' style='border-top:1px solid black'></td>");
                sb.Append("</tr>");
                //sb.Append("<tr>");
                sb.Append("<tbody>");
                //sb.Append("</tr>");


                if (lstorderFinalBill.Count > 0)
                {

                    for (int i = 0; i < lstorderFinalBill.Count; i++)
                    {
                        Sno = Sno + 1;
                        sb.Append("<tr style='height:1px'>   ");
                        sb.Append(" <td style='width:10px;font-size:10px;' >" + Sno + "</td>   ");  
                        sb.Append(" <td colspan='2' style='font-size:10px;'>" + lstorderFinalBill[i].CreatedDatetime + "</td>   ");
                        sb.Append(" <td colspan='1' style='font-size:10px;'>" + lstorderFinalBill[i].RefundVoucherID + "</td>   ");
                       
                        sb.Append(" <td style='font-size:10px;text-align: right;'>" + lstorderFinalBill[i].Refund_CollectedAmt + "</td>   ");
                        sb.Append(" <td style='font-size:10px;text-align: right;' >" + lstorderFinalBill[i].Refund_PendingAmt + "</td>   ");
                        sb.Append(" <td style='font-size:10px;text-align: right;' >" + Encrypt_Decrypt.Decrypt(lstorder[i].UserName) + "</td>   ");
                        sb.Append("</tr>   ");
                    }

                    sb.Append("<tr>   ");
                    sb.Append(" <td colspan='7' style='border-top:1px solid black'></td>   ");
                    //sb.Append(" <td colspan='10' style='border-top:1px solid black'></td>   ");
                    sb.Append("</tr>   ");
                    sb.Append(" </tbody>   ");
                    sb.Append("</table>   ");

                    PrintResult = sb.ToString();
                }

                else
                {
                    for (int j = 0; j < lstorder.Count; j++)
                    {
                        Sno = Sno + 1;
                        sb.Append("<tr style='height:1px'>   ");
                        sb.Append(" <td style='width:10px;font-size:10px;' >" + Sno + "</td>   ");

                        sb.Append(" <td colspan='2' style='font-size:10px;width:40px;'>" + lstorder[j].CreatedDatetime + "</td>   ");
                        sb.Append(" <td colspan='1' style='font-size:10px;width:40px;'>" + lstorder[j].RefundVoucherID + "</td>   ");                                             
                        if (overalldis)
                        {
                            sb.Append(" <td style='font-size:10px;text-align: right;'>" + lstorder[j].Ord_Grandtotal + "</td>   ");
                        }
                        else
                        {
                            sb.Append(" <td style='font-size:10px;text-align: right;'>" + Lstcancelamt[j].Cancelledamt + "</td>   ");
                        }
                        sb.Append(" <td style='width:10px;font-size:10px;width:120px;text-align: right;'>" + lstorder[j].Payment_Amounts + "</td>   ");
                        sb.Append(" <td style='font-size:10px;text-align: right;'>" + lstorder[j].Payment_Mode + "</td>   ");
                        sb.Append(" <td style='font-size:10px;text-align: right;' >" + lstorder[j].Refund_PendingAmt + "</td>   ");
                        sb.Append(" <td style='font-size:10px;text-align: right;' >" + Encrypt_Decrypt.Decrypt(lstorder[j].UserName) + "</td>   ");
                        sb.Append("</tr>   ");
                    }

                    sb.Append("<tr>   ");
                    sb.Append(" <td colspan='10' style='border-top:1px solid black'></td>   ");
                    //sb.Append(" <td colspan='10' style='border-top:1px solid black'></td>   ");
                    sb.Append("</tr>   ");
                    sb.Append(" </tbody>   ");
                    sb.Append("</table>   ");

                    PrintResult = sb.ToString();
                }
            }

            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(PrintResult);
        }
        public JsonResult GetIPRefundReprint(long OrderID)
        {
            string PrintResult = "";
            StringBuilder sb = new StringBuilder();
            List<MyPatient> lstresult = new List<MyPatient>();
            List<MyPatient> lsresult = new List<MyPatient>();
            List<HospitalMaster> lstHospital = new List<HospitalMaster>();
            List<Refund> lstorder = new List<Refund>();
            List<Refund> lstorderFinalBill = new List<Refund>();
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                //lstresult = _orderRepo.GetOrderPatientlist(OrderID, HospitalID);
                //lsresult = _orderRepo.GetIPOrderPatientlist(OrderID, HospitalID);

                //if (lstresult[0].PatientID != null)
                //{
                //    lstHospital = _hospitalRepo.GetHospitalDetails(HospitalID, lstresult[0].PatientID);
                //}
                //else
                //{
                //    lstHospital = _hospitalRepo.GetHospitalDetails(HospitalID);
                //}

                lstorder = _orderRepo.GetIPRefundOrderslist(OrderID, HospitalID);
                lstorderFinalBill = _orderRepo.GetIPFinalBillRefundOrderslist(OrderID, HospitalID);
                if (lstorder[0].PatientId != null)
                {
                    lstHospital = _hospitalRepo.GetHospitalDetails(HospitalID, lstorder[0].PatientId);
                }
                else
                {
                    lstHospital = _hospitalRepo.GetHospitalDetails(HospitalID);
                }

                var imageString = "";
                int Sno = 0;
                if (lstHospital[0].HospitalLogo != null)
                {
                    imageString = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(lstHospital[0].HospitalLogo));
                }
                sb.Append("<table style='width:95%;'");
                sb.Append("<tr>");
                sb.Append("<td style = 'width:65%'>");
                sb.Append("<table ");
                sb.Append("<tr>");
                if (lstHospital[0].ClinicName != null)
                {
                    sb.Append("<td style='text-align:left;font-size:20px;'>" + lstHospital[0].ClinicName + "</td>");
                }
                else
                {
                    sb.Append("<td style='text-align:left;font-size:20px;'></td>");
                }
                sb.Append("</tr>");
                sb.Append("<tr>");
                if (lstHospital[0].ClinicAddress != null)
                {
                    sb.Append("<td style='text-align:left;font-size:12px;'>" + lstHospital[0].ClinicAddress + "</td>");
                }
                else
                {
                    sb.Append("<td style='text-align:left;font-size:12px;'></td>");
                }

                sb.Append("</tr>");
                sb.Append("<tr>");
                if (lstHospital[0].ClinicAddress1 != null)
                {
                    sb.Append("<td style='text-align:left;font-size:12px;'>" + lstHospital[0].ClinicAddress1 + "," + lstHospital[0].ClinicAddress2 + "</td>"); // suren code added 
                }
                else
                {
                    sb.Append("<td style='text-align:left;font-size:12px;'></td>");
                }
                sb.Append("</tr>");
                sb.Append("<tr>");
                if (lstHospital[0].ClinicPin != null)
                {
                    sb.Append("<td style='text-align:left;font-size:12px;'>" + lstHospital[0].ClinicCity + "-" + lstHospital[0].ClinicPin + "</td>");
                }
                else
                {
                    sb.Append("<td style='text-align:left;font-size:12px;'></td>");
                }
                sb.Append("</tr>");
                sb.Append("</table>");
                sb.Append("</td>");
                sb.Append("<td style = 'width:20%;' >");
                sb.Append("<table ");
                sb.Append("<tr>");
                if (lstHospital[0].ClinicLandlineNo != null)
                {
                    sb.Append("<td style='text-align:left;font-size:12px;'>Tel:" + lstHospital[0].ClinicLandlineNo + "," + lstHospital[0].ClinicLandlineNo1 + "</td>");
                }
                else
                {
                    sb.Append("<td style='text-align:left;font-size:12px;'></td>");
                }



                sb.Append("</tr>");
                sb.Append("<tr>");
                if (lstHospital[0].ClinicMobileNo != null)
                {
                    sb.Append("<td style='text-align:left;font-size:12px;'>Mobile:" + lstHospital[0].ClinicMobileNo + "</td>");
                }
                else
                {
                    sb.Append("<td style='text-align:left;font-size:12px;'></td>");
                }
                sb.Append("</tr>");

                //if (lstHospital[0].HospitalEmail != "")
                //{
                sb.Append("<tr>");
                if (lstHospital[0].EmailAddress != null && lstHospital[0].ClinicAddress1 != null)
                {
                    sb.Append("<td style='text-align:left;font-size:12px;'>" + lstHospital[0].EmailAddress + "</td>");
                }
                else
                {
                    sb.Append("<td style='text-align:left;font-size:12px;'></td>");
                }
                sb.Append("</tr>");
                //  }

                if (lstHospital[0].HospitalWebsite1 != "")
                {
                    sb.Append("<tr>");
                    sb.Append("<td style='text-align:left;font-size:12px;'>" + lstHospital[0].HospitalWebsite1 + "</td>");
                    sb.Append("</tr>");
                }
                sb.Append("</table>");
                sb.Append("</td>");
                //sb.Append("<td style = 'width:10%'>");
                //sb.Append("<table ");
                //sb.Append("<tr>");
                //sb.Append("<td  style='border-left-color: white;border-right-color: white;border-top-color: white;'><img src='" + imageString + "' width='90%' style='margin-left: 25px;'></td>");
                //sb.Append("</tr>");
                //sb.Append("</table>");
                //sb.Append("</td>");
                sb.Append("</tr>");
                sb.Append("  <tr>");
                sb.Append(" <td colspan='3' style='font-weight: bold;border-top: solid 1px black;'></td>");
                sb.Append("  </tr>");
                sb.Append("</table>");

                #region table1

                sb.Append("   <table style='float:left;font-size:10px;width:50%;' class='OrederReprint'>");
                sb.Append(" <tr><td>UHID No</td>");
                sb.Append("    <td>:</td>");
                sb.Append(" <td style='font-size:10px;'>" + lstorder[0].PatientId + "</td> </tr>");
                sb.Append(" <tr><td>Patient Name</td> ");
                sb.Append("    <td>:</td>");
                sb.Append(" <td style='font-size:10px;'>" + lstorder[0].PatientName + "</td> </tr>");
                sb.Append("      <td>Age  </td>");
                sb.Append("      <td>:</td>");
                sb.Append("     <td style='font-size:10px;'>" + lstorder[0].Age + "</td>");
                sb.Append(" </tr>  <tr>");
                sb.Append("      <td>Gender  </td>");
                sb.Append("      <td>:</td>");
                sb.Append("     <td style='font-size:10px;'>" + lstorder[0].Gender + " </td>");
                sb.Append("  </tr>");
                sb.Append("  <tr>");
                sb.Append("      <td>Cell No  </td>");
                sb.Append("      <td>:</td>");
                sb.Append("     <td style='font-size:10px;'>" + lstorder[0].MobileNumber + " </td>");
                sb.Append("  </tr>");
                if (lstorder[0].DoctorName != "" && lstorder[0].DoctorName != null)
                {
                    sb.Append("   <tr>");
                    sb.Append("    <td>Admitting Doctor</td>");
                    sb.Append("    <td>:</td>");
                    sb.Append("   <td style='font-size:10px;'>" + lstorder[0].DoctorName + "</td>");
                    sb.Append("  </tr>");
                }
                sb.Append(" </table>");
                #endregion

                #region table2

                string font1 = "\"Bar-Code 39\"";
                sb.Append("   <table style='float: right;font-size:10px;width:50%;' class='OrederReprint'>");
             
                sb.Append("       <tr>");
                sb.Append("         <td>Bill No</td>");
                sb.Append("        <td>:</td>");
                //sb.Append("        <td style='font-size:10px;'>" + lstresult[0].BillNo + " </td>");
                sb.Append("        <td style='font-size:10px;'>" + lstorder[0].IPBillNo + " </td>");
                sb.Append("    </tr>");
                sb.Append("     <tr>");
                sb.Append("        <td>Bill Date </td>");
                sb.Append("       <td>:</td>");
                sb.Append("     <td style='font-size:10px;'>" + lstorder[0].BillDate + "</td>");
                sb.Append("   </tr>");
                sb.Append("   <tr>");
                sb.Append("      <td>Patient Type </td>");
                sb.Append("      <td>:</td>");
                sb.Append("     <td style='font-size:10px;'> IP </td>");  
                sb.Append("  </tr>");
                sb.Append("   <tr>");
                sb.Append("      <td>Total Refund Amount</td>");
                sb.Append("      <td>:</td>");
                sb.Append("     <td style='font-size:10px;'>"+ lstorderFinalBill[0].RefundAmt + " </td>");  
                sb.Append("  </tr>");
                sb.Append("   <tr>");
                sb.Append("      <td>Pending to Refund</td>");
                sb.Append("      <td>:</td>");
                sb.Append("     <td style='font-size:10px;'>" + lstorder[0].Refundamount + " </td>");
                sb.Append("  </tr>");

                sb.Append("</table>");
                #endregion

                sb.Append("<table style='width:95%' class='OrederReprint'>");
                sb.Append("<tr>");
                sb.Append("<td colspan='10' style='border-top:1px solid black'></td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='font-size:10px;'>SNo</td>");
                sb.Append("<td colspan='2' style='font-size:10px;width:40px;' >Voucher Date & Time</td>");
                sb.Append("<td colspan='1' style='font-size:10px;width:40px;' >Voucher No</td>");
                sb.Append("<td style='font-size:10px;text-align: right;' >Total Refund Amount</td>");
                sb.Append("<td style='font-size:10px;text-align: right;' >Refunded Amount</td>");
                sb.Append("<td style='font-size:10px;text-align: right;' >Mode of Refund</td>");
                sb.Append("<td style='font-size:10px;text-align: right;' >Pending to Refund");
                sb.Append("<td style='font-size:10px;text-align: right;' >Refunded By</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append(" <td colspan='10' style='border-top:1px solid black'></td>");
                sb.Append("</tr>");
                sb.Append("<tbody>");
                for (int i = 0; i < lstorderFinalBill.Count; i++)
                {
                    Sno = Sno + 1;
                    sb.Append("<tr style='height:1px'>   ");
                    sb.Append(" <td style='width:10px;font-size:10px;' >" + Sno + "</td>   ");
                    sb.Append(" <td colspan='2' style='font-size:10px;'>" + lstorderFinalBill[i].CreatedDatetime + "</td>   ");
                    sb.Append(" <td colspan='1' style='font-size:10px;'>" + lstorderFinalBill[i].RefundVoucherID + "</td>   ");
                    sb.Append(" <td style='font-size:10px;text-align: right;'>" + lstorder[0].HIS_IP_RefundAmt + "</td>   ");
                    sb.Append(" <td style='font-size:10px;text-align: right;'>" + lstorderFinalBill[i].Payment_Amounts + "</td>   ");
                    sb.Append(" <td style='font-size:10px;text-align: right;'>" + lstorderFinalBill[i].Payment_Mode + "</td>   ");
                    sb.Append(" <td style='font-size:10px;text-align: right;' >" + lstorderFinalBill[i].Refund_PendingAmt + "</td>   ");
                    sb.Append(" <td style='font-size:10px;text-align: right;' >" + Encrypt_Decrypt.Decrypt(lstorderFinalBill[i].UserName) + "</td>");
                    sb.Append("</tr>   ");
                }

                sb.Append("<tr>   ");
                sb.Append(" <td colspan='10' style='border-top:1px solid black'></td>   ");
                sb.Append("</tr>   ");
                sb.Append(" </tbody>   ");
                sb.Append("</table>   ");

                PrintResult = sb.ToString();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(PrintResult);
        }
        [HttpGet]
        public JsonResult GetRefundPatients(string Fromdate, string Todate, string Search, string PatType, string RowCount, int pageIndex,long ClinicID)
        {
            List<RefundPatient> orderPatient = new List<RefundPatient>();
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            DateTime ExDate = DateTime.Now;
            DateTime StartDate = GetDataformat(Fromdate, ExDate);
            DateTime EndDate = GetDataformat(Todate, ExDate);
            Fromdate = StartDate.ToString("yyyy-MM-dd 00:00:00");
            Todate = EndDate.ToString("yyyy-MM-dd 23:59:59");
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                int UserID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));// add userseqid ticket no 225
                List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");// add userseqid ticket no 225
                ClinicID = logins[0].ClinicID;// add userseqid ticket no 225

                orderPatient = _orderRepo.GetRefundPatients(Fromdate,Todate,HospitalID, ClinicID, PatType, RowCount, pageIndex,out int i, Search);
                if (orderPatient.Count > 0)
                {
                    orderPatient[0].CurrentIndex = pageIndex;
                    double pageCount = (double)((decimal)i / Convert.ToDecimal(RowCount));
                    orderPatient[0].TotalPageCount = (int)Math.Ceiling(pageCount);
                    orderPatient[0].TotalRecordCount = i;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(orderPatient);
        }
        [HttpGet]
        public JsonResult GetRefundPatientsSearch(string SearchTerm, long ClinicID)
        {
            List<RefundPatient> orderPatient = new List<RefundPatient>();
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                int UserID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));// add userseqid ticket no 225
                List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");// add userseqid ticket no 225
                ClinicID = logins[0].ClinicID;// add userseqid ticket no 225
                orderPatient = _orderRepo.GetRefundPatientsSearch(HospitalID, SearchTerm, ClinicID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(orderPatient);
        }
        #endregion

        #region Raffi for IP Statement
        [HttpGet]
        public async Task<JsonResult> GetIPStatementConsolidateView(string PatID, long AdmitID, bool IsAutobed)
        {
            List<IPStatementView> lstStatement = new List<IPStatementView>();
            List<BedDetailsView> lstHeader = new List<BedDetailsView>();
            List<IPBedResolveDetails> lstBedResolve = new List<IPBedResolveDetails>();
            List<AdmissionInfo> lstadmitDetails = new List<AdmissionInfo>();
            string Result = "";
            string Intime = "";
            string In_date = "";
            decimal creditamount = 0;
            decimal bedamount = 0;
            bool IsSelfPatient = true;
            try
            {
                long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                //lstStatement = _orderRepo.GetIPStatementConsolidateView(PatID, AdmitID, HospitalId);
                lstStatement = _orderRepo.GetIPStatementDiffConsolidateView(PatID, AdmitID, HospitalId);
                lstadmitDetails = _bedMasterRepo.GetAdmissionDtlByID(Convert.ToInt32(AdmitID), HospitalId);
                if (lstadmitDetails.Count > 0)
                {
                    if (lstadmitDetails[0].HIS_IsCompany || lstadmitDetails[0].HIS_Insuranceactive)
                    {
                        IsSelfPatient = false;
                    }
                }
                if (lstadmitDetails[0].HIS_Insuranceactive == true)
                {
                    IsAutobed = true;
                }
                lstBedResolve = _bedMasterRepo.GetIPBedResolveDetails(Convert.ToInt32(AdmitID), HospitalId);
                if (lstBedResolve.Count > 0)
                {
                    if (IsAutobed == true)
                    {
                        bedamount = lstBedResolve.Sum(a => a.HIS_IP_BED_AMOUNT);

                        IPStatementView iPStatementView = new IPStatementView();
                        iPStatementView.PARTICULARS = "Bed Service";
                        In_date = lstBedResolve[0].HIS_IP_BED_DATE;
                        iPStatementView.DATE = In_date;
                        if (IsSelfPatient)
                        {
                            iPStatementView.DEBITAMOUNT = 0;
                            iPStatementView.CREDITAMOUNT = bedamount;
                        }
                        else
                        {
                            iPStatementView.DEBITAMOUNT = bedamount;
                            iPStatementView.CREDITAMOUNT = 0;
                        }
                        iPStatementView.AdmitID = Convert.ToInt32(AdmitID);
                        iPStatementView.PatientID = PatID;
                        iPStatementView.OrderID = 0;
                        iPStatementView.BedComments = "";
                        lstStatement.Add(iPStatementView);
                        iPStatementView.HIS_Autobed = true;
                    }
                    else
                    {
                        bedamount = lstBedResolve.Sum(a => a.HIS_IP_BED_AMOUNT);

                        IPStatementView iPStatementView = new IPStatementView();
                        iPStatementView.PARTICULARS = "Bed Service";
                        In_date = lstBedResolve[0].HIS_IP_BED_DATE;
                        iPStatementView.DATE = In_date;

                        if (IsSelfPatient)
                        {
                            iPStatementView.DEBITAMOUNT = 0;
                            iPStatementView.CREDITAMOUNT = 0;
                        }
                        else
                        {
                            iPStatementView.DEBITAMOUNT = 0;
                            iPStatementView.CREDITAMOUNT = 0;
                        }
                        iPStatementView.AdmitID = Convert.ToInt32(AdmitID);
                        iPStatementView.PatientID = PatID;
                        iPStatementView.OrderID = 0;
                        iPStatementView.BedComments = "";
                        lstStatement.Add(iPStatementView);
                    }
                }
                else
                {
                    if (IsAutobed == true)
                    {
                        lstHeader = _orderRepo.GetIPStatementBedDetails(PatID, AdmitID, HospitalId);
                        if (lstHeader.Count > 0)
                        {
                            int GraceTimes = 0;
                            string BedComments = "";
                            int com_no = 0;
                            for (int i = 0; i < lstHeader.Count; i++)
                            {
                                int tothour = 0;
                                int totmin = 0;
                                int totday = 0;

                                GraceTimes = Convert.ToInt32(lstHeader[i].GraceTime.ToString());
                                Intime = lstHeader[i].HIS_IP_BED_INTIME.ToString();
                                string Outtime = lstHeader[i].HIS_IP_BED_OUT_TIME.ToString();
                                In_date = lstHeader[i].INDATE;
                                string Out_date = lstHeader[i].OUTDATE;
                                string a;
                                string[] b;
                                a = In_date;
                                b = a.Split('/');
                                int date = Convert.ToInt32(b[0]);
                                int month = Convert.ToInt32(b[1]);
                                int year = Convert.ToInt32(b[2]);
                                a = Intime;
                                b = a.Split(':');
                                int hour = Convert.ToInt32(b[0]);
                                int min = Convert.ToInt32(b[1]);
                                int sec = Convert.ToInt32(b[1]);
                                DateTime locatIndate = new DateTime(year, month, date, hour, min, sec);
                                if (Out_date == "" || Out_date == "01/01/1900" || Out_date == null)
                                {
                                    Out_date = DateTime.Now.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                                    Outtime = DateTime.Now.ToString("HH:mm:ss");
                                }
                                a = Out_date;
                                b = a.Split('/');
                                int date1 = Convert.ToInt32(b[0]);
                                int month1 = Convert.ToInt32(b[1]);
                                int year1 = Convert.ToInt32(b[2]);
                                a = Outtime;
                                b = a.Split(':');
                                int hour1 = Convert.ToInt32(b[0]);
                                int min1 = Convert.ToInt32(b[1]);
                                int sec1 = Convert.ToInt32(b[2]);
                                DateTime locatOutdate = new DateTime(year1, month1, date1, hour1, min1, sec1);
                                DateTime GraceDate = locatOutdate;//.AddMinutes(GraceTimes);
                                DateTime locatOutdates = GraceDate;
                                TimeSpan time = locatOutdates.Subtract(locatIndate.AddMinutes(GraceTimes));
                                // DateTime GraceTime=Convert.ToDateTime(time)//.AddMinutes(GraceTimes);
                                int hh = time.Hours;
                                int mm = time.Minutes;
                                int days = time.Days;
                                string chkdate = " Day ";
                                string chkhour = " Hour And ";
                                string chkMin = " Minutes";
                                if (days == 0)
                                {
                                    if (hh > 1)
                                        chkhour = " Hours And";
                                    Result = hh + chkhour + mm + " Minutes";
                                    tothour = tothour + hh;
                                    totmin = totmin + mm;
                                }
                                else
                                {
                                    if (days > 1)
                                        chkdate = " Days ";
                                    if (hh > 1)
                                        chkhour = " Hours And ";
                                    if (mm > 1)
                                        chkMin = " Minutes";


                                    Result = days + chkdate + hh + chkhour + mm + chkMin;
                                    totday = totday + days;
                                    tothour = tothour + hh;
                                    totmin = totmin + mm;
                                }
                                //if(GraceTimes > 0)
                                //{
                                //    DateTime Currdate=DateTime.Now;
                                //    if (Currdate <= GraceDate) //if (GraceDate >= Currdate)
                                //       totday = days;
                                //    else if (days == 0)
                                //        totday = totday + 1;
                                //    else if (Currdate >= GraceDate)
                                //        totday = days+1;
                                //    else
                                //        totday = days;
                                //  }

                                //else
                                //{
                                if (totmin > 60)
                                {
                                    tothour = tothour + 1;
                                    totmin = totmin - 60;
                                }

                                if (tothour > 24)
                                {
                                    totday = totday + 1;
                                    tothour = tothour - 24;
                                }
                                if (tothour > 1)
                                {
                                    totday = totday + 1;
                                }
                                else if (totmin >= 1 && tothour == 0)
                                {
                                    totday = totday + 1;
                                }
                                else if (days == 0 && tothour <= 0)
                                {
                                    totday = totday + 1;
                                }
                                else if (days == 0 && totmin == 0)
                                {
                                    if (totday >= 1)
                                        totday = totday - 1;
                                }

                                //  }

                                totday = lstHeader[i].NoofBedDays;
                                //bedamount += totday * lstHeader[i].HIS_M_Category_Rate;
                                bedamount += lstHeader[i].BedAmount;
                                if (lstHeader[i].BedComments != "")
                                {
                                    com_no += 1;
                                    BedComments += com_no + ". " + lstHeader[i].BedComments + "<br/>";
                                }
                            }
                            IPStatementView iPStatementView = new IPStatementView();
                            iPStatementView.PARTICULARS = "Bed Service";
                            iPStatementView.DATE = In_date;
                            if (IsSelfPatient)
                            {
                                iPStatementView.DEBITAMOUNT = 0;
                                iPStatementView.CREDITAMOUNT = bedamount;
                            }
                            else
                            {
                                iPStatementView.DEBITAMOUNT = bedamount;
                                iPStatementView.CREDITAMOUNT = 0;
                            }
                            iPStatementView.AdmitID = Convert.ToInt32(AdmitID);
                            iPStatementView.PatientID = PatID;
                            iPStatementView.OrderID = 0;
                            iPStatementView.BedComments = BedComments;
                            lstStatement.Add(iPStatementView);
                            iPStatementView.HIS_Autobed = true;
                        }

                    }
                    else
                    {
                        lstHeader = _orderRepo.GetIPStatementNoBedDetails(PatID, AdmitID, HospitalId);
                        if (lstHeader.Count > 0)
                        {
                            int GraceTimes = 0;
                            string BedComments = "";
                            int com_no = 0;
                            for (int i = 0; i < lstHeader.Count; i++)
                            {
                                int tothour = 0;
                                int totmin = 0;
                                int totday = 0;

                                GraceTimes = Convert.ToInt32(lstHeader[i].GraceTime.ToString());
                                Intime = lstHeader[i].HIS_IP_BED_INTIME.ToString();
                                string Outtime = lstHeader[i].HIS_IP_BED_OUT_TIME.ToString();
                                In_date = lstHeader[i].INDATE;
                                string Out_date = lstHeader[i].OUTDATE;
                                string a;
                                string[] b;
                                a = In_date;
                                b = a.Split('/');
                                int date = Convert.ToInt32(b[0]);
                                int month = Convert.ToInt32(b[1]);
                                int year = Convert.ToInt32(b[2]);
                                a = Intime;
                                b = a.Split(':');
                                int hour = Convert.ToInt32(b[0]);
                                int min = Convert.ToInt32(b[1]);
                                int sec = Convert.ToInt32(b[1]);
                                DateTime locatIndate = new DateTime(year, month, date, hour, min, sec);
                                if (Out_date == "" || Out_date == "01/01/1900" || Out_date == null)
                                {
                                    Out_date = DateTime.Now.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                                    Outtime = DateTime.Now.ToString("HH:mm:ss");
                                }
                                a = Out_date;
                                b = a.Split('/');
                                int date1 = Convert.ToInt32(b[0]);
                                int month1 = Convert.ToInt32(b[1]);
                                int year1 = Convert.ToInt32(b[2]);
                                a = Outtime;
                                b = a.Split(':');
                                int hour1 = Convert.ToInt32(b[0]);
                                int min1 = Convert.ToInt32(b[1]);
                                int sec1 = Convert.ToInt32(b[2]);
                                DateTime locatOutdate = new DateTime(year1, month1, date1, hour1, min1, sec1);
                                DateTime GraceDate = locatOutdate;//.AddMinutes(GraceTimes);
                                DateTime locatOutdates = GraceDate;
                                TimeSpan time = locatOutdates.Subtract(locatIndate.AddMinutes(GraceTimes));
                                // DateTime GraceTime=Convert.ToDateTime(time)//.AddMinutes(GraceTimes);
                                int hh = time.Hours;
                                int mm = time.Minutes;
                                int days = time.Days;
                                string chkdate = " Day ";
                                string chkhour = " Hour And ";
                                string chkMin = " Minutes";
                                if (days == 0)
                                {
                                    if (hh > 1)
                                        chkhour = " Hours And";
                                    Result = hh + chkhour + mm + " Minutes";
                                    tothour = tothour + hh;
                                    totmin = totmin + mm;
                                }
                                else
                                {
                                    if (days > 1)
                                        chkdate = " Days ";
                                    if (hh > 1)
                                        chkhour = " Hours And ";
                                    if (mm > 1)
                                        chkMin = " Minutes";


                                    Result = days + chkdate + hh + chkhour + mm + chkMin;
                                    totday = totday + days;
                                    tothour = tothour + hh;
                                    totmin = totmin + mm;
                                }
                                if (totmin > 60)
                                {
                                    tothour = tothour + 1;
                                    totmin = totmin - 60;
                                }

                                if (tothour > 24)
                                {
                                    totday = totday + 1;
                                    tothour = tothour - 24;
                                }
                                if (tothour > 1)
                                {
                                    totday = totday + 1;
                                }
                                else if (totmin >= 1 && tothour == 0)
                                {
                                    totday = totday + 1;
                                }
                                else if (days == 0 && tothour <= 0)
                                {
                                    totday = totday + 1;
                                }
                                else if (days == 0 && totmin == 0)
                                {
                                    if (totday >= 1)
                                    {
                                        totday = totday - 1;
                                    }
                                }
                                bedamount += totday * lstHeader[i].HIS_M_Category_Rate;
                                if (lstHeader[i].BedComments != "")
                                {
                                    com_no += 1;
                                    BedComments += com_no + ". " + lstHeader[i].BedComments + "<br/>";
                                }
                            }

                            IPStatementView iPStatementView = new IPStatementView();
                            iPStatementView.PARTICULARS = "Bed Service";
                            iPStatementView.DATE = In_date;
                            if (IsSelfPatient)
                            {
                                iPStatementView.DEBITAMOUNT = 0;
                                iPStatementView.CREDITAMOUNT = bedamount;
                            }
                            else
                            {
                                iPStatementView.DEBITAMOUNT = bedamount;
                                iPStatementView.CREDITAMOUNT = 0;
                            }
                            iPStatementView.AdmitID = Convert.ToInt32(AdmitID);
                            iPStatementView.PatientID = PatID;
                            iPStatementView.OrderID = 0;
                            iPStatementView.BedComments = BedComments;
                            lstStatement.Add(iPStatementView);
                            iPStatementView.HIS_Autobed = false;
                        }
                    }
                }
                if (_eVitalRxRepo.ValidateEvitalRxIntegrationEnabled(0, PatID))
                {
                    PatientOrderResponse? orderDetail = await _eVitalRxRepo.GetAllOrdersByPatient(PatID);
                    if (orderDetail.Results.Count > 0)
                    {
                        if (orderDetail != null && orderDetail.Results != null)
                        {
                            for (int i = 0; i < orderDetail.Results.Count; i++)
                            {
                                IPStatementView iPStatementView = new IPStatementView();
                                iPStatementView.PARTICULARS = "Bill No: " + orderDetail.Results[i].Bill_no;
                                iPStatementView.DATE = orderDetail.Results[i].Created_date;
                                if (IsSelfPatient)
                                {
                                    iPStatementView.DEBITAMOUNT = 0;
                                    iPStatementView.CREDITAMOUNT = orderDetail.Results[i].Amount;
                                }
                                else
                                {
                                    iPStatementView.DEBITAMOUNT = orderDetail.Results[i].Amount;
                                    iPStatementView.CREDITAMOUNT = 0;
                                }
                                iPStatementView.AdmitID = Convert.ToInt32(AdmitID);
                                iPStatementView.PatientID = PatID;
                                iPStatementView.OrderID = 0;
                                iPStatementView.OrderNumber = orderDetail.Results[i].Order_number;
                                iPStatementView.PharmacyType = "EVitalRx";
                                lstStatement.Add(iPStatementView);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstStatement);
        }
        [HttpGet]
        public async Task<JsonResult> GetIPStatementConsolidateDetail(string PatID, long AdmitID, int OrderID, string Particular, string OrderNumber, bool IsAutobed)
        {
            List<IPStatementView> lstResult = new List<IPStatementView>();           
            List<IPMedStatementView> lstMedResult = new List<IPMedStatementView>();          
            List<BedDetailsView> lstHeader = new List<BedDetailsView>();
            List<IPBedResolveDetails> lstBedResolve = new List<IPBedResolveDetails>();
            List<AdmissionInfo> lstadmitDetails = new List<AdmissionInfo>();
            string Result = "";
            string Intime = "";
            string In_date = "";
            string Out_date = "";
            string BedName = "";
            bool IsSelfPatient = true;
            decimal bedamount = 0;
            long ClinicId = 0;
            try
            {
                long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                //EVITAL MS
                List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
                ClinicId = logins[0].ClinicID;
                //EVITAL MS
                lstadmitDetails = _bedMasterRepo.GetAdmissionDtlByID(Convert.ToInt32(AdmitID), HospitalId);
                PatientResponse testDetail = _eVitalRxRepo.GetPHARMTestNameByHospitalId(HospitalId);
                if (lstadmitDetails.Count > 0)
                {
                    if (lstadmitDetails[0].HIS_IsCompany || lstadmitDetails[0].HIS_Insuranceactive)
                    {
                        IsSelfPatient = false;
                    }
                }       
                if (Particular == "Bed Service")
                {
                    lstBedResolve = _bedMasterRepo.GetIPBedResolveByMovement(Convert.ToInt32(AdmitID), HospitalId);
                    if (lstBedResolve.Count > 0)
                    {
                        if (IsAutobed == true)
                        {
                            for (int a = 0; a < lstBedResolve.Count; a++)
                            {
                                In_date = lstBedResolve[a].HIS_IP_BED_INDATE;
                                Out_date = lstBedResolve[a].HIS_IP_BED_OUTDATE;

                                IPStatementView iPStatementView = new IPStatementView();
                                iPStatementView.SNO = a + 1;
                                iPStatementView.TestName = lstBedResolve[a].HIS_M_BEDDESC + " Charges From " + In_date + " To " + Out_date + "";
                                iPStatementView.DATE = In_date;
                                if (IsSelfPatient)
                                {
                                    iPStatementView.DEBITAMOUNT = 0;
                                    iPStatementView.CREDITAMOUNT = lstBedResolve[a].HIS_IP_BED_AMOUNT;
                                }
                                else
                                {
                                    iPStatementView.DEBITAMOUNT = lstBedResolve[a].HIS_IP_BED_AMOUNT;
                                    iPStatementView.CREDITAMOUNT = 0;
                                }
                                iPStatementView.AdmitID = Convert.ToInt32(AdmitID);
                                iPStatementView.PatientID = PatID;
                                iPStatementView.OrderID = 0;
                                lstResult.Add(iPStatementView);
                            }                            
                        }
                        else
                        {

                        }
                    }
                    else
                    {
                        if(IsAutobed==true)
                        {
                            lstHeader = _orderRepo.GetIPStatementBedDetails(PatID, AdmitID, HospitalId);
                            if (lstHeader.Count > 0)
                            {
                                for (int i = 0; i < lstHeader.Count; i++)
                                {
                                    int tothour = 0;
                                    int totmin = 0;
                                    int totday = 0;
                                    int GraceTimes = 0;

                                    GraceTimes = Convert.ToInt32(lstHeader[i].GraceTime.ToString());
                                    Intime = lstHeader[i].HIS_IP_BED_INTIME.ToString();
                                    string Outtime = lstHeader[i].HIS_IP_BED_OUT_TIME.ToString();
                                    In_date = lstHeader[i].INDATE;
                                    Out_date = lstHeader[i].OUTDATE;
                                    string a;
                                    string[] b;
                                    a = In_date;
                                    b = a.Split('/');
                                    int date = Convert.ToInt32(b[0]);
                                    int month = Convert.ToInt32(b[1]);
                                    int year = Convert.ToInt32(b[2]);
                                    a = Intime;
                                    b = a.Split(':');
                                    int hour = Convert.ToInt32(b[0]);
                                    int min = Convert.ToInt32(b[1]);
                                    int sec = Convert.ToInt32(b[2]);
                                    DateTime locatIndate = new DateTime(year, month, date, hour, min, sec);
                                    if (Out_date == "" || Out_date == "01/01/1900" || Out_date == null)
                                    {
                                        Out_date = DateTime.Now.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                                        Outtime = DateTime.Now.ToString("HH:mm:ss");
                                    }
                                    a = Out_date;
                                    b = a.Split('/');
                                    int date1 = Convert.ToInt32(b[0]);
                                    int month1 = Convert.ToInt32(b[1]);
                                    int year1 = Convert.ToInt32(b[2]);
                                    a = Outtime;
                                    b = a.Split(':');
                                    int hour1 = Convert.ToInt32(b[0]);
                                    int min1 = Convert.ToInt32(b[1]);
                                    int sec1 = Convert.ToInt32(b[2]);
                                    DateTime locatOutdate = new DateTime(year1, month1, date1, hour1, min1, sec1);
                                    DateTime GraceDate = locatOutdate;
                                    DateTime locatOutdates = GraceDate;
                                    TimeSpan time = locatOutdates.Subtract(locatIndate.AddMinutes(GraceTimes));
                                    int hh = time.Hours;
                                    int mm = time.Minutes;
                                    int days = time.Days;
                                    int sec2 = time.Seconds;
                                    string chkdate = " Day ";
                                    string chkhour = " Hour And ";
                                    string chkMin = " Minutes";
                                    if (days == 0)
                                    {
                                        if (hh > 1)
                                            chkhour = " Hours And";
                                        Result = hh + chkhour + mm + " Minutes";
                                        tothour = tothour + hh;
                                        totmin = totmin + mm;
                                    }
                                    else
                                    {
                                        if (days > 1)
                                            chkdate = " Days ";
                                        if (hh > 1)
                                            chkhour = " Hours And ";
                                        if (mm > 1)
                                            chkMin = " Minutes";


                                        Result = days + chkdate + hh + chkhour + mm + chkMin;
                                        totday = totday + days;
                                        tothour = tothour + hh;
                                        totmin = totmin + mm;
                                    }
                                    //if (GraceTimes > 0)
                                    //{
                                    //    DateTime Currdate = DateTime.Now;
                                    //    if (Currdate <= GraceDate)
                                    //        totday = days;
                                    //    else if (days == 0)
                                    //        totday = totday + 1;
                                    //     else
                                    //        totday = totday + 1;
                                    //}
                                    //else
                                    //{
                                    if (totmin > 60)
                                    {
                                        tothour = tothour + 1;
                                        totmin = totmin - 60;
                                    }

                                    if (tothour > 24)
                                    {
                                        totday = totday + 1;
                                        tothour = tothour - 24;
                                    }
                                    if (tothour > 1)
                                    {
                                        totday = totday + 1;
                                    }
                                    else if (totmin >= 1 && tothour == 0)
                                    {
                                        totday = totday + 1;
                                    }

                                    else if (totmin < 1 && tothour == 0 && sec2 >= 1)
                                    {
                                        totday = totday + 1;
                                    }
                                    else if (days == 0 && tothour <= 0)
                                    {
                                        totday = totday + 1;
                                    }
                                    //}
                                    totday = lstHeader[i].NoofBedDays;
                                    //bedamount += totday * lstHeader[i].HIS_M_Category_Rate;
                                    bedamount = lstHeader[i].BedAmount;

                                    IPStatementView iPStatementView = new IPStatementView();
                                    iPStatementView.SNO = i + 1;
                                    //iPStatementView.TestName = "Bed Charges from " + In_date + " To " + Out_date + "";
                                    iPStatementView.TestName = lstHeader[i].HIS_IP_BEDID + " Charges From " + In_date + " To " + Out_date + "";
                                    iPStatementView.DATE = In_date;
                                    if (IsSelfPatient)
                                    {
                                        iPStatementView.DEBITAMOUNT = 0;
                                        iPStatementView.CREDITAMOUNT = bedamount;
                                    }
                                    else
                                    {
                                        iPStatementView.DEBITAMOUNT = bedamount;
                                        iPStatementView.CREDITAMOUNT = 0;
                                    }

                                    iPStatementView.AdmitID = Convert.ToInt32(AdmitID);
                                    iPStatementView.PatientID = PatID;
                                    iPStatementView.OrderID = 0;
                                    lstResult.Add(iPStatementView);
                                }

                            }
                        }
                        else
                        {

                        }


                    }
                }
                else if (Particular.Contains("Advance"))
                {

                }
                else if (_eVitalRxRepo.ValidateEvitalRxIntegrationEnabled(0, PatID))
                {
                    PatientOrderResponse? orderDetail = await _eVitalRxRepo.GetAllOrdersByPatient(PatID);                    
                    if (orderDetail.Results.Count > 0)
                    {
                        if (orderDetail != null && orderDetail.Results != null)
                        {
                            int x = 0;
                            for (int i = 0; i < orderDetail.Results.Count; i++)
                            {
                                if (OrderNumber == orderDetail.Results[i].Order_number)
                                {
                                    OrderRequest orderRequest = new OrderRequest();
                                    PatientResponse patientDetail = new PatientResponse();
                                    orderRequest.Order_id = orderDetail.Results[i].Id;
                                    orderRequest.Clinic_id = ClinicId;
                                    EVitalRxResponse<OrderResponseMed> neworderRequest = await _eVitalRxRepo.GetOrderDetails(orderRequest);
                                    
                                   
                                    for(int j=0;j< neworderRequest.Data.Medicine_details.Count; j++) {
                                        IPMedStatementView iPMedStatementView = new IPMedStatementView();
                                        iPMedStatementView.SNO = x + 1;
                                        iPMedStatementView.medicine_name = neworderRequest.Data.Medicine_details[j].Medicine_name;
                                        iPMedStatementView.batch = neworderRequest.Data.Medicine_details[j].Batch;
                                        iPMedStatementView.mrp = neworderRequest.Data.Medicine_details[j].Mrp;
                                        iPMedStatementView.loose_quantity = neworderRequest.Data.Medicine_details[j].Loose_quantity;
                                        iPMedStatementView.packing_size = neworderRequest.Data.Medicine_details[j].Packing_size;
                                        iPMedStatementView.discount = neworderRequest.Data.Medicine_details[j].Discount;
                                        iPMedStatementView.Subamount = neworderRequest.Data.Medicine_details[j].Amount;
                                        iPMedStatementView.PharmacyType = "EVitalRx";
                                        lstMedResult.Add(iPMedStatementView);
                                        x = x + 1;
                                    }  

                                    //iPStatementView.TestName = testDetail.TestName;
                                    //iPStatementView.DATE = orderDetail.Results[i].Created_date;
                                    //if (IsSelfPatient)
                                    //{
                                    //    iPStatementView.DEBITAMOUNT = 0;
                                    //    iPStatementView.CREDITAMOUNT = orderDetail.Results[i].Amount;
                                    //}
                                    //else
                                    //{
                                    //    iPStatementView.DEBITAMOUNT = orderDetail.Results[i].Amount;
                                    //    iPStatementView.CREDITAMOUNT = 0;
                                    //}
                                    //iPStatementView.AdmitID = Convert.ToInt32(AdmitID);
                                    //iPStatementView.PatientID = PatID;
                                    //iPStatementView.OrderID = 0;
                                    //iPStatementView.PharmacyType = "EVitalRx";
                                    //lstResult.Add(iPStatementView);
                                    //x = x + 1;

                                }
                            }
                        }
                    }
                    if (OrderID != 0)
                    {
                        lstResult = _orderRepo.GetIPStatementConsolidateDetail(PatID, AdmitID, HospitalId, OrderID);
                    }
                }
                else
                {
                    lstResult = _orderRepo.GetIPStatementConsolidateDetail(PatID, AdmitID, HospitalId, OrderID);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            
            if (lstMedResult.Count > 0)
            {
                return Json(lstMedResult);
            }
            else
            {
                return Json(lstResult);
            }
            
        }
        [HttpGet]
        public JsonResult GetIPStatementBedDetails(string PatID, long AdmitID)
        {
            List<BedDetailsView> lstHeader = new List<BedDetailsView>();
            string Result = "";
            string checkoutdate = "";
            int GraceTimes = 0;
            try
            {
                long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstHeader = _orderRepo.GetIPStatementBedDetails_Nongrouped(PatID, AdmitID, HospitalId);
                if (lstHeader.Count > 0)
                {
                    for (int i = 0; i < lstHeader.Count; i++)
                    {
                        int tothour = 0;
                        int totmin = 0;
                        int totday = 0;
                        GraceTimes = Convert.ToInt32(lstHeader[i].GraceTime.ToString());
                        string Intime = lstHeader[i].HIS_IP_BED_INTIME.ToString();
                        string Outtime = lstHeader[i].HIS_IP_BED_OUT_TIME.ToString();
                        string UI_Outtime = lstHeader[i].UI_OUT_TIME.ToString();
                        string In_date = lstHeader[i].INDATE;
                        string Out_date = lstHeader[i].OUTDATE;
                        string a;
                        string[] b;
                        a = In_date;
                        b = a.Split('/');
                        int date = Convert.ToInt32(b[0]);
                        int month = Convert.ToInt32(b[1]);
                        int year = Convert.ToInt32(b[2]);
                        a = Intime;
                        b = a.Split(':');
                        int hour = Convert.ToInt32(b[0]);
                        int min = Convert.ToInt32(b[1]);
                        int sec = Convert.ToInt32(b[2]);
                        DateTime locatIndate = new DateTime(year, month, date, hour, min, sec);
                        if (Out_date == "" || Out_date == "01/01/1900" || Out_date == null)
                        {
                            Out_date = DateTime.Now.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                            Outtime = DateTime.Now.ToString("HH:mm:ss");
                            UI_Outtime = DateTime.Now.ToString("HH:mm:ss");
                            checkoutdate = "";

                        }
                        else
                            checkoutdate = "1";
                        a = Out_date;
                        b = a.Split('/');
                        int date1 = Convert.ToInt32(b[0]);
                        int month1 = Convert.ToInt32(b[1]);
                        int year1 = Convert.ToInt32(b[2]);
                        a = Outtime;
                        b = a.Split(':');
                        int hour1 = Convert.ToInt32(b[0]);
                        int min1 = Convert.ToInt32(b[1]);
                        int sec1 = Convert.ToInt32(b[2]);
                        DateTime locatOutdate = new DateTime(year1, month1, date1, hour1, min1, sec1);
                        TimeSpan time = locatOutdate.Subtract(locatIndate.AddMinutes(GraceTimes));
                        int hh = time.Hours;
                        int mm = time.Minutes;
                        int days = time.Days;
                        int sec2 = time.Seconds; 
                        string chkdate = " Day ";
                        string chkhour = " Hour And ";
                        string chkMin = " Minutes";
                        if (days == 0)
                        {
                            if (hh > 1)
                                chkhour = " Hours And";
                            Result = hh + chkhour + mm + " Minutes";
                            tothour = tothour + hh;
                            totmin = totmin + mm;
                        }
                        else
                        {
                            if (days > 1)
                                chkdate = " Days ";
                            if (hh > 1)
                                chkhour = " Hours And ";
                            if (mm > 1)
                                chkMin = " Minutes";


                            Result = days + chkdate + hh + chkhour + mm + chkMin;
                            totday = totday + days;
                            tothour = tothour + hh;
                            totmin = totmin + mm;
                        }
                        //if (totmin > 60)
                        //{
                        //    tothour = tothour + 1;
                        //    totmin = totmin - 60;
                        //}

                        //if (tothour > 24)
                        //{
                        //    totday = totday + 1;
                        //    tothour = tothour - 24;
                        //}
                        string chkdate2 = " Day ";
                        string chkhour2 = " Hour And ";
                        string chkMin2 = " Minutes";
                        if (totday > 1)
                            chkdate2 = " Days ";
                        if (tothour > 1)
                            chkhour2 = " Hours And ";
                        if (totmin > 1)
                            chkMin2 = " Minutes";
                        //if (tothour > 1)
                        //{
                        //    totday = totday + 1;
                        //}
                        //else if (totmin > 1)
                        //{
                        //    totday = totday + 1;
                        //}
                        if (totmin > 60)
                        {
                            tothour = tothour + 1;
                            totmin = totmin - 60;
                        }

                        if (tothour > 24)
                        {
                            totday = totday + 1;
                            tothour = tothour - 24;
                        }
                        if (tothour > 1)
                        {
                            totday = totday + 1;
                        }
                        else if (totmin >= 1 && tothour == 0)
                        {
                            totday = totday + 1;
                        }
                        
                        else if (totmin < 1 && tothour == 0 && sec2 >= 1)
                        {
                            totday = totday + 1;
                        }
                        else if (days == 0 && tothour <= 0)
                        {
                            totday = totday + 1;
                        }
                        //lstHeader[i].Totalhours = totday + chkdate2 + tothour + chkhour2 + totmin + chkMin2;


                        //lstHeader[i].Totalhours = totday + chkdate2;
                        lstHeader[i].InTime = Intime;
                        lstHeader[i].Totalhours = lstHeader[i].NoofBedDays + chkdate2;

                        if (checkoutdate == "")
                        {
                            lstHeader[i].OutTime = "";
                            lstHeader[i].UI_Outtime = "";
                        }
                        else
                        {
                            lstHeader[i].OutTime = Outtime;
                            lstHeader[i].UI_Outtime = UI_Outtime;
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstHeader);
        }
        [HttpGet]
        public async Task<JsonResult> GetIPStatementServicewiseView(string PatID, long AdmitID, bool IsAutobed)
        {
            List<IPStatementView> lstServiceWise = new List<IPStatementView>();
            List<IPStatementView> lstAdvanceService = new List<IPStatementView>();
            List<ServiceCategory> lstResult = new List<ServiceCategory>();
            List<BedDetailsView> lstHeader = new List<BedDetailsView>();
            List<IPBedResolveDetails> lstBedResolve = new List<IPBedResolveDetails>();          
            List<AdmissionInfo> lstadmitDetails = new List<AdmissionInfo>();
            string Result = "";
            string Intime = "";
            decimal TotCreditAmt = 0;
            decimal TotDebitAmt = 0;
            decimal bedamount = 0;
            bool IsSelfPatient = true;
            string In_date = "";
            try
            {
                long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _labsetupRepo.GetAllServiceCategory(HospitalId);
                lstAdvanceService = _orderRepo.GetIPStatementAdvance(PatID, AdmitID, HospitalId);
                lstadmitDetails = _bedMasterRepo.GetAdmissionDtlByID(Convert.ToInt32(AdmitID), HospitalId);
                PatientResponse testDetail = _eVitalRxRepo.GetPHARMTestNameByHospitalId(HospitalId);
                if (lstadmitDetails.Count > 0)
                {
                    if (lstadmitDetails[0].HIS_IsCompany || lstadmitDetails[0].HIS_Insuranceactive)
                    {
                        IsSelfPatient = false;
                    }
                }
                if (lstadmitDetails[0].HIS_Insuranceactive == true)
                {
                    IsAutobed = true;
                }
                if (lstAdvanceService.Count > 0)
                {
                    TotDebitAmt = 0;
                    IPStatementView iPStatementView = new IPStatementView();
                    iPStatementView.PARTICULARS = "Advances";
                    iPStatementView.DATE = lstAdvanceService[0].DATE;
                    iPStatementView.ADVANCEAMOUNT = 0;
                    iPStatementView.AdmitID = (int)AdmitID;
                    iPStatementView.PatientID = PatID;
                    iPStatementView.OrderID = 0;
                    iPStatementView.ServiceID = 0;
                    for (int a = 0; a < lstAdvanceService.Count; a++)
                    {
                        decimal DebitAmt = lstAdvanceService[a].DEBITAMOUNT;
                        TotDebitAmt = TotDebitAmt + DebitAmt;
                        iPStatementView.ADVANCEAMOUNT = TotDebitAmt;
                    }
                    lstServiceWise.Add(iPStatementView);
                }
                if (lstResult.Count > 0)
                {
                    for (int i = 0; i < lstResult.Count; i++)
                    {
                        long Category_ID = lstResult[i].Category_ID;
                        //List<IPStatementView> lstStatement = _orderRepo.GetIPStatementServicewiseView(PatID, AdmitID, HospitalId, Category_ID);
                        List<IPStatementView> lstStatement = _orderRepo.GetIPStatementDiffServicewiseView(PatID, AdmitID, HospitalId, Category_ID);
                        if (lstStatement.Count > 0)
                        {
                            TotCreditAmt = 0;
                            TotDebitAmt = 0;
                            IPStatementView iPStatementView = new IPStatementView();
                            iPStatementView.PARTICULARS = lstStatement[0].PARTICULARS;
                            iPStatementView.DATE = lstStatement[0].DATE;
                            iPStatementView.AdmitID = lstStatement[0].AdmitID;
                            iPStatementView.PatientID = lstStatement[0].PatientID;
                            iPStatementView.OrderID = 0;
                            iPStatementView.ServiceID = Category_ID;
                            for (int j = 0; j < lstStatement.Count; j++)
                            {
                                decimal CreditAmt = lstStatement[j].CREDITAMOUNT;
                                decimal DebitAmt = lstStatement[j].DEBITAMOUNT;
                                TotCreditAmt += CreditAmt;
                                TotDebitAmt += DebitAmt;
                            }
                            iPStatementView.CREDITAMOUNT = TotCreditAmt;
                            iPStatementView.DEBITAMOUNT = TotDebitAmt;
                            lstServiceWise.Add(iPStatementView);
                        }
                    }
                }
                if (_eVitalRxRepo.ValidateEvitalRxIntegrationEnabled(0, PatID))
                {
                    PatientOrderResponse? orderDetail = await _eVitalRxRepo.GetAllOrdersByPatient(PatID);
                    if (orderDetail.Results.Count > 0)
                    {
                        if (orderDetail != null && orderDetail.Results != null)
                        {
                            IPStatementView iPStatementView = new IPStatementView();
                            TotCreditAmt = 0;
                            TotDebitAmt = 0;
                            iPStatementView.PARTICULARS = testDetail.ServiceName;

                            iPStatementView.AdmitID = (int)AdmitID;
                            iPStatementView.PatientID = PatID;
                            iPStatementView.OrderID = 0;
                            iPStatementView.ServiceID = 0;
                            for (int i = 0; i < orderDetail.Results.Count; i++)
                            {
                                if (IsSelfPatient)
                                {
                                    iPStatementView.DATE = orderDetail.Results[i].Created_date;
                                    decimal DebitAmt = 0;
                                    decimal CreditAmt = orderDetail.Results[i].Amount;
                                    TotCreditAmt += CreditAmt;
                                    TotDebitAmt += DebitAmt;
                                }
                                else
                                {
                                    iPStatementView.DATE = orderDetail.Results[i].Created_date;
                                    decimal DebitAmt = orderDetail.Results[i].Amount;
                                    decimal CreditAmt = 0;
                                    TotCreditAmt += CreditAmt;
                                    TotDebitAmt += DebitAmt;
                                }
                            }
                            iPStatementView.CREDITAMOUNT = TotCreditAmt;
                            iPStatementView.DEBITAMOUNT = TotDebitAmt;

                            lstServiceWise.Add(iPStatementView);
                        }
                    }
                }
                lstBedResolve = _bedMasterRepo.GetIPBedResolveDetails(Convert.ToInt32(AdmitID), HospitalId);
                if (lstBedResolve.Count > 0)
                {
                    if (IsAutobed == true)
                    {
                        bedamount = lstBedResolve.Sum(a => a.HIS_IP_BED_AMOUNT);

                        IPStatementView iPStatementView = new IPStatementView();
                        iPStatementView.PARTICULARS = "Bed Service";
                        In_date = lstBedResolve[0].HIS_IP_BED_DATE;
                        iPStatementView.DATE = In_date;                      
                        //if (lstServiceWise.Count() > 0)
                        //{
                        //  iPStatementView.DATE = lstServiceWise[0].DATE;
                        //}
                        if (IsSelfPatient)
                        {
                            iPStatementView.DEBITAMOUNT = 0;
                            iPStatementView.CREDITAMOUNT = bedamount;
                        }
                        else
                        {
                            iPStatementView.DEBITAMOUNT = bedamount;
                            iPStatementView.CREDITAMOUNT = 0;
                        }
                        iPStatementView.AdmitID = Convert.ToInt32(AdmitID);
                        iPStatementView.PatientID = PatID;
                        iPStatementView.OrderID = 0;
                        iPStatementView.BedComments = "";
                        lstServiceWise.Add(iPStatementView);
                        iPStatementView.HIS_Autobed = true;
                    }
                    else
                    {
                        bedamount = lstBedResolve.Sum(a => a.HIS_IP_BED_AMOUNT);

                        IPStatementView iPStatementView = new IPStatementView();
                        iPStatementView.PARTICULARS = "Bed Service";
                        if (lstServiceWise.Count() > 0)
                        {
                            iPStatementView.DATE = lstServiceWise[0].DATE;
                        }
                        if (IsSelfPatient)
                        {
                            iPStatementView.DEBITAMOUNT = 0;
                            iPStatementView.CREDITAMOUNT = 0;
                        }
                        else
                        {
                            iPStatementView.DEBITAMOUNT = 0;
                            iPStatementView.CREDITAMOUNT = 0;
                        }
                        iPStatementView.AdmitID = Convert.ToInt32(AdmitID);
                        iPStatementView.PatientID = PatID;
                        iPStatementView.OrderID = 0;
                        iPStatementView.BedComments = "";
                        lstServiceWise.Add(iPStatementView);
                    }
                }

                else
                {
                    if (IsAutobed == true)
                    {
                        lstHeader = _orderRepo.GetIPStatementBedDetails(PatID, AdmitID, HospitalId);
                        if (lstHeader.Count > 0)
                        {
                            int GraceTimes = 0;
                            string BedComments = "";
                            int com_no = 0;
                            for (int i = 0; i < lstHeader.Count; i++)
                            {
                                int tothour = 0;
                                int totmin = 0;
                                int totday = 0;

                                GraceTimes = Convert.ToInt32(lstHeader[i].GraceTime.ToString());
                                Intime = lstHeader[i].HIS_IP_BED_INTIME.ToString();
                                string Outtime = lstHeader[i].HIS_IP_BED_OUT_TIME.ToString();
                                In_date = lstHeader[i].INDATE;
                                string Out_date = lstHeader[i].OUTDATE;
                                string a;
                                string[] b;
                                a = In_date;
                                b = a.Split('/');
                                int date = Convert.ToInt32(b[0]);
                                int month = Convert.ToInt32(b[1]);
                                int year = Convert.ToInt32(b[2]);
                                a = Intime;
                                b = a.Split(':');
                                int hour = Convert.ToInt32(b[0]);
                                int min = Convert.ToInt32(b[1]);
                                int sec = Convert.ToInt32(b[1]);
                                DateTime locatIndate = new DateTime(year, month, date, hour, min, sec);
                                if (Out_date == "" || Out_date == "01/01/1900" || Out_date == null)
                                {
                                    Out_date = DateTime.Now.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                                    Outtime = DateTime.Now.ToString("HH:mm:ss");
                                }
                                a = Out_date;
                                b = a.Split('/');
                                int date1 = Convert.ToInt32(b[0]);
                                int month1 = Convert.ToInt32(b[1]);
                                int year1 = Convert.ToInt32(b[2]);
                                a = Outtime;
                                b = a.Split(':');
                                int hour1 = Convert.ToInt32(b[0]);
                                int min1 = Convert.ToInt32(b[1]);
                                int sec1 = Convert.ToInt32(b[2]);
                                DateTime locatOutdate = new DateTime(year1, month1, date1, hour1, min1, sec1);
                                DateTime GraceDate = locatOutdate;//.AddMinutes(GraceTimes);
                                DateTime locatOutdates = GraceDate;
                                TimeSpan time = locatOutdates.Subtract(locatIndate.AddMinutes(GraceTimes));
                                // DateTime GraceTime=Convert.ToDateTime(time)//.AddMinutes(GraceTimes);
                                int hh = time.Hours;
                                int mm = time.Minutes;
                                int days = time.Days;
                                int sec2 = time.Seconds;
                                string chkdate = " Day ";
                                string chkhour = " Hour And ";
                                string chkMin = " Minutes";
                                if (days == 0)
                                {
                                    if (hh > 1)
                                        chkhour = " Hours And";
                                    Result = hh + chkhour + mm + " Minutes";
                                    tothour = tothour + hh;
                                    totmin = totmin + mm;
                                }
                                else
                                {
                                    if (days > 1)
                                        chkdate = " Days ";
                                    if (hh > 1)
                                        chkhour = " Hours And ";
                                    if (mm > 1)
                                        chkMin = " Minutes";


                                    Result = days + chkdate + hh + chkhour + mm + chkMin;
                                    totday = totday + days;
                                    tothour = tothour + hh;
                                    totmin = totmin + mm;
                                }
                                //if(GraceTimes > 0)
                                //{
                                //    DateTime Currdate=DateTime.Now;
                                //    if (Currdate <= GraceDate) //if (GraceDate >= Currdate)
                                //       totday = days;
                                //    else if (days == 0)
                                //        totday = totday + 1;
                                //    else if (Currdate >= GraceDate)
                                //        totday = days+1;
                                //    else
                                //        totday = days;
                                //  }

                                //else
                                //{
                                if (totmin > 60)
                                {
                                    tothour = tothour + 1;
                                    totmin = totmin - 60;
                                }

                                if (tothour > 24)
                                {
                                    totday = totday + 1;
                                    tothour = tothour - 24;
                                }
                                if (tothour > 1)
                                {
                                    totday = totday + 1;
                                }
                                else if (totmin < 1 && tothour == 0 && sec2 >= 1)
                                {
                                    totday = totday + 1;
                                }
                                else if (days == 0 && tothour <= 0)
                                {
                                    totday = totday + 1;
                                }
                                else if (days == 0 && totmin == 0)
                                {
                                    if (totday >= 1)
                                        totday = totday - 1;
                                }

                                //  }
                                totday = lstHeader[i].NoofBedDays;
                                //bedamount += totday * lstHeader[i].HIS_M_Category_Rate;
                                bedamount += lstHeader[i].BedAmount;
                             
                                if (lstHeader[i].BedComments != "")
                                {
                                    com_no += 1;
                                    BedComments += com_no + ". " + lstHeader[i].BedComments + "<br/>";
                                }
                            }
                                IPStatementView iPStatementView = new IPStatementView();
                                iPStatementView.PARTICULARS = "Bed Service";
                                iPStatementView.DATE = In_date;
                                if (IsSelfPatient)
                                {
                                    iPStatementView.DEBITAMOUNT = 0;
                                    iPStatementView.CREDITAMOUNT = bedamount;
                                }
                                else
                                {
                                    iPStatementView.DEBITAMOUNT = bedamount;
                                    iPStatementView.CREDITAMOUNT = 0;
                                }
                                iPStatementView.AdmitID = Convert.ToInt32(AdmitID);
                                iPStatementView.PatientID = PatID;
                                iPStatementView.OrderID = 0;
                                iPStatementView.BedComments = BedComments;
                                lstServiceWise.Add(iPStatementView);
                                iPStatementView.HIS_Autobed = true;
                        }
                    }
                    else
                    {
                        lstHeader = _orderRepo.GetIPStatementNoBedDetails(PatID, AdmitID, HospitalId);
                        if (lstHeader.Count > 0)
                        {
                            decimal creditamount = 0;
                            string BedComments = "";
                            int com_no = 0;
                            for (int i = 0; i < lstHeader.Count; i++)
                            {
                                int tothour = 0;
                                int totmin = 0;
                                int totday = 0;
                                int GraceTimes = 0;
                                GraceTimes = Convert.ToInt32(lstHeader[i].GraceTime.ToString());
                                Intime = lstHeader[i].HIS_IP_BED_INTIME.ToString();
                                string Outtime = lstHeader[i].HIS_IP_BED_OUT_TIME.ToString();
                                In_date = lstHeader[i].INDATE;
                                string Out_date = lstHeader[i].OUTDATE;
                                string a;
                                string[] b;
                                a = In_date;
                                b = a.Split('/');
                                int date = Convert.ToInt32(b[0]);
                                int month = Convert.ToInt32(b[1]);
                                int year = Convert.ToInt32(b[2]);
                                a = Intime;
                                b = a.Split(':');
                                int hour = Convert.ToInt32(b[0]);
                                int min = Convert.ToInt32(b[1]);
                                int sec = Convert.ToInt32(b[2]);
                                DateTime locatIndate = new DateTime(year, month, date, hour, min, sec);
                                if (Out_date == "" || Out_date == "01/01/1900" || Out_date == null)
                                {
                                    Out_date = DateTime.Now.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                                    Outtime = DateTime.Now.ToString("HH:mm:ss");
                                }
                                a = Out_date;
                                b = a.Split('/');
                                int date1 = Convert.ToInt32(b[0]);
                                int month1 = Convert.ToInt32(b[1]);
                                int year1 = Convert.ToInt32(b[2]);
                                a = Outtime;
                                b = a.Split(':');
                                int hour1 = Convert.ToInt32(b[0]);
                                int min1 = Convert.ToInt32(b[1]);
                                int sec1 = Convert.ToInt32(b[2]);
                                DateTime locatOutdate = new DateTime(year1, month1, date1, hour1, min1, sec1);
                                DateTime GraceDate = locatOutdate;
                                DateTime locatOutdates = GraceDate;
                                TimeSpan time = locatOutdates.Subtract(locatIndate.AddMinutes(GraceTimes));
                                int hh = time.Hours;
                                int mm = time.Minutes;
                                int days = time.Days;
                                int sec2 = time.Seconds;
                                string chkdate = " Day ";
                                string chkhour = " Hour And ";
                                string chkMin = " Minutes";
                                if (days == 0)
                                {
                                    if (hh > 1)
                                        chkhour = " Hours And";
                                    Result = hh + chkhour + mm + " Minutes";
                                    tothour = tothour + hh;
                                    totmin = totmin + mm;
                                }
                                else
                                {
                                    if (days > 1)
                                        chkdate = " Days ";
                                    if (hh > 1)
                                        chkhour = " Hours And ";
                                    if (mm > 1)
                                        chkMin = " Minutes";


                                    Result = days + chkdate + hh + chkhour + mm + chkMin;
                                    totday = totday + days;
                                    tothour = tothour + hh;
                                    totmin = totmin + mm;
                                }
                                if (totmin > 60)
                                {
                                    tothour = tothour + 1;
                                    totmin = totmin - 60;
                                }

                                if (tothour > 24)
                                {
                                    totday = totday + 1;
                                    tothour = tothour - 24;
                                }
                                if (tothour > 1)
                                {
                                    totday = totday + 1;
                                }
                                else if (totmin >= 1)
                                {
                                    totday = totday + 1;
                                }

                                else if (totmin < 1 && tothour == 0 && sec2 >= 1)
                                {
                                    totday = totday + 1;
                                }
                                else if (tothour == 0 && totday == 0)//Tcno554 to add today = 1 if bed added and screen loaded within 1 min
                                {
                                    totday = totday + 1;
                                }

                                bedamount += totday * lstHeader[i].HIS_M_Category_Rate;
                                if (lstHeader[i].BedComments != "")
                                {
                                    com_no += 1;
                                    BedComments += com_no + ". " + lstHeader[i].BedComments + "<br/>";
                                }
                            }
                            IPStatementView iPStatementView = new IPStatementView();
                            iPStatementView.PARTICULARS = "Bed Service";
                            iPStatementView.DATE = In_date;
                            if (IsSelfPatient)
                            {
                                iPStatementView.DEBITAMOUNT = 0;
                                iPStatementView.CREDITAMOUNT = bedamount;
                            }
                            else
                            {
                                iPStatementView.DEBITAMOUNT = bedamount;
                                iPStatementView.CREDITAMOUNT = 0;
                            }
                            iPStatementView.AdmitID = Convert.ToInt32(AdmitID);
                            iPStatementView.PatientID = PatID;
                            iPStatementView.OrderID = 0;
                            iPStatementView.BedComments = BedComments;
                            lstServiceWise.Add(iPStatementView);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstServiceWise);
        }
        [HttpGet]
        public async Task<JsonResult> GetIPStatementServiceWiseDetail(string PatID, long AdmitID, long ServiceID, string Particular, bool IsAutobed)
        {
            List<IPStatementView> lstResult = new List<IPStatementView>();
            List<BedDetailsView> lstHeader = new List<BedDetailsView>();
            List<IPBedResolveDetails> lstBedResolve = new List<IPBedResolveDetails>();
            List<AdmissionInfo> lstadmitDetails = new List<AdmissionInfo>();
            string Result = "";
            string Intime = "";
            string In_date = "";
            string Out_date = "";
            decimal bedamount = 0;
            bool IsSelfPatient = true;

            try
            {
                long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstadmitDetails = _bedMasterRepo.GetAdmissionDtlByID(Convert.ToInt32(AdmitID), HospitalId);
                PatientResponse testDetail = _eVitalRxRepo.GetPHARMTestNameByHospitalId(HospitalId);
                if (lstadmitDetails.Count > 0)
                {
                    if (lstadmitDetails[0].HIS_IsCompany || lstadmitDetails[0].HIS_Insuranceactive)
                    {
                        IsSelfPatient = false;
                    }
                }
                if (Particular == "Bed Service")
                {
                    lstBedResolve = _bedMasterRepo.GetIPBedResolveByMovement(Convert.ToInt32(AdmitID), HospitalId);
                    if (lstBedResolve.Count > 0)
                    {
                        if (IsAutobed == true)
                        {
                            for (int a = 0; a < lstBedResolve.Count; a++)
                            {
                                In_date = lstBedResolve[a].HIS_IP_BED_INDATE;
                                Out_date = lstBedResolve[a].HIS_IP_BED_OUTDATE;

                                IPStatementView iPStatementView = new IPStatementView();
                                iPStatementView.SNO = a + 1;
                                iPStatementView.TestName = lstBedResolve[a].HIS_M_BEDDESC + " Charges From " + In_date + " To " + Out_date + "";
                                iPStatementView.DATE = In_date;
                                if (IsSelfPatient)
                                {
                                    iPStatementView.DEBITAMOUNT = 0;
                                    iPStatementView.CREDITAMOUNT = lstBedResolve[a].HIS_IP_BED_AMOUNT;
                                }
                                else
                                {
                                    iPStatementView.DEBITAMOUNT = lstBedResolve[a].HIS_IP_BED_AMOUNT;
                                    iPStatementView.CREDITAMOUNT = 0;
                                }
                                iPStatementView.AdmitID = Convert.ToInt32(AdmitID);
                                iPStatementView.PatientID = PatID;
                                iPStatementView.OrderID = 0;
                                lstResult.Add(iPStatementView);
                            }
                        }
                        else
                        {

                        }
                        
                    }
                    else {
                        if(IsAutobed==true)
                        {
                            lstHeader = _orderRepo.GetIPStatementBedDetails(PatID, AdmitID, HospitalId);
                            if (lstHeader.Count > 0)
                            {
                                for (int i = 0; i < lstHeader.Count; i++)
                                {
                                    int tothour = 0;
                                    int totmin = 0;
                                    int totday = 0;
                                    int GraceTimes = 0;

                                    GraceTimes = Convert.ToInt32(lstHeader[i].GraceTime.ToString());
                                    Intime = lstHeader[i].HIS_IP_BED_INTIME.ToString();
                                    string Outtime = lstHeader[i].HIS_IP_BED_OUT_TIME.ToString();
                                    In_date = lstHeader[i].INDATE;
                                    Out_date = lstHeader[i].OUTDATE;
                                    string a;
                                    string[] b;
                                    a = In_date;
                                    b = a.Split('/');
                                    int date = Convert.ToInt32(b[0]);
                                    int month = Convert.ToInt32(b[1]);
                                    int year = Convert.ToInt32(b[2]);
                                    a = Intime;
                                    b = a.Split(':');
                                    int hour = Convert.ToInt32(b[0]);
                                    int min = Convert.ToInt32(b[1]);
                                    int sec = Convert.ToInt32(b[2]);
                                    DateTime locatIndate = new DateTime(year, month, date, hour, min, sec);
                                    if (Out_date == "" || Out_date == "01/01/1900" || Out_date == null)
                                    {
                                        Out_date = DateTime.Now.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                                        Outtime = DateTime.Now.ToString("HH:mm:ss");
                                    }
                                    a = Out_date;
                                    b = a.Split('/');
                                    int date1 = Convert.ToInt32(b[0]);
                                    int month1 = Convert.ToInt32(b[1]);
                                    int year1 = Convert.ToInt32(b[2]);
                                    a = Outtime;
                                    b = a.Split(':');
                                    int hour1 = Convert.ToInt32(b[0]);
                                    int min1 = Convert.ToInt32(b[1]);
                                    int sec1 = Convert.ToInt32(b[2]);
                                    DateTime locatOutdate = new DateTime(year1, month1, date1, hour1, min1, sec1);
                                    DateTime GraceDate = locatOutdate;
                                    DateTime locatOutdates = GraceDate;
                                    TimeSpan time = locatOutdates.Subtract(locatIndate.AddMinutes(GraceTimes));
                                    int hh = time.Hours;
                                    int mm = time.Minutes;
                                    int days = time.Days;
                                    int sec2 = time.Seconds;
                                    string chkdate = " Day ";
                                    string chkhour = " Hour And ";
                                    string chkMin = " Minutes";
                                    if (days == 0)
                                    {
                                        if (hh > 1)
                                            chkhour = " Hours And";
                                        Result = hh + chkhour + mm + " Minutes";
                                        tothour = tothour + hh;
                                        totmin = totmin + mm;
                                    }
                                    else
                                    {
                                        if (days > 1)
                                            chkdate = " Days ";
                                        if (hh > 1)
                                            chkhour = " Hours And ";
                                        if (mm > 1)
                                            chkMin = " Minutes";


                                        Result = days + chkdate + hh + chkhour + mm + chkMin;
                                        totday = totday + days;
                                        tothour = tothour + hh;
                                        totmin = totmin + mm;
                                    }
                                    //if (GraceTimes > 0)
                                    //{
                                    //    DateTime Currdate = DateTime.Now;
                                    //    if (Currdate <= GraceDate)
                                    //        totday = days;
                                    //    else if (days == 0)
                                    //        totday = totday + 1;
                                    //     else
                                    //        totday = totday + 1;
                                    //}
                                    //else
                                    //{
                                    if (totmin > 60)
                                    {
                                        tothour = tothour + 1;
                                        totmin = totmin - 60;
                                    }

                                    if (tothour > 24)
                                    {
                                        totday = totday + 1;
                                        tothour = tothour - 24;
                                    }
                                    if (tothour > 1)
                                    {
                                        totday = totday + 1;
                                    }
                                    else if (totmin >= 1 && tothour == 0)
                                    {
                                        totday = totday + 1;
                                    }

                                    else if (totmin < 1 && tothour == 0 && sec2 >= 1)
                                    {
                                        totday = totday + 1;
                                    }
                                    else if (days == 0 && tothour <= 0)
                                    {
                                        totday = totday + 1;
                                    }
                                    totday = lstHeader[i].NoofBedDays;
                                    //bedamount += totday * lstHeader[i].HIS_M_Category_Rate;
                                    bedamount = lstHeader[i].BedAmount;
                                    IPStatementView iPStatementView = new IPStatementView();
                                    iPStatementView.SNO = i + 1;
                                    iPStatementView.TestName = lstHeader[i].HIS_IP_BEDID + " Charges From " + In_date + " To " + Out_date + "";
                                    iPStatementView.DATE = In_date;

                                    if (IsSelfPatient)
                                    {
                                        iPStatementView.DEBITAMOUNT = 0;
                                        iPStatementView.CREDITAMOUNT = bedamount;
                                    }
                                    else
                                    {
                                        iPStatementView.DEBITAMOUNT = bedamount;
                                        iPStatementView.CREDITAMOUNT = 0;
                                    }

                                    iPStatementView.AdmitID = Convert.ToInt32(AdmitID);
                                    iPStatementView.PatientID = PatID;
                                    iPStatementView.OrderID = 0;
                                    lstResult.Add(iPStatementView);
                                }
                            }
                        }
                        else
                        {

                        }                 
                    }
                }
                else if (Particular == "Advances")
                {
                    lstResult = _orderRepo.GetIPStatementAdvance(PatID, AdmitID, HospitalId);
                }
                else if (_eVitalRxRepo.ValidateEvitalRxIntegrationEnabled(0, PatID))
                {
                    PatientOrderResponse? orderDetail = await _eVitalRxRepo.GetAllOrdersByPatient(PatID);
                    if (orderDetail.Results.Count > 0)
                    {
                        if (orderDetail != null && orderDetail.Results != null)
                        {
                            for (int i = 0; i < orderDetail.Results.Count; i++)
                            {
                                IPStatementView iPStatementView = new IPStatementView();
                                iPStatementView.SNO = i + 1;
                                iPStatementView.TestName = testDetail.TestName + " (Bill No: " + orderDetail.Results[i].Bill_no + ")";
                                iPStatementView.DATE = orderDetail.Results[i].Created_date;
                                if (IsSelfPatient)
                                {
                                    iPStatementView.DEBITAMOUNT = 0;
                                    iPStatementView.CREDITAMOUNT = orderDetail.Results[i].Amount;
                                }
                                else
                                {
                                    iPStatementView.DEBITAMOUNT = orderDetail.Results[i].Amount;
                                    iPStatementView.CREDITAMOUNT = 0;
                                }
                                iPStatementView.AdmitID = Convert.ToInt32(AdmitID);
                                iPStatementView.PatientID = PatID;
                                iPStatementView.OrderID = 0;
                                lstResult.Add(iPStatementView);
                            }
                        }
                    }
                    if (ServiceID != 0)
                    {
                        lstResult = _orderRepo.GetIPStatementDiffServicewiseView(PatID, AdmitID, HospitalId, ServiceID);
                    }
                    if (ServiceID != 0)
                    {
                        lstResult = _orderRepo.GetIPStatementDiffServicewiseView(PatID, AdmitID, HospitalId, ServiceID);
                    }
                }
                else
                {
                    lstResult = _orderRepo.GetIPStatementDiffServicewiseView(PatID, AdmitID, HospitalId, ServiceID);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpGet]
        public async Task<JsonResult> GetIPStatementConsolidatePrint(string PatID, long AdmitID, bool IsAutobed, string PatientType)
        {
            string PrintResult = "";
            StringBuilder sb = new StringBuilder();
            List<MyPatient> lstresult = new List<MyPatient>();
            List<HospitalMaster> lstHospital = new List<HospitalMaster>();
            List<IPStatementView> lstStatement = new List<IPStatementView>();
            List<BedDetailsView> lstHeader = new List<BedDetailsView>();
            List<IPStatementView> lstResults = new List<IPStatementView>();
            List<AdmissionInfo> lstadmitDetails = new List<AdmissionInfo>();
            List<IPBedResolveDetails> lstBedResolve = new List<IPBedResolveDetails>();
            string Result = "";
            string Intime = "";
            string In_date = "";
            string Out_date = "";
            decimal TotalDebitAmt = 0;
            decimal TotalCreditAmt = 0;
            decimal TotalAdvanceAmt = 0;
            string html = "";
            string[] BedParticular = { };
            bool IsSelfPatient = true;
            decimal bedamount = 0;         
            try
            {
                List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
                long ClinicID = logins[0].ClinicID;
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstHospital = _hospitalRepo.GetClinicByClinicID(ClinicID);
                lstresult = _orderRepo.GetStatementPatientlist(PatID, HospitalID, AdmitID);
                lstStatement = _orderRepo.GetIPStatementConsolidateView(PatID, AdmitID, HospitalID);
                lstadmitDetails = _bedMasterRepo.GetAdmissionDtlByID(Convert.ToInt32(AdmitID), HospitalID);
                PatientResponse testDetail = _eVitalRxRepo.GetPHARMTestNameByHospitalId(HospitalID);

                if (_eVitalRxRepo.ValidateEvitalRxIntegrationEnabled(0, PatID))
                {
                    PatientOrderResponse? orderDetail = await _eVitalRxRepo.GetAllOrdersByPatient(PatID);
                    if (orderDetail.Results.Count > 0)
                    {
                        if (orderDetail != null && orderDetail.Results != null)
                        {
                            for (int i = 0; i < orderDetail.Results.Count; i++)
                            {
                                IPStatementView iPStatementView = new IPStatementView();
                                iPStatementView.PARTICULARS = testDetail.TestName;
                                iPStatementView.DATE = orderDetail.Results[i].Created_date;
                                iPStatementView.DEBITAMOUNT = 0;
                                iPStatementView.CREDITAMOUNT = orderDetail.Results[i].Amount;
                                iPStatementView.AdmitID = Convert.ToInt32(AdmitID);
                                iPStatementView.PatientID = PatID;
                                iPStatementView.BillNumber = "Bill No: " + orderDetail.Results[i].Bill_no;
                                iPStatementView.PharmacyType = "EVitalRx";
                                lstStatement.Add(iPStatementView);
                            }
                        }
                    }
                }
                if (lstadmitDetails[0].HIS_Insuranceactive == true)
                {
                    IsAutobed = true;
                }
              
                if (IsAutobed == true)
                {
                    lstBedResolve = _bedMasterRepo.GetIPBedResolveByMovement(Convert.ToInt32(AdmitID), HospitalID);
                    if (lstBedResolve.Count > 0)
                    {
                        if (IsAutobed == true)
                        {
                            BedParticular = new string[lstBedResolve.Count];
                            for (int a = 0; a < lstBedResolve.Count; a++)
                            {
                                In_date = lstBedResolve[a].HIS_IP_BED_INDATE;
                                Out_date = lstBedResolve[a].HIS_IP_BED_OUTDATE;
                                
                                IPStatementView iPStatementView = new IPStatementView();
                                iPStatementView.SNO = a + 1;
                                //iPStatementView.TestName =lstBedResolve[a].HIS_M_BEDDESC + " Charges From " + In_date + " To " + Out_date + "";
                                iPStatementView.PARTICULARS ="Bed :"+lstBedResolve[a].HIS_M_BEDDESC + " Charges From " + In_date + " To " + Out_date + "";
                                iPStatementView.DATE = In_date;
                                if (IsSelfPatient)
                                {
                                    iPStatementView.DEBITAMOUNT = 0;
                                    iPStatementView.CREDITAMOUNT = lstBedResolve[a].HIS_IP_BED_AMOUNT;
                                }
                                else
                                {
                                    iPStatementView.DEBITAMOUNT = lstBedResolve[a].HIS_IP_BED_AMOUNT;
                                    iPStatementView.CREDITAMOUNT = 0;
                                }
                                iPStatementView.AdmitID = Convert.ToInt32(AdmitID);
                                iPStatementView.PatientID = PatID;
                                iPStatementView.OrderID = 0;
                                lstStatement.Add(iPStatementView);
                                BedParticular[a] = "Bed :" + lstBedResolve[a].HIS_M_BEDDESC + " Charges From " + In_date + " To " + Out_date + "";
                            }
                        }
                        else
                        {

                        }
                    }
                    else
                    {
                        lstHeader = _orderRepo.GetIPStatementBedDetails(PatID, AdmitID, HospitalID);
                        if (lstHeader.Count > 0)
                        {
                            BedParticular = new string[lstHeader.Count];
                            for (int i = 0; i < lstHeader.Count; i++)
                            {
                                int tothour = 0;
                                int totmin = 0;
                                int totday = 0;
                                int GraceTimes = 0;

                                GraceTimes = Convert.ToInt32(lstHeader[i].GraceTime.ToString());
                                Intime = lstHeader[i].HIS_IP_BED_INTIME.ToString();
                                string Outtime = lstHeader[i].HIS_IP_BED_OUT_TIME.ToString();
                                In_date = lstHeader[i].INDATE;
                                Out_date = lstHeader[i].OUTDATE;
                                string a;
                                string[] b;
                                a = In_date;
                                b = a.Split('/');
                                int date = Convert.ToInt32(b[0]);
                                int month = Convert.ToInt32(b[1]);
                                int year = Convert.ToInt32(b[2]);
                                a = Intime;
                                b = a.Split(':');
                                int hour = Convert.ToInt32(b[0]);
                                int min = Convert.ToInt32(b[1]);
                                int sec = Convert.ToInt32(b[2]);
                                DateTime locatIndate = new DateTime(year, month, date, hour, min, sec);
                                if (Out_date == "" || Out_date == "01/01/1900" || Out_date == null)
                                {
                                    Out_date = DateTime.Now.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                                    Outtime = DateTime.Now.ToString("HH:mm:ss");
                                }
                                a = Out_date;
                                b = a.Split('/');
                                int date1 = Convert.ToInt32(b[0]);
                                int month1 = Convert.ToInt32(b[1]);
                                int year1 = Convert.ToInt32(b[2]);
                                a = Outtime;
                                b = a.Split(':');
                                int hour1 = Convert.ToInt32(b[0]);
                                int min1 = Convert.ToInt32(b[1]);
                                int sec1 = Convert.ToInt32(b[2]);
                                DateTime locatOutdate = new DateTime(year1, month1, date1, hour1, min1, sec1);
                                DateTime GraceDate = locatOutdate;
                                DateTime locatOutdates = GraceDate;
                                TimeSpan time = locatOutdate.Subtract(locatIndate.AddMinutes(GraceTimes));

                                int hh = time.Hours;
                                int mm = time.Minutes;
                                int days = time.Days;
                                int sec2 = time.Seconds;
                                string chkdate = " Day ";
                                string chkhour = " Hour And ";
                                string chkMin = " Minutes";
                                if (days == 0)
                                {
                                    if (hh > 1)
                                        chkhour = " Hours And";
                                    Result = hh + chkhour + mm + " Minutes";
                                    tothour = tothour + hh;
                                    totmin = totmin + mm;
                                }
                                else
                                {
                                    if (days > 1)
                                        chkdate = " Days ";
                                    if (hh > 1)
                                        chkhour = " Hours And ";
                                    if (mm > 1)
                                        chkMin = " Minutes";


                                    Result = days + chkdate + hh + chkhour + mm + chkMin;
                                    totday = totday + days;
                                    tothour = tothour + hh;
                                    totmin = totmin + mm;
                                }
                                if (totmin > 60)
                                {
                                    tothour = tothour + 1;
                                    totmin = totmin - 60;
                                }

                                if (tothour > 24)
                                {
                                    totday = totday + 1;
                                    tothour = tothour - 24;
                                }
                                if (tothour > 1)
                                {
                                    totday = totday + 1;
                                }
                                else if (totmin >= 1 && tothour == 0)
                                {
                                    totday = totday + 1;
                                }

                                else if (totmin < 1 && tothour == 0 && sec2 >= 1)
                                {
                                    totday = totday + 1;
                                }
                                else if (days == 0 && tothour <= 0)
                                {
                                    totday = totday + 1;
                                }
                                else if (tothour == 0 && totday == 0)//Tcno554 to add today = 1 if bed added and screen loaded within 1 min
                                {
                                    totday = totday + 1;
                                }
                                IPStatementView iPStatementView = new IPStatementView();
                                if (lstStatement.Count > 0)
                                {
                                    iPStatementView.SNO = lstStatement.Count + 1;
                                    iPStatementView.OrderID = lstStatement[0].OrderID;
                                }
                                else
                                {
                                    iPStatementView.SNO = 1;
                                    iPStatementView.OrderID = 0;
                                }
                                totday = lstHeader[i].NoofBedDays;
                                bedamount = lstHeader[i].BedAmount;
                                iPStatementView.PARTICULARS = lstHeader[i].HIS_IP_BEDID + " Charges from " + In_date + " To " + Out_date + "";
                                iPStatementView.DATE = In_date;
                                iPStatementView.DEBITAMOUNT = 0;
                                iPStatementView.CREDITAMOUNT = bedamount;
                                iPStatementView.AdmitID = Convert.ToInt32(AdmitID);
                                iPStatementView.PatientID = PatID;
                                //iPStatementView.OrderID = lstStatement[0].OrderID;

                                iPStatementView.CREDITAMOUNT = decimal.Round(iPStatementView.CREDITAMOUNT, 2, MidpointRounding.AwayFromZero);

                                iPStatementView.CREDITAMOUNT = Math.Round(iPStatementView.CREDITAMOUNT, 2);
                                lstStatement.Add(iPStatementView);
                                BedParticular[i] = lstHeader[i].HIS_IP_BEDID + " Charges from " + In_date + " To " + Out_date + "";
                            }
                        }
                    }                  
                }
                var imageString = "";

                if (lstHospital[0].HospitalLogo != null)
                {
                    imageString = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(lstHospital[0].HospitalLogo));
                }
                sb.Append("<table style='width:95%;'");
                sb.Append("<tr>");
                sb.Append("<td style = 'width:65%'>");
                sb.Append("<table ");
                sb.Append("<tr>");
                sb.Append("<td style='text-align:left;font-size:20px;'>" + lstHospital[0].ClinicName + "</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='text-align:left;font-size:12px;'>" + lstHospital[0].ClinicAddress + "</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='text-align:left;font-size:12px;'>" + lstHospital[0].ClinicAddress1 + "</td>");
                sb.Append("</tr>");
                sb.Append("</table>");
                sb.Append("</td>");
                sb.Append("<td style = 'width:15%;' >");
                sb.Append("<table ");
                sb.Append("<tr>");
                sb.Append("<td style='text-align:right;font-size:12px;'>Phone:" + lstHospital[0].ClinicMobileNo + "</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='text-align:right;font-size:12px;'>Email:" + lstHospital[0].EmailAddress + "</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='text-align:right;font-size:12px;'>Website:" + lstHospital[0].HospitalWebsite1 + "</td>");
                sb.Append("</tr>");
                sb.Append("</table>");
                sb.Append("</td>");
                sb.Append("<td style = 'width:20%'>");
                sb.Append("<table ");
                sb.Append("<tr>");
                sb.Append("<td  style='border-left-color: white;border-right-color: white;border-top-color: white;'><img src='" + imageString + "' width='90%' style='margin-left: 25px;'></td>");
                sb.Append("</tr>");
                sb.Append("</table>");
                sb.Append("</td>");
                sb.Append("</tr>");
                sb.Append("  <tr>");
                sb.Append(" <td colspan='3' style='font-weight: bold;border-top: solid 1px black;'></td>");
                sb.Append("  </tr>");
                sb.Append("</table>");

                if (lstresult.Count > 0)
                {
                    #region table1

                    sb.Append("   <table style='float:left;font-size:10px;width:50%;' class='OrederReprint'>");
                    sb.Append(" <tr><td>UHID No</td>");
                    sb.Append("    <td>:</td>");
                    sb.Append(" <td style='font-size:10px;'>" + lstresult[0].PatientID + "</td> </tr>");
                    sb.Append(" <tr><td>Patient Name</td> ");
                    sb.Append("    <td>:</td>");
                    sb.Append(" <td style='font-size:10px;'>" + lstresult[0].FirstName + "</td> </tr>");
                    sb.Append("      <td>Age  </td>");
                    sb.Append("      <td>:</td>");
                    sb.Append("     <td style='font-size:10px;'>" + lstresult[0].Age + "</td>");
                    sb.Append(" </tr>  <tr>");
                    sb.Append("      <td>Gender  </td>");
                    sb.Append("      <td>:</td>");
                    sb.Append("     <td style='font-size:10px;'>" + lstresult[0].Gender + " </td>");
                    sb.Append("  </tr>");
                    sb.Append("  <tr>");
                    sb.Append("      <td>Cell No  </td>");
                    sb.Append("      <td>:</td>");
                    sb.Append("     <td style='font-size:10px;'>" + lstresult[0].MobileNumber + " </td>");
                    sb.Append("  </tr>");

                    sb.Append(" </table>");
                    #endregion

                    #region table2
                    string AdmissionID = lstresult[0].AdmissionID;
                    if (string.IsNullOrWhiteSpace(AdmissionID))
                    {
                        AdmissionID = lstresult[0].HIS_Pat_AdmissionID;
                    }
                    string font1 = "\"Bar-Code 39\"";
                    sb.Append("   <table style='float: right;font-size:10px;width:50%;' class='OrederReprint'>");
                    sb.Append("       <tr>");
                    sb.Append("        <td colspan='3' style='font: bold; margin-top:-20px; font-size: 16px;font-family:" + font1 + ";'>*" + lstresult[0].PatientID + "*</td> "); //+ ds.Tables[0].Rows[0]["Lis_Patient_Id"].ToString() +
                    sb.Append("    </tr>");
                    sb.Append("       <tr>");
                    sb.Append("         <td>Admit ID</td>");
                    sb.Append("        <td>:</td>");
                    sb.Append("        <td style='font-size:10px;'>" + AdmissionID + " </td>");
                    sb.Append("    </tr>");
                    sb.Append("     <tr>");
                    sb.Append("        <td>Bill Date </td>");
                    sb.Append("       <td>:</td>");
                    sb.Append("     <td style='font-size:10px;'>" + lstresult[0].BillDate + "</td>");
                    sb.Append("   </tr>");
                    sb.Append("   <tr>");
                    sb.Append("    <td>Consultant Name</td>");
                    sb.Append("    <td>:</td>");
                    sb.Append("   <td style='font-size:10px;'>" + lstresult[0].DoctorName + "</td>");
                    sb.Append("  </tr>");
                    sb.Append("</table>");
                    #endregion
                }



                sb.Append("<table style='width:95%' class='OrederReprint'>");
                sb.Append("<tr>");
                sb.Append("<td colspan='8' style='border-top:1px solid black'></td>");
                sb.Append("</tr>");

                sb.Append("<tr>");
                sb.Append("<td style='font-size:12px;width:2%;'>SNO</td>");
                sb.Append("<td style='font-size:12px;width:6%;text-align: center;' >DATE</td>");
                sb.Append("<td style='font-size:12px;width:32%;text-align: center;' >PARTICULARS</td>");
                //sb.Append("<td style='font-size:12px;width:14%;text-align: right;' >AMOUNT</td>");
                if (PatientType == "Insurance")
                {
                    sb.Append("<td style='font-size:12px;width:14%;text-align: right;' >INSURANCE AMT</td>");
                }
                if (PatientType == "Company")
                {
                    sb.Append("<td style='font-size:12px;width:14%;text-align: right;' >COMPANY AMT</td>");
                }
                sb.Append("<td style='font-size:12px;width:14%;text-align: right;' >PATIENT AMT</td>");
                sb.Append("<td style='font-size:12px;width:17%;text-align: right;' >ADVANCE AMT</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append(" <td colspan='8' style='border-top:1px solid black'></td>");
                sb.Append("</tr>");
                sb.Append("</table>");
                //sb.Append("<tbody>");
                int SNO = 0;
                int BedSNO = 0;
                bool bedchargehdr = false;
                bool exitLoop = false;
                for (int i = 0; i < lstStatement.Count; i++)
                {
                    lstResults = _orderRepo.GetIPStatementConsolidateDetail(PatID, AdmitID, HospitalID, lstStatement[i].OrderID);
                    //if (lstResults.Count > 0 || lstResults.Count == 0)
                    //{
                    if (lstStatement[i].PARTICULARS.Contains("Advance"))
                    {
                        if (i == 0 || (!lstStatement[i - 1].PARTICULARS.Contains("Advance")))
                        {
                            SNO = 0;
                            html += "<table style='width:95%' class='OrederReprint'>";
                            html += "<tr  >";
                            html += "<td>";
                            html += "<table style='width:100%;'>";
                            html += "<tr>";
                            html += "<td style='font-size:14px;width:90%;'><u>Advances</u></td> ";
                            html += "</tr>";
                            html += "</table>";
                            html += "</td>";
                            html += "</tr>";
                            html += "</table>";
                        }
                    }
                    else if (!string.IsNullOrEmpty(lstStatement[i].PharmacyType))
                    {
                        SNO = 0;
                        html += "<table style='width:95%' class='OrederReprint'>";
                        html += "<tr  >";
                        html += "<td>";
                        html += "<table style='width:100%;'>";
                        html += "<tr>";
                        html += "<td style='font-size:14px;width:90%;'><u>" + lstStatement[i].BillNumber + "</u></td> ";
                        html += "</tr>";
                        html += "</table>";
                        html += "</td>";
                        html += "</tr>";
                        html += "</table>";
                    }
                    else
                    {
                        SNO = 0;
                        html += "<table style='width:95%' class='OrederReprint'>";
                        html += "<tr  >";
                        html += "<td>";
                        html += "<table style='width:100%;'>";
                        html += "<tr>";
                        //if (lstStatement[i].PARTICULARS == BedParticular)
                        //    html += "<td style='font-size:14px;width:90%;'><u>Bed Charges</u></td> ";
                        //else
                        //    html += "<td style='font-size:14px;width:90%;'><u>" + lstStatement[i].PARTICULARS + "</u></td> ";
                        if (lstStatement[i].PARTICULARS.Contains("Bed") && bedchargehdr == false)
                        {
                            for (int j = 0; j < BedParticular.Length; j++)
                            {
                                if (lstStatement[i].PARTICULARS == BedParticular[j].ToString())
                                {
                                    bedchargehdr = true;
                                    exitLoop = true;
                                    html += "<td style='font-size:14px;width:90%;'><u>Bed Charges</u></td> ";
                                    break;
                                }
                            }
                        }
                        if (!exitLoop)
                        {
                            exitLoop = false;
                            html += "<td style='font-size:14px;width:90%;'><u>" + lstStatement[i].PARTICULARS + "</u></td> ";
                        }
                        html += "</tr>";
                        html += "</table>";
                        html += "</td>";
                        html += "</tr>";
                        html += "</table>";
                    }

                    html += "<table style='width:95%' class='OrederReprint'>";
                    if (lstStatement[i].PARTICULARS.Contains("Bed"))
                    {
                        for (int j = 0; j < BedParticular.Length; j++)
                        {
                            if (lstStatement[i].PARTICULARS == BedParticular[j].ToString())
                            {
                                BedSNO = BedSNO + 1;
                                html += "<tr style='height:1px'>";
                                html += "<td style='font-size:12px;width:2%;'>" + BedSNO + "</td> ";
                                html += "<td style='font-size:12px;width:6%;text-align: center;'>" + lstStatement[i].DATE + "</td> ";
                                html += "<td style='font-size:12px;width:32%;text-align: center;'>" + lstStatement[i].PARTICULARS + "</td> ";
                                //html += "<td style='font-size:12px;width:14%;text-align: right;'>" + lstStatement[i].CREDITAMOUNT.ToString("0.00") + "</td> ";
                                if (PatientType == "Insurance" || PatientType == "Company")
                                {
                                    html += "<td style='font-size:12px;width:14%;text-align: right;'>" + lstStatement[i].CREDITAMOUNT.ToString("0.00") + "</td> ";
                                    html += "<td style='font-size:12px;width:14%;text-align: right;'>0</td> ";
                                }

                                else
                                {
                                    html += "<td style='font-size:12px;width:14%;text-align: right;'>" + lstStatement[i].CREDITAMOUNT.ToString("0.00") + "</td> ";
                                }
                                html += "<td style='font-size:12px;width:17%;text-align: right;'>0</td> ";
                                html += "</tr>";
                                TotalCreditAmt = TotalCreditAmt + lstStatement[i].CREDITAMOUNT;
                                TotalDebitAmt = TotalDebitAmt + lstStatement[i].DEBITAMOUNT;
                                break;
                            }
                        }
                    }
                    else if (lstStatement[i].PARTICULARS.Contains("Advance"))
                    {
                        SNO = SNO + 1;
                        html += "<tr style='height:1px'>";
                        html += "<td style='font-size:12px;width:2%;'>" + SNO + "</td> ";
                        html += "<td style='font-size:12px;width:6%;text-align: center;'>" + lstStatement[i].DATE + "</td> ";
                        html += "<td style='font-size:12px;width:32%;text-align: center;'>" + lstStatement[i].PARTICULARS + "</td> ";
                        html += "<td style='font-size:12px;width:14%;text-align: right;'>" + lstStatement[i].ADVANCEAMOUNT + "</td> ";
                        if (PatientType == "Insurance" || PatientType == "Company")
                        {
                            html += "<td style='font-size:12px;width:14%;text-align: right;'>0</td> ";
                        }
                        html += "<td style='font-size:12px;width:14%;text-align: right;'>0</td> ";
                        html += "<td style='font-size:12px;width:17%;text-align: right;'>" + lstStatement[i].ADVANCEAMOUNT + "</td> ";
                        html += "</tr>";
                        TotalAdvanceAmt += lstStatement[i].ADVANCEAMOUNT;
                    }
                    else if (!string.IsNullOrEmpty(lstStatement[i].PharmacyType))
                    {
                        SNO = SNO + 1;
                        html += "<tr style='height:1px'>";
                        html += "<td style='font-size:12px;width:2%;'>" + SNO + "</td> ";
                        html += "<td style='font-size:12px;width:6%;text-align: center;'>" + lstStatement[i].DATE + "</td> ";
                        html += "<td style='font-size:12px;width:32%;text-align: center;'>" + lstStatement[i].PARTICULARS + "</td> ";
                        //html += "<td style='font-size:12px;width:14%;text-align: right;'>" + lstStatement[i].CREDITAMOUNT.ToString("0.00") + "</td> ";
                        if (PatientType == "Insurance" || PatientType == "Company")
                        {
                            if (PatientType == "Insurance" || PatientType == "Company")
                            {
                                html += "<td style='font-size:12px;width:14%;text-align: right;'>" + lstStatement[i].CREDITAMOUNT.ToString("0.00") + "</td> ";
                                html += "<td style='font-size:12px;width:14%;text-align: right;'>0</td> ";
                                lstStatement[i].DEBITAMOUNT = lstStatement[i].CREDITAMOUNT;
                                lstStatement[i].CREDITAMOUNT = 0;
                            }
                            else
                            {
                                html += "<td style='font-size:12px;width:14%;text-align: right;'>0</td> ";
                                html += "<td style='font-size:12px;width:14%;text-align: right;'>" + lstStatement[i].CREDITAMOUNT.ToString("0.00") + "</td> ";
                            }
                        }
                        else
                        {
                            html += "<td style='font-size:12px;width:14%;text-align: right;'>" + lstStatement[i].CREDITAMOUNT.ToString("0.00") + "</td> ";
                        }
                        html += "<td style='font-size:12px;width:17%;text-align: right;'>0</td> ";
                        html += "</tr>";
                        TotalCreditAmt = TotalCreditAmt + lstStatement[i].CREDITAMOUNT;
                        TotalDebitAmt = TotalDebitAmt + lstStatement[i].DEBITAMOUNT;
                    }
                    else if (lstResults.Count > 0 || lstResults.Count == 0)
                    {
                        for (int j = 0; j < lstResults.Count; j++)
                        {
                            SNO = SNO + 1;
                            html += "<tr style='height:1px'>";
                            html += "<td style='font-size:12px;width:2%;'>" + SNO + "</td> ";
                            html += "<td style='font-size:12px;width:6%;text-align: center;'>" + lstResults[j].DATE + "</td> ";
                            html += "<td style='font-size:12px;width:32%;text-align: center;'>" + lstResults[j].TestName + "</td> ";
                            html += "<td style='font-size:12px;width:14%;text-align: right;'>" + lstResults[j].CREDITAMOUNT + "</td> ";
                            if (PatientType == "Insurance" || PatientType == "Company")
                            {
                                if (lstResults[j].IsInsurance || lstResults[j].IsCompany)
                                {
                                    html += "<td style='font-size:12px;width:14%;text-align: right;'>" + lstResults[j].CREDITAMOUNT + "</td> ";
                                    html += "<td style='font-size:12px;width:14%;text-align: right;'>0</td> ";
                                    lstResults[j].DEBITAMOUNT = lstResults[j].CREDITAMOUNT;
                                    lstResults[j].CREDITAMOUNT = 0;
                                }
                                else
                                {
                                    html += "<td style='font-size:12px;width:14%;text-align: right;'>0</td> ";
                                    html += "<td style='font-size:12px;width:14%;text-align: right;'>" + lstResults[j].CREDITAMOUNT + "</td> ";
                                }
                            }
                            else
                            {
                                html += "<td style='font-size:12px;width:14%;text-align: right;'>" + lstResults[j].CREDITAMOUNT + "</td> ";
                            }

                            html += "<td style='font-size:12px;width:17%;text-align: right;'>0</td> ";
                            html += "</tr>";
                            TotalCreditAmt = TotalCreditAmt + lstResults[j].CREDITAMOUNT;
                            TotalDebitAmt = TotalDebitAmt + lstResults[j].DEBITAMOUNT;


                            List<TestView> lstPackageTest = new List<TestView>();
                            int PackageID = lstResults[j].PackageID;
                            if (PackageID > 0)
                            {

                                lstPackageTest = _orderRepo.GetPackageTestDetails(PackageID, HospitalID);
                            }
                            if (lstPackageTest.Count > 0)
                            {
                                for (int count = 0; count < lstPackageTest.Count; count++)
                                {
                                    html += "<tr style='height:1px'>";
                                    html += "<td style='font-size:12px;width:2%;'></td> ";
                                    html += "<td style='font-size:12px;width:6%;text-align: center;'></td> ";
                                    html += "<td style='font-size:12px;width:32%;text-align: center;'>" + lstPackageTest[count].TestName + "</td> ";
                                    html += "<td style='font-size:12px;width:14%;text-align: right;'></td> ";
                                    html += "<td style='font-size:12px;width:14%;text-align: right;'></td> ";
                                    html += "<td style='font-size:12px;width:14%;text-align: right;'></td> ";
                                    html += "<td style='font-size:12px;width:14%;text-align: right;'></td> ";
                                    html += "<td style='font-size:12px;width:17%;text-align: right;'></td> ";
                                    html += "</tr>";
                                    //html += "<tr style='height:1px;border:1px solid gray;'>";
                                    //html += "<td style='font-size:12px;width:5%;border:1px solid gray;'></td> ";
                                    ////html += "<td style='font-size:12px;width:6%;border:1px solid gray;'>" + lstResults[j].DATE + "</td> ";
                                    ////if (DoctorFullName != " ")
                                    ////    html += "<td style='font-size:12px;width:32%;border:1px solid gray;'>" + lstResults[j].TestName + " (" + DoctorFullName + ") </td> ";
                                    ////else
                                    //html += "<td style='font-size:12px;width:32%;border:1px solid gray;'></td> ";
                                    //html += "<td style='font-size:12px;width:14%;text-align: right;border:1px solid gray;'></td> ";
                                    //html += "<td style='font-size:12px;width:32%;border:1px solid gray;'>" + lstPackageTest[count].TestName + " </td> ";
                                    //html += "<td style='font-size:12px;width:14%;text-align: right;border:1px solid gray;'></td> ";
                                    //html += "<td style='font-size:12px;width:14%;text-align:right;border:1px solid gray;'></td> ";
                                    //html += "<td style='font-size:12px;width:14%;text-align:right;border:1px solid gray;'></td> ";
                                    //html += "</tr>";
                                }
                            }
                        }
                    }

                    html += "</table>";
                    //}
                }
                sb.Append(html);

                sb.Append("<table style='width:95%' class='OrederReprint'>");
                sb.Append("<tr>");
                sb.Append(" <td colspan='8' style='border-top:1px solid black'></td>");
                sb.Append("</tr>");

                sb.Append("<tr style='height:1px'>   ");
                sb.Append("<td style='width:2%;font-size:12px;' ></td>");
                sb.Append("<td style='font-size:12px;width:6%;'></td>");
                sb.Append("<td style='width:32%;font-size:12px;text-align: center;'>TOTAL</td>   ");
                sb.Append("<td style='width:14%;font-size:12px;text-align: right;'>" + (TotalCreditAmt + TotalDebitAmt + TotalAdvanceAmt) + "</td>");
                if (PatientType == "Insurance" || PatientType == "Company")
                {
                    sb.Append("<td style='width:14%;font-size:12px;text-align: right;'>" + (TotalCreditAmt + TotalDebitAmt) + "</td>");
                    sb.Append("<td style='width:14%;font-size:12px;text-align: right;' >0</td>");
                }
                else
                {
                    sb.Append("<td style='width:14%;font-size:12px;text-align: right;'>" + (TotalCreditAmt + TotalDebitAmt) + "</td>");
                }
                sb.Append("<td style='width:17%;font-size:12px;text-align: right;' >" + TotalAdvanceAmt + "</td>");
                sb.Append("</tr>");

                sb.Append("<tr>");
                sb.Append(" <td colspan='8' style='border-top:1px solid black'></td>");
                sb.Append("</tr>");

                sb.Append("</table>");

                PrintResult = sb.ToString();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(PrintResult);
        }

        [HttpGet]
        public async Task<JsonResult> GetIPStatementServiceWisePrint(string PatID, long AdmitID, bool IsAutobed, string PatientType)
        {
            string PrintResult = "";
            StringBuilder sb = new StringBuilder();
            List<MyPatient> lstresult = new List<MyPatient>();
            List<HospitalMaster> lstHospital = new List<HospitalMaster>();
            List<IPStatementView> lstStatement = new List<IPStatementView>();
            List<ServiceCategory> lstService = new List<ServiceCategory>();
            List<BedDetailsView> lstHeader = new List<BedDetailsView>();
            List<IPStatementView> lstResults = new List<IPStatementView>();
            List<AdmissionInfo> lstadmitDetails = new List<AdmissionInfo>();
            List<IPBedResolveDetails> lstBedResolve = new List<IPBedResolveDetails>();
            string Result = "";
            string Intime = "";
            string In_date = "";
            string Out_date = "";
            decimal TotalDebitAmt = 0;
            decimal TotalCreditAmt = 0;
            decimal TotCreditAmt = 0;
            decimal bedamount = 0;
            string html = "";
            string[] BedParticular = { };
            bool IsSelfPatient = true;
            try
            {
                List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
                long ClinicID = logins[0].ClinicID;
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstHospital = _hospitalRepo.GetClinicByClinicID(ClinicID);
                lstresult = _orderRepo.GetStatementPatientlist(PatID, HospitalID, AdmitID);
                lstService = _labsetupRepo.GetAllServiceCategory(HospitalID);
                lstStatement = _orderRepo.GetIPStatementAdvance(PatID, AdmitID, HospitalID);
                lstadmitDetails = _bedMasterRepo.GetAdmissionDtlByID(Convert.ToInt32(AdmitID), HospitalID);
                PatientResponse testDetail = _eVitalRxRepo.GetPHARMTestNameByHospitalId(HospitalID);
                if (lstService.Count > 0)
                {
                    for (int i = 0; i < lstService.Count; i++)
                    {
                        long Category_ID = lstService[i].Category_ID;
                        List<IPStatementView> lstStatements = _orderRepo.GetIPStatementServicewiseView(PatID, AdmitID, HospitalID, Category_ID);
                        if (lstStatements.Count > 0)
                        {
                            IPStatementView iPStatementView = new IPStatementView();
                            iPStatementView.PARTICULARS = lstStatements[0].PARTICULARS;
                            iPStatementView.DATE = "";
                            iPStatementView.DEBITAMOUNT = 0;
                            iPStatementView.AdmitID = lstStatements[0].AdmitID;
                            iPStatementView.PatientID = lstStatements[0].PatientID;
                            iPStatementView.OrderID = 0;
                            iPStatementView.ServiceID = Category_ID;
                            for (int j = 0; j < lstStatements.Count; j++)
                            {
                                decimal CreditAmt = lstStatements[j].CREDITAMOUNT;
                                TotCreditAmt = TotCreditAmt + CreditAmt;
                            }
                            iPStatementView.CREDITAMOUNT = TotCreditAmt;
                            lstStatement.Add(iPStatementView);
                        }
                    }
                }
                if (_eVitalRxRepo.ValidateEvitalRxIntegrationEnabled(0, PatID))
                {
                    PatientOrderResponse? orderDetail = await _eVitalRxRepo.GetAllOrdersByPatient(PatID);
                    if (orderDetail.Results.Count > 0)
                    {
                        if (orderDetail != null && orderDetail.Results != null)
                        {
                            for (int i = 0; i < orderDetail.Results.Count; i++)
                            {
                                IPStatementView iPStatementView = new IPStatementView();
                                iPStatementView.SNO = i + 1;
                                iPStatementView.PARTICULARS = testDetail.TestName;
                                iPStatementView.DATE = orderDetail.Results[i].Created_date;
                                iPStatementView.DEBITAMOUNT = 0;
                                iPStatementView.CREDITAMOUNT = orderDetail.Results[i].Amount;
                                iPStatementView.AdmitID = Convert.ToInt32(AdmitID);
                                iPStatementView.PatientID = PatID;
                                iPStatementView.OrderID = 0;
                                iPStatementView.BillNumber = testDetail.ServiceName;
                                iPStatementView.PharmacyType = "EVitalRx";
                                lstStatement.Add(iPStatementView);
                            }
                        }
                    }
                }
                if (lstadmitDetails[0].HIS_Insuranceactive == true)
                {
                    IsAutobed = true;
                }
                if (IsAutobed == true)
                {
                    lstBedResolve = _bedMasterRepo.GetIPBedResolveByMovement(Convert.ToInt32(AdmitID), HospitalID);
                    if (lstBedResolve.Count > 0)
                    {
                        if (IsAutobed == true)
                        {
                            BedParticular = new string[lstBedResolve.Count];
                            for (int a = 0; a < lstBedResolve.Count; a++)
                            {
                                In_date = lstBedResolve[a].HIS_IP_BED_INDATE;
                                Out_date = lstBedResolve[a].HIS_IP_BED_OUTDATE;

                                IPStatementView iPStatementView = new IPStatementView();
                                iPStatementView.SNO = a + 1;
                                //iPStatementView.TestName =lstBedResolve[a].HIS_M_BEDDESC + " Charges From " + In_date + " To " + Out_date + "";
                                iPStatementView.PARTICULARS = "Bed :" + lstBedResolve[a].HIS_M_BEDDESC + " Charges From " + In_date + " To " + Out_date + "";
                                iPStatementView.DATE = In_date;
                                if (IsSelfPatient)
                                {
                                    iPStatementView.DEBITAMOUNT = 0;
                                    iPStatementView.CREDITAMOUNT = lstBedResolve[a].HIS_IP_BED_AMOUNT;
                                }
                                else
                                {
                                    iPStatementView.DEBITAMOUNT = lstBedResolve[a].HIS_IP_BED_AMOUNT;
                                    iPStatementView.CREDITAMOUNT = 0;
                                }
                                iPStatementView.AdmitID = Convert.ToInt32(AdmitID);
                                iPStatementView.PatientID = PatID;
                                iPStatementView.OrderID = 0;
                                lstStatement.Add(iPStatementView);
                                BedParticular[a] = "Bed :" + lstBedResolve[a].HIS_M_BEDDESC + " Charges From " + In_date + " To " + Out_date + "";
                            }
                        }
                        else
                        {

                        }
                    }
                    else
                    {
                        lstHeader = _orderRepo.GetIPStatementBedDetails(PatID, AdmitID, HospitalID);
                        if (lstHeader.Count > 0)
                        {
                            BedParticular = new string[lstHeader.Count];
                            for (int i = 0; i < lstHeader.Count; i++)
                            {
                                int tothour = 0;
                                int totmin = 0;
                                int totday = 0;
                                int GraceTimes = 0;

                                GraceTimes = Convert.ToInt32(lstHeader[i].GraceTime.ToString());
                                Intime = lstHeader[i].HIS_IP_BED_INTIME.ToString();
                                string Outtime = lstHeader[i].HIS_IP_BED_OUT_TIME.ToString();
                                In_date = lstHeader[i].INDATE;
                                Out_date = lstHeader[i].OUTDATE;
                                string a;
                                string[] b;
                                a = In_date;
                                b = a.Split('/');
                                int date = Convert.ToInt32(b[0]);
                                int month = Convert.ToInt32(b[1]);
                                int year = Convert.ToInt32(b[2]);
                                a = Intime;
                                b = a.Split(':');
                                int hour = Convert.ToInt32(b[0]);
                                int min = Convert.ToInt32(b[1]);
                                int sec = Convert.ToInt32(b[2]);
                                DateTime locatIndate = new DateTime(year, month, date, hour, min, sec);
                                if (Out_date == "" || Out_date == "01/01/1900" || Out_date == null)
                                {
                                    Out_date = DateTime.Now.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                                    Outtime = DateTime.Now.ToString("HH:mm:ss");
                                }
                                a = Out_date;
                                b = a.Split('/');
                                int date1 = Convert.ToInt32(b[0]);
                                int month1 = Convert.ToInt32(b[1]);
                                int year1 = Convert.ToInt32(b[2]);
                                a = Outtime;
                                b = a.Split(':');
                                int hour1 = Convert.ToInt32(b[0]);
                                int min1 = Convert.ToInt32(b[1]);
                                int sec1 = Convert.ToInt32(b[2]);
                                DateTime locatOutdate = new DateTime(year1, month1, date1, hour1, min1, sec1);
                                DateTime GraceDate = locatOutdate;
                                DateTime locatOutdates = GraceDate;
                                TimeSpan time = locatOutdate.Subtract(locatIndate.AddMinutes(GraceTimes));

                                int hh = time.Hours;
                                int mm = time.Minutes;
                                int days = time.Days;
                                int sec2 = time.Seconds;
                                string chkdate = " Day ";
                                string chkhour = " Hour And ";
                                string chkMin = " Minutes";
                                if (days == 0)
                                {
                                    if (hh > 1)
                                        chkhour = " Hours And";
                                    Result = hh + chkhour + mm + " Minutes";
                                    tothour = tothour + hh;
                                    totmin = totmin + mm;
                                }
                                else
                                {
                                    if (days > 1)
                                        chkdate = " Days ";
                                    if (hh > 1)
                                        chkhour = " Hours And ";
                                    if (mm > 1)
                                        chkMin = " Minutes";


                                    Result = days + chkdate + hh + chkhour + mm + chkMin;
                                    totday = totday + days;
                                    tothour = tothour + hh;
                                    totmin = totmin + mm;
                                }
                                if (totmin > 60)
                                {
                                    tothour = tothour + 1;
                                    totmin = totmin - 60;
                                }

                                if (tothour > 24)
                                {
                                    totday = totday + 1;
                                    tothour = tothour - 24;
                                }
                                if (tothour > 1)
                                {
                                    totday = totday + 1;
                                }
                                else if (totmin >= 1 && tothour == 0)
                                {
                                    totday = totday + 1;
                                }

                                else if (totmin < 1 && tothour == 0 && sec2 >= 1)
                                {
                                    totday = totday + 1;
                                }
                                else if (days == 0 && tothour <= 0)
                                {
                                    totday = totday + 1;
                                }
                                else if (tothour == 0 && totday == 0)//Tcno554 to add today = 1 if bed added and screen loaded within 1 min
                                {
                                    totday = totday + 1;
                                }
                                IPStatementView iPStatementView = new IPStatementView();
                                if (lstStatement.Count > 0)
                                {
                                    iPStatementView.SNO = lstStatement.Count + 1;
                                    iPStatementView.OrderID = lstStatement[0].OrderID;
                                }
                                else
                                {
                                    iPStatementView.SNO = 1;
                                    iPStatementView.OrderID = 0;
                                }
                                totday = lstHeader[i].NoofBedDays;
                                bedamount = lstHeader[i].BedAmount;
                                iPStatementView.PARTICULARS = lstHeader[i].HIS_IP_BEDID + " Charges from " + In_date + " To " + Out_date + "";
                                iPStatementView.DATE = In_date;
                                iPStatementView.DEBITAMOUNT = 0;
                                iPStatementView.CREDITAMOUNT = bedamount;
                                iPStatementView.AdmitID = Convert.ToInt32(AdmitID);
                                iPStatementView.PatientID = PatID;
                                //iPStatementView.OrderID = lstStatement[0].OrderID;

                                iPStatementView.CREDITAMOUNT = decimal.Round(iPStatementView.CREDITAMOUNT, 2, MidpointRounding.AwayFromZero);

                                iPStatementView.CREDITAMOUNT = Math.Round(iPStatementView.CREDITAMOUNT, 2);
                                lstStatement.Add(iPStatementView);
                                BedParticular[i] = lstHeader[i].HIS_IP_BEDID + " Charges from " + In_date + " To " + Out_date + "";
                            }
                        }
                    }
                }
                var imageString = "";

                if (lstHospital[0].HospitalLogo != null)
                {
                    imageString = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(lstHospital[0].HospitalLogo));
                }
                sb.Append("<table style='width:95%;'>");
                sb.Append("<tr>");
                sb.Append("<td style = 'width:65%'>");
                sb.Append("<table>");
                sb.Append("<tr>");
                sb.Append("<td style='text-align:left;font-size:20px;'>" + lstHospital[0].ClinicName + "</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='text-align:left;font-size:12px;'>" + lstHospital[0].ClinicAddress + "</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='text-align:left;font-size:12px;'>" + lstHospital[0].ClinicAddress1 + "</td>");
                sb.Append("</tr>");
                sb.Append("</table>");
                sb.Append("</td>");
                sb.Append("<td style = 'width:15%;' >");
                sb.Append("<table ");
                sb.Append("<tr>");
                sb.Append("<td style='text-align:right;font-size:12px;'>Phone:" + lstHospital[0].ClinicMobileNo + "</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='text-align:right;font-size:12px;'>Email:" + lstHospital[0].EmailAddress + "</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='text-align:right;font-size:12px;'>Website:" + lstHospital[0].HospitalWebsite1 + "</td>");
                sb.Append("</tr>");
                sb.Append("</table>");
                sb.Append("</td>");
                sb.Append("<td style = 'width:20%'>");
                sb.Append("<table ");
                sb.Append("<tr>");
                sb.Append("<td  style='border-left-color: white;border-right-color: white;border-top-color: white;'><img src='" + imageString + "' width='90%' style='margin-left: 25px;'></td>");
                sb.Append("</tr>");
                sb.Append("</table>");
                sb.Append("</td>");
                sb.Append("</tr>");
                sb.Append("  <tr>");
                sb.Append(" <td colspan='3' style='font-weight: bold;border-top: solid 1px black;'></td>");
                sb.Append("  </tr>");
                sb.Append("</table>");

                #region table1

                sb.Append("   <table style='float:left;font-size:10px;width:50%;' class='OrederReprint'>");
                sb.Append(" <tr><td>UHID No</td>");
                sb.Append("    <td>:</td>");
                sb.Append(" <td style='font-size:10px;'>" + lstresult[0].PatientID + "</td> </tr>");
                sb.Append(" <tr><td>Patient Name</td> ");
                sb.Append("    <td>:</td>");
                sb.Append(" <td style='font-size:10px;'>" + lstresult[0].FirstName + "</td> </tr>");
                sb.Append("      <td>Age  </td>");
                sb.Append("      <td>:</td>");
                sb.Append("     <td style='font-size:10px;'>" + lstresult[0].Age + "</td>");
                sb.Append(" </tr>  <tr>");
                sb.Append("      <td>Gender  </td>");
                sb.Append("      <td>:</td>");
                sb.Append("     <td style='font-size:10px;'>" + lstresult[0].Gender + " </td>");
                sb.Append("  </tr>");
                sb.Append("  <tr>");
                sb.Append("      <td>Cell No  </td>");
                sb.Append("      <td>:</td>");
                sb.Append("     <td style='font-size:10px;'>" + lstresult[0].MobileNumber + " </td>");
                sb.Append("  </tr>");

                sb.Append(" </table>");
                #endregion

                #region table2

                string font1 = "\"Bar-Code 39\"";
                sb.Append("   <table style='float: right;font-size:10px;width:50%;' class='OrederReprint'>");
                sb.Append("       <tr>");
                sb.Append("        <td colspan='3' style='font: bold; margin-top:-20px; font-size: 16px;font-family:" + font1 + ";'>*" + lstresult[0].PatientID + "*</td> "); //+ ds.Tables[0].Rows[0]["Lis_Patient_Id"].ToString() +
                sb.Append("    </tr>");
                sb.Append("       <tr>");
                sb.Append("         <td>Provisional Bill No</td>");
                sb.Append("        <td>:</td>");
                sb.Append("        <td style='font-size:10px;'>" + lstresult[0].BillNo + " </td>");
                sb.Append("    </tr>");
                sb.Append("     <tr>");
                sb.Append("        <td>Bill Date </td>");
                sb.Append("       <td>:</td>");
                sb.Append("     <td style='font-size:10px;'>" + lstresult[0].BillDate + "</td>");
                sb.Append("   </tr>");
                sb.Append("   <tr>");
                sb.Append("    <td>Consultant Name</td>");
                sb.Append("    <td>:</td>");
                sb.Append("   <td style='font-size:10px;'>" + lstresult[0].DoctorName + "</td>");
                sb.Append("  </tr>");
                sb.Append("</table>");
                #endregion

                sb.Append("<table style='width:95%' class='OrederReprint'>");
                sb.Append("<tr>");
                sb.Append("<td colspan='8' style='border-top:1px solid black'></td>");
                sb.Append("</tr>");

                sb.Append("<tr>");
                sb.Append("<td style='font-size:12px;width:2%;'>SNO</td>");
                sb.Append("<td style='font-size:12px;width:6%;text-align: center;' >DATE</td>");
                sb.Append("<td style='font-size:12px;width:32%;text-align: center;' >PARTICULARS</td>");
                //sb.Append("<td style='font-size:12px;width:14%;text-align: right;' >AMOUNT</td>");
                if (PatientType == "Insurance")
                {
                    sb.Append("<td style='font-size:12px;width:14%;text-align: right;' >INSURANCE AMT</td>");
                }
                if (PatientType == "Company")
                {
                    sb.Append("<td style='font-size:12px;width:14%;text-align: right;' >COMPANY AMT</td>");
                }
                sb.Append("<td style='font-size:12px;width:14%;text-align: right;' >PATIENT AMT</td>");
                sb.Append("<td style='font-size:12px;width:17%;text-align: right;' >ADVANCE / BED AMT</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append(" <td colspan='8' style='border-top:1px solid black'></td>");
                sb.Append("</tr>");
                sb.Append("</table>");
                //sb.Append("<tbody>");

                int SNO = 0;
                int BedSNO = 0;
                bool bedcharge = false;
                bool bedchargehdr = false;
                bool exitLoop = false;
                for (int i = 0; i < lstStatement.Count; i++)
                {
                    SNO = 0;
                    lstResults = _orderRepo.GetIPStatementServicewiseView(PatID, AdmitID, HospitalID, lstStatement[i].ServiceID);
                    if (lstResults.Count > 0)
                    {
                        html += "<table style='width:95%' class='OrederReprint'>";
                        html += "<tr  >";
                        html += "<td>";
                        html += "<table style='width:100%;'>";
                        html += "<tr>";
                        if (lstStatement[i].PARTICULARS.Contains("Bed") && bedchargehdr == false)
                        {
                            for (int j = 0; j < BedParticular.Length; j++)
                            {
                                if (lstStatement[i].PARTICULARS == BedParticular[j].ToString())
                                {
                                    bedchargehdr = true;
                                    exitLoop = true;
                                    html += "<td style='font-size:14px;width:90%;'><u>Bed Charges</u></td> ";
                                    break;
                                }
                            }
                        }
                        if (!exitLoop)
                        {
                            exitLoop = false;
                            html += "<td style='font-size:14px;width:90%;'><u>" + lstStatement[i].PARTICULARS + "</u></td> ";
                        }
                        html += "</tr>";
                        html += "</table>";
                        html += "</td>";
                        html += "</tr>";
                        html += "</table>";
                        //int SNO = 0;
                        html += "<table style='width:95%' class='OrederReprint'>";
                        for (int j = 0; j < lstResults.Count; j++)
                        {
                            SNO = SNO + 1;
                            html += "<tr style='height:1px'>";
                            html += "<td style='font-size:12px;width:2%;'>" + SNO + "</td> ";
                            html += "<td style='font-size:12px;width:6%;text-align: center;'>" + lstResults[j].DATE + "</td> ";
                            html += "<td style='font-size:12px;width:32%;text-align: center;'>" + lstResults[j].TestName + "</td> ";
                            html += "<td style='font-size:12px;width:14%;text-align: right;'>" + lstResults[j].CREDITAMOUNT + "</td> ";
                            if (PatientType == "Insurance" || PatientType == "Company")
                            {
                                html += "<td style='font-size:12px;width:14%;text-align: right;'>" + lstResults[j].CREDITAMOUNT + "</td> ";
                                html += "<td style='font-size:12px;width:14%;text-align: right;'>0</td> ";
                            }
                            else
                            {
                                html += "<td style='font-size:12px;width:14%;text-align: right;'>" + lstResults[j].CREDITAMOUNT + "</td> ";
                            }
                            html += "<td style='font-size:12px;width:17%;text-align: right;'>" + lstResults[j].DEBITAMOUNT + "</td> ";
                            html += "</tr>";
                            TotalCreditAmt = TotalCreditAmt + lstResults[j].CREDITAMOUNT;
                            TotalDebitAmt = TotalDebitAmt + lstResults[j].DEBITAMOUNT;


                            List<TestView> lstPackageTest = new List<TestView>();
                            int PackageID = lstResults[j].PackageID;
                            if (PackageID > 0)
                            {

                                lstPackageTest = _orderRepo.GetPackageTestDetails(PackageID, HospitalID);
                            }
                            if (lstPackageTest.Count > 0)
                            {
                                for (int count = 0; count < lstPackageTest.Count; count++)
                                {
                                    html += "<tr style='height:1px'>";
                                    html += "<td style='font-size:12px;width:2%;'></td> ";
                                    html += "<td style='font-size:12px;width:6%;text-align: center;'></td> ";
                                    html += "<td style='font-size:12px;width:32%;text-align: center;'>" + lstPackageTest[count].TestName + "</td> ";
                                    html += "<td style='font-size:12px;width:14%;text-align: right;'></td> ";
                                    html += "<td style='font-size:12px;width:14%;text-align: right;'></td> ";
                                    html += "<td style='font-size:12px;width:14%;text-align: right;'></td> ";
                                    html += "<td style='font-size:12px;width:17%;text-align: right;'></td> ";
                                    html += "</tr>";
                                    //html += "<tr style='height:1px;border:1px solid gray;'>";
                                    //html += "<td style='font-size:12px;width:5%;border:1px solid gray;'></td> ";
                                    ////html += "<td style='font-size:12px;width:6%;border:1px solid gray;'>" + lstResults[j].DATE + "</td> ";
                                    ////if (DoctorFullName != " ")
                                    ////    html += "<td style='font-size:12px;width:32%;border:1px solid gray;'>" + lstResults[j].TestName + " (" + DoctorFullName + ") </td> ";
                                    ////else
                                    //html += "<td style='font-size:12px;width:32%;border:1px solid gray;'></td> ";
                                    //html += "<td style='font-size:12px;width:14%;text-align: right;border:1px solid gray;'></td> ";
                                    //html += "<td style='font-size:12px;width:32%;border:1px solid gray;'>" + lstPackageTest[count].TestName + " </td> ";
                                    //html += "<td style='font-size:12px;width:14%;text-align: right;border:1px solid gray;'></td> ";
                                    //html += "<td style='font-size:12px;width:14%;text-align:right;border:1px solid gray;'></td> ";
                                    //html += "<td style='font-size:12px;width:14%;text-align:right;border:1px solid gray;'></td> ";
                                    //html += "</tr>";
                                }
                            }
                        }
                        html += "</table>";
                    }
                    else
                    {
                        SNO = 0;
                        if (lstStatement[i].PARTICULARS.Contains("Bed"))
                        {
                            for (int j = 0; j < BedParticular.Length; j++)
                            {
                                if (lstStatement[i].PARTICULARS == BedParticular[j].ToString())
                                {
                                    if (!bedcharge)
                                    {
                                        bedcharge = true;
                                        html += "<table style='width:95%' class='OrederReprint'>";
                                        html += "<tr  >";
                                        html += "<td>";
                                        html += "<table style='width:100%;'>";
                                        html += "<tr>";
                                        html += "<td style='font-size:14px;width:90%;'><u>Bed Charges</u></td> ";
                                        html += "</tr>";
                                        html += "</table>";
                                        html += "</td>";
                                        html += "</tr>";
                                        html += "</table>";
                                    }

                                    html += "<table style='width:95%' class='OrederReprint'>";
                                    BedSNO = BedSNO + 1;
                                    html += "<tr style='height:1px'>";
                                    html += "<td style='font-size:12px;width:2%;'>" + BedSNO + "</td> ";
                                    html += "<td style='font-size:12px;width:6%;text-align: center;'>" + lstStatement[i].DATE + "</td> ";
                                    html += "<td style='font-size:12px;width:32%;text-align: center;'>" + lstStatement[i].PARTICULARS + "</td> ";
                                    //html += "<td style='font-size:12px;width:14%;text-align: right;'>" + lstStatement[i].CREDITAMOUNT + "</td> ";
                                    if (PatientType == "Insurance" || PatientType == "Company")
                                    {
                                        html += "<td style='font-size:12px;width:14%;text-align: right;'>" + lstStatement[i].CREDITAMOUNT + "</td> ";
                                        html += "<td style='font-size:12px;width:14%;text-align: right;'>0</td> ";
                                    }
                                    else
                                    {
                                        html += "<td style='font-size:12px;width:14%;text-align: right;'>" + lstStatement[i].CREDITAMOUNT + "</td> ";
                                    }
                                    html += "<td style='font-size:12px;width:17%;text-align: right;'>" + lstStatement[i].DEBITAMOUNT + "</td> ";
                                    html += "</tr>";
                                    TotalCreditAmt = TotalCreditAmt + lstStatement[i].CREDITAMOUNT;
                                    TotalDebitAmt = TotalDebitAmt + lstStatement[i].DEBITAMOUNT;
                                    html += "</table>";
                                    break;
                                }
                            }
                        }
                        else if (lstStatement[i].PARTICULARS.Contains("Advance"))
                        {
                            if (i == 0 || !(lstStatement[i - 1].PARTICULARS.Contains("Advance")))
                            {
                                html += "<table style='width:95%' class='OrederReprint'>";
                                html += "<tr  >";
                                html += "<td>";
                                html += "<table style='width:100%;'>";
                                html += "<tr>";
                                html += "<td style='font-size:14px;width:90%;'><u>Advances</u></td> ";
                                html += "</tr>";
                                html += "</table>";
                                html += "</td>";
                                html += "</tr>";
                                html += "</table>";
                            }


                            html += "<table style='width:95%' class='OrederReprint'>";
                            SNO = SNO + 1;
                            html += "<tr style='height:1px'>";
                            html += "<td style='font-size:12px;width:2%;'>" + lstStatement[i].SNO + "</td> ";
                            html += "<td style='font-size:12px;width:6%;text-align: center;'>" + lstStatement[i].DATE + "</td> ";
                            html += "<td style='font-size:12px;width:32%;text-align: center;'>" + lstStatement[i].PARTICULARS + "</td> ";
                            ///html += "<td style='font-size:12px;width:14%;text-align: right;'>" + lstStatement[i].CREDITAMOUNT + "</td> ";
                            if (PatientType == "Insurance" || PatientType == "Company")
                            {
                                html += "<td style='font-size:12px;width:14%;text-align: right;'>0</td> ";
                            }
                            html += "<td style='font-size:12px;width:14%;text-align: right;'>0</td> ";
                            html += "<td style='font-size:12px;width:17%;text-align: right;'>" + lstStatement[i].DEBITAMOUNT + "</td> ";
                            html += "</tr>";
                            TotalCreditAmt = TotalCreditAmt + lstStatement[i].CREDITAMOUNT;
                            TotalDebitAmt = TotalDebitAmt + lstStatement[i].DEBITAMOUNT;
                        }
                        else if (!string.IsNullOrEmpty(lstStatement[i].PharmacyType))
                        {
                            html += "<table style='width:95%' class='OrederReprint'>";
                            html += "<tr  >";
                            html += "<td>";
                            html += "<table style='width:100%;'>";
                            html += "<tr>";
                            html += "<td style='font-size:14px;width:90%;'><u>" + lstStatement[i].BillNumber + "</u></td> ";
                            html += "</tr>";
                            html += "</table>";
                            html += "</td>";
                            html += "</tr>";
                            html += "</table>";

                            html += "<table style='width:95%' class='OrederReprint'>";
                            SNO = SNO + 1;
                            html += "<tr style='height:1px'>";
                            html += "<td style='font-size:12px;width:2%;'>" + SNO + "</td> ";
                            html += "<td style='font-size:12px;width:6%;text-align: center;'>" + lstStatement[i].DATE + "</td> ";
                            html += "<td style='font-size:12px;width:32%;text-align: center;'>" + lstStatement[i].PARTICULARS + "</td> ";
                            // html += "<td style='font-size:12px;width:14%;text-align: right;'>" + lstStatement[i].CREDITAMOUNT.ToString("0.00") + "</td> ";
                            if (PatientType == "Insurance" || PatientType == "Company")
                            {
                                html += "<td style='font-size:12px;width:14%;text-align: right;'>" + lstStatement[i].CREDITAMOUNT.ToString("0.00") + "</td> ";
                                html += "<td style='font-size:12px;width:14%;text-align: right;'>0</td> ";
                            }
                            else
                            {
                                html += "<td style='font-size:12px;width:14%;text-align: right;'>" + lstStatement[i].CREDITAMOUNT.ToString("0.00") + "</td> ";
                            }
                            html += "<td style='font-size:12px;width:17%;text-align: right;'>" + lstStatement[i].DEBITAMOUNT + "</td> ";
                            html += "</tr>";
                            TotalCreditAmt = TotalCreditAmt + lstStatement[i].CREDITAMOUNT;
                            TotalDebitAmt = TotalDebitAmt + lstStatement[i].DEBITAMOUNT;
                        }
                    }
                }
                sb.Append(html);

                sb.Append("<table style='width:95%' class='OrederReprint'>");
                sb.Append("<tr>");
                sb.Append(" <td colspan='8' style='border-top:1px solid black'></td>");
                sb.Append("</tr>");

                sb.Append("<tr style='height:1px'>   ");
                sb.Append(" <td style='width:2%;font-size:12px;' ></td>   ");
                sb.Append(" <td style='font-size:12px;width:6%;'></td>   ");
                sb.Append(" <td style='width:32%;font-size:12px;text-align: center;'>TOTAL</td>   ");
                sb.Append(" <td style='width:14%;font-size:12px;text-align: right;'>" + TotalCreditAmt + "</td>   ");
                if (PatientType == "Insurance" || PatientType == "Company")
                {
                    sb.Append(" <td style='width:14%;font-size:12px;text-align: right;' >" + TotalCreditAmt + "</td>   ");
                    sb.Append(" <td style='width:14%;font-size:12px;text-align: right;'>0</td>   ");
                }
                else
                {
                    sb.Append(" <td style='width:14%;font-size:12px;text-align: right;' >" + TotalCreditAmt + "</td>   ");
                }
                sb.Append(" <td style='width:17%;font-size:12px;text-align: right;' >" + TotalDebitAmt + "</td>   ");
                sb.Append("</tr>   ");
                sb.Append("<tr>");
                sb.Append(" <td colspan='8' style='border-top:1px solid black'></td>");
                sb.Append("</tr>");

                sb.Append("</table>");

                PrintResult = sb.ToString();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(PrintResult);
        }
        [HttpGet]
        public JsonResult GetIPOrderDtlByOrderNo(int OrderID)
        {
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<IPOrderDtl> lstResult = new List<IPOrderDtl>();
            List<DoctorMaster> lstDoctor = new List<DoctorMaster>();
            try
            {
                lstResult = _orderRepo.GetIPOrderDtlByOrderNo(OrderID);
                lstDoctor = _patientRepo.GetDoctorByHospitalID(HospitalId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new { Details = lstResult, Doctor = lstDoctor });
        }

        [HttpGet]
        public JsonResult GetIPMOrderDetailsByOrderNo(int OrderID,long hospitalId)
        {
            List<IPOrderDtl> lstResult = new List<IPOrderDtl>();
            List<DoctorMaster> lstDoctor = new List<DoctorMaster>();
            try
            {
                lstResult = _orderRepo.GetIPOrderDtlByOrderNo(OrderID);
                lstDoctor = _patientRepo.GetDoctorByHospitalID(hospitalId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new { Details = lstResult, Doctor = lstDoctor });
        }

        [HttpPost]
        public JsonResult UpdateIporderDtlByTransID([FromBody] IpOrderUpdateView[] ipOrderUpdates)
        {
            string StausText = "";
            int result = 0;
            if (ipOrderUpdates.Length > 0)
            {
                for (int count = 0; count < ipOrderUpdates.Length; count++)
                {
                    if (ipOrderUpdates[count].IsDoctorOnly == true)
                    {
                        IPOrderDtl iPOrderDtl = new IPOrderDtl()
                        {
                            HIS_IP_ORDER_TRANSID = ipOrderUpdates[count].TransID,
                            HIS_IP_OrdQty = ipOrderUpdates[count].OrderQty,
                            HIS_IP_OrdPrice = ipOrderUpdates[count].OrderPrice,
                            HIS_IP_Ord_RowTotal = ipOrderUpdates[count].NetAmont,
                            DiscountAmount = ipOrderUpdates[count].DiscountAmount,
                            UPDATE_USER = HttpContext.Session.GetString("Userseqid"),
                            UPDATE_DATETIME = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                            DoctorID = ipOrderUpdates[count].DoctorID,
                            HIS_IP_Order_DocID = ipOrderUpdates[count].DoctorID,
                        };
                        result = _orderRepo.UpdateIporderDtlByTransID(iPOrderDtl);
                    }
                    else
                    {
                        IPOrderDtl iPOrderDtl = new IPOrderDtl()
                        {
                            HIS_IP_ORDER_TRANSID = ipOrderUpdates[count].TransID,
                            HIS_IP_OrdQty = ipOrderUpdates[count].OrderQty,
                            HIS_IP_OrdPrice = ipOrderUpdates[count].OrderPrice,
                            HIS_IP_Ord_RowTotal = ipOrderUpdates[count].NetAmont,
                            DiscountAmount = ipOrderUpdates[count].DiscountAmount,
                            UPDATE_USER = HttpContext.Session.GetString("Userseqid"),
                            UPDATE_DATETIME = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                            DoctorID = 0,
                            HIS_IP_Order_DocID = ipOrderUpdates[count].DoctorID,
                        };
                        result = _orderRepo.UpdateIporderDtlByTransID(iPOrderDtl);
                    }
                    //IPOrderDtl iPOrderDtl = new IPOrderDtl()
                    //{
                    //    HIS_IP_ORDER_TRANSID = ipOrderUpdates[count].TransID,
                    //    HIS_IP_OrdQty = ipOrderUpdates[count].OrderQty,
                    //    HIS_IP_OrdPrice = ipOrderUpdates[count].OrderPrice,
                    //    HIS_IP_Ord_RowTotal = ipOrderUpdates[count].NetAmont,
                    //    DiscountAmount = ipOrderUpdates[count].DiscountAmount,
                    //    UPDATE_USER = HttpContext.Session.GetString("Userseqid"),
                    //    UPDATE_DATETIME = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    //    DoctorID = ipOrderUpdates[count].DoctorID
                    //};
                    //result = _orderRepo.UpdateIporderDtlByTransID(iPOrderDtl);
                }
                if (result > 0)
                {
                    decimal NetAmt = ipOrderUpdates.Sum(x => x.NetAmont);
                    int OrderId = ipOrderUpdates[0].OrderID;
                    result = _orderRepo.UpdateIpOrderHdrByOrder(NetAmt, OrderId);
                    if (result > 0)
                        StausText = "Save Success";
                    else
                        StausText = "Logical Error";
                }
            }
            return Json(StausText);        
        }

        [HttpPut]
        public JsonResult IPMUpdateIporderDtlByTransID([FromBody] IpOrderUpdateView[] ipOrderUpdates)
        {
            string StausText = "";
            int result = 0;
            if (ipOrderUpdates.Length > 0)
            {
                for (int count = 0; count < ipOrderUpdates.Length; count++)
                {
                    if (ipOrderUpdates[count].IsDoctorOnly == true)
                    {
                        IPOrderDtl iPOrderDtl = new IPOrderDtl()
                        {
                            HIS_IP_ORDER_TRANSID = ipOrderUpdates[count].TransID,
                            HIS_IP_OrdQty = ipOrderUpdates[count].OrderQty,
                            HIS_IP_OrdPrice = ipOrderUpdates[count].OrderPrice,
                            HIS_IP_Ord_RowTotal = ipOrderUpdates[count].NetAmont,
                            DiscountAmount = ipOrderUpdates[count].DiscountAmount,
                            UPDATE_USER = ipOrderUpdates[count].UserSeqid,
                            UPDATE_DATETIME = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                            DoctorID = ipOrderUpdates[count].DoctorID,
                            HIS_IP_Order_DocID = ipOrderUpdates[count].DoctorID,
                        };
                        result = _orderRepo.UpdateIporderDtlByTransID(iPOrderDtl);
                    }
                    else
                    {
                        IPOrderDtl iPOrderDtl = new IPOrderDtl()
                        {
                            HIS_IP_ORDER_TRANSID = ipOrderUpdates[count].TransID,
                            HIS_IP_OrdQty = ipOrderUpdates[count].OrderQty,
                            HIS_IP_OrdPrice = ipOrderUpdates[count].OrderPrice,
                            HIS_IP_Ord_RowTotal = ipOrderUpdates[count].NetAmont,
                            DiscountAmount = ipOrderUpdates[count].DiscountAmount,
                            UPDATE_USER = ipOrderUpdates[count].UserSeqid,
                            UPDATE_DATETIME = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                            DoctorID = 0,
                            HIS_IP_Order_DocID = ipOrderUpdates[count].DoctorID,
                        };
                        result = _orderRepo.UpdateIporderDtlByTransID(iPOrderDtl);
                    }
                }
                if (result > 0)
                {
                    decimal NetAmt = ipOrderUpdates.Sum(x => x.NetAmont);
                    int OrderId = ipOrderUpdates[0].OrderID;
                    result = _orderRepo.UpdateIpOrderHdrByOrder(NetAmt, OrderId);
                    if (result > 0)
                        StausText = "Save Success";
                    else
                        StausText = "Logical Error";
                }
            }
            return Json(StausText);
        }


        #endregion
        #region IPOrder
        [HttpGet]
        public JsonResult GetIPOrderTestByTestID(long TestId, string Gender, string PatientID, string IsInsurance, string Insurance_Id,
            string IsCompany, long CompanyID)
        {
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
            List<TestOrderBinding> lstResult = new List<TestOrderBinding>();
            List<DoctorMaster> lstDoctor = new List<DoctorMaster>();
            List<TestOrderBinding> lstActive = new List<TestOrderBinding>();           
            List<TestOrderBinding> lstClincResult = new List<TestOrderBinding>();
            try
            {
                lstActive = _orderRepo.GetHospitalServiceActive(TestId, HospitalId, Gender);
                string Startdate = DateTime.Now.ToString("yyyy-MM-dd 00:00:00");
                string Enddate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                if (IsInsurance.Equals("true"))
                {
                    long InsuranceID = Convert.ToInt64(Insurance_Id);

                    lstResult = _orderRepo.GetInsuranceTestTestID(TestId, HospitalId, Gender, InsuranceID, ClinicID);
                    if (lstResult.Count == 0)
                    {
                        //lstResult = _orderRepo.GetOrderTestByTestID(TestId, HospitalId, Gender);
                        //lstResult[0].IsInsurance = false;
                        //lstResult[0].InsuranceID = 0;
                    }
                    else
                    {
                        if (lstResult[0].TestDisallow == true)
                        {
                            lstResult[0].IsInsurance = false;
                            lstResult[0].InsuranceID = 0;
                        }
                        else
                        {
                            lstResult[0].IsInsurance = true;
                            lstResult[0].InsuranceID = Convert.ToInt32(Insurance_Id);
                        }

                    }
                }
                else if (IsCompany.Equals("true"))
                {
                    if (CompanyID > 0)
                    {
                        lstResult = _orderRepo.GetGroupOrderTestByTestID(TestId, HospitalId, Gender, CompanyID, ClinicID);
                        if (lstResult.Count > 0)
                        {
                            lstResult[0].IsCompany = true;
                            lstResult[0].CompanyID = CompanyID;
                        }
                        else
                        {
                            //lstResult = _orderRepo.GetOrderTestByTestID(TestId, HospitalId, Gender);
                            //if (lstResult.Count > 0)
                            //{
                            //    lstResult[0].IsCompany = false;
                            //    lstResult[0].CompanyID = 0;
                            //}
                        }
                    }
                }
                else
                {
                    lstResult = _orderRepo.GetOrderTestByTestID(TestId, HospitalId, Gender);
                    List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
                    ClinicID = logins[0].ClinicID;
                    lstClincResult = _orderRepo.GetClinicRateByTestId(TestId, HospitalId, ClinicID);
                    if (lstClincResult.Count > 0)
                    {
                        lstResult[0].TestRateCommon = lstClincResult[0].TestRateCommon;
                        lstResult[0].IPRate = lstClincResult[0].IPRate;
                    }
                    else
                    {
                        lstResult[0].TestRateCommon = 0;
                        lstResult[0].IPRate = 0;
                    }
                }
                bool CheckTestIDExistToday = _orderRepo.CheckTestIDExistTodayIP(TestId, HospitalId, Startdate, Enddate, PatientID);
                if (lstResult.Count > 0)
                {
                    lstResult[0].IsTestExist = CheckTestIDExistToday;
                }
                lstDoctor = _patientRepo.GetDoctorByHospitalID(HospitalId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new { Test = lstResult, Doctor = lstDoctor, ISactive = lstActive });
        }
        #endregion
        #region Send To Billing
        [HttpPost]
        public JsonResult SendToBilling([FromBody] PatientTestOrderView patientTestOrder)
        {
            int Status = 0;
            string StausText = "";
            int result = 0;
            long OrderID = 0;

            List<TestView> lsttest = new List<TestView>();
            List<TestView> lstprofiletest = new List<TestView>();
            bool isFeaturesExists = false;
            long LandingScreen = 0;
            long RoleID = Convert.ToInt64(HttpContext.Session.GetString("Roleid"));
            isFeaturesExists = _userRoleRepo.GetFeaturesByFeatureName(RoleID, "Lab Workflow", "Sample Collection");
            long OPOrderId = 0;
            string PatOrderID = "";
            try
            {
                int Departmentid = _investrepo.GetDepartmentid(patientTestOrder.OrderDocCode);
                TimezoneUtility timezoneUtility = new TimezoneUtility();
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                string CurrentDateTime = timezoneUtility.Gettimezone(Timezoneid);
                int HospitalId = Convert.ToInt16(HttpContext.Session.GetString("Hospitalid"));
                int UserID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));
                if (patientTestOrder.OrderID == 0)
                {
                    HospitalMaster MaxOPIDHospital = _hospitalRepo.GetMaxIDByHospital(HospitalId);

                    OPOrderId = MaxOPIDHospital.MaxOPOrderID + 1;
                    if (MaxOPIDHospital.OPOrderPrefix == "" || MaxOPIDHospital.OPOrderPrefix == null)
                        MaxOPIDHospital.OPOrderPrefix = "OP";

                    patientTestOrder.PatOrderID = MaxOPIDHospital.OPOrderPrefix + OPOrderId.ToString();

                    OrderHeader orderHeader = new OrderHeader()
                    {
                        PatOrderID = patientTestOrder.PatOrderID,
                        OrderPatID = patientTestOrder.OrderPatID,
                        VisitID = patientTestOrder.VisitID,
                        OrderType = patientTestOrder.OrderType,
                        OrderDocCode = patientTestOrder.OrderDocCode,
                        IsOrderActive = patientTestOrder.IsOrderActive,
                        Ord_Grandtotal = patientTestOrder.Ord_Grandtotal,
                        Ord_Granddiscount = patientTestOrder.Ord_Granddiscount,
                        Ord_GranddistypeID = patientTestOrder.Ord_GranddistypeID,
                        Ord_nettotal = patientTestOrder.Ord_nettotal,
                        Finyear = patientTestOrder.Finyear,
                        RECIEVEDAMT = patientTestOrder.RECIEVEDAMT,
                        PENDINGTOPAY = 0,
                        HospitalID = HospitalId,
                        Currentpendingamount = 0,
                        IsSentforAuthorise = 0,
                        AuthoriseUserCode = patientTestOrder.AuthoriseUserCode,
                        OP_RefundAmt = patientTestOrder.OP_RefundAmt,
                        OP_Current_Refund = patientTestOrder.OP_Current_Refund,
                        CreateDt = timezoneUtility.Gettimezone(Timezoneid),
                        CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                        ModifyDt = timezoneUtility.Gettimezone(Timezoneid),
                        ModifiedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                        IsCreditBill = patientTestOrder.IsCreditBill,
                        CorporateId = patientTestOrder.CorporateId
                    };
                    //HospitalMaster MaxOPIDHospital1 = _hospitalRepo.GetMaxOPOrderIDByTimeStamp(MaxOPIDHospital.LastTimeStamp, HospitalId);
                    List<OrderHeader> IsOPOrderIDExists = _orderRepo.IsOPPatOrderIDExist(orderHeader.PatOrderID, HospitalId);
                    //if (MaxOPIDHospital1.HospitalName == "" || MaxOPIDHospital1.HospitalName == null)
                    //{
                    if (IsOPOrderIDExists.Count > 0)
                    {
                        MaxOPIDHospital = _hospitalRepo.GetMaxIDByHospital(HospitalId);
                        if (MaxOPIDHospital.OPOrderPrefix == "" || MaxOPIDHospital.OPOrderPrefix == null)
                            MaxOPIDHospital.OPOrderPrefix = "OP";

                        OPOrderId = MaxOPIDHospital.MaxOPOrderID + 1;
                        orderHeader.PatOrderID = MaxOPIDHospital.OPOrderPrefix + OPOrderId.ToString();
                    }

                    //}
                    PatOrderID = orderHeader.PatOrderID;
                    bool isHeaderSuccess = _orderRepo.CreateNewOrderHeader(orderHeader);
                    if (isHeaderSuccess)
                    {
                        _hospitalRepo.UpdateMaxOrderIDByHospital(OPOrderId, HospitalId, "OPOrderID");
                        if (patientTestOrder.OrderDetails.Length > 0)
                        {
                            OrderID = orderHeader.OrderID;
                            for (int count = 0; count < patientTestOrder.OrderDetails.Length; count++)
                            {
                                string ServiceName = patientTestOrder.OrderDetails[count].ServiceName;
                                OrderDetails orderDetails = new OrderDetails()
                                {
                                    OrderId = orderHeader.OrderID,
                                    PatOrderID = orderHeader.PatOrderID,
                                    TestID = patientTestOrder.OrderDetails[count].TestID,
                                    DoctorID = patientTestOrder.OrderDocCode,
                                    DepartmentID = Departmentid,
                                    IsOrderListActive = patientTestOrder.OrderDetails[count].IsOrderListActive,
                                    CreatedDt = timezoneUtility.Gettimezone(Timezoneid),
                                    CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                    ModifiedDt = timezoneUtility.Gettimezone(Timezoneid),
                                    ModifiedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                    ISStat = patientTestOrder.OrderDetails[count].ISStat,
                                    Ordqty = patientTestOrder.OrderDetails[count].Ordqty,
                                    Ordprice = patientTestOrder.OrderDetails[count].Ordprice,
                                    Orddiscount = patientTestOrder.OrderDetails[count].Orddiscount,
                                    Ordtotal = patientTestOrder.OrderDetails[count].Ordtotal,
                                    HospitalID = HospitalId,
                                    PackageID = patientTestOrder.OrderDetails[count].PackageID,
                                    RefferalDoctorID = patientTestOrder.OrderDetails[count].RefferalDoctorID,
                                    RefferalDoctorAmt = patientTestOrder.OrderDetails[count].RefferalDoctorAmt,
                                    PerformingDoctorAmt = patientTestOrder.OrderDetails[count].PerformingDoctorAmt,
                                    PerformingDoctorID = patientTestOrder.OrderDetails[count].PerformingDoctorID
                                };
                                result = _orderRepo.CreateNewOrderDeatils(orderDetails);
                            }
                            OrderPayments orderPayments = new OrderPayments()
                            {
                                OrderID = orderHeader.OrderID,
                                CashReceivedAmt = patientTestOrder.CashReceivedAmt,
                                CreditCardAmt = patientTestOrder.CreditCardAmt,
                                DebitCardAmt = patientTestOrder.DebitCardAmt,
                                ThroughBankAmt = patientTestOrder.ThroughBankAmt,
                                ChequeAmt = patientTestOrder.ChequeAmt,
                                CreditCardNumber = patientTestOrder.CreditCardNumber,
                                DebitCardNumber = patientTestOrder.DebitCardNumber,
                                CreditCardTransactionID = patientTestOrder.CreditCardTransactionID,
                                DebitCardTransactionID = patientTestOrder.DebitCardTransactionID,
                                BankName = patientTestOrder.BankName,
                                BankTransactionID = patientTestOrder.BankTransactionID,
                                ChequeNo = patientTestOrder.ChequeNo,
                                IsActive = true,
                            };
                            int Result = _orderRepo.CreateNewOrderPayment(orderPayments);
                            Result = _orderRepo.UpdateAfterOrderCreate(1, 0, orderHeader.VisitID);
                            if (Result > 0)
                            {
                                Status = 1;
                                StausText = "Save Success";
                            }
                        }
                    }
                    else
                    {
                        Status = 0;
                        StausText = "Logical Error";
                    }
                }
                else
                {
                    OrderHeader orderHeader = new OrderHeader()
                    {
                        PatOrderID = patientTestOrder.PatOrderID,
                        OrderPatID = patientTestOrder.OrderPatID,
                        VisitID = patientTestOrder.VisitID,
                        OrderType = patientTestOrder.OrderType,
                        OrderDocCode = patientTestOrder.OrderDocCode,
                        IsOrderActive = patientTestOrder.IsOrderActive,
                        Ord_Grandtotal = patientTestOrder.Ord_Grandtotal,
                        Ord_Granddiscount = patientTestOrder.Ord_Granddiscount,
                        Ord_GranddistypeID = patientTestOrder.Ord_GranddistypeID,
                        Ord_nettotal = patientTestOrder.Ord_nettotal,
                        Finyear = patientTestOrder.Finyear,
                        RECIEVEDAMT = patientTestOrder.RECIEVEDAMT,
                        PENDINGTOPAY = 0,
                        HospitalID = HospitalId,
                        Currentpendingamount = 0,
                        IsSentforAuthorise = 0,
                        AuthoriseUserCode = patientTestOrder.AuthoriseUserCode,
                        OP_RefundAmt = patientTestOrder.OP_RefundAmt,
                        OP_Current_Refund = patientTestOrder.OP_Current_Refund,
                        CreateDt = timezoneUtility.Gettimezone(Timezoneid),
                        CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                        ModifyDt = timezoneUtility.Gettimezone(Timezoneid),
                        ModifiedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                        IsCreditBill = patientTestOrder.IsCreditBill,
                        CorporateId = patientTestOrder.CorporateId
                    };
                    bool isHeaderSuccess = _orderRepo.UpdateOrderHeader(orderHeader);
                    if (isHeaderSuccess)
                    {
                        if (patientTestOrder.OrderDetails.Length > 0)
                        {
                            OrderID = patientTestOrder.OrderID;
                            for (int count = 0; count < patientTestOrder.OrderDetails.Length; count++)
                            {
                                OrderDetails orderDetails = new OrderDetails()
                                {
                                    OrderId = orderHeader.OrderID,
                                    PatOrderID = orderHeader.PatOrderID,
                                    TestID = patientTestOrder.OrderDetails[count].TestID,
                                    DoctorID = patientTestOrder.OrderDocCode,
                                    DepartmentID = Departmentid,
                                    IsOrderListActive = true,
                                    CreatedDt = timezoneUtility.Gettimezone(Timezoneid),
                                    CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                    ModifiedDt = timezoneUtility.Gettimezone(Timezoneid),
                                    ModifiedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                    ISStat = patientTestOrder.OrderDetails[count].ISStat,
                                    Ordqty = patientTestOrder.OrderDetails[count].Ordqty,
                                    Ordprice = patientTestOrder.OrderDetails[count].Ordprice,
                                    Orddiscount = patientTestOrder.OrderDetails[count].Orddiscount,
                                    Ordtotal = patientTestOrder.OrderDetails[count].Ordtotal,
                                    HospitalID = HospitalId,
                                    PackageID = patientTestOrder.OrderDetails[count].PackageID,
                                    RefferalDoctorID = patientTestOrder.OrderDetails[count].RefferalDoctorID,
                                    RefferalDoctorAmt = patientTestOrder.OrderDetails[count].RefferalDoctorAmt,
                                    PerformingDoctorAmt = patientTestOrder.OrderDetails[count].PerformingDoctorAmt,
                                    PerformingDoctorID = patientTestOrder.OrderDetails[count].PerformingDoctorID
                                };
                                long CheckTestIDExist = _orderRepo.CheckTestIDExist(patientTestOrder.OrderDetails[count].TestID, orderHeader.OrderID);
                                if (CheckTestIDExist == 0)
                                    result = _orderRepo.CreateNewOrderDeatils(orderDetails);
                                else
                                    result = _orderRepo.UpdateOrderDeatils(orderDetails);
                                if (result > 0)
                                    StausText = "Save Success";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Status = 0;
                StausText = "Error";
                _errorlog.WriteErrorLog(ex.InnerException.ToString());
            }
            return Json(StausText);
        }
        [HttpGet]
        public JsonResult GetSendToBillOrderByVistID(string VistID)
        {
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<TestOrderBinding> lstResult = new List<TestOrderBinding>();
            List<DoctorMaster> lstDoctor = new List<DoctorMaster>();
            try
            {
                int OrderID = _orderRepo.GetSendToBillOrderByVistID(VistID);
                lstResult = _orderRepo.GetUnAuthoriseOrderbyID(OrderID);
                lstDoctor = _patientRepo.GetDoctorByHospitalID(HospitalId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new { Test = lstResult, Doctor = lstDoctor });
        }

        [HttpGet]
        public JsonResult GetFeturesBySendToBill()
        {
            long RoleID = Convert.ToInt64(HttpContext.Session.GetString("Roleid"));
            string Status = "";
            try
            {
                bool isFeaturesExists = _userRoleRepo.GetFeaturesByFeatureName(RoleID, "Order", "Save and Collect");
                if (isFeaturesExists)
                    Status = "Yes";
                else
                    Status = "No";
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(Status);
        }
        [HttpGet]
        public JsonResult GetFeturesByOPorderEdit()
        {
            long RoleID = Convert.ToInt64(HttpContext.Session.GetString("Roleid"));
            string Status = "";
            try
            {
                bool isFeaturesExists = _userRoleRepo.GetFeaturesByFeatureName(RoleID, "Order", "OP Order Edit");
                if (isFeaturesExists)
                    Status = "Yes";
                else
                    Status = "No";
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(Status);
        }
        [HttpGet]
        public JsonResult GetFeturesByIPorderEdit()
        {
            long RoleID = Convert.ToInt64(HttpContext.Session.GetString("Roleid"));
            string Status = "";
            try
            {
                bool isFeaturesExists = _userRoleRepo.GetFeaturesByFeatureName(RoleID, "Order", "IP Order Edit");
                if (isFeaturesExists)
                    Status = "Yes";
                else
                    Status = "No";
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(Status);
        }
        #endregion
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
        #region OrderEdit
        [HttpGet]
        public JsonResult GetOrderByEdit(string FromDate, string ToDate, long ClinicID)

        {
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            int UserID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));// add userseqid ticket no 225
            List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");// add userseqid ticket no 225
            ClinicID = logins[0].ClinicID;// add userseqid ticket no 225
            List<OrderEditHeader> lstResult = new List<OrderEditHeader>();

            DateTime ExDate = DateTime.Now;
            DateTime StDate = GetDataformat(FromDate, ExDate);
            FromDate = StDate.ToString("yyyy-MM-dd 00:00:00");
            StDate = GetDataformat(ToDate, ExDate);
            ToDate = StDate.ToString("yyyy-MM-dd 23:59:59");
            try
            {
                lstResult = _orderRepo.GetOrderByEdit(FromDate, ToDate, HospitalId, ClinicID);
                lstResult = lstResult.Where(x => x.Ord_Grandtotal == x.RECIEVEDAMT).ToList();
                lstResult = lstResult.Where(x => x.CreditCardAmt == 0).ToList();
                lstResult = lstResult.Where(x => x.DebitCardAmt == 0).ToList();
                lstResult = lstResult.Where(x => x.ThroughBankAmt == 0).ToList();
                lstResult = lstResult.Where(x => x.ChequeAmt == 0).ToList();
                //   lstResult.Where(w => w.RECIEVEDAMT == w.RECIEVEDAMT).ToList().ForEach(i => i.Ord_Grandtotal = i.RECIEVEDAMT);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpGet]
        public JsonResult GetOrderDtlsByEdit(long OrderID)
        {
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<OrderEditDtls> lstDtl = new List<OrderEditDtls>();
            List<OrderEditHeader> lstHdr = new List<OrderEditHeader>();
            List<DoctorMaster> lstDoctor = new List<DoctorMaster>();
            try
            {
                lstDtl = _orderRepo.GetOrderDtlsByEdit(OrderID);
                lstHdr = _orderRepo.GetOrderHdrByEdit(OrderID);
                lstDoctor = _patientRepo.GetDoctorByHospitalID(HospitalId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new { Header = lstHdr, Details = lstDtl, Doctor = lstDoctor });
        }
        [HttpPost]
        public JsonResult OrderEditSave([FromBody] OPorderEditInfo oPorderEditInfo)
        {
            string Result = "";
            try
            {
                if (oPorderEditInfo.OrderEditDtls.Length > 0)
                {
                    OrderEditHeader orderEditHeader = new OrderEditHeader()
                    {
                        Ord_Grandtotal = oPorderEditInfo.Ord_Grandtotal,
                        Ord_Granddiscount = oPorderEditInfo.Ord_Granddiscount,
                        Ord_nettotal = oPorderEditInfo.Ord_nettotal,
                        RECIEVEDAMT = oPorderEditInfo.RECIEVEDAMT,
                        Currentpendingamount = oPorderEditInfo.Currentpendingamount,
                        OP_Current_Refund = oPorderEditInfo.OP_Current_Refund,
                        ModifyDt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        ModifiedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                        OrderID = oPorderEditInfo.OrderID
                    };
                    int RCount = _orderRepo.UpdateOrderHdrByID(orderEditHeader);
                    if (RCount > 0)
                    {
                        for (int Count = 0; Count < oPorderEditInfo.OrderEditDtls.Length; Count++)
                        {
                            OrderEditDtls orderEditDtls = oPorderEditInfo.OrderEditDtls[Count];
                            orderEditDtls.ModifyDt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                            orderEditDtls.ModifiedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));
                            int DtlCount = _orderRepo.UpdateOrderDtlBySeqID(orderEditDtls);
                            if (DtlCount > 0)
                                Result = "Save Success";
                        }
                        OrderPayments orderPayments = new OrderPayments()
                        {
                            CashReceivedAmt = oPorderEditInfo.CashReceivedAmt,
                            CreditCardAmt = oPorderEditInfo.CreditCardAmt,
                            DebitCardAmt = oPorderEditInfo.DebitCardAmt,
                            ThroughBankAmt = oPorderEditInfo.ThroughBankAmt,
                            ChequeAmt = oPorderEditInfo.ChequeAmt,
                            OrderID = oPorderEditInfo.OrderID
                        };
                        int PaymentCount = _orderRepo.UpdateOrderPaymentByOrderID(orderPayments);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(Result);
        }
        [HttpGet]
        public JsonResult GetAdmissionInfoByFinalBillAdmitID(int AdmitID)
        {
            List<AdmissionInfo> lstResult = new List<AdmissionInfo>();
            long HospitalId = 0;
            try
            {
                HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _orderRepo.GetAdmissionInfoByFinalBillAdmitID(AdmitID, HospitalId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpGet]
        public JsonResult GetPatientClinicIDByVisitID(string VisitID)
        {
            string Result = "0";
            try
            {
                long PatClinicID = _patientRepo.GetPatientClinicIDByVisitID(VisitID);
                List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
                long ClinicID = logins[0].ClinicID;
                if (PatClinicID.Equals(ClinicID))
                    Result = "1";
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(Result);
        }
        #endregion

        [HttpGet]
        public IActionResult GetTodayPatientsQueue(
        [FromQuery] string startDatetime,
        [FromQuery] string endDatetime)
        {
            try
            {
                var result = _orderRepo.GetTodayPatientsQueue(startDatetime, endDatetime);
                return Ok(result);
            }
            catch (Exception ex)
            {
                // Optional: log error if needed
                return StatusCode(500, "An error occurred while retrieving data.");
            }
        }

        //public class OrderModel : PageModel
        //{
        //    private readonly EmrDataSource _context;

        //    public OrderHeaderEntity[] Orders { get; set; }

        //    public int? TemplateId { get; set; }
        //    public OrderModel(EmrDataSource EmrDataSource)
        //    {
        //        _context = EmrDataSource;
        //    }
        //    public async Task<IActionResult> OnGetAsync()
        //    {
        //        /*var orderHeader = _context.OrderHeader;
        //        var waParameter = _context.WhatsAppParameter.Where(p=>p.TemplateKey!.Key == "order");

        //        var query = from oh in orderHeader
        //                    join wap in waParameter on oh.OrderId equals wap.ForeignKey
        //                    select oh;*/
        //        TemplateId = (await _context.WhatsAppTemplateHeader.FirstOrDefaultAsync(p => p.Key == Constants.WhatsApp.Templates.Order))?.Id;

        //        Orders = await _context.OrderHeader.Take(10).OrderByDescending(p => p.OrderId).ToArrayAsync();
        //        return Page();
        //    }
        //}


        //whatsappp orderReprint


        //[Route("api/[controller]")]
        //[ApiController]
        //public class LinkController : ControllerBase
        //{
        //    private readonly IEmrSqlDataSource _dataSource;
        //    public LinkController(IEmrSqlDataSource appDataSource)
        //    {
        //        _dataSource = appDataSource;
        //    }

        //    private async Task<WhatsAppParameterEntity> Create(WhatsAppParameterEntity parameter)
        //    {
        //        await _dataSource.WhatsAppParameter.AddAsync(parameter);
        //        await _dataSource.SaveChangesAsync();
        //        return parameter;
        //    }

        //    [HttpGet]
        //    public async Task<IActionResult> Get(int? templateId, long key)
        //    {
        //        var entity = await _dataSource.WhatsAppParameter.Where(p => p.TemplateKeyId == templateId && p.ForeignKey == key)
        //        .FirstOrDefaultAsync() ?? await Create(new WhatsAppParameterEntity
        //        {
        //            TemplateKeyId = templateId,
        //            ForeignKey = key,
        //        });

        //        //var template = await _appDbContext.WhatsAppTemplateHeader.Where(p => p.Id == templateId).FirstOrDefaultAsync();

        //        return new JsonResult(new { Id = entity.RowGuid, Path = "/StaticView" });
        //    }

        //    [HttpGet("OrderReprintwhatsapp")]
        //    public async Task<IActionResult> LinkToWhatsApp(int? templateId, long key)
        //    {
        //        var entity = await _dataSource.WhatsAppParameter.Where(p => p.TemplateKeyId == templateId && p.ForeignKey == key)
        //        .FirstOrDefaultAsync() ?? await Create(new WhatsAppParameterEntity
        //        {
        //            TemplateKeyId = templateId,
        //            ForeignKey = key,
        //        });

        //        if ((await _dataSource.WhatsAppTemplateHeader.FirstOrDefaultAsync(p => p.Id == templateId))?.Key == "Order")
        //        {
        //            var order = await _dataSource.OrderHeader.Where(p => p.OrderId == entity.ForeignKey).FirstOrDefaultAsync();

        //            var template = await _dataSource.WhatsAppTemplate.FirstOrDefaultAsync(p => p.TemplateKeyId == templateId && p.HospitalId == (order!.HospitalId ?? 0) && p.ClinicId == (order.ClinicId ?? 0));

        //            var fmtString = template == null ? BusinessResource.template_order_bill : (template.FormatString ?? string.Empty);

        //            return new JsonResult(new
        //            {
        //                Phone = "918110864268",
        //                Message = string.Format(fmtString,
        //                "Ramakrishnan",
        //                "Number ***",
        //                $"Hospital {order?.HospitalId}",
        //                $"https://localhost:7029/static?templateId={templateId}&id={entity.RowGuid} | https://viyaltech.com/static?templateId={templateId}&id={entity.RowGuid}")
        //            });
        //        }

        //        return new JsonResult(new
        //        {
        //            Phone = "918110864268",
        //            Message = "ERROR"
        //        });
        //    }
        //}

        [HttpGet]
        public async Task<JsonResult> GetIPManagementDetailsbyPatientID(string PatID, string AdmitID)
        {
            List<IPStatementView> lstResult = new List<IPStatementView>();

            try
            {

                lstResult = _orderRepo.GetIPManagementDetailsbyPatientID(PatID, AdmitID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpGet]
        public async Task<JsonResult> GetIPManagementDetailsbyOrderID(string PatID, string AdmitID, int OrderID)
        {
            List<IPStatementView> lstResult = new List<IPStatementView>();
            List<TestView> lstPackageTest = new List<TestView>();

            try
            {

                lstResult = _orderRepo.GetIPManagementDetailsbyOrderID(PatID, AdmitID, OrderID);
           
                foreach (var result in lstResult)
                {
                    if (result.PackageID > 0)
                    {
                        result.Tests = _orderRepo.GetPackageTestDetails(result.PackageID, result.HospitalID);
                    }
                    else if (result.ProfileID > 0)
                    {
                        result.Tests = _orderRepo.GetProfileTestDetails(result.ProfileID, result.HospitalID);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpGet]
        public async Task<JsonResult> GetIPManagementServiceViewByPatientID(string PatID, string AdmitID)
        {
            List<IPStatementView> lstResult = new List<IPStatementView>();

            try
            {

                lstResult = _orderRepo.GetIPManagementServiceViewByPatientID(PatID, AdmitID);
                foreach (var result in lstResult)
                {
                    if (result.PackageID > 0)
                    {
                        result.Tests = _orderRepo.GetPackageTestDetails(result.PackageID, result.HospitalID);
                    }
                    else if (result.ProfileID > 0)
                    {
                        result.Tests = _orderRepo.GetProfileTestDetails(result.ProfileID, result.HospitalID);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpGet]
        public async Task<JsonResult> GetIPManagementServiceDetailsByPatientID(string PatID, string AdmitID,int ServiceID)
        {
            List<IPStatementView> lstResult = new List<IPStatementView>();

            try
            {

                lstResult = _orderRepo.GetIPManagementServiceDetailsByPatientID(PatID, AdmitID, ServiceID);
                foreach (var result in lstResult)
                {
                    if (result.PackageID > 0)
                    {
                        result.Tests = _orderRepo.GetPackageTestDetails(result.PackageID, result.HospitalID);
                    }
                    else if (result.ProfileID > 0)
                    {
                        result.Tests = _orderRepo.GetProfileTestDetails(result.ProfileID, result.HospitalID);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
    }
}