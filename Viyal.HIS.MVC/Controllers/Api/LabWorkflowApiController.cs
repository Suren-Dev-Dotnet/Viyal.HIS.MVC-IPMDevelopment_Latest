using BizLayer.Domain;
using BizLayer.Interface;
using BizLayer.Utilities;
using DinkToPdf;
using DinkToPdf.Contracts;
using Emr_web.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Diagnostics;
using Org.BouncyCastle.Tls;
using PharmacyBizLayer.Domain;
using PharmacyBizLayer.Interface;
using PharmacyBizLayer.Repo;
using QRCoder;
using RestSharp;
using Syncfusion.XlsIO;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;

namespace Emr_web.Controllers.Api
{
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class LabWorkflowApiController : Controller
    {

        public static readonly string ContentRootKey = "contentRoot";
        private readonly IWebHostEnvironment _env;
        private IDBConnection _IDBConnection;
        private IErrorlog _errorlog;
        private IWorkflowRepo _workflowRepo;
        private ILabsetupRepo _labsetupRepo;
        private ILoginRepo _loginRepo;
        private readonly IHospitalRepo _hospitalRepo;
        private ILicenceRepo _licenceRepo;
        private readonly IConverter _converter;
        private IConfiguration _configuration;
        private IOrderRepo _orderRepo;
        private IUserRoleRepo _userRoleRepo;
        private IPatientRepo _patientRepo;
        private IDoctorRepo _doctorRepo;
        private IPatientDocmentsRepo _patientDocmentsRepo;
        private IClinicRepo _clinicRepo;
        private readonly ICashBillRepo _cashBillRepo;
        private readonly ICurrentStockRepo _CurrentStockRepo;
        public LabWorkflowApiController(IDBConnection iDBConnection, IErrorlog errorlog, IWorkflowRepo workflowRepo,
            ILabsetupRepo labsetupRepo, IHospitalRepo hospitalRepo, ILoginRepo loginRepo, ILicenceRepo licenceRepo
           , IWebHostEnvironment webHostEnvironment, IConverter converter, IConfiguration configuration, IOrderRepo orderRepo,
            IUserRoleRepo userRoleRepo, IPatientRepo patientRepo, IDoctorRepo doctorRepo, IPatientDocmentsRepo patientDocmentsRepo,
            IClinicRepo clinicRepo, ICashBillRepo cashBillRepo)
        {
            //MyMethod(HttpContext);
            _env = webHostEnvironment;
            _IDBConnection = iDBConnection;
            _workflowRepo = workflowRepo;
            _errorlog = errorlog;
            _labsetupRepo = labsetupRepo;
            _hospitalRepo = hospitalRepo;
            _loginRepo = loginRepo;
            _licenceRepo = licenceRepo;
            _converter = converter;
            _configuration = configuration;
            _orderRepo = orderRepo;
            _userRoleRepo = userRoleRepo;
            _patientRepo = patientRepo;
            _doctorRepo = doctorRepo;
            _patientDocmentsRepo = patientDocmentsRepo;
            _clinicRepo = clinicRepo;
            _cashBillRepo = cashBillRepo;

        }

        [HttpGet("GetAllTestLists")]
        public JsonResult GetAllTestLists()
        {
            List<TestView> lstPatient = new List<TestView>();
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstPatient = _labsetupRepo.GetAllTestOrderByHospital(HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstPatient);
        }
        [HttpGet("GetAllOrderOnWorkflow")]
        public JsonResult GetAllOrderOnWorkflow()
        {
            List<WorkFlowInfo> lstPatient = new List<WorkFlowInfo>();
            List<FeaturesInfo> lstfeatures = new List<FeaturesInfo>();
            bool isLabIntegrationFeaturesExists = false;
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
                long ClinicId = logins[0].ClinicID;
                long RoleID = Convert.ToInt64(HttpContext.Session.GetString("Roleid"));

                lstfeatures = _userRoleRepo.GetAllFeaturesByRoleID(RoleID);
                isLabIntegrationFeaturesExists = lstfeatures.Any(f => f.FeatureName == "Lab Workflow Integration");
                lstPatient = _workflowRepo.GetAllOrderOnWorkflow(HospitalID, ClinicId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new
            {
                lstPatient = lstPatient,
                isLabIntegrationFeaturesExists = isLabIntegrationFeaturesExists
            });

        }
        [HttpGet("GetAllRadiologyOrderOnWorkflow")]
        public JsonResult GetAllRadiologyOrderOnWorkflow(long ClinicID) // add clinicId ticket no 225
        {
            List<WorkFlowInfo> lstPatient = new List<WorkFlowInfo>();
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));

