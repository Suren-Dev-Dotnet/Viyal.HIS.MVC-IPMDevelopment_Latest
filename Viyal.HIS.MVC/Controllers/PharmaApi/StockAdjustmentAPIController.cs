using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PharmacyBizLayer.Domain;
using PharmacyBizLayer.Interface;
using BizLayer.Utilities;
using System.Text.RegularExpressions;
using System.Data;
using BizLayer.Interface;
using System.Globalization;
using PharmacyBizLayer.Repo;
using System.Text;
using System.Diagnostics;
using Emr_web.Common;
using Microsoft.Extensions.Logging;
using BizLayer.Repo;
using BizLayer.Domain;
using DinkToPdf;
using System.Net.Mail;
using Viyal.HIS.Communication.Mail.Model;
using Viyal.HIS.Communication.Mail.Services;
using System.Security;

namespace Emr_web.Controllers.PharmaApi
{
    [Produces("application/json")]
    [Route("Pharma/StockAdjust")]
    public class StockAdjustmentAPIController : Controller
    {
        private readonly IDBConnection _IDBConnection;
        private readonly IErrorlog _errorlog;
        private readonly IMedicineCostingRepo _medicineCostingRepo;
        private readonly IWorkflowRepo _workflowRepo;
        private readonly ILoginRepo _loginRepo;
        private ILicenceRepo _licenceRepo;
        private IHospitalRepo _hospitalRepo;
        private IConfiguration _configuration;
        private IClinicRepo _clinicRepo;
        private IGroupRepo _groupRepo;
        private readonly IEmailService _emailService;
        private IPatientRepo _patientRepo;
        private IUserRoleRepo _userRoleRepo;


        public StockAdjustmentAPIController(IDBConnection iDBConnection, IErrorlog errorlog,IMedicineCostingRepo medicineCostingRepo,IWorkflowRepo workflowRepo,IUserRoleRepo userRoleRepo,ILoginRepo loginRepo, ILicenceRepo licenceRepo, IHospitalRepo hospitalRepo, IConfiguration configuration, IClinicRepo clinicRepo, IEmailService emailService, IPatientRepo patientRepo, IGroupRepo groupRepo)
        {
            _IDBConnection = iDBConnection;
            _errorlog = errorlog;
            _medicineCostingRepo = medicineCostingRepo;
            _workflowRepo = workflowRepo;
            _loginRepo = loginRepo;
            _licenceRepo = licenceRepo;
            _hospitalRepo = hospitalRepo;
            _configuration = configuration;
            _clinicRepo = clinicRepo;
            _emailService = emailService;
            _userRoleRepo = userRoleRepo;
            _groupRepo = groupRepo;
            _patientRepo = patientRepo;

        }
        [HttpGet("GetCurrentStockByDrugCodeByCosting")]
        public JsonResult GetCurrentStockByDrugCodeByCosting(int DrugCode)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
            List<DrugInfo> lstResult = new List<DrugInfo>();
            try
            {
                lstResult = _medicineCostingRepo.GetCurrentStockByDrugCodeByCosting(DrugCode, HospitalID,ClinicID);
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(lstResult);
        }
        [HttpGet("GetCurrentStockByDrugandBatchByCosting")]
        public JsonResult GetCurrentStockByDrugandBatchByCosting(int DrugCode,string Batch,string StoreName)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
            List<DrugInfo> lstResult = new List<DrugInfo>();
            try
            {
                lstResult = _medicineCostingRepo.GetCurrentStockByDrugandBatchByCosting(DrugCode, Batch, HospitalID, ClinicID,StoreName);
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(lstResult);
        }
        [HttpGet("GetLoadMoreCurrentStockByDrugCodeByCosting")]
        public JsonResult GetLoadMoreCurrentStockByDrugCodeByCosting(int DrugCode)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
            List<DrugInfo> lstResult = new List<DrugInfo>();
            try
            {
                lstResult = _medicineCostingRepo.GetLoadMoreCurrentStockByDrugCodeByCosting(DrugCode, HospitalID,ClinicID);
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(lstResult);
        }

