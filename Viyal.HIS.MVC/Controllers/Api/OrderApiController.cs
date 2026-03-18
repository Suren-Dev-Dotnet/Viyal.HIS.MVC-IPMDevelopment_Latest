using BizLayer.Domain;
using BizLayer.Interface;
using BizLayer.Utilities;
using Emr_web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using BizLayer.Domain.EVitalRx.Request;
using BizLayer.Domain.EVitalRx.Response;
using Microsoft.Extensions.Primitives;
using Emr_web.Common;
using System.Collections.Generic;
using Viyal.HIS.Core.Services.Knockdok.Order;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using Microsoft.AspNetCore.Http;
using System.Security;
using System;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Model;
using Org.BouncyCastle.Tls;



//using BizLayer.Domain;
//using BizLayer.Domain.EVitalRx.Request;
//using BizLayer.Domain.EVitalRx.Response;
//using BizLayer.Interface;
//using BizLayer.Utilities;
//using Emr_web.Common;
//using Emr_web.Models;
//using Microsoft.AspNetCore.Mvc;
//using System.Data;
//using System.Globalization;
//using System.Text;
//using System.Text.RegularExpressions;
//using Viyal.HIS.Core.Services.Knockdok.Order;


namespace Emr_web.Controllers.Api
{
    [Produces("application/json")]
    [Route("api/OrderApi")]
    public class OrderApiController : Controller
    {
        private readonly IDBConnection _IDBConnection;
        private readonly IErrorlog _errorlog;
        private readonly IOrderRepo _orderRepo;
        private IPatientRepo _patientRepo;
        private readonly IHospitalRepo _hospitalRepo;
        private ICorporateMasterRepo _corporateMasterRepo;
        private readonly IFinalBillRepo _finalBillRepo;
        private readonly IUserRoleRepo _userRoleRepo;
        private readonly IWorkflowRepo _workflowRepo;
        private readonly IInvestRepo _investrepo;
        private readonly IEmrRepo _emrRepo;
        private IConfiguration _configuration;
        private IMobileUserRepo _mobileUserRepo;
        private IPatientAppointmentRepo _patientAppointmentRepo;
        private readonly IEVitalRxRepo _eVitalRxRepo;


        private readonly IOrderService _orderService;

