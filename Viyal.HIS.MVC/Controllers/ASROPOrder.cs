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


// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Viyal.HIS.MVC.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ASROPOrder : ControllerBase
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

        public ASROPOrder(IDBConnection dBConnection, IErrorlog errorlog, IOrderRepo orderRepo,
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





        // GET: api/<ASROPOrder>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<ASROPOrder>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<ASROPOrder>
        //[HttpPost]
        //public void Post([FromBody] string value)
        //{
        //}



        [HttpPost("GetNewOPASRBillOrder")]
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
                    string VisitID = string.Empty;
                    int AdmitID = 0;
                    int AdmitBed = 0;
                    bool IsCompany = false;
                    long CompanyID = 0;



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
                        bool IsOrderListActive = true;
                        IsCompany = IsCompany;
                        CompanyID = CompanyID;

                        //string Testnames = !string.IsNullOrWhiteSpace(Procedurename)
                        //    ? $"{Testname} {DoctorName}({Procedurename})"
                        //    : string.Empty;

                        //string Testnames = !string.IsNullOrWhiteSpace(Procedurename)
                        //? $"{Testname} {DoctorName}({Procedurename})"
                        //: $"{Testname} {DoctorName}";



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
                           // ProcedureNames = Testnames,
                            DoctorID = DoctorID,
                            Ordqty = ordQty,
                            Ordprice = Ordprice,
                            Ordtotal = Rowtotal,
                            PerformingDoctorID = (int)PerformingDoctorID,
                            PerformingDoctorAmt = PerformingDoctorAmt,
                            IsOrderListActive = IsOrderListActive,
                            IsCompany = IsCompany,
                            CompanyID = CompanyID,
                            CreatedDt = timezoneUtility.Gettimezone(Timezoneid)
                        };

                        orderDetailsList.Add(detail);
                    }


                    PatientTestOrderView patientTestOrder = new PatientTestOrderView
                    {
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
                        RECIEVEDAMT = firstRequest.RECIEVEDAMT.HasValue ? firstRequest.RECIEVEDAMT.Value : 0,

                        //Ord_Grandtotal = firstRequest.Amount,
                        //Ord_nettotal = firstRequest.Amount,
                        //RECIEVEDAMT = firstRequest.Amount,


                        IsCompanyBill = firstRequest.IsCompanyBill.HasValue ? firstRequest.IsCompanyBill.Value : false,
                        GroupId = firstRequest.GroupId.HasValue ? firstRequest.GroupId.Value : 0,

                        PENDINGTOPAY= firstRequest.PENDINGTOPAY.HasValue ? firstRequest.PENDINGTOPAY.Value : 0,
                        Currentpendingamount= firstRequest.Currentpendingamount.HasValue ? firstRequest.Currentpendingamount.Value : 0,

                        //AdmitID = AdmitID.ToString(),
                        //  BedId = AdmitBed.ToString(),
                        // UserID = UserID,
                        UserID = firstRequest.UserID,
                        OrderDetails = orderDetailsList.ToArray(),
                       OTReferenceID = firstRequest.OTReferenceID
                        // OTReferenceID = firstRequest.OTReferenceID.HasValue ? firstRequest.OTReferenceID.Value : 0

                    };


                    JsonResult result = CreateNewPatOrder(patientTestOrder);
                    if (result != null)
                    {
                        retvalue = result.Value.ToString();

                        //dynamic value = result.Value;
                        //retvalue = value.status;

                    }
                }
                catch (Exception ex)
                {
                    _errorlog.WriteErrorLog(ex.ToString());
                }
            }

            return retvalue;
            }


        [HttpPost("CreateNewPatOrder")]
        public JsonResult CreateNewPatOrder([FromBody] PatientTestOrderView patientTestOrder)
        {
            int Status = 0;

            string Statuss = "";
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
            long validation = 0;


            int UserID = patientTestOrder.UserID;
            long HospitalId = patientTestOrder.HospitalID;
            long ClinicID = patientTestOrder.ClinicID;

            try
            {
                int Departmentid = _investrepo.GetDepartmentid(patientTestOrder.OrderDocCode);
                TimezoneUtility timezoneUtility = new TimezoneUtility();
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                string CurrentDateTime = timezoneUtility.Gettimezone(Timezoneid);


               // int HospitalId = Convert.ToInt16(HttpContext.Session.GetString("Hospitalid"));
              //  int UserID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));
                //List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
               // long ClinicID = logins[0].ClinicID;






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
                            IsOrderActive = true,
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
                            CreatedBy = UserID,// Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                            ModifyDt = timezoneUtility.Gettimezone(Timezoneid),
                            ModifiedBy = UserID,// Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                            IsCreditBill = patientTestOrder.IsCreditBill,
                            CorporateId = patientTestOrder.CorporateId,
                            IsCompanyBill = patientTestOrder.IsCompanyBill,
                            GroupId = patientTestOrder.GroupId,
                            Procdurename = patientTestOrder.Procedurename,
                            OTReferenceID = patientTestOrder.OTReferenceID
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
                                                    IsOrderListActive = patientTestOrder.OrderDetails[count].IsOrderListActive,
                                                    CreatedDt = timezoneUtility.Gettimezone(Timezoneid),
                                                    CreatedBy = UserID,// Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                    ModifiedDt = timezoneUtility.Gettimezone(Timezoneid),
                                                    ModifiedBy = UserID,// Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                    ISStat = patientTestOrder.OrderDetails[count].ISStat,
                                                    Ordqty = patientTestOrder.OrderDetails[count].Ordqty,
                                                    Ordprice = patientTestOrder.OrderDetails[count].Ordprice,
                                                    Orddiscount = patientTestOrder.OrderDetails[count].Orddiscount,
                                                    Ordtotal = patientTestOrder.OrderDetails[count].Ordtotal,
                                                    HospitalID = (int)HospitalId,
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
                                            //Result = _orderRepo.UpdateAfterOrderCreate(1, 0, orderHeader.VisitID);
                                            //if (Result > 0)
                                            //{

                                            //    if (!isFeaturesExists)
                                            //        LandingScreen = _workflowRepo.UpdateSampleCollection(0, SampleCount, OrderID, UserID);
                                            //    // Status = 1;

                                            //    Statuss = orderHeader.PatOrderID;

                                            //    StausText = "Save Success";
                                            //}
                                            Statuss = orderHeader.PatOrderID;

                                            StausText = "Save Success";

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
                                                HospitalID = (int)HospitalId,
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
           // return Json(new { status = Status, statusText = StausText, orderID = OrderID, patOrderID = PatOrderID, alert = validation });


          //  return new JsonResult(new { status = Statuss, statusText = StausText, orderID = OrderID, patOrderID = PatOrderID, alert = validation });

            return new JsonResult(new { patOrderID = PatOrderID });

        }

        // PUT api/<ASROPOrder>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<ASROPOrder>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