        [HttpPost("SaveStockAdjustmentForApproval")]
        public async Task<JsonResult> SaveStockAdjustmentForApproval([FromBody] List<StockAdjustmentInfo> stockAdjustmentInfoList)
        {
            string statusText = "";
            bool success;
            List<StockAdjustmentInfo> drugDetailsList = new List<StockAdjustmentInfo>(); // To hold processed drug details for email

            try
            {
                // Validate input list
                if (stockAdjustmentInfoList == null || stockAdjustmentInfoList.Count == 0)
                {
                    return Json("No stock adjustment info provided.");
                }

                long hospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                string referenceNumber = CommonSetting.GetPurchaseOrderNumber(); // Generate a single reference number for the group

                foreach (var stockAdjustmentInfo in stockAdjustmentInfoList)
                {
                    if (stockAdjustmentInfo.IsApproved)
                    {
                        success = await ProcessStockAdjustmentForApproval(stockAdjustmentInfo, drugDetailsList, referenceNumber);

                    }
                    else
                    {
                        success = await ProcessStockAdjustment(stockAdjustmentInfo, drugDetailsList, referenceNumber);

                    }
                    if (!success)
                    {
                        statusText = "Error processing some drugs.";
                        // Log error for this specific drug here (optional)
                    }
                }

                // Send email for successfully processed drugs
                //if (drugDetailsList.Count > 0)
                //{
                //    await CreateEmailforStockAdjustment(drugDetailsList, referenceNumber);
                //}

                statusText = string.IsNullOrEmpty(statusText) ? "Save Success" : statusText;
            }
            catch (Exception ex)
            {
                // Log exception here for debugging
                statusText = "Logical Error: " + ex.Message;
            }

            return Json(statusText);
        }
        [HttpPost("SaveStockAdjustment")]
        public async Task<JsonResult> SaveStockAdjustment([FromBody] List<StockAdjustmentInfo> stockAdjustmentInfoList)
        {
            string statusText = "";
            bool success;
            string referenceNumber;
            List<StockAdjustmentInfo> drugDetailsList = new List<StockAdjustmentInfo>(); // To hold processed drug details for email
            List<StockAdjustmentInfo> lstResult = new List<StockAdjustmentInfo>();

            try
            {
                // Validate input list
                if (stockAdjustmentInfoList == null || stockAdjustmentInfoList.Count == 0)
                {
                    return Json("No stock adjustment info provided.");
                }

                lstResult = _medicineCostingRepo.IsStockAdjustmentApproved(stockAdjustmentInfoList[0].DrugCode, stockAdjustmentInfoList[0].AfterBatch, stockAdjustmentInfoList[0].StoreName);

                // Validate approval status
                if (lstResult != null && lstResult.Count > 0 && lstResult.Any(result => result.IsApproved == false))
                {
                    // Exit early with a log message or feedback
                    Console.WriteLine("Selected drug was not adjusted because it is not approved.");
                    statusText = "Error processing some drugs.";

                    return Json(statusText);
                }
                long hospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
                long ClinicID = logins[0].ClinicID;
                List<ClinicConfig> lstConfig = _patientRepo.GetClinicConfigByID("ReferenceID", ClinicID, hospitalID);
                string NameSpace = _patientRepo.GetNameSpace("ReferenceID");
                if (lstConfig.Count > 0)
                {
                    byte[] LastTimeStamp = lstConfig[0].LastTimeStamp;

                    lstConfig = _patientRepo.GetClinicConfigTimeStamp("ReferenceID", ClinicID, hospitalID, LastTimeStamp);
                    if (lstConfig.Count > 0)
                    {
                        long MaxCount = lstConfig[0].MaxCount + 1;
                        referenceNumber = lstConfig[0].Prefix + NameSpace + MaxCount;
                        long value = _clinicRepo.UpdateReferenceNumber(hospitalID, ClinicID);
                    }
                    else
                    {
                        lstConfig = _patientRepo.GetClinicConfigByID("ReferenceID", ClinicID, hospitalID);
                        long MaxCount = lstConfig[0].MaxCount + 1;
                        referenceNumber = lstConfig[0].Prefix + NameSpace + MaxCount;
                    }
                    //string referenceNumber = CommonSetting.GetPurchaseOrderNumber(); // Generate a single reference number for the group

                    foreach (var stockAdjustmentInfo in stockAdjustmentInfoList)
                    {
                        if (stockAdjustmentInfo.IsApproved)
                        {
                            success = await ProcessStockAdjustmentForApprovalUser(stockAdjustmentInfo, drugDetailsList, referenceNumber);

                        }
                        else
                        {
                            success = await ProcessStockAdjustmentUser(stockAdjustmentInfo, drugDetailsList, referenceNumber);

                        }
                        if (!success)
                        {
                            statusText = "Error processing some drugs.";
                            // Log error for this specific drug here (optional)
                        }
                    }

                    // Send email for successfully processed drugs
                    if (drugDetailsList.Count > 0 && drugDetailsList[0].IsApproved==false)
                    {
                        await CreateEmailforStockAdjustment(drugDetailsList, referenceNumber);
                    }
                }
                statusText = string.IsNullOrEmpty(statusText) ? "Save Success" : statusText;
            }
            catch (Exception ex)
            {
                // Log exception here for debugging
                statusText = "Logical Error: " + ex.Message;
            }

            return Json(statusText);
        }
       
