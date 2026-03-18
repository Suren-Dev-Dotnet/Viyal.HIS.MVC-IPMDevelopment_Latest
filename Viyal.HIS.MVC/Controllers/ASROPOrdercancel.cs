using BizLayer.Domain;
using BizLayer.Utilities;
using Emr_web.Common;
using Microsoft.AspNetCore.Mvc;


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
using Org.BouncyCastle.Asn1.IsisMtt.X509;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Model;
using System.Windows.Forms;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.PowerBI.Api;
using System;
using Org.BouncyCastle.Asn1.Ocsp;
using Microsoft.PowerBI.Api.Models;
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Viyal.HIS.MVC.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ASROPOrdercancel : ControllerBase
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
        private IIPAdmissionRepo _iPAdmissionRepo;

        public ASROPOrdercancel(IDBConnection dBConnection, IErrorlog errorlog, IOrderRepo orderRepo,
           IInvestRepo investRepo, IHospitalRepo hospitalRepo, IClinicRepo clinicRepo, IUserRoleRepo userRoleRepo, IIPAdmissionRepo iPAdmissionRepo,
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
            _iPAdmissionRepo = iPAdmissionRepo;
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



        // GET: api/<ASROPOrdercancel>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<ASROPOrdercancel>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }



        // POST api/<ASROPOrdercancel>
        //[HttpPost]
        //public void Post([FromBody] string value)
        //{
        //}

        // PUT api/<ASROPOrdercancel>/5



        [HttpPost("GetNewOPASRBillOrdercancel")]
        public string GetNewOPASRBillOrder([FromBody] List<ASRBillingPatientDetails> requests)
        {
            string retvalue = "";
            if (requests == null || !requests.Any())
                return retvalue;

            TimezoneUtility timezoneUtility = new TimezoneUtility();
            string Timezoneid = HttpContext.Session.GetString("TimezoneID");
            if (string.IsNullOrEmpty(Timezoneid))
                Timezoneid = "India Standard Time";

            var groupedRequests = requests.GroupBy(r => r.OTReferenceID);

            foreach (var group in groupedRequests)
            {
                try
                {
                    var firstRequest = group.First();
                    //  string AdmissionID = firstRequest.AdmissionID;


                    //  List<IPAdmission> lstResult = _iPAdmissionRepo.CreateNewIpAdmissionByAdmissionID(AdmissionID);
                    long HospitalId = firstRequest.HospitalID;
                    long ClinicID = firstRequest.ClinicID;
                    int UserID = 0;
                    string VisitID = firstRequest.VisitID;
                    int AdmitID = 0;
                    int AdmitBed = 0;
                    bool IsCompany = false;
                    long CompanyID = 0;
                    string OrderPatID = firstRequest.PatientID;



                    //if (lstResult != null && lstResult.Count > 0)
                    //{
                    //    var admission = lstResult.First();
                    //    HospitalId = admission.HospitalID;
                    //    ClinicID = admission.ClinicID;
                    //    // UserID = admission.CreatedUser;                       
                    //    VisitID = admission.VisitID;
                    //    AdmitID = admission.HIS_Pat_AdmissionID;
                    //    AdmitBed = admission.HIS_AdmitBedID;
                    //    IsCompany = admission.HIS_IsCompany;
                    //    CompanyID = admission.HIS_CompanyID;


                    //}

                    List<OrderHeader> lsttests = _orderRepo.GetOrderDetailsByVisit(VisitID, OrderPatID, HospitalId, ClinicID);
                    var orderHeader = lsttests.FirstOrDefault(x => x.OrderPatID == OrderPatID && x.VisitID == VisitID);
                    long orderId = orderHeader != null ? orderHeader.OrderID : 0;
                    decimal Recivedamount= orderHeader != null ? orderHeader.RECIEVEDAMT : 0;
                    //string PatOrderID = orderHeader != null ? orderHeader.PatOrderID : 0;                    
                    string PatOrderID =  orderHeader.PatOrderID ?? "";
                    

                    decimal AmountToPay = orderHeader != null ? orderHeader.RECIEVEDAMT : 0;
                    List<OrderDetails> orderDetailsList = new List<OrderDetails>();
                    foreach (var request in group)
                    {
                        string Testname = request.TestName;
                        // string Procedurename = request.Procedurename;
                        string DoctorName = request.DoctorName;
                        //long DoctorID = (long)request.DoctorID;
                        long DoctorID = request.DoctorID.HasValue ? request.DoctorID.Value : 0;
                        decimal Ordprice = request.Amount.HasValue ? request.Amount.Value : 0;
                        decimal Rowtotal = request.Amount.HasValue ? request.Amount.Value : 0;

                        
                        // long PerformingDoctorID = (long)request.DoctorID;
                        long PerformingDoctorID = request.DoctorID.HasValue ? request.DoctorID.Value : 0;
                        decimal PerformingDoctorAmt = request.Amount.HasValue ? request.Amount.Value : 0;
                        decimal ordQty = 1;
                        bool IsOrderListActive = false;
                        bool IsCancelled = true;
                        IsCompany = IsCompany;
                        CompanyID = CompanyID;

                        string CancelReason = request.CancelReason ?? "";
                        decimal TestAmount = request.Amount.HasValue ? request.Amount.Value : 0;


                        // string CancelReason = !request.CancelReason.HasValue ? "" : request.CancelReason.Value;


                        //string Testnames = !string.IsNullOrWhiteSpace(Procedurename)
                        //    ? $"{Testname} {DoctorName}({Procedurename})"
                        //    : string.Empty;

                        //string Testnames = !string.IsNullOrWhiteSpace(Procedurename)
                        //? $"{Testname} {DoctorName}({Procedurename})"
                        //: $"{Testname} {DoctorName}";

                        // List<OrderHeader> lsttests = _orderRepo.GetOrderDetailsByVisit(VisitID, OrderPatID, HospitalID, ClinicID);

                        List<TestView> lsttest = _orderRepo.GetOTTestDetails(Testname, HospitalId);
                        int TestId = 0;
                        if (lsttest != null && lsttest.Count > 0)
                        {
                            var Testdata = lsttest.First();
                            TestId = Testdata.TestId;
                            Testname = Testdata.TestName;
                        }

                        OrderDetails detail = new OrderDetails
                        {
                            OrderId= orderId,
                            TestID = TestId,
                            TestName = Testname,
                            // ProcedureNames = Testnames,
                            DoctorID = DoctorID,
                            Ordqty = ordQty,
                            Ordprice = Ordprice,
                            Ordtotal = Rowtotal,
                            PerformingDoctorID = (int)PerformingDoctorID,
                            PerformingDoctorAmt = PerformingDoctorAmt,
                            IsOrderListActive = IsOrderListActive,
                            IsCancelled= IsCancelled,
                            CancelReason= CancelReason,
                            IsCompany = IsCompany,
                            CompanyID = CompanyID,
                            CreatedDt = timezoneUtility.Gettimezone(Timezoneid),
                            TestAmount= TestAmount


                        };

                        orderDetailsList.Add(detail);
                    }


                    PatientTestOrderView patientTestOrder = new PatientTestOrderView
                    {
                       
                        OrderID = orderId,
                        //AdmissionID = AdmissionID,
                        HospitalID = firstRequest.HospitalID,
                        ClinicID = firstRequest.ClinicID,
                        OrderPatID = firstRequest.PatientID,
                        // Procedurename = firstRequest.Procedurename,
                        //VisitID = VisitID,
                        VisitID = firstRequest.VisitID,

                        CashReceivedAmt = firstRequest.CashReceivedAmt.HasValue ? firstRequest.CashReceivedAmt.Value : 0,

                        CreditCardAmt = firstRequest.CreditCardAmt.HasValue ? firstRequest.CreditCardAmt.Value : 0,
                        DebitCardAmt = firstRequest.DebitCardAmt.HasValue ? firstRequest.DebitCardAmt.Value : 0,
                        ThroughBankAmt = firstRequest.ThroughBankAmt.HasValue ? firstRequest.ThroughBankAmt.Value : 0,
                        ChequeAmt = firstRequest.ChequeAmt.HasValue ? firstRequest.ChequeAmt.Value : 0,
                        CreditCardNumber = firstRequest.CreditCardNumber.HasValue ? firstRequest.CreditCardNumber.Value : 0,
                        DebitCardNumber = firstRequest.DebitCardNumber.HasValue ? firstRequest.DebitCardNumber.Value : 0,

                        Ord_Grandtotal = firstRequest.Ord_Grandtotal.HasValue ? firstRequest.Ord_Grandtotal.Value : 0,
                        Ord_nettotal = firstRequest.Ord_nettotal.HasValue ? firstRequest.Ord_nettotal.Value : 0,
                        RECIEVEDAMT = Recivedamount,
                        AmountToPay=AmountToPay,

                        PatOrderID=PatOrderID,
                        // RECIEVEDAMT = firstRequest.RECIEVEDAMT.HasValue ? firstRequest.RECIEVEDAMT.Value : 0,

                        //Ord_Grandtotal = firstRequest.Amount,
                        //Ord_nettotal = firstRequest.Amount,
                        //RECIEVEDAMT = firstRequest.Amount,


                        IsCompanyBill = firstRequest.IsCompanyBill.HasValue ? firstRequest.IsCompanyBill.Value : false,
                        GroupId = firstRequest.GroupId.HasValue ? firstRequest.GroupId.Value : 0,

                        PENDINGTOPAY = firstRequest.PENDINGTOPAY.HasValue ? firstRequest.PENDINGTOPAY.Value : 0,
                        Currentpendingamount = firstRequest.Currentpendingamount.HasValue ? firstRequest.Currentpendingamount.Value : 0,

                        //AdmitID = AdmitID.ToString(),
                        //  BedId = AdmitBed.ToString(),
                        // UserID = UserID,
                        UserID = firstRequest.UserID,
                        OrderDetails = orderDetailsList.ToArray(),
                        //OTReferenceID = firstRequest.OTReferenceID
                        OTReferenceID= firstRequest.OTReferenceID.HasValue ? firstRequest.OTReferenceID.Value : 0

                    };


                    JsonResult result = CancelService(patientTestOrder);
                    if (result != null)
                    {
                        retvalue = result.Value.ToString();

                       // dynamic value = result.Value;
                       // retvalue = value.status;

                    }
                }
                catch (Exception ex)
                {
                    _errorlog.WriteErrorLog(ex.ToString());
                }
            }

            return retvalue;
        }



        [HttpPost("CancelService")]
        public JsonResult CancelService([FromBody] PatientTestOrderView patientTestOrder)
        {
            string result = "";
           // long HospitalId = 0;
            bool IsRefundUpdate = true;


            int UserSeqId = patientTestOrder.UserID;
            long HospitalId = patientTestOrder.HospitalID;
            long ClinicID = patientTestOrder.ClinicID;


            try
            {
                TimezoneUtility timezoneUtility = new TimezoneUtility();
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
              //  HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
               // long UserSeqId = Convert.ToInt64(HttpContext.Session.GetString("Userseqid"));

                //List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
               // long ClinicID = logins[0].ClinicID;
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
                                    ModifiedBy = UserSeqId,//Convert.ToInt32(UserSeqId),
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
           // return Json(new { Result = result, orderID = patientTestOrder.OrderID });
            return new JsonResult(new { Result = result, orderID = patientTestOrder.PatOrderID , RefundVoucherIDNo =patientTestOrder.RefundVoucherID});
            //return new JsonResult(new { Result = result, orderID = patientTestOrder.OrderID});
        }





        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<ASROPOrdercancel>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
