using BizLayer.Domain;
using BizLayer.Interface;
using BizLayer.Utilities;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;

namespace Emr_web.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class CorporateMasterApiController : Controller
    {

        private IDBConnection _IDBConnection;
        private IErrorlog _errorlog;
        private IPatientRepo _patientRepo;
        private IHospitalRepo _hospitalRepo;
        private ICorporateMasterRepo _corporateMasterRepo;
        private ICorporateInvoiceRepo _CorporateInvoiceRepo;
        private readonly IOrderRepo _orderRepo;

        public CorporateMasterApiController(IDBConnection iDBConnection, IOrderRepo orderRepo, IErrorlog errorlog, IPatientRepo patientRepo, IHospitalRepo hospitalRepo, ICorporateMasterRepo corporateMasterRepo, ICorporateInvoiceRepo corporateInvoiceRepo)
        {
            _IDBConnection = iDBConnection;
            _errorlog = errorlog;
            _patientRepo = patientRepo;
            _hospitalRepo = hospitalRepo;
            _corporateMasterRepo = corporateMasterRepo;
            _CorporateInvoiceRepo = corporateInvoiceRepo;
            _orderRepo = orderRepo;
        }

        [HttpGet("GetCorporateTypeByHospitalId")]
        public List<CorporateTypeMaster> GetCorporateTypeByHospitalId()
        {
            List<CorporateTypeMaster> lstResult = new List<CorporateTypeMaster>();
            try
            {
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _corporateMasterRepo.GetCorporateTypeByHospitalId(Hospitalid);
            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }
            return lstResult;
        }
        [HttpPost("CreateNewCorporateMaster")]
        public long CreateNewCorporateMaster([FromBody] CorporateMaster corporateMaster)
        {
            long retValue = 0;
            try
            {
                TimezoneUtility timezoneUtility = new TimezoneUtility();
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                corporateMaster.CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));
                corporateMaster.CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                corporateMaster.HospitalID = Hospitalid;
                corporateMaster.IsActive = true;
                retValue = _corporateMasterRepo.CreateNewCorporateMaster(corporateMaster);
            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }
            return retValue;
        }

        [HttpGet("GetAllCorporateMaster")]
        public List<CorporateMaster> GetAllCorporateMaster()
        {
            List<CorporateMaster> lstResult = new List<CorporateMaster>();
            try
            {
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _corporateMasterRepo.GetAllCorporateMaster(Hospitalid);
            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }
            return lstResult;
        }
        [HttpGet("GetCorporateMasterByCorpId")]
        public List<CorporateMaster> GetCorporateMasterByCorpId(long CorporateId)
        {
            List<CorporateMaster> lstResult = new List<CorporateMaster>();
            try
            {
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _corporateMasterRepo.GetCorporateMasterCorpId(Hospitalid, CorporateId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        [HttpPost("UpdateCroporateMaster")]
        public int UpdateCroporateMaster([FromBody] CorporateMaster corporateMaster)
        {
            int retValue = 0;
            try
            {
                TimezoneUtility timezoneUtility = new TimezoneUtility();
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                corporateMaster.ModifiedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));
                corporateMaster.ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                corporateMaster.HospitalID = Hospitalid;
                retValue = _corporateMasterRepo.UpdateCroporateMaster(corporateMaster);
            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }
            return retValue;
        }
        [HttpGet("GetReferralDueBillByHospitalId")]
        public List<OrderHeader> GetReferralDueBillByHospitalId()
        {
            List<OrderHeader> lstResult = new List<OrderHeader>();
            try
            {
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _corporateMasterRepo.GetReferralDueBillByHospitalId(Hospitalid);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        [HttpGet("GetReferralDueByDate")]
        public List<OrderHeader> GetReferralDueByDate(long CorporateId, string FromDate, string ToDate)
        {
            List<OrderHeader> lstResult = new List<OrderHeader>();
            try
            {
                if (string.IsNullOrWhiteSpace(FromDate))
                {
                    string StartDate = _CorporateInvoiceRepo.GetCorporateFromDateByCompany(CorporateId);
                    if (StartDate != "")
                        FromDate = StartDate;
                    else
                        FromDate = ToDate;
                }
                DateTime ExDate = DateTime.Now;
                DateTime EffetvieDate = GetDataformat(FromDate, ExDate);
                DateTime EffetvieToDate = GetDataformat(ToDate, ExDate);
                string FDate = EffetvieDate.ToString("yyyy-MM-dd " + " " + "00:00:00");
                string TDate = EffetvieToDate.ToString("yyyy-MM-dd" + " " + "23:59:59");
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _corporateMasterRepo.GetReferralDueByDate(CorporateId, FDate, TDate, Hospitalid);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        [HttpGet("GetReferralDueBySearch")]
        public List<CorporateMaster> GetReferralDueBySearch(string Search, string FromDate, string ToDate)
        {
            List<CorporateMaster> lstResult = new List<CorporateMaster>();
            try
            {
                DateTime ExDate = DateTime.Now;
                DateTime EffetvieDate = GetDataformat(FromDate, ExDate);
                DateTime EffetvieToDate = GetDataformat(ToDate, ExDate);
                string FDate = EffetvieDate.ToString("yyyy-MM-dd " + " " + "00:00:00");
                string TDate = EffetvieToDate.ToString("yyyy-MM-dd" + " " + "23:59:59");
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _corporateMasterRepo.GetReferralDueBySearch(Search, FDate, TDate, Hospitalid);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        [HttpPost("CorporateInvoiceCreation")]
        public List<OrderHeader> CorporateInvoiceCreation([FromBody] CorporateInvoiceView corporateInvoice)
        {
            List<OrderHeader> lstResult = new List<OrderHeader>();
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            try
            {
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";

                DateTime ExDate = DateTime.Now;
                DateTime EffetvieDate = GetDataformat(corporateInvoice.FromDate, ExDate);
                DateTime EffetvieToDate = GetDataformat(corporateInvoice.ToDate, ExDate);
                string FDate = EffetvieDate.ToString("yyyy-MM-dd " + " " + "00:00:00");
                string TDate = EffetvieToDate.ToString("yyyy-MM-dd" + " " + "23:59:59");
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                if (corporateInvoice.CorporateDtls.Count > 0)
                {
                    decimal BillAmount = corporateInvoice.CorporateDtls.Sum(x => x.BillAmount);
                    long MaxNumber = _CorporateInvoiceRepo.InvoiceMaxNumber();
                    string BatchNumber = MakeIntoSequence(MaxNumber, 5);
                    CorporateInvoiceHdrInfo corporateInvoiceHdrInfo = new CorporateInvoiceHdrInfo()
                    {
                        HIS_Corporate = BillAmount,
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
                        HIS_ClaimType = "",
                        HIS_ClaimComments = "",
                        HIS_Active = true,
                        HIS_CreateDt = timezoneUtility.Gettimezone(Timezoneid),
                        HIS_CREATEDBY = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                        HIS_MODIFYBY = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                        HIS_MODIFYDATE = timezoneUtility.Gettimezone(Timezoneid),
                        HIS_ClaimTransType = "",
                        HIS_TransReferenceNo = "",
                        HIS_BatchID = BatchNumber,
                        CompanyID = corporateInvoice.CorporateId,
                        HospitalID = Hospitalid
                    };
                    bool isSuccessHdr = _CorporateInvoiceRepo.InsertNewCorporateInvoice(corporateInvoiceHdrInfo);
                    if (isSuccessHdr)
                    {
                        for (int count = 0; count < corporateInvoice.CorporateDtls.Count; count++)
                        {
                            int RowCount = count;
                            CorporateInvoiceDtlInfo corporateInvoiceDtlInfo = new CorporateInvoiceDtlInfo()
                            {
                                HIS_BatchID = corporateInvoiceHdrInfo.HIS_BatchID,
                                HIS_BillNO = corporateInvoice.CorporateDtls[count].OrderID,
                                HIS_PatientID = corporateInvoice.CorporateDtls[count].OrderPatientID,
                                HIS_BillAMT = corporateInvoice.CorporateDtls[count].BillAmount,
                                HIS_BillActive = true,
                                HIS_Active = true,
                                HIS_CreateDt = timezoneUtility.Gettimezone(Timezoneid),
                                HIS_CREATEDBY = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                HIS_MODIFYBY = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                HIS_MODIFYDATE = timezoneUtility.Gettimezone(Timezoneid),
                                HIS_BILLRECEIVEAMT = corporateInvoice.CorporateDtls[count].BillAmount,
                                HIS_TransHrdSeqID = corporateInvoiceHdrInfo.HIS_TransID
                            };
                            int Result = _CorporateInvoiceRepo.InsertCorporateDtl(corporateInvoiceDtlInfo);
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        [HttpGet("GetPrintDeatilsByInvoiceBill")]
        public JsonResult GetPrintDeatilsByInvoiceBill(long BillNo)
        {
            List<CorporateInvoiceDtlInfo> lstResult = new List<CorporateInvoiceDtlInfo>();
            List<OrderDetails> lstOrderDetails = new List<OrderDetails>();
            List<OrderDetails> OrderDetails = new List<OrderDetails>();
            List<HospitalMaster> lstHospital = new List<HospitalMaster>();
            List<CorporateMaster> lstCorporate = new List<CorporateMaster>();
            List<MyPatient> lstPatient = new List<MyPatient>();
            try
            {
                long OrderId = 0;
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));

                lstResult = _CorporateInvoiceRepo.GetPrintDeatilsByInvoiceBill(BillNo, Hospitalid);

                if (lstResult.Count() > 0)
                {
                    lstCorporate = _corporateMasterRepo.GetCorporateMasterCorpId(Hospitalid, lstResult[0].CompanyID);
                    for (int i = 0; i < lstResult.Count(); i++)
                    {
                        OrderId = lstResult[i].HIS_BillNO;
                        lstOrderDetails = _CorporateInvoiceRepo.GetPrintOrderDeatilsByOrderId(OrderId, Hospitalid);
                        OrderDetails.AddRange(lstOrderDetails);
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
                else
                {
                    //lstCorporate = _corporateMasterRepo.GetCorporateDetailsByID();
                    OrderId = BillNo;
                    lstOrderDetails = _CorporateInvoiceRepo.GetPrintOrderDeatilsByOrderId(OrderId, Hospitalid);
                    OrderDetails.AddRange(lstOrderDetails);
                    if (lstOrderDetails.Count > 0)
                    {
                        lstCorporate = _corporateMasterRepo.GetCorporateMasterCorpId(Hospitalid, lstOrderDetails[0].CorporateId);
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
                CorporateMaster = lstCorporate,
                lstPatient = lstPatient
            });
        }
        [HttpGet("GetPrintDeatilsByBatchNo")]
        public JsonResult GetPrintDeatilsByBatchNo(string BatchNo)
        {
            List<CorporateInvoiceDtlInfo> lstResult = new List<CorporateInvoiceDtlInfo>();
            List<OrderDetails> lstOrderDetails = new List<OrderDetails>();
            List<OrderDetails> OrderDetails = new List<OrderDetails>();
            List<HospitalMaster> lstHospital = new List<HospitalMaster>();
            List<CorporateMaster> lstCorporate = new List<CorporateMaster>();
            List<MyPatient> lstPatientDetails = new List<MyPatient>();
            List<MyPatient> lstPatient = new List<MyPatient>();
            try
            {
                long OrderId = 0;
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _CorporateInvoiceRepo.GetPrintInvioceDetailByBatchId(BatchNo, Hospitalid);
                if (lstResult[0].HIS_PatientID != null)
                {
                    lstHospital = _hospitalRepo.GetHospitalDetails(Hospitalid, lstResult[0].HIS_PatientID);
                }
                else
                {
                    lstHospital = _hospitalRepo.GetHospitalDetails(Hospitalid);
                }
                if (lstResult.Count() > 0)
                {
                    lstCorporate = _corporateMasterRepo.GetCorporateMasterCorpId(Hospitalid, lstResult[0].CompanyID);
                    for (int i = 0; i < lstResult.Count(); i++)
                    {
                        OrderId = lstResult[i].HIS_BillNO;
                        lstOrderDetails = _CorporateInvoiceRepo.GetPrintOrderDeatilsByOrderId(OrderId, Hospitalid);
                        OrderDetails.AddRange(lstOrderDetails);
                        lstPatientDetails = _orderRepo.GetOrderPatientlist(OrderId, Hospitalid);
                        lstPatient.AddRange(lstPatientDetails);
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
                OrderDetails = OrderDetails,
                Hospital = lstHospital,
                CorporateMaster = lstCorporate,
                lstPatient = lstPatient
            });
        }
        [HttpGet("GetCorporateInvoiceMasterByHospital")]
        public List<CorporateInvoiceHdrInfo> GetCorporateInvoiceMasterByHospital(string FromDate, string ToDate, long CompanyID)
        {
            List<CorporateInvoiceHdrInfo> lstResult = new List<CorporateInvoiceHdrInfo>();
            try
            {
                if (string.IsNullOrWhiteSpace(FromDate))
                {
                    string StartDate = _CorporateInvoiceRepo.GetCorporateFromDateByCompany(CompanyID);
                    if (StartDate != "")
                        FromDate = StartDate;
                    else
                        FromDate = ToDate;
                }
                DateTime ExDate = DateTime.Now;
                DateTime EffetvieDate = GetDataformat(FromDate, ExDate);
                DateTime EffetvieToDate = GetDataformat(ToDate, ExDate);
                string FDate = EffetvieDate.ToString("yyyy-MM-dd " + " " + "00:00:00");
                string TDate = EffetvieToDate.ToString("yyyy-MM-dd" + " " + "23:59:59");
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                if (CompanyID > 0)
                    lstResult = _CorporateInvoiceRepo.GetCorporateInvoiceMasterByCorporate(Hospitalid, FDate, TDate, CompanyID);
                else
                    lstResult = _CorporateInvoiceRepo.GetCorporateInvoiceMasterByHospital(Hospitalid, FDate, TDate);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        [HttpGet("GetCorporateInvoiceDtlByBatch")]
        public List<CorporateInvoiceDtlInfo> GetCorporateInvoiceDtlByBatch(string Batch)
        {
            List<CorporateInvoiceDtlInfo> lstResult = new List<CorporateInvoiceDtlInfo>();
            try
            {
                lstResult = _CorporateInvoiceRepo.GetCorporateInvoiceDtlByBatch(Batch);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        [HttpGet("GetReferralClaimSearch")]
        public List<CorporateMaster> GetReferralClaimSearch(string Search)
        {
            List<CorporateMaster> lstResult = new List<CorporateMaster>();
            try
            {
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _corporateMasterRepo.GetReferralClaimSearch(Search, Hospitalid);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        [HttpGet("GetCorporateInvoiceDueByCompanyID")]
        public List<CorporateInvoiceHdrInfo> GetCorporateInvoiceDueByCompanyID(long CompanyID, string FromDate, string ToDate)
        {
            List<CorporateInvoiceHdrInfo> lstResult = new List<CorporateInvoiceHdrInfo>();
            try
            {
                if (string.IsNullOrWhiteSpace(FromDate))
                {
                    string StartDate = _CorporateInvoiceRepo.GetCorporateFromDateByCompany(CompanyID);
                    if (StartDate != "")
                        FromDate = StartDate;
                    else
                        FromDate = ToDate;
                }
                DateTime ExDate = DateTime.Now;
                DateTime EffetvieDate = GetDataformat(FromDate, ExDate);
                DateTime EffetvieToDate = GetDataformat(ToDate, ExDate);
                string FDate = EffetvieDate.ToString("yyyy-MM-dd " + " " + "00:00:00");
                string TDate = EffetvieToDate.ToString("yyyy-MM-dd" + " " + "23:59:59");
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));

                lstResult = _CorporateInvoiceRepo.GetCorporateInvoiceDueByCompanyID(Hospitalid, CompanyID, FDate, TDate);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        [HttpPost("UpdateCorporateInvoice")]
        public JsonResult UpdateCorporateInvoice([FromBody] CorporateInvoiceInfo[] corporateInvoiceInfos)
        {
            string Result = "";
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            List<CorporateInvoiceDtlInfo> lstResult = new List<CorporateInvoiceDtlInfo>();
            long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            try
            {
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";

                if (corporateInvoiceInfos.Length > 0)
                {
                    for (int count = 0; count < corporateInvoiceInfos.Length; count++)
                    {
                        decimal TotalValue = 0;
                        CorporateInvoiceHdrInfo corporateInvoiceHdrInfo = new CorporateInvoiceHdrInfo()
                        {
                            HIS_IsReceiveClaim = true,
                            HIS_ReceiveClaimAmt = corporateInvoiceInfos[count].CollectedAmt,
                            HIS_ReceiveClaimDate = corporateInvoiceInfos[count].TransDate,
                            HIS_CurrentPendingAmt = corporateInvoiceInfos[count].BalanceAmt,
                            HIS_ClaimDeduction = corporateInvoiceInfos[count].TDSAmt,
                            HIS_ClaimWriteoff = corporateInvoiceInfos[count].WriteOff,
                            HIS_MODIFYBY = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                            HIS_MODIFYDATE = timezoneUtility.Gettimezone(Timezoneid),
                            HIS_ClaimTransType = corporateInvoiceInfos[count].TransType,
                            HIS_TransReferenceNo = corporateInvoiceInfos[count].TransRef,
                            HIS_TransID = corporateInvoiceInfos[count].TransID
                        };
                        TotalValue = corporateInvoiceInfos[count].CollectedAmt + corporateInvoiceInfos[count].TDSAmt + corporateInvoiceInfos[count].WriteOff;
                        long Value = _CorporateInvoiceRepo.UpdateInvoiceMasterByTransID(corporateInvoiceHdrInfo);
                        if (Value > 0 || TotalValue > 0)
                        {
                            string PaymentType = corporateInvoiceInfos[count].TransType;
                            long BalAmount = 0;
                            BalAmount = Convert.ToInt64(TotalValue);
                            lstResult = _CorporateInvoiceRepo.GetCorporateBillNoByBatchId(corporateInvoiceInfos[count].TransID, Hospitalid);
                            for (int i = 0; i < lstResult.Count(); i++)
                            {
                                if (BalAmount > 0)
                                {
                                    long retValue = _CorporateInvoiceRepo.UpdateCorporateBillByTransID(BalAmount, lstResult[i].HIS_BillNO, PaymentType, Hospitalid);
                                    BalAmount = retValue;
                                    decimal BillAmt = lstResult[i].HIS_BillAMT;
                                    long BillVaue = Convert.ToInt64(BillAmt);
                                    long ReceiveClaimAmt = 0;
                                    if ((BalAmount > BillAmt) && (BillAmt > 0))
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
                                        ClaimTransType = PaymentType,
                                        CREATEDBY = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                        CreateDt = timezoneUtility.Gettimezone(Timezoneid),
                                        HospitalId = Hospitalid
                                    };

                                    long ReValue = _CorporateInvoiceRepo.CreateCorporateClaimBillDetailsByBillno(companyTransactionDetails);
                                }
                            }

                            Result = "Save Success";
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
        private static string MakeIntoSequence(long i, int total_length)
        {
            string output = i.ToString();
            int length_minus_prefix = total_length - output.Length;
            while (output.Length < length_minus_prefix)
                output = "0" + output;
            return output;
        }

        [HttpGet("GetCorporateMastersDeatilsBySearch")]
        public List<CorporateMaster> GetCorporateMastersDeatilsBySearch(string Search)
        {
            List<CorporateMaster> lstResult = new List<CorporateMaster>();
            try
            {
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _CorporateInvoiceRepo.GetCorporateMastersDeatilsBySearch(Search, Hospitalid);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
    }
}