        private async Task<bool> ProcessStockAdjustmentForApproval(StockAdjustmentInfo stockAdjustmentInfo, List<StockAdjustmentInfo> drugDetailsList, string referenceNumber)
        {
            try
            {
                long hospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                int drugCode = stockAdjustmentInfo.DrugCode;
                string batch = stockAdjustmentInfo.BeforeBatch;
                string store = stockAdjustmentInfo.StoreName;
                bool isApproved = stockAdjustmentInfo.IsApproved;
                string RefNumber = stockAdjustmentInfo.RefNumber;
                long detailResult;

                if (stockAdjustmentInfo.IsAction == "Reject")
                {
                    int drugcode = stockAdjustmentInfo.DrugCode;
                    string ModifiedDatetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    string ModifiedUser = HttpContext.Session.GetString("Userseqid");
                    string StoreName = stockAdjustmentInfo.StoreName;
                    string Status = "Reject";
                    string BatchNo= stockAdjustmentInfo.AfterBatch;
                    string ApproverComments = stockAdjustmentInfo.Approver_Comments;
                    detailResult = _medicineCostingRepo.UpdateIsApproveforStockAdjustmentDetails(drugcode, 2, ModifiedDatetime, ModifiedUser, StoreName, Status, BatchNo, ApproverComments,RefNumber);

                    if (detailResult <= 0) return false;
                    return true;
                }



                long isExistDrug = _medicineCostingRepo.IsStockAdjustmentExists(drugCode, batch, store);

                // Prepare stock adjustment header
                StockAdjustmentHeader stockAdjustmentHeader = new StockAdjustmentHeader
                {
                    SeqID = isExistDrug > 0 ? isExistDrug : 0,
                    RefNumber = referenceNumber,  // Use the passed reference number
                    ModifiedDatetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    ModifiedUser = HttpContext.Session.GetString("Userseqid"),
                    IsApproved = isApproved,
                    Status = isApproved ? "Approved" : "Not Approved"
                };

                if (isExistDrug > 0)
                {
                    // Update existing stock adjustment
                    long headerSeqID = _medicineCostingRepo.UpdateStockAdjustmentHeaderBySeqID(stockAdjustmentHeader);
                    if (headerSeqID <= 0) return false;
                }
                else
                {
                    if (!isApproved)
                    {
                        // Create new stock adjustment
                        stockAdjustmentHeader.RefNumber = referenceNumber;
                        stockAdjustmentHeader.CreatedDatetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        stockAdjustmentHeader.CreatedUser = HttpContext.Session.GetString("Userseqid");

                        long headerSeqID = _medicineCostingRepo.CreateNewStockAdjustment(stockAdjustmentHeader);
                        if (headerSeqID <= 0) return false;
                    }
                    else if (isApproved)
                    {
                        stockAdjustmentHeader.ModifiedDatetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        stockAdjustmentHeader.ModifiedUser = HttpContext.Session.GetString("Userseqid");

                        long headerSeqID = _medicineCostingRepo.CreateNewStockAdjustment(stockAdjustmentHeader);
                        if (headerSeqID <= 0) return false;
                    }
                }



                if (stockAdjustmentInfo.IsAction == "Accept")

                {

                    // Prepare stock adjustment details
                    DateTime now = DateTime.Now;
                    DateTime beforeExpiryDate = GetDataformat(stockAdjustmentInfo.BeforeExpiry, now);
                    DateTime afterExpiryDate = GetDataformat(stockAdjustmentInfo.AfterExpiry, now);


                    StockAdjustmentDetails stockAdjustmentDetails = new StockAdjustmentDetails
                    {
                        HeaderSeqID = stockAdjustmentHeader.SeqID,
                        DrugCode = drugCode,
                        BeforeBatch = stockAdjustmentInfo.BeforeBatch,
                        BeforeExpiry = beforeExpiryDate.ToString("yyyy-MM-dd"),
                        BeforeCost = stockAdjustmentInfo.BeforeCost,
                        BeforeStock = stockAdjustmentInfo.BeforeStock,
                        BeforeMRP = stockAdjustmentInfo.BeforeMRP,
                        AfterBatch = stockAdjustmentInfo.AfterBatch,
                        AfterExpiry = afterExpiryDate.ToString("yyyy-MM-dd"),
                        AfterStock = stockAdjustmentInfo.AfterStock,
                        AfterCost = stockAdjustmentInfo.AfterCost,
                        AfterMRP = stockAdjustmentInfo.AfterMRP,
                        StoreName = store,
                        Approver_Comments = stockAdjustmentInfo.Approver_Comments,
                        CreatedDatetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        CreatedUser = HttpContext.Session.GetString("Userseqid"),
                        ModifiedDatetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        ModifiedUser = HttpContext.Session.GetString("Userseqid"),
                        IsApprove = 1,  // Set IsAction based on the logic above
                        Status = "Accept"
                    };

                   
                    // Only set RefNumber if the record is not approved
                    if (isExistDrug > 0)
                    {
                        detailResult = _medicineCostingRepo.UpdateNewStockAdjustmentDtlForApproval(stockAdjustmentDetails);
                        if (detailResult <= 0) return false;
                    }
                    else
                    {
                        detailResult = _medicineCostingRepo.CreateNewStockAdjustmentDtl(stockAdjustmentDetails);
                        if (detailResult <= 0) return false;
                    }

                    if (isApproved)
                    {
                        // Update current stock costing
                        string remarks = "Stockadjustment";
                        long result = _medicineCostingRepo.UpdateCurrentStockCosting(
                            drugCode, stockAdjustmentDetails.BeforeBatch, stockAdjustmentDetails.AfterBatch,
                            stockAdjustmentDetails.AfterExpiry, stockAdjustmentDetails.AfterStock,
                            stockAdjustmentDetails.AfterCost, stockAdjustmentDetails.AfterMRP, store, remarks,RefNumber);

                        if (result <= 0) return false;
                    }
                }
                // Add to drug details list for email
                drugDetailsList.Add(stockAdjustmentInfo);

                return true;
            }
            catch
            {
                // Handle individual drug processing exceptions here
                return false;
            }
        }