                int UserID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));// add userseqid ticket no 225
                List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");// add userseqid ticket no 225
                ClinicID = logins[0].ClinicID;// add userseqid ticket no 225


                lstPatient = _workflowRepo.GetAllRadiologyOrderOnWorkflow(HospitalID, ClinicID); // add clinicId ticket no 225
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstPatient);  
        }
        [HttpGet("GetTestDeatailsByOrderID_Unauth")]
        public JsonResult GetTestDeatailsByOrderID_Unauth(long OrderID, string VisitID)
        {
            List<TestView> lstResult = new List<TestView>();
            List<ResultEntryInfo> lstTestInfo = new List<ResultEntryInfo>();
            List<ResultEntryInfo> lstPackageTestInfo = new List<ResultEntryInfo>();
            List<ResultEntryInfo> lstMaster = new List<ResultEntryInfo>();
            List<ComboInfo> lstCombo = new List<ComboInfo>();
            List<Patient> lstPatient = new List<Patient>();
            List<NumericResult> lstnumericResults = new List<NumericResult>();
            List<MachineMaster> lstMachine = new List<MachineMaster>();

            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            try
            {

                lstResult = _workflowRepo.GetTestDeatailsByOrderID_Unauth(OrderID);
                lstPatient = _workflowRepo.GetPatientDetailsByOrderID(OrderID, VisitID);
                string Gender = lstPatient[0].Gender;
                int AgeYear = Convert.ToInt32(lstPatient[0].AgeYear);
                int AgeMonth = Convert.ToInt32(lstPatient[0].AgeMonth);
                int AgeDays = Convert.ToInt32(lstPatient[0].AgeDay);
                for (int count = 0; count < lstResult.Count; count++)
                {

                    bool IsProfile = lstResult[count].IsProfile;
                    bool IsPackage = lstResult[count].IsPackage;
                    long TestId = lstResult[count].TestId;
                    string TestName = lstResult[count].TestName;
                    string DepartmentName = lstResult[count].DepartmentName;
                    string TestProperty = lstResult[count].TestProperty;
                    string TestUom = lstResult[count].TestUom;
                    int Profileid = lstResult[count].ProfileID;
                    int PackageID = lstResult[count].PackageID;
                    int TestOrderID = lstResult[count].TestOrderId;
                    string Method = lstResult[count].Method;
                    ResultEntryInfo resultEntryInfo = new ResultEntryInfo();
                    resultEntryInfo.LIS_ProfileID = Profileid;
                    resultEntryInfo.TestId = TestId;
                    resultEntryInfo.TestName = TestName;
                    resultEntryInfo.TestProperty = TestProperty;
                    resultEntryInfo.DepartmentName = DepartmentName;
                    resultEntryInfo.IsProfile = IsProfile;
                    resultEntryInfo.LIS_ProfileID = Profileid;
                    resultEntryInfo.IsPackage = IsPackage;
                    resultEntryInfo.LIS_PackageID = PackageID;
                    resultEntryInfo.TestUom = TestUom;
                    resultEntryInfo.TestOrderId = TestOrderID;
                    resultEntryInfo.IsCalculated = lstResult[count].IsCalculated;
                    resultEntryInfo.Method = lstResult[count].Method;
                    resultEntryInfo.IsInterface = lstResult[count].IsInterface;
                    List<ComboInfo> lstComboAdd = _labsetupRepo.GetComboMasterByTestid(TestId, HospitalID);
                    if (lstComboAdd.Count > 0)
                        lstCombo.AddRange(lstComboAdd);
                    List<ReferenceValueMappings> referenceValues = _workflowRepo.GetRefRangeByTestId(TestId, Gender, Method);
                    List<RefMinMaxInfo> refMinMaxInfos = GetResult(referenceValues, AgeYear, AgeMonth, AgeDays, Gender);
                    if (refMinMaxInfos.Count > 0)
                    {
                        if ((refMinMaxInfos[0].MinValue == "" || refMinMaxInfos[0].MaxValue == "") && refMinMaxInfos[0].IsLowerComments == "True")
                        {
                            if (TestProperty == "Paragraph" || TestProperty == "Text" || TestProperty == "Combo" || TestProperty == "Present/Absent" || TestProperty == "Yes / No")
                            {
                                resultEntryInfo.ResultValue = "";
                            }
                            else
                            {
                                if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue) && !string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                                    resultEntryInfo.ResultValue = refMinMaxInfos[0].MinValue + " - " + refMinMaxInfos[0].MaxValue;
                                else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue))
                                    resultEntryInfo.ResultValue = refMinMaxInfos[0].MinCondition + refMinMaxInfos[0].MinValue;
                                else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                                    resultEntryInfo.ResultValue = refMinMaxInfos[0].Maxcondition + refMinMaxInfos[0].MaxValue;
                            }

                        }
                        else if (refMinMaxInfos[0].IsLowerComments == "False" && (TestProperty == "Paragraph" || TestProperty == "Text" || TestProperty == "Combo" || TestProperty == "Present/Absent" || TestProperty == "Yes / No"))
                        {
                            resultEntryInfo.ResultValue = "";
                        }
                        else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue) && !string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                            resultEntryInfo.ResultValue = refMinMaxInfos[0].MinValue + " - " + refMinMaxInfos[0].MaxValue;
                        else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue))
                            resultEntryInfo.ResultValue = refMinMaxInfos[0].MinCondition + refMinMaxInfos[0].MinValue;
                        else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                            resultEntryInfo.ResultValue = refMinMaxInfos[0].Maxcondition + refMinMaxInfos[0].MaxValue;


                        else
                            resultEntryInfo.ResultValue = "";
                        resultEntryInfo.Comments = refMinMaxInfos[0].Comments;
                        resultEntryInfo.MinValue = refMinMaxInfos[0].MinValue;
                        resultEntryInfo.MaxValue = refMinMaxInfos[0].MaxValue;
                        resultEntryInfo.IsLowerComments = refMinMaxInfos[0].IsLowerComments;
                        resultEntryInfo.LowerComments = refMinMaxInfos[0].LowerComments;
                    }
                    else
                    {
                        resultEntryInfo.ResultValue = "";
                        resultEntryInfo.Comments = "";
                        resultEntryInfo.MinValue = "";
                        resultEntryInfo.MaxValue = "";
                        resultEntryInfo.IsLowerComments = "";
                        resultEntryInfo.LowerComments = "";
                    }
                    lstMaster.Add(resultEntryInfo);
                    if (IsProfile)
                    {
                        List<ResultEntryInfo> entryInfos = new List<ResultEntryInfo>();
                        entryInfos = _workflowRepo.GetTestByProfileID(Profileid, HospitalID);
                        if (entryInfos.Count > 0)
                        {
                            for (int i = 0; i < entryInfos.Count; i++)
                            {
                                long TestID = entryInfos[i].TestId;
                                string Sex = entryInfos[i].Gender;
                                TestProperty = entryInfos[i].TestProperty;
                                Method = entryInfos[i].Method;
                                referenceValues = _workflowRepo.GetRefRangeByTestId(TestID, Gender, Method);
                                refMinMaxInfos = GetResult(referenceValues, AgeYear, AgeMonth, AgeDays, Gender);
                                List<ComboInfo> lstComboAddProfile = _labsetupRepo.GetComboMasterByTestid(TestID, HospitalID);
                                if (lstComboAddProfile.Count > 0)
                                    lstCombo.AddRange(lstComboAddProfile);
                                if (refMinMaxInfos.Count > 0)
                                {
                                    if ((refMinMaxInfos[0].MinValue == "" || refMinMaxInfos[0].MaxValue == "") && refMinMaxInfos[0].IsLowerComments == "True")
                                    {
                                        if (TestProperty == "Paragraph" || TestProperty == "Text" || TestProperty == "Combo" || TestProperty == "Present/Absent" || TestProperty == "Yes / No")
                                        {
                                            entryInfos[i].ResultValue = "";
                                        }
                                        else
                                        {
                                            if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue) && !string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                                                entryInfos[i].ResultValue = refMinMaxInfos[0].MinValue + " - " + refMinMaxInfos[0].MaxValue;
                                            else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue))
                                                entryInfos[i].ResultValue = refMinMaxInfos[0].MinCondition + refMinMaxInfos[0].MinValue;
                                            else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                                                entryInfos[i].ResultValue = refMinMaxInfos[0].Maxcondition + refMinMaxInfos[0].MaxValue;
                                        }

                                    }
                                    else if (refMinMaxInfos[0].IsLowerComments == "False" && (TestProperty == "Paragraph" || TestProperty == "Text" || TestProperty == "Combo" || TestProperty == "Present/Absent" || TestProperty == "Yes / No"))
                                    {
                                        resultEntryInfo.ResultValue = "";
                                    }
                                    else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue) && !string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                                        entryInfos[i].ResultValue = refMinMaxInfos[0].MinValue + " - " + refMinMaxInfos[0].MaxValue;
                                    else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue))
                                        entryInfos[i].ResultValue = refMinMaxInfos[0].MinCondition + refMinMaxInfos[0].MinValue;
                                    else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                                        entryInfos[i].ResultValue = refMinMaxInfos[0].Maxcondition + refMinMaxInfos[0].MaxValue;

                                    else
                                        entryInfos[i].ResultValue = "";
                                    entryInfos[i].Comments = refMinMaxInfos[0].Comments;
                                    entryInfos[i].MinValue = refMinMaxInfos[0].MinValue;
                                    entryInfos[i].MaxValue = refMinMaxInfos[0].MaxValue;
                                    entryInfos[i].IsLowerComments = refMinMaxInfos[0].IsLowerComments;
                                    entryInfos[i].LowerComments = refMinMaxInfos[0].LowerComments;
                                }
                                else
                                {
                                    entryInfos[i].ResultValue = "";
                                    entryInfos[i].Comments = "";
                                    entryInfos[i].MinValue = "";
                                    entryInfos[i].MaxValue = "";
                                    entryInfos[i].IsLowerComments = "";
                                    entryInfos[i].LowerComments = "";
                                }
                            }
                        }
                        lstTestInfo.AddRange(entryInfos);
                    }
                    else if (IsPackage)
                    {
                        List<ResultEntryInfo> entryInfos = new List<ResultEntryInfo>();
                        entryInfos = _workflowRepo.GetTestByPackageID(PackageID, HospitalID);
                        if (entryInfos.Count > 0)
                        {
                            for (int i = 0; i < entryInfos.Count; i++)
                            {
                                long TestID = entryInfos[i].TestId;
                                string Sex = entryInfos[i].Gender;
                                TestProperty = entryInfos[i].TestProperty;
                                Method = entryInfos[i].Method;
                                bool IsPackageProfile = entryInfos[i].IsProfile;
                                int PackageProfileID = entryInfos[i].LIS_ProfileID;
                                if (IsPackageProfile)
                                {
                                    List<ResultEntryInfo> PackageentryInfos = new List<ResultEntryInfo>();
                                    PackageentryInfos = _workflowRepo.GetTestByProfileID(PackageProfileID, HospitalID);
                                    for (int j = 0; j < PackageentryInfos.Count; j++)
                                    {
                                        long ProfileTestID = PackageentryInfos[j].TestId;
                                        List<ComboInfo> lstComboAddPackageProfile = _labsetupRepo.GetComboMasterByTestid(ProfileTestID, HospitalID);
                                        if (lstComboAddPackageProfile.Count > 0)
                                            lstCombo.AddRange(lstComboAddPackageProfile);
                                    }
                                }
                                referenceValues = _workflowRepo.GetRefRangeByTestId(TestID, Gender, Method);
                                refMinMaxInfos = GetResult(referenceValues, AgeYear, AgeMonth, AgeDays, Gender);
                                List<ComboInfo> lstComboAddProfile = _labsetupRepo.GetComboMasterByTestid(TestID, HospitalID);
                                if (lstComboAddProfile.Count > 0)
                                    lstCombo.AddRange(lstComboAddProfile);
                                if (refMinMaxInfos.Count > 0)
                                {
                                    if ((refMinMaxInfos[0].MinValue == "" || refMinMaxInfos[0].MaxValue == "") && refMinMaxInfos[0].IsLowerComments == "True")
                                    {
                                        if (TestProperty == "Paragraph" || TestProperty == "Text" || TestProperty == "Combo" || TestProperty == "Present/Absent" || TestProperty == "Yes / No")
                                        {
                                            entryInfos[i].ResultValue = "";
                                        }
                                        else
                                        {
                                            if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue) && !string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                                                entryInfos[i].ResultValue = refMinMaxInfos[0].MinValue + " - " + refMinMaxInfos[0].MaxValue;
                                            else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue))
                                                entryInfos[i].ResultValue = refMinMaxInfos[0].MinCondition + refMinMaxInfos[0].MinValue;
                                            else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                                                entryInfos[i].ResultValue = refMinMaxInfos[0].Maxcondition + refMinMaxInfos[0].MaxValue;
                                        }

                                    }
                                    else if (refMinMaxInfos[0].IsLowerComments == "False" && (TestProperty == "Paragraph" || TestProperty == "Text" || TestProperty == "Combo" || TestProperty == "Present/Absent" || TestProperty == "Yes / No"))
                                    {
                                        resultEntryInfo.ResultValue = "";
                                    }
                                    else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue) && !string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                                        entryInfos[i].ResultValue = refMinMaxInfos[0].MinValue + " - " + refMinMaxInfos[0].MaxValue;
                                    else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue))
                                        entryInfos[i].ResultValue = refMinMaxInfos[0].MinCondition + refMinMaxInfos[0].MinValue;
                                    else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                                        entryInfos[i].ResultValue = refMinMaxInfos[0].Maxcondition + refMinMaxInfos[0].MaxValue;
                                    else
                                        entryInfos[i].ResultValue = "";
                                    entryInfos[i].Comments = refMinMaxInfos[0].Comments;
                                    entryInfos[i].MinValue = refMinMaxInfos[0].MinValue;
                                    entryInfos[i].MaxValue = refMinMaxInfos[0].MaxValue;
                                    entryInfos[i].IsLowerComments = refMinMaxInfos[0].IsLowerComments;
                                    entryInfos[i].LowerComments = refMinMaxInfos[0].LowerComments;
                                }
                                else
                                {
                                    entryInfos[i].ResultValue = "";
                                    entryInfos[i].Comments = "";
                                    entryInfos[i].MinValue = "";
                                    entryInfos[i].MaxValue = "";
                                    entryInfos[i].IsLowerComments = "";
                                    entryInfos[i].LowerComments = "";
                                }
                            }
                        }
                        lstPackageTestInfo.AddRange(entryInfos);
                    }
                }
                lstnumericResults = _workflowRepo.GetNumericResultBySampleCollection(OrderID, HospitalID);

                // 432 // lstMaster = lstMaster.OrderBy(c => c.TestOrderId).ToList();
                lstMachine = _labsetupRepo.GetAllMachine(HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(new
            {
                Header = lstMaster,
                ProfileTest = lstTestInfo,
                Combo = lstCombo,
                Patient = lstPatient,
                Result = lstnumericResults,
                Machine = lstMachine,
                PackageTest = lstPackageTestInfo
            });
        }

        [HttpGet("GetTestDeatailsByOrderID")]
        public JsonResult GetTestDeatailsByOrderID(long OrderID, string VisitID)
        {

            string Result = "";
            bool Isstatus = false;
            long NewCurrentstock = 0;
            long Isactive = 0;
            long ISpurchased = 0;
            bool IScurrentstocklessthanReagentQty = false;
            long ResultCount = 0;
            int Collect = 0;
            int SampleCollected = 0;
            int UserID = 0;
            string StoreName = "";


            List<CurrentStockTimeStamp> lstCurrentStock = new List<CurrentStockTimeStamp>();
            List<TestView> lstResult = new List<TestView>();
            List<ResultEntryInfo> lstTestInfo = new List<ResultEntryInfo>();
            List<ResultEntryInfo> lstPackageTestInfo = new List<ResultEntryInfo>();
            List<ResultEntryInfo> lstMaster = new List<ResultEntryInfo>();
            List<ComboInfo> lstCombo = new List<ComboInfo>();
            List<Patient> lstPatient = new List<Patient>();
            List<NumericResult> lstnumericResults = new List<NumericResult>();
            List<MachineMaster> lstMachine = new List<MachineMaster>();
            List<LabReagentMapping> lstReagent = new List<LabReagentMapping>();
            List<LabReagentMapping> lststock = new List<LabReagentMapping>();
            LabReagentMapping lstbatch = new LabReagentMapping();
            LabReagentMapping lstreagent = new LabReagentMapping();


            List<LabReagentMapping> labReagentmapping = new List<LabReagentMapping>();
            List<CurrentStockTimeStamp> currentStockTimes = new List<CurrentStockTimeStamp>();

            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));

            try
            {
                lstResult = _workflowRepo.GetTestDeatailsByOrderID(OrderID);
                lstPatient = _workflowRepo.GetPatientDetailsByOrderID(OrderID, VisitID);
                string Gender = lstPatient[0].Gender;
                int AgeYear = Convert.ToInt32(lstPatient[0].AgeYear);
                int AgeMonth = Convert.ToInt32(lstPatient[0].AgeMonth);
                int AgeDays = Convert.ToInt32(lstPatient[0].AgeDay);
                for (int count = 0; count < lstResult.Count; count++)
                {

                    bool IsProfile = lstResult[count].IsProfile;
                    bool IsPackage = lstResult[count].IsPackage;
                    long TestId = lstResult[count].TestId;
                    string TestName = lstResult[count].TestName;
                    string DepartmentName = lstResult[count].DepartmentName;
                    string TestProperty = lstResult[count].TestProperty;
                    string TestUom = lstResult[count].TestUom;
                    int Profileid = lstResult[count].ProfileID;
                    int PackageID = lstResult[count].PackageID;
                    int TestOrderID = lstResult[count].TestOrderId;
                    string Method = lstResult[count].Method;
                    ResultEntryInfo resultEntryInfo = new ResultEntryInfo();
                    resultEntryInfo.LIS_ProfileID = Profileid;
                    resultEntryInfo.TestId = TestId;
                    resultEntryInfo.TestName = TestName;
                    resultEntryInfo.TestProperty = TestProperty;
                    resultEntryInfo.DepartmentName = DepartmentName;
                    resultEntryInfo.IsProfile = IsProfile;
                    resultEntryInfo.LIS_ProfileID = Profileid;
                    resultEntryInfo.IsPackage = IsPackage;
                    resultEntryInfo.LIS_PackageID = PackageID;
                    resultEntryInfo.TestUom = TestUom;
                    resultEntryInfo.TestOrderId = TestOrderID;
                    resultEntryInfo.IsCalculated = lstResult[count].IsCalculated;
                    resultEntryInfo.Method = lstResult[count].Method;
                    resultEntryInfo.IsInterface = lstResult[count].IsInterface;
                    List<ComboInfo> lstComboAdd = _labsetupRepo.GetComboMasterByTestid(TestId, HospitalID);
                    if (lstComboAdd.Count > 0)
                        lstCombo.AddRange(lstComboAdd);
                    List<ReferenceValueMappings> referenceValues = _workflowRepo.GetRefRangeByTestId(TestId, Gender, Method);
                    List<RefMinMaxInfo> refMinMaxInfos = GetResult(referenceValues, AgeYear, AgeMonth, AgeDays, Gender);
                    if (refMinMaxInfos.Count > 0)
                    {
                        if ((refMinMaxInfos[0].MinValue == "" || refMinMaxInfos[0].MaxValue == "") && refMinMaxInfos[0].IsLowerComments == "True")
                        {
                            if (TestProperty == "Paragraph" || TestProperty == "Text" || TestProperty == "Combo" || TestProperty == "Present/Absent" || TestProperty == "Yes / No")
                            {
                                resultEntryInfo.ResultValue = "";
                            }
                            else
                            {
                                if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue) && !string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                                    resultEntryInfo.ResultValue = refMinMaxInfos[0].MinValue + " - " + refMinMaxInfos[0].MaxValue;
                                else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue))
                                    resultEntryInfo.ResultValue = refMinMaxInfos[0].MinCondition + refMinMaxInfos[0].MinValue;
                                else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                                    resultEntryInfo.ResultValue = refMinMaxInfos[0].Maxcondition + refMinMaxInfos[0].MaxValue;
                            }

                        }
                        else if (refMinMaxInfos[0].IsLowerComments == "False" && (TestProperty == "Paragraph" || TestProperty == "Text" || TestProperty == "Combo" || TestProperty == "Present/Absent" || TestProperty == "Yes / No"))
                        {
                            resultEntryInfo.ResultValue = "";
                        }
                        else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue) && !string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                            resultEntryInfo.ResultValue = refMinMaxInfos[0].MinValue + " - " + refMinMaxInfos[0].MaxValue;
                        else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue))
                            resultEntryInfo.ResultValue = refMinMaxInfos[0].MinCondition + refMinMaxInfos[0].MinValue;
                        else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                            resultEntryInfo.ResultValue = refMinMaxInfos[0].Maxcondition + refMinMaxInfos[0].MaxValue;


                        else
                            resultEntryInfo.ResultValue = "";
                        resultEntryInfo.Comments = refMinMaxInfos[0].Comments;
                        resultEntryInfo.MinValue = refMinMaxInfos[0].MinValue;
                        resultEntryInfo.MaxValue = refMinMaxInfos[0].MaxValue;
                        resultEntryInfo.IsLowerComments = refMinMaxInfos[0].IsLowerComments;
                        resultEntryInfo.LowerComments = refMinMaxInfos[0].LowerComments;
                    }
                    else
                    {
                        resultEntryInfo.ResultValue = "";
                        resultEntryInfo.Comments = "";
                        resultEntryInfo.MinValue = "";
                        resultEntryInfo.MaxValue = "";
                        resultEntryInfo.IsLowerComments = "";
                        resultEntryInfo.LowerComments = "";
                    }
                    lstMaster.Add(resultEntryInfo);
                    if (IsProfile)
                    {
                        List<ResultEntryInfo> entryInfos = new List<ResultEntryInfo>();
                        entryInfos = _workflowRepo.GetTestByProfileID(Profileid, HospitalID);
                        if (entryInfos.Count > 0)
                        {
                            for (int i = 0; i < entryInfos.Count; i++)
                            {
                                long TestID = entryInfos[i].TestId;
                                string Sex = entryInfos[i].Gender;
                                TestProperty = entryInfos[i].TestProperty;
                                Method = entryInfos[i].Method;
                                referenceValues = _workflowRepo.GetRefRangeByTestId(TestID, Gender, Method);
                                refMinMaxInfos = GetResult(referenceValues, AgeYear, AgeMonth, AgeDays, Gender);
                                List<ComboInfo> lstComboAddProfile = _labsetupRepo.GetComboMasterByTestid(TestID, HospitalID);
                                if (lstComboAddProfile.Count > 0)
                                    lstCombo.AddRange(lstComboAddProfile);
                                if (refMinMaxInfos.Count > 0)
                                {
                                    if ((refMinMaxInfos[0].MinValue == "" || refMinMaxInfos[0].MaxValue == "") && refMinMaxInfos[0].IsLowerComments == "True")
                                    {
                                        if (TestProperty == "Paragraph" || TestProperty == "Text" || TestProperty == "Combo" || TestProperty == "Present/Absent" || TestProperty == "Yes / No")
                                        {
                                            entryInfos[i].ResultValue = "";
                                        }
                                        else
                                        {
                                            if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue) && !string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                                                entryInfos[i].ResultValue = refMinMaxInfos[0].MinValue + " - " + refMinMaxInfos[0].MaxValue;
                                            else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue))
                                                entryInfos[i].ResultValue = refMinMaxInfos[0].MinCondition + refMinMaxInfos[0].MinValue;
                                            else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                                                entryInfos[i].ResultValue = refMinMaxInfos[0].Maxcondition + refMinMaxInfos[0].MaxValue;
                                        }

                                    }
                                    else if (refMinMaxInfos[0].IsLowerComments == "False" && (TestProperty == "Paragraph" || TestProperty == "Text" || TestProperty == "Combo" || TestProperty == "Present/Absent" || TestProperty == "Yes / No"))
                                    {
                                        resultEntryInfo.ResultValue = "";
                                    }
                                    else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue) && !string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                                        entryInfos[i].ResultValue = refMinMaxInfos[0].MinValue + " - " + refMinMaxInfos[0].MaxValue;
                                    else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue))
                                        entryInfos[i].ResultValue = refMinMaxInfos[0].MinCondition + refMinMaxInfos[0].MinValue;
                                    else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                                        entryInfos[i].ResultValue = refMinMaxInfos[0].Maxcondition + refMinMaxInfos[0].MaxValue;

                                    else
                                        entryInfos[i].ResultValue = "";
                                    entryInfos[i].Comments = refMinMaxInfos[0].Comments;
                                    entryInfos[i].MinValue = refMinMaxInfos[0].MinValue;
                                    entryInfos[i].MaxValue = refMinMaxInfos[0].MaxValue;
                                    entryInfos[i].IsLowerComments = refMinMaxInfos[0].IsLowerComments;
                                    entryInfos[i].LowerComments = refMinMaxInfos[0].LowerComments;
                                }
                                else
                                {
                                    entryInfos[i].ResultValue = "";
                                    entryInfos[i].Comments = "";
                                    entryInfos[i].MinValue = "";
                                    entryInfos[i].MaxValue = "";
                                    entryInfos[i].IsLowerComments = "";
                                    entryInfos[i].LowerComments = "";
                                }
                            }
                        }
                        lstTestInfo.AddRange(entryInfos);
                    }
                    else if (IsPackage)
                    {
                        List<ResultEntryInfo> entryInfos = new List<ResultEntryInfo>();
                        entryInfos = _workflowRepo.GetTestByPackageID(PackageID, HospitalID);
                        if (entryInfos.Count > 0)
                        {
                            for (int i = 0; i < entryInfos.Count; i++)
                            {
                                long TestID = entryInfos[i].TestId;
                                string Sex = entryInfos[i].Gender;
                                TestProperty = entryInfos[i].TestProperty;
                                Method = entryInfos[i].Method;
                                bool IsPackageProfile = entryInfos[i].IsProfile;
                                int PackageProfileID = entryInfos[i].LIS_ProfileID;
                                if (IsPackageProfile)
                                {
                                    List<ResultEntryInfo> PackageentryInfos = new List<ResultEntryInfo>();
                                    PackageentryInfos = _workflowRepo.GetTestByProfileID(PackageProfileID, HospitalID);
                                    for (int j = 0; j < PackageentryInfos.Count; j++)
                                    {
                                        long ProfileTestID = PackageentryInfos[j].TestId;
                                        List<ComboInfo> lstComboAddPackageProfile = _labsetupRepo.GetComboMasterByTestid(ProfileTestID, HospitalID);
                                        if (lstComboAddPackageProfile.Count > 0)
                                            lstCombo.AddRange(lstComboAddPackageProfile);
                                    }
                                }
                                referenceValues = _workflowRepo.GetRefRangeByTestId(TestID, Gender, Method);
                                refMinMaxInfos = GetResult(referenceValues, AgeYear, AgeMonth, AgeDays, Gender);
                                List<ComboInfo> lstComboAddProfile = _labsetupRepo.GetComboMasterByTestid(TestID, HospitalID);
                                if (lstComboAddProfile.Count > 0)
                                    lstCombo.AddRange(lstComboAddProfile);
                                if (refMinMaxInfos.Count > 0)
                                {
                                    if ((refMinMaxInfos[0].MinValue == "" || refMinMaxInfos[0].MaxValue == "") && refMinMaxInfos[0].IsLowerComments == "True")
                                    {
                                        if (TestProperty == "Paragraph" || TestProperty == "Text" || TestProperty == "Combo" || TestProperty == "Present/Absent" || TestProperty == "Yes / No")
                                        {
                                            entryInfos[i].ResultValue = "";
                                        }
                                        else
                                        {
                                            if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue) && !string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                                                entryInfos[i].ResultValue = refMinMaxInfos[0].MinValue + " - " + refMinMaxInfos[0].MaxValue;
                                            else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue))
                                                entryInfos[i].ResultValue = refMinMaxInfos[0].MinCondition + refMinMaxInfos[0].MinValue;
                                            else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                                                entryInfos[i].ResultValue = refMinMaxInfos[0].Maxcondition + refMinMaxInfos[0].MaxValue;
                                        }

                                    }
                                    else if (refMinMaxInfos[0].IsLowerComments == "False" && (TestProperty == "Paragraph" || TestProperty == "Text" || TestProperty == "Combo" || TestProperty == "Present/Absent" || TestProperty == "Yes / No"))
                                    {
                                        resultEntryInfo.ResultValue = "";
                                    }
                                    else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue) && !string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                                        entryInfos[i].ResultValue = refMinMaxInfos[0].MinValue + " - " + refMinMaxInfos[0].MaxValue;
                                    else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue))
                                        entryInfos[i].ResultValue = refMinMaxInfos[0].MinCondition + refMinMaxInfos[0].MinValue;
                                    else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                                        entryInfos[i].ResultValue = refMinMaxInfos[0].Maxcondition + refMinMaxInfos[0].MaxValue;
                                    else
                                        entryInfos[i].ResultValue = "";
                                    entryInfos[i].Comments = refMinMaxInfos[0].Comments;
                                    entryInfos[i].MinValue = refMinMaxInfos[0].MinValue;
                                    entryInfos[i].MaxValue = refMinMaxInfos[0].MaxValue;
                                    entryInfos[i].IsLowerComments = refMinMaxInfos[0].IsLowerComments;
                                    entryInfos[i].LowerComments = refMinMaxInfos[0].LowerComments;
                                }
                                else
                                {
                                    entryInfos[i].ResultValue = "";
                                    entryInfos[i].Comments = "";
                                    entryInfos[i].MinValue = "";
                                    entryInfos[i].MaxValue = "";
                                    entryInfos[i].IsLowerComments = "";
                                    entryInfos[i].LowerComments = "";
                                }
                            }
                        }
                        lstPackageTestInfo.AddRange(entryInfos);
                    }

                    lstReagent = _workflowRepo.GetStockMovementBySampleCollection(lstResult[count].TestId, ClinicID);
                    StoreName = _workflowRepo.GetSampleCollectionByStorename(ClinicID);//Ticket no 425
                    labReagentmapping = _labsetupRepo.GetLabReagentmappingBySeqId(lstResult[count].TestId, ClinicID);

                    if (lstReagent.Count > 0 && lstReagent[0].qty1 > 0 && labReagentmapping[0].IsStatus == true)  // && currentStockTimes[0].PH_CUR_STOCK== 0
                    {


                        if (!string.IsNullOrWhiteSpace(lstReagent[0].ReagentName1))
                        {
                            long Drugcode = Convert.ToInt64(lstReagent[0].ReagentName1);
                            lstbatch.Batch1 = _workflowRepo.GetSampleCollectionByBatchNo(Drugcode, StoreName, TestId, ClinicID);

                            //GetReagentDetailsByTestID(HospitalID, ClinicID, lstResult[0].TestId, OrderID, Batch);

                            if (!string.IsNullOrWhiteSpace(lstbatch.Batch1))
                            {
                                currentStockTimes = _cashBillRepo.GetTimeStampByBatch(lstbatch.Batch1, (int)Drugcode, StoreName);
                                byte[] LastTimeStamp = currentStockTimes[0].LastTimeStamp;
                                currentStockTimes = _cashBillRepo.GetTimeStampByTimeStamp(lstbatch.Batch1, (int)Drugcode, StoreName, LastTimeStamp);
                                if (currentStockTimes.Count > 0)
                                {
                                }
                                else
                                {
                                    currentStockTimes = _cashBillRepo.GetTimeStampByBatch(lstbatch.Batch1, (int)Drugcode, StoreName);
                                }
                                Isstatus = labReagentmapping[0].IsStatus;
                                ISpurchased = currentStockTimes.Count;
                                NewCurrentstock = currentStockTimes[0].PH_CUR_STOCK; // added new var 425
                                int CurrentStock = 0;
                                if (currentStockTimes[0].PH_CUR_STOCK >= lstReagent[0].qty1)
                                {
                                    CurrentStock = currentStockTimes[0].PH_CUR_STOCK - (int)lstReagent[0].qty1;

                                }
                                else
                                {


                                    if (currentStockTimes[0].PH_CUR_STOCK < lstReagent[0].qty1) ;
                                    {
                                        IScurrentstocklessthanReagentQty = true;
                                    }

                                }
                                string Remarks = "Consumed";
                                //string Reference = sampleCollectionInfo.OrderID.ToString();

                            }
                            else
                            {
                                ISpurchased = 0;
                                Isstatus = labReagentmapping[0].IsStatus;


                            }


                        }
                        if (!string.IsNullOrWhiteSpace(lstReagent[0].ReagentName2))
                        {
                            long Drugcode = Convert.ToInt64(lstReagent[0].ReagentName2);
                            lstbatch.Batch2 = _workflowRepo.GetSampleCollectionByBatchNo(Drugcode, StoreName, TestId, ClinicID);
                            //lststock = _workflowRepo.GetReagentDetailsByTestID(HospitalID, ClinicID, lstResult[0].TestId, OrderID, Batch);

                            if (!string.IsNullOrWhiteSpace(lstbatch.Batch2))
                            {
                                currentStockTimes = _cashBillRepo.GetTimeStampByBatch(lstbatch.Batch2, (int)Drugcode, StoreName);
                                byte[] LastTimeStamp = currentStockTimes[0].LastTimeStamp;

                                currentStockTimes = _cashBillRepo.GetTimeStampByTimeStamp(lstbatch.Batch2, (int)Drugcode, StoreName, LastTimeStamp);
                                if (currentStockTimes.Count > 0)
                                {
                                }
                                else
                                {
                                    currentStockTimes = _cashBillRepo.GetTimeStampByBatch(lstbatch.Batch2, (int)Drugcode, StoreName);
                                }
                                Isstatus = labReagentmapping[0].IsStatus;
                                ISpurchased = currentStockTimes.Count;
                                NewCurrentstock = currentStockTimes[0].PH_CUR_STOCK;
                                int CurrentStock = 0;
                                if (currentStockTimes[0].PH_CUR_STOCK >= lstReagent[0].qty2)
                                {
                                    CurrentStock = currentStockTimes[0].PH_CUR_STOCK - (int)lstReagent[0].qty2;

                                }
                                else
                                {
                                    if (currentStockTimes[0].PH_CUR_STOCK < lstReagent[0].qty2) ;
                                    {
                                        IScurrentstocklessthanReagentQty = true;
                                    }
                                }
                                string Remarks = "Consumed";
                                // string Reference = sampleCollectionInfo.OrderID.ToString();
                            }
                            else
                            {
                                ISpurchased = 0;
                                Isstatus = labReagentmapping[0].IsStatus;

                            }



                        }

                        if (!string.IsNullOrWhiteSpace(lstReagent[0].ReagentName3))
                        {
                            long Drugcode = Convert.ToInt64(lstReagent[0].ReagentName3);


                            lstbatch.Batch3 = _workflowRepo.GetSampleCollectionByBatchNo(Drugcode, StoreName, TestId, ClinicID);
                            //lststock = _workflowRepo.GetReagentDetailsByTestID(HospitalID, ClinicID, lstResult[0].TestId, OrderID, Batch);

                            if (!string.IsNullOrWhiteSpace(lstbatch.Batch3))
                            {
                                currentStockTimes = _cashBillRepo.GetTimeStampByBatch(lstbatch.Batch3, (int)Drugcode, StoreName);
                                byte[] LastTimeStamp = currentStockTimes[0].LastTimeStamp;
                                currentStockTimes = _cashBillRepo.GetTimeStampByTimeStamp(lstbatch.Batch3, (int)Drugcode, StoreName, LastTimeStamp);
                                if (currentStockTimes.Count > 0)
                                {
                                }
                                else
                                {
                                    currentStockTimes = _cashBillRepo.GetTimeStampByBatch(lstbatch.Batch3, (int)Drugcode, StoreName);
                                }
                                Isstatus = labReagentmapping[0].IsStatus;
                                ISpurchased = currentStockTimes.Count;
                                NewCurrentstock = currentStockTimes[0].PH_CUR_STOCK;
                                int CurrentStock = 0;
                                if (currentStockTimes[0].PH_CUR_STOCK >= lstReagent[0].qty3)
                                {
                                    CurrentStock = currentStockTimes[0].PH_CUR_STOCK - (int)lstReagent[0].qty3;

                                }
                                else
                                {
                                    if (currentStockTimes[0].PH_CUR_STOCK < lstReagent[0].qty3) ;
                                    {
                                        IScurrentstocklessthanReagentQty = true;
                                    }
                                }
                                string Remarks = "Consumed";
                                //string Reference = sampleCollectionInfo.OrderID.ToString();
                            }
                            else
                            {
                                ISpurchased = 0;
                                Isstatus = labReagentmapping[0].IsStatus;

                            }


                        }
                    }
                    //long Reagent1;
                    //if (!long.TryParse(lstReagent[0].ReagentName1, out Reagent1))
                    //{
                    //    Reagent1 = 0;
                    //}

                    //long Reagent2;
                    //if (!long.TryParse(lstReagent[0].ReagentName2, out Reagent2))
                    //{
                    //    Reagent2 = 0;
                    //}

                    //long Reagent3;
                    //if (!long.TryParse(lstReagent[0].ReagentName3, out Reagent3))
                    //{
                    //    Reagent3 = 0;
                    //}
                    long Reagent1 = 0;
                    long Reagent2 = 0;
                    long Reagent3 = 0;

                    // Check if lstReagent has at least one element
                    if (lstReagent.Count > 0)
                    {
                        // Check and convert ReagentName1
                        if (!string.IsNullOrEmpty(lstReagent[0].ReagentName1))
                        {
                            long.TryParse(lstReagent[0].ReagentName1, out Reagent1);
                        }

                        // Check and convert ReagentName2
                        if (!string.IsNullOrEmpty(lstReagent[0].ReagentName2))
                        {
                            long.TryParse(lstReagent[0].ReagentName2, out Reagent2);
                        }

                        // Check and convert ReagentName3
                        if (!string.IsNullOrEmpty(lstReagent[0].ReagentName3))
                        {
                            long.TryParse(lstReagent[0].ReagentName3, out Reagent3);
                        }
                    }

                    string Batch1 = string.IsNullOrEmpty(lstbatch.Batch1) ? "" : lstbatch.Batch1;
                    string Batch2 = string.IsNullOrEmpty(lstbatch.Batch2) ? "" : lstbatch.Batch2;
                    string Batch3 = string.IsNullOrEmpty(lstbatch.Batch3) ? "" : lstbatch.Batch3;


                    //long Reagent1 = Convert.ToInt32(lstReagent[0].ReagentName1);
                    //long Reagent2 = Convert.ToInt32(lstReagent[0].ReagentName2);
                    //long Reagent3 = Convert.ToInt32(lstReagent[0].ReagentName3);

                    ///long Reagent3 = 0;
                    //resultEntryInfo.PH_CUR_STOCK = currentStockTimes[0].PH_CUR_STOCK;
                    var CurrentResults = _labsetupRepo.GetReagentStockDetailsbyTestID(ClinicID, lstResult[count].TestId, HospitalID, Reagent1, OrderID, Reagent2, Reagent3, Batch1, Batch2, Batch3);
                    lststock.AddRange(CurrentResults);

                }
                lstnumericResults = _workflowRepo.GetNumericResultBySampleCollection(OrderID, HospitalID);

                // 432 // lstMaster = lstMaster.OrderBy(c => c.TestOrderId).ToList();
                lstMachine = _labsetupRepo.GetAllMachine(HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(new
            {
                lststock = lststock,
                labReagentmapping = labReagentmapping,
                Islabreagentcreated = Isactive,
                lsStatus = Isstatus,
                IsQtyless = IScurrentstocklessthanReagentQty,
                ISpurchased = ISpurchased,
                lstcurrentstock = NewCurrentstock,
                Header = lstMaster,
                ProfileTest = lstTestInfo,
                Combo = lstCombo,
                Patient = lstPatient,
                Result = lstnumericResults,
                Machine = lstMachine,
                PackageTest = lstPackageTestInfo
            });
        }

        [HttpGet("GetProfileTestDeatailsByOrderID")]
        public JsonResult GetProfileTestDeatailsByOrderID(int ProfileID, long OrderID, string VisitID)
        {
            List<ResultEntryInfo> lstTestInfo = new List<ResultEntryInfo>();
            List<Patient> lstPatient = new List<Patient>();
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstPatient = _workflowRepo.GetPatientDetailsByOrderID(OrderID, VisitID);
                string Gender = lstPatient[0].Gender;
                int AgeYear = Convert.ToInt32(lstPatient[0].AgeYear);
                int AgeMonth = Convert.ToInt32(lstPatient[0].AgeMonth);
                int AgeDays = Convert.ToInt32(lstPatient[0].AgeDay);
                List<ResultEntryInfo> entryInfos = new List<ResultEntryInfo>();
                entryInfos = _workflowRepo.GetTestByProfileID(ProfileID, HospitalID);
                if (entryInfos.Count > 0)
                {
                    for (int i = 0; i < entryInfos.Count; i++)
                    {
                        long TestID = entryInfos[i].TestId;
                        string Sex = entryInfos[i].Gender;
                        string Method = entryInfos[i].Method;
                        List<ReferenceValueMappings> referenceValues = _workflowRepo.GetRefRangeByTestId(TestID, Gender, Method);
                        List<RefMinMaxInfo> refMinMaxInfos = GetResult(referenceValues, AgeYear, AgeMonth, AgeDays, Gender);
                        if (refMinMaxInfos.Count > 0)
                        {
                            if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue) && !string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                                entryInfos[i].ResultValue = refMinMaxInfos[0].MinValue + " - " + refMinMaxInfos[0].MaxValue;
                            else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue))
                                entryInfos[i].ResultValue = refMinMaxInfos[0].MinCondition + refMinMaxInfos[0].MinValue;
                            else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                                entryInfos[i].ResultValue = refMinMaxInfos[0].Maxcondition + refMinMaxInfos[0].MaxValue;
                            else
                                entryInfos[i].ResultValue = "";
                            entryInfos[i].Comments = refMinMaxInfos[0].Comments;
                            entryInfos[i].MinValue = refMinMaxInfos[0].MinValue;
                            entryInfos[i].MaxValue = refMinMaxInfos[0].MaxValue;
                        }
                        else
                        {
                            entryInfos[i].ResultValue = "";
                            entryInfos[i].Comments = "";
                            entryInfos[i].MinValue = "";
                            entryInfos[i].MaxValue = "";
                        }
                    }
                }
                lstTestInfo.AddRange(entryInfos);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstTestInfo);
        }
        private List<RefMinMaxInfo> GetResult(List<ReferenceValueMappings> referenceValueMappings, int Year, int Month, int Days, string Gender)
        {
            List<RefMinMaxInfo> refMinMaxInfos = new List<RefMinMaxInfo>();
            try
            {
                if (referenceValueMappings.Count > 0)
                {
                    for (int count = 0; count < referenceValueMappings.Count; count++)
                    {
                        try
                        {
                            int AgeValue2 = 0;
                            if (!string.IsNullOrWhiteSpace(referenceValueMappings[count].LIR_VALUE2))
                            {
                                AgeValue2 = Convert.ToInt32(referenceValueMappings[count].LIR_VALUE2);
                            }
                            else
                            {
                                AgeValue2 = 0;
                            }
                            string LIR_CONDITION1 = referenceValueMappings[count].LIR_CONDITION1;
                            string LIR_CONDITION2 = referenceValueMappings[count].LIR_CONDITION2;
                            int LIR_VALUE1 = Convert.ToInt32(referenceValueMappings[count].LIR_VALUE1);
                            int LIR_VALUE2 = AgeValue2;
                            string LIR_AGEVALUE1 = referenceValueMappings[count].LIR_AGEVALUE1;
                            string LIR_AGEVALUE2 = referenceValueMappings[count].LIR_AGEVALUE2;
                            string LIS_GENDER = referenceValueMappings[count].LIS_GENDER;
                            string LIR_LOGIC1 = referenceValueMappings[count].LIR_LOGIC1;
                            bool Value1 = false;
                            bool Value2 = false;
                            var today = DateTime.Today;
                            var age = today.Year - Year;
                            DateTime startDate = DateTime.Today;
                            DateTime endDate = new DateTime(age, 1, 01);
                            string totalDays = Convert.ToString((startDate - endDate).TotalDays);
                            int YearMonth = 12;
                            if (Year > 0)
                            {
                                totalDays = Convert.ToString(Year * 30.4167 * YearMonth);
                                string[] a = totalDays.Split(".");
                                totalDays = a[0];
                            }
                            decimal mon = Convert.ToDecimal(totalDays);
                            //var totalMonths = Math.Truncate((mon % 365));
                            if (!string.IsNullOrEmpty(LIR_AGEVALUE1))
                            {
                                if (LIR_AGEVALUE1 == "Year")
                                {
                                    Value1 = Operator(LIR_CONDITION1, Year, LIR_VALUE1);
                                    if (!string.IsNullOrWhiteSpace(LIR_CONDITION2))
                                        Value2 = Operator(LIR_CONDITION2, Year, LIR_VALUE2);
                                }
                                else if (LIR_AGEVALUE1 == "Month")
                                {
                                    //if (Year <= 0)
                                    //{
                                    if (Year == 0)
                                    {
                                        totalDays = "0";
                                    }
                                    var days = Month * 30.4167;
                                    int TotalDays = Convert.ToInt32(totalDays) + Convert.ToInt32(days);
                                    var LIR_VALUE = Convert.ToInt32(LIR_VALUE1 * 30.4167);
                                    var VALU2 = Convert.ToInt32(LIR_VALUE2 * 30.4167);
                                    Value1 = Operator(LIR_CONDITION1, TotalDays, LIR_VALUE);
                                    if (!string.IsNullOrWhiteSpace(LIR_CONDITION2))
                                        Value2 = Operator(LIR_CONDITION2, TotalDays, VALU2);
                                    //}
                                }
                                else
                                {
                                    //if (Year <= 0 && Month <= 0)
                                    //{
                                    var Monthasdays = Convert.ToInt32(Month * 30.4167);
                                    if (Year == 0)
                                    {
                                        totalDays = "0";
                                    }

                                    int TotalDays = Convert.ToInt32(totalDays) + Convert.ToInt32(Days) + Convert.ToInt32(Monthasdays);
                                    if (TotalDays > 0 || Days > 0)
                                    {
                                        Value1 = Operator(LIR_CONDITION1, TotalDays, LIR_VALUE1);
                                        if (!string.IsNullOrWhiteSpace(LIR_CONDITION2))
                                            Value2 = Operator(LIR_CONDITION2, TotalDays, LIR_VALUE2);
                                    }

                                    //}
                                }
                            }
                            if (!string.IsNullOrEmpty(LIR_LOGIC1))
                            {
                                if (LIR_LOGIC1.Equals("AND"))
                                {
                                    if (Value1 && Value2)
                                    {
                                        RefMinMaxInfo maxInfo = new RefMinMaxInfo()
                                        {
                                            MinValue = referenceValueMappings[count].LIR_MINIMUM_VALUE,
                                            MaxValue = referenceValueMappings[count].LIR_MAXIMUM_VALUE,
                                            RefResult = referenceValueMappings[count].LIR_RESULTVALUE,
                                            Comments = referenceValueMappings[count].Comments,
                                            RefComments = referenceValueMappings[count].RefComments,
                                            MinCondition = referenceValueMappings[count].LIR_MINIMUM_VALUE_CONDITION,
                                            Maxcondition = referenceValueMappings[count].LIR_MAXIMUM_VALUE_CONDITION,
                                            IsLowerComments = referenceValueMappings[count].IsLowerComments,
                                            LowerComments = referenceValueMappings[count].LowerComments
                                        };
                                        refMinMaxInfos.Add(maxInfo);
                                        break;
                                    }
                                }
                                else if (LIR_LOGIC1.Equals("OR"))
                                {
                                    if (Value1 || Value2)
                                    {
                                        RefMinMaxInfo maxInfo = new RefMinMaxInfo()
                                        {
                                            MinValue = referenceValueMappings[count].LIR_MINIMUM_VALUE,
                                            MaxValue = referenceValueMappings[count].LIR_MAXIMUM_VALUE,
                                            RefResult = referenceValueMappings[count].LIR_RESULTVALUE,
                                            Comments = referenceValueMappings[count].Comments,
                                            RefComments = referenceValueMappings[count].RefComments,
                                            IsLowerComments = referenceValueMappings[count].IsLowerComments,
                                            LowerComments = referenceValueMappings[count].LowerComments
                                        };
                                        refMinMaxInfos.Add(maxInfo);
                                        break;
                                    }
                                }
                            }
                            else
                            {
                                if (Value1)
                                {
                                    RefMinMaxInfo maxInfo = new RefMinMaxInfo()
                                    {
                                        MinValue = referenceValueMappings[count].LIR_MINIMUM_VALUE,
                                        MaxValue = referenceValueMappings[count].LIR_MAXIMUM_VALUE,
                                        RefResult = referenceValueMappings[count].LIR_RESULTVALUE,
                                        Comments = referenceValueMappings[count].Comments,
                                        RefComments = referenceValueMappings[count].RefComments,
                                        MinCondition = referenceValueMappings[count].LIR_MINIMUM_VALUE_CONDITION,
                                        Maxcondition = referenceValueMappings[count].LIR_MAXIMUM_VALUE_CONDITION,
                                        IsLowerComments = referenceValueMappings[count].IsLowerComments,
                                        LowerComments = referenceValueMappings[count].LowerComments
                                    };
                                    refMinMaxInfos.Add(maxInfo);
                                    break;
                                }

                                if (LIS_GENDER == null)
                                {
                                    RefMinMaxInfo maxInfo = new RefMinMaxInfo()
                                    {
                                        RefResult = referenceValueMappings[count].LIR_RESULTVALUE,
                                        Comments = referenceValueMappings[count].Comments,
                                        RefComments = referenceValueMappings[count].RefComments,
                                        MinCondition = referenceValueMappings[count].LIR_MINIMUM_VALUE_CONDITION,
                                        Maxcondition = referenceValueMappings[count].LIR_MAXIMUM_VALUE_CONDITION,
                                        IsLowerComments = referenceValueMappings[count].IsLowerComments,
                                        LowerComments = referenceValueMappings[count].LowerComments
                                    };
                                    refMinMaxInfos.Add(maxInfo);
                                    break;



                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            _errorlog.WriteErrorLog(ex.ToString());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return refMinMaxInfos;
        }
        private static bool Operator(string logic, int x, int y)
        {
            return logic switch
            {
                ">" => x > y,
                ">=" => x >= y,
                "<" => x < y,
                "<=" => x <= y,
                "=" => x == y,
                _ => throw new Exception("invalid logic"),
            };
        }
        [HttpGet("GetPickListDetailsByTestId")]
        public List<PickList> GetPickListDetailsByTestId(long TestId)
        {
            List<PickList> lstResult = new List<PickList>();
            try
            {
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _workflowRepo.GetPickListDetailsByTestId(Hospitalid, TestId);
            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }
            return lstResult;
        }
        [HttpPost("ResultSave")]
        public JsonResult ResultSave([FromBody] ResultInfo resultInfo)
        {
            string Result = "";
            bool Isstatus = false;
            long NewCurrentstock = 0;
            long ResultCount = 0;
            string featuresName = "";
            string StoreName = "";

            List<Patient> lstPatient = new List<Patient>();
            List<FeaturesInfo> lstfeatures = new List<FeaturesInfo>();
            List<LabReagentMapping> labReagentmapping = new List<LabReagentMapping>();

            List<LabReagentMapping> lstReagent = new List<LabReagentMapping>();
            List<CurrentStockInfo> lstResult = new List<CurrentStockInfo>();

            List<CurrentStockTimeStamp> currentStockTimes = new List<CurrentStockTimeStamp>();

            List<SampleCollectionInfo> sampleCollectionInfo = new List<SampleCollectionInfo>();

            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid")); 
            int UserID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));
            long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));

            if (resultInfo.ResultValues.Length > 0)
            {
                long OrderId = resultInfo.ResultValues[0].OrderID;
                string VisitId = resultInfo.ResultValues[0].VisitID;
                int TotalCount = resultInfo.ResultValues.Length;
                try
                {
                    if (resultInfo.ResultValues.Length > 0)
                    {
                        //ticket no 432 result pending value minus issue fix
                        resultInfo.ResultValues = resultInfo.ResultValues.GroupBy(c => new { c.TestId }).Select(c => c.First()).ToArray();

                        for (int count = 0; count < resultInfo.ResultValues.Length; count++)
                        {
                            ResultValues resultValues = new ResultValues
                            {
                                LIS_TESTID = resultInfo.ResultValues[count].TestId,
                                LIS_ORDERID = resultInfo.ResultValues[count].OrderID,
                                LIS_PROFILEID = resultInfo.ResultValues[count].LIS_ProfileID,
                                LIS_GENDER = resultInfo.ResultValues[count].Gender,
                                HospitalID = HospitalID,
                                Lis_Result_Range = resultInfo.ResultValues[count].ResultValue,
                                LIS_REFRANGE = resultInfo.ResultValues[count].ResultValue,
                                LIS_CREATEBY = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                CREATEDDTTM = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                                MODIFYDTTM = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                                LIS_MODIFYBY = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                LIS_UNITS = resultInfo.ResultValues[count].TestUom,
                                MethodName = resultInfo.ResultValues[count].Method,
                                MachineName = resultInfo.ResultValues[count].MachineName,
                                LIS_Testcomment = resultInfo.ResultValues[count].LIS_Testcomment
                            };
                            lstReagent = _workflowRepo.GetStockMovementBySampleCollection(resultValues.LIS_TESTID, ClinicID);


                            labReagentmapping = _labsetupRepo.GetLabReagentmappingBySeqId(resultValues.LIS_TESTID, ClinicID);

                            StoreName = _workflowRepo.GetSampleCollectionByStorename(ClinicID);//Ticket no 425

                            if (lstReagent.Count > 0 && lstReagent[0].qty1 > 0 && labReagentmapping[0].IsStatus == true && resultInfo.ResultValues[count].LIS_RESULT != "" && resultInfo.ResultValues[count].LIS_RESULT_PARAGRAPH !="") //&& resultInfo.isVerified!=true
                            {


                                if (!string.IsNullOrWhiteSpace(lstReagent[0].ReagentName1))
                                {
                                    resultInfo.StoreName = StoreName;
                                    long Drugcode = Convert.ToInt64(lstReagent[0].ReagentName1);
                                    string Batch = _workflowRepo.GetSampleCollectionByBatchNo(Drugcode, resultInfo.StoreName, resultValues.LIS_TESTID, ClinicID);
                                    if (!string.IsNullOrWhiteSpace(Batch))
                                    {
                                        currentStockTimes = _cashBillRepo.GetTimeStampByBatch(Batch, (int)Drugcode, resultInfo.StoreName);
                                        byte[] LastTimeStamp = currentStockTimes[0].LastTimeStamp;
                                        currentStockTimes = _cashBillRepo.GetTimeStampByTimeStamp(Batch, (int)Drugcode, resultInfo.StoreName, LastTimeStamp);
                                        if (currentStockTimes.Count > 0)
                                        {
                                        }
                                        else
                                        {
                                            currentStockTimes = _cashBillRepo.GetTimeStampByBatch(Batch, (int)Drugcode, resultInfo.StoreName);
                                        }
                                        Isstatus = labReagentmapping[0].IsStatus;
                                        NewCurrentstock = currentStockTimes[0].PH_CUR_STOCK; // added new var 425
                                        int CurrentStock = 0;
                                        if (currentStockTimes[0].PH_CUR_STOCK >= lstReagent[0].qty1)
                                        {
                                            CurrentStock = currentStockTimes[0].PH_CUR_STOCK - (int)lstReagent[0].qty1;

                                        }
                                        else
                                        {

                                        }
                                        string Remarks = "Consumed";
                                        string Reference = resultValues.LIS_ORDERID.ToString();
                                        if (currentStockTimes[0].PH_CUR_STOCK > 0 && resultInfo.isVerified == true && currentStockTimes[0].PH_CUR_STOCK >= lstReagent[0].qty1)
                                        {
                                            int CurrentstockMinus = _cashBillRepo.UpdateCurrentStockMinus(CurrentStock, resultInfo.StoreName, Batch, (int)Drugcode, Remarks, Reference);

                                        }
                                        else
                                        {

                                        }
                                    }

                                }
                                if (!string.IsNullOrWhiteSpace(lstReagent[0].ReagentName2))
                                {
                                    long Drugcode = Convert.ToInt64(lstReagent[0].ReagentName2);
                                    string Batch = _workflowRepo.GetSampleCollectionByBatchNo(Drugcode, resultInfo.StoreName, resultValues.LIS_TESTID, ClinicID);
                                    if (!string.IsNullOrWhiteSpace(Batch))
                                    {
                                        currentStockTimes = _cashBillRepo.GetTimeStampByBatch(Batch, (int)Drugcode, resultInfo.StoreName);
                                        byte[] LastTimeStamp = currentStockTimes[0].LastTimeStamp;

                                        currentStockTimes = _cashBillRepo.GetTimeStampByTimeStamp(Batch, (int)Drugcode, resultInfo.StoreName, LastTimeStamp);
                                        if (currentStockTimes.Count > 0)
                                        {
                                        }
                                        else
                                        {
                                            currentStockTimes = _cashBillRepo.GetTimeStampByBatch(Batch, (int)Drugcode, resultInfo.StoreName);
                                        }
                                        int CurrentStock = 0;
                                        if (currentStockTimes[0].PH_CUR_STOCK >= lstReagent[0].qty2)
                                        {
                                            CurrentStock = currentStockTimes[0].PH_CUR_STOCK - (int)lstReagent[0].qty2;
                                        }
                                        else
                                        {

                                        }
                                        string Remarks = "Consumed";
                                        string Reference = resultValues.LIS_ORDERID.ToString();

                                        if (currentStockTimes.Count > 0 && resultInfo.isVerified == true && currentStockTimes[0].PH_CUR_STOCK >= lstReagent[0].qty2)
                                        {
                                            int CurrentstockMinus = _cashBillRepo.UpdateCurrentStockMinus(CurrentStock, resultInfo.StoreName, Batch, (int)Drugcode, Remarks, Reference);

                                        }
                                        else
                                        {

                                        }
                                    }

                                }

                                if (!string.IsNullOrWhiteSpace(lstReagent[0].ReagentName3))
                                {
                                    long Drugcode = Convert.ToInt64(lstReagent[0].ReagentName3);


                                    string Batch = _workflowRepo.GetSampleCollectionByBatchNo(Drugcode, resultInfo.StoreName, resultValues.LIS_TESTID, ClinicID);
                                    if (!string.IsNullOrWhiteSpace(Batch))
                                    {
                                        currentStockTimes = _cashBillRepo.GetTimeStampByBatch(Batch, (int)Drugcode, resultInfo.StoreName);
                                        byte[] LastTimeStamp = currentStockTimes[0].LastTimeStamp;
                                        currentStockTimes = _cashBillRepo.GetTimeStampByTimeStamp(Batch, (int)Drugcode, resultInfo.StoreName, LastTimeStamp);
                                        if (currentStockTimes.Count > 0)
                                        {
                                        }
                                        else
                                        {
                                            currentStockTimes = _cashBillRepo.GetTimeStampByBatch(Batch, (int)Drugcode, resultInfo.StoreName);
                                        }
                                        int CurrentStock = 0;
                                        if (currentStockTimes[0].PH_CUR_STOCK >= lstReagent[0].qty3)
                                        {
                                            CurrentStock = currentStockTimes[0].PH_CUR_STOCK - (int)lstReagent[0].qty3;
                                        }
                                        else
                                        {

                                        }
                                        string Remarks = "Consumed";
                                        string Reference = resultValues.LIS_ORDERID.ToString();
                                        if (currentStockTimes.Count > 0 && resultInfo.isVerified == true && currentStockTimes[0].PH_CUR_STOCK >= lstReagent[0].qty3)
                                        {
                                            int CurrentstockMinus = _cashBillRepo.UpdateCurrentStockMinus(CurrentStock, resultInfo.StoreName, Batch, (int)Drugcode, Remarks, Reference);

                                        }
                                        else
                                        {

                                        }
                                    }


                                }
                            }


                            if (resultInfo.ResultValues[count].ResultType== "Manual")
                                resultValues.IsEdited = true;
                            string PicklistId = resultInfo.ResultValues[count].PicklistId;
                            string ResultParagraph = resultInfo.ResultValues[count].LIS_RESULT_PARAGRAPH;
                            if (!string.IsNullOrWhiteSpace(PicklistId))
                                resultValues.LIS_PicklistID = PicklistId;
                            if (!string.IsNullOrWhiteSpace(ResultParagraph))
                                resultValues.LIS_RESULT_PARAGRAPH = ResultParagraph;
                            if (resultInfo.isVerified)
                            {
                                if(!string.IsNullOrWhiteSpace(resultValues.LIS_RESULT))
                                   resultValues.RESULT_VERIFIED = 0;
                                else
                                    resultValues.RESULT_VERIFIED = 1;

                                resultValues.LIS_VERIFYDTTM = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                                resultValues.LIS_VERIFYBY = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));
                                resultValues.LIS_AUTHBY = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));
                                resultValues.LIS_AUTHDTTM = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                            }
                            else
                            {
                                resultValues.RESULT_VERIFIED = 0;
                                resultValues.RESULTENTERED_DATETIME = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                                resultValues.RESULTENTERED = 1;
                                resultValues.RESULTENTEREDBY = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));
                            }
                            string ResultEnterd = resultInfo.ResultValues[count].LIS_RESULT;
                            if (ResultEnterd == "" || ResultEnterd == "Select")
                                resultValues.LIS_RESULT = "";
                            else
                                resultValues.LIS_RESULT = resultInfo.ResultValues[count].LIS_RESULT;
                            if (!string.IsNullOrWhiteSpace(resultValues.LIS_RESULT) || !string.IsNullOrWhiteSpace(resultValues.LIS_RESULT_PARAGRAPH))
                            {
                                long Value = _workflowRepo.UpdateResultEntry(resultValues);
                                if (Value > 0)
                                {
                                    ResultCount = ResultCount + 1;
                                    Result = "Save Success";
                                }
                            }
                        }
                        if (resultInfo.isVerified)
                        {
                            if (resultInfo.IsUnauthenticate == true)
                            {
                               
                            }
                            else
                            {
                                // long SampleCount = _workflowRepo.GetSampleCollectionCount(resultInfo.ResultValues[0].OrderID);
                                ////ResultCount = 4;
                                ////TotalCount = 4;
                                ////long SampleCount = _workflowRepo.GetSampleOrderCount(resultInfo.ResultValues[0].OrderID);
                                //long PendingTest = TotalCount - SampleCount;
                                //SampleCount = SampleCount - ResultCount;
                                ////if (ResultCount == 0)
                                ////    ResultCount = SampleCount;
                                //long UpdateLanding = _workflowRepo.UpdateLandingScreenByOrderID(ResultCount, PendingTest, resultInfo.ResultValues[0].OrderID, UserID, SampleCount);

                                //PendingTest = _workflowRepo.GetSampleCollectionCount(resultInfo.ResultValues[0].OrderID);
                                ////PendingTest = _workflowRepo.GetLabReportCollectionCount(resultInfo.ResultValues[0].OrderID);
                                //SampleCount = ((int)_workflowRepo.GetSampleOrderCount(resultInfo.ResultValues[0].OrderID)); 
                                //SampleCount = SampleCount - PendingTest; 

                                //ResultCount = ((int)_workflowRepo.GetReportedCount(resultInfo.ResultValues[0].OrderID));
                                //SampleCount = SampleCount - ResultCount;



                                long SampleCount = _workflowRepo.GetLabReportpendingCollectionCount(resultInfo.ResultValues[0].OrderID); 

                                long PendingTest = _workflowRepo.GetLabsamplecollectionCount(resultInfo.ResultValues[0].OrderID);


                                ResultCount = ((int)_workflowRepo.GetLabReportedCountcollection(resultInfo.ResultValues[0].OrderID));


                                long UpdateLanding = _workflowRepo.UpdateLandingScreenByOrderID(ResultCount, PendingTest, resultInfo.ResultValues[0].OrderID, UserID, SampleCount);

                                if (UpdateLanding > 0)
                                    Result = "Save Success";

                                long RoleID = Convert.ToInt64(HttpContext.Session.GetString("Roleid"));
                                lstfeatures = _userRoleRepo.GetAllFeaturesByRoleID(RoleID);
                                for (int i = 0; i < lstfeatures.Count(); i++)
                                {
                                    string FeatureName = lstfeatures[i].FeatureName;
                                    if (FeatureName == "Lab Result SMS")
                                    {
                                        featuresName = "Lab Result SMS";
                                        break;
                                    }
                                }
                                if (featuresName == "Lab Result SMS")
                                {
                                    if (ResultCount == TotalCount)
                                    {
                                        lstPatient = _workflowRepo.GetPatientDetailsByOrderID(OrderId, VisitId);
                                        long PatSeqId = lstPatient[0].PatSeqID;
                                        string PatientName = lstPatient[0].FirstName;
                                        long MobileNumber = lstPatient[0].MobileNumber;
                                        bool IsMessageSent = _workflowRepo.GetMessageSent(PatSeqId, HospitalID);
                                        if (IsMessageSent == false)
                                        {
                                            //MobileNumber = 8508058789;
                                            string PageUrl = $"{this.Request.Scheme}://{this.Request.Host}{this.Request.PathBase}";
                                            string QRcodeUrl = PageUrl + "/api/LabWorkflowApi/LabReport?LR=" + OrderId + "_" + VisitId;
                                            string URL;
                                            URL = "http://tinyurl.com/api-create.php?url=" +
                                               QRcodeUrl.ToLower();

                                            System.Net.HttpWebRequest objWebRequest;
                                            System.Net.HttpWebResponse objWebResponse;

                                            System.IO.StreamReader srReader;

                                            string strHTML;

                                            objWebRequest = (System.Net.HttpWebRequest)System.Net
                                               .WebRequest.Create(URL);
                                            objWebRequest.Method = "GET";

                                            objWebResponse = (System.Net.HttpWebResponse)objWebRequest
                                               .GetResponse();
                                            srReader = new System.IO.StreamReader(objWebResponse
                                               .GetResponseStream());

                                            strHTML = srReader.ReadToEnd();

                                            srReader.Close();
                                            objWebResponse.Close();
                                            objWebRequest.Abort();
                                            string dtnow = DateTime.Now.ToString("MM-dd-yyyy HH:mm:ss tt");
                                            string sms = _workflowRepo.GetSMSContentByIdentifier("Lab Report SMS");
                                            string Tempid = _workflowRepo.GetSMSTempID(1);
                                            string dsms = sms.Replace("<Patient Name>", PatientName).Replace("<link>", strHTML);
                                            //string sms = @"Dear Razik, your report is ready. Please download your report by clicking the below link www.knockdok.com Team Knockdok. Allied Business";
                                            var client = new RestClient("http://www.smsintegra.com/api/smsapi.aspx?uid=ALLIEDBUSINESS&pwd=13515&mobile=" + MobileNumber + "&msg=" + dsms + "&sid=KNOCDK&type=0&dtTimeNow=" + dtnow + "&entityid=1601100000000004312&tempid=" + Tempid + "");
                                            //var client = new RestClient(Api);
                                            var request = new RestRequest(string.Empty, Method.Get);
                                            request.AddHeader("postman-token", "20cd8773-f906-5aad-6fe1-614eba6a5f00");
                                            request.AddHeader("cache-control", "no-cache");
                                            RestResponse response = client.Execute(request);
                                            var getresponse = response.Content;
                                            string[] smsresponse = getresponse.Split("-");
                                            string success = smsresponse[0];
                                            if (success == "100 ")
                                            {
                                                long updateSMS = _workflowRepo.UpdateMsgInPatient(PatSeqId, HospitalID);
                                            }
                                            SMSUsers list = new SMSUsers
                                            {
                                                SMSMobileno = MobileNumber,
                                                SMSCreatedDatetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                                                ResponseMsg = getresponse,
                                                TypeofMsg = "Lab Report",
                                                IsActive = true
                                            };
                                            _workflowRepo.CreateNewSMSUser(list);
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
            }
            else
            {
                Result = "Logical Error";
            }
            return Json(Result);
        }
        [HttpPost("RadiologyResultSave")]
        public JsonResult RadiologyResultSave([FromBody] ResultInfo resultInfo)
        {
            string Result = "";
            long ResultCount = 0;
            string featuresName = "";
            string VerifedReport = "";

            List<Patient> lstPatient = new List<Patient>();
            List<FeaturesInfo> lstfeatures = new List<FeaturesInfo>();
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            int UserID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));
            long OrderId = resultInfo.ResultValues[0].OrderID;
            string VisitId = resultInfo.ResultValues[0].VisitID;
            int TotalCount = resultInfo.ResultValues.Length;
            try
            {
                if (resultInfo.ResultValues.Length > 0)
                {
                    for (int count = 0; count < resultInfo.ResultValues.Length; count++)
                    {
                        string IsReport = null;
                        if (resultInfo.ResultValues[count].IsReported == "true" && resultInfo.isVerified)
                        {
                            IsReport = "1";
                            VerifedReport = "1";
                        }
                        if (resultInfo.ResultValues[count].IsReported == "true" && !resultInfo.isVerified)
                        {
                            IsReport = "0";
                        }
                        ResultValues resultValues = new ResultValues
                        {
                            LIS_TESTID = resultInfo.ResultValues[count].TestId,
                            LIS_ORDERID = resultInfo.ResultValues[count].OrderID,
                            LIS_PROFILEID = resultInfo.ResultValues[count].LIS_ProfileID,
                            LIS_GENDER = resultInfo.ResultValues[count].Gender,
                            HospitalID = HospitalID,
                            Lis_Result_Range = resultInfo.ResultValues[count].ResultValue,
                            LIS_REFRANGE = resultInfo.ResultValues[count].ResultValue,
                            LIS_CREATEBY = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                            CREATEDDTTM = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                            MODIFYDTTM = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                            LIS_MODIFYBY = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                            LIS_UNITS = resultInfo.ResultValues[count].TestUom,
                            MethodName = resultInfo.ResultValues[count].Method,
                            MachineName = resultInfo.ResultValues[count].MachineName,
                            IsReported = IsReport,
                        };
                        string PicklistId = resultInfo.ResultValues[count].PicklistId;
                        string ResultParagraph = resultInfo.ResultValues[count].LIS_RESULT_PARAGRAPH;
                        long TestId = resultInfo.ResultValues[count].TestId;
                        if (!string.IsNullOrWhiteSpace(PicklistId))
                            resultValues.LIS_PicklistID = PicklistId;
                        if (!string.IsNullOrWhiteSpace(ResultParagraph))
                            resultValues.LIS_RESULT_PARAGRAPH = ResultParagraph;
                        if (resultInfo.isVerified)
                        {
                            resultValues.RESULT_VERIFIED = 1;
                            resultValues.LIS_VERIFYDTTM = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                            resultValues.LIS_VERIFYBY = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));
                            resultValues.LIS_AUTHBY = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));
                            resultValues.LIS_AUTHDTTM = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        }
                        else
                        {
                            resultValues.RESULT_VERIFIED = 0;
                            resultValues.RESULTENTERED_DATETIME = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                            resultValues.RESULTENTERED = 1;
                            resultValues.RESULTENTEREDBY = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));
                        }
                        string ResultEnterd = resultInfo.ResultValues[count].LIS_RESULT;
                        if (ResultEnterd == "" || ResultEnterd == "Select")
                            resultValues.LIS_RESULT = "";
                        else
                            resultValues.LIS_RESULT = resultInfo.ResultValues[count].LIS_RESULT;
                        if (!string.IsNullOrWhiteSpace(resultValues.LIS_RESULT) || !string.IsNullOrWhiteSpace(resultValues.LIS_RESULT_PARAGRAPH) || resultInfo.ResultValues[count].Document == true)
                        {
                            List<ResultEntryInfo> lstResultInfo = new List<ResultEntryInfo>();
                            long Value = 0;
                            if (IsReport == null)
                            {

                                lstResultInfo = _workflowRepo.GetRadiologyTestReults(TestId, OrderId);
                                resultValues.IsReported = lstResultInfo[0].IsReported;
                            }
                            Value = _workflowRepo.UpdateRadiologyResultEntry(resultValues);
                            lstResultInfo = _workflowRepo.GetRadiologyTestReults(TestId, OrderId);
                            string IsReports = lstResultInfo[0].IsReported;



                            if (Value > 0 && (resultValues.IsReported == "1" || IsReports == "1"))
                            {
                                ResultCount = ResultCount + 1;
                                Result = "Save Success";
                            }
                        }

                    }
                    if (resultInfo.isVerified && VerifedReport == "1")
                    {
                        if (resultInfo.IsUnauthenticate == true)
                        {

                        }
                        else
                        {
                            long SampleCount = _workflowRepo.GetRadiologySampleCollectionCount(resultInfo.ResultValues[0].OrderID);
                            long PendingTest = SampleCount - TotalCount;
                            SampleCount = TotalCount - ResultCount;
                            //if (ResultCount == 0)
                            //    ResultCount = SampleCount;
                            //SampleCount =  ResultCount - SampleCount;
                            long UpdateLanding = _workflowRepo.UpdateRadiologyLandingScreenByOrderID(ResultCount, PendingTest, resultInfo.ResultValues[0].OrderID, UserID, SampleCount);
                            if (UpdateLanding > 0)
                                Result = "Save Success";

                            long RoleID = Convert.ToInt64(HttpContext.Session.GetString("Roleid"));
                            lstfeatures = _userRoleRepo.GetAllFeaturesByRoleID(RoleID);
                            //for (int i = 0; i < lstfeatures.Count(); i++)
                            //{
                            //    string FeatureName = lstfeatures[i].FeatureName;
                            //    if (FeatureName == "Lab Result SMS")
                            //    {
                            //        featuresName = "Lab Result SMS";
                            //        break;
                            //    }
                            //}
                            //if (featuresName == "Lab Result SMS")
                            //{
                            //    if (ResultCount == TotalCount)
                            //    {
                            //        lstPatient = _workflowRepo.GetPatientDetailsByOrderID(OrderId, VisitId);
                            //        long PatSeqId = lstPatient[0].PatSeqID;
                            //        string PatientName = lstPatient[0].FirstName;
                            //        long MobileNumber = lstPatient[0].MobileNumber;
                            //        bool IsMessageSent = _workflowRepo.GetMessageSent(PatSeqId, HospitalID);
                            //        if (IsMessageSent == false)
                            //        {
                            //            //MobileNumber = 8508058789;
                            //            string PageUrl = $"{this.Request.Scheme}://{this.Request.Host}{this.Request.PathBase}";
                            //            string QRcodeUrl = PageUrl + "/api/LabWorkflowApi/LabReport?LR=" + OrderId + "_" + VisitId;
                            //            string URL;
                            //            URL = "http://tinyurl.com/api-create.php?url=" +
                            //               QRcodeUrl.ToLower();

                            //            System.Net.HttpWebRequest objWebRequest;
                            //            System.Net.HttpWebResponse objWebResponse;

                            //            System.IO.StreamReader srReader;

                            //            string strHTML;

                            //            objWebRequest = (System.Net.HttpWebRequest)System.Net
                            //               .WebRequest.Create(URL);
                            //            objWebRequest.Method = "GET";

                            //            objWebResponse = (System.Net.HttpWebResponse)objWebRequest
                            //               .GetResponse();
                            //            srReader = new System.IO.StreamReader(objWebResponse
                            //               .GetResponseStream());

                            //            strHTML = srReader.ReadToEnd();

                            //            srReader.Close();
                            //            objWebResponse.Close();
                            //            objWebRequest.Abort();
                            //            string dtnow = DateTime.Now.ToString("MM-dd-yyyy HH:mm:ss tt");
                            //            string sms = _workflowRepo.GetSMSContentByIdentifier("Lab Report SMS");
                            //            string Tempid = _workflowRepo.GetSMSTempID(1);
                            //            string dsms = sms.Replace("<Patient Name>", PatientName).Replace("<link>", strHTML);
                            //            //string sms = @"Dear Razik, your report is ready. Please download your report by clicking the below link www.knockdok.com Team Knockdok. Allied Business";
                            //            var client = new RestClient("http://www.smsintegra.com/api/smsapi.aspx?uid=ALLIEDBUSINESS&pwd=13515&mobile=" + MobileNumber + "&msg=" + dsms + "&sid=KNOCDK&type=0&dtTimeNow=" + dtnow + "&entityid=1601100000000004312&tempid=" + Tempid + "");
                            //            //var client = new RestClient(Api);
                            //            var request = new RestRequest(Method.GET);
                            //            request.AddHeader("postman-token", "20cd8773-f906-5aad-6fe1-614eba6a5f00");
                            //            request.AddHeader("cache-control", "no-cache");
                            //            IRestResponse response = client.Execute(request);
                            //            var getresponse = response.Content;
                            //            string[] smsresponse = getresponse.Split("-");
                            //            string success = smsresponse[0];
                            //            if (success == "100 ")
                            //            {
                            //                long updateSMS = _workflowRepo.UpdateMsgInPatient(PatSeqId, HospitalID);
                            //            }
                            //            SMSUsers list = new SMSUsers
                            //            {
                            //                SMSMobileno = MobileNumber,
                            //                SMSCreatedDatetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                            //                ResponseMsg = getresponse,
                            //                TypeofMsg = "Lab Report",
                            //                IsActive = true
                            //            };
                            //            _workflowRepo.CreateNewSMSUser(list);
                            //        }
                            //    }
                            //}
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(Result);
        }
        [HttpPost("GetCalculatedFormaulaByTestAndProfile")]
        public JsonResult GetCalculatedFormaulaByTestAndProfile([FromBody] CalFormulaInfo calFormulaInfo)
        {
            List<FormulaInfo> CalResult = CalculationApply(calFormulaInfo);
            CalResult = CalculationApply(calFormulaInfo);
            return Json(CalResult);
        }
        private List<FormulaInfo> CalculationApply(CalFormulaInfo calFormulaInfo)
        {
            List<FormulaInfo> lstFormulaInfos = new List<FormulaInfo>();
            List<FormulaInfo> lstResult = new List<FormulaInfo>();
            List<FormulaInfo> CalResult = new List<FormulaInfo>();
            decimal CalCulatedResult = 0;
            try
            {
                if (calFormulaInfo.formulaInfos.Length > 0)
                {
                    lstResult = calFormulaInfo.formulaInfos.ToList();
                    for (int count = 0; count < lstResult.Count; count++)
                    {
                        long Testid = lstResult[count].Test_id;
                        decimal Result = lstResult[count].Result;
                        int ProfileID = lstResult[count].ProfileID;
                        lstFormulaInfos = _workflowRepo.GetCalculatedFormaulaByTestAndProfile(Testid, ProfileID);
                        if (lstFormulaInfos.Count > 0)
                        {
                            for (int i = 0; i < lstFormulaInfos.Count; i++)
                            {
                                string Fromula = lstFormulaInfos[i].Formula;
                                if (IsNumeric(Fromula))
                                {
                                    long FTestid = Convert.ToInt64(Fromula);
                                    bool IsExits = lstResult.Exists(c => c.Test_id == FTestid);
                                    if (IsExits)
                                    {
                                        decimal Fresult = lstResult.Single(x => x.Test_id == FTestid).Result;
                                        lstFormulaInfos.Single(x => x.Formula == FTestid.ToString()).Result = Fresult;
                                    }
                                }
                            }
                            string ApplyFromula = "";
                            for (int j = 0; j < lstFormulaInfos.Count; j++)
                            {
                                string Fromula = lstFormulaInfos[j].Formula;
                                if (IsNumeric(Fromula))
                                {
                                    ApplyFromula += Convert.ToDecimal(lstFormulaInfos[j].Result);
                                }
                                else
                                {
                                    if (Fromula.Contains(",VAL"))
                                    {
                                        string[] arr = Fromula.Split(',');
                                        ApplyFromula += Convert.ToDecimal(arr[0]);
                                    }
                                    else
                                    {
                                        ApplyFromula += Fromula;
                                    }
                                }
                            }
                            if (!string.IsNullOrWhiteSpace(ApplyFromula))
                            {
                                DataTable dt = new DataTable();
                                //CalCulatedResult = (int)dt.Compute(ApplyFromula, "");
                                try
                                {
                                    CalCulatedResult = Convert.ToDecimal(dt.Compute(ApplyFromula, string.Empty));
                                }
                                catch (Exception ex)
                                {
                                    CalCulatedResult = 0;
                                }
                                if (CalCulatedResult > 0)
                                {
                                    bool IsExits = lstResult.Exists(c => c.Test_id == Testid);
                                    if (IsExits)
                                    {
                                        lstResult.Where(w => w.Test_id == Testid).ToList().ForEach(w => w.Result = CalCulatedResult);
                                    }
                                    FormulaInfo formula = new FormulaInfo();
                                    formula.Result = CalCulatedResult;
                                    formula.Test_id = Testid;
                                    CalResult.Add(formula);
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
            return CalResult;
        }
        public static bool IsNumeric(string input)
        {
            int test;
            return int.TryParse(input, out test);
        }
        [HttpGet("GetTestSampleTestDeatils")]
        public JsonResult GetTestSampleTestDeatils(long OrderID, string VisitID, long ClinicId)
        {
            List<TestView> lstResult = new List<TestView>();
            List<ResultEntryInfo> lstTestInfo = new List<ResultEntryInfo>();
            List<ResultEntryInfo> lstPackageTestInfo = new List<ResultEntryInfo>();
            List<ResultEntryInfo> lstMaster = new List<ResultEntryInfo>();
            List<Patient> lstPatient = new List<Patient>();
            List<NumericResult> lstnumericResults = new List<NumericResult>();
            List<LabReagentMapping> lstResults = new List<LabReagentMapping>();//ticket no 425

            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            ClinicId = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
            string StoreName = "";
            try
            {

                lstResult = _workflowRepo.GetTestDeatailsByOrderID(OrderID);
                lstPatient = _workflowRepo.GetPatientDetailsByOrderID(OrderID, VisitID);
                StoreName = _workflowRepo.GetSampleCollectionByStorename(ClinicId);//Ticket no 425

                string Gender = lstPatient[0].Gender;
                int AgeYear = Convert.ToInt32(lstPatient[0].AgeYear);
                int AgeMonth = Convert.ToInt32(lstPatient[0].AgeMonth);
                int AgeDays = Convert.ToInt32(lstPatient[0].AgeDay);
                for (int count = 0; count < lstResult.Count; count++)
                {

                    bool IsProfile = lstResult[count].IsProfile;
                    bool IsPackage = lstResult[count].IsPackage;
                    long TestId = lstResult[count].TestId;
                    string TestName = lstResult[count].TestName;
                    string DepartmentName = lstResult[count].DepartmentName;
                    string TestProperty = lstResult[count].TestProperty;
                    string TestUom = lstResult[count].TestUom;
                    int Profileid = lstResult[count].ProfileID;
                    int Packageid = lstResult[count].PackageID;
                    int TestOrderID = lstResult[count].TestOrderId;
                    ResultEntryInfo resultEntryInfo = new ResultEntryInfo();
                    resultEntryInfo.LIS_ProfileID = Profileid;
                    resultEntryInfo.TestId = TestId;
                    resultEntryInfo.TestName = TestName;
                    resultEntryInfo.TestProperty = TestProperty;
                    resultEntryInfo.DepartmentName = DepartmentName;
                    resultEntryInfo.IsProfile = IsProfile;
                    resultEntryInfo.LIS_ProfileID = Profileid;
                    resultEntryInfo.IsPackage = IsPackage;
                    resultEntryInfo.LIS_PackageID = Packageid;
                    resultEntryInfo.TestUom = TestUom;
                    resultEntryInfo.TestOrderId = TestOrderID;
                    resultEntryInfo.IsCalculated = lstResult[count].IsCalculated;
                    resultEntryInfo.Lis_Samplename = lstResult[count].Lis_Samplename;
                    resultEntryInfo.Lis_Tubename = lstResult[count].Lis_Tubename;
                    lstMaster.Add(resultEntryInfo);
                    if (IsProfile)
                    {
                        List<ResultEntryInfo> entryInfos = new List<ResultEntryInfo>();
                        entryInfos = _workflowRepo.GetTestByProfileID(Profileid, HospitalID);
                        if (entryInfos.Count > 0)
                        {
                            lstTestInfo.AddRange(entryInfos);
                        }
                    }
                    else if (IsPackage)
                    {
                        List<ResultEntryInfo> entryInfos = new List<ResultEntryInfo>();
                        entryInfos = _workflowRepo.GetTestByPackageID(Packageid, HospitalID);
                        if (entryInfos.Count > 0)
                        {
                            lstPackageTestInfo.AddRange(entryInfos);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            lstnumericResults = _workflowRepo.GetNumericResultBySampleCollection(OrderID, HospitalID);
            // 432 // lstMaster = lstMaster.OrderBy(c => c.DepartmentName).ThenBy(n => n.TestOrderId).ToList();
            return Json
            (new
            { Header = lstMaster, ProfileTest = lstTestInfo, Patient = lstPatient, Result = lstnumericResults, PackageTest = lstPackageTestInfo, WareHouse = StoreName }
            );
        }

        [HttpGet("GetRadiologyQueueTestDeatailsByOrderID")]
        public JsonResult GetRadiologyQueueTestDeatailsByOrderID(long OrderID, string VisitID)
        {
            List<TestView> lstResult = new List<TestView>();
            List<ResultEntryInfo> lstTestInfo = new List<ResultEntryInfo>();
            List<ResultEntryInfo> lstPackageTestInfo = new List<ResultEntryInfo>();
            List<ResultEntryInfo> lstMaster = new List<ResultEntryInfo>();
            List<Patient> lstPatient = new List<Patient>();
            List<NumericResult> lstnumericResults = new List<NumericResult>();
            List<MachineMaster> lstMachine = new List<MachineMaster>();
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            try
            {

                lstResult = _workflowRepo.GetRadiologyQueueTestDeatailsByOrderID(OrderID);
                lstPatient = _workflowRepo.GetPatientDetailsByOrderID(OrderID, VisitID);
                string Gender = lstPatient[0].Gender;
                int AgeYear = Convert.ToInt32(lstPatient[0].AgeYear);
                int AgeMonth = Convert.ToInt32(lstPatient[0].AgeMonth);
                int AgeDays = Convert.ToInt32(lstPatient[0].AgeDay);
                for (int count = 0; count < lstResult.Count; count++)
                {

                    bool IsProfile = lstResult[count].IsProfile;
                    bool IsPackage = lstResult[count].IsPackage;
                    long TestId = lstResult[count].TestId;
                    string TestName = lstResult[count].TestName;
                    string DepartmentName = lstResult[count].DepartmentName;
                    string TestProperty = lstResult[count].TestProperty;
                    string TestUom = lstResult[count].TestUom;
                    int Profileid = lstResult[count].ProfileID;
                    int Packageid = lstResult[count].PackageID;
                    int TestOrderID = lstResult[count].TestOrderId;
                    ResultEntryInfo resultEntryInfo = new ResultEntryInfo();
                    resultEntryInfo.LIS_ProfileID = Profileid;
                    resultEntryInfo.TestId = TestId;
                    resultEntryInfo.TestName = TestName;
                    resultEntryInfo.TestProperty = TestProperty;
                    resultEntryInfo.DepartmentName = DepartmentName;
                    resultEntryInfo.IsProfile = IsProfile;
                    resultEntryInfo.LIS_ProfileID = Profileid;
                    resultEntryInfo.IsPackage = IsPackage;
                    resultEntryInfo.LIS_PackageID = Packageid;
                    resultEntryInfo.TestUom = TestUom;
                    resultEntryInfo.TestOrderId = TestOrderID;
                    resultEntryInfo.IsCalculated = lstResult[count].IsCalculated;
                    resultEntryInfo.Lis_Samplename = lstResult[count].Lis_Samplename;
                    resultEntryInfo.Lis_Tubename = lstResult[count].Lis_Tubename;
                    resultEntryInfo.IsReported = lstResult[count].IsReported;
                    resultEntryInfo.RESULT_VERIFIED = lstResult[count].RESULT_VERIFIED;
                    lstMaster.Add(resultEntryInfo);
                    if (IsPackage)
                    {
                        List<ResultEntryInfo> entryInfos = new List<ResultEntryInfo>();
                        entryInfos = _workflowRepo.GetRadiologyTestByPackageID(Packageid, HospitalID);
                        if (entryInfos.Count > 0)
                        {
                            lstPackageTestInfo.AddRange(entryInfos);
                        }
                    }

                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            lstnumericResults = _workflowRepo.GetRadiologyNumericResultBySampleCollection(OrderID, HospitalID);
            // 432 // lstMaster = lstMaster.OrderBy(c => c.DepartmentName).ThenBy(n => n.TestOrderId).ToList();
            lstMachine = _labsetupRepo.GetAllMachine(HospitalID);
            return Json
            (new
            { Header = lstMaster, ProfileTest = lstTestInfo, Patient = lstPatient, Result = lstnumericResults, PackageTest = lstPackageTestInfo, Machine = lstMachine }
            );
        }
        [HttpGet("GetRadiologyTestDeatailsByOrderID")]
        public JsonResult GetRadiologyTestDeatailsByOrderID(long OrderID, string VisitID)
        {
            List<TestView> lstResult = new List<TestView>();
            List<ResultEntryInfo> lstTestInfo = new List<ResultEntryInfo>();
            List<ResultEntryInfo> lstPackageTestInfo = new List<ResultEntryInfo>();
            List<ResultEntryInfo> lstMaster = new List<ResultEntryInfo>();
            List<Patient> lstPatient = new List<Patient>();
            List<NumericResult> lstnumericResults = new List<NumericResult>();
            List<MachineMaster> lstMachine = new List<MachineMaster>();
            List<PatientDocments> lstDocuments = new List<PatientDocments>();
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            try
            {

                lstResult = _workflowRepo.GetRadiologyTestDeatailsByOrderID(OrderID);
                lstPatient = _workflowRepo.GetPatientDetailsByOrderID(OrderID, VisitID);
                string Gender = lstPatient[0].Gender;
                int AgeYear = Convert.ToInt32(lstPatient[0].AgeYear);
                int AgeMonth = Convert.ToInt32(lstPatient[0].AgeMonth);
                int AgeDays = Convert.ToInt32(lstPatient[0].AgeDay);
                for (int count = 0; count < lstResult.Count; count++)
                {

                    bool IsProfile = lstResult[count].IsProfile;
                    bool IsPackage = lstResult[count].IsPackage;
                    long TestId = lstResult[count].TestId;
                    string TestName = lstResult[count].TestName;
                    string DepartmentName = lstResult[count].DepartmentName;
                    string TestProperty = lstResult[count].TestProperty;
                    string TestUom = lstResult[count].TestUom;
                    int Profileid = lstResult[count].ProfileID;
                    int Packageid = lstResult[count].PackageID;
                    int TestOrderID = lstResult[count].TestOrderId;
                    ResultEntryInfo resultEntryInfo = new ResultEntryInfo();
                    resultEntryInfo.LIS_ProfileID = Profileid;
                    resultEntryInfo.TestId = TestId;
                    resultEntryInfo.TestName = TestName;
                    resultEntryInfo.TestProperty = TestProperty;
                    resultEntryInfo.DepartmentName = DepartmentName;
                    resultEntryInfo.IsProfile = IsProfile;
                    resultEntryInfo.LIS_ProfileID = Profileid;
                    resultEntryInfo.IsPackage = IsPackage;
                    resultEntryInfo.LIS_PackageID = Packageid;
                    resultEntryInfo.TestUom = TestUom;
                    resultEntryInfo.TestOrderId = TestOrderID;
                    resultEntryInfo.IsCalculated = lstResult[count].IsCalculated;
                    resultEntryInfo.Lis_Samplename = lstResult[count].Lis_Samplename;
                    resultEntryInfo.Lis_Tubename = lstResult[count].Lis_Tubename;
                    resultEntryInfo.IsReported = lstResult[count].IsReported;
                    resultEntryInfo.RESULT_VERIFIED = lstResult[count].RESULT_VERIFIED;
                    lstMaster.Add(resultEntryInfo);
                    if (IsPackage)
                    {
                        List<ResultEntryInfo> entryInfos = new List<ResultEntryInfo>();
                        entryInfos = _workflowRepo.GetRadiologyTestDeatilsByPackageID(Packageid, HospitalID, OrderID);
                        if (entryInfos.Count > 0)
                        {
                            lstPackageTestInfo.AddRange(entryInfos);
                        }
                    }

                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            lstnumericResults = _workflowRepo.GetRadiologyNumericResultBySampleCollection(OrderID, HospitalID);
            // 432 // lstMaster = lstMaster.OrderBy(c => c.DepartmentName).ThenBy(n => n.TestOrderId).ToList();
            lstMachine = _labsetupRepo.GetAllMachine(HospitalID);
            lstDocuments = _patientDocmentsRepo.GetLabPatientDocumentsByOrderID(lstPatient[0].PatientID, Convert.ToInt32(OrderID));
            return Json
            (new
            { Header = lstMaster, ProfileTest = lstTestInfo, Patient = lstPatient, Result = lstnumericResults, PackageTest = lstPackageTestInfo, Machine = lstMachine, Documents = lstDocuments }
            );
        }
        [HttpGet("GetProfileTestDetails")]
        public JsonResult GetProfileTestDetails(int ProfileID)
        {
            List<ResultEntryInfo> lstTestInfo = new List<ResultEntryInfo>();
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                List<ResultEntryInfo> entryInfos = new List<ResultEntryInfo>();
                entryInfos = _workflowRepo.GetTestByProfileID(ProfileID, HospitalID);
                if (entryInfos.Count > 0)
                {
                    lstTestInfo.AddRange(entryInfos);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstTestInfo);
        }

        #region Raffi
        [HttpGet("GetAllPatientLists")]
        public JsonResult GetAllPatientLists()
        {
            List<Patient> lstPatient = new List<Patient>();
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstPatient = _workflowRepo.GetAllPatientListsByHospital(HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstPatient);
        }
        [HttpPost("GetLabPatientDetails")]
        public JsonResult GetLabPatientDetails([FromBody] WorkflowSearch workflowSearch)
        {
            List<WorkFlowInfo> lstPatient = new List<WorkFlowInfo>();
            List<FeaturesInfo> lstfeatures = new List<FeaturesInfo>();
            bool isLabIntegrationFeaturesExists = false;
            List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
            long ClinicId = logins[0].ClinicID;
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                long RoleID = Convert.ToInt64(HttpContext.Session.GetString("Roleid"));

                lstfeatures = _userRoleRepo.GetAllFeaturesByRoleID(RoleID);
                isLabIntegrationFeaturesExists = lstfeatures.Any(f => f.FeatureName == "Lab Workflow Integration");
                lstPatient = _workflowRepo.GetLabPatientDetails(HospitalID, workflowSearch, ClinicId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new
            {
                lstPatient = lstPatient,
                isLabIntegrationFeaturesExists = isLabIntegrationFeaturesExists
            });

        }
        [HttpPost("GetRadiologyLabPatientDetails")]
        public JsonResult GetRadiologyLabPatientDetails([FromBody] WorkflowSearch workflowSearch, long ClinicID)
        {
            List<WorkFlowInfo> lstPatient = new List<WorkFlowInfo>();
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));


                int UserID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));// add userseqid ticket no 225
                List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");// add userseqid ticket no 225
                ClinicID = logins[0].ClinicID;// add userseqid ticket no 225

                lstPatient = _workflowRepo.GetRadiologyLabPatientDetails(HospitalID, workflowSearch, ClinicID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstPatient);
        }

        [HttpGet("GetAllOrderByOrderID")]
        public JsonResult GetAllOrderByOrderID(string OrderID)
        {
            List<TestView> lstPatient = new List<TestView>();
            List<NumericResult> lstNumeric = new List<NumericResult>();
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstPatient = _workflowRepo.GetAllOrderByOrderID(HospitalID, OrderID);
                if (lstPatient.Count > 0)
                {
                    for (int i = 0; i < lstPatient.Count; i++)
                    {
                        long TestID = lstPatient[i].TestId;
                        lstNumeric = _workflowRepo.GetTestStatusByTestID(TestID, OrderID);
                        if (lstNumeric.Count > 0)
                        {
                            if (lstNumeric[0].LIS_VERIFYDTTM != null)
                            {
                                lstPatient[i].Status = "Reported";
                            }
                            else if (lstNumeric[0].RESULTENTERED_DATETIME != null)
                            {
                                lstPatient[i].Status = "Saved";
                            }
                            else if (lstNumeric[0].RESULTENTERED_DATETIME == null)
                            {
                                lstPatient[i].Status = "Pending";
                            }
                        }
                        else
                            lstPatient[i].Status = "";
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstPatient);
        }

        [HttpGet("GetAllRadiologyOrderByOrderID")]
        public JsonResult GetAllRadiologyOrderByOrderID(string OrderID)
        {
            List<TestView> lstPatient = new List<TestView>();
            List<NumericResult> lstNumeric = new List<NumericResult>();
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstPatient = _workflowRepo.GetAllRadiologyOrderByOrderID(HospitalID, OrderID);
                if (lstPatient.Count > 0)
                {
                    for (int i = 0; i < lstPatient.Count; i++)
                    {
                        long TestID = lstPatient[i].TestId;
                        lstNumeric = _workflowRepo.GetRadiologyTestStatusByTestID(TestID, OrderID);
                        if (lstNumeric.Count > 0)
                        {
                            if (lstNumeric[0].LIS_VERIFYDTTM != null)
                            {
                                lstPatient[i].Status = "Reported";
                            }
                            else if (lstNumeric[0].RESULTENTERED_DATETIME != null)
                            {
                                lstPatient[i].Status = "Saved";
                            }
                            else if (lstNumeric[0].RESULTENTERED_DATETIME == null)
                            {
                                lstPatient[i].Status = "Pending";
                            }
                        }
                        else
                            lstPatient[i].Status = "";
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstPatient);
        }
        [HttpGet("GetProfileTestDetailsByProfileID")]
        public JsonResult GetProfileTestDetailsByProfileID(long ProfileID, string OrderId)
        {
            List<TestView> lstPatient = new List<TestView>();
            List<NumericResult> lstNumeric = new List<NumericResult>();
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstPatient = _workflowRepo.GetProfileTestDetailsByProfileID(HospitalID, ProfileID, OrderId);
                if (lstPatient.Count > 0)
                {
                    for (int i = 0; i < lstPatient.Count; i++)
                    {
                        long TestID = lstPatient[i].TestId;
                        lstNumeric = _workflowRepo.GetTestStatusByTestID(TestID, OrderId);
                        if (lstNumeric.Count > 0)
                        {
                            if (lstNumeric[0].LIS_VERIFYDTTM != null)
                            {
                                lstPatient[i].Status = "Reported";
                            }
                            else if (lstNumeric[0].RESULTENTERED_DATETIME != null)
                            {
                                lstPatient[i].Status = "Saved";
                            }
                            else if (lstNumeric[0].RESULTENTERED_DATETIME == null)
                            {
                                lstPatient[i].Status = "Pending";
                            }
                        }
                        else
                            lstPatient[i].Status = "";
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstPatient);
        }
        [HttpGet("GetPackageTestDetailsByPackageID")]
        public JsonResult GetPackageTestDetailsByPackageID(long PackageID, string OrderId)
        {
            List<TestView> lstPatient = new List<TestView>();
            List<NumericResult> lstNumeric = new List<NumericResult>();
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstPatient = _workflowRepo.GetPackageTestDetailsByProfileID(HospitalID, PackageID, OrderId);
                if (lstPatient.Count > 0)
                {
                    for (int i = 0; i < lstPatient.Count; i++)
                    {
                        long TestID = lstPatient[i].TestId;
                        lstNumeric = _workflowRepo.GetTestStatusByTestID(TestID, OrderId);
                        if (lstNumeric.Count > 0)
                        {
                            if (lstNumeric[0].LIS_VERIFYDTTM != null)
                            {
                                lstPatient[i].Status = "Reported";
                            }
                            else if (lstNumeric[0].RESULTENTERED_DATETIME != null)
                            {
                                lstPatient[i].Status = "Saved";
                            }
                            else if (lstNumeric[0].RESULTENTERED_DATETIME == null)
                            {
                                lstPatient[i].Status = "Pending";
                            }
                        }
                        else
                            lstPatient[i].Status = "";
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstPatient);
        }
        [HttpGet("GetRadiologyPackageTestDetailsByPackageID")]
        public JsonResult GetRadiologyPackageTestDetailsByPackageID(long PackageID, string OrderId)
        {
            List<TestView> lstPatient = new List<TestView>();
            List<NumericResult> lstNumeric = new List<NumericResult>();
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstPatient = _workflowRepo.GetRadiologyPackageTestDetailsByProfileID(HospitalID, PackageID, OrderId);
                if (lstPatient.Count > 0)
                {
                    for (int i = 0; i < lstPatient.Count; i++)
                    {
                        long TestID = lstPatient[i].TestId;
                        lstNumeric = _workflowRepo.GetRadiologyTestStatusByTestID(TestID, OrderId);
                        if (lstNumeric.Count > 0)
                        {
                            if (lstNumeric[0].LIS_VERIFYDTTM != null)
                            {
                                lstPatient[i].Status = "Reported";
                            }
                            else if (lstNumeric[0].RESULTENTERED_DATETIME != null)
                            {
                                lstPatient[i].Status = "Saved";
                            }
                            else if (lstNumeric[0].RESULTENTERED_DATETIME == null)
                            {
                                lstPatient[i].Status = "Pending";
                            }
                        }
                        else
                            lstPatient[i].Status = "";
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstPatient);
        }
        [HttpGet("GetPrintTestDeatailsByOrderID")]
        public JsonResult GetPrintTestDeatailsByOrderID(long OrderID, string VisitID, string Department)
        {
            List<TestView> lstResult = new List<TestView>();
            List<ResultEntryInfo> lstTestInfo = new List<ResultEntryInfo>();
            List<ResultEntryInfo> lstPackageTestInfo = new List<ResultEntryInfo>();
            List<ResultEntryInfo> lstMaster = new List<ResultEntryInfo>();
            List<ComboInfo> lstCombo = new List<ComboInfo>();
            List<HospitalMaster> lstHospital = new List<HospitalMaster>();
            List<Patient> lstPatient = new List<Patient>();
            List<ResultEntryInfo> lstResultInfo = new List<ResultEntryInfo>();
            List<NumericResult> lstnumericResults = new List<NumericResult>();
            List<MachineMaster> lstMachine = new List<MachineMaster>();
            List<Login> lstLogin = new List<Login>();
            string qrcodeimg = "";
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
            string DoctorSign = "";
            var imageString = "";
            var OtherimageString = "";
            string Signature = "";
            string CollectedDatetime = "";
            string ReportedDatetime = "";
            string BillingDatetime = "";
            string VerifiedBySign = "";
            string AdmitDoctor = "";
            try
            {
                TimezoneUtility timezoneUtility = new TimezoneUtility();
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                string CurrentDatetime = timezoneUtility.Gettimezone(Timezoneid);


                //lstHospital = _hospitalRepo.GetHospitalDetails(HospitalID);
                lstHospital = _hospitalRepo.GetClinicByClinicID(ClinicID);
                if (lstHospital.Count > 0)
                {
                    //if (lstHospital[0].HospitalLogo != null)
                    if (lstHospital[0].CliniclLogo != null)
                    {
                        imageString = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(lstHospital[0].CliniclLogo));
                    }
                    if (lstHospital[0].ClinicOtherLogo != null)
                    {
                        OtherimageString = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(lstHospital[0].ClinicOtherLogo));
                    }
                    if (lstHospital[0].HospitalSeal != null)
                    {
                        lstHospital[0].HospitalSealUrl = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(lstHospital[0].HospitalSeal));
                    }
                    lstHospital[0].ClinicLogoUrl = imageString;
                    lstHospital[0].ClinicOtherLogoUrl = OtherimageString;
                    //lstHospital[0].HospitalLogoUrl = imageString;
                    //lstHospital[0].OtherLogoUrl = OtherimageString;
                }
                string PageUrl = $"{this.Request.Scheme}://{this.Request.Host}{this.Request.PathBase}";
                string QRcodeUrl = PageUrl + "/api/LabWorkflowApi/LabReport?LR=" + OrderID + "_" + VisitID;
                #region Shorten URL
                string URL;
                URL = "http://tinyurl.com/api-create.php?url=" + QRcodeUrl.ToLower();

                System.Net.HttpWebRequest objWebRequest;
                System.Net.HttpWebResponse objWebResponse;

                System.IO.StreamReader srReader;

                string strHTML;

                objWebRequest = (System.Net.HttpWebRequest)System.Net
                   .WebRequest.Create(URL);
                objWebRequest.Method = "GET";

                objWebResponse = (System.Net.HttpWebResponse)objWebRequest
                   .GetResponse();
                srReader = new System.IO.StreamReader(objWebResponse
                   .GetResponseStream());

                strHTML = srReader.ReadToEnd();

                srReader.Close();
                objWebResponse.Close();
                objWebRequest.Abort();

                #endregion
                using (MemoryStream ms = new MemoryStream())
                {
                    QRCodeGenerator qrGenerator = new QRCodeGenerator();
                    QRCodeData qrCodeData = qrGenerator.CreateQrCode(strHTML, QRCodeGenerator.ECCLevel.Q);
                    QRCode qrCode = new QRCode(qrCodeData);
                    using (Bitmap bitMap = qrCode.GetGraphic(20))
                    {
                        bitMap.Save(ms, ImageFormat.Png);
                        qrcodeimg = "data:image/png;base64," + Convert.ToBase64String(ms.ToArray());
                    }
                }

                lstResult = _workflowRepo.GetPrintTestDeatailsByOrderID(OrderID);
                lstPatient = _workflowRepo.GetPatientDetailsByOrderID(OrderID, VisitID);

                if (!string.IsNullOrWhiteSpace(AdmitDoctor))
                    lstPatient[0].PrintDoctorName = AdmitDoctor;
                else
                    lstPatient[0].PrintDoctorName = _workflowRepo.GetDoctorNameByVisitID(VisitID);


                if (lstPatient.Count > 0)
                {
                    if (lstPatient[0].DoctorSignature != null)
                    {
                        DoctorSign = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(lstPatient[0].DoctorSignature));
                    }
                    lstPatient[0].DoctorSignatureUrl = DoctorSign;
                }
                //if (lstPatient[0].PatientID != null)
                //{
                //    lstHospital = _hospitalRepo.GetHospitalDetails(HospitalID, lstPatient[0].PatientID);
                //}
                //else
                //{
                //    lstHospital = _hospitalRepo.GetHospitalDetails(HospitalID);
                //}
                string Genders = lstPatient[0].Gender;
                int AgeYear = Convert.ToInt32(lstPatient[0].AgeYear);
                int AgeMonth = Convert.ToInt32(lstPatient[0].AgeMonth);
                int AgeDays = Convert.ToInt32(lstPatient[0].AgeDay);
                for (int count = 0; count < lstResult.Count; count++)
                {
                    bool IsProfile = lstResult[count].IsProfile;
                    bool IsPackage = lstResult[count].IsPackage;
                    long TestId = lstResult[count].TestId;
                    lstResultInfo = new List<ResultEntryInfo>();
                    lstResultInfo = _workflowRepo.GetTestReults(TestId, OrderID);
                    string LIS_RESULT = null;
                    string LIS_RESULT_PARAGRAPH = null;
                    string LIS_Testcomment = "";
                    if (lstResultInfo.Count > 0)
                    {
                        LIS_RESULT = lstResultInfo[0].LIS_RESULT;
                        LIS_RESULT_PARAGRAPH = lstResultInfo[0].LIS_RESULT_PARAGRAPH;
                        LIS_Testcomment = lstResultInfo[0].LIS_Testcomment;
                    }
                    string TestName = lstResult[count].TestName;
                    string DepartmentName = lstResult[count].DepartmentName;
                    string DepNamedknow = lstResult[count].DepNamedknow;
                    string TestProperty = lstResult[count].TestProperty;
                    string Gender = lstResult[count].Gender;
                    string TestUom = lstResult[count].TestUom;
                    int Profileid = lstResult[count].ProfileID;
                    int PackageID = lstResult[count].PackageID;
                    CollectedDatetime = lstResult[0].CollectedDatetime;
                    ReportedDatetime = lstResult[0].ReportedDatetime;
                    bool PrintFlag = lstResult[0].PrintFlag;
                    string Centerflag = lstResult[0].Centerflag;
                    int TestOrderID = lstResult[count].TestOrderId;
                    bool IsNABL = lstResult[count].IsNABL;
                    string Method = lstResult[count].Method;
                    BillingDatetime = lstResult[0].BillingDatetime;
                    string TestAliasNames = lstResult[count].TestAliasNames;
                    string ResultEnteredBy = "";
                    string VerifiedBy = "";
                    string ResultEnteredBySign = "";
                    
                    if (lstResult[0].RESULTENTEREDBY != "" && lstResult[0].RESULTENTEREDBY != "0")
                    {
                        long Userseqid = Convert.ToInt64(lstResult[0].RESULTENTEREDBY);
                        List<Login> logins = new List<Login>();
                        logins = _loginRepo.GetUserDetailsByID(Userseqid, CurrentDatetime);
                        ResultEnteredBy = Encrypt_Decrypt.Decrypt(logins[0].UserName);
                        if (logins[0].Signature != null)
                        {
                            ResultEnteredBySign = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(logins[0].Signature));
                        }
                    }
                    if (lstResult[0].LIS_VERIFYBY != "" && lstResult[0].LIS_VERIFYBY != "0")
                    {
                        long Userseqid = Convert.ToInt64(lstResult[0].LIS_VERIFYBY);
                        List<Login> logins = new List<Login>();
                        logins = _loginRepo.GetUserDetailsByID(Userseqid, CurrentDatetime);
                        VerifiedBy = Encrypt_Decrypt.Decrypt(logins[0].UserName);
                        if (logins[0].Signature != null)
                        {
                            VerifiedBySign = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(logins[0].Signature));
                        }
                    }
                    if (IsProfile)
                    {
                        List<ResultEntryInfo> entryInfos = new List<ResultEntryInfo>();
                        List<long> lstcheckresult = new List<long>();
                        entryInfos = _workflowRepo.GetPrintTestByProfileID(Profileid, OrderID.ToString(), HospitalID);
                        if (entryInfos.Count > 0)
                        {
                            for (int i = 0; i < entryInfos.Count; i++)
                            {
                                lstResultInfo = new List<ResultEntryInfo>();
                                long TestID = entryInfos[i].TestId;
                                //TestOrderID = (int)entryInfos[i].TestOrderId;
                                string Sex = entryInfos[i].Gender;
                                TestProperty = entryInfos[i].TestProperty;
                                Method = entryInfos[i].Method;
                                lstResultInfo = _workflowRepo.GetTestReults(TestID, OrderID);
                                List<ComboInfo> lstComboAddProfile = _labsetupRepo.GetComboMasterByTestid(TestID, HospitalID);
                                if (lstComboAddProfile.Count > 0)
                                    lstCombo.AddRange(lstComboAddProfile);
                                string LIS_RESULTS = null;
                                string LIS_RESULT_PARAGRAPHS = null;
                                string TestComments = "";
                                if (lstResultInfo.Count > 0)
                                {
                                    LIS_RESULTS = lstResultInfo[0].LIS_RESULT;
                                    LIS_RESULT_PARAGRAPHS = lstResultInfo[0].LIS_RESULT_PARAGRAPH;

                                    entryInfos[i].LIS_RESULT = LIS_RESULTS;
                                    entryInfos[i].LIS_RESULT_PARAGRAPH = LIS_RESULT_PARAGRAPHS;
                                    entryInfos[i].LIS_Testcomment = lstResultInfo[0].LIS_Testcomment;
                                    TestComments = lstResultInfo[0].LIS_Testcomment;
                                    LIS_RESULT_PARAGRAPH = LIS_RESULT_PARAGRAPHS;
                                }
                                if (LIS_RESULTS == null || LIS_RESULTS == "")
                                {
                                    if (LIS_RESULT_PARAGRAPHS == null || LIS_RESULT_PARAGRAPHS == "")
                                    {
                                        lstcheckresult.Add(TestID);
                                    }
                                }
                                List<ReferenceValueMappings> referenceValues = _workflowRepo.GetRefRangeByTestId(TestID, Genders, Method);
                                List<RefMinMaxInfo> refMinMaxInfos = GetResult(referenceValues, AgeYear, AgeMonth, AgeDays, Genders);
                                if (refMinMaxInfos.Count > 0)
                                {
                                    if (refMinMaxInfos[0].IsLowerComments == "True")
                                    {
                                        if (TestProperty == "Paragraph" || TestProperty == "Text" || TestProperty == "Combo" || TestProperty == "Present/Absent" || TestProperty == "Yes / No")
                                        {
                                            entryInfos[i].ResultValue = refMinMaxInfos[0].LowerComments;
                                        }
                                        else
                                        {
                                            if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue) && !string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                                                entryInfos[i].ResultValue = refMinMaxInfos[0].MinValue + " - " + refMinMaxInfos[0].MaxValue;
                                            else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue))
                                                entryInfos[i].ResultValue = refMinMaxInfos[0].MinCondition + refMinMaxInfos[0].MinValue;
                                            else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                                                entryInfos[i].ResultValue = refMinMaxInfos[0].Maxcondition + refMinMaxInfos[0].MaxValue;
                                        }

                                    }
                                    else if (refMinMaxInfos[0].IsLowerComments == "False" && (TestProperty == "Paragraph" || TestProperty == "Text" || TestProperty == "Combo" || TestProperty == "Present/Absent" || TestProperty == "Yes / No"))
                                    {
                                        entryInfos[i].ResultValue = "";
                                    }
                                    else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue) && !string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                                        entryInfos[i].ResultValue = refMinMaxInfos[0].MinValue + " - " + refMinMaxInfos[0].MaxValue;
                                    else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue))
                                        entryInfos[i].ResultValue = refMinMaxInfos[0].MinCondition + refMinMaxInfos[0].MinValue;
                                    else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                                        entryInfos[i].ResultValue = refMinMaxInfos[0].Maxcondition + refMinMaxInfos[0].MaxValue;
                                    else
                                        entryInfos[i].ResultValue = "";

                                    //entryInfos[i].ResultValue = refMinMaxInfos[0].MinValue + " - " + refMinMaxInfos[0].MaxValue;
                                    entryInfos[i].Comments = refMinMaxInfos[0].Comments;
                                    entryInfos[i].MinValue = refMinMaxInfos[0].MinValue;
                                    entryInfos[i].MaxValue = refMinMaxInfos[0].MaxValue;
                                    entryInfos[i].IsLowerComments = refMinMaxInfos[0].IsLowerComments;
                                    entryInfos[i].LowerComments = refMinMaxInfos[0].LowerComments;
                                    entryInfos[i].RefComments = refMinMaxInfos[0].RefComments;
                                }
                                else
                                {
                                    entryInfos[i].ResultValue = "";
                                    entryInfos[i].Comments = "";
                                    entryInfos[i].MinValue = "";
                                    entryInfos[i].MaxValue = "";
                                    entryInfos[i].IsLowerComments = "";
                                    entryInfos[i].LowerComments = "";
                                }
                            }
                        }
                        if (lstcheckresult.Count > 0)
                        {
                            for (int z = 0; z < lstcheckresult.Count; z++)
                            {
                                entryInfos.RemoveAll(r => r.TestId == lstcheckresult[z]);
                            }
                        }
                        // Adding Profile name when profile tests are not empty
                        if (entryInfos.Count > 0)
                        {
                            ResultEntryInfo resultEntryInfo = new ResultEntryInfo();
                            resultEntryInfo.LIS_ProfileID = Profileid;
                            resultEntryInfo.TestId = TestId;
                            resultEntryInfo.TestName = TestName;
                            resultEntryInfo.TestProperty = TestProperty;
                            resultEntryInfo.DepartmentName = DepartmentName;
                            resultEntryInfo.IsProfile = IsProfile;
                            resultEntryInfo.LIS_RESULT = LIS_RESULT;
                            resultEntryInfo.LIS_RESULT_PARAGRAPH = LIS_RESULT_PARAGRAPH;
                            resultEntryInfo.TestUom = TestUom;
                            resultEntryInfo.CollectedDatetime = CollectedDatetime;
                            resultEntryInfo.ReportedDatetime = ReportedDatetime;
                            resultEntryInfo.PrintFlag = PrintFlag;
                            resultEntryInfo.Centerflag = Centerflag;
                            resultEntryInfo.TestOrderId = TestOrderID;
                            resultEntryInfo.RESULTENTEREDBY = ResultEnteredBy;
                            resultEntryInfo.RESULTENTEREDBY_Sign = ResultEnteredBySign;
                            resultEntryInfo.LIS_VERIFYBY = VerifiedBy;
                            resultEntryInfo.LIS_VERIFYBY_Sign = VerifiedBySign;
                            resultEntryInfo.IsNABL = IsNABL;
                            resultEntryInfo.Method = Method;
                            resultEntryInfo.BillingDatetime = BillingDatetime;
                            resultEntryInfo.LIS_Testcomment = LIS_Testcomment;
                            resultEntryInfo.TestAliasNames = TestAliasNames;
                            List<ComboInfo> lstComboAdd = _labsetupRepo.GetComboMasterByTestid(TestId, HospitalID);
                            if (lstComboAdd.Count > 0)
                                lstCombo.AddRange(lstComboAdd);
                            List<ReferenceValueMappings> referenceValues = _workflowRepo.GetRefRangeByTestId(TestId, Genders, Method);
                            List<RefMinMaxInfo> refMinMaxInfos = GetResult(referenceValues, AgeYear, AgeMonth, AgeDays, Genders);
                            if (refMinMaxInfos.Count > 0)
                            {
                                resultEntryInfo.ResultValue = refMinMaxInfos[0].MinValue + " - " + refMinMaxInfos[0].MaxValue;
                                resultEntryInfo.Comments = refMinMaxInfos[0].Comments;
                                resultEntryInfo.MinValue = refMinMaxInfos[0].MinValue;
                                resultEntryInfo.MaxValue = refMinMaxInfos[0].MaxValue;
                                resultEntryInfo.IsLowerComments = refMinMaxInfos[0].IsLowerComments;
                                resultEntryInfo.LowerComments = refMinMaxInfos[0].LowerComments;
                                resultEntryInfo.RefComments = refMinMaxInfos[0].RefComments;
                            }
                            else
                            {
                                resultEntryInfo.ResultValue = "";
                                resultEntryInfo.Comments = "";
                                resultEntryInfo.MinValue = "";
                                resultEntryInfo.MaxValue = "";
                                resultEntryInfo.IsLowerComments = "";
                                resultEntryInfo.LowerComments = "";
                                resultEntryInfo.RefComments = "";
                            }
                            lstMaster.Add(resultEntryInfo);
                        }
                        lstTestInfo.AddRange(entryInfos);
                    }
                    else if (IsPackage)
                    {
                        List<ResultEntryInfo> entryInfos = new List<ResultEntryInfo>();
                        List<ReferenceValueMappings> referenceValues = new List<ReferenceValueMappings>();
                        List<RefMinMaxInfo> refMinMaxInfos = new List<RefMinMaxInfo>();
                        List<long> lstcheckresult = new List<long>();
                        entryInfos = _workflowRepo.GetPrintTestByPackageID(PackageID, OrderID.ToString(), HospitalID);
                        if (entryInfos.Count > 0)
                        {
                            for (int i = 0; i < entryInfos.Count; i++)
                            {
                                string LIS_RESULTS = null;
                                string LIS_RESULT_PARAGRAPHS = null;
                                lstResultInfo = new List<ResultEntryInfo>();
                                Profileid = entryInfos[i].LIS_ProfileID;
                                long TestID = entryInfos[i].TestId;
                                TestOrderID = (int)entryInfos[i].TestOrderId;
                                string Sex = entryInfos[i].Gender;
                                TestProperty = entryInfos[i].TestProperty;
                                DepartmentName = entryInfos[i].DepartmentName;
                                Method = entryInfos[i].Method;
                                if (Profileid == 0)
                                {
                                    lstResultInfo = _workflowRepo.GetTestReults(TestID, OrderID);
                                    if (lstResultInfo.Count > 0)
                                    {
                                        LIS_RESULTS = lstResultInfo[0].LIS_RESULT;
                                        LIS_RESULT_PARAGRAPHS = lstResultInfo[0].LIS_RESULT_PARAGRAPH;
                                        entryInfos[i].LIS_RESULT = LIS_RESULTS;
                                        entryInfos[i].LIS_RESULT_PARAGRAPH = LIS_RESULT_PARAGRAPHS;
                                        entryInfos[i].LIS_Testcomment = lstResultInfo[0].LIS_Testcomment;
                                        LIS_RESULT_PARAGRAPH = LIS_RESULT_PARAGRAPHS;
                                        LIS_Testcomment = lstResultInfo[0].LIS_Testcomment;
                                    }
                                }
                                else
                                {
                                    LIS_RESULTS = null;
                                    LIS_RESULT_PARAGRAPHS = null;
                                    entryInfos[i].LIS_RESULT = LIS_RESULTS;
                                    entryInfos[i].LIS_RESULT_PARAGRAPH = LIS_RESULT_PARAGRAPHS;
                                    LIS_RESULT_PARAGRAPH = LIS_RESULT_PARAGRAPHS;

                                }
                                if (Profileid == 0)
                                {
                                    if (LIS_RESULTS == null || LIS_RESULTS == "")
                                    {
                                        if (LIS_RESULT_PARAGRAPHS == null || LIS_RESULT_PARAGRAPHS == "")
                                        {
                                            lstcheckresult.Add(TestID);
                                        }
                                    }
                                }
                                bool IsPackageProfile = entryInfos[i].IsProfile;
                                int PackageProfileID = entryInfos[i].LIS_ProfileID;
                                if (IsPackageProfile)
                                {
                                    List<ResultEntryInfo> PackageentryInfos = new List<ResultEntryInfo>();
                                    PackageentryInfos = _workflowRepo.GetTestByProfileID(PackageProfileID, HospitalID);
                                    for (int j = 0; j < PackageentryInfos.Count; j++)
                                    {
                                        long ProfileTestID = PackageentryInfos[j].TestId;
                                        List<ComboInfo> lstComboAddPackageProfile = _labsetupRepo.GetComboMasterByTestid(ProfileTestID, HospitalID);
                                        if (lstComboAddPackageProfile.Count > 0)
                                            lstCombo.AddRange(lstComboAddPackageProfile);
                                        referenceValues = _workflowRepo.GetRefRangeByTestId(ProfileTestID, Genders, Method);
                                        refMinMaxInfos = GetResult(referenceValues, AgeYear, AgeMonth, AgeDays, Genders);
                                    }
                                }
                                referenceValues = _workflowRepo.GetRefRangeByTestId(TestID, Genders, Method);
                                refMinMaxInfos = GetResult(referenceValues, AgeYear, AgeMonth, AgeDays, Genders);
                                List<ComboInfo> lstComboAddProfile = _labsetupRepo.GetComboMasterByTestid(TestID, HospitalID);
                                if (lstComboAddProfile.Count > 0)
                                    lstCombo.AddRange(lstComboAddProfile);
                                if (refMinMaxInfos.Count > 0)
                                {
                                    if (refMinMaxInfos[0].IsLowerComments == "True")
                                    {
                                        if (TestProperty == "Paragraph" || TestProperty == "Text" || TestProperty == "Combo" || TestProperty == "Present/Absent" || TestProperty == "Yes / No")
                                        {
                                            entryInfos[i].ResultValue = refMinMaxInfos[0].LowerComments;
                                        }
                                        else
                                        {
                                            if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue) && !string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                                                entryInfos[i].ResultValue = refMinMaxInfos[0].MinValue + " - " + refMinMaxInfos[0].MaxValue;
                                            else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue))
                                                entryInfos[i].ResultValue = refMinMaxInfos[0].MinCondition + refMinMaxInfos[0].MinValue;
                                            else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                                                entryInfos[i].ResultValue = refMinMaxInfos[0].Maxcondition + refMinMaxInfos[0].MaxValue;
                                        }

                                    }
                                    else if (refMinMaxInfos[0].IsLowerComments == "False" && (TestProperty == "Paragraph" || TestProperty == "Text" || TestProperty == "Combo" || TestProperty == "Present/Absent" || TestProperty == "Yes / No"))
                                    {
                                        entryInfos[i].ResultValue = "";
                                    }
                                    else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue) && !string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                                        entryInfos[i].ResultValue = refMinMaxInfos[0].MinValue + " - " + refMinMaxInfos[0].MaxValue;
                                    else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue))
                                        entryInfos[i].ResultValue = refMinMaxInfos[0].MinCondition + refMinMaxInfos[0].MinValue;
                                    else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                                        entryInfos[i].ResultValue = refMinMaxInfos[0].Maxcondition + refMinMaxInfos[0].MaxValue;
                                    else
                                        entryInfos[i].ResultValue = "";

                                    //entryInfos[i].ResultValue = refMinMaxInfos[0].MinValue + " - " + refMinMaxInfos[0].MaxValue;
                                    entryInfos[i].Comments = refMinMaxInfos[0].Comments;
                                    entryInfos[i].MinValue = refMinMaxInfos[0].MinValue;
                                    entryInfos[i].MaxValue = refMinMaxInfos[0].MaxValue;
                                    entryInfos[i].IsLowerComments = refMinMaxInfos[0].IsLowerComments;
                                    entryInfos[i].LowerComments = refMinMaxInfos[0].LowerComments;
                                    entryInfos[i].RefComments = refMinMaxInfos[0].RefComments;
                                }
                                else
                                {
                                    entryInfos[i].ResultValue = "";
                                    entryInfos[i].Comments = "";
                                    entryInfos[i].MinValue = "";
                                    entryInfos[i].MaxValue = "";
                                    entryInfos[i].IsLowerComments = "";
                                    entryInfos[i].LowerComments = "";
                                    entryInfos[i].RefComments = "";
                                }
                            }
                        }
                        if (lstcheckresult.Count > 0)
                        {
                            for (int z = 0; z < lstcheckresult.Count; z++)
                            {
                                entryInfos.RemoveAll(r => r.TestId == lstcheckresult[z]);
                            }
                        }
                        // Adding Profile name when profile tests are not empty
                        if (entryInfos.Count > 0)
                        {
                            ResultEntryInfo resultEntryInfo = new ResultEntryInfo();
                            resultEntryInfo.LIS_ProfileID = Profileid;
                            resultEntryInfo.LIS_PackageID = PackageID;
                            resultEntryInfo.TestId = TestId;
                            resultEntryInfo.TestName = TestName;
                            resultEntryInfo.TestProperty = TestProperty;
                            resultEntryInfo.DepartmentName = DepartmentName;
                            resultEntryInfo.IsProfile = IsProfile;
                            resultEntryInfo.IsPackage = IsPackage;
                            resultEntryInfo.LIS_RESULT = LIS_RESULT;
                            resultEntryInfo.LIS_RESULT_PARAGRAPH = LIS_RESULT_PARAGRAPH;
                            resultEntryInfo.TestUom = TestUom;
                            resultEntryInfo.CollectedDatetime = CollectedDatetime;
                            resultEntryInfo.ReportedDatetime = ReportedDatetime;
                            resultEntryInfo.PrintFlag = PrintFlag;
                            resultEntryInfo.Centerflag = Centerflag;
                            resultEntryInfo.TestOrderId = TestOrderID;
                            resultEntryInfo.RESULTENTEREDBY = ResultEnteredBy;
                            resultEntryInfo.LIS_VERIFYBY = VerifiedBy;
                            resultEntryInfo.RESULTENTEREDBY_Sign = ResultEnteredBySign;
                            resultEntryInfo.LIS_VERIFYBY_Sign = VerifiedBySign;
                            resultEntryInfo.IsNABL = IsNABL;
                            resultEntryInfo.Method = Method;
                            resultEntryInfo.BillingDatetime = BillingDatetime;
                            resultEntryInfo.LIS_Testcomment = LIS_Testcomment;
                            resultEntryInfo.TestAliasNames = TestAliasNames;
                            List<ComboInfo> lstComboAdd = _labsetupRepo.GetComboMasterByTestid(TestId, HospitalID);
                            if (lstComboAdd.Count > 0)
                                lstCombo.AddRange(lstComboAdd);
                            referenceValues = _workflowRepo.GetRefRangeByTestId(TestId, Genders, Method);
                            refMinMaxInfos = GetResult(referenceValues, AgeYear, AgeMonth, AgeDays, Genders);
                            if (refMinMaxInfos.Count > 0)
                            {
                                resultEntryInfo.ResultValue = refMinMaxInfos[0].MinValue + " - " + refMinMaxInfos[0].MaxValue;
                                resultEntryInfo.Comments = refMinMaxInfos[0].Comments;
                                resultEntryInfo.MinValue = refMinMaxInfos[0].MinValue;
                                resultEntryInfo.MaxValue = refMinMaxInfos[0].MaxValue;
                                resultEntryInfo.IsLowerComments = refMinMaxInfos[0].IsLowerComments;
                                resultEntryInfo.LowerComments = refMinMaxInfos[0].LowerComments;
                                resultEntryInfo.RefComments = refMinMaxInfos[0].RefComments;
                            }
                            else
                            {
                                resultEntryInfo.ResultValue = "";
                                resultEntryInfo.Comments = "";
                                resultEntryInfo.MinValue = "";
                                resultEntryInfo.MaxValue = "";
                                resultEntryInfo.IsLowerComments = "";
                                resultEntryInfo.LowerComments = "";
                                resultEntryInfo.RefComments = "";
                            }
                            lstMaster.Add(resultEntryInfo);
                        }
                        lstPackageTestInfo.AddRange(entryInfos);
                    }
                    else
                    {
                        if ((LIS_RESULT != null && LIS_RESULT != "") || (LIS_RESULT_PARAGRAPH != null && LIS_RESULT_PARAGRAPH != ""))
                        {
                            ResultEntryInfo resultEntryInfo = new ResultEntryInfo();
                            resultEntryInfo.LIS_ProfileID = Profileid;
                            resultEntryInfo.TestId = TestId;
                            resultEntryInfo.TestName = TestName;
                            resultEntryInfo.TestProperty = TestProperty;
                            resultEntryInfo.DepartmentName = DepartmentName;
                            resultEntryInfo.DepNamedknow = DepNamedknow;
                            resultEntryInfo.IsProfile = IsProfile;
                            resultEntryInfo.LIS_ProfileID = Profileid;
                            resultEntryInfo.LIS_RESULT = LIS_RESULT;
                            resultEntryInfo.LIS_RESULT_PARAGRAPH = LIS_RESULT_PARAGRAPH;
                            resultEntryInfo.TestUom = TestUom;
                            resultEntryInfo.CollectedDatetime = CollectedDatetime;
                            resultEntryInfo.ReportedDatetime = ReportedDatetime;
                            resultEntryInfo.PrintFlag = PrintFlag;
                            resultEntryInfo.Centerflag = Centerflag;
                            resultEntryInfo.TestOrderId = TestOrderID;
                            resultEntryInfo.RESULTENTEREDBY = ResultEnteredBy;
                            resultEntryInfo.LIS_VERIFYBY = VerifiedBy;
                            resultEntryInfo.RESULTENTEREDBY_Sign = ResultEnteredBySign;
                            resultEntryInfo.LIS_VERIFYBY_Sign = VerifiedBySign;
                            resultEntryInfo.IsNABL = IsNABL;
                            resultEntryInfo.Method = Method;
                            resultEntryInfo.IsPackage = IsPackage;
                            resultEntryInfo.BillingDatetime = BillingDatetime;
                            resultEntryInfo.LIS_Testcomment = LIS_Testcomment;
                            resultEntryInfo.TestAliasNames = TestAliasNames;
                            List<ComboInfo> lstComboAdd = _labsetupRepo.GetComboMasterByTestid(TestId, HospitalID);
                            if (lstComboAdd.Count > 0)
                                lstCombo.AddRange(lstComboAdd);
                            List<ReferenceValueMappings> referenceValues = _workflowRepo.GetRefRangeByTestId(TestId, Genders, Method);
                            List<RefMinMaxInfo> refMinMaxInfos = GetResult(referenceValues, AgeYear, AgeMonth, AgeDays, Genders);
                            if (refMinMaxInfos.Count > 0)
                            {

                                if (refMinMaxInfos[0].IsLowerComments == "True")
                                {
                                    if (TestProperty == "Paragraph" || TestProperty == "Text" || TestProperty == "Combo" || TestProperty == "Present/Absent" || TestProperty == "Yes / No")
                                    {
                                        resultEntryInfo.ResultValue = refMinMaxInfos[0].LowerComments;
                                    }
                                    else
                                    {
                                        if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue) && !string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                                            resultEntryInfo.ResultValue = refMinMaxInfos[0].MinValue + " - " + refMinMaxInfos[0].MaxValue;
                                        else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue))
                                            resultEntryInfo.ResultValue = refMinMaxInfos[0].MinCondition + refMinMaxInfos[0].MinValue;
                                        else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                                            resultEntryInfo.ResultValue = refMinMaxInfos[0].Maxcondition + refMinMaxInfos[0].MaxValue;
                                    }

                                }
                                else if (refMinMaxInfos[0].IsLowerComments == "False" && (TestProperty == "Paragraph" || TestProperty == "Text" || TestProperty == "Combo" || TestProperty == "Present/Absent" || TestProperty == "Yes / No"))
                                {
                                    resultEntryInfo.ResultValue = "";
                                }
                                else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue) && !string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                                    resultEntryInfo.ResultValue = refMinMaxInfos[0].MinValue + " - " + refMinMaxInfos[0].MaxValue;
                                else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue))
                                    resultEntryInfo.ResultValue = refMinMaxInfos[0].MinCondition + refMinMaxInfos[0].MinValue;
                                else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                                    resultEntryInfo.ResultValue = refMinMaxInfos[0].Maxcondition + refMinMaxInfos[0].MaxValue;
                                else
                                    resultEntryInfo.ResultValue = "";

                                //resultEntryInfo.ResultValue = refMinMaxInfos[0].MinValue + " - " + refMinMaxInfos[0].MaxValue;
                                resultEntryInfo.Comments = refMinMaxInfos[0].Comments;
                                resultEntryInfo.MinValue = refMinMaxInfos[0].MinValue;
                                resultEntryInfo.MaxValue = refMinMaxInfos[0].MaxValue;
                                resultEntryInfo.IsLowerComments = refMinMaxInfos[0].IsLowerComments;
                                resultEntryInfo.LowerComments = refMinMaxInfos[0].LowerComments;
                                resultEntryInfo.RefComments = refMinMaxInfos[0].RefComments;
                            }
                            else
                            {
                                resultEntryInfo.ResultValue = "";
                                resultEntryInfo.Comments = "";
                                resultEntryInfo.MinValue = "";
                                resultEntryInfo.MaxValue = "";
                                resultEntryInfo.IsLowerComments = "";
                                resultEntryInfo.LowerComments = "";
                                resultEntryInfo.RefComments = "";
                            }
                            lstMaster.Add(resultEntryInfo);
                        }
                    }
                }
                lstnumericResults = _workflowRepo.GetNumericResultByOrderID(OrderID, HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            lstLogin = _workflowRepo.GetUserDetailsByOrderId(OrderID);
            if (lstLogin.Count > 0)
            {
                string UserName = "";
                if (!string.IsNullOrWhiteSpace(lstLogin[0].UserName))
                    UserName = Encrypt_Decrypt.Decrypt(lstLogin[0].UserName);
                lstHospital[0].LabAuthorized = UserName;
                if (lstLogin[0].Signature != null)
                    Signature = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(lstLogin[0].Signature));
            }



            lstMachine = _labsetupRepo.GetAllMachine(HospitalID);
            // lstMaster = lstMaster.Where(x => x.DepartmentName == "BIOCHEMISTRY").ToList();
            List<string> DepartmentList = lstMaster.Where(x => x.DepartmentName != null).Select(x => x.DepartmentName).Distinct().ToList();
            List<string> PacakageDept = lstPackageTestInfo.Select(x => x.DepartmentName).Distinct().ToList();

            DepartmentList.AddRange(PacakageDept);
            DepartmentList = DepartmentList.Distinct().ToList();
            if (!string.IsNullOrWhiteSpace(Department))
            {
                lstMaster = lstMaster.Where(x => x.DepartmentName == Department).ToList();
                lstPackageTestInfo = lstPackageTestInfo.Where(x => x.DepartmentName == Department).ToList();
                lstTestInfo = lstTestInfo.Where(x => x.DepartmentName == Department).ToList();
            }
            lstPackageTestInfo = lstPackageTestInfo.GroupBy(c => new { c.TestName }).Select(c => c.First()).ToList();
            List<ResultEntryInfo> lstPackInTest = lstPackageTestInfo.Where(x => x.LIS_ProfileID == 0).ToList();
            lstPackageTestInfo = lstPackageTestInfo.Where(x => x.LIS_ProfileID > 0).ToList();
            string BillNumber = _workflowRepo.GetBillNoByOrderID(OrderID);
            if (lstPackInTest.Count > 0)
                lstMaster.AddRange(lstPackInTest);
            if (lstPackageTestInfo.Count > 0)
                lstMaster.AddRange(lstPackageTestInfo);
            //lstMaster = lstMaster.Where(c => c.LIS_PackageID==0).ToList();
            // 432 // lstMaster = lstMaster.OrderBy(c => c.TestOrderId).ToList();
            string VerifiName = lstMaster.Where(x => x.LIS_VERIFYBY != null).Select(x => x.LIS_VERIFYBY).FirstOrDefault();
            CollectedDatetime = lstMaster.Where(x => x.CollectedDatetime != null).Select(x => x.CollectedDatetime).FirstOrDefault();
            ReportedDatetime = lstMaster.Where(x => x.ReportedDatetime != null).Select(x => x.ReportedDatetime).FirstOrDefault();
            BillingDatetime = lstMaster.Where(x => x.BillingDatetime != null).Select(x => x.BillingDatetime).FirstOrDefault();

            if (lstMaster.Count > 0)
            {
                lstMaster[0].QRCodeImg = qrcodeimg;
                lstMaster[0].LIS_VERIFYBY = VerifiName;
                lstMaster[0].LIS_VERIFYBY_Sign = VerifiedBySign;
                lstMaster[0].CollectedDatetime = CollectedDatetime;
                lstMaster[0].ReportedDatetime = ReportedDatetime;
                lstMaster[0].BillingDatetime = BillingDatetime;
            }
            AdmitDoctor = _workflowRepo.GetLabAdmitDoctorByOrderId(OrderID);
            return Json(new
            {
                Header = lstMaster,
                ProfileTest = lstTestInfo,
                Combo = lstCombo,
                Patient = lstPatient,
                Hospital = lstHospital,
                Result = lstnumericResults,
                Machine = lstMachine,
                PackageTest = lstPackageTestInfo,
                User = Signature,
                Department = DepartmentList,
                BillNo = BillNumber,
                AdmintDoctor = AdmitDoctor
            });
        }
        [HttpGet("GetRadiologyPrintTestDeatailsByOrderID")]
        public JsonResult GetRadiologyPrintTestDeatailsByOrderID(long OrderID, string VisitID)
        {
            List<TestView> lstResult = new List<TestView>();
            List<ResultEntryInfo> lstTestInfo = new List<ResultEntryInfo>();
            List<ResultEntryInfo> lstPackageTestInfo = new List<ResultEntryInfo>();
            List<ResultEntryInfo> lstMaster = new List<ResultEntryInfo>();
            List<ComboInfo> lstCombo = new List<ComboInfo>();
            List<HospitalMaster> lstHospital = new List<HospitalMaster>();
            List<Patient> lstPatient = new List<Patient>();
            List<ResultEntryInfo> lstResultInfo = new List<ResultEntryInfo>();
            List<NumericResult> lstnumericResults = new List<NumericResult>();
            List<MachineMaster> lstMachine = new List<MachineMaster>();
            List<Login> lstLogin = new List<Login>();
            List<AdmissionInfo> lstadmission = new List<AdmissionInfo>();
            string qrcodeimg = "";
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
            string DoctorSign = "";
            var imageString = "";
            var OtherimageString = "";

            try
            {
                TimezoneUtility timezoneUtility = new TimezoneUtility();
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                string CurrentDatetime = timezoneUtility.Gettimezone(Timezoneid);


                //lstHospital = _hospitalRepo.GetHospitalDetails(HospitalID);
                lstHospital = _hospitalRepo.GetClinicByClinicID(ClinicID);

                if (lstHospital.Count > 0)
                {
                    //if (lstHospital[0].HospitalLogo != null)
                    if (lstHospital[0].CliniclLogo != null)
                    {
                        //imageString = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(lstHospital[0].HospitalLogo));
                        imageString = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(lstHospital[0].CliniclLogo));
                    }
                    //if (lstHospital[0].HospitalOtherLogo != null)
                    if (lstHospital[0].ClinicOtherLogo != null)
                    {
                        //OtherimageString = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(lstHospital[0].HospitalOtherLogo));
                        OtherimageString = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(lstHospital[0].ClinicOtherLogo));
                    }
                    if (lstHospital[0].HospitalSeal != null)
                    {
                        lstHospital[0].HospitalSealUrl = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(lstHospital[0].HospitalSeal));
                    }
                    lstHospital[0].ClinicLogoUrl = imageString;
                    lstHospital[0].ClinicOtherLogoUrl = OtherimageString;
                    //lstHospital[0].HospitalLogoUrl = imageString;
                    //lstHospital[0].OtherLogoUrl = OtherimageString;
                }
                string PageUrl = $"{this.Request.Scheme}://{this.Request.Host}{this.Request.PathBase}";
                string QRcodeUrl = PageUrl + "/api/LabWorkflowApi/LabReport?LR=" + OrderID + "_" + VisitID;
                #region Shorten URL
                string URL;
                URL = "http://tinyurl.com/api-create.php?url=" + QRcodeUrl.ToLower();

                System.Net.HttpWebRequest objWebRequest;
                System.Net.HttpWebResponse objWebResponse;

                System.IO.StreamReader srReader;

                string strHTML;

                objWebRequest = (System.Net.HttpWebRequest)System.Net
                   .WebRequest.Create(URL);
                objWebRequest.Method = "GET";

                objWebResponse = (System.Net.HttpWebResponse)objWebRequest
                   .GetResponse();
                srReader = new System.IO.StreamReader(objWebResponse
                   .GetResponseStream());

                strHTML = srReader.ReadToEnd();

                srReader.Close();
                objWebResponse.Close();
                objWebRequest.Abort();

                #endregion
                using (MemoryStream ms = new MemoryStream())
                {
                    QRCodeGenerator qrGenerator = new QRCodeGenerator();
                    QRCodeData qrCodeData = qrGenerator.CreateQrCode(strHTML, QRCodeGenerator.ECCLevel.Q);
                    QRCode qrCode = new QRCode(qrCodeData);
                    using (Bitmap bitMap = qrCode.GetGraphic(20))
                    {
                        bitMap.Save(ms, ImageFormat.Png);
                        qrcodeimg = "data:image/png;base64," + Convert.ToBase64String(ms.ToArray());
                    }
                }

                lstResult = _workflowRepo.GetRadiologyPrintTestDeatailsByOrderID(OrderID);
                lstPatient = _workflowRepo.GetPatientDetailsByOrderID(OrderID, VisitID);
                if (lstPatient.Count > 0)
                {
                    if (lstPatient[0].DoctorSignature != null)
                    {
                        DoctorSign = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(lstPatient[0].DoctorSignature));
                    }
                    lstPatient[0].DoctorSignatureUrl = DoctorSign;
                }
                string Genders = lstPatient[0].Gender;
                int AgeYear = Convert.ToInt32(lstPatient[0].AgeYear);
                int AgeMonth = Convert.ToInt32(lstPatient[0].AgeMonth);
                int AgeDays = Convert.ToInt32(lstPatient[0].AgeDay);
                for (int count = 0; count < lstResult.Count; count++)
                {
                    bool IsProfile = lstResult[count].IsProfile;
                    bool IsPackage = lstResult[count].IsPackage;
                    long TestId = lstResult[count].TestId;
                    lstResultInfo = new List<ResultEntryInfo>();
                    lstResultInfo = _workflowRepo.GetRadiologyTestReults(TestId, OrderID);
                    string LIS_RESULT = null;
                    string LIS_RESULT_PARAGRAPH = null;
                    string IsReported = null;
                    if (lstResultInfo.Count > 0)
                    {
                        LIS_RESULT = lstResultInfo[0].LIS_RESULT;
                        LIS_RESULT_PARAGRAPH = lstResultInfo[0].LIS_RESULT_PARAGRAPH;
                        IsReported = lstResultInfo[0].IsReported;
                    }
                    string TestName = lstResult[count].TestName;
                    string DepartmentName = lstResult[count].DepartmentName;
                    string TestProperty = lstResult[count].TestProperty;
                    string Gender = lstResult[count].Gender;
                    string TestUom = lstResult[count].TestUom;
                    int Profileid = lstResult[count].ProfileID;
                    int PackageID = lstResult[count].PackageID;
                    string CollectedDatetime = lstResult[0].CollectedDatetime;
                    string ReportedDatetime = lstResult[0].ReportedDatetime;
                    bool PrintFlag = lstResult[0].PrintFlag;
                    string Centerflag = lstResult[0].Centerflag;
                    int TestOrderID = lstResult[count].TestOrderId;
                    bool IsNABL = lstResult[count].IsNABL;
                    string Method = lstResult[count].Method;
                    string BillingDatetime = lstResult[0].BillingDatetime;
                    string ResultEnteredBy = "";
                    string VerifiedBy = "";
                    string ResultEnteredBySign = "";
                    string VerifiedBySign = "";
                    if (lstResult[0].RESULTENTEREDBY != "" && lstResult[0].RESULTENTEREDBY != "0")
                    {
                        long Userseqid = Convert.ToInt64(lstResult[0].RESULTENTEREDBY);
                        List<Login> logins = new List<Login>();
                        logins = _loginRepo.GetUserDetailsByID(Userseqid, CurrentDatetime);
                        ResultEnteredBy = Encrypt_Decrypt.Decrypt(logins[0].UserName);
                        if (logins[0].Signature != null)
                        {
                            ResultEnteredBySign = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(logins[0].Signature));
                        }
                    }
                    if (lstResult[0].LIS_VERIFYBY != "" && lstResult[0].LIS_VERIFYBY != "0")
                    {
                        long Userseqid = Convert.ToInt64(lstResult[0].LIS_VERIFYBY);
                        List<Login> logins = new List<Login>();
                        logins = _loginRepo.GetUserDetailsByID(Userseqid, CurrentDatetime);
                        VerifiedBy = Encrypt_Decrypt.Decrypt(logins[0].UserName);
                        if (logins[0].Signature != null)
                        {
                            VerifiedBySign = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(logins[0].Signature));
                        }
                    }
                    if (IsPackage)
                    {
                        List<ResultEntryInfo> entryInfos = new List<ResultEntryInfo>();
                        List<long> lstcheckresult = new List<long>();
                        entryInfos = _workflowRepo.GetPrintRadiologyTestByPackageID(PackageID, OrderID.ToString(), HospitalID);
                        if (entryInfos.Count > 0)
                        {
                            for (int i = 0; i < entryInfos.Count; i++)
                            {
                                string LIS_RESULTS = null;
                                string LIS_RESULT_PARAGRAPHS = null;
                                IsReported = null;
                                lstResultInfo = new List<ResultEntryInfo>();
                                Profileid = entryInfos[i].LIS_ProfileID;
                                long TestID = entryInfos[i].TestId;
                                string Sex = entryInfos[i].Gender;
                                TestProperty = entryInfos[i].TestProperty;
                                Method = entryInfos[i].Method;
                                if (Profileid == 0)
                                {
                                    lstResultInfo = _workflowRepo.GetRadiologyTestReults(TestID, OrderID);
                                    if (lstResultInfo.Count > 0)
                                    {
                                        LIS_RESULTS = lstResultInfo[0].LIS_RESULT;
                                        LIS_RESULT_PARAGRAPH = lstResultInfo[0].LIS_RESULT_PARAGRAPH;
                                        IsReported = lstResultInfo[0].IsReported;
                                        entryInfos[i].LIS_RESULT = LIS_RESULTS;
                                        entryInfos[i].LIS_RESULT_PARAGRAPH = LIS_RESULT_PARAGRAPH;
                                        entryInfos[i].IsReported = IsReported;
                                    }
                                }
                                else
                                {
                                    LIS_RESULTS = null;
                                    LIS_RESULT_PARAGRAPH = null;
                                    entryInfos[i].LIS_RESULT = LIS_RESULTS;
                                    entryInfos[i].LIS_RESULT_PARAGRAPH = LIS_RESULT_PARAGRAPH;
                                }
                                //if (Profileid == 0)
                                //{
                                //    if (LIS_RESULTS == null || LIS_RESULTS == "")
                                //    {
                                //        if (LIS_RESULT_PARAGRAPHS == null || LIS_RESULT_PARAGRAPHS == "")
                                //        {
                                //            lstcheckresult.Add(TestID);
                                //        }
                                //    }
                                //}
                            }
                        }
                        if (lstcheckresult.Count > 0)
                        {
                            for (int z = 0; z < lstcheckresult.Count; z++)
                            {
                                entryInfos.RemoveAll(r => r.TestId == lstcheckresult[z]);
                            }
                        }
                        // Adding Profile name when profile tests are not empty
                        if (entryInfos.Count > 0)
                        {
                            ResultEntryInfo resultEntryInfo = new ResultEntryInfo();
                            resultEntryInfo.LIS_ProfileID = Profileid;
                            resultEntryInfo.LIS_PackageID = PackageID;
                            resultEntryInfo.TestId = TestId;
                            resultEntryInfo.TestName = TestName;
                            resultEntryInfo.TestProperty = TestProperty;
                            resultEntryInfo.DepartmentName = DepartmentName;
                            resultEntryInfo.IsProfile = IsProfile;
                            resultEntryInfo.IsPackage = IsPackage;
                            resultEntryInfo.LIS_RESULT = LIS_RESULT;
                            resultEntryInfo.LIS_RESULT_PARAGRAPH = LIS_RESULT_PARAGRAPH;
                            resultEntryInfo.TestUom = TestUom;
                            resultEntryInfo.CollectedDatetime = CollectedDatetime;
                            resultEntryInfo.ReportedDatetime = ReportedDatetime;
                            resultEntryInfo.PrintFlag = PrintFlag;
                            resultEntryInfo.Centerflag = Centerflag;
                            resultEntryInfo.TestOrderId = TestOrderID;
                            resultEntryInfo.RESULTENTEREDBY = ResultEnteredBy;
                            resultEntryInfo.LIS_VERIFYBY = VerifiedBy;
                            resultEntryInfo.RESULTENTEREDBY_Sign = ResultEnteredBySign;
                            resultEntryInfo.LIS_VERIFYBY_Sign = VerifiedBySign;
                            resultEntryInfo.IsNABL = IsNABL;
                            resultEntryInfo.Method = Method;
                            resultEntryInfo.BillingDatetime = BillingDatetime;
                            resultEntryInfo.IsReported = IsReported;

                            lstMaster.Add(resultEntryInfo);
                        }
                        lstPackageTestInfo.AddRange(entryInfos);
                    }
                    else
                    {
                        if ((LIS_RESULT != null && LIS_RESULT != "") || (LIS_RESULT_PARAGRAPH != null && LIS_RESULT_PARAGRAPH != ""))
                        {
                            ResultEntryInfo resultEntryInfo = new ResultEntryInfo();
                            resultEntryInfo.LIS_ProfileID = Profileid;
                            resultEntryInfo.TestId = TestId;
                            resultEntryInfo.TestName = TestName;
                            resultEntryInfo.TestProperty = TestProperty;
                            resultEntryInfo.DepartmentName = DepartmentName;
                            resultEntryInfo.IsProfile = IsProfile;
                            resultEntryInfo.LIS_ProfileID = Profileid;
                            resultEntryInfo.LIS_RESULT = LIS_RESULT;
                            resultEntryInfo.LIS_RESULT_PARAGRAPH = LIS_RESULT_PARAGRAPH;
                            resultEntryInfo.TestUom = TestUom;
                            resultEntryInfo.CollectedDatetime = CollectedDatetime;
                            resultEntryInfo.ReportedDatetime = ReportedDatetime;
                            resultEntryInfo.PrintFlag = PrintFlag;
                            resultEntryInfo.Centerflag = Centerflag;
                            resultEntryInfo.TestOrderId = TestOrderID;
                            resultEntryInfo.RESULTENTEREDBY = ResultEnteredBy;
                            resultEntryInfo.LIS_VERIFYBY = VerifiedBy;
                            resultEntryInfo.RESULTENTEREDBY_Sign = ResultEnteredBySign;
                            resultEntryInfo.LIS_VERIFYBY_Sign = VerifiedBySign;
                            resultEntryInfo.IsNABL = IsNABL;
                            resultEntryInfo.Method = Method;
                            resultEntryInfo.IsPackage = IsPackage;
                            resultEntryInfo.BillingDatetime = BillingDatetime;
                            resultEntryInfo.IsReported = IsReported;

                            lstMaster.Add(resultEntryInfo);
                        }
                    }

                }
                lstnumericResults = _workflowRepo.GetRadiologyNumericResultByOrderID(OrderID, HospitalID);
                lstadmission = _orderRepo.GetAdmissionInfoByPatID(lstPatient[0].PatientID,HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            // 432 // lstMaster = lstMaster.OrderBy(c => c.DepartmentName).ThenBy(n => n.TestOrderId).ToList();
            if (lstMaster.Count > 0)
                lstMaster[0].QRCodeImg = qrcodeimg;

            lstMachine = _labsetupRepo.GetAllMachine(HospitalID);
            return Json(new
            {
                Header = lstMaster,
                ProfileTest = lstTestInfo,
                Combo = lstCombo,
                Patient = lstPatient,
                Hospital = lstHospital,
                Result = lstnumericResults,
                Machine = lstMachine,
                PackageTest = lstPackageTestInfo,
                TestDetails= lstResult,
                Admission = lstadmission,
                HosId=HospitalID,
               ClinicId=ClinicID
            });
        }
        [HttpGet("GetRadilogyTestDeatailsByOrderID")]
        public JsonResult GetRadilogyTestDeatailsByOrderID(long OrderID, string VisitID)
        {
            List<TestView> lstResult = new List<TestView>();
            List<ResultEntryInfo> lstTestInfo = new List<ResultEntryInfo>();
            List<ResultEntryInfo> lstPackageTestInfo = new List<ResultEntryInfo>();
            List<ResultEntryInfo> lstMaster = new List<ResultEntryInfo>();
            List<ComboInfo> lstCombo = new List<ComboInfo>();
            List<HospitalMaster> lstHospital = new List<HospitalMaster>();
            List<Patient> lstPatient = new List<Patient>();
            List<ResultEntryInfo> lstResultInfo = new List<ResultEntryInfo>();
            List<NumericResult> lstnumericResults = new List<NumericResult>();
            List<MachineMaster> lstMachine = new List<MachineMaster>();
            List<AdmissionInfo> lstadmission = new List<AdmissionInfo>();
            string qrcodeimg = "";
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            string DoctorSign = "";
            var imageString = "";
            var OtherimageString = "";
           

            try
            {
                TimezoneUtility timezoneUtility = new TimezoneUtility();
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                string CurrentDatetime = timezoneUtility.Gettimezone(Timezoneid);


                lstHospital = _hospitalRepo.GetHospitalDetails(HospitalID);

                if (lstHospital.Count > 0)
                {
                    if (lstHospital[0].HospitalLogo != null)
                    {
                        imageString = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(lstHospital[0].HospitalLogo));
                    }
                    if (lstHospital[0].HospitalOtherLogo != null)
                    {
                        OtherimageString = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(lstHospital[0].HospitalOtherLogo));
                    }
                    if (lstHospital[0].HospitalSeal != null)
                    {
                        lstHospital[0].HospitalSealUrl = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(lstHospital[0].HospitalSeal));
                    }
                    lstHospital[0].HospitalLogoUrl = imageString;
                    lstHospital[0].OtherLogoUrl = OtherimageString;
                }
                string PageUrl = $"{this.Request.Scheme}://{this.Request.Host}{this.Request.PathBase}";
                string QRcodeUrl = PageUrl + "/api/LabWorkflowApi/LabReport?LR=" + OrderID + "_" + VisitID;
                #region Shorten URL
                string URL;
                URL = "http://tinyurl.com/api-create.php?url=" + QRcodeUrl.ToLower();

                System.Net.HttpWebRequest objWebRequest;
                System.Net.HttpWebResponse objWebResponse;

                System.IO.StreamReader srReader;

                string strHTML;

                objWebRequest = (System.Net.HttpWebRequest)System.Net
                   .WebRequest.Create(URL);
                objWebRequest.Method = "GET";

                objWebResponse = (System.Net.HttpWebResponse)objWebRequest
                   .GetResponse();
                srReader = new System.IO.StreamReader(objWebResponse
                   .GetResponseStream());

                strHTML = srReader.ReadToEnd();

                srReader.Close();
                objWebResponse.Close();
                objWebRequest.Abort();

                #endregion
                using (MemoryStream ms = new MemoryStream())
                {
                    QRCodeGenerator qrGenerator = new QRCodeGenerator();
                    QRCodeData qrCodeData = qrGenerator.CreateQrCode(strHTML, QRCodeGenerator.ECCLevel.Q);
                    QRCode qrCode = new QRCode(qrCodeData);
                    using (Bitmap bitMap = qrCode.GetGraphic(20))
                    {
                        bitMap.Save(ms, ImageFormat.Png);
                        qrcodeimg = "data:image/png;base64," + Convert.ToBase64String(ms.ToArray());
                    }
                }
                lstResult = _workflowRepo.GetRadiologyPrintTestDeatailsByOrderID(OrderID);
                lstPatient = _workflowRepo.GetPatientDetailsByOrderID(OrderID, VisitID);
                int Ordertype = lstPatient[0].OrderType;

                if (lstPatient.Count > 0)
                {
                    if (Ordertype > 0) //---- 579
                    {
                        lstadmission = _orderRepo.GetAdmissionInfoByPatID(lstPatient[0].PatientID, HospitalID);
                        if (lstadmission.Count > 0)
                            lstPatient[0].HIS_Pat_AdmissionID = lstadmission[0].HIS_Pat_AdmissionID;
                        lstPatient[0].OrderType = Ordertype;
                    }
                    else
                    {
                        lstPatient[0].HIS_Pat_AdmissionID = 0;
                        lstPatient[0].OrderType = Ordertype;
                    }
                       
                    if (lstPatient[0].DoctorSignature != null)
                    {
                        DoctorSign = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(lstPatient[0].DoctorSignature));
                    }
                    lstPatient[0].DoctorSignatureUrl = DoctorSign;
                    
                  

                }
                string Genders = lstPatient[0].Gender;
                int AgeYear = Convert.ToInt32(lstPatient[0].AgeYear);
                int AgeMonth = Convert.ToInt32(lstPatient[0].AgeMonth);
                int AgeDays = Convert.ToInt32(lstPatient[0].AgeDay);
                for (int count = 0; count < lstResult.Count; count++)
                {
                    bool IsProfile = lstResult[count].IsProfile;
                    bool IsPackage = lstResult[count].IsPackage;
                    long TestId = lstResult[count].TestId;
                    lstResultInfo = new List<ResultEntryInfo>();
                    lstResultInfo = _workflowRepo.GetRadiologyTestReults(TestId, OrderID);
                    string LIS_RESULT = null;
                    string LIS_RESULT_PARAGRAPH = null;
                    string IsReported = null;
                    if (lstResultInfo.Count > 0)
                    {
                        LIS_RESULT = lstResultInfo[0].LIS_RESULT;
                        LIS_RESULT_PARAGRAPH = lstResultInfo[0].LIS_RESULT_PARAGRAPH;
                        IsReported = lstResultInfo[0].IsReported;
                    }
                    string TestName = lstResult[count].TestName;
                    string DepartmentName = lstResult[count].DepartmentName;
                    string TestProperty = lstResult[count].TestProperty;
                    string Gender = lstResult[count].Gender;
                    string TestUom = lstResult[count].TestUom;
                    int Profileid = lstResult[count].ProfileID;
                    int PackageID = lstResult[count].PackageID;
                    string CollectedDatetime = lstResult[0].CollectedDatetime;
                    string ReportedDatetime = lstResult[0].ReportedDatetime;
                    bool PrintFlag = lstResult[0].PrintFlag;
                    string Centerflag = lstResult[0].Centerflag;
                    int TestOrderID = lstResult[count].TestOrderId;
                    bool IsNABL = lstResult[count].IsNABL;
                    string Method = lstResult[count].Method;
                    string BillingDatetime = lstResult[0].BillingDatetime;
                    string ResultEnteredBy = "";
                    string VerifiedBy = "";
                    string ResultEnteredBySign = "";
                    string VerifiedBySign = "";
                    if (lstResult[0].RESULTENTEREDBY != "" && lstResult[0].RESULTENTEREDBY != "0")
                    {
                        long Userseqid = Convert.ToInt64(lstResult[0].RESULTENTEREDBY);
                        List<Login> logins = new List<Login>();
                        logins = _loginRepo.GetUserDetailsByID(Userseqid, CurrentDatetime);
                        ResultEnteredBy = Encrypt_Decrypt.Decrypt(logins[0].UserName);
                        if (logins[0].Signature != null)
                        {
                            ResultEnteredBySign = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(logins[0].Signature));
                        }
                    }
                    if (lstResult[0].LIS_VERIFYBY != "" && lstResult[0].LIS_VERIFYBY != "0")
                    {
                        long Userseqid = Convert.ToInt64(lstResult[0].LIS_VERIFYBY);
                        List<Login> logins = new List<Login>();
                        logins = _loginRepo.GetUserDetailsByID(Userseqid, CurrentDatetime);
                        VerifiedBy = Encrypt_Decrypt.Decrypt(logins[0].UserName);
                        if (logins[0].Signature != null)
                        {
                            VerifiedBySign = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(logins[0].Signature));
                        }
                    }
                    if (IsPackage)
                    {
                        List<ResultEntryInfo> entryInfos = new List<ResultEntryInfo>();
                        List<long> lstcheckresult = new List<long>();
                        entryInfos = _workflowRepo.GetPrintRadiologyTestByPackageID(PackageID, OrderID.ToString(), HospitalID);
                        if (entryInfos.Count > 0)
                        {
                            for (int i = 0; i < entryInfos.Count; i++)
                            {
                                string LIS_RESULTS = null;
                                string LIS_RESULT_PARAGRAPHS = null;
                                IsReported = null;
                                lstResultInfo = new List<ResultEntryInfo>();
                                Profileid = entryInfos[i].LIS_ProfileID;
                                long TestID = entryInfos[i].TestId;
                                string Sex = entryInfos[i].Gender;
                                TestProperty = entryInfos[i].TestProperty;
                                Method = entryInfos[i].Method;
                                if (Profileid == 0)
                                {
                                    lstResultInfo = _workflowRepo.GetRadiologyTestReults(TestID, OrderID);
                                    if (lstResultInfo.Count > 0)
                                    {
                                        LIS_RESULTS = lstResultInfo[0].LIS_RESULT;
                                        LIS_RESULT_PARAGRAPH = lstResultInfo[0].LIS_RESULT_PARAGRAPH;
                                        IsReported = lstResultInfo[0].IsReported;
                                        entryInfos[i].LIS_RESULT = LIS_RESULTS;
                                        entryInfos[i].LIS_RESULT_PARAGRAPH = LIS_RESULT_PARAGRAPH;
                                        entryInfos[i].IsReported = IsReported;
                                    }
                                }
                                else
                                {
                                    LIS_RESULTS = null;
                                    LIS_RESULT_PARAGRAPH = null;
                                    entryInfos[i].LIS_RESULT = LIS_RESULTS;
                                    entryInfos[i].LIS_RESULT_PARAGRAPH = LIS_RESULT_PARAGRAPH;
                                }
                                //if (Profileid == 0)
                                //{
                                //    if (LIS_RESULTS == null || LIS_RESULTS == "")
                                //    {
                                //        if (LIS_RESULT_PARAGRAPHS == null || LIS_RESULT_PARAGRAPHS == "")
                                //        {
                                //            lstcheckresult.Add(TestID);
                                //        }
                                //    }
                                //}
                            }
                        }
                        if (lstcheckresult.Count > 0)
                        {
                            for (int z = 0; z < lstcheckresult.Count; z++)
                            {
                                entryInfos.RemoveAll(r => r.TestId == lstcheckresult[z]);
                            }
                        }
                        // Adding Profile name when profile tests are not empty
                        if (entryInfos.Count > 0)
                        {
                            ResultEntryInfo resultEntryInfo = new ResultEntryInfo();
                            resultEntryInfo.LIS_ProfileID = Profileid;
                            resultEntryInfo.LIS_PackageID = PackageID;
                            resultEntryInfo.TestId = TestId;
                            resultEntryInfo.TestName = TestName;
                            resultEntryInfo.TestProperty = TestProperty;
                            resultEntryInfo.DepartmentName = DepartmentName;
                            resultEntryInfo.IsProfile = IsProfile;
                            resultEntryInfo.IsPackage = IsPackage;
                            resultEntryInfo.LIS_RESULT = LIS_RESULT;
                            resultEntryInfo.LIS_RESULT_PARAGRAPH = LIS_RESULT_PARAGRAPH;
                            resultEntryInfo.TestUom = TestUom;
                            resultEntryInfo.CollectedDatetime = CollectedDatetime;
                            resultEntryInfo.ReportedDatetime = ReportedDatetime;
                            resultEntryInfo.PrintFlag = PrintFlag;
                            resultEntryInfo.Centerflag = Centerflag;
                            resultEntryInfo.TestOrderId = TestOrderID;
                            resultEntryInfo.RESULTENTEREDBY = ResultEnteredBy;
                            resultEntryInfo.LIS_VERIFYBY = VerifiedBy;
                            resultEntryInfo.RESULTENTEREDBY_Sign = ResultEnteredBySign;
                            resultEntryInfo.LIS_VERIFYBY_Sign = VerifiedBySign;
                            resultEntryInfo.IsNABL = IsNABL;
                            resultEntryInfo.Method = Method;
                            resultEntryInfo.BillingDatetime = BillingDatetime;
                            resultEntryInfo.IsReported = IsReported;

                            lstMaster.Add(resultEntryInfo);
                        }
                        lstPackageTestInfo.AddRange(entryInfos);
                    }
                    else
                    {
                        //if ((LIS_RESULT != null && LIS_RESULT != "") || (LIS_RESULT_PARAGRAPH != null && LIS_RESULT_PARAGRAPH != ""))
                        //{
                        ResultEntryInfo resultEntryInfo = new ResultEntryInfo();
                        resultEntryInfo.LIS_ProfileID = Profileid;
                        resultEntryInfo.TestId = TestId;
                        resultEntryInfo.TestName = TestName;
                        resultEntryInfo.TestProperty = TestProperty;
                        resultEntryInfo.DepartmentName = DepartmentName;
                        resultEntryInfo.IsProfile = IsProfile;
                        resultEntryInfo.LIS_ProfileID = Profileid;
                        resultEntryInfo.LIS_RESULT = LIS_RESULT;
                        resultEntryInfo.LIS_RESULT_PARAGRAPH = LIS_RESULT_PARAGRAPH;
                        resultEntryInfo.TestUom = TestUom;
                        resultEntryInfo.CollectedDatetime = CollectedDatetime;
                        resultEntryInfo.ReportedDatetime = ReportedDatetime;
                        resultEntryInfo.PrintFlag = PrintFlag;
                        resultEntryInfo.Centerflag = Centerflag;
                        resultEntryInfo.TestOrderId = TestOrderID;
                        resultEntryInfo.RESULTENTEREDBY = ResultEnteredBy;
                        resultEntryInfo.LIS_VERIFYBY = VerifiedBy;
                        resultEntryInfo.RESULTENTEREDBY_Sign = ResultEnteredBySign;
                        resultEntryInfo.LIS_VERIFYBY_Sign = VerifiedBySign;
                        resultEntryInfo.IsNABL = IsNABL;
                        resultEntryInfo.Method = Method;
                        resultEntryInfo.IsPackage = IsPackage;
                        resultEntryInfo.BillingDatetime = BillingDatetime;
                        resultEntryInfo.IsReported = IsReported;

                        lstMaster.Add(resultEntryInfo);
                        //}
                    }

                }
                lstnumericResults = _workflowRepo.GetRadiologyNumericResultByOrderID(OrderID, HospitalID);

                // 432 // lstMaster = lstMaster.OrderBy(c => c.DepartmentName).ThenBy(n => n.TestOrderId).ToList();
                if (lstMaster.Count > 0)
                    lstMaster[0].QRCodeImg = qrcodeimg;

                lstMachine = _labsetupRepo.GetAllMachine(HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(new
            {
                Header = lstMaster,
                ProfileTest = lstTestInfo,
                Combo = lstCombo,
                Patient = lstPatient,
                Hospital = lstHospital,
                Result = lstnumericResults,
                Machine = lstMachine,
                PackageTest = lstPackageTestInfo
            });
        }
        [HttpGet("GetProfileTestMinMaxDetails")]
        public JsonResult GetProfileTestMinMaxDetails(int ProfileID, long OrderID, string VisitID, string Department)
        {
            List<ResultEntryInfo> lstTestInfo = new List<ResultEntryInfo>();
            List<Patient> lstPatient = new List<Patient>();
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstPatient = _workflowRepo.GetPatientDetailsByOrderID(OrderID, VisitID);
                string Genders = lstPatient[0].Gender;
                int AgeYear = Convert.ToInt32(lstPatient[0].AgeYear);
                int AgeMonth = Convert.ToInt32(lstPatient[0].AgeMonth);
                int AgeDays = Convert.ToInt32(lstPatient[0].AgeDay);
                List<ResultEntryInfo> entryInfos = new List<ResultEntryInfo>();
                List<long> lstcheckresult = new List<long>();
                entryInfos = _workflowRepo.GetPrintTestByProfileID(ProfileID, OrderID.ToString(), HospitalID);
                if (entryInfos.Count > 0)
                {
                    for (int i = 0; i < entryInfos.Count; i++)
                    {
                        List<ResultEntryInfo> lstResultInfo = new List<ResultEntryInfo>();
                        long TestID = entryInfos[i].TestId;
                        string Sex = entryInfos[i].Gender;
                        string Method = entryInfos[i].Method;
                        lstResultInfo = _workflowRepo.GetTestReults(TestID, OrderID);
                        string LIS_RESULTS = null;
                        string LIS_RESULT_PARAGRAPHS = null;
                        if (lstResultInfo.Count > 0)
                        {
                            LIS_RESULTS = lstResultInfo[0].LIS_RESULT;
                            LIS_RESULT_PARAGRAPHS = lstResultInfo[0].LIS_RESULT_PARAGRAPH;
                            entryInfos[i].LIS_RESULT = LIS_RESULTS;
                            entryInfos[i].LIS_RESULT_PARAGRAPH = LIS_RESULT_PARAGRAPHS;
                            entryInfos[i].LIS_Testcomment = lstResultInfo[0].LIS_Testcomment;
                        }
                        if (LIS_RESULTS == null || LIS_RESULTS == "")
                        {
                            if (LIS_RESULT_PARAGRAPHS == null || LIS_RESULT_PARAGRAPHS == "")
                            {
                                lstcheckresult.Add(TestID);
                            }
                        }
                        List<ReferenceValueMappings> referenceValues = _workflowRepo.GetRefRangeByTestId(TestID, Genders, Method);
                        List<RefMinMaxInfo> refMinMaxInfos = GetResult(referenceValues, AgeYear, AgeMonth, AgeDays, Genders);
                        if (refMinMaxInfos.Count > 0)
                        {
                            if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue) && !string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                                entryInfos[i].ResultValue = refMinMaxInfos[0].MinValue + " - " + refMinMaxInfos[0].MaxValue;
                            else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue))
                                entryInfos[i].ResultValue = refMinMaxInfos[0].MinCondition + refMinMaxInfos[0].MinValue;
                            else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                                entryInfos[i].ResultValue = refMinMaxInfos[0].Maxcondition + refMinMaxInfos[0].MaxValue;
                            else
                                entryInfos[i].ResultValue = "";

                            //entryInfos[i].ResultValue = refMinMaxInfos[0].MinValue + " - " + refMinMaxInfos[0].MaxValue;
                            entryInfos[i].Comments = refMinMaxInfos[0].Comments;
                            entryInfos[i].MinValue = refMinMaxInfos[0].MinValue;
                            entryInfos[i].MaxValue = refMinMaxInfos[0].MaxValue;
                            if (entryInfos[i].ResultValue == "")
                            {
                                entryInfos[i].ResultValue = refMinMaxInfos[0].LowerComments;
                            }
                            else
                            {
                                entryInfos[i].LowerComments = refMinMaxInfos[0].LowerComments;
                            }
                            entryInfos[i].IsLowerComments = refMinMaxInfos[0].IsLowerComments;
                        }
                        else
                        {
                            entryInfos[i].ResultValue = "";
                            entryInfos[i].Comments = "";
                            entryInfos[i].MinValue = "";
                            entryInfos[i].MaxValue = "";
                        }
                    }
                }
                if (lstcheckresult.Count > 0)
                {
                    for (int z = 0; z < lstcheckresult.Count; z++)
                    {
                        entryInfos.RemoveAll(r => r.TestId == lstcheckresult[z]);
                    }
                }
                lstTestInfo.AddRange(entryInfos);
                if (lstTestInfo.Count > 0)
                {
                    if (!string.IsNullOrWhiteSpace(Department))
                    {
                        lstTestInfo = lstTestInfo.Where(x => x.DepartmentName == Department).ToList();
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstTestInfo);
        }
        [HttpGet("GetPrintPickListDetailsByTestId")]
        public List<PickList> GetPrintPickListDetailsByTestId(long TestId, string OrderID)
        {
            List<PickList> lstResult = new List<PickList>();
            try
            {
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _workflowRepo.GetPrintPickListDetailsByTestId(Hospitalid, TestId, OrderID);
            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }
            return lstResult;
        }
        [HttpGet("GetRadiologyPrintPickListDetailsByTestId")]
        public List<PickList> GetRadiologyPrintPickListDetailsByTestId(long TestId, string OrderID)
        {
            List<PickList> lstResult = new List<PickList>();
            try
            {
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _workflowRepo.GetRadiologyPrintPickListDetailsByTestId(Hospitalid, TestId, OrderID);
            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }
            return lstResult;
        }
        [HttpGet("GetOrderIDList")]
        public List<OrderHeader> GetOrderIDList()
        {
            List<OrderHeader> lstResult = new List<OrderHeader>();
            try
            {
                string EnteredName = GetEnteredData();
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                long Doctorid = Convert.ToInt64(HttpContext.Session.GetString("Doctorid"));
                if (EnteredName != "tolower")
                    lstResult = _workflowRepo.GetOrderIDList(EnteredName, Hospitalid);
                else
                    lstResult = _workflowRepo.GetEmptyOrderIDList(EnteredName, Hospitalid);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        [HttpGet("UpdateLabHeader")]
        public long UpdateLabHeader(bool IsLabHeader, string ActionName)
        {
            long result = 0;
            try
            {
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                result = _workflowRepo.UpdateLabPrintHeader(IsLabHeader, Hospitalid, ActionName);
            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }
            return result;
        }

        [HttpGet("CreateFontSize")]
        public long CreateFontSize(int Fontsize, bool IsFontChecked)
        {
            long result = 0;
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
                long ClinicID = logins[0].ClinicID;
                long ckeckIfExists = _workflowRepo.CheckIfFontSizeExists(HospitalID, ClinicID);
                if (ckeckIfExists > 0)
                {
                    FontSize FontSizeInfo = new FontSize
                    {
                        Fontsize = Fontsize,
                        IsFontChecked = IsFontChecked,
                        CreatedUser = HttpContext.Session.GetString("Userseqid").ToString(),
                        ModifiedUser = HttpContext.Session.GetString("Userseqid").ToString()
                    };
                    result = _workflowRepo.CreateFontSize(FontSizeInfo, HospitalID, ClinicID);
                }
                else
                {
                    result = _workflowRepo.UpdateFontSize(IsFontChecked, Fontsize, HospitalID, ClinicID);
                }
            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }
            return result;
        }

        [HttpGet("GetFontSize")]
        public List<FontSizeDtl> GetFontSize()
        {
            List<FontSizeDtl> lstResult = new List<FontSizeDtl>();
            long result = 0;
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
                long ClinicID = logins[0].ClinicID;
                lstResult = _workflowRepo.GetFontSize(HospitalID, ClinicID);
            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }
            return lstResult;
        }

        [HttpGet("GetPrintLabHeader")]
        public bool GetPrintLabHeader()
        {
            bool result = false;
            try
            {
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                result = _workflowRepo.GetPrintLabHeader(Hospitalid);
            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }
            return result;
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

        #endregion
        [HttpPost("SaveSampleCollection")]
        public JsonResult SaveSampleCollection([FromBody] SampleCollectionInfo sampleCollectionInfo)
        {
            string Result = "";
            bool Isstatus = false;
            long NewCurrentstock = 0;
            long ResultCount = 0;
            int Collect = 0;
            int SampleCollected = 0;
            long HospitalID = 0;
            int UserID = 0;
            string StoreName = "";

            List<LabReagentMapping> labReagentmapping = new List<LabReagentMapping>();

            List<LabReagentMapping> lstReagent = new List<LabReagentMapping>();
            List<CurrentStockInfo> lstResult = new List<CurrentStockInfo>();

            List<CurrentStockTimeStamp> currentStockTimes = new List<CurrentStockTimeStamp>();
            try
            {
                HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                UserID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));
                long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));

                if (sampleCollectionInfo.testSampleCollectionInfos.Length > 0)
                {
                    sampleCollectionInfo.testSampleCollectionInfos = sampleCollectionInfo.testSampleCollectionInfos.GroupBy(c => new { c.TestID}).Select(c => c.First()).ToArray();
                    
                    for (int count = 0; count < sampleCollectionInfo.testSampleCollectionInfos.Length; count++)
                    {
                        if (sampleCollectionInfo.testSampleCollectionInfos[count].IsAlreadyCollected==false)
                        {
                            int TestID = sampleCollectionInfo.testSampleCollectionInfos[count].TestID;
                            ResultCount = _workflowRepo.UpdateSampleCollectionInNumericResult(TestID, sampleCollectionInfo.OrderID, UserID);
                            if (!sampleCollectionInfo.testSampleCollectionInfos[count].IsAlreadyCollected)
                            {
                                SampleCollected = SampleCollected + 1;
                            }
                            lstReagent = _workflowRepo.GetStockMovementBySampleCollection(TestID, ClinicID);
                            StoreName = _workflowRepo.GetSampleCollectionByStorename(ClinicID);//Ticket no 425


                            labReagentmapping = _labsetupRepo.GetLabReagentmappingBySeqId(TestID, ClinicID);



                            if (lstReagent.Count > 0 && lstReagent[0].qty1 > 0 && labReagentmapping[0].IsStatus == true)  // && currentStockTimes[0].PH_CUR_STOCK== 0
                            {


                                if (!string.IsNullOrWhiteSpace(lstReagent[0].ReagentName1))
                                {
                                    long Drugcode = Convert.ToInt64(lstReagent[0].ReagentName1);
                                    string Batch = _workflowRepo.GetSampleCollectionByBatchNo(Drugcode, sampleCollectionInfo.StoreName, TestID, ClinicID);
                                    if (!string.IsNullOrWhiteSpace(Batch))
                                    {
                                        currentStockTimes = _cashBillRepo.GetTimeStampByBatch(Batch, (int)Drugcode, sampleCollectionInfo.StoreName);
                                        byte[] LastTimeStamp = currentStockTimes[0].LastTimeStamp;
                                        currentStockTimes = _cashBillRepo.GetTimeStampByTimeStamp(Batch, (int)Drugcode, sampleCollectionInfo.StoreName, LastTimeStamp);
                                        if (currentStockTimes.Count > 0)
                                        {
                                        }
                                        else
                                        {
                                            currentStockTimes = _cashBillRepo.GetTimeStampByBatch(Batch, (int)Drugcode, sampleCollectionInfo.StoreName);
                                        }
                                        Isstatus = labReagentmapping[0].IsStatus;
                                        NewCurrentstock = currentStockTimes[0].PH_CUR_STOCK; // added new var 425
                                        int CurrentStock = 0;
                                        if (currentStockTimes[0].PH_CUR_STOCK >= lstReagent[0].qty1)
                                        {
                                            CurrentStock = currentStockTimes[0].PH_CUR_STOCK - (int)lstReagent[0].qty1;

                                        }
                                        else
                                        {

                                        }
                                        string Remarks = "Consumed";
                                        string Reference = sampleCollectionInfo.OrderID.ToString();
                                       

                                    }

                                }
                                if (!string.IsNullOrWhiteSpace(lstReagent[0].ReagentName2))
                                {
                                    long Drugcode = Convert.ToInt64(lstReagent[0].ReagentName2);
                                    string Batch = _workflowRepo.GetSampleCollectionByBatchNo(Drugcode, sampleCollectionInfo.StoreName, TestID, ClinicID);
                                    if (!string.IsNullOrWhiteSpace(Batch))
                                    {
                                        currentStockTimes = _cashBillRepo.GetTimeStampByBatch(Batch, (int)Drugcode, sampleCollectionInfo.StoreName);
                                        byte[] LastTimeStamp = currentStockTimes[0].LastTimeStamp;

                                        currentStockTimes = _cashBillRepo.GetTimeStampByTimeStamp(Batch, (int)Drugcode, sampleCollectionInfo.StoreName, LastTimeStamp);
                                        if (currentStockTimes.Count > 0)
                                        {
                                        }
                                        else
                                        {
                                            currentStockTimes = _cashBillRepo.GetTimeStampByBatch(Batch, (int)Drugcode, sampleCollectionInfo.StoreName);
                                        }
                                        int CurrentStock = 0;
                                        if (currentStockTimes[0].PH_CUR_STOCK >= lstReagent[0].qty2)
                                        {
                                            CurrentStock = currentStockTimes[0].PH_CUR_STOCK - (int)lstReagent[0].qty2;

                                        }
                                        else
                                        {

                                        }
                                        string Remarks = "Consumed";
                                        string Reference = sampleCollectionInfo.OrderID.ToString();

                                    
                                    }

                                }

                                if (!string.IsNullOrWhiteSpace(lstReagent[0].ReagentName3))
                                {
                                    long Drugcode = Convert.ToInt64(lstReagent[0].ReagentName3);
                                    string Batch = _workflowRepo.GetSampleCollectionByBatchNo(Drugcode, sampleCollectionInfo.StoreName, TestID, ClinicID);
                                    if (!string.IsNullOrWhiteSpace(Batch))
                                    {
                                        currentStockTimes = _cashBillRepo.GetTimeStampByBatch(Batch, (int)Drugcode, sampleCollectionInfo.StoreName);
                                        byte[] LastTimeStamp = currentStockTimes[0].LastTimeStamp;
                                        currentStockTimes = _cashBillRepo.GetTimeStampByTimeStamp(Batch, (int)Drugcode, sampleCollectionInfo.StoreName, LastTimeStamp);
                                        if (currentStockTimes.Count > 0)
                                        {
                                        }
                                        else
                                        {
                                            currentStockTimes = _cashBillRepo.GetTimeStampByBatch(Batch, (int)Drugcode, sampleCollectionInfo.StoreName);
                                        }
                                        int CurrentStock = 0;
                                        if (currentStockTimes[0].PH_CUR_STOCK >= lstReagent[0].qty3)
                                        {
                                            CurrentStock = currentStockTimes[0].PH_CUR_STOCK - (int)lstReagent[0].qty3;

                                        }
                                        else
                                        {

                                        }
                                        string Remarks = "Consumed";
                                        string Reference = sampleCollectionInfo.OrderID.ToString();
                                       
                                    }

                                }
                            }
                        }
                      
                    }
                    List<LandingScreen> lstlandingScreen = _workflowRepo.GetLandingScreenDetailsByOrderId(sampleCollectionInfo.OrderID);
                    if (lstlandingScreen.Count > 0)
                    {
                        Collect = lstlandingScreen[0].LIS_COLLECTEDSAMPLE;
                    }
                    int Pending = sampleCollectionInfo.TotalCount - sampleCollectionInfo.testSampleCollectionInfos.Length;
                    Collect = Collect + SampleCollected;
                    if (currentStockTimes.Count == 0)
                    {
                        ResultCount = _workflowRepo.UpdateSampleCollection(Pending, Collect, sampleCollectionInfo.OrderID, UserID);
                    }
                    else if (currentStockTimes[0].PH_CUR_STOCK > 0)
                    {
                        ResultCount = _workflowRepo.UpdateSampleCollection(Pending, Collect, sampleCollectionInfo.OrderID, UserID);

                    }
                    if (ResultCount > 0)
                        Result = "Save Success";
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new { Result, ReagentQtyexist = lstReagent, lstcurrentstock = NewCurrentstock, lsStatus = Isstatus, ReagentStoreName = StoreName });
        }



        [HttpPost("SaveYesorNo")]
        public JsonResult SaveYesorNo([FromBody] SampleCollectionInfo sampleCollectionInfo)
        {
            string Result = "";
            bool Isstatus = false;
            long NewCurrentstock = 0;
            long ResultCount = 0;
            int Collect = 0;
            int SampleCollected = 0;
            long HospitalID = 0;
            int UserID = 0;

            List<LabReagentMapping> labReagentmapping = new List<LabReagentMapping>();

            List<LabReagentMapping> lstReagent = new List<LabReagentMapping>();
            List<CurrentStockInfo> lstResult = new List<CurrentStockInfo>();

            List<CurrentStockTimeStamp> currentStockTimes = new List<CurrentStockTimeStamp>();
            try
            {
                HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                UserID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));
                long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));

                if (sampleCollectionInfo.testSampleCollectionInfos.Length > 0)
                {
                    sampleCollectionInfo.testSampleCollectionInfos = sampleCollectionInfo.testSampleCollectionInfos.GroupBy(c => new { c.TestID }).Select(c => c.First()).ToArray();

                    for (int count = 0; count < sampleCollectionInfo.testSampleCollectionInfos.Length; count++)
                    {
                        int TestID = sampleCollectionInfo.testSampleCollectionInfos[count].TestID;
                        ResultCount = _workflowRepo.UpdateSampleCollectionInNumericResult(TestID, sampleCollectionInfo.OrderID, UserID);

                        if (!sampleCollectionInfo.testSampleCollectionInfos[count].IsAlreadyCollected)
                        {
                            SampleCollected = SampleCollected + 1;
                        }
                        lstReagent = _workflowRepo.GetStockMovementBySampleCollection(TestID, ClinicID);


                        labReagentmapping = _labsetupRepo.GetLabReagentmappingBySeqId(TestID, ClinicID);



                        if (lstReagent.Count > 0 && lstReagent[0].qty1 > 0 && labReagentmapping[0].IsStatus == true)  // && currentStockTimes[0].PH_CUR_STOCK== 0
                        {


                            if (!string.IsNullOrWhiteSpace(lstReagent[0].ReagentName1))
                            {
                                long Drugcode = Convert.ToInt64(lstReagent[0].ReagentName1);
                                string Batch = _workflowRepo.GetSampleCollectionByBatchNo(Drugcode, sampleCollectionInfo.StoreName, TestID, ClinicID);
                                if (!string.IsNullOrWhiteSpace(Batch))
                                {
                                    currentStockTimes = _cashBillRepo.GetTimeStampByBatch(Batch, (int)Drugcode, sampleCollectionInfo.StoreName);
                                    byte[] LastTimeStamp = currentStockTimes[0].LastTimeStamp;
                                    currentStockTimes = _cashBillRepo.GetTimeStampByTimeStamp(Batch, (int)Drugcode, sampleCollectionInfo.StoreName, LastTimeStamp);
                                    if (currentStockTimes.Count > 0)
                                    {
                                    }
                                    else
                                    {
                                        currentStockTimes = _cashBillRepo.GetTimeStampByBatch(Batch, (int)Drugcode, sampleCollectionInfo.StoreName);
                                    }
                                    Isstatus = labReagentmapping[0].IsStatus;
                                    NewCurrentstock = currentStockTimes[0].PH_CUR_STOCK; // added new var 425
                                    int CurrentStock = 0;
                                    if (currentStockTimes[0].PH_CUR_STOCK >= lstReagent[0].qty1)
                                        CurrentStock = currentStockTimes[0].PH_CUR_STOCK - (int)lstReagent[0].qty1;
                                    string Remarks = "Consumed";
                                    string Reference = sampleCollectionInfo.OrderID.ToString();
                                    //if (currentStockTimes[0].PH_CUR_STOCK > 0) // comment for not to consume when use collect the sample in collect sample collection suren changess 6/22/24
                                    //{
                                    //    int CurrentstockMinus = _cashBillRepo.UpdateCurrentStockMinus(CurrentStock, sampleCollectionInfo.StoreName, Batch, (int)Drugcode, Remarks, Reference);

                                    //}
                                }


                            }
                            if (!string.IsNullOrWhiteSpace(lstReagent[0].ReagentName2))
                            {
                                long Drugcode = Convert.ToInt64(lstReagent[0].ReagentName2);
                                string Batch = _workflowRepo.GetSampleCollectionByBatchNo(Drugcode, sampleCollectionInfo.StoreName, TestID, ClinicID);
                                if (!string.IsNullOrWhiteSpace(Batch))
                                {
                                    currentStockTimes = _cashBillRepo.GetTimeStampByBatch(Batch, (int)Drugcode, sampleCollectionInfo.StoreName);
                                    byte[] LastTimeStamp = currentStockTimes[0].LastTimeStamp;

                                    currentStockTimes = _cashBillRepo.GetTimeStampByTimeStamp(Batch, (int)Drugcode, sampleCollectionInfo.StoreName, LastTimeStamp);
                                    if (currentStockTimes.Count > 0)
                                    {
                                    }
                                    else
                                    {
                                        currentStockTimes = _cashBillRepo.GetTimeStampByBatch(Batch, (int)Drugcode, sampleCollectionInfo.StoreName);
                                    }
                                    int CurrentStock = 0;
                                    if (currentStockTimes[0].PH_CUR_STOCK >= lstReagent[0].qty2)
                                        CurrentStock = currentStockTimes[0].PH_CUR_STOCK - (int)lstReagent[0].qty2;
                                    string Remarks = "Consumed";
                                    string Reference = sampleCollectionInfo.OrderID.ToString();

                                    if (currentStockTimes.Count > 0)
                                    {
                                        int CurrentstockMinus = _cashBillRepo.UpdateCurrentStockMinus(CurrentStock, sampleCollectionInfo.StoreName, Batch, (int)Drugcode, Remarks, Reference);

                                    }
                                }
                            }


                            if (!string.IsNullOrWhiteSpace(lstReagent[0].ReagentName3))
                            {
                                long Drugcode = Convert.ToInt64(lstReagent[0].ReagentName3);


                                string Batch = _workflowRepo.GetSampleCollectionByBatchNo(Drugcode, sampleCollectionInfo.StoreName, TestID, ClinicID);
                                if (!string.IsNullOrWhiteSpace(Batch))
                                {
                                    currentStockTimes = _cashBillRepo.GetTimeStampByBatch(Batch, (int)Drugcode, sampleCollectionInfo.StoreName);
                                    byte[] LastTimeStamp = currentStockTimes[0].LastTimeStamp;
                                    currentStockTimes = _cashBillRepo.GetTimeStampByTimeStamp(Batch, (int)Drugcode, sampleCollectionInfo.StoreName, LastTimeStamp);
                                    if (currentStockTimes.Count > 0)
                                    {
                                    }
                                    else
                                    {
                                        currentStockTimes = _cashBillRepo.GetTimeStampByBatch(Batch, (int)Drugcode, sampleCollectionInfo.StoreName);
                                    }
                                    int CurrentStock = 0;
                                    if (currentStockTimes[0].PH_CUR_STOCK >= lstReagent[0].qty3)
                                        CurrentStock = currentStockTimes[0].PH_CUR_STOCK - (int)lstReagent[0].qty3;
                                    string Remarks = "Consumed";
                                    string Reference = sampleCollectionInfo.OrderID.ToString();
                                    if (currentStockTimes.Count > 0) ;
                                    {
                                        int CurrentstockMinus = _cashBillRepo.UpdateCurrentStockMinus(CurrentStock, sampleCollectionInfo.StoreName, Batch, (int)Drugcode, Remarks, Reference);

                                    }
                                }

                            }
                        }
                    }
                    List<LandingScreen> lstlandingScreen = _workflowRepo.GetLandingScreenDetailsByOrderId(sampleCollectionInfo.OrderID);
                    if (lstlandingScreen.Count > 0)
                    {
                        Collect = lstlandingScreen[0].LIS_COLLECTEDSAMPLE;
                    }
                    int Pending = sampleCollectionInfo.TotalCount - sampleCollectionInfo.testSampleCollectionInfos.Length;
                    Collect = Collect + SampleCollected;

                    ResultCount = _workflowRepo.UpdateSampleCollection(Pending, Collect, sampleCollectionInfo.OrderID, UserID);

                    if (ResultCount > 0)
                        Result = "Save Success";

                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new { Result, ReagentQtyexist = lstReagent, lstcurrentstock = NewCurrentstock, lsStatus = Isstatus });

            // return Json(new { Result, ReagentQtyexist = lstReagent,  lstcurrentstock = currentStockTimes });
            //return Json(Result);
            //return Json(Result, new { ReagentQtyexist = lstReagent, lstcurrentstock = currentStockTimes });
            // return Json(new { Result , ReagentQtyexist = lstReagent, HospitalValue = HospitalID });
        }



        [HttpPost("SaveBeforeSampleCollection")]
        public JsonResult SaveBeforeSampleCollection([FromBody] SampleCollectionInfo sampleCollectionInfo)  // suren add for 425 reagent labworkflow flow
        {
            string Result = "";
            bool Isstatus = false;
            long NewCurrentstock = 0;
            long Isactive = 0;
            long ISpurchased = 0;
            bool IScurrentstocklessthanReagentQty=false;
            long ResultCount = 0;
            int Collect = 0;
            int SampleCollected = 0;
            long HospitalID = 0;
            int UserID = 0;
            string StoreName = "";

            List<LabReagentMapping> labReagentmapping = new List<LabReagentMapping>();
            List<SampleCollectionInfo> lstsample = new List<SampleCollectionInfo>();
            List<LabReagentMapping> lstReagent = new List<LabReagentMapping>();
            List<CurrentStockInfo> lstResult = new List<CurrentStockInfo>();

            List<CurrentStockTimeStamp> currentStockTimes = new List<CurrentStockTimeStamp>();
            try
            {
                HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                UserID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));
                long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));

                if (sampleCollectionInfo.testSampleCollectionInfos.Length > 0)
                {
                    sampleCollectionInfo.testSampleCollectionInfos = sampleCollectionInfo.testSampleCollectionInfos.GroupBy(c => new { c.TestID }).Select(c => c.First()).ToArray();

                    for (int count = 0; count < sampleCollectionInfo.testSampleCollectionInfos.Length; count++)
                    {
                        if (sampleCollectionInfo.testSampleCollectionInfos[count].IsAlreadyCollected==false)
                        {

                            int TestID = sampleCollectionInfo.testSampleCollectionInfos[count].TestID;
                         


                            lstReagent = _workflowRepo.GetStockMovementBySampleCollection(TestID, ClinicID);
                            StoreName = _workflowRepo.GetSampleCollectionByStorename(ClinicID);//Ticket no 425


                            labReagentmapping = _labsetupRepo.GetLabReagentmappingBySeqId(TestID, ClinicID);

                            Isactive = labReagentmapping.Count;



                            if (lstReagent.Count > 0 && lstReagent[0].qty1 > 0 && labReagentmapping[0].IsStatus == true)  // && currentStockTimes[0].PH_CUR_STOCK== 0
                            {


                                if (!string.IsNullOrWhiteSpace(lstReagent[0].ReagentName1))
                                {
                                    long Drugcode = Convert.ToInt64(lstReagent[0].ReagentName1);
                                    string Batch = _workflowRepo.GetSampleCollectionByBatchNo(Drugcode, sampleCollectionInfo.StoreName, TestID, ClinicID);
                                    if (!string.IsNullOrWhiteSpace(Batch))
                                    {
                                        currentStockTimes = _cashBillRepo.GetTimeStampByBatch(Batch, (int)Drugcode, sampleCollectionInfo.StoreName);
                                        byte[] LastTimeStamp = currentStockTimes[0].LastTimeStamp;
                                        currentStockTimes = _cashBillRepo.GetTimeStampByTimeStamp(Batch, (int)Drugcode, sampleCollectionInfo.StoreName, LastTimeStamp);
                                        if (currentStockTimes.Count > 0)
                                        {
                                        }
                                        else
                                        {
                                            currentStockTimes = _cashBillRepo.GetTimeStampByBatch(Batch, (int)Drugcode, sampleCollectionInfo.StoreName);
                                        }
                                        Isstatus = labReagentmapping[0].IsStatus;
                                        ISpurchased = currentStockTimes.Count;
                                        NewCurrentstock = currentStockTimes[0].PH_CUR_STOCK; // added new var 425
                                        int CurrentStock = 0;
                                        if (currentStockTimes[0].PH_CUR_STOCK >= lstReagent[0].qty1)
                                        {
                                            CurrentStock = currentStockTimes[0].PH_CUR_STOCK - (int)lstReagent[0].qty1;

                                        }
                                        else
                                        {


                                            if (currentStockTimes[0].PH_CUR_STOCK < lstReagent[0].qty1) ;
                                            {
                                                IScurrentstocklessthanReagentQty = true;
                                            }

                                        }
                                        string Remarks = "Consumed";
                                        string Reference = sampleCollectionInfo.OrderID.ToString();

                                    }
                                    else
                                    {
                                        ISpurchased = 0;
                                        Isstatus = labReagentmapping[0].IsStatus;


                                    }


                                }
                                if (!string.IsNullOrWhiteSpace(lstReagent[0].ReagentName2))
                                {
                                    long Drugcode = Convert.ToInt64(lstReagent[0].ReagentName2);
                                    string Batch = _workflowRepo.GetSampleCollectionByBatchNo(Drugcode, sampleCollectionInfo.StoreName, TestID, ClinicID);

                                    if (!string.IsNullOrWhiteSpace(Batch))
                                    {
                                        currentStockTimes = _cashBillRepo.GetTimeStampByBatch(Batch, (int)Drugcode, sampleCollectionInfo.StoreName);
                                        byte[] LastTimeStamp = currentStockTimes[0].LastTimeStamp;

                                        currentStockTimes = _cashBillRepo.GetTimeStampByTimeStamp(Batch, (int)Drugcode, sampleCollectionInfo.StoreName, LastTimeStamp);
                                        if (currentStockTimes.Count > 0)
                                        {
                                        }
                                        else
                                        {
                                            currentStockTimes = _cashBillRepo.GetTimeStampByBatch(Batch, (int)Drugcode, sampleCollectionInfo.StoreName);
                                        }
                                        Isstatus = labReagentmapping[0].IsStatus;
                                        ISpurchased = currentStockTimes.Count;
                                        NewCurrentstock = currentStockTimes[0].PH_CUR_STOCK;
                                        int CurrentStock = 0;
                                        if (currentStockTimes[0].PH_CUR_STOCK >= lstReagent[0].qty2)
                                        {
                                            CurrentStock = currentStockTimes[0].PH_CUR_STOCK - (int)lstReagent[0].qty2;

                                        }
                                        else
                                        {
                                            if (currentStockTimes[0].PH_CUR_STOCK < lstReagent[0].qty2) ;
                                            {
                                                IScurrentstocklessthanReagentQty = true;
                                            }
                                        }
                                        string Remarks = "Consumed";
                                        string Reference = sampleCollectionInfo.OrderID.ToString();
                                    }
                                    else
                                    {
                                        ISpurchased = 0;
                                        Isstatus = labReagentmapping[0].IsStatus;

                                    }



                                }

                                if (!string.IsNullOrWhiteSpace(lstReagent[0].ReagentName3))
                                {
                                    long Drugcode = Convert.ToInt64(lstReagent[0].ReagentName3);


                                    string Batch = _workflowRepo.GetSampleCollectionByBatchNo(Drugcode, sampleCollectionInfo.StoreName, TestID, ClinicID);
                                    if (!string.IsNullOrWhiteSpace(Batch))
                                    {
                                        currentStockTimes = _cashBillRepo.GetTimeStampByBatch(Batch, (int)Drugcode, sampleCollectionInfo.StoreName);
                                        byte[] LastTimeStamp = currentStockTimes[0].LastTimeStamp;
                                        currentStockTimes = _cashBillRepo.GetTimeStampByTimeStamp(Batch, (int)Drugcode, sampleCollectionInfo.StoreName, LastTimeStamp);
                                        if (currentStockTimes.Count > 0)
                                        {
                                        }
                                        else
                                        {
                                            currentStockTimes = _cashBillRepo.GetTimeStampByBatch(Batch, (int)Drugcode, sampleCollectionInfo.StoreName);
                                        }
                                        Isstatus = labReagentmapping[0].IsStatus;
                                        ISpurchased = currentStockTimes.Count;
                                        NewCurrentstock = currentStockTimes[0].PH_CUR_STOCK;
                                        int CurrentStock = 0;
                                        if (currentStockTimes[0].PH_CUR_STOCK >= lstReagent[0].qty3)
                                        {
                                            CurrentStock = currentStockTimes[0].PH_CUR_STOCK - (int)lstReagent[0].qty3;

                                        }
                                        else
                                        {
                                            if (currentStockTimes[0].PH_CUR_STOCK < lstReagent[0].qty3) ;
                                            {
                                                IScurrentstocklessthanReagentQty = true;
                                            }
                                        }
                                        string Remarks = "Consumed";
                                        string Reference = sampleCollectionInfo.OrderID.ToString();
                                    }
                                    else
                                    {
                                        ISpurchased = 0;
                                        Isstatus = labReagentmapping[0].IsStatus;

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
            return Json(new { Result, ReagentQtyexist = lstReagent, lstcurrentstock = NewCurrentstock, lsStatus = Isstatus, ReagentStoreName = StoreName, Islabreagentcreated = Isactive, ISpurchased = ISpurchased ,IsQtyless= IScurrentstocklessthanReagentQty });
        }


        public int DrugMinus(string Batch, int DrugCode, string Storename, int Qty, long OrderID)
        {
            int Result = 0;
            List<CurrentStockTimeStamp> currentStockTimes = _cashBillRepo.GetTimeStampByBatch(Batch, DrugCode, Storename);
            byte[] LastTimeStamp = currentStockTimes[0].LastTimeStamp;
            currentStockTimes = _cashBillRepo.GetTimeStampByTimeStamp(Batch, DrugCode, Storename, LastTimeStamp);
            if (currentStockTimes.Count > 0)
            {
            }
            else
            {
                currentStockTimes = _cashBillRepo.GetTimeStampByBatch(Batch, DrugCode, Storename);
            }
            int CurrentStock = 0;
            if (currentStockTimes[0].PH_CUR_STOCK >= Qty)
                CurrentStock = currentStockTimes[0].PH_CUR_STOCK - Qty;
            string Remarks = "Sample Collection";
            string Reference = OrderID.ToString();
            Result = _cashBillRepo.UpdateCurrentStockMinus(CurrentStock, Storename, Batch, DrugCode, Remarks, Reference);

            return Result;
        }

        [HttpPost("SaveRadiologySampleCollection")]
        public JsonResult SaveRadiologySampleCollection([FromBody] SampleCollectionInfo sampleCollectionInfo)
        {
            string Result = "";
            long ResultCount = 0;
            int Collect = 0;
            int SampleCollected = 0;
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            int UserID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));
            try
            {
                if (sampleCollectionInfo.testSampleCollectionInfos.Length > 0)
                {
                    for (int count = 0; count < sampleCollectionInfo.testSampleCollectionInfos.Length; count++)
                    {
                        int TestID = sampleCollectionInfo.testSampleCollectionInfos[count].TestID;
                        ResultCount = _workflowRepo.UpdateRadiologySampleCollectionInNumericResult(TestID, sampleCollectionInfo.OrderID, UserID);
                        if (!sampleCollectionInfo.testSampleCollectionInfos[count].IsAlreadyCollected)
                        {
                            SampleCollected = SampleCollected + 1;
                        }
                    }
                    List<LandingScreen> lstlandingScreen = _workflowRepo.GetRadiologyLandingScreenDetailsByOrderId(sampleCollectionInfo.OrderID);
                    if (lstlandingScreen.Count > 0)
                    {
                        Collect = lstlandingScreen[0].LIS_COLLECTEDSAMPLE;
                    }
                    int Pending = sampleCollectionInfo.TotalCount - sampleCollectionInfo.testSampleCollectionInfos.Length;
                    Collect = Collect + SampleCollected;
                    ResultCount = _workflowRepo.UpdateRadiologySampleCollection(Pending, Collect, sampleCollectionInfo.OrderID, UserID);
                    if (ResultCount > 0)
                        Result = "Save Success";
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(Result);
        }
        [HttpGet("SearchMethodByText")]
        public JsonResult SearchMethodByText(string FreeText)
        {
            List<string> lstResult = new List<string>();
            long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            try
            {
                lstResult = _workflowRepo.SearchMethodByText(FreeText, Hospitalid);
            }
            catch (Exception)
            {
            }
            return Json(lstResult);
        }
        #region ABdullah   
        [HttpPost("createemailreporfortuser")]
        public IActionResult createemailreporfortuser(Patient[] EmailList, Patient[] DocumentList, long OrderID, string VisitID, string Paragraph)
        {
            string PDFPath = "";
            List<Patient> lstPatient = new List<Patient>();
            List<HospitalMaster> lst = new List<HospitalMaster>();
            List<ClinicMaster> Cliniclst = new List<ClinicMaster>();

            try
            {
                List<Config> licenceconfig = _licenceRepo.GetConfigDetails();
                string Email = Encrypt_Decrypt.Decrypt(licenceconfig[0].LicenceToEmail.ToString());
                string sendmail = Encrypt_Decrypt.Decrypt(licenceconfig[0].LicenceFromEmail.ToString());
                string Password = Encrypt_Decrypt.Decrypt(licenceconfig[0].LicenceFromPwd.ToString());
                string urlpath = _configuration.GetSection("ConnectionStrings").GetSection("PdfReportPath").Value;
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                long Clincid = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
                lst = _hospitalRepo.GetHospitalDetails(Hospitalid);
                string Paths = "\\wwwroot\\Files\\";
                var filesPath = _env.ContentRootPath + Paths;
                //if (!Directory.Exists(urlpath))
                //{
                //    Directory.CreateDirectory(urlpath);
                //}
                //string CREATEDDTTM = DateTime.Now.ToString("yyyyMMddHHmmss");

                //Directory.GetFiles(System.Web.HttpContext.Server.(PhysicalPath));
                //Path.Combine(webRootPath, "CSS");
                string html = "";
                StringBuilder sb = new StringBuilder();
                sb.Append(@"<html>
                                    <head><meta name='viewport' content='width = device - width' />
                                    <style>
                        a {
                            color: black;
                            text-decoration: none;
                        }

                            a:hover {
                                cursor: inherit;
                            }

                        #main-report {
                            width: 100%;
                        }

                        table {
                            color: #333;
                            font-family: Helvetica, Arial, sans-serif;
                            width: 940px;
                            border-collapse: collapse;
                            border-spacing: 0;
                        }

                        td, th {
                            border: 1px solid transparent; /* No more visible border */
                            height: 25px;
                            font-size: 14px;
                        }

                        th {
                            /*background: #DFDFDF;*/ /* Darken header a bit */
                            font-weight: bold;
                        }

                        td {
                            /*background: #FAFAFA;*/
            
                        }
                        /* Cells in even rows (2,4,6...) are one color */
                        /*tr:nth-child(even) td {
                            background: #F1F1F1;
                        }*/
                        /* Cells in odd rows (1,3,5...) are another (excludes header cells)  */
                        /*tr:nth-child(odd) td {
                            background: #FEFEFE;
                        }*/

                        table, tr, td, th, tbody, thead, tfoot {
                            page-break-inside: avoid !important;
                        }
                    </style></head><body>");
                html += sb.ToString();
                html += HttpContext.Session.GetString("html");
                html += "</body>";
                html += "</html>";
                //string PdfPath = "";
                //string pdfName = "LabReport";
                //PdfPath = urlpath; //_patientRepo.GetPdfPath();
                //PdfPath = PdfPath + pdfName + CREATEDDTTM + ".pdf";
                var globalSettings = new GlobalSettings
                {
                    ColorMode = DinkToPdf.ColorMode.Color,
                    Orientation = Orientation.Portrait,
                    PaperSize = PaperKind.A4,
                    Margins = new MarginSettings { Top = 10, Right = 12, Left = 12 }
                    //Out = PdfPath  //USE THIS PROPERTY TO SAVE PDF TO A PROVIDED LOCATION
                };
                //string Html = TemplateGenerator.GetHTMLString(lstResult, lstTestInfo, lstMaster, lstCombo, lstHospital, lstPatient, lstResultInfo, lstnumericResults);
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
                var pdfBytes = _converter.Convert(pdf);

                lstPatient = _workflowRepo.GetPatientDetailsByOrderID(OrderID, VisitID);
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
                //string[] paths = [] ;
                string[] paths;




                if (EmailList.Length > 0)
                {
                    paths = new string[DocumentList.Length];
                    string Document = "";
                    for (int E = 0; E < EmailList.Length; E++)
                    {
                        PatSeqID = EmailList[E].PatSeqID;

                        FirstName = EmailList[E].FirstName;
                        PatientEmail = EmailList[E].Email;
                        Document = EmailList[E].DocumentAddress;
                        if (PatSeqID > 0)
                        {
                            Cliniclst = _workflowRepo.GetClinicDetailsByClinicId(PatSeqID);
                            ClinicMail = Cliniclst[0].EmailAddress;
                            ClinicPassword = Encrypt_Decrypt.Decrypt(Cliniclst[0].EmailPassword);
                        }

                        if (EmailList[E].PatientType == "Patient")
                        {
                            if (PatSeqID > 0)
                                _patientRepo.UpdatePatientEmailId(PatSeqID, PatientEmail);

                            EmailTitle = "LabReportEmail";
                            List<EmailMaster> emailMaster = _licenceRepo.GetEmailByTitle(EmailTitle);
                            emailSubject = emailMaster[0].EmailSubject;
                            string content = emailMaster[0].EmailBody;
                            content = content.Replace("&lt;Title&gt;", Title);
                            content = content.Replace("&lt;Name of the Primary User&gt;", FirstName);
                            content = content.Replace("&lt;LabName&gt;", lst[0].HospitalName);
                            linksmp = content;
                        }
                        else if (EmailList[E].PatientType == "Reffering Doctor")
                        {
                            if (PatSeqID > 0)
                                _doctorRepo.UpdateDoctorEmailId(PatSeqID, PatientEmail);

                            EmailTitle = "LabReportEmailRfDoctor";
                            List<EmailMaster> emailMaster = _licenceRepo.GetEmailByTitle(EmailTitle);
                            emailSubject = emailMaster[0].EmailSubject;
                            string content = emailMaster[0].EmailBody;
                            content = content.Replace("&lt;DrName&gt;", FirstName);
                            content = content.Replace("&lt;Title&gt;", lstPatient[0].TitleName);
                            content = content.Replace("&lt;Name&gt;", lstPatient[0].FirstName + " " + lstPatient[0].SecondName);
                            content = content.Replace("&lt;LabName&gt;", lst[0].HospitalName);
                            linksmp = content;
                        }

                        for (int i = 0; i <= DocumentList.Count() - 1; i++)
                        {
                            if (i < DocumentList.Length)
                            {
                                if (DocumentList[i].DocumentAddress == null)
                                {
                                    break;
                                }

                                var docName = DocumentList[i].DocumentAddress.Split('/')[DocumentList[i].DocumentAddress.Split('/').Length - 1];
                                //string Doc = EmailList[2].DocumentAddress;
                                //string path = Server.Map();
                                //DirectoryInfo dirInfo = new DirectoryInfo(path);
                                //FileInfo[] files = dirInfo.GetFiles();
                                paths[i] = filesPath + docName;
                            }



                        }

                        var attccc = new Attachment(new MemoryStream(pdfBytes), "labreport.pdf");
                        //var attccs = new Attachment(new MemoryStream(pdfBytes), "Document.pdf");
                        //var attachment = new Attachment(new MemoryStream(pdfBytess),"~/Files/CDF FOR PROPOSAL NO 338578313 RAFFI.pdf");
                        //string[] filePaths = Directory.GetFiles();
                        //string Paths = "\\wwwroot\\Files";
                        //var path = Path.Combine(_env.ContentRootPath, Paths);

                        //var files = Directory.EnumerateFiles("C:\\path", "*.*", SearchOption.AllDirectories).Where(s => s.EndsWith(".png") || s.EndsWith(".jpg"));
                        //string[] ImageNames = Directory.GetFiles(path);
                        //string[] ImageNames = Server.MapPath(Paths));

                        // Get the files that their extension are either pdf of xls. 
                        //var files = filePaths.Where(filePath => Path.GetExtension(filePath).Contains(".pdf")
                        //                                     || Path.GetExtension(filePath).Contains(".xls"));

                        using MailMessage mm = new MailMessage(ClinicMail, PatientEmail);
                        mm.Subject = emailSubject;
                        mm.Body = linksmp;
                        //Attachment attachment;
                        //attachment = new Attachment(PdfPath);
                        Attachment attach;
                        using (var ms = new MemoryStream(pdfBytes))
                        {
                            attach = new Attachment(ms, "application/pdf");
                            mm.Attachments.Add(attccc);
                        }
                        if (Paragraph != "" && Paragraph != null)
                        {
                            mm.Attachments.Add(attccc);

                        }


                        foreach (var file in paths)
                        {
                            var attachmentss = new Attachment(file);
                            mm.Attachments.Add(attachmentss);
                        }
                        mm.IsBodyHtml = true;
                        SmtpClient smtp = new SmtpClient();
                        //{

                        //    Host = "smtp.gmail.com",
                        //    EnableSsl = true
                        //};
                        //System.Net.NetworkCredential credentials = new System.Net.NetworkCredential
                        //{
                        //    UserName = ClinicMail,
                        //    Password = ClinicPassword
                        //};
                        smtp.Host = "email-smtp.ap-south-1.amazonaws.com";
                        smtp.Credentials = new NetworkCredential("AKIA2LB5ERBAAN7RU5OR", "BGA8t+cAkMHwyAoOB1YManCsowcb3lR5w8rcYocceXah");
                        smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                        //smtp.UseDefaultCredentials = false;
                        smtp.EnableSsl = true;
                        // smtp.Credentials = credentials;
                        smtp.Port = 25;
                        smtp.Send(mm);
                    }
                }

                return RedirectToAction("LabWorkflow", "LabWorkflow");
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new { PdfURL = PDFPath });
        }
        //public void MyMethod(Microsoft.AspNetCore.Http.HttpContext context)
        //{
        //    var host = $"{context.Request.Scheme}://{context.Request.Host}";

        //    // Other code
        //}
        //public static string MapPath(string path)
        //{
        //    return Path.Combine(
        //        (string)AppDomain.CurrentDomain.GetData("ContentRootPath"),
        //        path);
        //}
        #region GeneratePDF

        [HttpGet("GeneratePdfReport")]
        public string GeneratePdfReport(long OrderID, string VisitID)
        {
            string PDFPath = "";
            List<Patient> lstPatient = new List<Patient>();
            List<HospitalMaster> lst = new List<HospitalMaster>();

            try
            {

                List<Config> licenceconfig = _licenceRepo.GetConfigDetails();
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lst = _hospitalRepo.GetHospitalDetails(Hospitalid);

                string html = HttpContext.Session.GetString("html");
                string qrcodeimg = "";
                string PageUrl = $"{this.Request.Scheme}://{this.Request.Host}{this.Request.PathBase}";
                string QRcodeUrl = PageUrl + "/api/LabWorkflowApi/LabReport?LR=" + OrderID + "_" + VisitID;

                #region Shorten URL
                string URL;
                URL = "http://tinyurl.com/api-create.php?url=" + QRcodeUrl.ToLower();

                System.Net.HttpWebRequest objWebRequest;
                System.Net.HttpWebResponse objWebResponse;

                System.IO.StreamReader srReader;

                string strHTML;

                objWebRequest = (System.Net.HttpWebRequest)System.Net
                   .WebRequest.Create(URL);
                objWebRequest.Method = "GET";

                objWebResponse = (System.Net.HttpWebResponse)objWebRequest
                   .GetResponse();
                srReader = new System.IO.StreamReader(objWebResponse
                   .GetResponseStream());

                strHTML = srReader.ReadToEnd();

                srReader.Close();
                objWebResponse.Close();
                objWebRequest.Abort();

                #endregion
                using (MemoryStream ms = new MemoryStream())
                {
                    QRCodeGenerator qrGenerator = new QRCodeGenerator();
                    QRCodeData qrCodeData = qrGenerator.CreateQrCode(strHTML, QRCodeGenerator.ECCLevel.Q);
                    QRCode qrCode = new QRCode(qrCodeData);
                    using (Bitmap bitMap = qrCode.GetGraphic(20))
                    {
                        bitMap.Save(ms, ImageFormat.Png);
                        qrcodeimg = "data:image/png;base64," + Convert.ToBase64String(ms.ToArray());
                    }
                }

                var globalSettings = new GlobalSettings
                {
                    ColorMode = DinkToPdf.ColorMode.Color,
                    Orientation = Orientation.Portrait,
                    PaperSize = PaperKind.A4,
                    Margins = new MarginSettings { Top = 10, Right = 12, Left = 12 }
                    //Out = PdfPath  //USE THIS PROPERTY TO SAVE PDF TO A PROVIDED LOCATION
                };
                //string Html = TemplateGenerator.GetHTMLString(lstResult, lstTestInfo, lstMaster, lstCombo, lstHospital, lstPatient, lstResultInfo, lstnumericResults);
                var objectSettings = new ObjectSettings
                {
                    PagesCount = true,
                    HtmlContent = html,
                    //Page = "https://code-maze.com/", //USE THIS PROPERTY TO GENERATE PDF CONTENT FROM AN HTML PAGE
                    WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = Path.Combine(Directory.GetCurrentDirectory(), "assets", "styles.css") },
                    HeaderSettings = { FontName = "Arial,sans-serif" },
                    FooterSettings = { FontName = "Arial,sans-serif" }
                };

                var pdf = new HtmlToPdfDocument()
                {
                    GlobalSettings = globalSettings,
                    Objects = { objectSettings }

                };

                byte[] pdfBytes = _converter.Convert(pdf);


                return "data:application/pdf;base64," + Convert.ToBase64String(pdfBytes);

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return "";
        }

        [HttpGet("SendWhatsappPdfReport")]
        public string SendWhatsappPdfReport(long OrderID, string VisitID)
        {
            string PDFPath = "";
            List<Patient> lstPatient = new List<Patient>();
            List<HospitalMaster> lst = new List<HospitalMaster>();
            List<OrderHeader> lstOrdHdr = new List<OrderHeader>();
            string FileName = "";
            string PatientID = "";
            try
            {
                string HospitalName = "";
                List<Config> licenceconfig = _licenceRepo.GetConfigDetails();
                lstOrdHdr = _orderRepo.GetOrderHeaderById(OrderID);
                if (lstOrdHdr.Count > 0)
                {
                    FileName = lstOrdHdr[0].PatOrderID;
                    PatientID = lstOrdHdr[0].OrderPatID;
                }
                lstPatient = _workflowRepo.GetPatientDetailsByOrderID(OrderID, VisitID);

                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                long Clincid = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
                lst = _hospitalRepo.GetHospitalDetails(Hospitalid);
                if (lst.Count > 0)
                {
                    HospitalName = lst[0].HospitalName;
                }
                string html = HttpContext.Session.GetString("html");
                string qrcodeimg = "";
                string PageUrl = $"{this.Request.Scheme}://{this.Request.Host}{this.Request.PathBase}";
                string QRcodeUrl = PageUrl + "/api/LabWorkflowApi/LabReport?LR=" + OrderID + "_" + VisitID;

                PDFPath = PageUrl + "/Files/LabReport/";
                string uploadpath = PDFPath;
                #region Shorten URL
                string URL;
                URL = "http://tinyurl.com/api-create.php?url=" + QRcodeUrl.ToLower();

                System.Net.HttpWebRequest objWebRequest;
                System.Net.HttpWebResponse objWebResponse;

                System.IO.StreamReader srReader;

                string strHTML;

                objWebRequest = (System.Net.HttpWebRequest)System.Net
                   .WebRequest.Create(URL);
                objWebRequest.Method = "GET";

                objWebResponse = (System.Net.HttpWebResponse)objWebRequest
                   .GetResponse();
                srReader = new System.IO.StreamReader(objWebResponse
                   .GetResponseStream());

                strHTML = srReader.ReadToEnd();

                srReader.Close();
                objWebResponse.Close();
                objWebRequest.Abort();

                #endregion
                using (MemoryStream ms = new MemoryStream())
                {
                    QRCodeGenerator qrGenerator = new QRCodeGenerator();
                    QRCodeData qrCodeData = qrGenerator.CreateQrCode(strHTML, QRCodeGenerator.ECCLevel.Q);
                    QRCode qrCode = new QRCode(qrCodeData);
                    using (Bitmap bitMap = qrCode.GetGraphic(20))
                    {
                        bitMap.Save(ms, ImageFormat.Png);
                        qrcodeimg = "data:image/png;base64," + Convert.ToBase64String(ms.ToArray());
                    }
                }

                var globalSettings = new GlobalSettings
                {
                    ColorMode = DinkToPdf.ColorMode.Color,
                    Orientation = Orientation.Portrait,
                    PaperSize = PaperKind.A4,
                    Margins = new MarginSettings { Top = 10, Right = 12, Left = 12 },
                    //Out = PDFPath  //USE THIS PROPERTY TO SAVE PDF TO A PROVIDED LOCATION
                };
                //string Html = TemplateGenerator.GetHTMLString(lstResult, lstTestInfo, lstMaster, lstCombo, lstHospital, lstPatient, lstResultInfo, lstnumericResults);
                var objectSettings = new ObjectSettings
                {
                    PagesCount = true,
                    HtmlContent = html,
                    //Page = "https://code-maze.com/", //USE THIS PROPERTY TO GENERATE PDF CONTENT FROM AN HTML PAGE
                    WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = Path.Combine(Directory.GetCurrentDirectory(), "assets", "styles.css") },
                    HeaderSettings = { FontName = "Arial,sans-serif" },
                    FooterSettings = { FontName = "Arial,sans-serif" }
                };

                var pdf = new HtmlToPdfDocument()
                {
                    GlobalSettings = globalSettings,
                    Objects = { objectSettings }
                };

                byte[] pdfBytes = _converter.Convert(pdf);

                string UploadPath = _configuration.GetConnectionString("LabReportPath");
                var filePath = Path.Combine(UploadPath, "LabReport" + OrderID + ".pdf");
                _errorlog.WriteErrorLog("File Path : " + filePath);
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                    System.IO.File.WriteAllBytes(filePath, pdfBytes);
                }
                else
                {
                    System.IO.File.WriteAllBytes(filePath, pdfBytes);
                }

                #region WhatsApp Message
                List<ClinicMaster> lstClinic = new List<ClinicMaster>();
                lstClinic = _clinicRepo.GetClinicDetails(Hospitalid, Clincid);
                if (lstClinic.Count > 0)
                {
                    string countrycode = "";
                    long mobile = 0;
                    string PatientName = "";
                    if (PatientID != "")
                    {
                        if (lstPatient.Count > 0)
                        {
                            countrycode = lstPatient[0].CountryCode;
                            mobile = lstPatient[0].MobileNumber;
                            PatientName = lstPatient[0].PatientName.Trim();
                        }
                    }

                    string method = "SENDMEDIAMESSAGE";
                    int userid = lstClinic[0].WhatsApp_UserId;
                    string password = lstClinic[0].WhatsApp_Pwd;

                    //string caption = "Dear+Mr.Habib%2C+Please+find+attached+your+invoice+No++OP-242%0A-+Thanks+for+your+visit+Allied+Health+Care";

                    //op_invoice template in Gupshup
                    //string msgtext = @"Dear " + PatientName + ", Please find attached your invoice No  " + FileName + "" +
                    //    "\n- Thanks for your visit " + HospitalName; 

                    //investigation template in Gupshup
                    string msgtext = @"Dear " + PatientName + "\nPlease find attached your investigation report\n-" + HospitalName;
                    msgtext = HttpUtility.UrlEncode(msgtext);
                    string media_url = HttpUtility.UrlEncode(PDFPath + "LabReport" + OrderID + ".pdf");
                    //string media_url = HttpUtility.UrlEncode("http://151.106.6.34:2029/Files/LabReport/LabReport1425.pdf");
                    _errorlog.WriteErrorLog("Media URL : " + media_url);
                    string footer = "Please call +919444082004";
                    footer = HttpUtility.UrlEncode(footer);
                    string urlFileName = HttpUtility.UrlEncode(FileName);
                    string DefaultFileName = "Report";
                    DefaultFileName = HttpUtility.UrlEncode(DefaultFileName);
                    string apiurl = "https://media.smsgupshup.com/GatewayAPI/rest?userid=" + userid + "&password=" + password +
                    "&method=" + method + "&v=1.1&format=json&msg_type=DOCUMENT&send_to=91" + mobile +
                    "&caption=" + msgtext + "&media_url=" + media_url + "&isTemplate=true&filename=" + DefaultFileName; //+ urlFileName;
                    //&footer=" + footer + "
                    //"&media_url=http%3A%2F%2F151.106.6.34%3A2029%2FFiles%2FOP_242_Print.pdf";

                    var client = new RestClient(apiurl);
                    var request = new RestRequest(string.Empty, Method.Get);
                    request.AddHeader("cache-control", "no-cache");
                    request.AddHeader("Content-Type", "application/x-www-form-urlencoded");
                    RestResponse response = client.Execute(request);
                    var getresponse = response.Content;
                    _errorlog.WriteErrorLog(getresponse);
                    string[] smsresponse = getresponse.Split("\'");
                    //var aa = JsonConvert.DeserializeObject(getresponse);
                    string success = smsresponse[0];
                    //var ssa = aa.ToString();
                    if (success == "100 ")
                    {

                    }

                }
                #endregion


                return "Sent Successfully";

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
                return "Message Not Sent";

            }
        }

        [HttpGet("LabReport")]
        public IActionResult DownloadPDFReport(string LR)
        {
            string[] ID = LR.Split("_");
            long OrderID = Convert.ToInt64(ID[0]);
            string VisitID = ID[1];
            List<TestView> lstResult = new List<TestView>();
            List<ResultEntryInfo> lstTestInfo = new List<ResultEntryInfo>();
            List<ResultEntryInfo> lstPackageTestInfo = new List<ResultEntryInfo>();
            List<ResultEntryInfo> lstMaster = new List<ResultEntryInfo>();
            List<ComboInfo> lstCombo = new List<ComboInfo>();
            List<HospitalMaster> lstHospital = new List<HospitalMaster>();
            List<Patient> lstPatient = new List<Patient>();
            List<ResultEntryInfo> lstResultInfo = new List<ResultEntryInfo>();
            List<NumericResult> lstnumericResults = new List<NumericResult>();
            List<MachineMaster> lstMachine = new List<MachineMaster>();
            List<FeaturesInfo> lst = new List<FeaturesInfo>();
            string qrcodeimg = "";
            long HospitalID = 0;
            string DoctorSign = "";
            var imageString = "";
            var OtherimageString = "";
            long ReportUserSeqId = 0;
            string CollectedDatetime = "";
            string ReportedDatetime = "";
            string BillingDatetime = "";
            List<OrderHeader> lstOrdHdr = new List<OrderHeader>();

            try
            {
                lstOrdHdr = _orderRepo.GetOrderHeaderById(OrderID);
                if (lstOrdHdr.Count > 0)
                {
                    HospitalID = lstOrdHdr[0].HospitalID;
                }

                TimezoneUtility timezoneUtility = new TimezoneUtility();
                string Timezoneid = "India Standard Time";
                string CurrentDatetime = timezoneUtility.Gettimezone(Timezoneid);


                lstHospital = _hospitalRepo.GetHospitalDetails(HospitalID);

                if (lstHospital.Count > 0)
                {
                    if (lstHospital[0].HospitalLogo != null)
                    {
                        imageString = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(lstHospital[0].HospitalLogo));
                    }
                    if (lstHospital[0].HospitalOtherLogo != null)
                    {
                        OtherimageString = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(lstHospital[0].HospitalOtherLogo));
                    }
                    if (lstHospital[0].HospitalSeal != null)
                    {
                        lstHospital[0].HospitalSealUrl = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(lstHospital[0].HospitalSeal));
                    }
                    lstHospital[0].HospitalLogoUrl = imageString;
                    lstHospital[0].OtherLogoUrl = OtherimageString;
                }
                string PageUrl = $"{this.Request.Scheme}://{this.Request.Host}{this.Request.PathBase}";
                string QRcodeUrl = PageUrl + "/api/LabWorkflowApi/LabReport?LR=" + OrderID + "_" + VisitID;
                #region Shorten URL
                string URL;
                URL = "http://tinyurl.com/api-create.php?url=" + QRcodeUrl.ToLower();

                System.Net.HttpWebRequest objWebRequest;
                System.Net.HttpWebResponse objWebResponse;

                System.IO.StreamReader srReader;

                string strHTML;

                objWebRequest = (System.Net.HttpWebRequest)System.Net
                   .WebRequest.Create(URL);
                objWebRequest.Method = "GET";

                objWebResponse = (System.Net.HttpWebResponse)objWebRequest
                   .GetResponse();
                srReader = new System.IO.StreamReader(objWebResponse
                   .GetResponseStream());

                strHTML = srReader.ReadToEnd();

                srReader.Close();
                objWebResponse.Close();
                objWebRequest.Abort();

                #endregion
                using (MemoryStream ms = new MemoryStream())
                {
                    QRCodeGenerator qrGenerator = new QRCodeGenerator();
                    QRCodeData qrCodeData = qrGenerator.CreateQrCode(strHTML, QRCodeGenerator.ECCLevel.Q);
                    QRCode qrCode = new QRCode(qrCodeData);
                    using (Bitmap bitMap = qrCode.GetGraphic(20))
                    {
                        bitMap.Save(ms, ImageFormat.Png);
                        qrcodeimg = "data:image/png;base64," + Convert.ToBase64String(ms.ToArray());
                    }
                }

                lstResult = _workflowRepo.GetPrintTestDeatailsByOrderID(OrderID);
                lstPatient = _workflowRepo.GetPatientDetailsByOrderID(OrderID, VisitID);
                if (lstPatient.Count > 0)
                {
                    if (lstPatient[0].DoctorSignature != null)
                    {
                        DoctorSign = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(lstPatient[0].DoctorSignature));
                    }
                    lstPatient[0].DoctorSignatureUrl = DoctorSign;
                }
                string Genders = lstPatient[0].Gender;
                int AgeYear = Convert.ToInt32(lstPatient[0].AgeYear);
                int AgeMonth = Convert.ToInt32(lstPatient[0].AgeMonth);
                int AgeDays = Convert.ToInt32(lstPatient[0].AgeDay);
                for (int count = 0; count < lstResult.Count; count++)
                {
                    bool IsProfile = lstResult[count].IsProfile;
                    bool IsPackage = lstResult[count].IsPackage;
                    long TestId = lstResult[count].TestId;
                    lstResultInfo = new List<ResultEntryInfo>();
                    lstResultInfo = _workflowRepo.GetTestReults(TestId, OrderID);
                    string LIS_RESULT = null;
                    string LIS_RESULT_PARAGRAPH = null;
                    string LIS_Testcomment = "";
                    if (lstResultInfo.Count > 0)
                    {
                        LIS_RESULT = lstResultInfo[0].LIS_RESULT;
                        LIS_RESULT_PARAGRAPH = lstResultInfo[0].LIS_RESULT_PARAGRAPH;
                        LIS_Testcomment = lstResultInfo[0].LIS_Testcomment;
                    }
                    string TestName = lstResult[count].TestName;
                    string DepartmentName = lstResult[count].DepartmentName;
                    string TestProperty = lstResult[count].TestProperty;
                    string Gender = lstResult[count].Gender;
                    string TestUom = lstResult[count].TestUom;
                    int Profileid = lstResult[count].ProfileID;
                    int PackageID = lstResult[count].PackageID;
                    CollectedDatetime = lstResult[0].CollectedDatetime;
                    ReportedDatetime = lstResult[0].ReportedDatetime;
                    bool PrintFlag = lstResult[0].PrintFlag;
                    string Centerflag = lstResult[0].Centerflag;
                    int TestOrderID = lstResult[count].TestOrderId;
                    bool IsNABL = lstResult[count].IsNABL;
                    string Method = lstResult[count].Method;
                    BillingDatetime = lstResult[0].BillingDatetime;
                    string TestAliasNames = lstResult[count].TestAliasNames;
                    string ResultEnteredBy = "";
                    string VerifiedBy = "";
                    string ResultEnteredBySign = "";
                    string VerifiedBySign = "";
                    if (lstResult[0].RESULTENTEREDBY != "" && lstResult[0].RESULTENTEREDBY != "0")
                    {
                        long Userseqid = Convert.ToInt64(lstResult[0].RESULTENTEREDBY);
                        ReportUserSeqId = Userseqid;
                        List<Login> logins = new List<Login>();
                        logins = _loginRepo.GetUserDetailsByID(Userseqid, CurrentDatetime);
                        ResultEnteredBy = Encrypt_Decrypt.Decrypt(logins[0].UserName);
                        if (logins[0].Signature != null)
                        {
                            ResultEnteredBySign = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(logins[0].Signature));
                        }
                    }
                    if (lstResult[0].LIS_VERIFYBY != "" && lstResult[0].LIS_VERIFYBY != "0")
                    {
                        long Userseqid = Convert.ToInt64(lstResult[0].LIS_VERIFYBY);
                        ReportUserSeqId = Userseqid;
                        List<Login> logins = new List<Login>();
                        logins = _loginRepo.GetUserDetailsByID(Userseqid, CurrentDatetime);
                        VerifiedBy = Encrypt_Decrypt.Decrypt(logins[0].UserName);
                        if (logins[0].Signature != null)
                        {
                            VerifiedBySign = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(logins[0].Signature));
                        }
                    }
                    if (IsProfile)
                    {
                        List<ResultEntryInfo> entryInfos = new List<ResultEntryInfo>();
                        List<long> lstcheckresult = new List<long>();
                        entryInfos = _workflowRepo.GetPrintTestByProfileID(Profileid, OrderID.ToString(), HospitalID);
                        if (entryInfos.Count > 0)
                        {
                            for (int i = 0; i < entryInfos.Count; i++)
                            {
                                lstResultInfo = new List<ResultEntryInfo>();
                                long TestID = entryInfos[i].TestId;
                                //TestOrderID = (int)entryInfos[i].TestOrderId;
                                string Sex = entryInfos[i].Gender;
                                TestProperty = entryInfos[i].TestProperty;
                                Method = entryInfos[i].Method;
                                lstResultInfo = _workflowRepo.GetTestReults(TestID, OrderID);
                                List<ComboInfo> lstComboAddProfile = _labsetupRepo.GetComboMasterByTestid(TestID, HospitalID);
                                if (lstComboAddProfile.Count > 0)
                                    lstCombo.AddRange(lstComboAddProfile);
                                string LIS_RESULTS = null;
                                string LIS_RESULT_PARAGRAPHS = null;
                                string TestComments = "";
                                if (lstResultInfo.Count > 0)
                                {
                                    LIS_RESULTS = lstResultInfo[0].LIS_RESULT;
                                    LIS_RESULT_PARAGRAPHS = lstResultInfo[0].LIS_RESULT_PARAGRAPH;

                                    entryInfos[i].LIS_RESULT = LIS_RESULTS;
                                    entryInfos[i].LIS_RESULT_PARAGRAPH = LIS_RESULT_PARAGRAPHS;
                                    entryInfos[i].LIS_Testcomment = lstResultInfo[0].LIS_Testcomment;
                                    TestComments = lstResultInfo[0].LIS_Testcomment;
                                    LIS_RESULT_PARAGRAPH = LIS_RESULT_PARAGRAPHS;
                                }
                                if (LIS_RESULTS == null || LIS_RESULTS == "")
                                {
                                    if (LIS_RESULT_PARAGRAPHS == null || LIS_RESULT_PARAGRAPHS == "")
                                    {
                                        lstcheckresult.Add(TestID);
                                    }
                                }
                                List<ReferenceValueMappings> referenceValues = _workflowRepo.GetRefRangeByTestId(TestID, Genders, Method);
                                List<RefMinMaxInfo> refMinMaxInfos = GetResult(referenceValues, AgeYear, AgeMonth, AgeDays, Genders);
                                if (refMinMaxInfos.Count > 0)
                                {
                                    if (refMinMaxInfos[0].IsLowerComments == "True")
                                    {
                                        if (TestProperty == "Paragraph" || TestProperty == "Text" || TestProperty == "Combo" || TestProperty == "Present/Absent" || TestProperty == "Yes / No")
                                        {
                                            entryInfos[i].ResultValue = refMinMaxInfos[0].LowerComments;
                                        }
                                        else
                                        {
                                            if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue) && !string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                                                entryInfos[i].ResultValue = refMinMaxInfos[0].MinValue + " - " + refMinMaxInfos[0].MaxValue;
                                            else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue))
                                                entryInfos[i].ResultValue = refMinMaxInfos[0].MinCondition + refMinMaxInfos[0].MinValue;
                                            else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                                                entryInfos[i].ResultValue = refMinMaxInfos[0].Maxcondition + refMinMaxInfos[0].MaxValue;
                                        }

                                    }
                                    else if (refMinMaxInfos[0].IsLowerComments == "False" && (TestProperty == "Paragraph" || TestProperty == "Text" || TestProperty == "Combo" || TestProperty == "Present/Absent" || TestProperty == "Yes / No"))
                                    {
                                        entryInfos[i].ResultValue = "";
                                    }
                                    else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue) && !string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                                        entryInfos[i].ResultValue = refMinMaxInfos[0].MinValue + " - " + refMinMaxInfos[0].MaxValue;
                                    else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue))
                                        entryInfos[i].ResultValue = refMinMaxInfos[0].MinCondition + refMinMaxInfos[0].MinValue;
                                    else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                                        entryInfos[i].ResultValue = refMinMaxInfos[0].Maxcondition + refMinMaxInfos[0].MaxValue;
                                    else
                                        entryInfos[i].ResultValue = "";

                                    //entryInfos[i].ResultValue = refMinMaxInfos[0].MinValue + " - " + refMinMaxInfos[0].MaxValue;
                                    entryInfos[i].Comments = refMinMaxInfos[0].Comments;
                                    entryInfos[i].MinValue = refMinMaxInfos[0].MinValue;
                                    entryInfos[i].MaxValue = refMinMaxInfos[0].MaxValue;
                                    entryInfos[i].IsLowerComments = refMinMaxInfos[0].IsLowerComments;
                                    entryInfos[i].LowerComments = refMinMaxInfos[0].LowerComments;
                                    entryInfos[i].RefComments = refMinMaxInfos[0].RefComments;
                                }
                                else
                                {
                                    entryInfos[i].ResultValue = "";
                                    entryInfos[i].Comments = "";
                                    entryInfos[i].MinValue = "";
                                    entryInfos[i].MaxValue = "";
                                    entryInfos[i].IsLowerComments = "";
                                    entryInfos[i].LowerComments = "";
                                }
                            }
                        }
                        if (lstcheckresult.Count > 0)
                        {
                            for (int z = 0; z < lstcheckresult.Count; z++)
                            {
                                entryInfos.RemoveAll(r => r.TestId == lstcheckresult[z]);
                            }
                        }
                        // Adding Profile name when profile tests are not empty
                        if (entryInfos.Count > 0)
                        {
                            ResultEntryInfo resultEntryInfo = new ResultEntryInfo();
                            resultEntryInfo.LIS_ProfileID = Profileid;
                            resultEntryInfo.TestId = TestId;
                            resultEntryInfo.TestName = TestName;
                            resultEntryInfo.TestProperty = TestProperty;
                            resultEntryInfo.DepartmentName = DepartmentName;
                            resultEntryInfo.IsProfile = IsProfile;
                            resultEntryInfo.LIS_RESULT = LIS_RESULT;
                            resultEntryInfo.LIS_RESULT_PARAGRAPH = LIS_RESULT_PARAGRAPH;
                            resultEntryInfo.TestUom = TestUom;
                            resultEntryInfo.CollectedDatetime = CollectedDatetime;
                            resultEntryInfo.ReportedDatetime = ReportedDatetime;
                            resultEntryInfo.PrintFlag = PrintFlag;
                            resultEntryInfo.Centerflag = Centerflag;
                            resultEntryInfo.TestOrderId = TestOrderID;
                            resultEntryInfo.RESULTENTEREDBY = ResultEnteredBy;
                            resultEntryInfo.RESULTENTEREDBY_Sign = ResultEnteredBySign;
                            resultEntryInfo.LIS_VERIFYBY = VerifiedBy;
                            resultEntryInfo.LIS_VERIFYBY_Sign = VerifiedBySign;
                            resultEntryInfo.IsNABL = IsNABL;
                            resultEntryInfo.Method = Method;
                            resultEntryInfo.BillingDatetime = BillingDatetime;
                            resultEntryInfo.LIS_Testcomment = LIS_Testcomment;
                            resultEntryInfo.TestAliasNames = TestAliasNames;
                            List<ComboInfo> lstComboAdd = _labsetupRepo.GetComboMasterByTestid(TestId, HospitalID);
                            if (lstComboAdd.Count > 0)
                                lstCombo.AddRange(lstComboAdd);
                            List<ReferenceValueMappings> referenceValues = _workflowRepo.GetRefRangeByTestId(TestId, Genders, Method);
                            List<RefMinMaxInfo> refMinMaxInfos = GetResult(referenceValues, AgeYear, AgeMonth, AgeDays, Genders);
                            if (refMinMaxInfos.Count > 0)
                            {
                                resultEntryInfo.ResultValue = refMinMaxInfos[0].MinValue + " - " + refMinMaxInfos[0].MaxValue;
                                resultEntryInfo.Comments = refMinMaxInfos[0].Comments;
                                resultEntryInfo.MinValue = refMinMaxInfos[0].MinValue;
                                resultEntryInfo.MaxValue = refMinMaxInfos[0].MaxValue;
                                resultEntryInfo.IsLowerComments = refMinMaxInfos[0].IsLowerComments;
                                resultEntryInfo.LowerComments = refMinMaxInfos[0].LowerComments;
                                resultEntryInfo.RefComments = refMinMaxInfos[0].RefComments;
                            }
                            else
                            {
                                resultEntryInfo.ResultValue = "";
                                resultEntryInfo.Comments = "";
                                resultEntryInfo.MinValue = "";
                                resultEntryInfo.MaxValue = "";
                                resultEntryInfo.IsLowerComments = "";
                                resultEntryInfo.LowerComments = "";
                                resultEntryInfo.RefComments = "";
                            }
                            lstMaster.Add(resultEntryInfo);
                        }
                        lstTestInfo.AddRange(entryInfos);
                    }
                    else if (IsPackage)
                    {
                        List<ResultEntryInfo> entryInfos = new List<ResultEntryInfo>();
                        List<long> lstcheckresult = new List<long>();
                        entryInfos = _workflowRepo.GetPrintTestByPackageID(PackageID, OrderID.ToString(), HospitalID);
                        if (entryInfos.Count > 0)
                        {
                            for (int i = 0; i < entryInfos.Count; i++)
                            {
                                string LIS_RESULTS = null;
                                string LIS_RESULT_PARAGRAPHS = null;
                                lstResultInfo = new List<ResultEntryInfo>();
                                Profileid = entryInfos[i].LIS_ProfileID;
                                long TestID = entryInfos[i].TestId;
                                TestOrderID = (int)entryInfos[i].TestOrderId;
                                string Sex = entryInfos[i].Gender;
                                TestProperty = entryInfos[i].TestProperty;
                                Method = entryInfos[i].Method;
                                if (Profileid == 0)
                                {
                                    lstResultInfo = _workflowRepo.GetTestReults(TestID, OrderID);
                                    if (lstResultInfo.Count > 0)
                                    {
                                        LIS_RESULTS = lstResultInfo[0].LIS_RESULT;
                                        LIS_RESULT_PARAGRAPHS = lstResultInfo[0].LIS_RESULT_PARAGRAPH;
                                        entryInfos[i].LIS_RESULT = LIS_RESULTS;
                                        entryInfos[i].LIS_RESULT_PARAGRAPH = LIS_RESULT_PARAGRAPHS;
                                        entryInfos[i].LIS_Testcomment = lstResultInfo[0].LIS_Testcomment;
                                        LIS_RESULT_PARAGRAPH = LIS_RESULT_PARAGRAPHS;
                                        LIS_Testcomment = lstResultInfo[0].LIS_Testcomment;
                                    }
                                }
                                else
                                {
                                    LIS_RESULTS = null;
                                    LIS_RESULT_PARAGRAPHS = null;
                                    entryInfos[i].LIS_RESULT = LIS_RESULTS;
                                    entryInfos[i].LIS_RESULT_PARAGRAPH = LIS_RESULT_PARAGRAPHS;
                                    LIS_RESULT_PARAGRAPH = LIS_RESULT_PARAGRAPHS;

                                }
                                if (Profileid == 0)
                                {
                                    if (LIS_RESULTS == null || LIS_RESULTS == "")
                                    {
                                        if (LIS_RESULT_PARAGRAPHS == null || LIS_RESULT_PARAGRAPHS == "")
                                        {
                                            lstcheckresult.Add(TestID);
                                        }
                                    }
                                }
                                bool IsPackageProfile = entryInfos[i].IsProfile;
                                int PackageProfileID = entryInfos[i].LIS_ProfileID;
                                if (IsPackageProfile)
                                {
                                    List<ResultEntryInfo> PackageentryInfos = new List<ResultEntryInfo>();
                                    PackageentryInfos = _workflowRepo.GetTestByProfileID(PackageProfileID, HospitalID);
                                    for (int j = 0; j < PackageentryInfos.Count; j++)
                                    {
                                        long ProfileTestID = PackageentryInfos[j].TestId;
                                        List<ComboInfo> lstComboAddPackageProfile = _labsetupRepo.GetComboMasterByTestid(ProfileTestID, HospitalID);
                                        if (lstComboAddPackageProfile.Count > 0)
                                            lstCombo.AddRange(lstComboAddPackageProfile);
                                    }
                                }
                                List<ReferenceValueMappings> referenceValues = _workflowRepo.GetRefRangeByTestId(TestID, Genders, Method);
                                List<RefMinMaxInfo> refMinMaxInfos = GetResult(referenceValues, AgeYear, AgeMonth, AgeDays, Genders);
                                List<ComboInfo> lstComboAddProfile = _labsetupRepo.GetComboMasterByTestid(TestID, HospitalID);
                                if (lstComboAddProfile.Count > 0)
                                    lstCombo.AddRange(lstComboAddProfile);
                                if (refMinMaxInfos.Count > 0)
                                {
                                    if (refMinMaxInfos[0].IsLowerComments == "True")
                                    {
                                        if (TestProperty == "Paragraph" || TestProperty == "Text" || TestProperty == "Combo" || TestProperty == "Present/Absent" || TestProperty == "Yes / No")
                                        {
                                            entryInfos[i].ResultValue = refMinMaxInfos[0].LowerComments;
                                        }
                                        else
                                        {
                                            if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue) && !string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                                                entryInfos[i].ResultValue = refMinMaxInfos[0].MinValue + " - " + refMinMaxInfos[0].MaxValue;
                                            else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue))
                                                entryInfos[i].ResultValue = refMinMaxInfos[0].MinCondition + refMinMaxInfos[0].MinValue;
                                            else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                                                entryInfos[i].ResultValue = refMinMaxInfos[0].Maxcondition + refMinMaxInfos[0].MaxValue;
                                        }

                                    }
                                    else if (refMinMaxInfos[0].IsLowerComments == "False" && (TestProperty == "Paragraph" || TestProperty == "Text" || TestProperty == "Combo" || TestProperty == "Present/Absent" || TestProperty == "Yes / No"))
                                    {
                                        entryInfos[i].ResultValue = "";
                                    }
                                    else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue) && !string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                                        entryInfos[i].ResultValue = refMinMaxInfos[0].MinValue + " - " + refMinMaxInfos[0].MaxValue;
                                    else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue))
                                        entryInfos[i].ResultValue = refMinMaxInfos[0].MinCondition + refMinMaxInfos[0].MinValue;
                                    else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                                        entryInfos[i].ResultValue = refMinMaxInfos[0].Maxcondition + refMinMaxInfos[0].MaxValue;
                                    else
                                        entryInfos[i].ResultValue = "";

                                    //entryInfos[i].ResultValue = refMinMaxInfos[0].MinValue + " - " + refMinMaxInfos[0].MaxValue;
                                    entryInfos[i].Comments = refMinMaxInfos[0].Comments;
                                    entryInfos[i].MinValue = refMinMaxInfos[0].MinValue;
                                    entryInfos[i].MaxValue = refMinMaxInfos[0].MaxValue;
                                    entryInfos[i].IsLowerComments = refMinMaxInfos[0].IsLowerComments;
                                    entryInfos[i].LowerComments = refMinMaxInfos[0].LowerComments;
                                    entryInfos[i].RefComments = refMinMaxInfos[0].RefComments;
                                }
                                else
                                {
                                    entryInfos[i].ResultValue = "";
                                    entryInfos[i].Comments = "";
                                    entryInfos[i].MinValue = "";
                                    entryInfos[i].MaxValue = "";
                                    entryInfos[i].IsLowerComments = "";
                                    entryInfos[i].LowerComments = "";
                                    entryInfos[i].RefComments = "";
                                }
                            }
                        }
                        if (lstcheckresult.Count > 0)
                        {
                            for (int z = 0; z < lstcheckresult.Count; z++)
                            {
                                entryInfos.RemoveAll(r => r.TestId == lstcheckresult[z]);
                            }
                        }
                        // Adding Profile name when profile tests are not empty
                        if (entryInfos.Count > 0)
                        {
                            ResultEntryInfo resultEntryInfo = new ResultEntryInfo();
                            resultEntryInfo.LIS_ProfileID = Profileid;
                            resultEntryInfo.LIS_PackageID = PackageID;
                            resultEntryInfo.TestId = TestId;
                            resultEntryInfo.TestName = TestName;
                            resultEntryInfo.TestProperty = TestProperty;
                            resultEntryInfo.DepartmentName = DepartmentName;
                            resultEntryInfo.IsProfile = IsProfile;
                            resultEntryInfo.IsPackage = IsPackage;
                            resultEntryInfo.LIS_RESULT = LIS_RESULT;
                            resultEntryInfo.LIS_RESULT_PARAGRAPH = LIS_RESULT_PARAGRAPH;
                            resultEntryInfo.TestUom = TestUom;
                            resultEntryInfo.CollectedDatetime = CollectedDatetime;
                            resultEntryInfo.ReportedDatetime = ReportedDatetime;
                            resultEntryInfo.PrintFlag = PrintFlag;
                            resultEntryInfo.Centerflag = Centerflag;
                            resultEntryInfo.TestOrderId = TestOrderID;
                            resultEntryInfo.RESULTENTEREDBY = ResultEnteredBy;
                            resultEntryInfo.LIS_VERIFYBY = VerifiedBy;
                            resultEntryInfo.RESULTENTEREDBY_Sign = ResultEnteredBySign;
                            resultEntryInfo.LIS_VERIFYBY_Sign = VerifiedBySign;
                            resultEntryInfo.IsNABL = IsNABL;
                            resultEntryInfo.Method = Method;
                            resultEntryInfo.BillingDatetime = BillingDatetime;
                            resultEntryInfo.LIS_Testcomment = LIS_Testcomment;
                            resultEntryInfo.TestAliasNames = TestAliasNames;
                            List<ComboInfo> lstComboAdd = _labsetupRepo.GetComboMasterByTestid(TestId, HospitalID);
                            if (lstComboAdd.Count > 0)
                                lstCombo.AddRange(lstComboAdd);
                            List<ReferenceValueMappings> referenceValues = _workflowRepo.GetRefRangeByTestId(TestId, Genders, Method);
                            List<RefMinMaxInfo> refMinMaxInfos = GetResult(referenceValues, AgeYear, AgeMonth, AgeDays, Genders);
                            if (refMinMaxInfos.Count > 0)
                            {
                                resultEntryInfo.ResultValue = refMinMaxInfos[0].MinValue + " - " + refMinMaxInfos[0].MaxValue;
                                resultEntryInfo.Comments = refMinMaxInfos[0].Comments;
                                resultEntryInfo.MinValue = refMinMaxInfos[0].MinValue;
                                resultEntryInfo.MaxValue = refMinMaxInfos[0].MaxValue;
                                resultEntryInfo.IsLowerComments = refMinMaxInfos[0].IsLowerComments;
                                resultEntryInfo.LowerComments = refMinMaxInfos[0].LowerComments;
                                resultEntryInfo.RefComments = refMinMaxInfos[0].RefComments;
                            }
                            else
                            {
                                resultEntryInfo.ResultValue = "";
                                resultEntryInfo.Comments = "";
                                resultEntryInfo.MinValue = "";
                                resultEntryInfo.MaxValue = "";
                                resultEntryInfo.IsLowerComments = "";
                                resultEntryInfo.LowerComments = "";
                                resultEntryInfo.RefComments = "";
                            }
                            lstMaster.Add(resultEntryInfo);
                        }
                        lstPackageTestInfo.AddRange(entryInfos);
                    }
                    else
                    {
                        if ((LIS_RESULT != null && LIS_RESULT != "") || (LIS_RESULT_PARAGRAPH != null && LIS_RESULT_PARAGRAPH != ""))
                        {
                            ResultEntryInfo resultEntryInfo = new ResultEntryInfo();
                            resultEntryInfo.LIS_ProfileID = Profileid;
                            resultEntryInfo.TestId = TestId;
                            resultEntryInfo.TestName = TestName;
                            resultEntryInfo.TestProperty = TestProperty;
                            resultEntryInfo.DepartmentName = DepartmentName;
                            resultEntryInfo.IsProfile = IsProfile;
                            resultEntryInfo.LIS_ProfileID = Profileid;
                            resultEntryInfo.LIS_RESULT = LIS_RESULT;
                            resultEntryInfo.LIS_RESULT_PARAGRAPH = LIS_RESULT_PARAGRAPH;
                            resultEntryInfo.TestUom = TestUom;
                            resultEntryInfo.CollectedDatetime = CollectedDatetime;
                            resultEntryInfo.ReportedDatetime = ReportedDatetime;
                            resultEntryInfo.PrintFlag = PrintFlag;
                            resultEntryInfo.Centerflag = Centerflag;
                            resultEntryInfo.TestOrderId = TestOrderID;
                            resultEntryInfo.RESULTENTEREDBY = ResultEnteredBy;
                            resultEntryInfo.LIS_VERIFYBY = VerifiedBy;
                            resultEntryInfo.RESULTENTEREDBY_Sign = ResultEnteredBySign;
                            resultEntryInfo.LIS_VERIFYBY_Sign = VerifiedBySign;
                            resultEntryInfo.IsNABL = IsNABL;
                            resultEntryInfo.Method = Method;
                            resultEntryInfo.IsPackage = IsPackage;
                            resultEntryInfo.BillingDatetime = BillingDatetime;
                            resultEntryInfo.LIS_Testcomment = LIS_Testcomment;
                            resultEntryInfo.TestAliasNames = TestAliasNames;
                            List<ComboInfo> lstComboAdd = _labsetupRepo.GetComboMasterByTestid(TestId, HospitalID);
                            if (lstComboAdd.Count > 0)
                                lstCombo.AddRange(lstComboAdd);
                            List<ReferenceValueMappings> referenceValues = _workflowRepo.GetRefRangeByTestId(TestId, Genders, Method);
                            List<RefMinMaxInfo> refMinMaxInfos = GetResult(referenceValues, AgeYear, AgeMonth, AgeDays, Genders);
                            if (refMinMaxInfos.Count > 0)
                            {

                                if (refMinMaxInfos[0].IsLowerComments == "True")
                                {
                                    if (TestProperty == "Paragraph" || TestProperty == "Text" || TestProperty == "Combo" || TestProperty == "Present/Absent" || TestProperty == "Yes / No")
                                    {
                                        resultEntryInfo.ResultValue = refMinMaxInfos[0].LowerComments;
                                    }
                                    else
                                    {
                                        if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue) && !string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                                            resultEntryInfo.ResultValue = refMinMaxInfos[0].MinValue + " - " + refMinMaxInfos[0].MaxValue;
                                        else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue))
                                            resultEntryInfo.ResultValue = refMinMaxInfos[0].MinCondition + refMinMaxInfos[0].MinValue;
                                        else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                                            resultEntryInfo.ResultValue = refMinMaxInfos[0].Maxcondition + refMinMaxInfos[0].MaxValue;
                                    }

                                }
                                else if (refMinMaxInfos[0].IsLowerComments == "False" && (TestProperty == "Paragraph" || TestProperty == "Text" || TestProperty == "Combo" || TestProperty == "Present/Absent" || TestProperty == "Yes / No"))
                                {
                                    resultEntryInfo.ResultValue = "";
                                }
                                else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue) && !string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                                    resultEntryInfo.ResultValue = refMinMaxInfos[0].MinValue + " - " + refMinMaxInfos[0].MaxValue;
                                else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue))
                                    resultEntryInfo.ResultValue = refMinMaxInfos[0].MinCondition + refMinMaxInfos[0].MinValue;
                                else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                                    resultEntryInfo.ResultValue = refMinMaxInfos[0].Maxcondition + refMinMaxInfos[0].MaxValue;
                                else
                                    resultEntryInfo.ResultValue = "";

                                //resultEntryInfo.ResultValue = refMinMaxInfos[0].MinValue + " - " + refMinMaxInfos[0].MaxValue;
                                resultEntryInfo.Comments = refMinMaxInfos[0].Comments;
                                resultEntryInfo.MinValue = refMinMaxInfos[0].MinValue;
                                resultEntryInfo.MaxValue = refMinMaxInfos[0].MaxValue;
                                resultEntryInfo.IsLowerComments = refMinMaxInfos[0].IsLowerComments;
                                resultEntryInfo.LowerComments = refMinMaxInfos[0].LowerComments;
                                resultEntryInfo.RefComments = refMinMaxInfos[0].RefComments;
                            }
                            else
                            {
                                resultEntryInfo.ResultValue = "";
                                resultEntryInfo.Comments = "";
                                resultEntryInfo.MinValue = "";
                                resultEntryInfo.MaxValue = "";
                                resultEntryInfo.IsLowerComments = "";
                                resultEntryInfo.LowerComments = "";
                                resultEntryInfo.RefComments = "";
                            }
                            lstMaster.Add(resultEntryInfo);
                        }
                    }
                }
                lstnumericResults = _workflowRepo.GetNumericResultByOrderID(OrderID, HospitalID);

                //// 432 // lstMaster = lstMaster.OrderBy(c => c.DepartmentName).ThenBy(n => n.TestOrderId).ToList();
                if (lstMaster.Count > 0)
                    lstMaster[0].QRCodeImg = qrcodeimg;

                lstMachine = _labsetupRepo.GetAllMachine(HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            string Html = GetHTMLString(lstResult, lstTestInfo, lstMaster, lstCombo, lstHospital, lstPatient, lstResultInfo, lstnumericResults, lstMachine, lstPackageTestInfo, ReportUserSeqId);
            //string file = "";

            var globalSettings = new GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = Orientation.Portrait,
                PaperSize = PaperKind.A4,
                Margins = new MarginSettings { Top = 10, Right = 12, Left = 12 }
                //Out = PdfPath  //USE THIS PROPERTY TO SAVE PDF TO A PROVIDED LOCATION
            };

            var objectSettings = new ObjectSettings
            {
                PagesCount = true,
                HtmlContent = Html,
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

            var file = _converter.Convert(pdf);

            return File(file, "application/pdf", OrderID + "LabReport.pdf");

        }


        #endregion
        [HttpPost("GetMailIdByOrderID")]
        public List<Patient> GetMailIdByOrderID(string PatientId, string html)
        {
            List<Patient> lstResult = new List<Patient>();
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                HttpContext.Session.SetString("html", html);
                lstResult = _workflowRepo.GetEMailIdByOrderID(PatientId, HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        [HttpGet("GetPatientDetailsByOrderId")]
        public JsonResult GetPatientDetailsByOrderId(long OrderId, string VisitId)
        {
            List<Patient> lstPatient = new List<Patient>();
            try
            {
                lstPatient = _workflowRepo.GetPatientDetailsByOrderID(OrderId, VisitId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(lstPatient);
        }
        [HttpPost("Updatedates")]
        public void Updatedates(long OrderID, string BillingDate, string BillingTime,
            string CollectionDate, string CollectionTime, string ReportedDate, string ReportedTime)
        {
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                if (BillingDate != null && BillingTime != null)
                {
                    DateTime ExDate = DateTime.Now;
                    DateTime BillingDates = GetDataformat(BillingDate, ExDate);
                    BillingDate = BillingDates.ToString("yyyy-MM-dd " + BillingTime.ToString() + ":00");
                    long UpdateBilldate = _workflowRepo.UpdateBillingDate(OrderID, BillingDate, HospitalID);
                }
                if (CollectionDate != null && CollectionTime != null)
                {
                    DateTime ExDate = DateTime.Now;
                    DateTime CollectionDates = GetDataformat(CollectionDate, ExDate);
                    CollectionDate = CollectionDates.ToString("yyyy-MM-dd " + CollectionTime.ToString() + ":00");
                    long UpdateBilldate = _workflowRepo.UpdateCollectionDate(OrderID, CollectionDate, HospitalID);
                }
                if (ReportedDate != null && ReportedTime != null)
                {
                    DateTime ExDate = DateTime.Now;
                    DateTime ReportedDates = GetDataformat(ReportedDate, ExDate);
                    ReportedDate = ReportedDates.ToString("yyyy-MM-dd " + ReportedTime.ToString() + ":00");
                    long UpdateBilldate = _workflowRepo.UpdateReportedDate(OrderID, ReportedDate, HospitalID);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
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
        #endregion


        #region LabReportPDF_HTMLDesign
        private string GetHTMLString(List<TestView> lstResult, List<ResultEntryInfo> lstTestInfo, List<ResultEntryInfo> lstMaster,
          List<ComboInfo> lstCombo, List<HospitalMaster> lstHospital, List<Patient> lstPatient,
          List<ResultEntryInfo> lstResultInfo, List<NumericResult> lstnumericResults, List<MachineMaster> lstMachine, List<ResultEntryInfo> lstPackageTestInfo, long ReportUserSeqId)
        {
            List<Login> lstLogin = new List<Login>();
            lstPackageTestInfo = lstPackageTestInfo.GroupBy(c => new { c.TestName }).Select(c => c.First()).ToList();
            List<ResultEntryInfo> lstPackInTest = lstPackageTestInfo.Where(x => x.LIS_ProfileID == 0).ToList();
            lstPackageTestInfo = lstPackageTestInfo.Where(x => x.LIS_ProfileID > 0).ToList();
            string BillNumber = _workflowRepo.GetBillNoByOrderID(lstPatient[0].OrderID);
            if (lstPackInTest.Count > 0)
                lstMaster.AddRange(lstPackInTest);
            if (lstPackageTestInfo.Count > 0)
                lstMaster.AddRange(lstPackageTestInfo);
            // 432 // lstMaster = lstMaster.OrderBy(x => x.TestOrderId).ToList();
            string VerifiName = lstMaster.Where(x => x.LIS_VERIFYBY != null).Select(x => x.LIS_VERIFYBY).First();
            string CollectedDatetime = lstMaster.Where(x => x.CollectedDatetime != null).Select(x => x.CollectedDatetime).First();
            string ReportedDatetime = lstMaster.Where(x => x.ReportedDatetime != null).Select(x => x.ReportedDatetime).First();
            string BillingDatetime = lstMaster.Where(x => x.BillingDatetime != null).Select(x => x.BillingDatetime).First();
            string QrCodeImge = lstMaster.Where(x => x.QRCodeImg != null).Select(x => x.QRCodeImg).First();
            string GroupName = lstMaster.Where(x => x.GroupName != null).Select(x => x.GroupName).First();  // suren code added.
            string html = "";

            long LineHeight = 0;
            string OldDepartmentName = "";

            string Age = "";
            decimal ProfResults = 0;
            decimal ProfMinValues = 0;
            decimal ProfMaxValues = 0;
            decimal min = 0;
            decimal max = 0;
            decimal Pmin = 0;
            decimal Pmax = 0;
            string PResults = "";
            string PMinValues = "";
            string PMaxValues = "";
            string ImageRootPath = "";
            bool IsFooterNABL = false;
            long HospitalID = 0;
            string featuresName = "";
            long RoleID = 0;
            List<FeaturesInfo> lstfeatures = new List<FeaturesInfo>();
            long Userseqid = 0;
            string UserName = "";
            try
            {

                TimezoneUtility timezoneUtility = new TimezoneUtility();
                string Timezoneid = "India Standard Time";
                string CurrentDatetime = timezoneUtility.Gettimezone(Timezoneid);
                List<Login> logins = new List<Login>();
                logins = _loginRepo.GetUserDetailsByID(ReportUserSeqId, CurrentDatetime);
                RoleID = logins[0].RoleID;
                lstfeatures = _userRoleRepo.GetAllFeaturesByRoleID(RoleID);
                ImageRootPath = $"{Directory.GetCurrentDirectory()}{@"\wwwroot\images"}";
                //long RoleID = Convert.ToInt64(HttpContext.Session.GetString("Roleid"));
                //lst = _userRoleRepo.GetAllFeaturesByRoleID(RoleID);
                for (int i = 0; i < lstfeatures.Count(); i++)
                {
                    string FeatureName = lstfeatures[i].FeatureName;

                    if (FeatureName == "Reference Range with calculations ")
                    {
                        featuresName = "Reference Range with calculations";
                        break;
                    }
                    if (FeatureName == "Reference Range Comments & Notes")
                    {
                        featuresName = "Reference Range Comments & Notes";
                        break;
                    }

                }
                if (lstHospital.Count() > 0)
                {
                    var HospitalName = lstHospital[0].HospitalName;
                    var HospitalAddress = lstHospital[0].HospitalAddress;
                    var HospitalAddress1 = lstHospital[0].HospitalAddress1;
                    var HospitalAddress2 = lstHospital[0].HospitalAddress2;
                    var City = lstHospital[0].City;
                    var HospitalMobileNo = lstHospital[0].HospitalMobileNo;
                    var HospitalLogoUrl = lstHospital[0].HospitalLogoUrl;
                    var OtherLogoUrl = lstHospital[0].OtherLogoUrl;
                    var HospitalEmail = lstHospital[0].HospitalEmail;
                    var HospitalWebsite = lstHospital[0].HospitalWebsite;
                    StringBuilder sb = new StringBuilder();
                    sb.Append(@"<html>
                                    <head><meta name='viewport' content='width = device - width' />
                                    <style>
                        a {
                            color: black;
                            text-decoration: none;
                        }

                            a:hover {
                                cursor: inherit;
                            }

                        #main-report {
                            width: 100%;
                        }

                        table {
                            color: #333;
                            font-family: Helvetica, Arial, sans-serif;
                            width: 940px;
                            border-collapse: collapse;
                            border-spacing: 0;
                        }

                        td, th {
                            border: 1px solid transparent; /* No more visible border */
                            height: 25px;
                            font-size: 14px;
                        }

                        th {
                            /*background: #DFDFDF;*/ /* Darken header a bit */
                            font-weight: bold;
                        }

                        td {
                            /*background: #FAFAFA;*/
            
                        }
                        /* Cells in even rows (2,4,6...) are one color */
                        /*tr:nth-child(even) td {
                            background: #F1F1F1;
                        }*/
                        /* Cells in odd rows (1,3,5...) are another (excludes header cells)  */
                        /*tr:nth-child(odd) td {
                            background: #FEFEFE;
                        }*/

                        table, tr, td, th, tbody, thead, tfoot {
                            page-break-inside: avoid !important;
                        }
                    </style></head><body>");
                    html += sb.ToString();
                    html += "<table id='main - report'>";
                    html += "<thead style='font-weight:bold;'>";
                    html += "<tr>";
                    html += "<td colspan='5'>";
                    html += "<table>";
                    html += "<tr>";
                    html += "<td colspan='1'><img src='" + HospitalLogoUrl + "'  style='margin-left: 25px;width:100px;height:100px;'></td>";
                    html += "<td colspan='3'>";
                    html += "<table style='text-align:left;font-size:16px;width:100%;'>";
                    html += "<tr>";
                    html += "<td>" + HospitalName + "</td>";
                    html += "</tr>";
                    html += "<tr>";
                    html += "<td>" + HospitalAddress + " " + HospitalAddress1 + "</td>";
                    html += "</tr>";

                    html += "<tr>";
                    html += "<td>Phone: " + HospitalMobileNo + "</td>";
                    html += "</tr>";
                    if (HospitalEmail != "")
                    {
                        html += "<tr>";
                        html += "<td>";
                        html += HospitalEmail;
                        html += "</td>";
                        html += "</tr>";
                    }
                    if (HospitalWebsite != "")
                    {
                        html += "<tr>";
                        html += "<td>";
                        html += HospitalWebsite;
                        html += "</td>";
                        html += "</tr>";
                    }
                    // html += "</tr>";
                    html += "</table>";
                    html += "</td>";
                    html += "</tr>";
                    html += "</table>";
                    html += "</td>";
                    html += "</tr>";//Main Header End

                    string Name = "";
                    if (lstPatient.Count() > 0)
                    {
                        if (lstMaster.Count() > 0)
                        {


                            var AgeYear = lstPatient[0].AgeYear;
                            var AgeMonth = lstPatient[0].AgeMonth;
                            var AgeDay = lstPatient[0].AgeDay;
                            var DoctorName = lstPatient[0].DoctorName;
                            long OrderID = lstPatient[0].OrderID;
                            string PatientID = lstPatient[0].PatientID;
                            string RefferedDoctor = lstPatient[0].RefferedDoctor;
                            //string Groupname = lstPatient[0].GroupName; // suren code 
                            if (DoctorName == null)
                            {
                                DoctorName = "";
                            }
                            if (AgeYear == 0 /*|| AgeYear == null)
                            {
                                AgeYear = 0;

                                Age += AgeYear + "Y/";
                            }
                            else
                                Age = AgeYear + "Y/";
                            if (AgeMonth == 0 /*|| AgeMonth == null*/)
                            {
                                AgeMonth = 0;
                                Age += AgeMonth + "M/";
                            }
                            else
                                Age += AgeMonth + "M/";
                            if (AgeDay == 0 /*|| AgeDay == null*/)
                            {
                                AgeDay = 0;
                                Age += AgeDay + "D";
                            }
                            else
                                Age += AgeDay + "D";
                            Name = lstPatient[0].FirstName;
                            if (lstPatient[0].SecondName != null)
                            {
                                Name = Name + lstPatient[0].SecondName;
                            }
                        }
                        html += "<tr>";
                        html += "<td colspan='5'>";
                        html += "<table style='width:100%;'>";
                        html += "<tr>";
                        html += "<td style='width:15%'>Patient Name:</td><td>" + Name + "</td><td>UHID:</td><td>" + lstPatient[0].PatientID + "</td>";
                        html += "</tr>";
                        html += "<tr>";
                        html += "<td>SampleId:</td><td>" + lstPatient[0].OrderID + "</td><td>Age/Sex:</td><td>" + Age + " /" + lstPatient[0].Gender + "</td>";
                        html += "</tr>";
                        html += "<tr>";
                        html += "<td>Collected:</td><td>" + CollectedDatetime + "</td><td>Reported:</td><td>" + ReportedDatetime + "</td>";
                        html += "</tr>";
                        html += "<tr>";
                        html += "<td>Bill No:</td><td>" + BillNumber + "</td><td>Bill Date:</td><td>" + BillingDatetime + "</td>";
                        html += "</tr>";

                        html += "<tr>";

                        html += "<td>Company name:</td><td>" + GroupName + "</td>";// *//*suren code start added in this line for company */
                                                                                   // html += "<td>Company name:</td><td>" +  GroupName + "</td>";// *//*suren code start added in this line for company */
                        html += "</tr>";



                        if (lstPatient[0].RefferedDoctor != "")
                        {
                            html += "<tr><td>Referred By </td><td>" + lstPatient[0].RefferedDoctor + "</td></tr>";
                        }
                        html += "</table><br/>";
                        html += "</tr>";
                        html += "<tr><td colspan='5'>";
                        html += "<table style='width:100%;'>";
                        html += "<tr style='background-color: #b4b8bb;'>";
                        html += "<td style='font-weight:bold;width: 33%;' colspan='1'>INVESTIGATION</td>";
                        html += "<td style='font-weight:bold;width: 14%;' colspan='1'>RESULT</td>";
                        html += "<td style='font-weight:bold;width: 19%;' colspan='1'>UNITS</td>";
                        html += "<td style='font-weight:bold;width: 41%;' colspan='1'>BIOLOGICAL REFERENCE</td>";

                        html += "</tr>";
                        html += "</table><br/>";

                        html += "</thead>";

                        html += "<tbody>";
                        for (int PCHeader = 0; PCHeader < lstMaster.Count(); PCHeader++)
                        {
                            LineHeight = LineHeight + 1;
                            var TestId = lstMaster[PCHeader].TestId;
                            var TestName = lstMaster[PCHeader].TestName;
                            bool IsProfile = lstMaster[PCHeader].IsProfile;
                            bool IsPackage = lstMaster[PCHeader].IsPackage;
                            var HeaderProfile = lstMaster[PCHeader].LIS_ProfileID;
                            var HeaderPackageID = lstMaster[PCHeader].LIS_PackageID;
                            var TestUom = lstMaster[PCHeader].TestUom;
                            var TestProperty = lstMaster[PCHeader].TestProperty;
                            var DepartmentName = lstMaster[PCHeader].DepartmentName;
                            var ResultValue = lstMaster[PCHeader].ResultValue;
                            var IsLowerCommentss = lstMaster[PCHeader].IsLowerComments;
                            var LowerCommentss = lstMaster[PCHeader].LowerComments;
                            string Comments = lstMaster[PCHeader].Comments;
                            string RefCommentss = lstMaster[PCHeader].RefComments;
                            string Result = lstMaster[PCHeader].LIS_RESULT;
                            string MinValue = lstMaster[PCHeader].MinValue;
                            string MaxValue = lstMaster[PCHeader].MaxValue;
                            string LIS_RESULT_PARAGRAPH = lstMaster[PCHeader].LIS_RESULT_PARAGRAPH;

                            if (MinValue != "" && MaxValue != null)
                            {
                                min = Convert.ToDecimal(MinValue);

                            }
                            if (MaxValue != "" && MaxValue != null)
                            {
                                max = Convert.ToDecimal(MaxValue);

                            }
                            if (TestProperty == "Numeric" || TestProperty == "Decimal")
                            {
                                decimal Results = 0;
                                decimal MinValues = 0;
                                decimal MaxValues = 0;
                                Results = Convert.ToDecimal(Result);
                                if (MinValue != "")
                                    MinValues = Convert.ToDecimal(min);
                                if (MaxValue != "")
                                    MaxValues = Convert.ToDecimal(max);
                            }
                            var IsNABL = lstMaster[PCHeader].IsNABL;
                            if (LIS_RESULT_PARAGRAPH == null)
                                LIS_RESULT_PARAGRAPH = "";
                            if (Result == null)
                                Result = "";
                            if (TestUom == null)
                                TestUom = "";

                            if (DepartmentName != OldDepartmentName)
                            {
                                if (!string.IsNullOrWhiteSpace(DepartmentName))
                                {
                                    OldDepartmentName = DepartmentName;
                                    html += "<tr>";
                                    html += "<td colspan='4'>";
                                    html += "<div style='font-weight:bold;text-align: center;vertical-align: middle;text-transform: uppercase;background-color:#b4b8bb;padding:8px;'>" + DepartmentName + "</div></td>";
                                    html += "</tr>";
                                }
                            }
                            if (IsProfile == true)
                            {

                                html += "<tr>";
                                html += "<td valign='top' colspan='4' valign='top' style='font-weight:bold;'>" + TestName + "</td>";
                                html += "</tr>";

                                if (HeaderPackageID > 0 && HeaderProfile > 0)
                                {
                                    List<ResultEntryInfo> tData = GetProfileTestMinMaxDetails_HosptialId(HeaderProfile, lstPatient[0].OrderID, lstPatient[0].VisitID);
                                    if (tData.Count() > 0)
                                    {
                                        for (var j = 0; j < tData.Count(); j++)
                                        {
                                            LineHeight = LineHeight + 1;
                                            var DetailsProfile = tData[j].LIS_ProfileID;
                                            var PPTestId = tData[j].TestId;
                                            var ProfileTestName = tData[j].TestName;
                                            var PPTestUom = tData[j].TestUom;
                                            var PPTestProperty = tData[j].TestProperty;
                                            var PPDepartmentName = tData[j].DepartmentName;
                                            var PPResultValue = tData[j].ResultValue;
                                            string Commentss = tData[j].Comments;
                                            string RefComments = tData[j].RefComments;
                                            string LowerComments = tData[j].LowerComments;
                                            string IsLowerComments = tData[j].IsLowerComments;
                                            var PPComments = tData[j].Comments;
                                            var PPResult = tData[j].LIS_RESULT;
                                            var PPMinValue = tData[j].MinValue;
                                            var PPMaxValue = tData[j].MaxValue;
                                            var PPLIS_RESULT_PARAGRAPH = tData[j].LIS_RESULT_PARAGRAPH;
                                            var Pa_Pro_IsNABL = tData[j].IsNABL;
                                            if (PPTestProperty == "Numeric" || PPTestProperty == "Decimal")
                                            {
                                                PPResult = tData[j].LIS_RESULT;
                                                PPMinValue = tData[j].MinValue;
                                                PPMaxValue = tData[j].MaxValue;
                                            }
                                            if (PPResult == null || PPResult == "")
                                                PPResult = "0";
                                            if (PPMinValue == null || PPMinValue == "")
                                                PPMinValue = "0";
                                            if (PPMaxValue == null || PPMaxValue == "")
                                                PPMaxValue = "0";
                                            if (PPTestUom == null)
                                                PPTestUom = "";
                                            if (PPLIS_RESULT_PARAGRAPH == null)
                                            {
                                                PPLIS_RESULT_PARAGRAPH = "";
                                            }
                                            if (HeaderProfile == DetailsProfile)
                                            {
                                                if (PPTestProperty == "Paragraph")
                                                {
                                                    html += "<tr>";
                                                    html += "<td valign='top'>" + ProfileTestName + "</td>";
                                                    html += "</tr>";
                                                    html += "<tr>";
                                                    html += "<td colspan='4'>";
                                                    html += LIS_RESULT_PARAGRAPH;
                                                    html += "</td>";
                                                    html += "</tr>";
                                                }
                                                else
                                                {
                                                    html += "<tr>";
                                                    html += "<td valign='top' style='width:25%;padding-left: 13px;'>" + ProfileTestName + "</td>";
                                                    if (PPTestProperty == "Numeric" || PPTestProperty == "Decimal")
                                                    {
                                                        if (Convert.ToDecimal(PPResult) < Convert.ToDecimal(PPMinValue))
                                                        {
                                                            html += "<td valign='top' style='width:25px;'><div style='font-weight:bold;background-color:#b4b8bb;height:25px;width:100px;'>" + PPResult + "</div></td>";
                                                        }
                                                        else if (Convert.ToDecimal(PPResult) > Convert.ToDecimal(PPMaxValue))
                                                        {
                                                            html += "<td valign='top' style='width:25px;'><div style='font-weight:bold;background-color:#b4b8bb;height:25px;width:100px;'>" + PPResult + "</div></td>";
                                                        }
                                                        else
                                                        {
                                                            html += "<td valign='top' style='width:25%;'>" + PPResult + "</td>";
                                                        }
                                                    }
                                                    else
                                                    {
                                                        html += "<td valign='top' style='width:25%;'>" + PPResult + "</td>";
                                                    }
                                                    html += "<td valign='top' style='width:25%;'>" + PPTestUom + "</td>";
                                                    if (featuresName == "Reference Range with calculations")
                                                    {
                                                        if (PPTestProperty == "Numeric" || PPTestProperty == "Decimal" || PPTestProperty == "Percentage")
                                                        {
                                                            html += "<td valign='top' style='width:25%;'>" + ResultValue + "";
                                                            if (IsLowerComments == "True")
                                                            {
                                                                html += "<br/><pre>" + LowerComments + " </pre>";
                                                            }
                                                            html += "</td>";
                                                        }
                                                        else if (IsLowerComments == "True" && (PPTestProperty == "Paragraph" || PPTestProperty == "Text" || PPTestProperty == "Combo" || PPTestProperty == "Present/Absent" || PPTestProperty == "Yes / No"))
                                                        {
                                                            html += "<td style='width:25%;'><pre>" + ResultValue + " </pre></td > ";
                                                        }
                                                        else
                                                        {
                                                            html += "<td></td>";
                                                        }
                                                    }
                                                    if (featuresName == "Reference Range Comments & Notes")
                                                    {
                                                        html += "<td style='width:25%;'><pre>" + LowerComments + " </pre></td > ";
                                                    }
                                                    html += "</tr>";
                                                    if (RefComments == "True")
                                                    {
                                                        html += "<tr>";
                                                        html += "<td colspan='4'>" + "<table><tr><td> Interpretation: ";
                                                        html += Commentss;
                                                        html += "</td></tr></table><br/></td>";
                                                        html += "</tr>";
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                                for (int PCDeatils = 0; PCDeatils < lstTestInfo.Count(); PCDeatils++)
                                {
                                    var DetailsProfile = lstTestInfo[PCDeatils].LIS_ProfileID;
                                    long TestIds = lstTestInfo[PCDeatils].TestId;
                                    var ProfileTestName = lstTestInfo[PCDeatils].TestName;
                                    var TestUoms = lstTestInfo[PCDeatils].TestUom;
                                    var TestPropertys = lstTestInfo[PCDeatils].TestProperty;
                                    var DepartmentNames = lstTestInfo[PCDeatils].DepartmentName;
                                    string ResultValues = lstTestInfo[PCDeatils].ResultValue;
                                    string Commentss = lstTestInfo[PCDeatils].Comments;
                                    string RefComments = lstTestInfo[PCDeatils].RefComments;
                                    string LowerComments = lstTestInfo[PCDeatils].LowerComments;
                                    string IsLowerComments = lstTestInfo[PCDeatils].IsLowerComments;
                                    string P_LIS_RESULT_PARAGRAPH = lstTestInfo[PCDeatils].LIS_RESULT_PARAGRAPH;
                                    bool P_IsNABL = lstTestInfo[PCDeatils].IsNABL;
                                    PResults = lstTestInfo[PCDeatils].LIS_RESULT;
                                    PMinValues = lstTestInfo[PCDeatils].MinValue;
                                    PMaxValues = lstTestInfo[PCDeatils].MaxValue;
                                    if (PMinValues != "" && PMinValues != null)
                                    {
                                        Pmin = Convert.ToDecimal(PMinValues);
                                    }
                                    if (PMaxValues != "" && PMaxValues != null)
                                    {
                                        Pmax = Convert.ToDecimal(PMaxValues);
                                    }

                                    if (TestPropertys == "Numeric" || TestPropertys == "Decimal")
                                    {
                                        ProfResults = Convert.ToDecimal(lstTestInfo[PCDeatils].LIS_RESULT);
                                        if (PMinValues != "")
                                            ProfMinValues = Convert.ToDecimal(Pmin);
                                        if (PMaxValues != "")
                                            ProfMaxValues = Convert.ToDecimal(Pmax);
                                    }
                                    if (P_LIS_RESULT_PARAGRAPH == null)
                                    {
                                        P_LIS_RESULT_PARAGRAPH = "";
                                    }
                                    if (PResults == null)
                                        PResults = "";
                                    if (TestUoms == null)
                                        TestUoms = "";
                                    if (HeaderProfile == DetailsProfile)
                                    {
                                        if (TestPropertys == "Paragraph")
                                        {
                                            //long para_lines = countstring(LIS_RESULT_PARAGRAPH);
                                            html += "<tr>";
                                            html += "<td valign='top'>" + ProfileTestName + "</td>";
                                            html += "</tr>";
                                            html += "<tr>";
                                            html += "<td colspan='4'>";
                                            html += LIS_RESULT_PARAGRAPH;
                                            html += "</td>";
                                            html += "</tr>";
                                        }
                                        else
                                        {
                                            html += "<tr>";
                                            html += "<td valign='top' style='width:25%;padding-left: 13px;'>" + ProfileTestName + "</td>";
                                            if (TestPropertys == "Numeric" || TestPropertys == "Decimal")
                                            {
                                                if (ProfResults < ProfMinValues)
                                                {
                                                    html += "<td valign='top' style='width:25px;'><div style='font-weight:bold;background-color:#b4b8bb;height:25px;width:100px;'>" + PResults + "</div></td>";
                                                }
                                                else if (ProfResults > ProfMaxValues)
                                                {
                                                    html += "<td valign='top' style='width:25px;'><div style='font-weight:bold;background-color:#b4b8bb;height:25px;width:100px;'>" + PResults + "</div></td>";
                                                }
                                                else
                                                {
                                                    html += "<td valign='top' style='width:25%;'>" + PResults + "</td>";
                                                }
                                            }
                                            else
                                            {
                                                html += "<td valign='top' style='width:25%;'>" + PResults + "</td>";
                                            }

                                            html += "<td valign='top' style='width:25%;'>" + TestUoms + "</td>";
                                            if (featuresName == "Reference Range with calculations")
                                            {
                                                if (TestProperty == "Numeric" || TestProperty == "Decimal" || TestProperty == "Percentage")
                                                {
                                                    html += "<td valign='top' style='width:25%;'>" + ResultValue + "";
                                                    if (IsLowerComments == "True")
                                                    {
                                                        html += "<br/><pre>" + LowerComments + " </pre>";
                                                    }
                                                    html += "</td>";
                                                }
                                                else if (IsLowerComments == "True" && (TestProperty == "Paragraph" || TestProperty == "Text" || TestProperty == "Combo" || TestProperty == "Present/Absent" || TestProperty == "Yes / No"))
                                                {
                                                    html += "<td style='width:25%;'><pre>" + ResultValue + " </pre></td > ";
                                                }
                                                else
                                                {
                                                    html += "<td></td>";
                                                }
                                            }
                                            if (featuresName == "Reference Range Comments & Notes")
                                            {
                                                html += "<td style='width:25%;'><pre>" + LowerComments + " </pre></td > ";
                                            }
                                            html += "</tr>";
                                            if (RefComments == "True")
                                            {
                                                html += "<tr>";
                                                html += "<td colspan='4'>" + "<table><tr><td> Interpretation: ";
                                                html += Commentss;
                                                html += "</td></tr></table><br/></td>";
                                                html += "</tr>";
                                            }
                                        }
                                    }
                                }
                            }
                            else
                            {
                                if (TestProperty == "Paragraph")
                                {
                                    //long para_lines = countstring(LIS_RESULT_PARAGRAPH);
                                    html += "<tr>";
                                    html += "<td valign='top'>" + TestName + "</td>";
                                    html += "</tr>";
                                    html += "<tr>";
                                    html += "<td colspan='4'>";
                                    html += LIS_RESULT_PARAGRAPH;
                                    html += "</td>";
                                    html += "</tr>";
                                }
                                else
                                {
                                    if (!string.IsNullOrWhiteSpace(Result))
                                    {
                                        html += "<tr>";
                                        html += "<td valign='top' style='width:25%;padding-left: 13px;'>" + TestName + "</td>";
                                        if (TestProperty == "Numeric" || TestProperty == "Decimal")
                                        {
                                            if (ProfResults < ProfMinValues)
                                            {
                                                html += "<td valign='top' style='width:25px;'><div style='font-weight:bold;background-color:#b4b8bb;height:25px;width:100px;'>" + Result + "</div></td>";
                                            }
                                            else if (ProfResults > ProfMaxValues)
                                            {
                                                html += "<td valign='top' style='width:25px;'><div style='font-weight:bold;background-color:#b4b8bb;height:25px;width:100px;'>" + Result + "</div></td>";
                                            }
                                            else
                                            {
                                                html += "<td valign='top' style='width:25%;'>" + Result + "</td>";
                                            }
                                        }
                                        else
                                        {
                                            html += "<td valign='top' style='width:25%;'>" + Result + "</td>";
                                        }

                                        html += "<td valign='top' style='width:25%;'>" + TestUom + "</td>";
                                        if (featuresName == "Reference Range with calculations")
                                        {
                                            if (TestProperty == "Numeric" || TestProperty == "Decimal" || TestProperty == "Percentage")
                                            {
                                                html += "<td valign='top' style='width:25%;'>" + ResultValue + "";
                                                if (IsLowerCommentss == "True")
                                                {
                                                    html += "<br/><pre>" + LowerCommentss + " </pre>";
                                                }
                                                html += "</td>";
                                            }
                                            else if (IsLowerCommentss == "True" && (TestProperty == "Paragraph" || TestProperty == "Text" || TestProperty == "Combo" || TestProperty == "Present/Absent" || TestProperty == "Yes / No"))
                                            {
                                                html += "<td style='width:25%;'><pre>" + ResultValue + " </pre></td > ";
                                            }
                                            else
                                            {
                                                html += "<td></td>";
                                            }
                                        }
                                        if (featuresName == "Reference Range Comments & Notes")
                                        {
                                            html += "<td style='width:25%;'><pre>" + LowerCommentss + " </pre></td > ";
                                        }
                                        html += "</tr>";
                                        if (RefCommentss == "True")
                                        {
                                            html += "<tr>";
                                            html += "<td colspan='4'>" + "<table><tr><td> Interpretation: ";
                                            html += Comments;
                                            html += "</td></tr></table><br/></td>";
                                            html += "</tr>";
                                        }
                                    }
                                }
                            }
                        }
                        html += "</tbody>";


                        lstLogin = _workflowRepo.GetUserDetailsByOrderId(lstPatient[0].OrderID);
                        string Signature = "";
                        if (lstLogin.Count > 0)
                        {
                            UserName = "";
                            if (!string.IsNullOrWhiteSpace(lstLogin[0].UserName))
                                UserName = Encrypt_Decrypt.Decrypt(lstLogin[0].UserName);
                            lstHospital[0].LabAuthorized = UserName;
                            if (lstLogin[0].Signature != null)
                                Signature = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(lstLogin[0].Signature));
                        }
                        html += "<tfoot style='font-weight:bold;'>";
                        html += "<tr>";
                        html += "<td colspan='4' style='border-bottom: 4px dotted Black;'></td>";
                        html += "</tr>";
                        html += "<tr>";
                        html += "<td colspan='5'><table><tr>";
                        var VerifiedSign = lstMaster.Where(x => x.LIS_VERIFYBY != null).Select(x => x.LIS_VERIFYBY_Sign).First();
                        if (VerifiedSign != "")
                            html += "<td colspan='1' valign='center'><img src='" + VerifiedSign + "' style='height:50px;' /><br/>" + VerifiName + "<br/>Verified By</td>";
                        else
                            html += "<td colspan='1' valign='center' style='width:100px;' >" + VerifiName + "<br/>Verified By</td>";

                        html += "<td colspan='1' valign='bottom' style='text-align:right;'><img src='" + QrCodeImge + "' style='width:100px;height:100px;' /></td>";
                        if (Signature != "")
                            html += "<td colspan='2' valign='center' style='text-align:right;'><img src='" + Signature + "' style='height:50px;' /><br/>" + UserName + "<br/>Authorized By</td>";
                        else
                            html += "<td colspan='2' valign='center' style='text-align:right;'>" + UserName + "<br/>Authorized By</td>";
                        html += "</tr></table></td>";
                        html += "</tr>";
                        html += "</tfoot>";

                        html += "</body>";
                        html += "</html>";
                    }
                    //sb.Append(@"</table>");

                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return html;
        }
        public List<ResultEntryInfo> GetProfileTestMinMaxDetails_HosptialId(int ProfileID, long OrderID, string VisitID)
        {
            List<ResultEntryInfo> lstTestInfo = new List<ResultEntryInfo>();
            List<Patient> lstPatient = new List<Patient>();
            long HospitalID = 0;
            try
            {
                lstPatient = _workflowRepo.GetPatientDetailsByOrderID(OrderID, VisitID);
                List<OrderHeader> lstOrdHdr = _orderRepo.GetOrderHeaderById(lstPatient[0].OrderID);
                if (lstOrdHdr.Count > 0)
                {
                    HospitalID = lstOrdHdr[0].HospitalID;
                }
                string Genders = lstPatient[0].Gender;
                int AgeYear = Convert.ToInt32(lstPatient[0].AgeYear);
                int AgeMonth = Convert.ToInt32(lstPatient[0].AgeMonth);
                int AgeDays = Convert.ToInt32(lstPatient[0].AgeDay);
                List<ResultEntryInfo> entryInfos = new List<ResultEntryInfo>();
                List<long> lstcheckresult = new List<long>();
                entryInfos = _workflowRepo.GetPrintTestByProfileID(ProfileID, OrderID.ToString(), HospitalID);
                if (entryInfos.Count > 0)
                {
                    for (int i = 0; i < entryInfos.Count; i++)
                    {
                        List<ResultEntryInfo> lstResultInfo = new List<ResultEntryInfo>();
                        long TestID = entryInfos[i].TestId;
                        string Sex = entryInfos[i].Gender;
                        string Method = entryInfos[i].Method;
                        lstResultInfo = _workflowRepo.GetTestReults(TestID, OrderID);
                        string LIS_RESULTS = null;
                        string LIS_RESULT_PARAGRAPHS = null;
                        if (lstResultInfo.Count > 0)
                        {
                            LIS_RESULTS = lstResultInfo[0].LIS_RESULT;
                            LIS_RESULT_PARAGRAPHS = lstResultInfo[0].LIS_RESULT_PARAGRAPH;
                            entryInfos[i].LIS_RESULT = LIS_RESULTS;
                            entryInfos[i].LIS_RESULT_PARAGRAPH = LIS_RESULT_PARAGRAPHS;
                        }
                        if (LIS_RESULTS == null || LIS_RESULTS == "")
                        {
                            if (LIS_RESULT_PARAGRAPHS == null || LIS_RESULT_PARAGRAPHS == "")
                            {
                                lstcheckresult.Add(TestID);
                            }
                        }
                        List<ReferenceValueMappings> referenceValues = _workflowRepo.GetRefRangeByTestId(TestID, Genders, Method);
                        List<RefMinMaxInfo> refMinMaxInfos = GetResult(referenceValues, AgeYear, AgeMonth, AgeDays, Genders);
                        if (refMinMaxInfos.Count > 0)
                        {
                            if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue) && !string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                                entryInfos[i].ResultValue = refMinMaxInfos[0].MinValue + " - " + refMinMaxInfos[0].MaxValue;
                            else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue))
                                entryInfos[i].ResultValue = refMinMaxInfos[0].MinCondition + refMinMaxInfos[0].MinValue;
                            else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                                entryInfos[i].ResultValue = refMinMaxInfos[0].Maxcondition + refMinMaxInfos[0].MaxValue;
                            else
                                entryInfos[i].ResultValue = "";

                            //entryInfos[i].ResultValue = refMinMaxInfos[0].MinValue + " - " + refMinMaxInfos[0].MaxValue;
                            entryInfos[i].Comments = refMinMaxInfos[0].Comments;
                            entryInfos[i].MinValue = refMinMaxInfos[0].MinValue;
                            entryInfos[i].MaxValue = refMinMaxInfos[0].MaxValue;
                        }
                        else
                        {
                            entryInfos[i].ResultValue = "";
                            entryInfos[i].Comments = "";
                            entryInfos[i].MinValue = "";
                            entryInfos[i].MaxValue = "";
                        }
                    }
                }
                if (lstcheckresult.Count > 0)
                {
                    for (int z = 0; z < lstcheckresult.Count; z++)
                    {
                        entryInfos.RemoveAll(r => r.TestId == lstcheckresult[z]);
                    }
                }
                lstTestInfo.AddRange(entryInfos);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstTestInfo;
        }

        private long countstring(string s)
        {
            long count = 1;
            int start = 0;
            try
            {
                while ((start = s.IndexOf('\n', start)) != -1)
                {
                    count++;
                    start++;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return count;
        }
        #endregion
        [HttpGet("GetAllDefaultDates")]
        public JsonResult GetAllDefaultDates(long OrderID)
        {
            List<DefaultDates> lstPatient = new List<DefaultDates>();
            try
            {
                string sysFormat = CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern;
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                string CollectionDate = _workflowRepo.GetCollectionDate(OrderID, HospitalID);
                _errorlog.WriteErrorLog("CollectionDateTime:" + CollectionDate);
                string[] SplitCollectionDate = CollectionDate.Split(" ");
                string CollectionDates = SplitCollectionDate[0];
                _errorlog.WriteErrorLog("CollectionDate:" + CollectionDate);
                DateTime dtFrom = DateTime.Now;
                CollectionDate = CommonSetting.getDataformat(CollectionDate, dtFrom).ToString("yyyy-MM-dd");
                string CollectionTime = SplitCollectionDate[1];
                _errorlog.WriteErrorLog("CollectionTime:" + CollectionTime);
                string ReportedDate = _workflowRepo.GetReportedDate(OrderID, HospitalID);
                string[] SplitReportedDate = ReportedDate.Split(" ");
                ReportedDate = SplitReportedDate[0];
                ReportedDate = CommonSetting.getDataformat(ReportedDate, dtFrom).ToString("yyyy-MM-dd");
                string ReportedTime = SplitReportedDate[1];
                string BillingDate = _workflowRepo.GetBillingDate(OrderID, HospitalID);
                string[] SplitBillingDate = BillingDate.Split(" ");
                BillingDate = SplitBillingDate[0];
                BillingDate = CommonSetting.getDataformat(BillingDate, dtFrom).ToString("yyyy-MM-dd");
                string BillingTime = SplitBillingDate[1];
                DefaultDates defaultDates = new DefaultDates();
                defaultDates.CollectionDate = CollectionDate;
                defaultDates.CollectionTime = CollectionTime;
                defaultDates.ReportedDate = ReportedDate;
                defaultDates.ReportedTime = ReportedTime;
                defaultDates.BillingDate = BillingDate;
                defaultDates.BillingTime = BillingTime;
                lstPatient.Add(defaultDates);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstPatient);
        }

        [HttpGet("ValidateReportingByDateTime")]
        public JsonResult ValidateReportingByDateTime(string CDate, string CTime, string BDate, string Btime, string RDate, string RTime)
        {
            string aa = "";
            string CollectionTime = "";
            string BillingTime = "";
            string ReportedTime = "";
            //string []arrayList ;
            var Billing = new ArrayList();
            var Collection = new ArrayList();
            var Reported = new ArrayList();
            try
            {
                string sysFormat = CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern;
                if (CTime != null)
                {
                    CollectionTime = DateTime.Parse(CTime).ToString("HH:mm:00");

                }

                if (Btime != null)
                {
                    BillingTime = DateTime.Parse(Btime).ToString("HH:mm:00");
                }

                if (RTime != null)
                {
                    ReportedTime = DateTime.Parse(RTime).ToString("HH:mm:00");
                }

                string CollectionDatetime = CDate + " " + CollectionTime;
                string BillingDatetime = BDate + " " + BillingTime;
                string ReportedDatetime = RDate + " " + ReportedTime;
                DateTime dtFrom = DateTime.Now;
                string aCollectionDate = CommonSetting.getDataformat(CollectionDatetime, dtFrom).ToString("yyyy-MM-dd HH:mm:ss");
                string aBillingDatetime = CommonSetting.getDataformat(BillingDatetime, dtFrom).ToString("yyyy-MM-dd HH:mm:ss");
                string aReportedDatetime = CommonSetting.getDataformat(ReportedDatetime, dtFrom).ToString("yyyy-MM-dd HH:mm:ss");
                DateTime CDateTime = DateTime.Parse(aCollectionDate);
                DateTime BDateTime = DateTime.Parse(aBillingDatetime);
                DateTime RDateTime = DateTime.Parse(aReportedDatetime);

                if (CDate != null)
                {
                    Collection.Add(CDateTime);
                }
                else
                {
                    Collection.Add("");
                }
                if (BDate != null)
                {
                    Billing.Add(BDateTime);
                }
                else
                {
                    Billing.Add("");
                }
                if (RDate != null)
                {
                    Reported.Add(RDateTime);
                }
                else
                {
                    Reported.Add("");
                }


            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new { CollectionDateTime = Collection, BillingDateTime = Billing, ReportedDateTime = Reported });
        }
        [HttpGet("GetFeaturesByName")]
        public JsonResult GetFeaturesByName()
        {

            bool isFeaturesExists = false;
            try
            {
                long RoleID = Convert.ToInt64(HttpContext.Session.GetString("Roleid"));
                isFeaturesExists = _userRoleRepo.GetFeaturesByFeatureName(RoleID, "Lab Workflow", "Sample Collection");
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(isFeaturesExists);
        }
        [HttpGet("GetAllOrderOnWorkflowByType")]
        public JsonResult GetAllOrderOnWorkflowByType(string Type, string FromDt, string ToDate)
        {
            List<WorkFlowInfo> lstPatient = new List<WorkFlowInfo>();
            try
            {
                string datefrom = getDataformat(FromDt, DateTime.Now).ToString("yyyy-MM-dd 00:00:00");
                string dateto = getDataformat(ToDate, DateTime.Now).ToString("yyyy-MM-dd 23:59:59");
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
                long ClinicId = logins[0].ClinicID;
                lstPatient = _workflowRepo.GetAllOrderOnWorkflowByType(HospitalID, Type, datefrom, dateto, ClinicId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstPatient);
        }
        public static DateTime getDataformat(string DateValue, DateTime date)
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
        [HttpGet("GetPatientDetailsByOrderIdAndDocuments")]
        public JsonResult GetPatientDetailsByOrderIdAndDocuments(long OrderId, string VisitId, string PatientID)
        {
            List<Patient> lstPatient = new List<Patient>();
            List<PatientDocments> lstResult = new List<PatientDocments>();
            try
            {
                lstPatient = _workflowRepo.GetPatientDetailsByOrderID(OrderId, VisitId);
                lstResult = _patientDocmentsRepo.GetLabPatientDocumentsByOrderID(PatientID, Convert.ToInt32(OrderId));
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(new
            {
                Patient = lstPatient,
                Documents = lstResult,
            });
        }

        [HttpGet("GetuserDetailsByHospitalId")]
        public List<Login> GetuserDetailsByHospitalId()
        {
            List<Login> lstResult = new List<Login>();
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));

                int UserID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));
                List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
                long ClinicID = logins[0].ClinicID; // code added for ticket no 293


                lstResult = _workflowRepo.GetuserDetailsByHospitalId(HospitalID, ClinicID);

                for (int i = 0; i < lstResult.Count(); i++)
                {

                    lstResult[i].UserName = Encrypt_Decrypt.Decrypt(lstResult[i].UserName);
                    lstResult[i].Userid = Encrypt_Decrypt.Decrypt(lstResult[i].Userid);
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        [HttpPost("CreateNewReportingUser")]
        public int CreateNewReportingUser(long OrderId, long UserId, string Password)
        {
            int retValue = 0;
            List<Login> lstResult = new List<Login>();
            List<Login> lstLogin = new List<Login>();
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _workflowRepo.GetuserDetailsByUserSeqId(UserId);
                lstResult[0].Userid = Encrypt_Decrypt.Decrypt(lstResult[0].Userid);
                //lstResult[0].Password = Encrypt_Decrypt.Decrypt(lstResult[0].Password);
                bool logincheck = _loginRepo.GetLogin(lstResult[0].Userid, Password);
                if (logincheck)
                {
                    lstLogin = _workflowRepo.GetUserDetailsByOrderId(OrderId);
                    if (lstLogin.Count() == 0)
                    {
                        retValue = _workflowRepo.CreateNewReportingUser(OrderId, UserId, HospitalID);

                    }
                    else
                    {
                        retValue = _workflowRepo.UpdateNewReportingUser(OrderId, UserId, HospitalID);
                    }

                }
                else
                {
                    return retValue;
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }
        [HttpGet("CreateNewLabEditHistory")]
        public int CreateNewLabEditHistory(int OrderId, string LabResult, int TestId)
        {
            int retValue = 0;
            try
            {
                bool IsInterface = _workflowRepo.CheckIsInteface(TestId);
                string BeforResult = _workflowRepo.GetNumericResultByTest(OrderId, TestId);
                if(IsInterface|| BeforResult != "")
                {
                    LabResultEditHistory labResultEditHistory = new LabResultEditHistory();
                    labResultEditHistory.OrderId = OrderId;
                    labResultEditHistory.TestId = TestId;
                    labResultEditHistory.LabTestBefer = BeforResult;
                    labResultEditHistory.LabTestAfter = LabResult;
                    labResultEditHistory.CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));
                    retValue = _workflowRepo.UpdateNumericResultEdit(OrderId, TestId, labResultEditHistory.CreatedBy);
                    retValue = _workflowRepo.CreateNewLabEditHistory(labResultEditHistory);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }
    }
}
