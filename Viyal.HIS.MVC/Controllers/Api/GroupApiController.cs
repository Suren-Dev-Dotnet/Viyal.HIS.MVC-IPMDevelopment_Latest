using BizLayer.Domain;
using BizLayer.Interface;
using BizLayer.Repo;
using BizLayer.Utilities;
using DinkToPdf;
using Microsoft.AspNetCore.Mvc;
using Microsoft.PowerBI.Api.Models;
using PharmacyBizLayer.Domain;
using PharmacyBizLayer.Interface;
using System.Data;
using System.Globalization;
using System.Net.Mail;
using System.Text;
using Viyal.HIS.Communication.Mail.Model;
using Viyal.HIS.Communication.Mail.Services;

namespace Emr_web.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class GroupApiController : Controller
    {
        private IDBConnection _IDBConnection;
        private IErrorlog _errorlog;
        private IGroupRepo _groupRepo;
        private ILabsetupRepo _labsetupRepo;
        private IHospitalRepo _hospitalRepo;
        private IOrderRepo _orderRepo;
        private IFinalBillRepo _finalBillRepo;
        private ICashBillRepo _cashBillRepo;
        private IClientMasterRepo _clientMasterRepo;
        private IPurchaseOrderRepo _purchaseOrderRepo;
        private ILicenceRepo _licenceRepo;
        private IConfiguration _configuration;
        private IWorkflowRepo _workflowRepo;
        private IClinicRepo _clinicRepo;
        private ILoginRepo _loginRepo;
        private readonly IWebHostEnvironment _env;
        private readonly IEmailService _emailService;
        private readonly IUserRoleRepo _userRoleRepo;
        public GroupApiController(IDBConnection iDBConnection, IErrorlog errorlog, IGroupRepo groupRepo, ILabsetupRepo labsetupRepo,
            IHospitalRepo hospitalRepo, IOrderRepo orderRepo, IFinalBillRepo finalBillRepo, ICashBillRepo cashBillRepo,
            IClientMasterRepo clientMasterRepo, IPurchaseOrderRepo purchaseOrderRepo, ILicenceRepo licenceRepo, IConfiguration configuration,
            IWorkflowRepo workflowRepo, IClinicRepo clinicRepo, ILoginRepo loginRepo, IEmailService emailService, IUserRoleRepo userRoleRepo)
        {
            _IDBConnection = iDBConnection;
            _errorlog = errorlog;
            _groupRepo = groupRepo;
            _labsetupRepo = labsetupRepo;
            _hospitalRepo = hospitalRepo;
            _orderRepo = orderRepo;
            _finalBillRepo = finalBillRepo;
            _cashBillRepo = cashBillRepo;
            _clientMasterRepo = clientMasterRepo;
            _purchaseOrderRepo = purchaseOrderRepo;
            _licenceRepo = licenceRepo;
            _configuration = configuration;
            _workflowRepo = workflowRepo;
            _clinicRepo = clinicRepo;
            _loginRepo = loginRepo;
            _emailService = emailService;
            _userRoleRepo = userRoleRepo;
        }

        [HttpGet("GetGroupTypeMaster")]
        public JsonResult GetGroupTypeMaster()
        {
            List<GroupTypeMaster> lstGroupType = new List<GroupTypeMaster>();
            try
            {
                lstGroupType = _groupRepo.GetGroupTypeMaster();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(lstGroupType);
        }

        [HttpPost("CreateNewGroupMaster")]
        public JsonResult CreateNewGroupMaster([FromBody] GroupMaster groupMaster)
        {
            long GroupID = 0;
            TimezoneUtility timezoneUtility = new TimezoneUtility();

            try
            {
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";

                groupMaster.CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));
                groupMaster.CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                groupMaster.ModifiedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));
                groupMaster.ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                groupMaster.ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
                groupMaster.HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                if (groupMaster.GroupAuthDate != "" && groupMaster.GroupAuthDate != null)
                    groupMaster.GroupAuthDate = getDataformat(groupMaster.GroupAuthDate, DateTime.Now).ToString("yyyy-MM-dd");
                if (groupMaster.GroupEffectFrom != "" && groupMaster.GroupEffectFrom != null)
                    groupMaster.GroupEffectFrom = getDataformat(groupMaster.GroupEffectFrom, DateTime.Now).ToString("yyyy-MM-dd");
                if (groupMaster.GroupEffectUntil != "" && groupMaster.GroupEffectUntil != null)
                    groupMaster.GroupEffectUntil = getDataformat(groupMaster.GroupEffectUntil, DateTime.Now).ToString("yyyy-MM-dd");

                if (groupMaster.GroupId == 0)
                {
                    GroupID = _groupRepo.CreateNewGroupMaster(groupMaster);
                }
                else
                {
                    GroupID = _groupRepo.UpdateGroupMaster(groupMaster);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(GroupID);
        }

        [HttpPost("UpdateReversedClaimGroupMaster")]
        public JsonResult UpdateReversedClaimGroupMaster([FromBody] GroupMaster groupMaster)
        {
            long GroupID = 0;
            TimezoneUtility timezoneUtility = new TimezoneUtility();

            try
            {
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";

                groupMaster.ModifiedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));
                groupMaster.ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                groupMaster.ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
                groupMaster.HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                GroupID = _groupRepo.UpdateReversedClaimGroupMaster(groupMaster);

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(GroupID);
        }

        
        [HttpGet("GetAllGroupMasterByScreen")]
        public JsonResult GetAllGroupMasterByScreen(string? Search, int GroupTypeId)
        {
            List<GroupMaster> lstGroupMaster = new List<GroupMaster>();
            long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            try
            {
                if (Search == null)
                    Search = "";
                lstGroupMaster = _groupRepo.GetAllGroupMasterByScreen(Search, GroupTypeId, ClinicID, HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(lstGroupMaster);
        }

        [HttpGet("GetAllGroupMasterBySearch")]
        public JsonResult GetAllGroupMasterBySearch(string? Search, int GroupTypeId)
        {
            List<GroupMaster> lstGroupMaster = new List<GroupMaster>();
            long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            try
            {
                if (Search == null)
                    Search = "";
                lstGroupMaster = _groupRepo.GetAllGroupMasterBySearch(Search, GroupTypeId, ClinicID, HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(lstGroupMaster);
        }
        [HttpGet("GetAllCompanyDepartment")]
        public JsonResult GetAllCompanyDepartment(string Search, long GroupId)
        {
            List<StaffDepartmentMaster> lstResult = new List<StaffDepartmentMaster>();
            long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            try
            {
                if (Search == null)
                    Search = "";
                lstResult = _groupRepo.GetAllCompanyDepartment(Search, GroupId, ClinicID, HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpGet("GetAllCompanyDesignation")]
        public JsonResult GetAllCompanyDesignation(string Search, long GroupId)
        {
            List<StaffDesignationMaster> lstResult = new List<StaffDesignationMaster>();
            long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            try
            {
                if (Search == null)
                    Search = "";
                lstResult = _groupRepo.GetAllCompanyDesignation(Search, GroupId, ClinicID, HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpGet("GetAllGroupBillByDate")]
        public JsonResult GetAllGroupBillByDate(string? Search, string? FromDate, string? ToDate, string? BillType, string? ClinicIds)
        {
            List<GroupMaster> lstGroupMaster = new List<GroupMaster>();
            long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            try
            {
                if (Search == null)
                    Search = "";
                DateTime ExDate = DateTime.Now;
                DateTime EffetvieDate = getDataformat(FromDate, ExDate);
                DateTime EffetvieToDate = getDataformat(ToDate, ExDate);
                string FDate = EffetvieDate.ToString("yyyy-MM-dd " + " " + "00:00:00");
                string TDate = EffetvieToDate.ToString("yyyy-MM-dd" + " " + "23:59:59");

                lstGroupMaster = _groupRepo.GetAllGroupBillByDate(Search, FDate, TDate, BillType, ClinicID, HospitalID, ClinicIds);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(lstGroupMaster);
        }

        [HttpGet("GetGroupMasterById")]
        public JsonResult GetGroupMasterById(long GroupId)
        {
            string Status = "Yes";
            List<GroupMaster> lstGroupMaster = new List<GroupMaster>();
            long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            long RoleID = Convert.ToInt64(HttpContext.Session.GetString("Roleid"));
            bool isFeaturesExists = _userRoleRepo.GetFeaturesByFeatureName(RoleID, "Order", "Company Credit");
            List<ClinicMaster> lstResult = new List<ClinicMaster>();
            try
            {
                lstResult = _groupRepo.GetGrouperandBillingClinic(ClinicID);
                if (lstResult.Count <= 0)
                {
                    if (isFeaturesExists)
                        Status = "Yes";
                    else
                        Status = "No";
                }
                lstGroupMaster = _groupRepo.GetGroupMasterById(GroupId, ClinicID, HospitalID);
              //  lstGroupMaster = lstGroupMaster.GroupBy(c => new { c.ClinicID}).Select(c => c.First()).ToList();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(new { Group = lstGroupMaster, Status = Status });
        }

        [HttpGet("GetTestMappingByGroupId")]
        public JsonResult GetTestMappingByGroupId(long GroupId,long ClinicID)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<TestView> lstResult = new List<TestView>();
            try
            {
                lstResult = _labsetupRepo.GetTestMappingByGroupId(GroupId, HospitalID,ClinicID);
                lstResult = lstResult.GroupBy(c => new { c.TestName, c.TestId }).Select(c => c.Last()).ToList();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }

        [HttpGet("CheckGroupNameExists")]
        public JsonResult CheckGroupNameExists(long GroupId, string? GroupName, string? GroupGST, int GroupTypeId, string? GroupTypeName)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            GroupMaster groupMaster = new GroupMaster();
            bool IsExists = false;
            try
            {
                groupMaster = _groupRepo.CheckGroupNameExists(GroupId, GroupName, GroupGST, GroupTypeId, GroupTypeName, HospitalID);
                if (groupMaster != null)
                    IsExists = true;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(IsExists);
        }

        [HttpPost("CreateNewGroupTestMapping")]
        public JsonResult CreateNewGroupTestMapping([FromBody] GroupTestMapping groupTestMapping)
        {
            string Status = "";
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            try
            {
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";

                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                if (HospitalID > 0)
                {
                    groupTestMapping.CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));
                    groupTestMapping.ModifiedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));
                    groupTestMapping.CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                    groupTestMapping.ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                    groupTestMapping.HospitalID = HospitalID;

                    bool isTestExists = _groupRepo.IsGroupTestMappingExists(groupTestMapping.TestId, groupTestMapping.GroupId, HospitalID,groupTestMapping.ClinicID);
                    if (!isTestExists)
                    {
                        int Result = _groupRepo.CreateNewGroupTestMapping(groupTestMapping);
                        if (Result > 0)
                            Status = "Save Success";
                        else
                            Status = "Error";
                    }
                    else
                    {
                        int Result = _groupRepo.UpdateGroupTestMappingbyID(groupTestMapping);
                        if (Result > 0)
                            Status = "Save Success";
                        else
                            Status = "Error";
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(Status);
        }

        [HttpPost("OnTestOPRateChange")]
        public JsonResult OnTestOPRateChange([FromBody] GroupTestMapping groupTestMapping)
        {
            string Status = "";
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            try
            {
                _orderRepo.UpdateTestRateInAll(groupTestMapping.TestId, groupTestMapping.GroupOPRate);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(Status);
        }
        [HttpPost("ApplyPercentageToAll")]
        public JsonResult ApplyPercentageToAll([FromBody] GroupTestMapping groupTestMapping)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            bool IsApplied = false;
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            try
            {
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";

                groupTestMapping.CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));
                groupTestMapping.ModifiedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));
                groupTestMapping.CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                groupTestMapping.ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                groupTestMapping.HospitalID = HospitalID;
                IsApplied = _groupRepo.ApplyPercentageToAll(groupTestMapping);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(IsApplied);
        }

        [HttpGet("DeleteGroupMappedService")]
        public JsonResult DeleteGroupMappedService(long GroupId, long TestId)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<TestView> lstResult = new List<TestView>();
            try
            {
                int Result = _groupRepo.DeleteGroupMappedService(GroupId, TestId, HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpGet("GetMappedGroupMaster")]
        public JsonResult GetMappedGroupMaster(long GroupId, int GroupTypeId)
        {
            List<GroupMaster> lstGroupMaster = new List<GroupMaster>();
            long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            try
            {
                lstGroupMaster = _groupRepo.GetMappedGroupMaster(GroupId, GroupTypeId, ClinicID, HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstGroupMaster);
        }
        [HttpPost("CopyTestMapping")]
        public JsonResult CopyTestMapping(GroupTestMapping groupTestMapping)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            bool IsCopied = false;
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            try
            {
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";

                groupTestMapping.CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));
                groupTestMapping.CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                groupTestMapping.IsActive = true;
                groupTestMapping.HospitalID = HospitalID;

                IsCopied = _groupRepo.CopyTestMapping(groupTestMapping);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(IsCopied);
        }
        [HttpGet("GetGroupDetailsByPatientID")]
        public JsonResult GetGroupDetailsByPatientID(string PatientID)
        {
            List<PatientRegistrationDetails> lstresult = new List<PatientRegistrationDetails>();
            long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            try
            {
                lstresult = _groupRepo.GetGroupDetailsByPatientID(PatientID, HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstresult);
        }
        private static DateTime getDataformat(string DateValue, DateTime date)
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

        [HttpGet("GetCompanyDueBillByDate")]
        public List<OrderHeader> GetCompanyDueBillByDate(long GroupId, string FromDate, string ToDate, string BillType,string ClinicIds)
        {
            List<OrderHeader> lstResult = new List<OrderHeader>();
            try
            {
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));

                if (string.IsNullOrWhiteSpace(FromDate))
                {
                    //string StartDate = _groupRepo.GetCorporateFromDateByCompany(GroupId);
                    //if (StartDate != "")
                    //    FromDate = StartDate;
                    //else
                    FromDate = ToDate;
                }
                DateTime ExDate = DateTime.Now;
                DateTime EffetvieDate = getDataformat(FromDate, ExDate);
                DateTime EffetvieToDate = getDataformat(ToDate, ExDate);
                string FDate = EffetvieDate.ToString("yyyy-MM-dd " + " " + "00:00:00");
                string TDate = EffetvieToDate.ToString("yyyy-MM-dd" + " " + "23:59:59");
                if (BillType == "OP")
                {
                    lstResult = _groupRepo.GetCompanyDueBillByDate(GroupId, FDate, TDate, Hospitalid,ClinicIds);
                }
                else if (BillType == "IP")
                {
                    lstResult = _groupRepo.GetCompanyDueBillByDateFromIP(GroupId, FDate, TDate, Hospitalid, ClinicIds);
                }
                else if (BillType == "Pharmacy")
                {
                    lstResult = _groupRepo.GetCompanyDueBillByDateFromPharmacy(GroupId, FDate, TDate, Hospitalid, ClinicIds);
                }
                else if (BillType == "Corporate")
                {
                    lstResult = _groupRepo.GetCorporateDueBillByDate(GroupId, FDate, TDate, Hospitalid,ClinicIds);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        [HttpPost("CompanyInvoiceCreation")]
        public JsonResult CompanyInvoiceCreation([FromBody] CompanyInvoiceView companyInvoice)
        {
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            HospitalMaster HospitalMaxIDList = new HospitalMaster();
            long MaxCompanyInvoiceID = 0;
            string BatchNumber = "";
            try
            {
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";

                DateTime ExDate = DateTime.Now;
                DateTime EffetvieDate = getDataformat(companyInvoice.FromDate, ExDate);
                DateTime EffetvieToDate = getDataformat(companyInvoice.ToDate, ExDate);
                string FDate = EffetvieDate.ToString("yyyy-MM-dd " + " " + "00:00:00");
                string TDate = EffetvieToDate.ToString("yyyy-MM-dd" + " " + "23:59:59");
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
                if (companyInvoice.CompanyDtls.Count > 0)
                {
                    decimal BillAmount = companyInvoice.CompanyDtls.Sum(x => x.BillAmount);
                    //long MaxNumber = _groupRepo.CompanyInvoiceMaxNumber(Hospitalid);
                    if (string.IsNullOrWhiteSpace(companyInvoice.ReUseBatchID) || companyInvoice.ReUseBatchID == "0")
                    {
                        HospitalMaxIDList = _hospitalRepo.GetMaxIDByHospital(Hospitalid);
                        MaxCompanyInvoiceID = HospitalMaxIDList.MaxCompanyInvoiceID + 1;
                        BatchNumber = MakeIntoSequence(MaxCompanyInvoiceID, 4);
                    }
                    else
                    {
                        BatchNumber = companyInvoice.ReUseBatchID;
                    }

                    CompanyInvoiceHdrInfo companyInvoiceHdrInfo = new CompanyInvoiceHdrInfo()
                    {
                        HIS_TotalValue = BillAmount,
                        HIS_FromDate = FDate,
                        HIS_ToDate = TDate,
                        HIS_IsSendtoClaim = true,
                        HIS_SendClaimAmt = BillAmount,
                        HIS_IsReceiveClaim = false,
                        HIS_ReceiveClaimAmt = 0,
                        HIS_CurrentPendingAmt = BillAmount,
                        HIS_ClaimPendingAmt = BillAmount,
                        HIS_ClaimDeduction = 0,
                        HIS_ClaimWriteoff = 0,
                        HIS_ClaimType = companyInvoice.HIS_ClaimType,
                        HIS_ClaimComments = "",
                        HIS_Active = true,
                        HIS_CreateDt = timezoneUtility.Gettimezone(Timezoneid),
                        HIS_CREATEDBY = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                        HIS_MODIFYBY = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                        HIS_MODIFYDATE = timezoneUtility.Gettimezone(Timezoneid),
                        HIS_ClaimTransType = "",
                        HIS_TransReferenceNo = "",
                        HIS_BatchID = BatchNumber,
                        CompanyID = companyInvoice.CompanyId,
                        HospitalID = Hospitalid,
                        ClinicID=ClinicID
                    };
                    bool isSuccessHdr = _groupRepo.InsertNewCompanyInvoice(companyInvoiceHdrInfo);
                    if (isSuccessHdr)
                    {
                        if (string.IsNullOrWhiteSpace(companyInvoice.ReUseBatchID) || companyInvoice.ReUseBatchID == "0")
                        {
                            _hospitalRepo.UpdateMaxOrderIDByHospital(MaxCompanyInvoiceID, Hospitalid, "CompanyInvoiceID");
                        }

                        for (int count = 0; count < companyInvoice.CompanyDtls.Count; count++)
                        {
                            int RowCount = count;
                            DateTime BillCreateDate = getDataformat(companyInvoice.CompanyDtls[count].CreateDt, ExDate);
                            string CreateDate = BillCreateDate.ToString("yyyy-MM-dd");
                            CompanyInvoiceDtlInfo companyInvoiceDtlInfo = new CompanyInvoiceDtlInfo()
                            {
                                HIS_BatchID = companyInvoiceHdrInfo.HIS_BatchID,
                                HIS_BillNO = companyInvoice.CompanyDtls[count].OrderID,
                                HIS_PatientID = companyInvoice.CompanyDtls[count].OrderPatientID,
                                HIS_BillAMT = companyInvoice.CompanyDtls[count].BillAmount,
                                HIS_BillActive = true,
                                HIS_Active = true,
                                HIS_CreateDt = timezoneUtility.Gettimezone(Timezoneid),
                                HIS_CREATEDBY = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                HIS_MODIFYBY = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                HIS_MODIFYDATE = timezoneUtility.Gettimezone(Timezoneid),
                                HIS_BILLRECEIVEAMT = companyInvoice.CompanyDtls[count].BillAmount,
                                HIS_TransHrdSeqID = companyInvoiceHdrInfo.HIS_TransID,
                                BillDate = CreateDate,
                                HIS_ReceiveClaimAmt = 0,
                                HIS_CurrentPendingAmt = companyInvoice.CompanyDtls[count].BillAmount,
                                HIS_ClaimDeduction = 0,
                                HIS_ClaimWriteoff = 0,
                                HIS_ClaimTransType = "",
                                HIS_TransReferenceNo = ""
                            };

                            if (companyInvoice.HIS_ClaimType == "IP")
                            {
                                _finalBillRepo.UpdateFinalBillClaimByBillNo(companyInvoiceDtlInfo.HIS_BillNO, true,
                                    companyInvoiceHdrInfo.HIS_BatchID, companyInvoice.CompanyDtls[count].BillAmount);
                            }

                            int Result = _groupRepo.InsertCompanyInvoiceDtl(companyInvoiceDtlInfo);
                        }
                    }

                    if (!string.IsNullOrWhiteSpace(companyInvoice.ReUseBatchID) || companyInvoice.ReUseBatchID == "0")
                    {
                        _groupRepo.UpdateReuseByCompanyBatch(companyInvoice.ReUseBatchID, Hospitalid);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(BatchNumber);
        }
        private string MakeIntoSequence(long i, int total_length)
        {
            string output = i.ToString();
            int length_minus_prefix = total_length - output.Length;
            while (output.Length < total_length)
                output = "0" + output;
            return output;
        }
        [HttpGet("GetCompanyInvoiceMasterByHospital")]
        public IActionResult GetCompanyInvoiceMasterByHospital(string? FromDate, string ToDate, long CompanyID, string ClaimType, long ClinicID)
        {
            List<CompanyInvoiceHdrInfo> lstResult = new List<CompanyInvoiceHdrInfo>();
            List<CompanyInvoiceHdrInfo> lstbillResult = new List<CompanyInvoiceHdrInfo>();
            try
            {
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                long ClinicId = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
                if (string.IsNullOrWhiteSpace(FromDate))
                {
                    string StartDate = _groupRepo.GetCompanyFromDateByID(CompanyID, Hospitalid);
                    if (StartDate != "")
                        FromDate = StartDate;
                    else
                        FromDate = ToDate;
                }
                DateTime ExDate = DateTime.Now;
                DateTime EffetvieDate = getDataformat(FromDate, ExDate);
                DateTime EffetvieToDate = getDataformat(ToDate, ExDate);
                string FDate = EffetvieDate.ToString("yyyy-MM-dd " + " " + "00:00:00");
                string TDate = EffetvieToDate.ToString("yyyy-MM-dd" + " " + "23:59:59");
                            
                    if (CompanyID > 0)
                    {
                       lstResult = _groupRepo.GetCompanyInvoiceMasterByID(Hospitalid, FDate, TDate, CompanyID, ClaimType, ClinicID);
                    lstbillResult = _groupRepo.GetCompanyInvoiceMasterByIDForBillingClinic(Hospitalid, FDate, TDate, CompanyID, ClaimType, ClinicId);
                    }                        
                    else
                    {
                      lstResult = _groupRepo.GetCompanyInvoiceMasterByHospital(Hospitalid, FDate, TDate, ClaimType, ClinicID);
                      lstbillResult = _groupRepo.GetCompanyInvoiceMasterByHospitalForBillingClinic(Hospitalid, FDate, TDate, ClaimType, ClinicId);
                    }             
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            //return lstResult;
            return Json(new
            {
                Invoicegrouper = lstResult,
                Invoicebilling = lstbillResult
            });
        }
        [HttpGet("GetCompanyInvoiceDtlByBatch")]
        public List<CompanyInvoiceDtlInfo> GetCompanyInvoiceDtlByBatch(string Batch, long ClinicId)
        {
            List<CompanyInvoiceDtlInfo> lstResult = new List<CompanyInvoiceDtlInfo>();
            long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            //long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
            lstResult = _groupRepo.GetBatchClinicId(Batch, Hospitalid);
            try
            {
                if (lstResult[0].ClinicID == ClinicId)
                {
                    lstResult = _groupRepo.GetCompanyInvoiceDtlByBatch(Batch, Hospitalid);
                }
                else
                {
                    lstResult = _groupRepo.GetCompanyInvoiceDtlByBatchForBillingClinic(Batch, Hospitalid, ClinicId);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        [HttpGet("GetPrintDetailsByInvoiceBill")]
        public JsonResult GetPrintDetailsByInvoiceBill(long BillNo)
        {
            List<CompanyInvoiceDtlInfo> lstResult = new List<CompanyInvoiceDtlInfo>();
            List<OrderDetails> lstOrderDetails = new List<OrderDetails>();
            List<OrderDetails> OrderDetails = new List<OrderDetails>();
            List<IPOrderDtl> IPOrderDetails = new List<IPOrderDtl>();
            List<HospitalMaster> lstHospital = new List<HospitalMaster>();
            List<GroupMaster> lstGroup = new List<GroupMaster>();
            List<MyPatient> lstPatient = new List<MyPatient>();
            try
            {
                long OrderId = 0;
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));               
                lstResult = _groupRepo.GetCompanyInvioceDetailByBillNo(BillNo, Hospitalid);
               
               if (lstResult.Count() > 0)
                {
                    lstGroup = _groupRepo.GetGroupMasterById(lstResult[0].CompanyID, ClinicID, Hospitalid);
                    for (int i = 0; i < lstResult.Count(); i++)
                    {
                        OrderId = lstResult[i].HIS_BillNO;
                        lstOrderDetails = _orderRepo.GetOrderDetails(OrderId);
                        OrderDetails.AddRange(lstOrderDetails);
                    }
                }
                else
                {
                    OrderId = BillNo;
                    lstOrderDetails = _orderRepo.GetOrderDetails(OrderId);
                    OrderDetails.AddRange(lstOrderDetails);
                    if (lstOrderDetails.Count > 0)
                    {
                        lstGroup = _groupRepo.GetGroupMasterById(lstOrderDetails[0].GroupId, ClinicID, Hospitalid);
                    }
                }
              
                lstPatient = _orderRepo.GetOrderPatientlist(OrderId, Hospitalid);
                if (lstPatient.Count > 0)
                {
                    lstPatient[0].UserName = Encrypt_Decrypt.Decrypt(lstPatient[0].UserName);
                }
                if (lstPatient[0].PatientID != null)
                {
                    lstHospital = _hospitalRepo.GetHospitalDetails(Hospitalid, lstPatient[0].PatientID);
                }
                else
                {
                    lstHospital = _hospitalRepo.GetHospitalDetails(Hospitalid);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new
            {
                InvoiceHeader = lstResult,
                OrderDetails = OrderDetails,
                Hospital = lstHospital,
                GroupMaster = lstGroup,
                lstPatient = lstPatient
            });
        }
        [HttpGet("GetIPPrintDetailsByInvoiceBill")]
        public JsonResult GetIPPrintDetailsByInvoiceBill(long FinalBillNo)
        {
            string PrintResult = "";
            try
            {
                PrintResult = GetIPFinalBillReprintByBillNo(FinalBillNo);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(PrintResult);
        }
        //[HttpGet("GetIPFinalBillReprintByBillNo")]
        private string GetIPFinalBillReprintByBillNo(long FinalBillNo)
        {
            string PrintResult = "";
            StringBuilder sb = new StringBuilder();
            List<MyPatient> lstresult = new List<MyPatient>();
            List<HospitalMaster> lstHospital = new List<HospitalMaster>();
            List<IPStatementView> lstStatement = new List<IPStatementView>();
            List<ServiceCategory> lstService = new List<ServiceCategory>();
            List<BedDetailsView> lstHeader = new List<BedDetailsView>();
            List<IPStatementView> lstResults = new List<IPStatementView>();
            List<IPStatementView> lstAdvance = new List<IPStatementView>();
            List<IPFinalBillDeatils> lstFinalBillDeatils = new List<IPFinalBillDeatils>();
            List<BedDetailsView> lstBedStatus = new List<BedDetailsView>();
            List<CompanyInvoiceDtlInfo> lstInvoice = new List<CompanyInvoiceDtlInfo>();
            int tothour = 0;
            int totmin = 0;
            int totday = 0;
            string Result = "";
            string Intime = "";
            string In_date = "";
            string Out_date = "";
            string Outtime = "";
            decimal TotalDebitAmt = 0;
            decimal TotalCreditAmt = 0;
            decimal TotCreditAmt = 0;
            decimal TotQtyCreditAmt = 0;
            string html = "";
            string BedParticular = "";
            string PatID = ""; long AdmitID = 0; bool IsAutobed = false;
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstInvoice = _groupRepo.GetCompanyInvioceDetailByBillNo(FinalBillNo, HospitalID);

                lstFinalBillDeatils = _finalBillRepo.GetFinalBillDetailsByBillNo(FinalBillNo, HospitalID);
                if (lstFinalBillDeatils.Count > 0)
                {
                    PatID = lstFinalBillDeatils[0].HIS_IP_FINALOrderPatID;
                    AdmitID = lstFinalBillDeatils[0].HIS_IP_FINALADMISSIONID;
                    IsAutobed = lstFinalBillDeatils[0].HIS_Autobed;

                    lstHospital = _hospitalRepo.GetHospitalDetails(HospitalID);
                    lstresult = _orderRepo.GetStatementPatientlist(PatID, HospitalID,AdmitID);
                    lstService = _labsetupRepo.GetAllServiceCategory(HospitalID);
                    lstStatement = _orderRepo.GetIPStatementAdvance(PatID, AdmitID, HospitalID);
                    lstAdvance = _orderRepo.GetIPStatementAdvance(PatID, AdmitID, HospitalID);
                    lstBedStatus = _orderRepo.GetIPStatementBedDetails(PatID, AdmitID, HospitalID);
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
                    if (IsAutobed == true)
                    {
                        lstHeader = _orderRepo.GetIPStatementBedDetails(PatID, AdmitID, HospitalID);
                        if (lstHeader.Count > 0)
                        {

                            for (int i = 0; i < lstHeader.Count; i++)
                            {
                                Intime = lstHeader[i].HIS_IP_BED_INTIME.ToString();
                                Outtime = lstHeader[i].HIS_IP_BED_OUT_TIME.ToString();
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
                                int sec1 = Convert.ToInt32(b[1]);
                                DateTime locatOutdate = new DateTime(year1, month1, date1, hour1, min1, sec1);
                                TimeSpan time = locatOutdate.Subtract(locatIndate);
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
                                else if (totmin > 1)
                                {
                                    totday = totday + 1;
                                }
                                string Days = "";
                                Days = Days + totday.ToString();
                                lstHeader[i].Totalhours = Days;
                                lstHeader[i].OUTDATE = Out_date;
                            }
                            IPStatementView iPStatementView = new IPStatementView();
                            iPStatementView.PARTICULARS = "Bed Charges from " + In_date + " To " + Out_date + "";
                            iPStatementView.DATE = "";
                            iPStatementView.DEBITAMOUNT = 0;
                            iPStatementView.CREDITAMOUNT = totday * lstHeader[0].HIS_M_Category_Rate;
                            iPStatementView.AdmitID = Convert.ToInt32(AdmitID);
                            iPStatementView.PatientID = PatID;
                            iPStatementView.OrderID = lstStatement[0].OrderID;
                            lstStatement.Add(iPStatementView);
                            BedParticular = "Bed Charges from " + In_date + " To " + Out_date + "";
                        }
                    }
                    var imageString = "";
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
                    var Pin = lstHospital[0].Pin; // suren 
                    var HospitalLandlineNo=lstHospital[0].HospitalLandlineNo;// suren 
                    var HospitalLandlineNo1=lstHospital[0].HospitalLandlineNo1;// suren 

                    if (lstHospital[0].HospitalLogo != null)
                    {
                        imageString = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(lstHospital[0].HospitalLogo));
                    }
                    sb.Append(@"<table style='width:100%;'>");
                    sb.Append(@"<tr>");
                    //sb.Append(@"<td style = 'width:20%'>");
                    //sb.Append(@"<table>");
                    ////sb.Append(@"<tr>");
                    ////sb.Append(@"<td  style='border-left-color: white;border-right-color: white;border-top-color: white;'><img src='" + HospitalLogoUrl + "' width='90%' style='margin-left: 25px;'></td>");
                    ////sb.Append(@"</tr>");
                    //sb.Append(@"</table>");
                    sb.Append(@"</td>");
                    sb.Append(@"<td style = 'width:60%'>");
                    sb.Append(@"<table style='width:35%;'>");
                    sb.Append(@"<tr>");
                    sb.Append(@"<td style='text-align:left;font-size:20px;width:100%;'>" + HospitalName + "</td>"); // suren 
                    sb.Append(@"</tr>");
                    sb.Append(@"<tr>");
                    sb.Append(@"<td style='text-align:left;font-size:15px;width:100%;'>" + HospitalAddress + "</td>");
                    sb.Append(@"</tr>");
                    sb.Append(@"<tr>");
                    sb.Append(@"<td style='text-align:left;font-size:15px;width:100%;'>" + HospitalAddress1 +","+ HospitalAddress2 + "</td>");
                    sb.Append(@"</tr>");
                    if (Pin != "" || City != "")
                    {
                        sb.Append(@"<tr>");
                        if (Pin != "" && City != "")
                        {
                            sb.Append(@"<td style='text-align:left;font-size:15px;width:100%;'>" + City + "-" + Pin + "</td> ");
                        }
                        else if (Pin != "")
                        {
                            sb.Append(@"<td style='text-align:left;font-size:15px;width:100%;'>" + Pin + "</td> ");
                        }
                        else if (City != "")
                        {
                            sb.Append(@"<td style='text-align:left;font-size:15px;width:100%;'>" + City + "</td> ");
                        }
                        sb.Append(@"</tr>");
                    }


                    var NABL = false;
                    sb.Append(@"</table>");
                    sb.Append(@"</td>");
                    sb.Append(@"<td style = 'width:33%'>");
                    sb.Append(@"<table ");

                    sb.Append(@"<tr>");
                    sb.Append(@"<td style='text-align:left;font-size:15px;width:100%;'>Tel: " + HospitalLandlineNo + "," + HospitalLandlineNo1 + "," + HospitalMobileNo + "</td>");
                    sb.Append(@"</tr>");
                    //if (HospitalEmail != "" || HospitalWebsite != "") {
                    if (HospitalEmail != "")
                    {
                        sb.Append(@"<tr>");
                        sb.Append(@"<td style='text-align:left;font-size:15px;width:100%;'>Email:");
                        sb.Append(@"" + HospitalEmail);
                        sb.Append(@"</td>");
                        sb.Append(@"</tr>");
                    }
                    if (HospitalWebsite != "")
                    {
                        sb.Append(@"<tr>");
                        sb.Append(@"<td style='text-align:left;font-size:15px;width:100%;'>");
                        sb.Append(@"" + HospitalWebsite);
                        sb.Append(@"</td>");
                        sb.Append(@"</tr>");
                    }
                    //sb.Append(@"<table> ");
                    sb.Append(@"</td>"); // suren 
                    //sb.Append(@"<tr>");

                    sb.Append(@"</table>");
                    sb.Append(@"</table>");
                    #region Table1
                    sb.Append("<table  style='border:1px solid gray;float:left;font-size:16px;width:50%;border-collapse:collapse;'>");

                    if (lstInvoice.Count > 0)
                    {
                        sb.Append("<tr style='height:1px;border:1px solid gray;'><td>Batch No</td>");
                        sb.Append("<td>:</td>");
                        sb.Append("<td style='font-size:13px;'>" + lstInvoice[0].HIS_BatchID + "</td> </tr>");
                    }

                    sb.Append("<tr style='height:1px;border:1px solid gray;'><td>UHID No</td>");
                    sb.Append("<td>:</td>");
                    sb.Append("<td style='font-size:13px;'>" + lstresult[0].PatientID + "</td> </tr>");
                    sb.Append("<tr style='height:1px;border:1px solid gray;'><td>Patient Name</td> ");
                    sb.Append("<td>:</td>");
                    sb.Append("<td style='font-size:13px;'>" + lstresult[0].FirstName + "</td> </tr>");
                    sb.Append("<tr style='height:1px;border:1px solid gray;'><td>Sex/Age</td>");
                    sb.Append("<td>:</td>");
                    sb.Append("<td style='font-size:13px;'>" + lstresult[0].Gender + " /" + lstresult[0].Age + "</td></tr>");
                    sb.Append("<tr style='height:1px;border:1px solid gray;'><td>Admit Date</td>");
                    sb.Append("<td>:</td>");
                    sb.Append("<td style='font-size:13px;'>" + lstresult[0].BillDate + " </td></tr>");
                    sb.Append("<tr style='height:1px;border:1px solid gray;'>");
                    sb.Append("<td>Bill No</td>");
                    sb.Append("<td>:</td>");
                    sb.Append("<td style='font-size:13px;'>" + lstFinalBillDeatils[0].HIS_IP_FINALBILLID + " </td></tr>");
                    sb.Append("<tr style='height:1px;border:1px solid gray;'>");
                    sb.Append("<td>Cell No </td>");
                    sb.Append("<td>:</td>");
                    sb.Append("<td style='font-size:13px;'>" + lstresult[0].MobileNumber + " </td>");
                    sb.Append("</tr>");
                    sb.Append("<tr style='height:1px;border:1px solid gray;'>");
                    sb.Append("<td>Consultant Name</td>");
                    sb.Append("<td>:</td>");
                    sb.Append("<td style='font-size:13px;'>" + lstresult[0].DoctorName + "</td>");
                    sb.Append("</tr>");

                    #endregion

                    #region table2

                    sb.Append("<table style='border:1px solid gray;font-size:16px;width:50%;border-collapse:collapse;border-right: 1px solid gray;'>");

                    if (lstInvoice.Count > 0)
                    {
                        sb.Append("<tr style='height:1px;border:1px solid gray;'>");
                        sb.Append("<td>Batch Date</td>");
                        sb.Append("<td>:</td>");
                        sb.Append("<td style='font-size:13px;'>" + lstInvoice[0].BillingDate + " </td>");
                    }

                    sb.Append("<tr style='height:1px;border:1px solid gray;'>");
                    sb.Append("<td>Admit ID</td>");
                    sb.Append("<td>:</td>");
                    sb.Append("<td style='font-size:13px;'>" + lstresult[0].BillNo + " </td>");
                    sb.Append("</tr>");
                    sb.Append("<tr style='height:1px;border:1px solid gray;'>");
                    sb.Append("<td>Room No</td>");
                    sb.Append("<td>:</td>");
                    sb.Append("<td style='font-size:13px;'>" + lstresult[0].RoomNo + " </td>");
                    sb.Append("</tr>");
                    sb.Append("<tr style='height:1px;border:1px solid gray;'>");
                    sb.Append("<td>Address</td>");
                    sb.Append("<td>:</td>");
                    sb.Append("<td style='font-size:13px;'>" + lstresult[0].PatientAddress + " </td>");
                    sb.Append("</tr>");
                    sb.Append("<tr style='height:1px;border:1px solid gray;'>");
                    sb.Append("<td>Discharge Date</td>");
                    sb.Append("<td>:</td>");
                    sb.Append("<td style='font-size:13px;'>" + lstresult[0].ClinicalDisDateTime + " </td>");
                    sb.Append("</tr>");
                    sb.Append("<tr style='height:1px;border:1px solid gray;'>");
                    sb.Append("<td>Bill Date </td>");
                    sb.Append("<td>:</td>");
                    sb.Append("<td style='font-size:13px;'>" + lstFinalBillDeatils[0].HIS_IP_CreateDTtm + "</td>");
                    sb.Append("</tr>");
                    sb.Append("<tr style='height:1px;border:1px solid gray;'>");
                    sb.Append("<td>Discharge Type</td>");
                    sb.Append("<td>:</td>");
                    sb.Append("<td style='font-size:13px;'>" + lstresult[0].DischargeType + "</td>");
                    sb.Append("</tr>");
                    sb.Append("<tr style='height:20px;border:1px solid gray;'>");
                    sb.Append("<td></td>");
                    sb.Append("</tr>");
                    sb.Append("</table>");
                    #endregion
                    sb.Append("</br>");
                    sb.Append("<table style='width:95%'>");
                    sb.Append("<tr>");
                    sb.Append("<td colspan='8' style='border-top:1px solid gray '></td>");
                    sb.Append("</tr>");

                    sb.Append("<tr style='border-collapse:collapse;border:1px solid gray;'>");
                    sb.Append("<td style='font-size:12px;width:23%;'>SNO</td>");
                    //sb.Append("<td style='font-size:12px;width:10%;' >DATE</td>");
                    sb.Append("<td style='font-size:12px;width:32%;'>PARTICULARS</td>");
                    sb.Append("<td style='font-size:12px;width:19%;'>AMOUNT</td>");
                    sb.Append("<td style='font-size:12px;width:25%;'>QUANTITY</td>");
                    sb.Append("<td style='font-size:12px;width:4%;'>TOT.AMOUNT</td>");
                    sb.Append("</tr>");
                    sb.Append("<tr>");
                    sb.Append(" <td colspan='8' style='border-top:1px solid gray '></td>");
                    sb.Append("</tr>");
                    sb.Append("</table>");
                    int SNO = 0;
                    for (int i = 0; i < lstStatement.Count; i++)
                    {
                        lstResults = _orderRepo.GetIPFinalStatementServicewiseView(PatID, AdmitID, HospitalID, lstStatement[i].ServiceID);

                        if (lstResults.Count > 0)
                        {
                            html += "<table style='width:95%;'>";
                            html += "<tr>";
                            html += "<td>";
                            html += "<table style='width:100%;'>";
                            html += "<tr>";
                            if (lstStatement[i].PARTICULARS == BedParticular)
                                html += "<td style='font-size:14px;width:90%;font-size: 16px;font-weight: 700;'><u>Bed Charges</u></td> ";
                            else
                                html += "<td style='font-size:14px;width:90%;font-size: 16px;font-weight: 700;'><u>" + lstStatement[i].PARTICULARS + "</u></td> ";
                            html += "</tr>";
                            html += "</table>";
                            html += "</td>";
                            html += "</tr>";
                            html += "</table>";

                            html += "<table style='width:95%;border-collapse:collapse;'>";
                            for (int j = 0; j < lstResults.Count; j++)
                            {
                                SNO = SNO + 1;
                                html += "<tr style='height:1px;border:1px solid gray;'>";
                                html += "<td style='font-size:12px;width:2%;border:1px solid gray;'>" + SNO + "</td> ";
                                //html += "<td style='font-size:12px;width:6%;border:1px solid gray;'>" + lstResults[j].DATE + "</td> ";
                                html += "<td style='font-size:12px;width:32%;border:1px solid gray;'>" + lstResults[j].TestName + "</td> ";
                                html += "<td style='font-size:12px;width:14%;text-align: right;border:1px solid gray;'>" + lstResults[j].CREDITAMOUNT + "</td> ";
                                html += "<td style='font-size:12px;width:14%;text-align: center;border:1px solid gray;'>" + lstResults[j].IPOrderQty + "</td> ";
                                html += "<td style='font-size:12px;width:14%;text-align: right;border:1px solid gray;'>" + lstResults[j].TOTALCREDITAMOUNT + "</td> ";
                                html += "</tr>";
                                TotalCreditAmt = TotalCreditAmt + lstResults[j].CREDITAMOUNT;
                                TotalDebitAmt = TotalDebitAmt + lstResults[j].DEBITAMOUNT;
                                TotQtyCreditAmt = TotQtyCreditAmt + lstResults[j].TOTALCREDITAMOUNT;
                            }
                            decimal ServiceAmt = lstResults.Sum(x => x.CREDITAMOUNT);
                            decimal TotalServiceAmt = lstResults.Sum(x => x.TOTALCREDITAMOUNT);
                            html += "<tr style='height:1px'>";
                            html += "<td style='width:2%;font-size:12px;border:1px solid gray;'></td>";
                            html += "<td style='width:32%;font-size:12px;text-align: right;border:1px solid gray;'>TOTAL</td>   ";
                            html += " <td style='width:14%;font-size:12px;text-align: right;border:1px solid gray;'>" + ServiceAmt + "</td> ";
                            html += "<td style='font-size:12px;width:6%;border:1px solid gray;'></td> ";
                            html += " <td style='width:14%;font-size:12px;text-align: right;border:1px solid gray;'>" + TotalServiceAmt + "</td> ";
                            html += "</tr>";
                            html += "</table>";
                        }
                        else
                        {
                            SNO = 0;
                            if (lstStatement[i].PARTICULARS == BedParticular)
                            {
                                html += "<table style='width:95%;'>";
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

                                html += "<table style='width:95%;border-collapse:collapse;'>";
                                SNO = SNO + 1;
                                html += "<tr style='height:1px'>";
                                html += "<td style='font-size:12px;width:2%;border:1px solid gray;'>" + SNO + "</td> ";
                                html += "<td style='font-size:12px;width:6%;border:1px solid gray;'>" + lstStatement[i].DATE + "</td> ";
                                html += "<td style='font-size:12px;width:32%;border:1px solid gray;'>" + lstStatement[i].PARTICULARS + "</td> ";
                                html += "<td style='font-size:12px;width:14%;text-align: right;border:1px solid gray;'>" + lstStatement[i].CREDITAMOUNT + "</td> ";
                                html += "</tr>";
                                TotalCreditAmt = TotalCreditAmt + lstStatement[i].CREDITAMOUNT;
                                TotalDebitAmt = TotalDebitAmt + lstStatement[i].DEBITAMOUNT;
                                decimal ServiceAmt = lstStatement.Sum(x => x.CREDITAMOUNT);

                                html += "<tr style='height:1px'>";
                                html += "<td style='width:2%;font-size:12px;border:1px solid gray;' ></td>";
                                html += "<td style='font-size:12px;width:6%;border:1px solid gray;'></td>   ";
                                html += "<td style='width:32%;font-size:12px;text-align: right;border:1px solid gray;'>TOTAL</td>   ";
                                html += " <td style='width:14%;font-size:12px;text-align: right;border:1px solid gray;'>" + lstStatement[i].CREDITAMOUNT + "</td> ";
                                html += "</tr>";
                                html += "</table>";
                            }
                        }
                    }
                    if (lstAdvance.Count > 0)
                    {
                        html += "<table style='width:95%;'>";
                        html += "<tr>";
                        html += "<td>";
                        html += "<table style='width:100%;'>";
                        html += "<tr>";
                        html += "<td style='font-size:14px;width:90%;'><u>Advance Details</u></td>";
                        html += "</tr>";
                        html += "</table>";
                        html += "</td>";
                        html += "</tr>";
                        html += "</table>";
                        html += "<table style='width:95%;border-collapse:collapse;'>";
                        SNO = 0;
                        for (int count = 0; count < lstAdvance.Count; count++)
                        {
                            SNO = SNO + 1;
                            html += "<tr style='height:1px'>";
                            html += "<td style='font-size:12px;width:2%;border:1px solid gray;'>" + SNO + "</td> ";
                            html += "<td style='font-size:12px;width:6%;border:1px solid gray;'>" + lstAdvance[count].DATE + "</td> ";
                            html += "<td style='font-size:12px;width:32%;border:1px solid gray;'>" + lstAdvance[count].TestName + "</td> ";
                            html += "<td style='font-size:12px;width:14%;text-align:right;border:1px solid gray;'>" + lstAdvance[count].DEBITAMOUNT + "</td> ";
                            html += "</tr>";
                        }
                        decimal ServiceAmt = lstAdvance.Sum(x => x.DEBITAMOUNT);
                        html += "<tr style='height:1px'>";
                        html += "<td style='width:2%;font-size:12px;border:1px solid gray;'></td>";
                        html += "<td style='font-size:12px;width:6%;border:1px solid gray;'></td>   ";
                        html += "<td style='width:32%;font-size:12px;border:1px solid gray;'>TOTAL</td>   ";
                        html += " <td style='width:14%;font-size:12px;text-align: right;border:1px solid gray;'>" + ServiceAmt + "</td> ";
                        html += "</tr>";
                        html += "</table>";
                    }
                    List<IPFinalBillHeader> lstFinalHdr = _finalBillRepo.GetFinalBillHeaderByAdmintID(Convert.ToInt32(AdmitID), HospitalID);
                    if (lstFinalHdr.Count > 0)
                    {
                        html += "<br/><table style='width:95%;border-collapse:collapse;'>";
                        for (int count = 0; count < lstFinalHdr.Count; count++)
                        {
                            decimal Discount = lstFinalHdr[0].HIS_IP_Final_Tot_Disc;
                            decimal Refund = lstFinalHdr[0].HIS_IP_Current_Refund;
                            decimal Pending = lstFinalHdr[0].HIS_CurrentPendingAmount;
                            decimal AdvanceAdjust = lstFinalHdr[0].HIS_ADVANCEADJUSTED;
                            html += "<tr style='height:1px;border:1px solid gray;'>";
                            html += "<td style='text-align: left;border:1px solid gray;'><b>Total Bill Amount</b></td><td style='text-align: right;border:1px solid gray;'><b>" + lstFinalHdr[count].HIS_IP_Final_Amount + "</b></td>";
                            html += "</tr>";
                            html += "<tr style='height:1px;border:1px solid gray;'>";
                            html += "<td style='text-align: left;border:1px solid gray;'><b>Total Advance Received</b></td><td style='text-align: right;border:1px solid gray;'><b>" + AdvanceAdjust + "</b></td>";
                            html += "</tr>";
                            if (Discount > 0)
                            {
                                html += "<tr style='height:1px;border:1px solid gray;'>";
                                html += "<td style='text-align: left;border:1px solid gray;'><b>Discount Amount</b></td><td style='text-align: right;border:1px solid gray;'><b>" + Discount + "</b></td>";
                                html += "</tr>";
                            }
                            //html += "<tr style='height:1px;border:1px solid gray;'>";
                            //html += "<td style='text-align: left;border:1px solid gray;'><b>Grand Total Amount</b></td><td style='text-align: right;border:1px solid gray;'><b>" + lstFinalHdr[count].HIS_IP_Final_NetAmt + "</b></td>";
                            //html += "</tr>";
                            html += "<tr style='height:1px;border:1px solid gray;'>";
                            html += "<td style='text-align: left;border:1px solid gray;'><b>Collected Amount</b></td><td style='text-align: right;border:1px solid gray;'><b>" + lstFinalHdr[count].ReceivedAmount + "</b></td>";
                            html += "</tr>";
                            if (Pending > 0)
                            {
                                html += "<tr style='height:1px;border:1px solid gray;'>";
                                html += "<td style='text-align: left;border:1px solid gray;'><b>Pending To Pay</b></td><td style='text-align: right;border:1px solid gray;'><b>" + Pending + "</b></td>";
                                html += "</tr>";
                            }
                            if (Refund > 0)
                            {
                                html += "<tr style='height:1px;border:1px solid gray;'>";
                                html += "<td style='text-align: left;border:1px solid gray;'><b>Refund Amount</b></td><td style='text-align: right;border:1px solid gray;'><b>" + Refund + "</b></td>";
                                html += "</tr>";
                            }
                        }
                        html += "</table>";
                    }
                    if (lstStatement.Count() > 0)
                    {
                        html += "<div style='page-break-after: always;'></div>";
                        html += ("<table style='width:95%'>");
                        html += ("<tr>");
                        html += ("<td colspan='8' style='border-top:1px solid gray '></td>");
                        html += ("</tr>");

                        html += ("<tr style='border-collapse:collapse;border:1px solid gray;'>");
                        html += ("<td style='font-size:12px;width:4%;'>SNO</td>");
                        html += ("<td style='font-size:12px;width:19%;' >Date</td>");
                        html += ("<td style='font-size:12px;width:32%;'>PARTICULARS</td>");
                        html += ("<td style='font-size:12px;width:19%;'>AMOUNT</td>");
                        html += ("<td style='font-size:12px;width:25%;'>QUANTITY</td>");
                        html += ("<td style='font-size:12px;width:4%;'>TOT.AMOUNT</td>");
                        html += ("</tr>");
                        html += ("<tr>");
                        html += (" <td colspan='8' style='border-top:1px solid gray '></td>");
                        html += ("</tr>");
                    }

                    html += ("</table>");
                    int LineHeight = 0;
                    string checkoutdate = "";
                    for (int i = 0; i < lstStatement.Count; i++)
                    {
                        lstResults = _orderRepo.GetIPFinalDetailedStatementServicewiseView(PatID, AdmitID, HospitalID, lstStatement[i].ServiceID);
                        if (lstResults.Count > 0)

                        {
                            LineHeight = LineHeight + 1;
                            html += "<table style='width:95%;'>";
                            html += "<tr>";
                            html += "<td>";
                            html += "<table style='width:100%;'>";
                            html += "<tr>";
                            if (lstStatement[i].PARTICULARS == BedParticular)
                                html += "<td style='font-size:14px;width:90%;font-size: 16px;font-weight: 700;'><u>Bed Charges</u></td> ";
                            else
                                html += "<td style='font-size:14px;width:90%;font-size: 16px;font-weight: 700;'><u>" + lstStatement[i].PARTICULARS + "</u></td> ";
                            html += "</tr>";
                            html += "</table>";
                            html += "</td>";
                            html += "</tr>";
                            html += "</table>";
                            html += "<table style='width:95%;border-collapse:collapse;'>";

                            for (int j = 0; j < lstResults.Count; j++)
                            {
                                LineHeight = LineHeight + 1;
                                SNO = SNO + 1;
                                html += "<tr style='height:1px;border:1px solid gray;'>";
                                html += "<td style='font-size:12px;width:2%;border:1px solid gray;'>" + SNO + "</td> ";
                                html += "<td style='font-size:12px;width:6%;border:1px solid gray;'>" + lstResults[j].DATE + "</td> ";
                                html += "<td style='font-size:12px;width:32%;border:1px solid gray;'>" + lstResults[j].TestName + "</td> ";
                                html += "<td style='font-size:12px;width:14%;text-align: right;border:1px solid gray;'>" + lstResults[j].CREDITAMOUNT + "</td> ";
                                html += "<td style='font-size:12px;width:14%;text-align: center;border:1px solid gray;'>" + lstResults[j].IPOrderQty + "</td> ";
                                html += "<td style='font-size:12px;width:14%;text-align: right;border:1px solid gray;'>" + lstResults[j].TOTALCREDITAMOUNT + "</td> ";
                                html += "</tr>";
                                TotalCreditAmt = TotalCreditAmt + lstResults[j].CREDITAMOUNT;
                                TotalDebitAmt = TotalDebitAmt + lstResults[j].DEBITAMOUNT;
                                TotQtyCreditAmt = TotQtyCreditAmt + lstResults[j].TOTALCREDITAMOUNT;

                                if (LineHeight % 50 == 0 && LineHeight != 0)
                                {
                                    html += "<div style='page-break-after: always;'></div>";
                                    html += ("<table style='width:95%'>");
                                    html += ("<tr>");
                                    html += ("<td colspan='8' style='border-top:1px solid gray'></td>");
                                    html += ("</tr>");

                                    html += ("<tr style='border-collapse:collapse;border:1px solid gray;'>");
                                    html += ("<td style='font-size:12px;width:23%;'>SNO</td>");
                                    html += ("<td style='font-size:12px;width:10%;' >Date</td>");
                                    html += ("<td style='font-size:12px;width:32%;'>PARTICULARS</td>");
                                    html += ("<td style='font-size:12px;width:19%;'>AMOUNT</td>");
                                    html += ("<td style='font-size:12px;width:25%;'>QUANTITY</td>");
                                    html += ("<td style='font-size:12px;width:4%;'>TOT.AMOUNT</td>");
                                    html += ("</tr>");
                                    html += ("<tr>");
                                    html += (" <td colspan='8' style='border-top:1px solid gray'></td>");
                                    html += ("</tr>");
                                    html += ("</table>");

                                }
                            }
                            decimal ServiceAmt = lstResults.Sum(x => x.CREDITAMOUNT);
                            decimal TotalServiceAmt = lstResults.Sum(x => x.TOTALCREDITAMOUNT);

                        }
                    }
                    SNO = 0;
                    decimal TotalBedValue = 0;
                    totday = 0;
                    tothour = 0;
                    totmin = 0;
                    totday = 0;
                    Result = "";
                    Intime = "";
                    In_date = "";
                    Out_date = "";
                    Outtime = "";
                    BedParticular = "";
                    if (lstBedStatus.Count() > 0)
                    {
                        html += "<table style='width:95%;'>";
                        html += "<tr>";
                        html += "<td>";
                        html += "<table style='width:100%;'>";
                        html += "<tr>";
                        html += "<td style='font-size:14px;width:90%;font-size: 16px;font-weight: 700; '><u>Bed Charges</u></td> ";
                        html += "</tr>";
                        html += "</table>";
                        html += "</td>";
                        html += "</tr>";
                        html += "</table>";
                        html += "<table style='width:95%;border-collapse:collapse;'>";

                        for (int i = 0; i < lstHeader.Count; i++)
                        {
                            totday = 0;
                            Intime = lstHeader[i].HIS_IP_BED_INTIME.ToString();
                            Outtime = lstHeader[i].HIS_IP_BED_OUT_TIME.ToString();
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
                            int sec = Convert.ToInt32(b[1]);
                            DateTime locatIndate = new DateTime(year, month, date, hour, min, sec);
                            if (Out_date == "" || Out_date == "01/01/1900" || Out_date == null)
                            {
                                Out_date = DateTime.Now.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                                Outtime = DateTime.Now.ToString("HH:mm:ss");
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
                            int sec1 = Convert.ToInt32(b[1]);
                            DateTime locatOutdate = new DateTime(year1, month1, date1, hour1, min1, sec1);
                            TimeSpan time = locatOutdate.Subtract(locatIndate);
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
                            string chkdate2 = " Day ";
                            string chkhour2 = " Hour And ";
                            string chkMin2 = " Minutes";
                            if (totday > 1)
                                chkdate2 = " Days ";
                            if (tothour > 1)
                                chkhour2 = " Hours And ";
                            if (totmin > 1)
                                chkMin2 = " Minutes";
                            if (tothour > 1)
                            {
                                totday = totday + 1;
                            }
                            else if (totmin > 1)
                            {
                                totday = totday + 1;
                            }
                            lstHeader[i].Totalhours = Convert.ToString(totday);

                            TotalBedValue = Convert.ToDecimal(lstHeader[i].Totalhours) * lstHeader[i].HIS_M_Category_Rate;
                            LineHeight = LineHeight + 1;
                            SNO = SNO + 1;
                            if (Out_date != "" || Out_date != null)
                            {
                                Out_date = "-" + "To :" + Out_date;
                            }
                            else
                            {
                                Out_date = "";
                            }
                            html += "<tr style='height:1px;border:1px solid gray;'>";
                            html += "<td style='font-size:12px;width:2%;border:1px solid gray;'>" + SNO + "</td> ";
                            html += "<td style='font-size:12px;width:30%;border:1px solid gray;'>" + "From :" + In_date + Out_date + "</td> ";
                            html += "<td style='font-size:12px;width:32%;border:1px solid gray;'>" + lstHeader[i].HIS_IP_BEDID + "</td> ";
                            html += "<td style='font-size:12px;width:14%;text-align: right;border:1px solid gray;'>" + lstHeader[i].HIS_M_Category_Rate + "</td> ";
                            html += "<td style='font-size:12px;width:14%;text-align: center;border:1px solid gray;'>" + lstHeader[i].Totalhours + "</td> ";
                            html += "<td style='font-size:12px;width:14%;text-align: right;border:1px solid gray;'>" + TotalBedValue + "</td> ";
                            html += "</tr>";

                            if (LineHeight % 30 == 0 && LineHeight != 0)
                            {
                                html += "<div style='page-break-after: always;'></div>";
                                html += ("<table style='width:95%'>");
                                html += ("<tr>");
                                html += ("<td colspan='8' style='border-top:1px solid gray'></td>");
                                html += ("</tr>");

                                html += ("<tr style='border-collapse:collapse;border:1px solid gray;'>");
                                html += ("<td style='font-size:12px;width:23%;'>SNO</td>");
                                html += ("<td style='font-size:12px;width:10%;' >Date</td>");
                                html += ("<td style='font-size:12px;width:32%;'>PARTICULARS</td>");
                                html += ("<td style='font-size:12px;width:19%;'>AMOUNT</td>");
                                html += ("<td style='font-size:12px;width:25%;'>QUANTITY</td>");
                                html += ("<td style='font-size:12px;width:4%;'>TOT.AMOUNT</td>");
                                html += ("</tr>");
                                html += ("<tr>");
                                html += (" <td colspan='8' style='border-top:1px solid gray'></td>");
                                html += ("</tr>");
                                html += ("</table>");

                            }
                        }

                    }

                    html += "</table>";

                    sb.Append(html);

                    PrintResult = sb.ToString();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return PrintResult;
        }
        [HttpGet("GetPharmacyPrintDetailsByInvoiceBill")]
        public JsonResult GetPharmacyPrintDetailsByInvoiceBill(long BillNo)
        {
            List<BillHeader> billHeaders = new List<BillHeader>();
            List<CashBillDeatilsInfo> cashBillDeatilsInfos = new List<CashBillDeatilsInfo>();
            List<ClientDeatilsInfo> lstClient = new List<ClientDeatilsInfo>();
            List<StoreNameInfo> lstWarehouse = new List<StoreNameInfo>();
            List<CompanyInvoiceDtlInfo> lstInvoice = new List<CompanyInvoiceDtlInfo>();
            List<GroupMaster> lstGroup = new List<GroupMaster>();
            long HospitalId = 0;
            long ClinicID = 0;
            long WarehouseId = 0;
            string StoreName = "";
            try
            {
                HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
                lstInvoice = _groupRepo.GetCompanyInvioceDetailByBillNo(BillNo, HospitalId);
                billHeaders = _cashBillRepo.GetCashBillHeaderByBillNo(BillNo);
                if (billHeaders.Count > 0)
                {
                    string userName = Encrypt_Decrypt.Decrypt(billHeaders[0].UserName.ToString());
                    billHeaders[0].UserName = userName;
                    cashBillDeatilsInfos = _cashBillRepo.GetCashBillDeatilsByBillNo(BillNo);
                    cashBillDeatilsInfos = cashBillDeatilsInfos.GroupBy(c => new { c.PH_CUR_DRUGBRANDNAME, c.PH_CSHDTL_DRUGBATCHNO }).Select(c => c.First()).ToList();

                    StoreName = billHeaders[0].StoreName;
                    lstWarehouse = _clientMasterRepo.GetWarehouseDetailsByName(StoreName, HospitalId);
                    if (lstWarehouse.Count > 0)
                    {
                        WarehouseId = lstWarehouse[0].HIS_PH_STOREMASTER;
                        lstClient = _purchaseOrderRepo.GetClientDetailsByWarehouseId(WarehouseId, HospitalId);
                    }

                    long GroupId = billHeaders[0].PH_CSH_CompanyId;
                    lstGroup = _groupRepo.GetGroupMasterById(GroupId, ClinicID, HospitalId);
                }
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(new
            {
                PrintHeader = billHeaders,
                PrintDeatils = cashBillDeatilsInfos,
                ClientDetails = lstClient,
                InvoiceHeader = lstInvoice,
                GroupMaster = lstGroup
            });
        }
        [HttpGet("GetPrintDetailsByBatchNo")]
        public JsonResult GetPrintDeatilsByBatchNo(string BatchNo, string ClaimType)
        {
            List<CompanyInvoiceDtlInfo> lstResult = new List<CompanyInvoiceDtlInfo>();
            //List<OrderDetails> lstOrderDetails = new List<OrderDetails>();
            List<OrderDetails> OrderDetails = new List<OrderDetails>();
            List<IPFinalBillDeatils> finalBillDeatils = new List<IPFinalBillDeatils>();
            List<HospitalMaster> lstHospital = new List<HospitalMaster>();
            List<GroupMaster> lstGroup = new List<GroupMaster>();
            //List<MyPatient> lstPatientDetails = new List<MyPatient>();
            List<MyPatient> lstPatient = new List<MyPatient>();
            decimal OPtotalAmt = 0;
            try
            {
                long OrderId = 0;
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
                lstResult = _groupRepo.GetBatchClinicId(BatchNo, HospitalID);
                if (lstResult[0].ClinicID == ClinicID)
                {
                    lstResult = _groupRepo.GetPrintCompanyInvioceDetailByBatchId(BatchNo, HospitalID);
                }
                else
                {
                    lstResult = _groupRepo.GetPrintCompanyInvioceDetailByBatchIdForBillingClinic(BatchNo, HospitalID, ClinicID);
                }              
                lstHospital = _hospitalRepo.GetClinicByClinicID(ClinicID);
                //if (lstResult[0].HIS_PatientID != null)
                //{
                //    lstHospital = _hospitalRepo.GetHospitalDetails(HospitalID, lstResult[0].HIS_PatientID);
                //}
                //else
                //{
                //    lstHospital = _hospitalRepo.GetHospitalDetails(HospitalID);
                //}
               
                OPtotalAmt = lstResult.Sum(p => p.HIS_BillAMT);
                if (lstResult.Count() > 0)
                {
                    lstGroup = _groupRepo.GetGroupMasterById(lstResult[0].CompanyID, ClinicID, HospitalID);
                    //for (int i = 0; i < lstResult.Count(); i++)
                    //{
                    //    OrderId = lstResult[i].HIS_BillNO;
                    //    if (ClaimType == "OP")
                    //    {
                    //        OrderDetails.AddRange(_orderRepo.GetOrderDetails(OrderId));
                    //        lstPatient.AddRange(_orderRepo.GetOrderPatientlist(OrderId, HospitalID));
                    //    }
                    //}
                }
            }

            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new
            {
                InvoiceHeader = lstResult,
                OrderDetails = OrderDetails,
                Hospital = lstHospital,
                GroupMaster = lstGroup,
                lstPatient = lstPatient,
                OPtotalAmt = OPtotalAmt,
            });
        }
        [HttpGet("GetIPPrintDetailsByBatchNo")]
        public JsonResult GetIPPrintDetailsByBatchNo(string BatchNo)
        {
            string PrintResult = "";
            StringBuilder sb = new StringBuilder();
            List<CompanyInvoiceDtlInfo> lstInvoice = new List<CompanyInvoiceDtlInfo>();
            List<GroupMaster> lstGroup = new List<GroupMaster>();
            List<HospitalMaster> lstHospital = new List<HospitalMaster>();
            long HospitalID = 0;
            long ClinicID = 0;
            long OrderId = 0;
            try
            {
                HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
                lstHospital = _hospitalRepo.GetHospitalDetails(HospitalID);
                lstInvoice = _groupRepo.GetBatchClinicId(BatchNo, HospitalID);
                if (lstInvoice[0].ClinicID == ClinicID)
                {
                    lstInvoice = _groupRepo.GetPrintIPCompanyInvioceDetailByBatchId(BatchNo, HospitalID);
                }
                else
                {
                    lstInvoice = _groupRepo.GetPrintIPCompanyInvioceDetailByBatchIdForBillingClinic(BatchNo, HospitalID, ClinicID);
                }              
                if (lstInvoice.Count > 0)
                {
                    var imageString = "";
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
                    var HospitalPanNo = lstHospital[0].HospitalPanNo;

                    if (lstHospital[0].HospitalLogo != null)
                    {
                        imageString = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(lstHospital[0].HospitalLogo));
                    }
                    sb.Append(@"<table style='width:100%;'>");
                    sb.Append(@"<tr>");
                    sb.Append(@"<td style = 'width:20%'>");
                    sb.Append(@"<table>");
                    //sb.Append(@"<tr>");
                    //sb.Append(@"<td  style='border-left-color: white;border-right-color: white;border-top-color: white;'><img src='" + HospitalLogoUrl + "' width='90%' style='margin-left: 25px;'></td>");
                    //sb.Append(@"</tr>");
                    sb.Append(@"</table>");
                    sb.Append(@"</td>");
                    sb.Append(@"<td style = 'width:60%'>");
                    sb.Append(@"<table style='width:100%;'>");
                    sb.Append(@"<tr>");
                    sb.Append(@"<td style='text-align:left;font-size:12px;width:100%;'>" + HospitalName + "</td>");
                    sb.Append(@"</tr>");
                    sb.Append(@"<tr>");
                    sb.Append(@"<td style='text-align:left;font-size:12px;width:100%;'>" + HospitalAddress + " " + HospitalAddress1 + "</td>");
                    sb.Append(@"</tr>");
                    if (HospitalAddress2 != "" || City != "")
                    {
                        sb.Append(@"<tr>");
                        if (HospitalAddress2 != "" && City != "")
                        {
                            sb.Append(@"<td style='text-align:left;font-size:12px;width:100%;'>" + HospitalAddress2 + ", " + City + "</td> ");
                        }
                        else if (HospitalAddress2 != "")
                        {
                            sb.Append(@"<td style='text-align:left;font-size:12px;width:100%;'>" + HospitalAddress2 + "</td> ");
                        }
                        else if (City != "")
                        {
                            sb.Append(@"<td style='text-align:left;font-size:12px;width:100%;'>" + City + "</td> ");
                        }
                        sb.Append(@"</tr>");
                    }
                    sb.Append(@"<tr>");
                    sb.Append(@"<td style='text-align:left;font-size:12px;width:100%;'>Phone: " + HospitalMobileNo + "</td>");
                    sb.Append(@"</tr>");
                    //if (HospitalEmail != "" || HospitalWebsite != "") {
                    if (HospitalEmail != "")
                    {
                        sb.Append(@"<tr>");
                        sb.Append(@"<td style='text-align:left;font-size:12px;width:100%;'>");
                        sb.Append(@"" + HospitalEmail);
                        sb.Append(@"</td>");
                        sb.Append(@"</tr>");
                    }
                    if (HospitalWebsite != "")
                    {
                        sb.Append(@"<tr>");
                        sb.Append(@"<td style='text-align:left;font-size:12px;width:100%;'>");
                        sb.Append(@"" + HospitalWebsite);
                        sb.Append(@"</td>");
                        sb.Append(@"</tr>");
                    }
                    HospitalPanNo = "AENPB3287K";
                    if (HospitalPanNo != "")
                    {
                        sb.Append(@"<tr>");
                        sb.Append(@"<td style='text-align:left;font-size:12px;width:100%;'>");
                        sb.Append(@"PAN NO : " + HospitalPanNo);
                        sb.Append(@"</td>");
                        sb.Append(@"</tr>");
                    }
                    sb.Append(@"</table>");
                    sb.Append(@"</td>");
                    sb.Append(@"<td style = 'width:20%'>");
                    sb.Append(@"<table> ");
                    sb.Append(@"<tr>");
                    sb.Append(@"</tr>");
                    sb.Append(@"</table>");
                    //sb.Append(@"</table>");

                    sb.Append(@"</td>");
                    sb.Append(@"</tr>");
                    sb.Append(@"<tr>");
                    sb.Append(@"<td colspan='5' style='font-weight: bold;border-top: solid 1px black;'></td>");
                    sb.Append(@"</tr>");
                    sb.Append(@"<tr>");
                    sb.Append(@"<td style='font-size: 12px;font-weight: 500;width:156px !important;'>Batch No :" + lstInvoice[0].HIS_BatchID + "</td>");
                    /*sb.Append(@ "<tr><td colspan='2' style='font-size: 14px;font-weight: 500;'>Referral From:" + FromDate + " To: " + ToDate + "</td>";*/
                    sb.Append(@"<td colspan='2' style='font-size: 12px;font-weight: 500;text-align:right;'>Batch Date:" + lstInvoice[0].BillingDate + "</td></tr>");
                    sb.Append(@"<tr><td colspan='5' style='font-size:12px;font-weight:500;'>Bill Date From : " + lstInvoice[0].HIS_FromDate + " To : " + lstInvoice[0].HIS_ToDate + "</td></tr>");
                    sb.Append(@"</table>");

                    lstGroup = _groupRepo.GetGroupMasterById(lstInvoice[0].CompanyID, ClinicID, HospitalID);

                    if (lstGroup.Count > 0)
                    {
                        var GroupName = lstGroup[0].GroupName;
                        var GroupCity = lstGroup[0].CityName;
                        var GroupState = lstGroup[0].StateName;
                        var GroupCountry = lstGroup[0].CountryName;
                        var GroupAddress1 = lstGroup[0].GroupAddress1;
                        var GroupAddress2 = lstGroup[0].GroupAddress2;
                        var Address = GroupAddress1 + " " + GroupAddress2 + " " + GroupCity + " " + GroupState + " " + GroupCountry;
                        var GroupArea = lstGroup[0].GroupArea;
                        var GroupGST = lstGroup[0].GroupGST;
                        var GroupPhone = lstGroup[0].GroupPhone;
                        var GroupMobileNo = lstGroup[0].GroupMobileNo;
                        var GroupEmailId = lstGroup[0].GroupEmailId;
                        var GroupContactPerson = lstGroup[0].GroupContactPerson;
                        var GroupFax = lstGroup[0].GroupFax;
                        var GroupPanNo = lstGroup[0].GroupPanNo;



                        sb.Append(@"<table style='font-size: 14px;font-weight: 500;width:100% !important;'>");
                        sb.Append(@"<tr>");
                        sb.Append(@"<td style='width:60% !important;'>");
                        sb.Append(@"<table style='width:35%;'>"); // suren 

                        sb.Append(@"<tr>");
                        sb.Append(@"<td colspan='2' style='font-size: 12px;'>" + GroupName + "</td>");
                        sb.Append(@"</tr>");
                        sb.Append(@"<tr>");
                        sb.Append(@"<td colspan='2'  style='font-size: 12px;'>" + Address + "</td>");
                        sb.Append(@"</tr>");
                        sb.Append(@"<tr>");
                        sb.Append(@"<td  style='font-size: 12px;'>Company Pan No: " + GroupPanNo + "</td>");
                        sb.Append(@"</tr>");
                        sb.Append(@"<tr>");
                        sb.Append(@"<td  style='font-size: 12px;'>Company GST No: " + GroupGST + "</td>");
                        sb.Append(@"</tr>");
                        sb.Append(@"</table>");
                        sb.Append(@"</td>");
                        sb.Append(@"</tr>");
                        sb.Append(@"</table>");

                        sb.Append(@"<table style='width:100%;font-size: 14px;font-weight: 500;'>");
                        sb.Append(@"<thead>");
                        sb.Append(@"<tr><td colspan='10' style ='border-top:1px solid black'></td ></tr>");
                        sb.Append(@"<tr>");
                        sb.Append(@"<td style='font-weight:bold;font-size: 10px;'>S.No</td>");
                        sb.Append(@"<td style='font-weight:bold;font-size: 10px;'>Bill No</td>");
                        sb.Append(@"<td style='font-weight:bold;font-size: 10px;'>Bill Date</td>");
                        sb.Append(@"<td style='font-weight:bold;font-size: 10px;'>Patient Id</td>");
                        sb.Append(@"<td style='font-weight:bold;font-size: 10px;'>Patient Name</td>");
                        sb.Append(@"<td style='font-weight:bold;font-size: 10px;'>Staff ID</td>");
                        sb.Append(@"<td style='font-weight:bold;font-size: 10px;'>Department</td>");
                        sb.Append(@"<td style='font-weight:bold;font-size: 10px;'>Bill Amount</td>");
                        sb.Append(@"</tr>");
                        sb.Append(@"<tr><td colspan='10' style ='border-top:1px solid black'></td ></tr>");
                        sb.Append(@"</thead>");
                        sb.Append(@"<tbody style='border-top: 100px solid transparent;'>");

                        decimal HeaderTotal = 0;
                        int Sno = 0;
                        int LineHeight = 0;
                        for (int k = 0; k < lstInvoice.Count; k++)
                        {
                            LineHeight = LineHeight + 1;
                            Sno = k + 1;
                            var OrderID = lstInvoice[k].HIS_BillNO;
                            var PatOrderID = lstInvoice[k].PatOrderID;
                            var OrderPatID = lstInvoice[k].HIS_PatientID;
                            var CreateDt = lstInvoice[k].HIS_CreateDt;
                            var Ord_nettotal = lstInvoice[k].HIS_BillAMT;
                            HeaderTotal = HeaderTotal + Ord_nettotal;
                            var FirstName = lstInvoice[k].FirstName;
                            var SecondName = lstInvoice[k].SecondName;
                            var PatientName = FirstName + " " + SecondName;
                            var StaffID = lstInvoice[k].StaffID;
                            var StaffDepartment = lstInvoice[k].StaffDepartment;


                            sb.Append(@"<tr><td style='font-size: 10px;'>" + Sno + "</td>");
                            sb.Append(@"<td style='display:none;' >" + OrderID + "</td>");
                            sb.Append(@"<td style='font-size: 10px;'>" + PatOrderID + "</td>");
                            sb.Append(@"<td style='font-size: 10px;'>" + CreateDt + "</td>");
                            sb.Append(@"<td style='font-size: 10px;'>" + OrderPatID + "</td>");
                            sb.Append(@"<td style='font-size: 10px;'>" + PatientName + "</td>");
                            sb.Append(@"<td style='font-size: 10px;'>" + StaffID + "</td>");
                            sb.Append(@"<td style='font-size: 10px;'>" + StaffDepartment + "</td>");
                            sb.Append(@"<td style='font-size: 10px;'>" + Ord_nettotal + "</td>");
                            sb.Append(@"</tr>");

                            //if (LineHeight % 25 == 0 && LineHeight != 0)
                            //{
                            //    html += "</tbody>";
                            //    html += "</table>";
                            //    html += "<div style='page-break-after: always;'></div>";
                            //    html += MainHeader;
                            //    html += PatientHeader;
                            //    html += ReportHeader;
                            //    IsPageBreak = true;
                            //}
                            //else
                            //{
                            //    IsPageBreak = false;
                            //}
                        }
                        sb.Append(@"</tbody>");

                        sb.Append(@"<tr>");
                        sb.Append(@" <td colspan='9' style='border-top:1px solid black'></td>");
                        sb.Append(@"</tr>");
                        sb.Append(@"<tr>");
                        sb.Append(@"<td></td>");
                        sb.Append(@"<td></td>");
                        sb.Append(@"<td></td>");
                        sb.Append(@"<td></td>");
                        sb.Append(@"<td></td>");
                        sb.Append(@"<td></td>");
                        sb.Append(@" <td style='font-size: 12px;'>Total Amt</td>");
                        sb.Append(@" <td style='font-size: 12px;'>" + HeaderTotal.ToString("0.00") + "</td>");
                        sb.Append(@"</tr>");
                        sb.Append(@"<tr>");
                        sb.Append(@"<tr>");
                        sb.Append(@" <td colspan='9' style='border-top:1px solid black'></td>");
                        sb.Append(@"</tr>");
                        sb.Append(@"</table>");
                        sb.Append(@"<div style='page-break-after: always;'></div>");
                        HeaderTotal = 0; ;

                    }

                    PrintResult += sb.ToString();

                    //for (int i = 0; i < lstInvoice.Count(); i++)
                    //{
                    //    OrderId = lstInvoice[i].HIS_BillNO;
                    //    PrintResult += GetIPFinalBillReprintByBillNo(OrderId);
                    //}
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(PrintResult);
        }
        [HttpGet("GetPharmacyPrintDetailsByBatchNo")]
        public JsonResult GetPharmacyPrintDetailsByBatchNo(string BatchNo)
        {
            List<CompanyInvoiceDtlInfo> lstResult = new List<CompanyInvoiceDtlInfo>();
            List<HospitalMaster> lstHospital = new List<HospitalMaster>();
            List<GroupMaster> lstGroup = new List<GroupMaster>();
            List<BillHeader> billHeaders = new List<BillHeader>();
            List<CashBillDeatilsInfo> cashBillDeatilsInfos = new List<CashBillDeatilsInfo>();
            List<ClientDeatilsInfo> lstClient = new List<ClientDeatilsInfo>();
            List<StoreNameInfo> lstWarehouse = new List<StoreNameInfo>();
            List<CashBillDeatilsInfo> cashBillTaxGroupBy = new List<CashBillDeatilsInfo>();
            List<CashBillHeaderInfo> cashBillHeader = new List<CashBillHeaderInfo>();

            long HospitalID = 0;
            long ClinicID = 0;
            long WarehouseId = 0;
            string StoreName = "";

            try
            {
                long BillNo = 0;
                HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
                lstHospital = _hospitalRepo.GetHospitalDetails(HospitalID);
                lstResult = _groupRepo.GetBatchClinicId(BatchNo, HospitalID);
                if (lstResult[0].ClinicID == ClinicID)
                {
                    lstResult = _groupRepo.GetPrintPharmacyCompanyInvioceDetailByBatchId(BatchNo, HospitalID);
                    cashBillTaxGroupBy = _cashBillRepo.GetCashBillTaxTotalByBatch(BatchNo, HospitalID);
                    cashBillHeader = _cashBillRepo.GetCashBillHeaderByBatch(BatchNo, HospitalID);
                }
                else
                {
                    lstResult = _groupRepo.GetPrintCompanyInvioceDetailByBatchIdForBillingClinic(BatchNo, HospitalID,ClinicID);
                    cashBillTaxGroupBy = _cashBillRepo.GetCashBillTaxTotalByBatchForBillingClinic(BatchNo, HospitalID,ClinicID);
                    cashBillHeader = _cashBillRepo.GetCashBillHeaderByBatchForBillingClinic(BatchNo, HospitalID,ClinicID);
                }                                         
                if (lstResult.Count() > 0)
                {
                    lstGroup = _groupRepo.GetGroupMasterById(lstResult[0].CompanyID, ClinicID, HospitalID);
                    for (int i = 0; i < lstResult.Count(); i++)
                    {
                        BillNo = lstResult[i].HIS_BillNO;

                        billHeaders.AddRange(_cashBillRepo.GetCashBillHeaderByBillNo(BillNo));
                        string userName = Encrypt_Decrypt.Decrypt(billHeaders[i].UserName.ToString());
                        int bHcount = billHeaders.Count() - 1;
                        billHeaders[bHcount].UserName = userName;
                        cashBillDeatilsInfos.AddRange(_cashBillRepo.GetCashBillDeatilsByBillNo(BillNo));
                        cashBillDeatilsInfos = cashBillDeatilsInfos.GroupBy(c => new { c.PH_CSHDTL_BILLNO, c.PH_CUR_DRUGBRANDNAME, c.PH_CSHDTL_DRUGBATCHNO }).Select(c => c.First()).ToList();
                        if (billHeaders.Count > 0)
                        {
                            StoreName = billHeaders[bHcount].StoreName;
                            lstWarehouse.AddRange(_clientMasterRepo.GetWarehouseDetailsByName(StoreName, HospitalID));
                            if (lstWarehouse.Count > 0)
                            {
                                WarehouseId = lstWarehouse[lstWarehouse.Count - 1].HIS_PH_STOREMASTER;
                                lstClient.AddRange(_purchaseOrderRepo.GetClientDetailsByWarehouseId(WarehouseId, HospitalID));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new
            {
                InvoiceHeader = lstResult,
                Hospital = lstHospital,
                GroupMaster = lstGroup,
                PrintHeader = billHeaders,
                PrintDeatils = cashBillDeatilsInfos,
                ClientDetails = lstClient,
                TaxGroupBy = cashBillTaxGroupBy,
                CashBillHeader = cashBillHeader
            });
        }
        [HttpGet("GetPharmacyBillReprint")]
        public JsonResult GetPharmacyBillReprint(long BillNo)
        {
            List<BillHeader> billHeaders = new List<BillHeader>();
            List<CashBillDeatilsInfo> cashBillDeatilsInfos = new List<CashBillDeatilsInfo>();
            List<ClientDeatilsInfo> lstClient = new List<ClientDeatilsInfo>();
            List<StoreNameInfo> lstWarehouse = new List<StoreNameInfo>();
            long HospitalId = 0;
            long WarehouseId = 0;
            string StoreName = "";
            try
            {
                HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                billHeaders = _cashBillRepo.GetCashBillHeaderByBillNo(BillNo);
                string userName = Encrypt_Decrypt.Decrypt(billHeaders[0].UserName.ToString());
                billHeaders[0].UserName = userName;
                cashBillDeatilsInfos = _cashBillRepo.GetCashBillDeatilsByBillNo(BillNo);
                cashBillDeatilsInfos = cashBillDeatilsInfos.GroupBy(c => new { c.PH_CUR_DRUGBRANDNAME, c.PH_CSHDTL_DRUGBATCHNO }).Select(c => c.First()).ToList();
                if (billHeaders.Count > 0)
                {
                    StoreName = billHeaders[0].StoreName;
                    lstWarehouse = _clientMasterRepo.GetWarehouseDetailsByName(StoreName, HospitalId);
                    if (lstWarehouse.Count > 0)
                    {
                        WarehouseId = lstWarehouse[0].HIS_PH_STOREMASTER;
                        lstClient = _purchaseOrderRepo.GetClientDetailsByWarehouseId(WarehouseId, HospitalId);
                    }
                }
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(new { PrintHeader = billHeaders, PrintDeatils = cashBillDeatilsInfos, ClientDetails = lstClient });
        }
        [HttpGet("GetCompanyInvoiceDueByID")]
        public JsonResult GetCompanyInvoiceDueByID(long CompanyID, string FromDate, string ToDate)
        {
            List<CompanyInvoiceHdrInfo> lstResult = new List<CompanyInvoiceHdrInfo>(); 
            List<CompanyInvoiceHdrInfo> lstbillResult = new List<CompanyInvoiceHdrInfo>();
            List<CompanyInvoiceHdrInfo> lstclaimResult = new List<CompanyInvoiceHdrInfo>();
            long ClinicId = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
            try
            {
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                if (string.IsNullOrWhiteSpace(FromDate))
                {
                    string StartDate = _groupRepo.GetCompanyFromDateByID(CompanyID, Hospitalid);
                    if (StartDate != "")
                        FromDate = StartDate;
                    else
                        FromDate = ToDate;
                }

                DateTime ExDate = DateTime.Now;
                DateTime EffetvieDate = getDataformat(FromDate, ExDate);
                DateTime EffetvieToDate = getDataformat(ToDate, ExDate);
                string FDate = EffetvieDate.ToString("yyyy-MM-dd " + " " + "00:00:00");
                string TDate = EffetvieToDate.ToString("yyyy-MM-dd" + " " + "23:59:59");
                

                lstResult = _groupRepo.GetCompanyInvoiceDueByID(Hospitalid, CompanyID, FDate, TDate, ClinicId);
                lstbillResult = _groupRepo.GetCompanyInvoiceDueByIDForBillingClinic(Hospitalid, CompanyID, FDate, TDate, ClinicId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new {Header=lstResult,BillingHeader = lstbillResult, ClinicID =ClinicId});
        }
        [HttpGet("GetCompanyclaimInvoiceDueByID")]
        public List<CompanyInvoiceDtlInfo>GetCompanyclaimInvoiceDueByID(string Batch, long ClinicId)
        {
            List<CompanyInvoiceDtlInfo> lstResult = new List<CompanyInvoiceDtlInfo>();
            long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            //long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
            lstResult = _groupRepo.GetBatchClinicId(Batch, Hospitalid);
            try
            {
                if (lstResult[0].ClinicID == ClinicId)
                {
                    lstResult = _groupRepo.GetCompanyclaimInvoiceDueByID(Batch, Hospitalid);
                }
                else
                {
                    lstResult = _groupRepo.GetCompanyclaimInvoiceDueByIDforBillingclinic(Batch, Hospitalid, ClinicId);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        [HttpPost("UpdateCompanyInvoice")]
        public JsonResult UpdateCompanyInvoice([FromBody] CompanyInvoiceInfo[] companyInvoiceInfos)
        {
            string Result = "";
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            List<CompanyInvoiceDtlInfo> lstResult = new List<CompanyInvoiceDtlInfo>();
            try
            {
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));

                if (companyInvoiceInfos.Length > 0)
                {
                    for (int count = 0; count < companyInvoiceInfos.Length; count++)
                    {
                        decimal TotalValue = 0;
                        CompanyInvoiceHdrInfo companyInvoiceHdrInfo = new CompanyInvoiceHdrInfo()
                        {
                            HIS_IsReceiveClaim = true,
                            HIS_ReceiveClaimAmt = companyInvoiceInfos[count].CollectedAmt,
                            HIS_ReceiveClaimDate = companyInvoiceInfos[count].TransDate,
                            HIS_CurrentPendingAmt = companyInvoiceInfos[count].BalanceAmt,
                            HIS_ClaimDeduction = companyInvoiceInfos[count].TDSAmt,
                            HIS_ClaimWriteoff = companyInvoiceInfos[count].WriteOff,
                            HIS_MODIFYBY = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                            HIS_MODIFYDATE = timezoneUtility.Gettimezone(Timezoneid),
                            HIS_ClaimTransType = companyInvoiceInfos[count].TransType,
                            HIS_TransReferenceNo = companyInvoiceInfos[count].TransRef,
                            HIS_TransID = companyInvoiceInfos[count].TransID
                        };
                        TotalValue = companyInvoiceInfos[count].CollectedAmt + companyInvoiceInfos[count].TDSAmt + companyInvoiceInfos[count].WriteOff;

                        long Value = _groupRepo.UpdateCompanyInvoiceMasterByTransID(companyInvoiceHdrInfo);

                        if (Value > 0 || TotalValue > 0)
                        {
                            string Batch = companyInvoiceInfos[count].BatchID;
                            string ClaimType = companyInvoiceInfos[count].HIS_ClaimType;
                            string PaymentType = companyInvoiceInfos[count].TransType;
                            long BalAmount = 0;
                            BalAmount = Convert.ToInt64(TotalValue);
                            lstResult = _groupRepo.GetCompanyBillNoByBatchId(companyInvoiceInfos[count].TransID, ClaimType, Hospitalid);
                            for (int i = 0; i < lstResult.Count(); i++)
                            {
                                if (BalAmount > 0)
                                {
                                    long retValue = _groupRepo.UpdateCompanyBillByTransID(BalAmount, lstResult[i].HIS_BillNO, PaymentType, ClaimType, Hospitalid);
                                    BalAmount = retValue;
                                    decimal BillAmt = lstResult[i].HIS_BillAMT;
                                    long BillVaue = Convert.ToInt64(BillAmt);
                                    long ReceiveClaimAmt = 0;
                                    if (BalAmount > BillAmt && BillAmt > 0)
                                    {
                                        ReceiveClaimAmt = BillVaue;
                                    }
                                    else if (Convert.ToInt64(TotalValue) > BillAmt)
                                    {
                                        ReceiveClaimAmt = Convert.ToInt64(BillAmt);
                                        TotalValue = BalAmount;
                                    }
                                    else
                                    {
                                        ReceiveClaimAmt = Convert.ToInt64(TotalValue);
                                    }
                                    CompanyTransactionDetails companyTransactionDetails = new CompanyTransactionDetails()
                                    {
                                        BillNO = lstResult[i].HIS_BillNO,
                                        ReceiveClaimAmt = ReceiveClaimAmt,
                                        ClaimType = ClaimType,
                                        ClaimTransType = PaymentType,
                                        CREATEDBY = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                        CreateDt = timezoneUtility.Gettimezone(Timezoneid),
                                        HospitalId = Hospitalid
                                    };

                                    long ReValue = _groupRepo.CreateCompanyTrasactionDetailsByBillno(companyTransactionDetails);
                                    CompanyInvoiceDtlInfo companyInvoiceDtl = new CompanyInvoiceDtlInfo()
                                    {
                                        HIS_ReceiveClaimAmt = 0,
                                        HIS_ReceiveClaimDate = companyInvoiceInfos[count].TransDate,
                                        HIS_CurrentPendingAmt = 0,
                                        HIS_ClaimDeduction = 0,
                                        HIS_ClaimWriteoff = 0,
                                        HIS_MODIFYBY = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                        HIS_MODIFYDATE = timezoneUtility.Gettimezone(Timezoneid),
                                        HIS_ClaimTransType = companyInvoiceInfos[count].TransType,
                                        HIS_TransReferenceNo = companyInvoiceInfos[count].TransRef,
                                        HIS_BatchID = companyInvoiceInfos[count].BatchID
                                    };
                                    long DisValue = _groupRepo.CreateClaimBilldtl(companyInvoiceDtl);
                                }
                            }
                            Result = "Save Success";

                            if (companyInvoiceInfos[count].BalanceAmt == 0)
                            {                                
                                if (ClaimType == "Pharmacy")
                                {
                                    lstResult = _groupRepo.GetClaimdetails(Batch);
                                    for (int k = 0; k < lstResult.Count; k++)
                                    {
                                        DueClaimInfos DueClaimInfo = new DueClaimInfos()
                                        {
                                            BillNo = lstResult[k].HIS_BillNO,
                                            DueAmount = lstResult[k].HIS_BillAMT,
                                            DueCollectedAmt = lstResult[k].HIS_BillAMT,
                                            CreatedDate = lstResult[k].HIS_MODIFYDATE,
                                            HospitalID = Hospitalid,
                                            CreatedUser = HttpContext.Session.GetString("Userseqid").ToString(),
                                            TotalAmount = lstResult[k].HIS_BillAMT,
                                            CashReceivedAmt = lstResult[k].HIS_BillAMT
                                        };
                                        long Claim = _groupRepo.CreateclaimbillDueCollection(DueClaimInfo);
                                    }
                                }
                                else if (ClaimType == "IP")
                                {
                                    lstResult = _groupRepo.GetIPClaimdetails(Batch, Hospitalid);
                                    for (int k = 0; k < lstResult.Count; k++)
                                    {
                                        DueClaimInfos DueClaimInfo = new DueClaimInfos()
                                        {
                                            BillNo = lstResult[k].HIS_BillNO,
                                            DueAmount = lstResult[k].HIS_BillAMT,
                                            DueCollectedAmt = lstResult[k].HIS_BillAMT,
                                            CreatedDate = lstResult[k].HIS_MODIFYDATE,
                                            HospitalID = Hospitalid,
                                            CreatedUser = HttpContext.Session.GetString("Userseqid").ToString(),
                                            TotalAmount = lstResult[k].HIS_BillAMT,
                                            CashReceivedAmt = lstResult[k].HIS_BillAMT
                                        };
                                        long Claim = _groupRepo.CreateclaimbillDueCollection(DueClaimInfo);
                                    }
                                }
                                else
                                {

                                }
                                lstResult = _groupRepo.UpdateCompanyPatientByClaimType(companyInvoiceInfos[count].TransID, Batch);
                            }
                            CompanyInvoiceTransactionDetails TransactionDetails = new CompanyInvoiceTransactionDetails()
                            {
                                InvoiceTransID = companyInvoiceInfos[count].TransID,
                                BatchID = companyInvoiceInfos[count].BatchID,
                                CompanyID = companyInvoiceInfos[count].CompanyId,
                                HIS_ReceiveClaimAmt = companyInvoiceInfos[count].CollectedAmt,
                                HIS_ReceiveClaimDate = companyInvoiceInfos[count].TransDate,
                                HIS_ClaimDeduction = companyInvoiceInfos[count].TDSAmt,
                                HIS_ClaimWriteoff = companyInvoiceInfos[count].WriteOff,
                                HIS_ClaimTransType = companyInvoiceInfos[count].TransType,
                                HIS_TransReferenceNo = companyInvoiceInfos[count].TransRef,
                                HIS_CurrentPendingAmt = companyInvoiceInfos[count].BalanceAmt,
                                HIS_CreatedBy = companyInvoiceHdrInfo.HIS_MODIFYBY,
                                HIS_CreatedDate = companyInvoiceHdrInfo.HIS_MODIFYDATE,
                                HIS_Active = true,
                                HospitalID = Hospitalid
                            };
                            long TransID = _groupRepo.CreateCompanyInvoiceTransactionDetails(TransactionDetails);

                        }
                        else
                            Result = "Logical Error";
                    }
                }
            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }
            return Json(Result);
        }

        [HttpPost("UpdateClaimbillCompanyInvoice")]
        public JsonResult UpdateClaimbillCompanyInvoice([FromBody] List<CompanyInvoiceInfo> companyInvoiceInfos)
        {
            string Result = "";
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            List<CompanyInvoiceDtlInfo> lstResult = new List<CompanyInvoiceDtlInfo>();
            try
            {
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                if (companyInvoiceInfos.Count > 0)
                {
                    for (int i = 0; i < companyInvoiceInfos.Count; i++)
                    {
                        decimal TotalValue = 0;
                        CompanyInvoiceDtlInfo CompanyInvoiceDtlInfo = new CompanyInvoiceDtlInfo()
                        {
                            HIS_ReceiveClaimAmt = companyInvoiceInfos[i].CollectedAmt,
                            HIS_ReceiveClaimDate = companyInvoiceInfos[i].TransDate,
                            HIS_CurrentPendingAmt = companyInvoiceInfos[i].BalanceAmt,
                            HIS_ClaimDeduction = companyInvoiceInfos[i].TDSAmt,
                            HIS_ClaimWriteoff = companyInvoiceInfos[i].WriteOff,
                            HIS_MODIFYBY = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                            HIS_MODIFYDATE = timezoneUtility.Gettimezone(Timezoneid),
                            HIS_ClaimTransType = companyInvoiceInfos[i].TransType,
                            HIS_TransReferenceNo = companyInvoiceInfos[i].TransRef,
                            HIS_TransID = companyInvoiceInfos[i].TransID
                        };
                        TotalValue = companyInvoiceInfos[i].CollectedAmt + companyInvoiceInfos[i].TDSAmt + companyInvoiceInfos[i].WriteOff;
                        long Value = _groupRepo.updateClaimBillsettlementDtl(CompanyInvoiceDtlInfo);
                        CompanyInvoiceHdrInfo companyInvoiceHdrInfo = new CompanyInvoiceHdrInfo()
                        {
                            HIS_IsReceiveClaim = true,
                            HIS_ReceiveClaimAmt = companyInvoiceInfos[i].CollectedAmt,
                            HIS_ReceiveClaimDate = companyInvoiceInfos[i].TransDate,
                            HIS_CurrentPendingAmt = companyInvoiceInfos[i].BalanceAmt,
                            HIS_ClaimDeduction = companyInvoiceInfos[i].TDSAmt,
                            HIS_ClaimWriteoff = companyInvoiceInfos[i].WriteOff,
                            HIS_MODIFYBY = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                            HIS_MODIFYDATE = timezoneUtility.Gettimezone(Timezoneid),
                            HIS_ClaimTransType = companyInvoiceInfos[i].TransType,
                            HIS_TransReferenceNo = companyInvoiceInfos[i].TransRef,
                            HIS_BatchID = companyInvoiceInfos[i].BatchID
                        };
                        long DisValue = _groupRepo.UpdateCompanyClaimBillInvoiceMasterByTransID(companyInvoiceHdrInfo);
                        long val = _groupRepo.UpdateClaimBillpendingAmt(companyInvoiceInfos[i].BatchID);
                        if (Value > 0)
                        {
                            string Batch = companyInvoiceInfos[i].BatchID;
                            string ClaimType = companyInvoiceInfos[i].HIS_ClaimType;
                            string PaymentType = companyInvoiceInfos[i].TransType;
                            long BalAmount = 0;
                            BalAmount = Convert.ToInt64(TotalValue);
                            lstResult = _groupRepo.GetCompanyClaimBillNoByBatchId(companyInvoiceInfos[i].BatchID, ClaimType, Hospitalid);
                            for (int j = 0; j < lstResult.Count(); j++)
                            {
                                if (BalAmount > 0)

                                {
                                    long retValue = _groupRepo.UpdateCompanyBillByTransID(BalAmount, lstResult[j].HIS_BillNO, PaymentType, ClaimType, Hospitalid);
                                    BalAmount = retValue;
                                    decimal BillAmt = lstResult[i].HIS_BillAMT;
                                    long BillVaue = Convert.ToInt64(BillAmt);
                                    long ReceiveClaimAmt = 0;
                                    if (BalAmount > BillAmt && BillAmt > 0)
                                    {
                                        ReceiveClaimAmt = BillVaue;
                                    }
                                    else if (Convert.ToInt64(TotalValue) > BillAmt)
                                    {
                                        ReceiveClaimAmt = Convert.ToInt64(BillAmt);
                                        TotalValue = BalAmount;
                                    }
                                    else
                                    {
                                        ReceiveClaimAmt = Convert.ToInt64(TotalValue);
                                    }
                                    CompanyTransactionDetails companyTransactionDetails = new CompanyTransactionDetails()
                                    {
                                        BillNO = lstResult[i].HIS_BillNO,
                                        ReceiveClaimAmt = ReceiveClaimAmt,
                                        ClaimType = ClaimType,
                                        ClaimTransType = PaymentType,
                                        CREATEDBY = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                        CreateDt = timezoneUtility.Gettimezone(Timezoneid),
                                        HospitalId = Hospitalid
                                    };

                                    long ReValue = _groupRepo.CreateCompanyTrasactionDetailsByBillno(companyTransactionDetails);
                                }
                                else
                                {

                                }
                            }
                            if (companyInvoiceInfos[i].BalanceAmt == 0)
                            {                               
                                if (ClaimType == "Pharmacy")
                                {
                                    lstResult = _groupRepo.GetClaimbilldetails(Batch,companyInvoiceInfos[i].TransID);
                                    for (int k = 0; k < lstResult.Count; k++)
                                    {
                                        DueClaimInfos DueClaimInfo = new DueClaimInfos()
                                        {
                                            BillNo = lstResult[k].HIS_BillNO,
                                            DueAmount = lstResult[k].HIS_BillAMT,
                                            DueCollectedAmt = lstResult[k].HIS_BillAMT,
                                            CreatedDate = lstResult[k].HIS_MODIFYDATE,
                                            HospitalID = Hospitalid,
                                            CreatedUser = HttpContext.Session.GetString("Userseqid").ToString(),
                                            TotalAmount = lstResult[k].HIS_BillAMT,
                                            CashReceivedAmt = lstResult[k].HIS_BillAMT
                                        };
                                        long Claim = _groupRepo.CreateclaimbillDueCollection(DueClaimInfo);
                                    }    
                                }
                                else if (ClaimType == "IP")
                                {
                                    lstResult = _groupRepo.GetIPClaimdetailspart(Batch, Hospitalid,companyInvoiceInfos[i].TransID);
                                    for (int k = 0; k < lstResult.Count; k++)
                                    {
                                        DueClaimInfos DueClaimInfo = new DueClaimInfos()
                                        {
                                            BillNo = lstResult[k].HIS_BillNO,
                                            DueAmount = lstResult[k].HIS_BillAMT,
                                            DueCollectedAmt = lstResult[k].HIS_BillAMT,
                                            CreatedDate = lstResult[k].HIS_MODIFYDATE,
                                            HospitalID = Hospitalid,
                                            CreatedUser = HttpContext.Session.GetString("Userseqid").ToString(),
                                            TotalAmount = lstResult[k].HIS_BillAMT,
                                            CashReceivedAmt = lstResult[k].HIS_BillAMT
                                        };
                                        long Claim = _groupRepo.CreateclaimbillDueCollection(DueClaimInfo);
                                    }
                                    
                                }
                                else
                                {

                                }
                                lstResult = _groupRepo.UpdateCompanyClaimbillPatientByClaimType(companyInvoiceInfos[i].TransID, Batch);
                            }                               
                        }
                    }
                    Result = "Save Success";
                }
            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }
            return Json(Result);
        }
        [HttpGet("GetInsuranceInvoiceDueByID")]
        public List<HIS_Insurance_Claim> GetInsuranceInvoiceDueByID(long InsuranceID, string FromDate, string ToDate)
        {
            List<HIS_Insurance_Claim> lstResult = new List<HIS_Insurance_Claim>();

            try
            {
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                long ClinicId = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
                if (string.IsNullOrWhiteSpace(FromDate))
                {
                    string StartDate = _groupRepo.GetInsuranceFromDateByID(InsuranceID, Hospitalid);
                    if (StartDate != "")
                        FromDate = StartDate;
                    else
                        FromDate = ToDate;
                }

                DateTime ExDate = DateTime.Now;
                DateTime EffetvieDate = getDataformat(FromDate, ExDate);
                DateTime EffetvieToDate = getDataformat(ToDate, ExDate);
                string FDate = EffetvieDate.ToString("yyyy-MM-dd " + " " + "00:00:00");
                string TDate = EffetvieToDate.ToString("yyyy-MM-dd" + " " + "23:59:59");

                lstResult = _groupRepo.GetInsuranceInvoiceDueByID(Hospitalid, InsuranceID, FDate, TDate, ClinicId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        [HttpGet("SaveInsuranceAsInvoice")]
        public JsonResult SaveInsuranceAsInvoice(long BillNo)
        {
            bool result = false;
            long Hospitalid = 0;
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            List<IPFinalBillHeader> lstInsuranceBill = new List<IPFinalBillHeader>();
            try
            {
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";

                Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                long ClinicId = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
                lstInsuranceBill = _finalBillRepo.GetInsuranceBillsByBillNo(BillNo, Hospitalid);
                if (lstInsuranceBill.Count > 0)
                {
                    decimal BillAmount = lstInsuranceBill[0].InsuranceAmt;
                    HIS_Insurance_Claim his_Insurance_Claim = new HIS_Insurance_Claim()
                    {
                        HIS_INS_AdmissionID = lstInsuranceBill[0].HIS_IP_Final_AdmitID,
                        HIS_INS_ClaimBillNo = lstInsuranceBill[0].HIS_IP_FinalTransID,
                        HIS_INS_ClaimBillID = lstInsuranceBill[0].HIS_IP_Final_BillID,
                        HIS_INS_ClaimBillAmt = BillAmount,
                        HIS_INS_CompanyID = Convert.ToInt32(lstInsuranceBill[0].HIS_CompanyID),
                        HIS_IsSendtoClaim = true,
                        HIS_SendClaimAmt = BillAmount,
                        HIS_IsReceiveClaim = false,
                        HIS_ReceiveClaimAmt = 0,
                        HIS_CurrentPendingAmt = BillAmount,
                        HIS_ClaimPendingAmt = BillAmount,
                        HIS_ClaimDeduction = 0,
                        HIS_ClaimWriteoff = 0,
                        HIS_ClaimType = "",
                        HIS_ClaimComments = "",
                        HIS_Active = true,
                        HIS_CreateDt = timezoneUtility.Gettimezone(Timezoneid),
                        HIS_CREATEDBY = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                        HIS_ClaimTransType = "",
                        HIS_TransReferenceNo = "",
                        HospitalID = Hospitalid,
                        ClinicID = ClinicId
                    };

                    bool isSuccessHdr = _groupRepo.InsertNewInsuranceInvoice(his_Insurance_Claim);
                    result = isSuccessHdr;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(result);
        }
        [HttpPost("UpdateInsuranceInvoice")]
        public JsonResult UpdateInsuranceInvoice([FromBody] InsuranceInvoiceInfo[] insuranceInvoiceInfos)
        {
            string Result = "";
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            try
            {
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";

                if (insuranceInvoiceInfos.Length > 0)
                {
                    for (int count = 0; count < insuranceInvoiceInfos.Length; count++)
                    {
                        HIS_Insurance_Claim insurance_Claim = new HIS_Insurance_Claim()
                        {
                            HIS_IsReceiveClaim = true,
                            HIS_ReceiveClaimAmt = insuranceInvoiceInfos[count].CollectedAmt,
                            HIS_ReceiveClaimDate = insuranceInvoiceInfos[count].TransDate,
                            HIS_CurrentPendingAmt = insuranceInvoiceInfos[count].BalanceAmt,
                            HIS_ClaimDeduction = insuranceInvoiceInfos[count].TDSAmt,
                            HIS_ClaimWriteoff = insuranceInvoiceInfos[count].WriteOff,
                            HIS_MODIFYBY = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                            HIS_MODIFYDATE = timezoneUtility.Gettimezone(Timezoneid),
                            HIS_ClaimTransType = insuranceInvoiceInfos[count].TransType,
                            HIS_TransReferenceNo = insuranceInvoiceInfos[count].TransRef,
                            HIS_INS_ClaimID = insuranceInvoiceInfos[count].ClaimID
                        };
                        int Value = _groupRepo.UpdateInsuranceInvoiceMasterByClaimID(insurance_Claim);
                        if (Value > 0)
                            Result = "Save Success";
                        else
                            Result = "Logical Error";
                    }
                }
            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }
            return Json(Result);
        }

        [HttpGet("ReverseClaimByCompanyBatchNo")]
        public JsonResult ReverseClaimByCompanyBatchNo(string batchNo, bool Reuse)
        {
            long GroupID = 0;
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            try
            {
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                string ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                int ModifiedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));

                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                CompanyInvoiceHdrInfo companyInvoiceHdrInfo = new CompanyInvoiceHdrInfo();
                companyInvoiceHdrInfo.HIS_BatchID = batchNo;
                companyInvoiceHdrInfo.HIS_MODIFYBY = ModifiedBy;
                companyInvoiceHdrInfo.HIS_MODIFYDATE = ModifiedDatetime;
                companyInvoiceHdrInfo.HospitalID = Hospitalid;
                companyInvoiceHdrInfo.HIS_IsReuse = Reuse;

                //GroupID = _groupRepo.ReverseClaimByCompanyBatchNo(batchNo, Hospitalid, ModifiedDatetime, ModifiedBy);
                GroupID = _groupRepo.ReverseClaimByCompanyBatchNo(companyInvoiceHdrInfo);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(GroupID);
        }

        [HttpGet("GetCompanyDetailsByBatchNo")]
        public List<CompanyInvoiceHdrInfo> GetCompanyDetailsByBatchNo(string batchNo)
        {
            List<CompanyInvoiceHdrInfo> lstResult = new List<CompanyInvoiceHdrInfo>();

            try
            {
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
                lstResult = _groupRepo.GetCompanyDetailsByBatchNo(Hospitalid, batchNo, ClinicID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        [HttpGet("GetAllReuseBatchByCompanyID")]
        public JsonResult GetAllReuseBatchByCompanyID(long CompanyID)
        {
            List<CompanyInvoiceHdrInfo> lstResult = new List<CompanyInvoiceHdrInfo>();
            long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            try
            {
                if (CompanyID > 0)
                    lstResult = _groupRepo.GetAllReuseBatchByCompanyID(CompanyID, HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(lstResult);
        }
        [HttpGet("GetClaimSettlementPrintDetailsByBatchNo")]
        public JsonResult GetClaimSettlementPrintDetailsByBatchNo(string BatchNo)
        {
            List<CompanyInvoiceHdrInfo> lstResult = new List<CompanyInvoiceHdrInfo>();
            List<CompanyInvoiceDtlInfo> lsviewtResult = new List<CompanyInvoiceDtlInfo>();
            List<HospitalMaster> lstHospital = new List<HospitalMaster>();
            List<GroupMaster> lstGroup = new List<GroupMaster>();

            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
                lstHospital = _hospitalRepo.GetHospitalDetails(HospitalID);
                //lstResult = _groupRepo.GetCompanyDetailsByBatchNo(HospitalID, BatchNo);
                lsviewtResult = _groupRepo.GetBatchClinicId(BatchNo, HospitalID);
                if (lsviewtResult[0].ClinicID == ClinicID)
                {
                    lstResult = _groupRepo.GetCompanyInvoiceTransactionDetails(BatchNo, HospitalID);
                }
                else
                {
                    lstResult = _groupRepo.GetCompanyInvoiceTransactionDetailsForBillingClinic(BatchNo, HospitalID,ClinicID);
                }

                if (lstResult.Count() > 0)
                {
                    lstGroup = _groupRepo.GetGroupMasterById(lstResult[0].CompanyID, ClinicID, HospitalID);
                    foreach (var a in lstResult)
                    {
                        a.UserName = Encrypt_Decrypt.Decrypt(a.UserName);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(new
            {
                InvoiceHeader = lstResult,
                Hospital = lstHospital,
                GroupMaster = lstGroup
            });
        }

        [HttpPost("UpdateMappingInIPOrderDtl")]
        public JsonResult UpdateMappingInIPOrderDtl([FromBody] GroupTestMapping groupTestMapping)
        {
            string Status = "";
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            try
            {
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";

                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                if (HospitalID > 0)
                {
                    groupTestMapping.ModifiedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));
                    groupTestMapping.ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                    groupTestMapping.HospitalID = HospitalID;

                    _groupRepo.UpdateMappingInIPOrderDtl(groupTestMapping);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(Status);
        }
        [HttpGet("GetEditGroupMasterByHospital")]
        public JsonResult GetEditGroupMasterByHospital()
        {
            List<GroupMaster> lstResult = new List<GroupMaster>();
            // long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            try
            {

                lstResult = _groupRepo.GetEditGroupMasterByHospital(HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(lstResult);
        }
        [HttpGet("GenerateOtpforCompanyClaim")]
        public long GenerateOtpforCompanyClaim(string? EmailId, int OTP, long CompanyId, string? Type)
        {
            long retValue = 0;
            string Timezoneid = HttpContext.Session.GetString("TimezoneID");
            if (Timezoneid == "" || Timezoneid == null)
                Timezoneid = "India Standard Time";
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            try
            {
                int UserId = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));
                string CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                CompanyOtpInfo companyOtpInfo = new CompanyOtpInfo
                {
                    Otp = OTP,
                    CompanyId = CompanyId,
                    CreatedBy = UserId,
                    CreatedDateTime = CreatedDatetime,
                    HospitalId = HospitalID
                };
                if (Type == "Resend")
                {
                    int ExistsOtp = _groupRepo.CheckCompanyOTPExists(companyOtpInfo);
                    if (ExistsOtp > 0)
                    {
                        CreateEmailforOtpGeneration(ExistsOtp, EmailId, CompanyId);
                    }
                    else
                    {
                        CreateEmailforOtpGeneration(OTP, EmailId, CompanyId);
                        retValue = _groupRepo.GenerateOtpforCompanyClaim(companyOtpInfo);
                    }
                }
                else
                {
                    CreateEmailforOtpGeneration(OTP, EmailId, CompanyId);
                    retValue = _groupRepo.GenerateOtpforCompanyClaim(companyOtpInfo);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }
        [HttpGet("SubmitCompanyOTP")]
        public long SubmitCompanyOTP(int OTP, long CompanyID)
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
                CompanyOtpInfo companyOtpInfo = new CompanyOtpInfo
                {
                    Otp = OTP,
                    CompanyId = CompanyID,
                    CreatedBy = UserId,
                    CreatedDateTime = CurrentDatetime,
                    HospitalId = HospitalID
                };
                result = _groupRepo.ValidateCompanyOTP(companyOtpInfo);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return result;
        }
        private async Task<IActionResult> CreateEmailforOtpGeneration(long OTP, string EmailId, long CompanyId)
        {
            List<Patient> lstPatient = new List<Patient>();
            List<HospitalMaster> lst = new List<HospitalMaster>();
            List<ClinicMaster> Cliniclst = new List<ClinicMaster>();
            List<GroupMaster> Grouplst = new List<GroupMaster>();
            try
            {
                if (EmailId == null)
                {
                    EmailId = "";
                }


                List<Config> licenceconfig = _licenceRepo.GetConfigDetails();
                string Email = Encrypt_Decrypt.Decrypt(licenceconfig[0].LicenceToEmail.ToString());
                string sendmail = Encrypt_Decrypt.Decrypt(licenceconfig[0].LicenceFromEmail.ToString());
                string Password = Encrypt_Decrypt.Decrypt(licenceconfig[0].LicenceFromPwd.ToString());
                string urlpath = _configuration.GetSection("ConnectionStrings").GetSection("PdfReportPath").Value;
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                long Clincid = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
                int UserID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));
                lst = _hospitalRepo.GetHospitalDetails(Hospitalid);
                Grouplst = _groupRepo.GetGroupMasterById(CompanyId, Clincid, Hospitalid);
                string CurrentDatetime = "";
                List<Login> logins = new List<Login>();
                logins = _loginRepo.GetUserDetailsByID(UserID, CurrentDatetime);
                //string Paths = "\\wwwroot\\Files\\";
                //var filesPath = _env.ContentRootPath + Paths;
                //if (!Directory.Exists(urlpath))
                //{
                //    Directory.CreateDirectory(urlpath);
                //}
                //string CREATEDDTTM = DateTime.Now.ToString("yyyyMMddHHmmss");

                //Directory.GetFiles(System.Web.HttpContext.Server.(PhysicalPath));
                //Path.Combine(webRootPath, "CSS");
                string html = HttpContext.Session.GetString("html");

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

                EmailTitle = "OTP For Company Credit";
                List<EmailMaster> emailMaster = _licenceRepo.GetEmailByTitle(EmailTitle);
                //emailSubject = emailMaster[0].EmailSubject;
                string content = "";
                string otp = Convert.ToString(OTP);
                emailSubject = "Reg:OTP FOR COMPANY CLAIM";
                content = "<p>The user <user name> has requested to enhance the credit limit for the company Companyname. If you want to authorise the user to enhance the credit limit please give the revised amount to the user along with the OTP.</p></br><p>The OTP is valid for 30 minutes only.The user has to resubmit if the OTP expires.</p></br><p>The revised credit limit can be modified any time.</p><br><p>OTP is <OTP> </p>";
                content = content.Replace("&lt;Title&gt;", Title);
                content = content.Replace("<user name>", Encrypt_Decrypt.Decrypt(logins[0].UserName));
                content = content.Replace("Companyname", Grouplst[0].GroupName);
                content = content.Replace("<OTP>", otp);
                //content = content.Replace("&lt;LabName&gt;", lst[0].HospitalName);
                linksmp = content;
                EmailTitle = "LabReportEmailRfDoctor";
                List<EmailMaster> emailMasters = _licenceRepo.GetEmailByTitle(EmailTitle);
                //emailSubject = emailMaster[0].EmailSubject;
                Cliniclst = _clinicRepo.GetClinicDetails(Hospitalid, Clincid);
                ClinicMail = Cliniclst[0].PrimaryEmailAddress;
                SecondaryMail = Cliniclst[0].SecondaryEmailAddress;
                
                var email = new EMailMessage
                {
                    From = new MailAddress(sendmail),
                    Recipients = new[] { new MailAddress(ClinicMail) },
                    cc = !string.IsNullOrEmpty(SecondaryMail) ? new[] { new MailAddress(SecondaryMail) } : Array.Empty<MailAddress>(), // Use empty array instead of null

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
        //Clinic Mapping
        [HttpGet("GetTestMappingByClinicID")]
        public JsonResult GetTestMappingByClinicID(long ClinicID)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<TestView> lstResult = new List<TestView>();
            try
            {
                lstResult = _labsetupRepo.GetTestMappingByClinicID(HospitalID, ClinicID);
                lstResult = lstResult.GroupBy(c => new { c.TestName, c.TestId }).Select(c => c.Last()).ToList();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpGet("CopyAllTestByClinicID")]
        public JsonResult CopyAllTestByClinicID(long ClinicID)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            int userSeqID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));
            string Result = "0";
            try
            {
                int retValue = _labsetupRepo.CopyAllTestByClinicID(HospitalID, ClinicID, userSeqID);
                if(retValue > 0) { Result = retValue.ToString(); }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(Result);
        }
        [HttpGet("CopyAllTestFromClinic")]
        public JsonResult CopyAllTestFromClinic(long ClinicID,long FromClinicID)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            int userSeqID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));
            string Result = "0";
            try
            {
                int retValue = _labsetupRepo.CopyAllTestFromClinic(HospitalID, FromClinicID, ClinicID, userSeqID);
                if (retValue > 0) { Result = retValue.ToString(); }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(Result);
        }
        [HttpPost("CreateNewClinicMapping")]
        public JsonResult CreateNewClinicMapping([FromBody] ClinicTestMapping clinicTestMapping)
        {
            string Status = "";
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            try
            {
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";

                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                if (HospitalID > 0)
                {
                    clinicTestMapping.CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));
                    clinicTestMapping.ModifiedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));
                    clinicTestMapping.CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                    clinicTestMapping.ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                    clinicTestMapping.HospitalID = HospitalID;
                    clinicTestMapping.IsActive = true;
                    int Result = _groupRepo.CreateNewClinicMapping(clinicTestMapping);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(Status);
        }
        [HttpGet("ClinicApplyPercentageToAll")]
        public JsonResult ClinicApplyPercentageToAll(long ClinicID, decimal Percentage, string? OPIP, string? Operator)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            bool IsApplied = false;
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            try
            {
                IsApplied = _groupRepo.ClinicApplyPercentageToAll(ClinicID,Percentage,OPIP,Operator);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(IsApplied);
        }
        //getgrouper clinic and bill clinic
        [HttpGet("GetGrouperandBillingClinic")]
        public JsonResult GetGrouperandBillingClinic()
        {
            long ClinicId = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
            List<ClinicMaster> lstResult=new List<ClinicMaster>();
            try
            {
                lstResult = _groupRepo.GetGrouperandBillingClinic(ClinicId);
                lstResult = lstResult.GroupBy(c => new { c.ClinicID }).Select(c => c.First()).ToList();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }

        [HttpGet("GetGrouperClinicType")]
        public JsonResult GetGrouperClinicType()
        {
            long ClinicId = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
            List<ClinicMaster> lstResult = new List<ClinicMaster>();
            try
            {
                lstResult = _groupRepo.GetGrouperClinicType(ClinicId);
                lstResult = lstResult.GroupBy(c => new { c.ClinicID }).Select(c => c.First()).ToList();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }

        [HttpGet("GetCompanyBatchGrouperByHospitalID")]
        public JsonResult GetCompanyBatchGrouperByHospitalID()
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
            List<ClinicMaster> lstResult = new List<ClinicMaster>();
            //long grouperclinic = 0;
            try
            {
                //grouperclinic = _groupRepo.GetGrouperIDByHospitalID(HospitalID, ClinicID);
                //if (grouperclinic>0)
                //{
                //long clinicid = grouperclinic;
                lstResult = _groupRepo.GetCompanyBatchGrouperByHospitalID(HospitalID, ClinicID);
                //}

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpGet("GetClaimBill")]
        public JsonResult GetClaimBill()
        {
            List<CompanyInvoiceHdrInfo> lstResult = new List<CompanyInvoiceHdrInfo>();           
            List<ClinicMaster> lstResultview = new List<ClinicMaster>();
            long RoleID = Convert.ToInt64(HttpContext.Session.GetString("Roleid"));
            string ClaimbillStatus = "";
            string ReverseStatus = "";
            long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
            lstResult=_groupRepo.ForBillingView(Hospitalid, ClinicID);
            lstResultview = _groupRepo.GetGrouperByHospitalID(Hospitalid,ClinicID);
            try
            {
                bool isFeaturesExists = _userRoleRepo.GetFeaturesByFeatureName(RoleID, "Company Claim", "Claim Bill Settlement");
                if (isFeaturesExists)
                    ClaimbillStatus = "Yes";
                else
                    ClaimbillStatus = "No";
                isFeaturesExists = _userRoleRepo.GetFeaturesByFeatureName(RoleID, "Company Claim", "Reverse Claim");
                if (lstResultview[0].Type == "Grouper" && isFeaturesExists)
                {
                    ReverseStatus = "Yes";
                }
                else if (lstResult.Count > 0 && isFeaturesExists)
                {
                    //if (isFeaturesExists)
                    ReverseStatus = "Yes";
                }
                else
                {
                    //if (isFeaturesExists)
                    //    ReverseStatus = "Yes";
                   // else
                        ReverseStatus = "No";
                }         
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new { CliamBill = ClaimbillStatus, Reverse = ReverseStatus });
        }
        [HttpGet("GetCompanyDueDateByHospital")]
        public JsonResult GetCompanyDueDateByHospital(string? ClinicIds)
        {
            string CompanyDate = "";
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
            try
            {
                CompanyDate = _groupRepo.GetCompanyDueDateByHospital(HospitalID, ClinicID, ClinicIds);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(CompanyDate);
        }
    }

}