        private async Task<bool> ProcessStockAdjustment(StockAdjustmentInfo stockAdjustmentInfo, List<StockAdjustmentInfo> drugDetailsList, string referenceNumber)
        {
            try
            {
                long hospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                int drugCode = stockAdjustmentInfo.DrugCode;
                string batch = stockAdjustmentInfo.BeforeBatch;
                string store = stockAdjustmentInfo.StoreName;
                bool isApproved = stockAdjustmentInfo.IsApproved;
                string User_Comments = stockAdjustmentInfo.User_Comments;
                List<StockAdjustmentInfo> lstResult = new List<StockAdjustmentInfo>();
                lstResult = _medicineCostingRepo.IsStockAdjustmentApproved(drugCode, batch, store);
                long isExistDrug = _medicineCostingRepo.IsStockAdjustmentExists(drugCode, batch, store);
            

                if (isExistDrug > 0)
                {
                    // Get approval status for existing stock adjustment
                    lstResult = _medicineCostingRepo.IsStockAdjustmentApproved(drugCode, batch, store);

                    // Validate approval status
                    if (lstResult != null && lstResult.Count > 0 && lstResult.Any(result => result.IsApproved==false))
                    {
                        // Exit early with a log message or feedback
                        Console.WriteLine("Selected drug was not adjusted because it is not approved.");
                     
                        return false;
                    }
                }





                // Prepare stock adjustment header
                StockAdjustmentHeader stockAdjustmentHeader = new StockAdjustmentHeader
                {
                    SeqID = isExistDrug > 0 ? isExistDrug : 0,
                    RefNumber = referenceNumber,  // Use the passed reference number
                    ModifiedDatetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    ModifiedUser = HttpContext.Session.GetString("Userseqid"),
                    IsApproved = isApproved,
                    Status = isApproved ? "Approved" : "Not Approved"
                };

                if (isExistDrug > 0)
                {
                    // Update existing stock adjustment
                    long headerSeqID = _medicineCostingRepo.UpdateStockAdjustmentHeaderBySeqID(stockAdjustmentHeader);
                    if (headerSeqID <= 0) return false;

                    //long deleteSeqID = _medicineCostingRepo.DeleteStockadjustmentBySeqID(isExistDrug);
                    //if (deleteSeqID <= 0) return false;
                }
                else
                {
                    if (!isApproved)
                    {
                        // Create new stock adjustment
                        stockAdjustmentHeader.RefNumber = referenceNumber;
                        stockAdjustmentHeader.CreatedDatetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        stockAdjustmentHeader.CreatedUser = HttpContext.Session.GetString("Userseqid");

                        long headerSeqID = _medicineCostingRepo.CreateNewStockAdjustment(stockAdjustmentHeader);
                        if (headerSeqID <= 0) return false;
                    }
                    else if(isApproved)
                    {
                        //stockAdjustmentHeader.CreatedDatetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        //stockAdjustmentHeader.CreatedUser = HttpContext.Session.GetString("Userseqid");
                        stockAdjustmentHeader.ModifiedDatetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        stockAdjustmentHeader.ModifiedUser = HttpContext.Session.GetString("Userseqid");

                        long headerSeqID = _medicineCostingRepo.CreateNewStockAdjustment(stockAdjustmentHeader);
                        if (headerSeqID <= 0) return false;
                    }
                 
                }

                // Prepare stock adjustment details
                DateTime now = DateTime.Now;
                DateTime beforeExpiryDate = GetDataformat(stockAdjustmentInfo.BeforeExpiry, now);
                DateTime afterExpiryDate = GetDataformat(stockAdjustmentInfo.AfterExpiry, now);

                StockAdjustmentDetails stockAdjustmentDetails = new StockAdjustmentDetails
                {
                    HeaderSeqID = stockAdjustmentHeader.SeqID,
                    //RefNumber = !isApproved  
                    //? referenceNumber // Assign the new reference number if not approved
                    //: stockAdjustmentHeader.RefNumber,// Retain the existing reference number if approved
                    DrugCode = drugCode,
                    RefNumber = referenceNumber,
                    BeforeBatch = stockAdjustmentInfo.BeforeBatch,
                    BeforeExpiry = beforeExpiryDate.ToString("yyyy-MM-dd"),
                    BeforeCost = stockAdjustmentInfo.BeforeCost,
                    BeforeStock = stockAdjustmentInfo.BeforeStock,
                    BeforeMRP = stockAdjustmentInfo.BeforeMRP,
                    AfterBatch = stockAdjustmentInfo.AfterBatch,
                    AfterExpiry = afterExpiryDate.ToString("yyyy-MM-dd"),
                    AfterStock = stockAdjustmentInfo.AfterStock,
                    AfterCost = stockAdjustmentInfo.AfterCost,
                    AfterMRP = stockAdjustmentInfo.AfterMRP,
                    StoreName = store,
                    User_Comments = stockAdjustmentInfo.User_Comments 

                };
                // Only set RefNumber if the record is not approved
 
                long detailResult = _medicineCostingRepo.CreateNewStockAdjustmentDtl(stockAdjustmentDetails);
                if (detailResult <= 0) return false;

                if (isApproved)
                {
                    // Update current stock costing
                    string remarks = "Stockadjustment";
                    long result = _medicineCostingRepo.UpdateCurrentStockCosting(
                        drugCode, stockAdjustmentDetails.BeforeBatch, stockAdjustmentDetails.AfterBatch,
                        stockAdjustmentDetails.AfterExpiry, stockAdjustmentDetails.AfterStock,
                        stockAdjustmentDetails.AfterCost, stockAdjustmentDetails.AfterMRP, store, remarks,referenceNumber);

                    if (result <= 0) return false;
                }

                // Add to drug details list for email
                drugDetailsList.Add(stockAdjustmentInfo);

                return true;
            }
            catch
            {
                // Handle individual drug processing exceptions here
                return false;
            }
        }
        private async Task<bool> ProcessStockAdjustmentForApprovalUser(StockAdjustmentInfo stockAdjustmentInfo, List<StockAdjustmentInfo> drugDetailsList, string referenceNumber)
        {
            try
            {
                long hospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                int drugCode = stockAdjustmentInfo.DrugCode;
                string batch = stockAdjustmentInfo.BeforeBatch;
                string store = stockAdjustmentInfo.StoreName;
                bool isApproved = stockAdjustmentInfo.IsApproved;
                long detailResult;

                long isExistDrug = _medicineCostingRepo.IsStockAdjustmentExists(drugCode, batch, store);

                // Prepare stock adjustment header
                StockAdjustmentHeader stockAdjustmentHeader = new StockAdjustmentHeader
                {
                    SeqID = isExistDrug > 0 ? isExistDrug : 0,
                    RefNumber = referenceNumber,  // Use the passed reference number
                    ModifiedDatetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    ModifiedUser = HttpContext.Session.GetString("Userseqid"),
                    IsApproved = isApproved,
                    Status = isApproved ? "Approved" : "Not Approved"
                };

                if (isExistDrug > 0)
                {
                    // Update existing stock adjustment
                    long headerSeqID = _medicineCostingRepo.UpdateStockAdjustmentHeaderBySeqID(stockAdjustmentHeader);
                    if (headerSeqID <= 0) return false;

                    //long deleteSeqID = _medicineCostingRepo.DeleteStockadjustmentBySeqID(isExistDrug);
                    //if (deleteSeqID <= 0) return false;
                }
                else
                {
                    if (!isApproved)
                    {
                        // Create new stock adjustment
                        stockAdjustmentHeader.RefNumber = referenceNumber;
                        stockAdjustmentHeader.CreatedDatetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        stockAdjustmentHeader.CreatedUser = HttpContext.Session.GetString("Userseqid");

                        long headerSeqID = _medicineCostingRepo.CreateNewStockAdjustment(stockAdjustmentHeader);
                        if (headerSeqID <= 0) return false;
                    }
                    else if (isApproved)
                    {
                        stockAdjustmentHeader.RefNumber = referenceNumber;
                        stockAdjustmentHeader.CreatedDatetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        stockAdjustmentHeader.CreatedUser = HttpContext.Session.GetString("Userseqid");
                        stockAdjustmentHeader.ModifiedDatetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        stockAdjustmentHeader.ModifiedUser = HttpContext.Session.GetString("Userseqid");

                        long headerSeqID = _medicineCostingRepo.CreateNewStockAdjustment(stockAdjustmentHeader);
                        if (headerSeqID <= 0) return false;
                    }

                }

                // Prepare stock adjustment details
                DateTime now = DateTime.Now;
                DateTime beforeExpiryDate = GetDataformat(stockAdjustmentInfo.BeforeExpiry, now);
                DateTime afterExpiryDate = GetDataformat(stockAdjustmentInfo.AfterExpiry, now);

                StockAdjustmentDetails stockAdjustmentDetails = new StockAdjustmentDetails
                {
                    HeaderSeqID = stockAdjustmentHeader.SeqID,
                    DrugCode = drugCode,
                    RefNumber = referenceNumber,
                    BeforeBatch = stockAdjustmentInfo.BeforeBatch,
                    BeforeExpiry = beforeExpiryDate.ToString("yyyy-MM-dd"),
                    BeforeCost = stockAdjustmentInfo.BeforeCost,
                    BeforeStock = stockAdjustmentInfo.BeforeStock,
                    BeforeMRP = stockAdjustmentInfo.BeforeMRP,
                    AfterBatch = stockAdjustmentInfo.AfterBatch,
                    AfterExpiry = afterExpiryDate.ToString("yyyy-MM-dd"),
                    AfterStock = stockAdjustmentInfo.AfterStock,
                    AfterCost = stockAdjustmentInfo.AfterCost,
                    AfterMRP = stockAdjustmentInfo.AfterMRP,
                    StoreName = store,
                    User_Comments=stockAdjustmentInfo.User_Comments,
                    Approver_Comments = stockAdjustmentInfo.Approver_Comments,
                    CreatedDatetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    CreatedUser = HttpContext.Session.GetString("Userseqid"),
                    ModifiedDatetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    ModifiedUser = HttpContext.Session.GetString("Userseqid"),
                    IsApprove = 1,
                    Status = "Approved"


                };
                // Only set RefNumber if the record is not approved

                if (isExistDrug > 0)
                {
                    detailResult = _medicineCostingRepo.UpdateNewStockAdjustmentDtlForApproval(stockAdjustmentDetails);
                    if (detailResult <= 0) return false;
                }
                else
                {
                    detailResult = _medicineCostingRepo.CreateNewStockAdjustmentDtl(stockAdjustmentDetails);
                    if (detailResult <= 0) return false;
                }


                if (isApproved)
                {
                    // Update current stock costing
                    string remarks = "Stockadjustment";
                    long result = _medicineCostingRepo.UpdateCurrentStockCosting(
                        drugCode, stockAdjustmentDetails.BeforeBatch, stockAdjustmentDetails.AfterBatch,
                        stockAdjustmentDetails.AfterExpiry, stockAdjustmentDetails.AfterStock,
                        stockAdjustmentDetails.AfterCost, stockAdjustmentDetails.AfterMRP, store, remarks,referenceNumber);

                    if (result <= 0) return false;
                }

                // Add to drug details list for email
                drugDetailsList.Add(stockAdjustmentInfo);

                return true;
            }
            catch
            {
                // Handle individual drug processing exceptions here
                return false;
            }
        }
        private async Task<bool> ProcessStockAdjustmentUser(StockAdjustmentInfo stockAdjustmentInfo, List<StockAdjustmentInfo> drugDetailsList, string referenceNumber)
        {
            try
            {
                long hospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                int drugCode = stockAdjustmentInfo.DrugCode;
                string batch = stockAdjustmentInfo.BeforeBatch;
                string store = stockAdjustmentInfo.StoreName;
                bool isApproved = stockAdjustmentInfo.IsApproved;
                string User_Comments = stockAdjustmentInfo.User_Comments;
                List<StockAdjustmentInfo> lstResult = new List<StockAdjustmentInfo>();
                lstResult = _medicineCostingRepo.IsStockAdjustmentApproved(drugCode, batch, store);
                long isExistDrug = _medicineCostingRepo.IsStockAdjustmentExists(drugCode, batch, store);


                if (isExistDrug > 0)
                {
                    // Get approval status for existing stock adjustment
                    lstResult = _medicineCostingRepo.IsStockAdjustmentApproved(drugCode, batch, store);

                    // Validate approval status
                    if (lstResult != null && lstResult.Count > 0 && lstResult.Any(result => result.IsApproved == false))
                    {
                        // Exit early with a log message or feedback
                        Console.WriteLine("Selected drug was not adjusted because it is not approved.");

                        return false;
                    }
                }





                // Prepare stock adjustment header
                StockAdjustmentHeader stockAdjustmentHeader = new StockAdjustmentHeader
                {
                    SeqID = isExistDrug > 0 ? isExistDrug : 0,
                    RefNumber = referenceNumber,  // Use the passed reference number
                    ModifiedDatetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    ModifiedUser = HttpContext.Session.GetString("Userseqid"),
                    IsApproved = isApproved,
                    Status = isApproved ? "Approved" : "Not Approved"
                };

                if (isExistDrug > 0)
                {
                    // Update existing stock adjustment
                    long headerSeqID = _medicineCostingRepo.UpdateStockAdjustmentHeaderBySeqID(stockAdjustmentHeader);
                    if (headerSeqID <= 0) return false;

                    //long deleteSeqID = _medicineCostingRepo.DeleteStockadjustmentBySeqID(isExistDrug);
                    //if (deleteSeqID <= 0) return false;
                }
                else
                {
                    if (!isApproved)
                    {
                        // Create new stock adjustment
                        stockAdjustmentHeader.RefNumber = referenceNumber;
                        stockAdjustmentHeader.CreatedDatetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        stockAdjustmentHeader.CreatedUser = HttpContext.Session.GetString("Userseqid");

                        long headerSeqID = _medicineCostingRepo.CreateNewStockAdjustment(stockAdjustmentHeader);
                        if (headerSeqID <= 0) return false;
                    }
                    else if (isApproved)
                    {
                        //stockAdjustmentHeader.CreatedDatetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        //stockAdjustmentHeader.CreatedUser = HttpContext.Session.GetString("Userseqid");
                        stockAdjustmentHeader.ModifiedDatetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        stockAdjustmentHeader.ModifiedUser = HttpContext.Session.GetString("Userseqid");

                        long headerSeqID = _medicineCostingRepo.CreateNewStockAdjustment(stockAdjustmentHeader);
                        if (headerSeqID <= 0) return false;
                    }

                }

                // Prepare stock adjustment details
                DateTime now = DateTime.Now;
                DateTime beforeExpiryDate = GetDataformat(stockAdjustmentInfo.BeforeExpiry, now);
                DateTime afterExpiryDate = GetDataformat(stockAdjustmentInfo.AfterExpiry, now);

                StockAdjustmentDetails stockAdjustmentDetails = new StockAdjustmentDetails
                {
                    HeaderSeqID = stockAdjustmentHeader.SeqID,
                    //RefNumber = !isApproved  
                    //? referenceNumber // Assign the new reference number if not approved
                    //: stockAdjustmentHeader.RefNumber,// Retain the existing reference number if approved
                    DrugCode = drugCode,
                    RefNumber = referenceNumber,
                    BeforeBatch = stockAdjustmentInfo.BeforeBatch,
                    BeforeExpiry = beforeExpiryDate.ToString("yyyy-MM-dd"),
                    BeforeCost = stockAdjustmentInfo.BeforeCost,
                    BeforeStock = stockAdjustmentInfo.BeforeStock,
                    BeforeMRP = stockAdjustmentInfo.BeforeMRP,
                    AfterBatch = stockAdjustmentInfo.AfterBatch,
                    AfterExpiry = afterExpiryDate.ToString("yyyy-MM-dd"),
                    AfterStock = stockAdjustmentInfo.AfterStock,
                    AfterCost = stockAdjustmentInfo.AfterCost,
                    AfterMRP = stockAdjustmentInfo.AfterMRP,
                    StoreName = store,
                    User_Comments = stockAdjustmentInfo.User_Comments,
                    CreatedDatetime= DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    CreatedUser= HttpContext.Session.GetString("Userseqid"),
                    ModifiedDatetime= DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    ModifiedUser= HttpContext.Session.GetString("Userseqid"),
                    IsApprove=0,
                    Status="Not Approved"


                };
                // Only set RefNumber if the record is not approved

                long detailResult = _medicineCostingRepo.CreateNewStockAdjustmentDtl(stockAdjustmentDetails);
                if (detailResult <= 0) return false;

                if (isApproved)
                {
                    // Update current stock costing
                    string remarks = "Stockadjustment";
                    long result = _medicineCostingRepo.UpdateCurrentStockCosting(
                        drugCode, stockAdjustmentDetails.BeforeBatch, stockAdjustmentDetails.AfterBatch,
                        stockAdjustmentDetails.AfterExpiry, stockAdjustmentDetails.AfterStock,
                        stockAdjustmentDetails.AfterCost, stockAdjustmentDetails.AfterMRP, store, remarks, referenceNumber);

                    if (result <= 0) return false;
                }

                // Add to drug details list for email
                drugDetailsList.Add(stockAdjustmentInfo);

                return true;
            }
            catch
            {
                // Handle individual drug processing exceptions here
                return false;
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

        [HttpGet("GetStockAdjustment")]
        public JsonResult GetStockAdjustment()
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
            List<StockAdjustmentInfo> lstResult = new List<StockAdjustmentInfo>();
            try
            {
                lstResult = _medicineCostingRepo.GetStockAdjustment(HospitalID, ClinicID);
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(lstResult);
        }

        [HttpGet("GetStockAdjustmentForApproval")]
        public JsonResult GetStockAdjustmentForApproval()
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
            List<StockAdjustmentInfo> lstResult = new List<StockAdjustmentInfo>();
            try
            {
               
                lstResult = _medicineCostingRepo.GetStockAdjustmentForApproval(HospitalID, ClinicID);
                //lstResult = _workflowRepo.GetuserDetailsByUserSeqId(lstResult);
                foreach (var item in lstResult)
                {
                    item.UserName = Encrypt_Decrypt.Decrypt(item.UserName);
                }
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(lstResult);
        }

        [HttpGet("GetStockAdjustmentDetailsByRefNo")]
        public JsonResult GetStockAdjustmentDetailsByRefNo(string RefNo)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
            List<StockAdjustmentInfo> lstResult = new List<StockAdjustmentInfo>();
            try
            {
                lstResult = _medicineCostingRepo.GetStockAdjustmentDetailsByRefNo(HospitalID, ClinicID, RefNo);
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(lstResult);
        }

        [HttpGet("IsUsernameCorrect")]
        public int IsUsernameCorrect (long UserId, string Password)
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
                    //lstLogin = _workflowRepo.GetUserDetailsByOrderId(OrderId);
                    retValue = 1;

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

        private async Task<IActionResult> CreateEmailforStockAdjustment(List<StockAdjustmentInfo> stockAdjustmentInfoList, string referenceNumber)//StockAdjustmentDetails
        {
            List<Patient> lstPatient = new List<Patient>();
            List<HospitalMaster> lst = new List<HospitalMaster>();
            List<ClinicMaster> Cliniclst = new List<ClinicMaster>();
            List<GroupMaster> Grouplst = new List<GroupMaster>();
            //List<SupplierMaster> supplierDtls = new List<SupplierMaster>();
            //List<SupplierMaster> lstResult = new List<SupplierMaster>();
            List<string> lstUpdatedFields = new List<string>();

            try
            {
                if (stockAdjustmentInfoList == null || !stockAdjustmentInfoList.Any())
                {
                    _errorlog.WriteErrorLog("No stock adjustment info available for email generation.");
                    return Json(new { ret = "No data to process for email." });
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
                //string otp = Convert.ToString(OTP);
                Cliniclst = _clinicRepo.GetClinicDetails(Hospitalid, Clincid);
                ClinicMail = Cliniclst[0].PrimaryEmailAddress;
                SecondaryMail = Cliniclst[0].SecondaryEmailAddress ?? string.Empty;
                //string[] ccEmailArray = SecondaryMail.Split(',');
                //List<MailAddress> validCcEmails = new List<MailAddress>();

                //foreach (string email in ccEmailArray)
                //{
                //    string trimmedEmail = email.Trim();
                //    try
                //    {
                //        validCcEmails.Add(new MailAddress(trimmedEmail));
                //    }
                //    catch (FormatException)
                //    {
                //        Console.WriteLine($"Invalid email address: {trimmedEmail}");
                //    }
                //}

                //supplierDtls = _supplierMasterRepo.GetSupplierDetailsBySeqId(supplierMaster.PH_SupplierID);



                if (stockAdjustmentInfoList.Count > 0)
                    {
                        EmailTitle = "Mail For StockAdjustment Changes";
                        emailSubject = "Subject: Review and Action Required: Stock Adjustment Details for Request ID "+ referenceNumber;

                        // Prepare the table structure for drug details
                        string tableContent = "<table border='1' style='border-collapse: collapse; width: 100%;'>";
                        tableContent += "<thead>";
                    tableContent += "<tr>";
                    tableContent += "<th style='padding: 8px; text-align: center; background-color: #f2f2f2;' rowspan='2'>SL No</th>";
                    tableContent += "<th style='padding: 8px; text-align: center; background-color: #f2f2f2;' rowspan='2'>Drug Name</th>";
                    tableContent += "<th style='padding: 8px; text-align: center; background-color: #f2f2f2;' rowspan='2'>Batch Number</th>";
                    tableContent += "<th style='padding: 8px; text-align: center; background-color: #f2f2f2;' colspan='4'>Values before stock adjustment</th>";
                    tableContent += "<th style='padding: 8px; text-align: center; background-color: #f2f2f2;' colspan='4'>Values after stock adjustment</th>";
                    tableContent += "<th style='padding: 8px; text-align: center; background-color: #f2f2f2;' rowspan='2'>Requester Comments</th>";
                    tableContent += "</tr>";
                    tableContent += "<tr>";
                    tableContent += "<th style='padding: 8px; text-align: center; background-color: #f2f2f2;'>Stock</th>";
                    tableContent += "<th style='padding: 8px; text-align: center; background-color: #f2f2f2;'>Rate</th>";
                    tableContent += "<th style='padding: 8px; text-align: center; background-color: #f2f2f2;'>MRP</th>";
                    tableContent += "<th style='padding: 8px; text-align: center; background-color: #f2f2f2;'>Expiry Date</th>";
                    tableContent += "<th style='padding: 8px; text-align: center; background-color: #f2f2f2;'>Stock</th>";
                    tableContent += "<th style='padding: 8px; text-align: center; background-color: #f2f2f2;'>Rate</th>";
                    tableContent += "<th style='padding: 8px; text-align: center; background-color: #f2f2f2;'>MRP</th>";
                    tableContent += "<th style='padding: 8px; text-align: center; background-color: #f2f2f2;'>Expiry Date</th>";
                    tableContent += "</tr>";
                    tableContent += "</thead>";

                        tableContent += "<tbody>";
                    int serialNumber = 1;
                        foreach (var drug in stockAdjustmentInfoList)
                        {
                            tableContent += "<tr>";
                        tableContent += $"<td style='padding: 8px; text-align: center;'>{serialNumber++}</td>";
                        tableContent += $"<td style='padding: 8px;'>{drug.DrugName}</td>";

                        // Batch No (no condition needed)
                        tableContent += $"<td style='padding: 8px;'>{drug.AfterBatch}</td>";

                            // Before Stock
                        tableContent += $"<td style='padding: 8px;'>{drug.BeforeStock}</td>";
                        tableContent += $"<td style='padding: 8px;'>{drug.BeforeCost}</td>";
                        tableContent += $"<td style='padding: 8px;'>{drug.BeforeMRP}</td>";
                        tableContent += $"<td style='padding: 8px;'>{drug.BeforeExpiry}</td>";

                        // After Stock - highlight if not equal to Before Stock

                        if (Math.Abs(drug.AfterStock - drug.BeforeStock) > 20)
                            tableContent += $"<td style='padding: 8px; color: red; font-weight: bold;'>{drug.AfterStock}</td>";
                        else if (drug.AfterStock != drug.BeforeStock)
                            tableContent += $"<td style='padding: 8px; color: red;'>{drug.AfterStock}</td>";
                        else
                            tableContent += $"<td style='padding: 8px;'>{drug.AfterStock}</td>";
                        
                         if (drug.BeforeCost != drug.AfterCost)
                             tableContent += $"<td style='padding: 8px; color: red;'>{drug.AfterCost}</td>";
                         else
                             tableContent += $"<td style='padding: 8px;'>{drug.AfterCost}</td>";


                            if (drug.BeforeMRP != drug.AfterMRP)
                                tableContent += $"<td style='padding: 8px; color: red;'>{drug.AfterMRP}</td>";
                            else
                                tableContent += $"<td style='padding: 8px;'>{drug.AfterMRP}</td>";
                            if (drug.BeforeExpiry != drug.AfterExpiry)
                                tableContent += $"<td style='padding: 8px; color: red;'>{drug.AfterExpiry}</td>";
                            else
                                tableContent += $"<td style='padding: 8px;'>{drug.AfterExpiry}</td>";

                            tableContent += $"<td style='padding: 8px;'>{drug.User_Comments}</td>";


                        tableContent += "</tr>";
                        }
                        tableContent += "</tbody>";
                        tableContent += "</table>";

                   // content = $"<h>REQUEST ID NO : {referenceNumber}</h>";
                    content += $"<p>The user {Encrypt_Decrypt.Decrypt(logins[0].UserName)} has made adjustments to the drug batches under request ID " + referenceNumber +
                        $".Please review the details below and take the necessary action by logging " +
                        $"into the KnockDok application. </p>";
                    content += "<p><b>Note:</b> The values marked in red have been modified by the user. " +
                     "If the stock adjustment quantity is modified to be greater than 20 or less than 20, it will be displayed in bold red color.</p>";
                    //content = "<h>REQUEST ID NO : <request No>. </h>";
                    //content += "<p>The user <User Name> has requested to Modify a Drug list in Stock Adjustment. If you would like to authorize this action, please login and Approve the modify or reject.</p>";
                    //content = content.Replace("<User Name>", Encrypt_Decrypt.Decrypt(logins[0].UserName));
                    //content = content.Replace("<request No>", referenceNumber);
                    //content = content.Replace("<Drug Code>", (stockAdjustmentInfoList[0].DrugCode).ToString());
                    content += tableContent; // Append the table


                        //content = content.Replace("<####>", otp);
                        linksmp = content;

                        

                        var email = new EMailMessage
                        {
                            From = new MailAddress(sendmail),
                            // cc = new MailAddress(SecondaryMail),
                            cc = !string.IsNullOrEmpty(SecondaryMail) ? new[] { new MailAddress(SecondaryMail) } : Array.Empty<MailAddress>(), // Use empty array instead of null
                            Recipients = new[] { new MailAddress(ClinicMail) },
                            Subject = emailSubject,
                            Body = linksmp,
                            IsBodyHtml = true,
                        };
                        bool IsSuccess = await _emailService.SendSimpleEmailAsync(email);
                        if(IsSuccess)
                        {
                            _errorlog.WriteErrorLog("Email success.");
                            return Json(new { ret = "Email success." });
                        }
                        else
                        {
                            _errorlog.WriteErrorLog("Email not Success.");
                            return Json(new { ret = "Email not Success." });
                        }
                    }
                  
 
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new { ret = "Success" });

        }

        [HttpGet("GetStockAdjustmentHistoryByDrugCodeAndStore")]
        public List<StockAdjustmentInfo> GetStockAdjustmentHistoryByDrugCodeAndStore(int DrugCode, string Waherhoues,string BatchNo) 
        {
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<StockAdjustmentInfo> lstResult = new List<StockAdjustmentInfo>();
            try
            {
                lstResult = _medicineCostingRepo.GetStockAdjustmentHistoryByDrugCodeAndStore(HospitalId, DrugCode, Waherhoues,BatchNo);
                foreach (var item in lstResult)
                {
                    item.CreatedUserName = Encrypt_Decrypt.Decrypt(item.CreatedUserName);
                    item.ModifiedUserName = Encrypt_Decrypt.Decrypt(item.ModifiedUserName);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        [HttpGet("GetCurrentStockHistoryByDrugCodeByCosting")]
        public JsonResult GetCurrentStockHistoryByDrugCodeByCosting(int DrugCode)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
            List<DrugInfo> lstResult = new List<DrugInfo>();
            try
            {
                lstResult = _medicineCostingRepo.GetCurrentStockHistoryByDrugCodeByCosting(DrugCode, HospitalID, ClinicID);
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(lstResult);
        }

        [HttpGet("GetDrugFromDrugMasterByclinic")]
        public JsonResult GetDrugFromDrugMasterByclinic(string? SearchTearm)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
            List<DrugFreeSearch> lstResult = new List<DrugFreeSearch>();
            try
            {
                lstResult = _medicineCostingRepo.GetDrugFromDrugMasterByclinic(SearchTearm, HospitalID,ClinicID);
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(lstResult);
        }

        [HttpGet("GetDrugFromDrugMasterHistoryByclinic")]
        public JsonResult GetDrugFromDrugMasterHistoryByclinic(string? SearchTearm)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
            List<DrugFreeSearch> lstResult = new List<DrugFreeSearch>();
            try
            {
                lstResult = _medicineCostingRepo.GetDrugFromDrugMasterHistoryByclinic(SearchTearm, HospitalID, ClinicID);
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(lstResult);
        }

        [HttpGet("GetUserDetailsForStockAdjustmentByHospitalId")]
        public List<Login> GetUserDetailsForStockAdjustmentByHospitalId()
        {
            List<Login> lstResult = new List<Login>();
            List<FeaturesInfo> lstfeatures = new List<FeaturesInfo>();

            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));

                int UserID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));
                List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
                long ClinicID = logins[0].ClinicID; // code added for ticket no 293
                long RoleID = Convert.ToInt64(HttpContext.Session.GetString("Roleid"));

                lstfeatures = _userRoleRepo.GetAllFeaturesByRoleID(RoleID);
                var FeatureId = lstfeatures
                    .Where(f => f.FeatureName == "Save & Approve")
                    .Select(f => f.FeatureId)
                    .FirstOrDefault();
                lstResult = _medicineCostingRepo.GetUserDetailsForStockAdjustmentByHospitalId(HospitalID, ClinicID,FeatureId);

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

    }
}