        public OrderApiController(IDBConnection dBConnection, IErrorlog errorlog, IOrderRepo orderRepo, IPatientRepo patientRepo,
            IHospitalRepo hospitalRepo, ICorporateMasterRepo corporateMasterRepo, IFinalBillRepo finalBillRepo, IUserRoleRepo userRoleRepo,
            IWorkflowRepo workflowRepo, IInvestRepo investRepo, IEmrRepo emrRepo, IConfiguration configuration, IMobileUserRepo mobileUserRepo,
            IPatientAppointmentRepo patientAppointmentRepo, IEVitalRxRepo eVitalRxRepo, IOrderService orderService)
        {
            _IDBConnection = dBConnection;
            _errorlog = errorlog;
            _orderRepo = orderRepo;
            _patientRepo = patientRepo;
            _hospitalRepo = hospitalRepo;
            _corporateMasterRepo = corporateMasterRepo;
            _finalBillRepo = finalBillRepo;
            _userRoleRepo = userRoleRepo;
            _workflowRepo = workflowRepo;
            _investrepo = investRepo;
            _emrRepo = emrRepo;
            _configuration = configuration;
            _mobileUserRepo = mobileUserRepo;
            _patientAppointmentRepo = patientAppointmentRepo;
            _eVitalRxRepo = eVitalRxRepo;
        }
        [HttpGet("GetOrderStatus")]
        public OrderStatus[] GetOrderStatus()
        {
            List<OrderStatus> lstorderstatus = new List<OrderStatus>();
            try
            {
                lstorderstatus = _orderRepo.GetOrderStatus();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstorderstatus.ToArray();
        }   
        [HttpGet("GetSpecialityStatus")]
        public SpecialityMaster[] GetSpecialityStatus()
        {
            List<SpecialityMaster> lstorderstatus = new List<SpecialityMaster>();
            try
            {
                lstorderstatus = _orderRepo.GetAllSpeciality();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstorderstatus.ToArray();
        }
        [HttpGet("GetDepartmentByHospitalID")]
        public DepartmentMaster[] GetDepartmentByHospitalID()
        {
            List<DepartmentMaster> lstorderstatus = new List<DepartmentMaster>();
            try
            {
                lstorderstatus = _orderRepo.GetDepartmentByHospitalID();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstorderstatus.ToArray();
        }
        [HttpGet("GetOrderTestBySearch")]
        public List<TestBinding> GetOrderTestBySearch(string Search)
        {
            List<TestBinding> lstResult = new List<TestBinding>();
            //string EnteredName = GetEnteredData();
            //if (EnteredName == "tolower")
            //    EnteredName = null;
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            lstResult = _orderRepo.GetOrderTestBySearch(Search, HospitalId);
            return lstResult;
        }

        [HttpGet("GetCorporateOrderTestBySearch")]
        public List<TestBinding> GetCorporateOrderTestBySearch(string Search)
        {
            List<TestBinding> lstResult = new List<TestBinding>();
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            lstResult = _orderRepo.GetCorporateOrderTestBySearch(Search, HospitalId);
            return lstResult;
        }

        [HttpGet("GetPackageBySearch")]
        public List<PackageHeader> GetPackageBySearch()
        {
            List<PackageHeader> lstResult = new List<PackageHeader>();
            string EnteredName = GetEnteredData();
            if (EnteredName == "tolower")
                EnteredName = null;
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            lstResult = _orderRepo.GetPackageBySearch(EnteredName, HospitalId);
            return lstResult;
        }
        private string GetEnteredData()
        {
            string Data = "";
            try
            {
                var query = Request.Query;
                string filter = query["$filter"];
                Match matchString = Regex.Match(filter, @"'(.*)',tolower");
                string[] seperators = { "(", ")", ",", "'", "'" };
                string[] split = matchString.Value.Split(seperators, StringSplitOptions.RemoveEmptyEntries);
                string QueryString = split[0];
                Data = QueryString;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Data;
        }
        [HttpPost("CancelService")]
        public JsonResult CancelService([FromBody] PatientTestOrderView patientTestOrder)
        {
            string result = "";
            long HospitalId = 0;
            bool IsRefundUpdate = true;

            try
            {
                TimezoneUtility timezoneUtility = new TimezoneUtility();
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                long UserSeqId = Convert.ToInt64(HttpContext.Session.GetString("Userseqid"));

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
                    if (patientTestOrder.OrderID != 0)
                    {
                        if (patientTestOrder.OrderDetails.Length > 0)
                        {
                            if (patientTestOrder.GroupId == 0 && patientTestOrder.CorporateId == 0 && patientTestOrder.RECIEVEDAMT > 0)
                            {
                                Refund refund = new Refund()
                                {
                                    OrderID = patientTestOrder.OrderID,
                                    PatientId = patientTestOrder.OrderPatID,
                                    Refund_NetAmt = patientTestOrder.RECIEVEDAMT,
                                    Refund_CollectedAmt = patientTestOrder.RECIEVEDAMT,
                                    Refund_PendingAmt = patientTestOrder.PENDINGTOPAY,
                                    CASH_Payed = patientTestOrder.CashReceivedAmt,
                                    CCARD_Payed = patientTestOrder.CreditCardAmt,
                                    DCARD_Payed = patientTestOrder.DebitCardAmt,
                                    Bank_Payed = patientTestOrder.ThroughBankAmt,
                                    Cheque_Payed = patientTestOrder.ChequeAmt,
                                    CreditCardNo = patientTestOrder.CreditCardNumber,
                                    DebitCardNo = patientTestOrder.DebitCardNumber,
                                    CCardTransactionID = Convert.ToInt32(patientTestOrder.CreditCardTransactionID),
                                    DCardTransactionID = Convert.ToInt32(patientTestOrder.DebitCardTransactionID),
                                    BankName = patientTestOrder.BankName,
                                    BankTransanctionID = Convert.ToInt32(patientTestOrder.BankTransactionID),
                                    ChequeNo = Convert.ToInt32(patientTestOrder.ChequeNo),
                                    ChequeDate = patientTestOrder.ChequeDate,
                                    HospitalID = HospitalId,
                                    CreatedBy = UserSeqId,
                                    CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid),
                                    IsActive = true,
                                    PatOrderID = patientTestOrder.PatOrderID,
                                    RefundVoucherID = patientTestOrder.RefundVoucherID
                                };

                                long RefundId = _orderRepo.CreateOrderCancelNewRefund(refund);
                            }

                            if (patientTestOrder.GroupId > 0 || patientTestOrder.CorporateId > 0)
                                IsRefundUpdate = false;

                            for (int d = 0; d < patientTestOrder.OrderDetails.Length; d++)
                            {
                                OrderDetails OrdDtl = new OrderDetails()
                                {
                                    OrderId = patientTestOrder.OrderID,
                                    TestID = patientTestOrder.OrderDetails[d].TestID,
                                    CancelReason = patientTestOrder.OrderDetails[d].CancelReason,
                                    TestAmount = patientTestOrder.OrderDetails[d].TestAmount,
                                    ModifiedBy = Convert.ToInt32(UserSeqId),
                                    ModifiedDt = timezoneUtility.Gettimezone(Timezoneid),
                                };                               
                                if (IsRefundUpdate)
                                {
                                    _orderRepo.UpdateTestCancelDetails(OrdDtl, IsRefundUpdate);
                                    _orderRepo.UpdateDueAndRefundAmount(OrdDtl);
                                }
                                else
                                {
                                    _orderRepo.UpdateDueTestCancelDetails(OrdDtl, patientTestOrder.GroupId, IsRefundUpdate);
                                }
                                _orderRepo.UpdateCancelledTestsInNumericResult(OrdDtl, HospitalId);
                                _orderRepo.UpdateLandingScreenForCancelledTests(OrdDtl, HospitalId);
                            }

                            if (IsRefundUpdate)
                            {
                                _orderRepo.UpdateDifferenceRefundAmount(patientTestOrder.OrderID, patientTestOrder.RECIEVEDAMT, patientTestOrder.AmountToPay);                             
                            }

                            result = "Success";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
           //// return result patientTestOrder.OrderID;
            return Json (new { Result= result, orderID = patientTestOrder.OrderID });

        }
        [HttpGet("GetClinicByHospitalID")]
        public List<ClinicMaster> GetClinicByHospitalID()
        {
            List<ClinicMaster> lstClinic = new List<ClinicMaster>();
            try
            {
                long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstClinic = _patientRepo.GetClinicByHospitalID(HospitalId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstClinic;
        }
        [HttpGet("CreateOrUpdateClinicPin")]
        public bool CreateOrUpdateClinicPin(long ClinicId)
        {
            long result = 0;
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            try
            {
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";

                OrderScreenPin orderScreenPin = new OrderScreenPin()
                {
                    ClinicId = ClinicId,
                    UserId = Convert.ToInt64(HttpContext.Session.GetString("Userseqid")),
                    CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid),
                    ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid)
                };
                result = _orderRepo.CreateOrUpdateClinicPin(orderScreenPin);
                if (result > 0)
                {
                    return true;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return false;
        }
        [HttpGet("GetClinicPin")]
        public JsonResult GetPinnedClinic()
        {
            long UserId = 0;
            List<OrderScreenPin> lstPinClinic = new List<OrderScreenPin>();
            try
            {
                UserId = Convert.ToInt64(HttpContext.Session.GetString("Userseqid"));
                lstPinClinic = _orderRepo.GetPinnedClinic(UserId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstPinClinic);
        }
        [HttpGet("DeleteOrderByOrderID")]
        public JsonResult DeleteOrderByOrderID(int OrderID)
        {
            string Status = "";
            try
            {
                int Result = _orderRepo.DeleteOrderByOrderID(OrderID);
                if (Result > 0)
                    Status = "Save Success";
                else
                    Status = "Logical Error";
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(Status);
        }
        [HttpGet("PrintDueList")]
        public JsonResult PrintDueList(string Fromdate, string Todate, string Search, string Days, string PatientType,int pageIndex, string RowCount, long ClinicID)
        {
            string PrintResult = "";
            List<DuePatient> DuePatientList = new List<DuePatient>();
            StringBuilder sb = new StringBuilder();
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            List<HospitalMaster> lstHospital = new List<HospitalMaster>();
            List<IPFinalBillHeader> lstIPFinalBill = new List<IPFinalBillHeader>();

            try
            {
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                int UserID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));// add userseqid ticket no 225
                List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");// add userseqid ticket no 225
                ClinicID = logins[0].ClinicID;// add userseqid ticket no 225

                //lstHospital = _hospitalRepo.GetHospitalDetails(HospitalID);
                lstHospital = _hospitalRepo.GetClinicByClinicID(ClinicID); //ticket no 298 print header clinic wise change

                var imageString = "";

                if (lstHospital[0].HospitalLogo != null)
                {
                    imageString = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(lstHospital[0].HospitalLogo));
                }

                sb.Append("<table style='width:100%;'>");
                sb.Append("<tr>");
                sb.Append("<td style = 'width:60%'>");
                sb.Append("<table>");
                sb.Append("<tr>");
                //sb.Append("<td  style='border-left-color: white;border-right-color: white;border-top-color: white;'><img src='" + imageString + "' width='90%' style='margin-left: 25px;'></td>");

                sb.Append("<tr>");
                sb.Append("<td style='text-align:left;font-size:20px;width:100%;'>" + lstHospital[0].ClinicName + "</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='text-align:left;font-size:15px;width:100%;'>" + lstHospital[0].ClinicAddress + "</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='text-align:left;font-size:15px;width:100%;'>" + lstHospital[0].ClinicAddress1 + "," + lstHospital[0].ClinicAddress2 + "</td>");
                sb.Append("</tr>");
                if (lstHospital[0].ClinicPin != "" || lstHospital[0].ClinicCity != "")
                {
                    sb.Append("<tr>");
                    if (lstHospital[0].ClinicAddress2 != "" && lstHospital[0].City != "")
                    {
                        sb.Append("<td style='text-align:left;font-size:15px;width:100%;'>" + lstHospital[0].City + "-" + lstHospital[0].ClinicPin + "</td> ");
                    }
                    else if (lstHospital[0].ClinicAddress2 != "")
                    {
                        sb.Append("<td style='text-align:left;font-size:15px;width:100%;'>" + lstHospital[0].City + "</td> ");
                    }
                    else
                    {
                        sb.Append("<td style='text-align:left;font-size:15px;width:100%;'>" + lstHospital[0].ClinicPin + "</td> ");
                    }
                    sb.Append("</tr>");
                }


                sb.Append("</tr>");
                sb.Append("</table>");
                sb.Append("</td>");
                sb.Append("<td style = 'width:60%'>");
                sb.Append("<table style='width:100%;'> ");



                sb.Append("<td style = 'width:60%'>");
                sb.Append("<table>");

                sb.Append("<tr>");

                sb.Append("<tr>");
                if (lstHospital[0].ClinicLandlineNo != "" && lstHospital[0].ClinicLandlineNo1 != "" && lstHospital[0].ClinicMobileNo != "")
                {
                    sb.Append("<td style='text-align:left;font-size:15px;width:100%;'>Tel: " + lstHospital[0].ClinicLandlineNo + "," + lstHospital[0].ClinicLandlineNo1 + "," + lstHospital[0].ClinicMobileNo + "</td>");
                }
                else if (lstHospital[0].ClinicLandlineNo != "" || lstHospital[0].ClinicLandlineNo1 != "")
                {
                    sb.Append("<td style='text-align:left;font-size:15px;width:100%;'>Tel: " + lstHospital[0].ClinicLandlineNo + "," + lstHospital[0].ClinicLandlineNo1 + "</td>");

                }
                else
                {
                    sb.Append("<td style='text-align:left;font-size:15px;width:100%;'>Tel: " + lstHospital[0].ClinicMobileNo + "</td>");

                }

                sb.Append("</tr>");
                if (lstHospital[0].EmailAddress != "")
                {
                    sb.Append("<tr>");
                    sb.Append("<td style='text-align:left;font-size:15px;width:100%;'>Email:");
                    sb.Append(lstHospital[0].EmailAddress);
                    sb.Append("</td>");
                    sb.Append("</tr>");
                }
                if (lstHospital[0].HospitalWebsite1 != "")
                {
                    sb.Append("<tr>");
                    sb.Append("<td style='text-align:left;font-size:15px;width:100%;'>");
                    sb.Append(lstHospital[0].HospitalWebsite1);
                    sb.Append("</td>");
                    sb.Append("</tr>");
                }

                sb.Append("</table>");
                sb.Append("</td>");






                sb.Append("</tr>");
                sb.Append("</table>");
                sb.Append("</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td colspan='3' style='font-weight: bold;border-top: solid 1px black;'></td>");
                sb.Append("</tr>");
                sb.Append("</table>");
                //sb.Append("<table>");
                //sb.Append("</table>");

                if (PatientType == "OP")
                {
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
                    DuePatientList = _orderRepo.GetTodayDuePatientsSearch(Fromdate, Todate, Search, Days, PatientType, RowCount, pageIndex, out int i, HospitalID, ClinicID);

                    sb.Append("<table style='width:100%;font-family:serif;'>");
                    //sb.Append("<thead>");
                    //sb.Append("<tr>");
                    //sb.Append("<td colspan='12' style='border-top:1px solid black'></td>");
                    //sb.Append("</tr>");
                    sb.Append("<tr>");
                    sb.Append("<td style='font-size:10px;'>SNO</td>");
                    sb.Append("<td style='font-size:10px;'>UHID</td>");
                    sb.Append("<td style='font-size:10px;'>PATIENT NAME</td>");
                    sb.Append("<td style='font-size:10px;'>TYPE</td>");
                    sb.Append("<td style='font-size:10px;'>BILL NO</td>");
                    sb.Append("<td style='text-align:center;font-size:10px;'>INV DATE</td>");
                    sb.Append("<td style='text-align:right;font-size:10px;'>INV VALUE</td>");
                    sb.Append("<td style='text-align:right;font-size:10px;'>DISCOUNT</td>");
                    sb.Append("<td style='text-align:right;font-size:10px;'>COLLECTED</td>");
                    //sb.Append("<td style='text-align:right;font-size:10px;'>DUE COLLECTED</td>");
                    sb.Append("<td style='text-align:right;font-size:10px;'>PENDING DUE</td>");
                    sb.Append("</tr>");
                    sb.Append("<tr>");
                    sb.Append("<td colspan='12' style='border-top:1px solid black;'></td>");
                    sb.Append("</tr>");
                    //sb.Append("</thead>");
                    sb.Append("<tbody>");

                    for (int a = 0; a < DuePatientList.Count; a++)
                    {
                        DuePatient duePatient = DuePatientList[a];
                        int SNO = a + 1;

                        sb.Append("<tr>");
                        sb.Append("<td style='font-size:10px;'>" + SNO + "</td>");
                        sb.Append("<td style='font-size:10px;'>" + duePatient.PatientID + "</td>");
                        sb.Append("<td style='font-size:10px;'>" + duePatient.PatientName + "</td>");
                        sb.Append("<td style='font-size:10px;'>OP</td>");
                        //sb.Append("<td style='display:none;'>" + duePatient.OrderID + "</td>");
                        sb.Append("<td style='font-size:10px;'>" + duePatient.PatOrderID + "</td>");
                        sb.Append("<td style='text-align:center;font-size:10px;'>" + duePatient.OrderDate + "</td>");
                        sb.Append("<td style='text-align:right;font-size:10px;'>" + duePatient.TotalAmount + "</td>");
                        sb.Append("<td style='text-align:right;font-size:10px;'>" + duePatient.TotalDiscount + "</td>");
                        sb.Append("<td style='text-align:right;font-size:10px;'>" + duePatient.TotalPaid + "</td>");
                        //sb.Append("<td style='text-align:right;font-size:10px;'>" + duePatient.DueCollected + "</td>");
                        sb.Append("<td style='text-align:right;font-size:10px;'>" + duePatient.Due + "</td>");
                        //sb.Append("<td style='display:none;'>" + duePatient.DoctorID + "</td>");
                        //sb.Append("<td style='display:none;'>" + duePatient.VisitID + "</td>");
                        //sb.Append("<td style='display:none;'>" + duePatient.PatSeqID + "</td>");
                        //sb.Append("<td style='display:none;'>" + duePatient.NetTotal + "</td>");
                        sb.Append("</tr>");
                    }
                    sb.Append("</tbody>");
                }
                else if (PatientType == "IP")
                {
                    DateTime ExDate = DateTime.Now;
                    DateTime StartDate = GetDataformat(Fromdate, ExDate);
                    DateTime EndDate = GetDataformat(Todate, ExDate);
                    Fromdate = StartDate.ToString("yyyy-MM-dd 00:00:00");
                    Todate = EndDate.ToString("yyyy-MM-dd 23:59:59");                   
                    lstIPFinalBill = _finalBillRepo.GetFinalBillDueAmountByDate(Fromdate, Todate,HospitalID, ClinicID,RowCount, pageIndex, out int i);

                    if (lstIPFinalBill.Count > 0)
                    {
                        sb.Append("<table style='width:100%;font-family:serif;'>");
                        //sb.Append("<thead>");
                        //sb.Append("<tr>");
                        //sb.Append("<td colspan='9' style='border-top:1px solid black'></td>");
                        //sb.Append("</tr>");
                        sb.Append("<tr>");
                        sb.Append("<td style='font-size:10px;'>SNO</td>");
                        sb.Append("<td style='font-size:10px;'>UHID</td>");
                        sb.Append("<td style='font-size:10px;'>PATIENT NAME</td>");
                        sb.Append("<td style='font-size:10px;'>BILL NO</td>");
                        sb.Append("<td style='font-size:10px;'>DATE</td>");
                        sb.Append("<td style='font-size:10px;text-align:right;'>INV VALUE</td>");
                        sb.Append("<td style='font-size:10px;text-align:right;'>DISCOUNT</td>");
                        sb.Append("<td style='font-size:10px;text-align:right;'>COLLECTED</td>");
                        sb.Append("<td style='font-size:10px;text-align:right;'>PENDING DUE</td>");
                        sb.Append("</tr>");
                        sb.Append("<tr>");
                        sb.Append("<td colspan='9' style='border-top:1px solid black'></td>");
                        sb.Append("</tr>");
                        //sb.Append("</thead>");
                        sb.Append("<tbody>");

                        for (int a = 0; a < lstIPFinalBill.Count; a++)
                        {
                            IPFinalBillHeader iPFinalBillHeader = lstIPFinalBill[a];
                            int SNO = a + 1;
                            var HIS_IP_Final_NetAmt = iPFinalBillHeader.HIS_IP_Final_NetAmt;
                            var HIS_CurrentPendingAmount = iPFinalBillHeader.HIS_CurrentPendingAmount;
                            var Collected = HIS_IP_Final_NetAmt - HIS_CurrentPendingAmount;
                            sb.Append("<tr>");
                            sb.Append("<td style='font-size:10px;'>" + SNO + "</td>");
                            sb.Append("<td style='font-size:10px;'>" + iPFinalBillHeader.HIS_IP_Final_PatID + "</td>");
                            sb.Append("<td style='font-size:10px;'>" + iPFinalBillHeader.PatinetName + "</td>");
                            sb.Append("<td style='font-size:10px;'>" + iPFinalBillHeader.HIS_IP_Final_BillID + "</td>");
                            sb.Append("<td style='font-size:10px;'>" + iPFinalBillHeader.HIS_IP_CreateDTtm + "</td>");
                            sb.Append("<td style='font-size:10px;text-align:right;'>" + iPFinalBillHeader.HIS_IP_Final_Amount + "</td>");
                            sb.Append("<td style='font-size:10px;text-align:right;'>" + iPFinalBillHeader.HIS_IP_Final_Tot_Disc + "</td>");
                            sb.Append("<td style='font-size:10px;text-align:right;'>" + Collected + "</td>");
                            sb.Append("<td style='font-size:10px;text-align:right;'>" + iPFinalBillHeader.HIS_CurrentPendingAmount + "</td>");
                            sb.Append("</tr>");
                        }
                        sb.Append("</tbody>");
                    }
                }

                sb.Append("</table>");
                PrintResult = sb.ToString();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(PrintResult);
        }

        [HttpGet("GetCompanyOrderByTestID")]
        public JsonResult GetCompanyOrderByTestID(long TestId, long CompanyID)
        {
            long HospitalId = 0;
            List<TestOrderBinding> lstResult = new List<TestOrderBinding>();
            List<DoctorMaster> lstDoctor = new List<DoctorMaster>();
            List<TestOrderBinding> lstClincResult = new List<TestOrderBinding>();
            string Gender = "";
            try
            {
                HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                Gender = "General";
                long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
                if (CompanyID > 0)
                {
                    lstResult = _orderRepo.GetGroupOrderTestByTestID(TestId, HospitalId, Gender, CompanyID, ClinicID);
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

                lstDoctor = _patientRepo.GetDoctorByHospitalID(HospitalId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new { Test = lstResult, Doctor = lstDoctor });
        }
        public class GroupRegistrationModel
        {
            public List<PatientView> patientView { get; set; }
            public PatientTestOrderView patientTestOrder { get; set; }
        }

        [HttpPost("RegisterCompanyGroupPatient")]
        public async Task<JsonResult> RegisterCompanyGroupPatient([FromBody] GroupRegistrationModel groupRegistration)
        {
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            PatientRequest PatientData = new PatientRequest();
            //bool result = false;
            string result = "";
            string OrderPrintHtml = "";
            long HospitalID = 0;
            long ClinicID = 0;
            int UserID = 0;
            //string VisitID = "";
            //string PatientID = "";
            int status = 0;
            string statusText = "";
            long orderID = 0;
            string patOrderID = "";
            bool validation = false;
            try
            {
                if (groupRegistration != null)
                {
                    List<PatientView> model = groupRegistration.patientView;
                    PatientTestOrderView patientTestOrder = groupRegistration.patientTestOrder;
                    List<(string VisitID, string PatientID, PatientTestOrderView Order)> ordersToCreate = new List<(string, string, PatientTestOrderView)>();
                    string Timezoneid = HttpContext.Session.GetString("TimezoneID") ?? "India Standard Time";
                    string CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                    string ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                    ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
                    HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                    UserID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));
                    if (model != null && model.Count > 0)
                    {
                        for (int a = 0; a < model.Count; a++)
                        {
                            PatientView patientView = model[a];
                            patientView.ClinicID = ClinicID;
                            patientView.PatientTypeID = 2;

                            string PatientID = "";
                            string VisitID = "";

                            if (!string.IsNullOrWhiteSpace(patientView.PatientID))
                            {
                                if (_patientRepo.IsPatientExists(patientView.PatientID, HospitalID))
                                {
                                    PatientID = patientView.PatientID;
                                    if (!_patientRepo.IsTodayDocPatientExists(patientView.PatientID, (int)patientView.DoctorID, CreatedDatetime))
                                    {
                                        InsertNewVisit(patientView, out VisitID);
                                    }
                                }
                            }
                            else
                            {
                                PatientData.First_name = patientView.FirstName;
                                PatientData.Last_name = patientView.SecondName;
                                PatientData.Gender = patientView.Gender;
                                PatientData.Mobile = patientView.MobileNumber.ToString();
                                PatientData.Dob = patientView.BirthDate;
                                PatientData.Blood_group = patientView.BloodGroup.ToString();
                                PatientData.Hospital_id = HospitalID;
                                PatientData.Clinic_id = ClinicID;

                                if (_eVitalRxRepo.ValidateEvitalRxIntegrationEnabled(patientView.ClinicID))
                                {
                                    EVitalRxResponse<PatientResponse>? patientDetail = await _eVitalRxRepo.AddPatient(PatientData);
                                    if (patientDetail != null && patientDetail.Data != null)
                                        patientView.EVitalRxPatientID = patientDetail.Data.Patient_id;
                                }
                                InsertNewPatient(patientView, out VisitID, out PatientID);
                                result += $"{patientView.FirstName} Successfully Registered - {PatientID} \n";
                            }

                            if (!string.IsNullOrWhiteSpace(PatientID) && !string.IsNullOrWhiteSpace(VisitID))
                            {
                                ordersToCreate.Add((VisitID, PatientID, patientTestOrder));
                            }
                        }

                        foreach (var order in ordersToCreate)
                        {
                            patientTestOrder.VisitID = order.VisitID;
                            patientTestOrder.OrderPatID = order.PatientID;

                            CreateNewCompanyGroupOrder(patientTestOrder, out status, out statusText, out orderID, out patOrderID, out validation);

                            if (!validation)
                            {
                                string PrintHtml = GetOrderReprint(orderID);
                                if (!string.IsNullOrEmpty(PrintHtml))
                                {
                                    OrderPrintHtml += PrintHtml;
                                    OrderPrintHtml += "<div style='page-break-after: always;'></div>";
                                }
                            }

                            result += $"Order Created For {order.PatientID} - {patOrderID} \n";
                        }

                        _patientRepo.DeleteGroupDraftPatientByUser(UserID, model[0].GroupId, ModifiedDatetime, ClinicID, HospitalID);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(new { OrderPrintHtml, validation });
        }


        [HttpPost("OrderSelfGroupPatient")]
        public async Task<JsonResult> OrderSelfGroupPatient([FromBody] GroupRegistrationModel groupRegistration)
        {
            string OrderPrintHtml = "";
            long HospitalID = 0;
            long ClinicID = 0;
            int UserID = 0;
            string VisitID = "";
            string PatientID = "";
            int status = 0;
            string statusText = "";
          
            string patOrderID = "";
            long patSeqID = 0;
            int DoctorId = 0;
            bool validation = false;

            try
            {
                if (groupRegistration != null)
                {
                    List<PatientView> model = groupRegistration.patientView;
                    PatientTestOrderView patientTestOrder = groupRegistration.patientTestOrder;
                    List<OrderHeader> lstresult = new List<OrderHeader>();
                    List<OrderHeader> Lst = new List<OrderHeader>();
                    string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                    if (string.IsNullOrEmpty(Timezoneid))
                        Timezoneid = "India Standard Time";
                    TimezoneUtility timezoneUtility = new TimezoneUtility();
                    string CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                    ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
                    HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                    UserID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));                
                        DataTable dtResult = new DataTable();
                        if (model != null && model.Count > 0)
                        {
                            foreach (var patientView in model)
                            {
                                dtResult = _patientRepo.GetPatientByID(patientView.PatientID, HospitalID);
                                if (dtResult.Rows.Count > 0)
                                {
                                    // Ensure you are initializing details properly
                                    PatientRegistrationDetails details = new PatientRegistrationDetails();

                                    for (int count = 0; count < dtResult.Rows.Count; count++)
                                    {
                                        details.PatSeqID = Convert.ToInt64(dtResult.Rows[count]["PatSeqID"]);
                                        details.DoctorID = Convert.ToInt32(dtResult.Rows[count]["DoctorID"]);
                                    }

                                    // Fetch VisitID using the PatSeqID and DoctorID
                                    details.VisitID = _patientRepo.GetVisitid(details.PatSeqID, details.DoctorID);

                                    if (!string.IsNullOrWhiteSpace(patientView.PatientID) && !string.IsNullOrWhiteSpace(details.VisitID))
                                    {
                                        PatientID = patientView.PatientID;

                                        // Create order and generate print details
                                        patientTestOrder.VisitID = details.VisitID;
                                        patientTestOrder.OrderPatID = PatientID;
                                        JsonResult jsonResult = CreateNewPatSelfOrder(patientTestOrder, out validation);
                                    if (validation == true)
                                    {
                                        validation = true;
                                    }
                                    else
                                    {
                                        if (jsonResult.Value != null)
                                        {
                                            // Use dynamic to parse the JsonResult
                                            dynamic result = jsonResult.Value;

                                            // Check if the orderID exists in the result
                                            if (result.orderID != null)
                                            {
                                                long orderID = result.orderID;

                                                // Now pass the orderID to GetOrderReprint
                                                string PrintHtml = GetOrderReprint(orderID);
                                                if (PrintHtml != "")
                                                {
                                                    OrderPrintHtml += PrintHtml;
                                                    OrderPrintHtml += "<div style='page-break-after: always;'></div>";
                                                }
                                            }
                                        }
                                    }
                                    
                                    }
                                }
                            }
                        }              
                    
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
       
            }

            return Json(new { OrderPrintHtml, validation });
        }

        [HttpPost("RegisterSelfGroupPatient")]
        public async Task<JsonResult> RegisterSelfGroupPatient([FromBody] GroupRegistrationModel groupRegistration)
        {
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            PatientRequest PatientData = new PatientRequest();

            string result = "";
            long HospitalID = 0;
            long ClinicID = 0;
            int UserID = 0;
            string VisitID = "";
            string PatientID = "";

            try
            {
                if (groupRegistration != null)
                {
                    List<PatientView> model = groupRegistration.patientView;
                    List<PatientView> updatedPatients = new List<PatientView>();
                    string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                    if (Timezoneid == "" || Timezoneid == null)
                        Timezoneid = "India Standard Time";
                    string CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                    string ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                    ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
                    HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                    UserID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));
                    if (model != null && model.Count > 0)
                    {
                        List<string> conflictPatients = new List<string>();
                        foreach (var patientView in model)
                        {
                            if (!string.IsNullOrWhiteSpace(patientView.PatientID))
                            {
                                if (_patientRepo.IsPatientExists(patientView.PatientID, HospitalID))
                                {
                                    if (_patientRepo.IsTodayDocPatientExists(patientView.PatientID, (int)patientView.DoctorID, CreatedDatetime))
                                    {
                                        conflictPatients.Add($"Patient {patientView.FirstName} (ID: {patientView.PatientID}) is already registered with the same Doctor today.");
                                    }
                                }
                            }
                        }
                        if (conflictPatients.Count > 0)
                        {
                            string errorMessage = "Registration cannot proceed because the following patients are already registered:\n" +
                                                  string.Join("\n", conflictPatients);
                            return Json(new { success = false, message = errorMessage });
                        }

                        for (int a = 0; a < model.Count; a++)
                        {
                            PatientView patientView = model[a];
                            patientView.ClinicID = ClinicID;
                            patientView.PatientTypeID = 1;
                            if (!string.IsNullOrWhiteSpace(patientView.PatientID))
                            {
                                if (_patientRepo.IsPatientExists(patientView.PatientID, HospitalID))
                                {
                                    PatientID = patientView.PatientID;
                                    InsertNewVisit(patientView, out VisitID);
                                }
                                else
                                {
                                    // Register the patient as new
                                    PatientData.First_name = patientView.FirstName;
                                    PatientData.Last_name = patientView.SecondName;
                                    PatientData.Gender = patientView.Gender;
                                    PatientData.Mobile = patientView.MobileNumber.ToString();
                                    PatientData.Dob = patientView.BirthDate;
                                    PatientData.Blood_group = patientView.BloodGroup.ToString();
                                    PatientData.Hospital_id = HospitalID;
                                    PatientData.Clinic_id = ClinicID;
                                    if (_eVitalRxRepo.ValidateEvitalRxIntegrationEnabled(patientView.ClinicID))
                                    {
                                        EVitalRxResponse<PatientResponse>? patientDetail = await _eVitalRxRepo.AddPatient(PatientData);
                                        if (patientDetail != null && patientDetail.Data != null)
                                            patientView.EVitalRxPatientID = patientDetail.Data.Patient_id;
                                    }
                                    InsertNewPatient(patientView, out VisitID, out PatientID);
                                    result += $"{patientView.FirstName} Successfully Registered - {PatientID} \n";
                                }
                            }
                            else
                            {

                                PatientData.First_name = patientView.FirstName;
                                PatientData.Last_name = patientView.SecondName;
                                PatientData.Gender = patientView.Gender;
                                PatientData.Mobile = patientView.MobileNumber.ToString();
                                PatientData.Dob = patientView.BirthDate;
                                PatientData.Blood_group = patientView.BloodGroup.ToString();
                                PatientData.Hospital_id = HospitalID;
                                PatientData.Clinic_id = ClinicID;
                                if (_eVitalRxRepo.ValidateEvitalRxIntegrationEnabled(patientView.ClinicID))
                                {
                                    EVitalRxResponse<PatientResponse>? patientDetail = await _eVitalRxRepo.AddPatient(PatientData);
                                    if (patientDetail != null && patientDetail.Data != null)
                                        patientView.EVitalRxPatientID = patientDetail.Data.Patient_id;
                                }
                                InsertNewPatient(patientView, out VisitID, out PatientID);

                                result += $"{patientView.FirstName} Successfully Registered - {PatientID} \n";
                                patientView.PatientID = PatientID;
                            }
                            updatedPatients.Add(patientView);
                        }
                        _patientRepo.DeleteGroupDraftPatientByUser(UserID, model[0].GroupId, ModifiedDatetime, ClinicID, HospitalID);
                    }
                    return Json(new { success = true, message = result, updatedPatients });
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
                return Json(new { success = false, message = "An error occurred during registration." });
            }

            return Json(new { success = false, message = "No data provided." });
        }

        // [HttpPost("RegisterSelfGroupPatient")]
        // public async Task<JsonResult> RegisterSelfGroupPatient([FromBody] GroupRegistrationModel groupRegistration)
        // {
        //     TimezoneUtility timezoneUtility = new TimezoneUtility();
        //     PatientRequest PatientData = new PatientRequest();

        //     string result = "";

        //     long HospitalID = 0;
        //     long ClinicID = 0;
        //     int UserID = 0;
        //     string VisitID = "";
        //     string PatientID = "";



        //     try
        //     {
        //         if (groupRegistration != null)
        //         {
        //             List<PatientView> model = groupRegistration.patientView;
        //             List<PatientView> updatedPatients = new List<PatientView>();
        //             List<string> conflictPatients = new List<string>();
        //             string Timezoneid = HttpContext.Session.GetString("TimezoneID");
        //             if (Timezoneid == "" || Timezoneid == null)
        //                 Timezoneid = "India Standard Time";
        //             string CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid);
        //             string ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid);
        //             ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
        //             HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
        //             UserID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));
        //             if (model != null && model.Count > 0)
        //             {



        //                 for (int a = 0; a < model.Count; a++)
        //                 {
        //                     PatientView patientView = model[a];
        //                     patientView.ClinicID = ClinicID;
        //                     patientView.PatientTypeID = 1;

        //                     if (!string.IsNullOrWhiteSpace(patientView.PatientID))
        //                     {
        //                         if (_patientRepo.IsPatientExists(patientView.PatientID, HospitalID))
        //                         {
        //                             PatientID = patientView.PatientID;



        //                             if (!_patientRepo.IsTodayDocPatientExists(patientView.PatientID, (int)patientView.DoctorID, CreatedDatetime))
        //                             {
        //                                 InsertNewVisit(patientView, out VisitID);

        //                             }
        //                             else
        //                             {
        //                                 conflictPatients.Add($"Patient {patientView.FirstName} (ID: {patientView.PatientID}) is already registered with the same Doctor today.");
        //                             }

        //                         }
        //                         else
        //                         {
        //                             // Register the patient as new
        //                             PatientData.First_name = patientView.FirstName;
        //                             PatientData.Last_name = patientView.SecondName;
        //                             PatientData.Gender = patientView.Gender;
        //                             PatientData.Mobile = patientView.MobileNumber.ToString();
        //                             PatientData.Dob = patientView.BirthDate;
        //                             PatientData.Blood_group = patientView.BloodGroup.ToString();
        //                             PatientData.Hospital_id = HospitalID;
        //                             PatientData.Clinic_id = ClinicID;

        //                             if (_eVitalRxRepo.ValidateEvitalRxIntegrationEnabled(patientView.ClinicID))
        //                             {
        //                                 EVitalRxResponse<PatientResponse>? patientDetail = await _eVitalRxRepo.AddPatient(PatientData);
        //                                 if (patientDetail != null && patientDetail.Data != null)
        //                                     patientView.EVitalRxPatientID = patientDetail.Data.Patient_id;
        //                             }
        //                             InsertNewPatient(patientView, out VisitID, out PatientID);
        //                             result += $"{patientView.FirstName} Successfully Registered - {PatientID} \n";
        //                         }
        //                     }
        //                     else
        //                     {

        //                         PatientData.First_name = patientView.FirstName;
        //                         PatientData.Last_name = patientView.SecondName;
        //                         PatientData.Gender = patientView.Gender;
        //                         PatientData.Mobile = patientView.MobileNumber.ToString();
        //                         PatientData.Dob = patientView.BirthDate;
        //                         PatientData.Blood_group = patientView.BloodGroup.ToString();
        //                         PatientData.Hospital_id = HospitalID;
        //                         PatientData.Clinic_id = ClinicID;

        //                         if (_eVitalRxRepo.ValidateEvitalRxIntegrationEnabled(patientView.ClinicID))
        //                         {
        //                             EVitalRxResponse<PatientResponse>? patientDetail = await _eVitalRxRepo.AddPatient(PatientData);
        //                             if (patientDetail != null && patientDetail.Data != null)
        //                                 patientView.EVitalRxPatientID = patientDetail.Data.Patient_id;
        //                         }
        //                         InsertNewPatient(patientView, out VisitID, out PatientID);

        //                         result += $"{patientView.FirstName} Successfully Registered - {PatientID} \n";
        //                         patientView.PatientID = PatientID;
        //                     }
        //                     updatedPatients.Add(patientView);
        //                     if (conflictPatients.Count > 0)
        //                     {
        //                         string errorMessage = "Registration cannot proceed because the following patients are already registered:\n" +
        //                                               string.Join("\n", conflictPatients);
        //                         return Json(new { success = false, message = errorMessage });
        //                     }
        //                 }
        //                 _patientRepo.DeleteGroupDraftPatientByUser(UserID, model[0].GroupId, ModifiedDatetime, ClinicID, HospitalID);
        //             }
        //             return Json(new { success = true, message = result, updatedPatients });
        //         }
        //     }
        //     catch (Exception ex)
        //     {
        //         _errorlog.WriteErrorLog(ex.ToString());
        //         return Json(new { success = false, message = "An error occurred during registration." });
        //     }

        //return Json(new { success = false, message = "No data provided." });

        // }
        public JsonResult CreateNewPatSelfOrder([FromBody] PatientTestOrderView patientTestOrder, out bool validation)
        {
            int Status = 0;
            string StausText = "";
            int result = 0;
            long OrderID = 0;
            int SampleCount = 0;
            int RadiologyCount = 0;
            List<TestView> lsttest = new List<TestView>();
            List<TestView> lstprofiletest = new List<TestView>();
            List<OrderHeader> lstresult = new List<OrderHeader>();
            bool isFeaturesExists = false;
            long LandingScreen = 0;
            long RoleID = Convert.ToInt64(HttpContext.Session.GetString("Roleid"));
            isFeaturesExists = _userRoleRepo.GetFeaturesByFeatureName(RoleID, "Lab Workflow", "Sample Collection");
            long OPOrderId = 0;
            string PatOrderID = "";
            validation = false;
            bool Validation = false;
            try
            {
                int Departmentid = _investrepo.GetDepartmentid(patientTestOrder.OrderDocCode);
                TimezoneUtility timezoneUtility = new TimezoneUtility();
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                string CurrentDateTime = timezoneUtility.Gettimezone(Timezoneid);
                int HospitalId = Convert.ToInt16(HttpContext.Session.GetString("Hospitalid"));
                long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
                int UserID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));
                lstresult = _orderRepo.DuplicateValidation(patientTestOrder.OrderPatID, patientTestOrder.VisitID, UserID, CurrentDateTime, HospitalId, ClinicID);
                if (lstresult.Count > 0)
                {
                    validation = true;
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
                        List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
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
                                                    long ResultCount = 0;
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
                                                                    long ResultCount = 0;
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
                                                                long ResultCount = 0;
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
                                                        long ResultCount = 0;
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


                                            long ResultCount = 0;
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
                        if (isHeaderSuccess)
                        {
                            if (patientTestOrder.OrderDetails.Length > 0)
                            {
                                OrderID = patientTestOrder.OrderID;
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
                                                long ResultCount = 0;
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
                                                                long ResultCount = 0;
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
                                                            long ResultCount = 0;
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
                                                    long ResultCount = 0;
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
                                        long ResultCount = 0;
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
            return Json(new { status = Status, statusText = StausText, orderID = OrderID, patOrderID = PatOrderID, Validation = validation });
        }

        [HttpPost("CreateNewCorporateBill")]
        public JsonResult CreateNewCorporateBill([FromBody] PatientTestOrderView patientTestOrder)
        {
            int Status = 0;
            string StausText = "";
            int result = 0;
            long OrderID = 0;
            long RoleID = Convert.ToInt64(HttpContext.Session.GetString("Roleid"));
            long OPOrderId = 0;
            string PatOrderID = "";
            string OrderPrintHtml = "";
            List<OrderHeader> lstresult = new List<OrderHeader>();
            bool validation = false;
            try
            {

                if (patientTestOrder.GroupId > 0 && patientTestOrder.OrderID == 0)
                {
                    int Departmentid = _investrepo.GetDepartmentid(patientTestOrder.OrderDocCode);
                    TimezoneUtility timezoneUtility = new TimezoneUtility();
                    string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                    if (Timezoneid == "" || Timezoneid == null)
                        Timezoneid = "India Standard Time";
                    string CurrentDateTime = timezoneUtility.Gettimezone(Timezoneid);
                    int HospitalId = Convert.ToInt16(HttpContext.Session.GetString("Hospitalid"));
                    long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
                    int UserID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));

                    lstresult = _orderRepo.CorporateDuplicateValidation(patientTestOrder.GroupId, UserID, CurrentDateTime, HospitalId, ClinicID);
                    if (lstresult.Count > 0)
                    {
                        validation = true;
                    }
                    else
                    {
                        HospitalMaster MaxOPIDHospital = _hospitalRepo.GetMaxIDByHospital(HospitalId);

                        OPOrderId = MaxOPIDHospital.MaxOPOrderID + 1;
                        if (MaxOPIDHospital.OPOrderPrefix == "" || MaxOPIDHospital.OPOrderPrefix == null)
                            MaxOPIDHospital.OPOrderPrefix = "OP";

                        // patientTestOrder.PatOrderID = MaxOPIDHospital.OPOrderPrefix + OPOrderId.ToString();
                        List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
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
                                patientTestOrder.PatOrderID = lstConfig[0].Prefix + NameSpace + MaxCount;
                            }
                            else
                            {
                                lstConfig = _patientRepo.GetClinicConfigByID("OPOrderID", ClinicID, HospitalId);
                                long MaxCount = lstConfig[0].MaxCount + 1;
                                patientTestOrder.PatOrderID = lstConfig[0].Prefix + NameSpace + MaxCount;
                            }
                        }
                        OrderHeader orderHeader = new OrderHeader()
                        {
                            PatOrderID = patientTestOrder.PatOrderID,
                            OrderPatID = patientTestOrder.GroupId.ToString(),
                            VisitID = "",
                            OrderType = patientTestOrder.OrderType,
                            OrderDocCode = 0,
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
                            OP_RefundAmt = 0,
                            OP_Current_Refund = 0,
                            CreateDt = timezoneUtility.Gettimezone(Timezoneid),
                            CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                            ModifyDt = timezoneUtility.Gettimezone(Timezoneid),
                            ModifiedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                            IsCreditBill = false,
                            CorporateId = 0,
                            IsCompanyBill = patientTestOrder.IsCompanyBill,
                            GroupId = patientTestOrder.GroupId,
                            IsCorporateBill = true,
                            AgreementDate = DateTime.ParseExact(patientTestOrder.AgreementDate, "dd/MM/yyyy", null).ToString("yyyy-MM-dd"),
                            AgreementTime = patientTestOrder.AgreementTime,
                            ServiceFromDate = DateTime.ParseExact(patientTestOrder.ServiceFromDate, "dd/MM/yyyy", null).ToString("yyyy-MM-dd"),
                            ServiceToDate = DateTime.ParseExact(patientTestOrder.ServiceToDate, "dd/MM/yyyy", null).ToString("yyyy-MM-dd")
                        };
                        List<OrderHeader> IsOPOrderIDExists = _orderRepo.IsOPPatOrderIDExist(orderHeader.PatOrderID, HospitalId);
                        if (IsOPOrderIDExists.Count > 0)
                        {
                            MaxOPIDHospital = _hospitalRepo.GetMaxIDByHospital(HospitalId);
                            if (MaxOPIDHospital.OPOrderPrefix == "" || MaxOPIDHospital.OPOrderPrefix == null)
                                MaxOPIDHospital.OPOrderPrefix = "OP";

                            OPOrderId = MaxOPIDHospital.MaxOPOrderID + 1;
                            orderHeader.PatOrderID = MaxOPIDHospital.OPOrderPrefix + OPOrderId.ToString();
                        }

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
                                if (Result > 0)
                                {
                                    Status = 1;
                                    StausText = "Save Success";

                                    string PrintHtml = GetCorporateOrderPrint(OrderID);
                                    if (PrintHtml != "")
                                    {
                                        OrderPrintHtml += PrintHtml;
                                        OrderPrintHtml += "<div style='page-break-after: always;'></div>";
                                    }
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
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new { OrderPrintHtml, validation });          
        }

        private void CreateNewCompanyGroupOrder(PatientTestOrderView patientTestOrder, out int status, out string statusText,
            out long orderID, out string patOrderID,out bool validation)
        {
            int Status = 0;
            string StausText = "";
            int result = 0;
            long OrderID = 0;
            int SampleCount = 0;
            int RadiologyCount = 0;
            List<TestView> lsttest = new List<TestView>();
            List<TestView> lstprofiletest = new List<TestView>();
            List<OrderHeader> lstresult = new List<OrderHeader>();
            bool isFeaturesExists = false;
            long LandingScreen = 0;
            long RoleID = Convert.ToInt64(HttpContext.Session.GetString("Roleid"));
            isFeaturesExists = _userRoleRepo.GetFeaturesByFeatureName(RoleID, "Lab Workflow", "Sample Collection");
            long OPOrderId = 0;
            string PatOrderID = "";
            status = 0;
            statusText = "";
            orderID = 0;
            patOrderID = "";
            validation = false;
            bool Validation = false;
            try
            {
                int Departmentid = _investrepo.GetDepartmentid(patientTestOrder.OrderDocCode);

                TimezoneUtility timezoneUtility = new TimezoneUtility();

                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                string CurrentDateTime = timezoneUtility.Gettimezone(Timezoneid);
                int HospitalId = Convert.ToInt16(HttpContext.Session.GetString("Hospitalid"));
                long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
                int UserID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));
                lstresult = _orderRepo.DuplicateValidation(patientTestOrder.OrderPatID, patientTestOrder.VisitID, UserID, CurrentDateTime, HospitalId, ClinicID);
                if (lstresult.Count > 0)
                {
                    validation = true;
                }
                else
                {
                    if (patientTestOrder.OrderID == 0)
                    {
                        HospitalMaster MaxOPIDHospital = _hospitalRepo.GetMaxIDByHospital(HospitalId);

                        OPOrderId = MaxOPIDHospital.MaxOPOrderID + 1;
                        if (MaxOPIDHospital.OPOrderPrefix == "" || MaxOPIDHospital.OPOrderPrefix == null)
                            MaxOPIDHospital.OPOrderPrefix = "OP";

                        //patientTestOrder.PatOrderID = MaxOPIDHospital.OPOrderPrefix + OPOrderId.ToString();   Ticket No 527 
                        List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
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
                                patientTestOrder.PatOrderID = lstConfig[0].Prefix + NameSpace + MaxCount;
                            }
                            else
                            {
                                lstConfig = _patientRepo.GetClinicConfigByID("OPOrderID", ClinicID, HospitalId);
                                long MaxCount = lstConfig[0].MaxCount + 1;
                                patientTestOrder.PatOrderID = lstConfig[0].Prefix + NameSpace + MaxCount;
                            }
                        }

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
                            IsCreditBill = false,
                            CorporateId = 0,
                            IsCompanyBill = true,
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
                                                long ResultCount = 0;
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
                                                                long ResultCount = 0;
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
                                                            long ResultCount = 0;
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
                                                    long ResultCount = 0;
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


                                        long ResultCount = 0;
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
                                LandingScreen = _workflowRepo.UpdateSampleOrder(SampleTestCount, SampleCount, OrderID, UserID);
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

            status = Status;
            statusText = StausText;
            orderID = OrderID;
            patOrderID = PatOrderID;
            validation = Validation;

            //return Json(new { status = Status, statusText = StausText, orderID = OrderID, patOrderID = PatOrderID });
        }
        private void InsertNewPatient(PatientView model, out string VisitID, out string PatientID)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            Patient patient = new Patient();
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            PatientID = "";
            VisitID = "";
            try
            {
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");

                if (string.IsNullOrWhiteSpace(model.PatientID))
                {

                    List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
                    HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                    long ClinicID = logins[0].ClinicID;
                    List<ClinicConfig> lstConfig = _patientRepo.GetClinicConfigByID("PatientID", ClinicID, HospitalID);
                    string NameSpace = _patientRepo.GetNameSpace("PatientID");
                    if (lstConfig.Count > 0)
                    {
                        byte[] LastTimeStamp = lstConfig[0].LastTimeStamp;
                        lstConfig = _patientRepo.GetClinicConfigTimeStamp("PatientID", ClinicID, HospitalID, LastTimeStamp);
                        if (lstConfig.Count > 0)
                        {
                            long MaxCount = lstConfig[0].MaxCount + 1;
                            patient.PatientID = lstConfig[0].Prefix + NameSpace + MaxCount;
                        }
                        else
                        {
                            lstConfig = _patientRepo.GetClinicConfigByID("PatientID", ClinicID, HospitalID);
                            long MaxCount = lstConfig[0].MaxCount + 1;
                            patient.PatientID = lstConfig[0].Prefix + NameSpace + MaxCount;
                        }
                    }
                    model.PatientID = patient.PatientID;
                    PatientID = patient.PatientID;
                }
                else
                    patient.PatientID = model.PatientID;
                patient.FirstName = model.FirstName;
                patient.SecondName = model.SecondName;
                patient.Gender = model.Gender;
                string DOB = model.BirthDate;
                if (!string.IsNullOrWhiteSpace(model.BirthDate))
                {
                    DateTime ageDate = DateTime.Now;
                    DateTime dob1 = GetDataformat(model.BirthDate, ageDate);
                    patient.BirthDate = dob1;
                }
                patient.PhoneNumber = model.PhoneNumber;
                if (model.MobileNumber != null)
                    patient.MobileNumber = (long)model.MobileNumber;
                patient.RelationType = model.RelationType;
                patient.RelationName = model.RelationName;
                patient.PatientAddress1 = model.PatientAddress1;
                patient.PatientAddress2 = model.PatientAddress2;
                if (model.City != null)
                    patient.City = (int)model.City;
                if (model.State != null)
                    patient.State = (int)model.State;
                if (model.Country != null)
                    patient.Country = (int)model.Country;
                patient.CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                patient.ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                patient.CreatedUser = HttpContext.Session.GetString("Userseqid");
                patient.ModifiedUser = HttpContext.Session.GetString("Userseqid");
                patient.HospitalID = HttpContext.Session.GetString("Hospitalid");
                patient.IsActive = true;
                patient.CityCode = model.CityCode;
                patient.CountryCode = model.CountryCode;
                patient.RefferdBy = model.RefferdBy;
                patient.RefferalType = model.RefferalType;
                patient.MaritalStatus = model.MaritalStatus;
                patient.Nationality = model.Nationality;
                patient.Occupation = model.Occupation;
                patient.IDcardNumber = model.IDcardNumber;
                patient.IDCardType = model.IDCardType;
                patient.BloodGroup = model.BloodGroup;
                patient.Area = model.Area;
                patient.Title = model.Title;
                patient.ClinicID = model.ClinicID;
                patient.AadharNo = model.AadharNo;
                patient.Passport = model.Passport;
                patient.IsPhotoPresent = model.IsPhotoPresent;

                List<Patient> IsPatientIDExists = _patientRepo.IsPatientIDExists(patient.PatientID, HospitalID);
                if (IsPatientIDExists.Count > 0)
                {
                    patient.PatientID = _patientRepo.AutoGenreationPatientID(HospitalID);
                    model.PatientID = patient.PatientID;
                }
                bool isSuccess = _patientRepo.CreateNewPatient(patient);

                if (isSuccess)
                {
                    _patientRepo.UpdateMaxPatientID(HospitalID);
                    PatientRegistrationDetails details = new PatientRegistrationDetails();
                    details.PatSeqID = patient.PatSeqID;
                    VisitID = Common.CommonSetting.generateStudyID();
                    details.VisitID = VisitID;
                    details.VisitDatetime = timezoneUtility.Gettimezone(Timezoneid);
                    details.VisitType = model.VisitType;
                    if (model.AgeYear != null)
                        details.AgeYear = (int)model.AgeYear;
                    if (model.AgeMonth != null)
                        details.AgeMonth = (int)model.AgeMonth;
                    if (model.AgeDay != null)
                        details.AgeDay = (int)model.AgeDay;
                    if (model.DoctorID != null)
                        details.DoctorID = (int)model.DoctorID;
                    if (model.DeptID != null)
                        details.DeptID = (int)model.DeptID;
                    if (model.SpecialityID != 0)
                        details.SpecialityID = model.SpecialityID;
                    details.ClinicID = model.ClinicID;
                    details.Status = "Checked-In";
                    details.CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                    details.ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                    details.CreatedUser = HttpContext.Session.GetString("Userseqid");
                    details.ModifiedUser = HttpContext.Session.GetString("Userseqid");
                    details.HIS_VisitID = model.HIS_VisitID;
                    details.HIS_DocID = model.HIS_DocID;
                    details.HIS_DeptID = model.HIS_DeptID;
                    details.RefferdBy = model.RefferdBy;
                    details.IsActive = true;
                    details.HIS_PatType = 0;
                    details.PatientTypeID = model.PatientTypeID;
                    details.PRO = model.Pro;
                    details.GroupId = model.GroupId;
                    details.GroupName = model.GroupName;
                    details.StaffID = model.StaffID;
                    details.StaffDepartment = model.StaffDepartment;
                    details.StaffDesignation = model.StaffDesignation;
                    details.StaffAutorizedBy = model.StaffAutorizedBy;
                    details.StaffPhone = model.StaffPhone;

                    int result = _patientRepo.CreateNewVist(details);
                    string EventName = "Patient Registration Success and UHID-" + patient.PatientID;

                    CreateEventManagemnt(EventName);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
        }
        private void InsertNewVisit(PatientView model, out string VisitID)
        {
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            VisitID = "";
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            try
            {
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                DataTable dtResult = _patientRepo.GetPatientByID(model.PatientID, HospitalID);
                long patSeqID = 0;
                if (dtResult.Rows.Count > 0)
                    patSeqID = Convert.ToInt64(dtResult.Rows[0]["PatSeqID"]);

                VisitID = Common.CommonSetting.generateStudyID();
                PatientRegistrationDetails details = new PatientRegistrationDetails();
                details.PatSeqID = patSeqID;
                details.VisitID = VisitID;
                details.VisitDatetime = timezoneUtility.Gettimezone(Timezoneid);
                details.VisitType = model.VisitType;
                if (model.AgeYear != null)
                    details.AgeYear = (int)model.AgeYear;
                if (model.AgeMonth != null)
                    details.AgeMonth = (int)model.AgeMonth;
                if (model.AgeDay != null)
                    details.AgeDay = (int)model.AgeDay;
                if (model.DoctorID != null)
                    details.DoctorID = (int)model.DoctorID;
                if (model.DeptID != null)
                    details.DeptID = (int)model.DeptID;
                if (model.SpecialityID != 0)
                    details.SpecialityID = model.SpecialityID;
                details.PatientID = model.PatientID;
                details.ClinicID = model.ClinicID;
                details.Status = "Checked-In";
                details.CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                details.ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                details.CreatedUser = HttpContext.Session.GetString("Userseqid");
                details.ModifiedUser = HttpContext.Session.GetString("Userseqid");
                details.HIS_VisitID = model.HIS_VisitID;
                details.HIS_DocID = model.HIS_DocID;
                details.HIS_DeptID = model.HIS_DeptID;
                details.IsActive = true;
                details.RefferdBy = 0;
                details.HIS_PatType = 0;
                details.PatientTypeID = model.PatientTypeID;

                details.GroupId = model.GroupId;
                details.GroupName = model.GroupName;
                details.StaffID = model.StaffID;
                details.StaffDepartment = model.StaffDepartment;
                details.StaffDesignation = model.StaffDesignation;
                details.StaffAutorizedBy = model.StaffAutorizedBy;
                details.StaffPhone = model.StaffPhone;

                int result = _patientRepo.CreateNewVist(details);
                string EventName = "Patient Visit Created and UHID-" + model.PatientID;

                CreateEventManagemnt(EventName);

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
        }

        private string GetOrderReprint(long OrderID)
        {
            string PrintResult = "";
            StringBuilder sb = new StringBuilder();
            List<MyPatient> lstresult = new List<MyPatient>();
            List<HospitalMaster> lstHospital = new List<HospitalMaster>();
            List<OrderReprint> lstorder = new List<OrderReprint>();
            List<DueHeader> lstdue = new List<DueHeader>();
            List<OrderReprint> lstorderCancel = new List<OrderReprint>();
            List<TestView> lstPackageTest = new List<TestView>();
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstHospital = _hospitalRepo.GetHospitalDetails(HospitalID);
                lstresult = _orderRepo.GetOrderPatientlist(OrderID, HospitalID);
                lstorder = _orderRepo.GetOrderslist(OrderID, HospitalID);
                lstdue = _orderRepo.GetDueOrderslist(OrderID, HospitalID);
                lstorderCancel = _orderRepo.GetCancelledOrderlist(OrderID, HospitalID);
                //lstorderCancel = lstorder.Where(a => a.IsCancelled).ToList();
                var imageString = "";
                var ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
                if (lstHospital[0].HospitalLogo != null)
                {
                    imageString = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(lstHospital[0].HospitalLogo));
                }
                if (lstresult[0].IsCompanyBill)
                {
                    sb.Append("<table style='width:95%;'");
                    sb.Append("<tr>");
                    sb.Append("<td style = 'width:22%'>");
                    sb.Append("<table ");
                    sb.Append("<tr>");
                    sb.Append("<td style='text-align:left;font-size:20px;'>" + lstHospital[0].HospitalName + "</td>");
                    sb.Append("</tr>");
                    sb.Append("<tr>");
                    sb.Append("<td style='text-align:left;font-size:12px;'>" + lstHospital[0].HospitalAddress + "</td>");
                    sb.Append("</tr>");
                    sb.Append("<tr>");
                    sb.Append("<td style='text-align:left;font-size:12px;'>" + lstHospital[0].HospitalAddress1 + "," + lstHospital[0].HospitalAddress2 + "</td>"); // suren code 
                    sb.Append("</tr>");
                    sb.Append("<tr>");
                    sb.Append("<td style='text-align:left;font-size:12px;'>" + lstHospital[0].City + "-" + lstHospital[0].Pin + "</td>"); // suren code 
                    sb.Append("</tr>");
                    sb.Append("</table>");
                    sb.Append("</td>");
                    sb.Append("<td style = 'width:20%;' >"); // suren code alignment
                    sb.Append("<table ");
                    sb.Append("<tr>");
                    sb.Append("<td style='text-align:left;font-size:12px;'>Tel:" + lstHospital[0].HospitalLandlineNo + "," + lstHospital[0].HospitalLandlineNo1 + "</td>"); // suren code 
                    sb.Append("</tr>");

                    sb.Append("<tr>");
                    sb.Append("<td style='text-align:left;font-size:12px;'>Mobile:" + lstHospital[0].HospitalMobileNo + "</td>"); // suren code 
                    sb.Append("</tr>");

                    if (lstHospital[0].HospitalEmail != "")
                    {
                        sb.Append("<tr>");
                        sb.Append("<td style='text-align:left;font-size:12px;'>" + lstHospital[0].HospitalEmail + "</td>");
                        sb.Append("</tr>");
                    }

                    if (lstHospital[0].HospitalWebsite != "")
                    {
                        sb.Append("<tr>");
                        sb.Append("<td style='text-align:left;font-size:12px;'>" + lstHospital[0].HospitalWebsite + "</td>");
                        sb.Append("</tr>");
                    }
                }
                else
                {
                    lstHospital = _hospitalRepo.GetClinicByClinicID(ClinicID);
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
                    sb.Append("<td style='text-align:left;font-size:12px;'>" + lstHospital[0].ClinicAddress1 + "," + lstHospital[0].ClinicAddress2 + "</td>"); // suren code 
                    sb.Append("</tr>");
                    sb.Append("<tr>");
                    sb.Append("<td style='text-align:left;font-size:12px;'>" + lstHospital[0].City + "-" + lstHospital[0].ClinicPin + "</td>"); // suren code 
                    sb.Append("</tr>");
                    sb.Append("</table>");
                    sb.Append("</td>");
                    sb.Append("<td style = 'width:20%;' >"); // suren code alignment
                    sb.Append("<table ");
                    sb.Append("<tr>");
                    sb.Append("<td style='text-align:left;font-size:12px;'>Tel:" + lstHospital[0].ClinicLandlineNo + "," + lstHospital[0].ClinicLandlineNo1 + "</td>"); // suren code 
                    sb.Append("</tr>");

                    sb.Append("<tr>");
                    sb.Append("<td style='text-align:left;font-size:12px;'>Mobile:" + lstHospital[0].ClinicMobileNo + "</td>"); // suren code 
                    sb.Append("</tr>");

                    if (lstHospital[0].EmailAddress != "")
                    {
                        sb.Append("<tr>");
                        sb.Append("<td style='text-align:left;font-size:12px;'>" + lstHospital[0].EmailAddress + "</td>");
                        sb.Append("</tr>");
                    }

                    if (lstHospital[0].HospitalWebsite1 != "")
                    {
                        sb.Append("<tr>");
                        sb.Append("<td style='text-align:left;font-size:12px;'>" + lstHospital[0].HospitalWebsite1 + "</td>");
                        sb.Append("</tr>");
                    }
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

                if (lstresult.Count > 0)
                {
                    if (lstresult[0].IsCompanyBill)
                    {
                        sb.Append("  <tr>");
                        sb.Append(" <td colspan='3' style='font-size:12px;font-weight: bold;text-align:center;'>(Credit Bill)</td>");
                        sb.Append("</tr>");
                    }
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
                    if (lstresult[0].DoctorName != "")
                    {
                        sb.Append("   <tr>");
                        sb.Append("    <td>Consultant Name</td>");
                        sb.Append("    <td>:</td>");
                        sb.Append("   <td style='font-size:10px;'>" + lstresult[0].OPDoctorName + "</td>");
                        sb.Append("  </tr>");
                    }

                    else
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

                }
                else
                {
                    sb.Append("  <tr>");
                    sb.Append(" <td colspan='3' style='font-weight: bold;border-top: solid 1px black;'></td>");
                    sb.Append("  </tr>");
                    sb.Append("</table>");
                }



                sb.Append("<table style='width:95%' class='OrederReprint'>");
                sb.Append("<tr>");
                sb.Append("<td colspan='7' style='border-top:1px solid black'></td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='font-size:10px;'>SNo</td>");
                sb.Append("<td colspan='2' style='font-size:10px;' >SERVICE</td>");
                sb.Append("<td style='font-size:10px;width:40px;text-align: right;' >QTY</td>");
                sb.Append("<td style='font-size:10px;width:60px;text-align: right;' >RATE</td>");
                sb.Append("<td style='font-size:10px;text-align: right;'>" +
          (lstresult[0].IsCompanyBill ? "" : "<span style='color:red;font-weight:bold;'>*</span>") +
          "DISCOUNT</td>");
                sb.Append("<td style='font-size:10px;text-align: right;' >AMOUNT (Rs)</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append(" <td colspan='7' style='border-top:1px solid black'></td>");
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
                    sb.Append("<td colspan='2' style='font-size:10px;'>" + lstorder[i].TestName + "</td>");
                    sb.Append("<td style='width:10px;font-size:10px;text-align: right;'>" + lstorder[i].Ordqty + " " + lstorder[i].ServiceUom + "</td>");
                    sb.Append("<td style='width:10px;font-size:10px;text-align: right;'>" + lstorder[i].Ordprice + "</td>");
                    sb.Append("<td style='font-size:10px;text-align: right;'>" + lstorder[i].Orddiscount + "</td>");
                    sb.Append("<td style='font-size:10px;text-align: right;' >" + lstorder[i].Ordtotal + "</td>");
                    sb.Append("</tr>");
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
                sb.Append("<td colspan='7' style='border-top:1px solid black'></td>");
                sb.Append("</tr>");
                sb.Append("<tr>");

                double cashamount = Convert.ToDouble(lstorder[0].CashReceivedAmt);
                double grandtotal = Convert.ToDouble(lstorder[0].Ord_Grandtotal);
                double chequeamount = Convert.ToDouble(lstorder[0].ChequeAmt);
                double cardamount = Convert.ToDouble(lstorder[0].CreditCardAmt) + Convert.ToDouble(lstorder[0].DebitCardAmt);
                double granddiscount = Convert.ToDouble(lstorder[0].Ord_Granddiscount);
                double collectedamount = Convert.ToDouble(lstorder[0].RECIEVEDAMT);
                double pendingamount = Convert.ToDouble(lstorder[0].Currentpendingamount);
                double ordnettotal = Convert.ToDouble(lstorder[0].Ord_nettotal);
                double totalrecieved = (ordnettotal - pendingamount);
                double bankamount = Convert.ToDouble(lstorder[0].ThroughBankAmt);
                double RefundAmt = Convert.ToDouble(lstorder[0].OP_Current_Refund);

                if (!lstresult[0].IsCompanyBill && lstorder[0].IsCreditBill == false && cashamount != 0.00)
                {

                    sb.Append("<td colspan='2' style='font-weight:bold;font-size:10px;'>Cash  Amt</td>");
                    sb.Append("<td style='font-weight:bold;font-size:10px;;text-align: right;'>" + cashamount.ToString("0.00") + "/-</td>");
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

                sb.Append("<td style='font-size:10px;text-align: right;'>Total Bill Amt</td>");
                sb.Append("<td style='font-size:10px;text-align: right;'>" + grandtotal.ToString("0.00") + "/-</td>");
                sb.Append("</tr>");
                if (!lstresult[0].IsCompanyBill && lstorder[0].IsCreditBill == false)
                {
                    sb.Append("<tr>");

                    if (chequeamount != 0)
                    {
                        sb.Append("<td colspan='2' style='font-weight:bold;font-size:10px;'>Cheque/Other Cards Amt </td>");
                        sb.Append("<td style='font-weight:bold;font-size:10px;;text-align: right;'>" + chequeamount.ToString("0.00") + "/-</td>");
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
                        sb.Append("<td style='font-size:10px;text-align: right;'>Discount</td>");
                        sb.Append("<td style='font-size:10px;text-align: right;'>" + granddiscount.ToString("0.00") + "/-</td>");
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
                        sb.Append("<td style='font-weight:bold;font-size:10px;text-align: right;'>" + cardamount.ToString("0.00") + "/-</td>");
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
                        sb.Append("<td style='font-weight:bold;font-size:10px;text-align: right;'>" + bankamount.ToString("0.00") + "/-</td>");
                        sb.Append("<td colspan='2'></td>");
                    }

                    sb.Append("<td style='font-size:10px;text-align: right;'>Collected Amt</td>");
                    sb.Append("<td style='font-size:10px;text-align: right;text-align: right;'>" + collectedamount.ToString("0.00") + "/-</td>");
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
                            sb.Append("<td></td>");
                            sb.Append("<td></td>");
                            sb.Append("<td></td>");
                            sb.Append("<td></td>");
                            sb.Append("<td></td>");
                            sb.Append("<td style='font-size:10px;text-align: right;'>Due Collected (Voucher No): " + lstdue[due].Due_VoucherID + "</td>");
                            sb.Append("<td style='font-size:10px;text-align: right;'>" + lstdue[due].Due_NetAmt + "/-</td>");
                            sb.Append("</tr>");
                        }
                    }

                    sb.Append("<tr>");
                    sb.Append("<td colspan='2'></td>");
                    sb.Append("<td></td>");
                    sb.Append("<td colspan='2'></td>");
                    if (pendingamount != 0)
                    {
                        sb.Append("<td style='font-size:10px;font-weight:bold;text-align: right;'>Due Amt</td>");
                        sb.Append("<td style='font-size:10px;text-align: right;'>" + pendingamount.ToString("0.00") + "/-</td>");
                    }
                    sb.Append("</tr>");

                    sb.Append("<tr>");
                    sb.Append("<td colspan='2'></td>");
                    sb.Append("<td></td>");
                    sb.Append("<td colspan='2'></td>");
                    if (RefundAmt != 0)
                    {
                        sb.Append("<td style='font-size:10px;text-align: right;'>Refund Amt</td>");
                        sb.Append("<td style='font-size:10px;text-align: right;'>" + RefundAmt.ToString("0.00") + "/-</td>");
                    }
                    sb.Append("</tr>");
                }

                if (!lstresult[0].IsCompanyBill && lstorder[0].IsCreditBill == false)
                {
                    sb.Append("<tr>");
                    sb.Append("<td></td>");
                    sb.Append("<td style='font-weight:bold;font-size:12px;'>Rupees &nbsp;&nbsp;&nbsp;" + NumberToWords.Amounttowords(totalrecieved) + " only </td>   ");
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



                }

                sb.Append("<tr>");
                sb.Append("<td colspan='7' style='border-top:1px solid black'></td>");
                sb.Append("</tr>");

                sb.Append("</tbody>");
                sb.Append("</table>");

                if (lstorderCancel.Count > 0)
                {
                    double totalcancelledamount = 0;
                    sb.Append("<table style='width:95%' class='OrederReprint'>");
                    sb.Append("<tr>");
                    sb.Append("<td style='font-size:12px;font-weight:bold;'>Cancellation</td>");
                    sb.Append("</tr>");
                    sb.Append("<td colspan='7' style='border-top:1px solid black'></td>");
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
                    sb.Append(" <td colspan='7' style='border-top:1px solid black'></td>");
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

                    sb.Append("<tr>");
                    sb.Append("<td colspan='7' style='border-top:1px solid black'></td>");
                    sb.Append("</tr>");

                    sb.Append("<tr>");
                    sb.Append("<td colspan='5' ></td>");
                    sb.Append("<td style='font-size:10px;'>Total Cancelled Amount </td>");
                    sb.Append("<td style='font-size:10px;text-align: right;'>" + totalcancelledamount + "</td>");
                    sb.Append("</tr>");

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
                if (!lstresult[0].IsCompanyBill)
                {
                    sb.Append("<table style='float: left;font-size:14px;width:60%' >");
                    sb.Append("</tr>");
                    sb.Append("<td colspan='2' style='font-size:12px;text-align:left;'><span style='color:red;font-weight:bold;'>*</span>&nbsp; The amount is only indicative and not directly applied to the line item</td>");
                    sb.Append("<tr>");
                    sb.Append("</table>");
                }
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
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return PrintResult;
        }

        [HttpGet("GetCorpOrderPrint")]
        public JsonResult GetCorpOrderPrint(long OrderID)
        {
            string PrintHtml = "";
            try
            {
                PrintHtml = GetCorporateOrderPrint(OrderID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(PrintHtml);
        }

        //OP DueList
        /*[HttpGet("GetDueOrderslist")]
        public JsonResult GetDueOrderslist(long OrderID)
        {
            //List<OrderReprint> lstorder = new List<OrderReprint>();//------S
           List<DueHeader> list = new List<DueHeader>();
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                list = _orderRepo.GetDueOrderslist(OrderID, HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(list);
        }
           // IP DueList
        [HttpGet("GetIPDueOrderslist")]
        public JsonResult GetIPDueOrderslist(long OrderID)
        {
            List<DueHeader> list = new List<DueHeader>();
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                list = _orderRepo.GetIPDueOrderslist(OrderID, HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(list);
        }*/
        private string GetCorporateOrderPrint(long OrderID)
        {
            string PrintResult = "";
            StringBuilder sb = new StringBuilder();
            List<OrderHeader> lstresult = new List<OrderHeader>();
            List<HospitalMaster> lstHospital = new List<HospitalMaster>();
            List<OrderReprint> lstorder = new List<OrderReprint>();
            List<DueHeader> lstdue = new List<DueHeader>();
            List<OrderReprint> lstorderCancel = new List<OrderReprint>();
            List<TestView> lstPackageTest = new List<TestView>();
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                //List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
                //long ClinicID = logins[0].ClinicID;

                lstresult = _orderRepo.GetCorporateOrderHeader(OrderID, HospitalID);

                if (lstresult != null && lstresult.Count > 0)
                {
                    var firstResult = lstresult.FirstOrDefault();
                    if (firstResult != null)
                    {
                        long ClinicID = firstResult.ClinicID;                        
                        lstHospital = _hospitalRepo.GetClinicList(HospitalID, ClinicID);
                    }
                }



               // lstHospital = _hospitalRepo.GetClinicList(HospitalID, ClinicID);
                //lstresult = _orderRepo.GetCorporateOrderHeader(OrderID, HospitalID);
                lstorder = _orderRepo.GetOrderslist(OrderID, HospitalID);
                lstdue = _orderRepo.GetDueOrderslist(OrderID, HospitalID);
                lstorderCancel = _orderRepo.GetCancelledOrderlist(OrderID, HospitalID);
                var imageString = "";


                //sb.Append("<br /><br /><br /><br /><br />");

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
                sb.Append("<td style='text-align:left;font-size:12px;'>" + lstHospital[0].ClinicAddress1 + ", " + lstHospital[0].ClinicAddress2 + "</td>"); //HospitalAddress // suren code 
                sb.Append("</tr>");
                sb.Append("<tr>");
                //  sb.Append("<td style='text-align:left;font-size:12px;'>" + lstHospital[0].ClinicAddress2 + "</td>");//HospitalAddress1 // suren command
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='text-align:left;font-size:12px;'>" + lstHospital[0].ClinicCity + "-" + lstHospital[0].ClinicPin + "</td>");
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

                if (lstHospital[0].ClinicMobileNo != "")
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
                sb.Append("<tr>");
                sb.Append("<td colspan='7' style='border-top:1px solid black'></td>");
                sb.Append("</tr>");
                sb.Append("<table style='width:95%;'");
                sb.Append("<tr>");
                sb.Append("</tr>");
                sb.Append("</table>");
                if (lstresult.Count > 0)
                {
                    sb.Append("  <tr>");
                    sb.Append(" <td colspan='3' style='font-weight: bold;border-top: solid 1px black;'></td>");
                    sb.Append("  </tr>");
                    sb.Append("</table>");

                    #region Corporate Table 1
                    sb.Append("<table style='width:95%;font-size:12px;' >");
                    sb.Append("<tr style='height: 10px;'>");
                    sb.Append("</tr>");
                    sb.Append("<tr>");
                    sb.Append("<td style='width:40%;'>" + lstresult[0].GroupName + "</td>");
                    sb.Append("<td style='width:15%;'>Bill No</td>");
                    sb.Append("<td style='width:1%;'>:</td>");
                    sb.Append("<td style='width:19%;'>" + lstresult[0].PatOrderID + "</td>");
                    sb.Append("</tr>");
                    sb.Append("<tr>");
                    sb.Append("<td>" + lstresult[0].GroupAddress1 + "," + lstresult[0].GroupAddress2 + "</td>");
                    sb.Append("<td style='width:15%;'>Bill Date</td>");
                    sb.Append("<td style='width:1%;'>:</td>");
                    sb.Append("<td style='width:19%;'>" + lstresult[0].CreateDt + "</td>");
                    sb.Append("</tr>");


                    sb.Append("<tr>");
                    sb.Append("<td>" + lstresult[0].GroupArea + "</td>");
                    //sb.Append("<td>PAN No</td>");
                    //sb.Append("<td>:</td>");
                    //sb.Append("<td>" + lstHospital[0].HospitalPanNo + "</td>");
                    sb.Append("<td>SAC CODE </td>");
                    sb.Append("<td>:</td>");
                    sb.Append("<td>999312</td>");
                    sb.Append("</tr>");

                    sb.Append("<tr>");
                    sb.Append("<td>" + lstresult[0].CityName + "-" + lstresult[0].GroupPincode + "</td>");
                    sb.Append("<td>Period</td>");
                    sb.Append("<td>:</td>");
                    sb.Append("<td>" + lstresult[0].ServiceFromDate + "&nbsp; &nbsp; &nbsp; &nbsp;" + "TO " + "&nbsp; &nbsp;  &nbsp; &nbsp;" + lstresult[0].ServiceToDate + "</td>");
                    sb.Append("</tr>");
                    sb.Append("<tr>");
                    //sb.Append("<td></td>");
                    //sb.Append("<td>Invoice No</td>");
                    //sb.Append("<td>:</td>");
                    //sb.Append("<td>" + lstresult[0].PatOrderID + "</td>");
                    //sb.Append("</tr>");


                    //sb.Append("<tr>");
                    //sb.Append("<td>" + lstresult[0].GroupStateName + "</td>");
                    //sb.Append("<td>From</td>");
                    //sb.Append("<td>:</td>");
                    //sb.Append("<td>" + lstresult[0].ServiceFromDate + "</td>");
                    //sb.Append("</tr>");

                    sb.Append("<tr>");
                    //sb.Append("<td>GST NO</td>");
                    //sb.Append("<td>:</td>");
                    sb.Append("<td>GST :" + lstresult[0].GroupGST + " &nbsp;  &nbsp;  &nbsp;  &nbsp;  &nbsp;  &nbsp;  &nbsp; &nbsp; " + "PAN :" + lstresult[0].GroupPanNo + "</td>");

                    sb.Append("</tr>");

                    //sb.Append("<tr>");
                    //sb.Append("<td> Company Pan No : " + lstresult[0].GroupPanNo + "</td>");
                    //sb.Append("<td></td>");
                    //sb.Append("<td></td>");
                    //sb.Append("<td></td>");
                    //sb.Append("</tr>");

                    #endregion

                    sb.Append("</table>");
                }
                else
                {
                    sb.Append("  <tr>");
                    sb.Append(" <td colspan='3' style='font-weight: bold;border-top: solid 1px black;'></td>");
                    sb.Append("  </tr>");
                    sb.Append("</table>");
                }

                sb.Append("<table style='width:95%' class='OrederReprint'>");
                sb.Append("<tr>");
                sb.Append("<td colspan='7' style='border-top:1px solid black'></td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='font-size:12px;'>SNo</td>");
                sb.Append("<td colspan='2' style='font-size:12px;' >SERVICE</td>");
                sb.Append("<td style='font-size:12px;width:40px;text-align: right;' >QTY</td>");
                sb.Append("<td style='font-size:12px;width:60px;text-align: right;' >RATE</td>");
                sb.Append("<td style='font-size:10px;text-align: right;' >DISCOUNT</td>");
                sb.Append("<td style='font-size:12px;text-align: right;' >AMOUNT (Rs)</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append(" <td colspan='7' style='border-top:1px solid black'></td>");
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
                    sb.Append("<td style='width:10px;font-size:12px;' >" + lstorder[i].SNO + "</td>");
                    sb.Append("<td colspan='2' style='font-size:12px;'>" + lstorder[i].TestName + "</td>");
                    sb.Append("<td style='width:10px;font-size:12px;text-align: right;'>" + lstorder[i].Ordqty + " " + lstorder[i].ServiceUom + "</td>");
                    sb.Append("<td style='width:10px;font-size:12px;text-align: right;'>" + lstorder[i].Ordprice + "</td>");
                    //sb.Append("<td style='font-size:10px;text-align: right;'>" + lstorder[i].Orddiscount + "</td>");
                    sb.Append("<td style='font-size:12px;text-align: right;' >" + lstorder[i].Ordtotal + "</td>");
                    sb.Append("</tr>");
                    if (lstPackageTest.Count > 0)
                    {
                        for (int count = 0; count < lstPackageTest.Count; count++)
                        {
                            sb.Append("<tr style='height:1px'>");
                            sb.Append("<td style='width:10px;font-size:12px;' ></td>");
                            sb.Append("<td colspan='2' style='font-size:12px;'>" + lstPackageTest[count].TestName + "</td>");
                            sb.Append("<td style='width:10px;font-size:12px;text-align: right;'></td>");
                            sb.Append("<td style='width:10px;font-size:12px;text-align: right;'></td>");
                            //sb.Append("<td style='font-size:10px;text-align: right;'></td>");
                            sb.Append("<td style='font-size:12px;text-align: right;' ></td>");
                            sb.Append("</tr>");
                        }
                        lstPackageTest.Clear();
                    }
                    sb.Append("<tr></tr>");
                    sb.Append("<tr></tr>");
                    sb.Append("<tr></tr>");
                }

                sb.Append("<tr></tr>");
                sb.Append("<tr></tr>");
                sb.Append("<tr></tr>");
                sb.Append("<tr></tr>");
                sb.Append("<tr></tr>");
                sb.Append("<tr></tr>");
                sb.Append("<tr></tr>");
                sb.Append("<tr></tr>");
                sb.Append("<tr></tr>");
                sb.Append("<tr></tr>");
                sb.Append("<tr></tr>");
                sb.Append("<tr></tr>");
                sb.Append("<tr></tr>");
                sb.Append("<tr></tr>");
                sb.Append("<tr></tr>");
                sb.Append("<tr></tr>");
                sb.Append("<tr></tr>");
                sb.Append("<tr></tr>");
                sb.Append("<tr>");
                sb.Append("<td colspan='7' style='border-top:1px solid black'></td>");
                sb.Append("</tr>");
                sb.Append("<tr>");

                double cashamount = Convert.ToDouble(lstorder[0].CashReceivedAmt);
                double grandtotal = Convert.ToDouble(lstorder[0].Ord_Grandtotal);
                double chequeamount = Convert.ToDouble(lstorder[0].ChequeAmt);
                double cardamount = Convert.ToDouble(lstorder[0].CreditCardAmt) + Convert.ToDouble(lstorder[0].DebitCardAmt);
                double granddiscount = Convert.ToDouble(lstorder[0].Ord_Granddiscount);
                double collectedamount = Convert.ToDouble(lstorder[0].RECIEVEDAMT);
                double pendingamount = Convert.ToDouble(lstorder[0].Currentpendingamount);
                double ordnettotal = Convert.ToDouble(lstorder[0].Ord_nettotal);
                double totalrecieved = (ordnettotal - pendingamount);
                double bankamount = Convert.ToDouble(lstorder[0].ThroughBankAmt);
                double RefundAmt = Convert.ToDouble(lstorder[0].OP_Current_Refund);


                sb.Append("<td></td>");
                sb.Append("<td></td>");
                sb.Append("<td></td>");



                sb.Append("<td colspan='2' style='font-size:12px;text-align: right;'>Total Bill Amt</td>");
                sb.Append("<td style='font-size:12px;text-align: right;'>" + grandtotal.ToString("0.00") + "/-</td>");
                sb.Append("</tr>");

                sb.Append("<tr>");
                sb.Append("<td colspan='7' style='border-top:1px solid black'></td>");
                sb.Append("</tr>");

                sb.Append("<tr></tr>");
                sb.Append("<tr></tr>");
                sb.Append("<tr></tr>");
                sb.Append("<tr></tr>");
                sb.Append("<tr>");
                sb.Append("<td colspan='7' style='font-size:14px;'> Rupees " + NumberToWords.Amounttowords(grandtotal) + "&nbsp;only</td> <br /> ");
                sb.Append("</tr>");

                sb.Append("<tr></tr>");
                sb.Append("<tr></tr>");
                sb.Append("<tr></tr>");
                sb.Append("<tr></tr>");
                sb.Append("<tr>");
                sb.Append("<td colspan='7' style='font-size:14px;' >All payments are to be made in the name of &nbsp; &nbsp;" + lstresult[0].HospitalName + " &nbsp; &nbsp; by cheque or RTGS  </td> <br/>");
                sb.Append("</tr>");


                sb.Append("</tbody>");
                sb.Append("</table>");

                if (lstorderCancel.Count > 0)
                {
                    double totalcancelledamount = 0;
                    sb.Append("<table style='width:95%' class='OrederReprint'>");
                    sb.Append("<tr>");
                    sb.Append("<td style='font-size:12px;font-weight:bold;'>Cancellation</td>");
                    sb.Append("</tr>");
                    sb.Append("<td colspan='7' style='border-top:1px solid black'></td>");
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
                    sb.Append(" <td colspan='7' style='border-top:1px solid black'></td>");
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

                    sb.Append("<tr>");
                    sb.Append("<td colspan='7' style='border-top:1px solid black'></td>");
                    sb.Append("</tr>");

                    sb.Append("<tr>");
                    sb.Append("<td colspan='5' ></td>");
                    sb.Append("<td style='font-size:10px;'>Total Cancelled Amount </td>");
                    sb.Append("<td style='font-size:10px;text-align: right;'>" + totalcancelledamount + "</td>");
                    sb.Append("</tr>");

                    if (lstresult[0].IsCompanyBill)
                    {
                        sb.Append("<tr>");
                        sb.Append("<td style='font-size:10px;' colspan='3'>Debited to :  " + lstresult[0].GroupName + " <br />");

                        sb.Append("<td></td>");
                        sb.Append("<td></td>");
                        sb.Append("<td></td>");
                        sb.Append("<td></td>");
                        sb.Append("</tr>");
                    }

                }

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
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return PrintResult;
        }



        [HttpPost("CorporateOrderCancelDetails")]
        public IActionResult CorporateOrderCancelDetails(long OrderID, long TestID, string CancelReason)
        {
            List<OrderHeader> lstCorporateOrder = new List<OrderHeader>();
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            long row_affected = 0;
            try
            {
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                long UserId = Convert.ToInt64(HttpContext.Session.GetString("Userseqid"));

                string ModifyDt = DateTime.Now.ToString("yyyy-MM-dd 00:00:00");

                long value = _orderRepo.UpdateCorporateOrderCancelDetails(OrderID, TestID, CancelReason, UserId, ModifyDt);
                if (value != null)
                {
                    row_affected = value;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(row_affected);
        }

        [HttpPost("CorporateOrderTestCancelDetails")]
        public IActionResult CorporateOrderTestCancelDetails(long OrderID, long TestID, string CancelReason)
        {
            List<OrderHeader> lstCorporateOrder = new List<OrderHeader>();
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            long row_affected = 0;
            try
            {
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                long UserId = Convert.ToInt64(HttpContext.Session.GetString("Userseqid"));

                string ModifyDt = DateTime.Now.ToString("yyyy-MM-dd 00:00:00");

                long value = _orderRepo.UpdateCorporateOrderTestCancelDetails(OrderID, TestID, CancelReason, UserId, ModifyDt);
                if (value != null)
                {
                    row_affected = value;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(row_affected);
        }


        [HttpGet("GetCorporateOrderList")]
        public IActionResult GetCorporateOrderList(string Fromdate, string Todate, string Search)
        {
            List<OrderHeader> lstCorporateOrder = new List<OrderHeader>();
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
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
                else if (Fromdate != null && Todate == null)
                {
                    string[] FromDatesplit = Fromdate.Split("/");
                    Fromdate = FromDatesplit[2] + "-" + FromDatesplit[1] + "-" + FromDatesplit[0] + " " + "00:00:00";
                    Todate = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + "23:59:59";
                }
                else if (Fromdate == null && Todate != null)
                {
                    Fromdate = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + "00:00:00";
                    string[] ToDatesplit = Todate.Split("/");
                    Todate = ToDatesplit[2] + "-" + ToDatesplit[1] + "-" + ToDatesplit[0] + " " + "23:59:59";
                }
                else
                {
                    Fromdate = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + "00:00:00";
                    Todate = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + "23:59:59";
                }

                if (Search == null)
                    Search = "";

                lstCorporateOrder = _orderRepo.GetCorporateOrderList(Fromdate, Todate, Search, HospitalID,ClinicID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(lstCorporateOrder);
        }


        [HttpGet("GetCorporateOrderListDetails")]
        public IActionResult GetCorporateOrderListDetails(string Fromdate, string Todate, string Search)
        {
            List<OrderHeader> lstCorporateOrder = new List<OrderHeader>();
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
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
                else if (Fromdate != null && Todate == null)
                {
                    string[] FromDatesplit = Fromdate.Split("/");
                    Fromdate = FromDatesplit[2] + "-" + FromDatesplit[1] + "-" + FromDatesplit[0] + " " + "00:00:00";
                    Todate = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + "23:59:59";
                }
                else if (Fromdate == null && Todate != null)
                {
                    Fromdate = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + "00:00:00";
                    string[] ToDatesplit = Todate.Split("/");
                    Todate = ToDatesplit[2] + "-" + ToDatesplit[1] + "-" + ToDatesplit[0] + " " + "23:59:59";
                }
                else
                {
                    Fromdate = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + "00:00:00";
                    Todate = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + "23:59:59";
                }

                if (Search == null)
                    Search = "";

                lstCorporateOrder = _orderRepo.GetCorporateOrderListDetails(Fromdate, Todate, Search, HospitalID,ClinicID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(lstCorporateOrder);
        }

        [HttpGet("GetCorporateOrderTestList")]
        public IActionResult GetCorporateOrderTestList(string Fromdate, string Todate, string Search, long OrderID)
        {
            List<OrderReprint> lstorder = new List<OrderReprint>();
            List<OrderHeader> lstCorporateOrder = new List<OrderHeader>();
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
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
                else if (Fromdate != null && Todate == null)
                {
                    string[] FromDatesplit = Fromdate.Split("/");
                    Fromdate = FromDatesplit[2] + "-" + FromDatesplit[1] + "-" + FromDatesplit[0] + " " + "00:00:00";
                    Todate = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + "23:59:59";
                }
                else if (Fromdate == null && Todate != null)
                {
                    Fromdate = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + "00:00:00";
                    string[] ToDatesplit = Todate.Split("/");
                    Todate = ToDatesplit[2] + "-" + ToDatesplit[1] + "-" + ToDatesplit[0] + " " + "23:59:59";
                }
                else
                {
                    Fromdate = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + "00:00:00";
                    Todate = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + "23:59:59";
                }

                if (Search == null)
                    Search = "";

                lstCorporateOrder = _orderRepo.GetCorporateOrderListDetails(Fromdate, Todate, Search, HospitalID,ClinicID);
                lstorder = _orderRepo.GetOrderslist(OrderID, HospitalID);

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(new { lstCorporateOrder = lstCorporateOrder, lstorder = lstorder });

        }



        [HttpGet("GetPackageTestDetails")]
        public IActionResult GetPackageTestDetails(long PackageID)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<TestView> lstPackagetest = new List<TestView>();
            try
            {
                lstPackagetest = _orderRepo.GetPackageTestDetails(PackageID, HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(lstPackagetest);
        }
        private void CreateEventManagemnt(string EventName)
        {
            try
            {
                EventManagemntInfo eventManagemntInfo = new EventManagemntInfo();
                eventManagemntInfo.EventName = EventName;
                eventManagemntInfo.UserID = Convert.ToInt64(HttpContext.Session.GetString("Userseqid"));
                eventManagemntInfo.HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                _emrRepo.NewEventCreateion(eventManagemntInfo);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
        }
        private static DateTime GetDataformat(string DateValue, DateTime date)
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
    }
}