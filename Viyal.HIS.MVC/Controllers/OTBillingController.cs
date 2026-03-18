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

namespace Viyal.HIS.MVC.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OTBillingController : ControllerBase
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

        public OTBillingController(IDBConnection dBConnection, IErrorlog errorlog, IOrderRepo orderRepo,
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

        // GET: api/OTBilling
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/OTBilling/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

      
        [HttpPost("GetNewIPOTBillOrder")]
        public int GetNewIPOTBillOrder([FromBody] List<OTBillOrderRequest> requests)
        {
            int retvalue = 0;            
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
                    string AdmissionID = firstRequest.AdmissionID;

                    
                    List<IPAdmission> lstResult = _iPAdmissionRepo.CreateNewIpAdmissionByAdmissionID(AdmissionID);
                    long HospitalId = 0;
                    long ClinicID = 0;
                    int UserID = 0;
                    string VisitID = string.Empty;
                    int AdmitID = 0;
                    int AdmitBed = 0;
                    bool IsCompany = false;
                    long CompanyID = 0;



                    if (lstResult != null && lstResult.Count > 0)
                    {
                        var admission = lstResult.First();
                        HospitalId = admission.HospitalID;
                        ClinicID = admission.ClinicID;
                       // UserID = admission.CreatedUser;                       
                        VisitID = admission.VisitID;
                        AdmitID = admission.HIS_Pat_AdmissionID;
                        AdmitBed = admission.HIS_AdmitBedID;
                        IsCompany = admission.HIS_IsCompany;
                        CompanyID = admission.HIS_CompanyID;


                    }

                    
                    List<OrderDetails> orderDetailsList = new List<OrderDetails>();
                    foreach (var request in group)
                    {
                        string Testname = request.Rolename;
                        string Procedurename = request.Procedurename;
                        string DoctorName = request.professionName;
                        long DoctorID = request.SurgeonID;
                        decimal Ordprice = request.Amount;
                        decimal Rowtotal = request.Amount;
                        long PerformingDoctorID= request.SurgeonID;
                        decimal PerformingDoctorAmt= request.Amount;
                        decimal ordQty = 1;
                        bool IsOrderListActive = true;
                        IsCompany = IsCompany;
                        CompanyID = CompanyID;

                        //string Testnames = !string.IsNullOrWhiteSpace(Procedurename)
                        //    ? $"{Testname} {DoctorName}({Procedurename})"
                        //    : string.Empty;

                        string Testnames = !string.IsNullOrWhiteSpace(Procedurename)
                        ? $"{Testname} {DoctorName}({Procedurename})"
                        : $"{Testname} {DoctorName}";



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
                            TestID = TestId,
                            TestName = Testname,
                            ProcedureNames = Testnames,
                            DoctorID = DoctorID,
                            Ordqty = ordQty,
                            Ordprice = Ordprice,
                            Ordtotal = Rowtotal,
                            PerformingDoctorID=(int) PerformingDoctorID,
                            PerformingDoctorAmt=PerformingDoctorAmt,
                            IsOrderListActive=IsOrderListActive,
                            IsCompany=IsCompany,
                            CompanyID = CompanyID,
                            CreatedDt = timezoneUtility.Gettimezone(Timezoneid)
                        };

                        orderDetailsList.Add(detail);
                    }

                   
                    PatientTestOrderView patientTestOrder = new PatientTestOrderView
                    {
                        AdmissionID = AdmissionID,
                        HospitalID = firstRequest.HospitalID,
                        OrderPatID = firstRequest.PatientID,
                        Procedurename = firstRequest.Procedurename,
                        VisitID = VisitID,
                        AdmitID = AdmitID.ToString(),
                        BedId = AdmitBed.ToString(),
                       // UserID = UserID,
                        UserID = firstRequest.UserID,
                        OrderDetails = orderDetailsList.ToArray(),
                        OTReferenceID = firstRequest.OTReferenceID
                        
                    };

                    
                    JsonResult result = CreateNewIPOTBillOrder(patientTestOrder);
                    if (result != null)
                    {
                        retvalue++; 
                    }
                }
                catch (Exception ex)
                {
                    _errorlog.WriteErrorLog(ex.ToString());
                }
            }

            return retvalue;
        }


        [HttpPost("CreateNewIPOTBillOrder")]

       
        public JsonResult CreateNewIPOTBillOrder([FromBody] PatientTestOrderView patientTestOrder)
        
        {
            int Status = 0;
            string StausText = "";
            int result = 0;
            long OrderID = 0;
            int SampleCount = 0;
            int RadiologyCount = 0;
            string IPPatOrderID = "";
            string AdmissionID = patientTestOrder.AdmissionID;         
            bool IsOrderActive = true;
            patientTestOrder.IsOrderActive = IsOrderActive;

            //  long HospitalId = patientTestOrder.HospitalID;
            //int UserID = patientTestOrder.UserID;
            //long ClinicID = patientTestOrder.ClinicID;

            List<IPAdmission> lstResults = new List<IPAdmission>();

            //List<IPAdmission> lstResult = new();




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



            long ClinicID = 0; 
            long HospitalId = 0;
            // int UserID = 0;
            int UserID = patientTestOrder.UserID;

            lstResults = _iPAdmissionRepo.CreateNewIpAdmissionByAdmissionID(AdmissionID);

            //if (lstResult != null)
            //{
            //    long HospitalID = IPAdmission.HospitalID;
            //    long ClinicID = IPAdmission.ClinicID;
            //   // var Userseqid = lstresult.CreateUser;
            //}



            if (lstResults != null && lstResults.Count > 0)
            {
               
                var firstAdmission = lstResults.FirstOrDefault();

                if (firstAdmission != null)
                {
                    HospitalId = firstAdmission.HospitalID;
                     ClinicID = firstAdmission.ClinicID;
                   // UserID = firstAdmission.CreatedUser;
                    
                }
            }

            try
            {

                int Departmentid = _investrepo.GetDepartmentid(patientTestOrder.OrderDocCode);
                TimezoneUtility timezoneUtility = new TimezoneUtility();
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                string CurrentDateTime = timezoneUtility.Gettimezone(Timezoneid);
                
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
                                CreatedBy = UserID,//Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                ModifyDt = timezoneUtility.Gettimezone(Timezoneid),
                                ModifiedBy = UserID, //Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                IsCreditBill = patientTestOrder.IsCreditBill,
                                CorporateId = patientTestOrder.CorporateId,

                                Procdurename = patientTestOrder.Procedurename,
                                OTReferenceID = patientTestOrder.OTReferenceID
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
                                            CreatedBy = UserID,  //Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                            ModifiedDt = timezoneUtility.Gettimezone(Timezoneid),
                                            ModifiedBy = UserID, //Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                            ISStat = patientTestOrder.OrderDetails[count].ISStat,
                                            Ordqty = patientTestOrder.OrderDetails[count].Ordqty,
                                            Ordprice = patientTestOrder.OrderDetails[count].Ordprice,
                                            Orddiscount = patientTestOrder.OrderDetails[count].Orddiscount,
                                            Ordtotal = patientTestOrder.OrderDetails[count].Ordtotal,
                                            HospitalID = (int)HospitalId,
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
                                            HIS_IP_OrderCreatedUserCode = UserID, //Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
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
                                            DoctorAmt = patientTestOrder.OrderDetails[count].PerformingDoctorAmt - patientTestOrder.OrderDetails[count].Orddiscount,

                                            ProcedureName = patientTestOrder.OrderDetails[count].ProcedureNames
                                            //param.Add("@ProcedureName", iPOrderDtl.ProcedureName);
                                        };
                                        result = _orderRepo.CreateNewOrderDeatils(orderDetails);
                                        result = _orderRepo.CreateNewIP_OrderDtl(iPOrderDtl);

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
                            ModifiedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),

                            Procdurename = patientTestOrder.Procedurename,
                            OTReferenceID = patientTestOrder.OTReferenceID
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
                                        HospitalID = (int)HospitalId,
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
                                        HIS_IP_OrderCreatedUserCode = UserID, //Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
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
            return new JsonResult(new { status = Status, statusText = StausText, orderID = OrderID, iporderId = IPOrderID, alert = validation });


        }











        // PUT api/OTBilling/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/OTBilling/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }

}
