using BizLayer.Domain;
using BizLayer.Interface;
using BizLayer.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Org.BouncyCastle.Asn1.Cmp;
using PharmacyBizLayer.Domain;
using PharmacyBizLayer.Interface;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Emr_web.Controllers.PharmaApi
{
    [Route("api/[controller]")]
    [Route("Pharma/SalesReturn")]
    public class SalesReturnController : Controller
    {
        private readonly IDBConnection _dBConnection;
        private readonly IErrorlog _errorlog;
        private readonly ICashBillRepo _cashBillRepo;
        private readonly ISalesReturnRepo _salesReturnRepo;
        private readonly INewInvoiceRepo _newInvoiceRepo;
        private readonly IOrderRepo _orderRepo;

        public SalesReturnController(IDBConnection dBConnection, IErrorlog errorlog, ICashBillRepo cashBillRepo, ISalesReturnRepo salesReturnRepo,
            INewInvoiceRepo newInvoiceRepo, IOrderRepo orderRepo)
        {
            _dBConnection = dBConnection;
            _errorlog = errorlog;
            _cashBillRepo = cashBillRepo;
            _salesReturnRepo = salesReturnRepo;
            _newInvoiceRepo = newInvoiceRepo;
            _orderRepo = orderRepo;
        }
        [HttpGet("GetRetBillDrugDetailByBillNo")]
        public JsonResult GetRetBillDrugDetailByBillNo(long BillNo)
        {
            List<BillHeader> billHeaders = new List<BillHeader>();
            List<CashBillDeatilsInfo> cashBillDeatilsInfos = new List<CashBillDeatilsInfo>();
            List<ReturnQtyInfo> returnQtyInfos = new List<ReturnQtyInfo>();
            try
            {
                billHeaders = _cashBillRepo.GetCashBillHeaderByBillNo(BillNo);
                cashBillDeatilsInfos = _cashBillRepo.GetCashBillDeatilsByBillNo(BillNo);
                cashBillDeatilsInfos = cashBillDeatilsInfos.GroupBy(c => new { c.PH_CUR_DRUGBRANDNAME, c.PH_CSHDTL_DRUGBATCHNO }).Select(c => c.First()).ToList();
                returnQtyInfos = _salesReturnRepo.GetRetrunBillQtyByCSHBill(BillNo);
                if (returnQtyInfos.Count > 0)
                {
                    for (int count = 0; count < returnQtyInfos.Count; count++)
                    {
                        string Batch = returnQtyInfos[count].Batch;
                        int DruCode = returnQtyInfos[count].DrugCode;
                        int Qty = returnQtyInfos[count].Qty;
                        foreach (var BillDetails in cashBillDeatilsInfos.Where(c => c.PH_CSHDTL_DRUGCODE == DruCode && c.PH_CSHDTL_DRUGBATCHNO == Batch))
                        {
                            int CurrentQty = (int)BillDetails.PH_CSHDTL_DRUG_QTY - Qty;
                            BillDetails.PH_CSHDTL_DRUG_QTY = CurrentQty;
                            BillDetails.PH_CSHDTL_DRUG_ROWTOTALAMT = BillDetails.PH_CSHDTL_DRUG_AMTEACH * CurrentQty;
                            BillDetails.PHCSHDTL_DRUG_TAXVALUE = decimal.Round(BillDetails.PH_CSHDTL_DRUG_ROWTOTALAMT * BillDetails.PH_CSHDTL_DRUG_TAXPERCENT / 100, 2, MidpointRounding.AwayFromZero);
                            BillDetails.PH_CSHDTL_DRUG_NETTAMT = decimal.Round(BillDetails.PH_CSHDTL_DRUG_ROWTOTALAMT + BillDetails.PHCSHDTL_DRUG_TAXVALUE, 2, MidpointRounding.AwayFromZero);
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(new { PrintHeader = billHeaders, PrintDeatils = cashBillDeatilsInfos });
        }
        [HttpPost("RetBillSave")]
        public JsonResult RetBillSave([FromBody] SalesReturnInfo salesReturnInfo)
        {
            List<ReturnBillHeader> listRetHeader = new List<ReturnBillHeader>();
            List<ReturnBillDeatils> listRetDtls = new List<ReturnBillDeatils>();
            List<BillHeader> billHeaders = new List<BillHeader>();
            long HospitalID =0;
            long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
            if (salesReturnInfo.returnDrugInfos.Length > 0)
            {
                billHeaders = _cashBillRepo.GetCashBillHeaderByBillNo(salesReturnInfo.BillNo);
                HospitalID = Convert.ToInt32(HttpContext.Session.GetString("Hospitalid"));
                if (billHeaders[0].HIS_Active==false)
                {
                    if (HospitalID > 0)
                    {
                        if (billHeaders.Count > 0)
                        {
                            DateTime ExDate = DateTime.Now;
                            DateTime RunningExpiryDate = GetDataformat(billHeaders[0].PH_CSH_BILLDT, ExDate);
                            try
                            {
                                for (int count = 0; count < salesReturnInfo.returnDrugInfos.Length; count++)
                                {
                                    string storeName = salesReturnInfo.StoreName;
                                    string Batch = salesReturnInfo.returnDrugInfos[count].Batch;
                                    int DrugCode = salesReturnInfo.returnDrugInfos[count].DrugCode;
                                    List<CurrentStockTimeStamp> currentStockTimes = _cashBillRepo.GetTimeStampByBatch(Batch, DrugCode, storeName);
                                    if (currentStockTimes.Count > 0)
                                    {
                                        byte[] LastTimeStamp = currentStockTimes[0].LastTimeStamp;
                                        currentStockTimes = _cashBillRepo.GetTimeStampByTimeStamp(Batch, DrugCode, storeName, LastTimeStamp);
                                        if (currentStockTimes.Count > 0)
                                        {
                                        }
                                        else
                                        {
                                            currentStockTimes = _cashBillRepo.GetTimeStampByBatch(Batch, DrugCode, storeName);
                                        }
                                        int Qty = salesReturnInfo.returnDrugInfos[count].ReturnQty;
                                        int CurrentStock = currentStockTimes[0].PH_CUR_STOCK + Qty;
                                        string Remarks = "Sales Return";
                                        string Reference = salesReturnInfo.BillNo.ToString();
                                        int StockUpdate = _cashBillRepo.UpdateCurrentStockMinus(CurrentStock, storeName, Batch, DrugCode, Remarks, Reference);
                                        ExDate = DateTime.Now;
                                        RunningExpiryDate = GetDataformat(salesReturnInfo.returnDrugInfos[count].ExpiryDate, ExDate);
                                        StockMovement stockMovement = new StockMovement
                                        {
                                            PH_RUN_PROCESSIDKEY = "PHBYORD",
                                            PH_RUN_STORENAME = storeName,
                                            PH_RUN_DRUGCODE = DrugCode,
                                            PH_RUN_STOCK_TRANSACTVALUE = Qty,
                                            PH_RUN_STOCK_AFTERTRANSACT = CurrentStock,
                                            PH_RUN_STOCK_LEFTOUTINBATCH = currentStockTimes[0].PH_CUR_STOCK,
                                            PH_RUN_BATCHNO = Batch,
                                            PH_RUN_EXPIRYDT = RunningExpiryDate.ToString("yyyy-MM-dd"),
                                            PH_RUN_DOC_HDRNO = 1,
                                            PH_RUN_DOC_DTLNO = 1,
                                            PH_RUN_PROCESSDATE = DateTime.Now.ToString("yyyy-MM-dd"),
                                            PH_RUN_FINYEAR = "20-21",
                                            PH_RUN_TRANSACT_ISACTIVE = true,
                                            PH_RUN_CREATEDUSER = HttpContext.Session.GetString("Userseqid"),
                                            PH_RUN_CREATEDDTTIME = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                                        };
                                        int StockMovementUpdate = _cashBillRepo.InsertStockMovement(stockMovement);
                                    }
                                    else
                                    {
                                        long CurrentStockID = _newInvoiceRepo.GetCurrentStockSeqID();
                                        ExDate = DateTime.Now;
                                        RunningExpiryDate = GetDataformat(salesReturnInfo.returnDrugInfos[count].ExpiryDate, ExDate);
                                        CurrentStockInfo currentStockInfo = new CurrentStockInfo
                                        {
                                            PH_CUR_SEQID = (int)CurrentStockID,
                                            PH_CUR_DRUGCODE = salesReturnInfo.returnDrugInfos[count].DrugCode,
                                            PH_CUR_STOCK_BATCHNO = salesReturnInfo.returnDrugInfos[count].Batch,
                                            PH_CUR_OLDDRUGCODE = "",
                                            PH_CUR_DRUGBRANDNAME = salesReturnInfo.returnDrugInfos[count].DrugName,
                                            PH_CUR_OPSEQID = 0,
                                            PH_CUR_STOCK = salesReturnInfo.returnDrugInfos[count].ReturnQty,
                                            PH_CUR_STOCKUOM = "",
                                            PH_CUR_STOCK_INLOCK = 0,
                                            PH_CUR_STOCK_EXPIRYDT = RunningExpiryDate.ToString("yyyy-MM-dd HH:mm:ss"),
                                            PH_CUR_STOCK_PURCHCOST = salesReturnInfo.returnDrugInfos[count].Rate,
                                            PH_CUR_STOCK_BILLINGPRICE = salesReturnInfo.returnDrugInfos[count].MRP,
                                            PH_CUR_STOCKISZERO = false,
                                            PH_CUR_STOCK_STORENAME = storeName,
                                            PH_CUR_LAST_PROCESSKEY = "Invoice",
                                            PH_CUR_LAST_TRANSID = "",
                                            PH_CUR_isROWACTIVE = true,
                                            PH_CUR_LAST_TRANSDTTIME = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                                            remarks = "Sales Return",
                                            HospitalID = (int)HospitalID,
                                            Reference = salesReturnInfo.BillNo.ToString()
                                        };
                                        long CurrentsockInsert = _newInvoiceRepo.CreateNewStock(currentStockInfo);
                                        if (CurrentsockInsert > 0)
                                        {

                                            long Result = _newInvoiceRepo.UpdateCurrentStockInConfig(CurrentStockID);
                                            int Qty = salesReturnInfo.returnDrugInfos[count].ReturnQty;
                                            int CurrentStock = Qty;
                                            StockMovement stockMovement = new StockMovement
                                            {
                                                PH_RUN_PROCESSIDKEY = "PHBYORD",
                                                PH_RUN_STORENAME = storeName,
                                                PH_RUN_DRUGCODE = DrugCode,
                                                PH_RUN_STOCK_TRANSACTVALUE = salesReturnInfo.returnDrugInfos[count].ReturnQty,
                                                PH_RUN_STOCK_AFTERTRANSACT = salesReturnInfo.returnDrugInfos[count].ReturnQty,
                                                PH_RUN_STOCK_LEFTOUTINBATCH = salesReturnInfo.returnDrugInfos[count].ReturnQty,
                                                PH_RUN_BATCHNO = Batch,
                                                PH_RUN_EXPIRYDT = RunningExpiryDate.ToString("yyyy-MM-dd"),
                                                PH_RUN_DOC_HDRNO = 1,
                                                PH_RUN_DOC_DTLNO = 1,
                                                PH_RUN_PROCESSDATE = DateTime.Now.ToString("yyyy-MM-dd"),
                                                PH_RUN_FINYEAR = "20-21",
                                                PH_RUN_TRANSACT_ISACTIVE = true,
                                                PH_RUN_CREATEDUSER = HttpContext.Session.GetString("Userseqid"),
                                                PH_RUN_CREATEDDTTIME = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                                            };
                                            int StockMovementUpdate = _cashBillRepo.InsertStockMovement(stockMovement);
                                        }
                                    }
                                }
                                SalesInfo salesInfo = new SalesInfo
                                {
                                    PH_RET_BILLDT = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                                    PH_RET_PATID = billHeaders[0].PH_CSH_PATID,
                                    PH_RET_PATNAME = billHeaders[0].PH_CSH_PATNAME,
                                    PH_RET_PHONE = billHeaders[0].PH_CSH_PHONE,
                                    PH_RET_NETTAMOUNT = salesReturnInfo.NetAmount,
                                    PH_RET_ROUNDOFF = salesReturnInfo.RoundAmount,
                                    PH_RET_TAXAMOUNT = salesReturnInfo.Tax,
                                    PH_RET_CONCESSION = salesReturnInfo.DisCount,
                                    PH_RET_TOTAMOUNT = salesReturnInfo.Amount,
                                    PH_RET_FINYEAR = "20-21",
                                    PH_RET_CASHRECIVEDAMT = salesReturnInfo.NetAmount,
                                    PH_RET_ADVANCEADJUSTED = 0,
                                    PH_RET_ADVANCEVOUCHERNO = 0,
                                    PH_RET_ISactive = true,
                                    PH_RET_CreateDUser = HttpContext.Session.GetString("Userseqid"),
                                    PH_RET_REFUNDAMT = 0,
                                    PH_RET_CURREFUNDAMT = 0,
                                    PH_REF_DOCTOR = billHeaders[0].PH_REF_DOCTOR,
                                    PH_RET_CURRENTPENDING_AMOUNT = 0,
                                    PH_RET_CCARDRECIEVEDAMT = 0,
                                    PH_RET_PENDINGTOPAY = 0,
                                    PH_CSH_BILLNO = salesReturnInfo.BillNo,
                                    PH_CSH_BILLDT = RunningExpiryDate.ToString("yyyy-MM-dd"),
                                    StoreName = salesReturnInfo.StoreName,
                                    ClinicID=ClinicID
                                };
                                long HospitalId = Convert.ToInt32(HttpContext.Session.GetString("Hospitalid"));
                                long RetHeaderID = _salesReturnRepo.CreateSalesReturnHDR(salesInfo, HospitalId);
                                if (RetHeaderID > 0)
                                {
                                    for (int count = 0; count < salesReturnInfo.returnDrugInfos.Length; count++)
                                    {
                                        ExDate = DateTime.Now;
                                        RunningExpiryDate = GetDataformat(salesReturnInfo.returnDrugInfos[count].ExpiryDate, ExDate);
                                        salesInfo.PH_RET_BILLNO = RetHeaderID;
                                        salesInfo.PH_RETDTL_DRUGCODE = salesReturnInfo.returnDrugInfos[count].DrugCode;
                                        salesInfo.PH_RETDTL_DRUG_QTY = salesReturnInfo.returnDrugInfos[count].ReturnQty;
                                        salesInfo.PH_RETDTL_DRUGBATCHNO = salesReturnInfo.returnDrugInfos[count].Batch;
                                        salesInfo.PH_RETDTL_DRUGEXPIRYDT = RunningExpiryDate.ToString("yyyy-MM-dd");
                                        salesInfo.PH_RETDTL_DRUG_AMTEACH = salesReturnInfo.returnDrugInfos[count].MRP;
                                        salesInfo.PH_RETDTL_DRUG_ROWTOTALAMT = salesReturnInfo.returnDrugInfos[count].Amount;
                                        salesInfo.PH_RETDTL_DRUG_CONCESSION_AMT = 0;
                                        salesInfo.PH_RETDTL_DRUG_TAXPERCENT = salesReturnInfo.returnDrugInfos[count].TaxPrecentage;
                                        salesInfo.PH_RET_TAXAMOUNT = salesReturnInfo.returnDrugInfos[count].Tax;
                                        salesInfo.PH_RET_NETTAMOUNT = salesReturnInfo.returnDrugInfos[count].NetAmount;
                                        salesInfo.PH_RETDTL_DRUGSTOCK_BEFOREDISPENSE = salesReturnInfo.returnDrugInfos[count].Qty;
                                        long retDtlResult = _salesReturnRepo.CreateSalesReturnDTL(salesInfo);
                                    }
                                    listRetHeader = _salesReturnRepo.GetRetBillHeaderByBillNo(RetHeaderID, HospitalId);
                                    listRetDtls = _salesReturnRepo.GetReturnDtlByBillNo(RetHeaderID, HospitalId);
                                }
                                UpdateIPOrder(salesInfo, HospitalId);
                            }
                            catch (Exception ex)
                            {
                                _errorlog.WriteErrorLog(ex.ToString());
                            }
                        }
                    }
                    else
                        HospitalID = 0;
                }
               
            }
            return Json(new { PrintHeader = listRetHeader, PrintDeatils = listRetDtls, HospitalValue = HospitalID, HIS_Active = billHeaders[0].HIS_Active });
        }
        private void UpdateIPOrder(SalesInfo salesInfo, long HospitalId)
        {
            try
            {
                var cashBillHeader = _cashBillRepo.GetCashBillHeaderByBillNo(salesInfo.PH_CSH_BILLNO);
                var cashBillDetail = _cashBillRepo.GetCashBillDeatilsByBillNo(salesInfo.PH_CSH_BILLNO);

                if (cashBillHeader.Any() && cashBillDetail.Any())
                {
                    var returnBillHeader = _salesReturnRepo.GetRetBillHeaderByDispenseBillNo(salesInfo.PH_CSH_BILLNO, HospitalId);
                    var returnBillDetail = _salesReturnRepo.GetReturnDtlByDispenseBillNo(salesInfo.PH_CSH_BILLNO, HospitalId);

                    var headerAmt = cashBillHeader[0].PH_CSH_NETTAMOUNT - returnBillHeader.Sum(s=>s.PH_RET_NETTAMOUNT);

                    var ipOrderHeader = _orderRepo.GetIPOrderBy_CshBillNo(salesInfo.PH_CSH_BILLNO, HospitalId);
                    if (ipOrderHeader.HIS_IP_ORDERID > 0)
                    {
                        _orderRepo.UpdateIpOrderHdrByOrder(headerAmt, ipOrderHeader.HIS_IP_ORDERID);
                        foreach (var detail in cashBillDetail)
                        {
                            var returnedBill = returnBillDetail.Where(x => x.PH_RETDTL_DRUGCODE == detail.PH_CSHDTL_DRUGCODE
                            && x.PH_RETDTL_DRUGBATCHNO == detail.PH_CSHDTL_DRUGBATCHNO).ToList();
                            if (returnedBill.Any())
                            {
                                var qty = detail.PH_CSHDTL_DRUG_QTY - returnedBill.Sum(s => s.PH_RETDTL_DRUG_QTY);
                                var retQtyTotal = returnedBill.Sum(s => s.PH_RETDTL_DRUG_QTY);
                                if (qty < 0)
                                    qty = 0;

                                var rowTotal = detail.PH_CSHDTL_DRUG_NETTAMT - returnedBill.Sum(s => s.PH_RETDTL_DRUG_NETTAMT);
                                var retRowTotal = returnedBill.Sum(s => s.PH_RETDTL_DRUG_NETTAMT);
                                if (rowTotal < 0)
                                    rowTotal = 0;

                                var iPOrderDtl = new IPOrderDtl()
                                {
                                    PharmacyDetailId = detail.PH_CSHDTL_TRANSID,
                                    HIS_IP_OrdQty = qty,
                                    HIS_IP_Ord_RowTotal = rowTotal,
                                    UPDATE_USER = HttpContext.Session.GetString("Userseqid"),
                                    UPDATE_DATETIME = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                                };

                                _orderRepo.UpdateIporderDtlBy_CshDtlId(iPOrderDtl);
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
        [HttpGet("GetSelectedReturnBill")]
        public JsonResult GetSelectedReturnBill(long BillNo)
        {
            List<ReturnBillHeader> listRetHeader = new List<ReturnBillHeader>();
            List<ReturnBillDeatils> listRetDtls = new List<ReturnBillDeatils>();
            try
            {
                long HospitalId = Convert.ToInt32(HttpContext.Session.GetString("Hospitalid"));
                listRetHeader = _salesReturnRepo.GetRetBillHeaderByBillNo(BillNo, HospitalId);
                listRetDtls = _salesReturnRepo.GetReturnDtlByBillNo(BillNo, HospitalId);
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(new { PrintHeader = listRetHeader, PrintDeatils = listRetDtls });
        }
        [HttpGet("GetReturnDtlByBillNoandClinic")]
        public JsonResult GetReturnDtlByBillNoandClinic(long BillNo)
        {
            List<ReturnBillHeader> listRetHeader = new List<ReturnBillHeader>();
            List<ReturnBillDeatils> listRetDtls = new List<ReturnBillDeatils>();
            long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
            try
            {
                long HospitalId = Convert.ToInt32(HttpContext.Session.GetString("Hospitalid"));
                listRetHeader = _salesReturnRepo.GetRetBillHeaderByBillNoandClinic(BillNo, HospitalId,ClinicID);
                listRetDtls = _salesReturnRepo.GetReturnDtlByBillNoandClinic(BillNo, HospitalId, ClinicID);
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(new { PrintHeader = listRetHeader, PrintDeatils = listRetDtls });
        }
        [HttpGet("GetReturnBillByDispenseBill")]
        public JsonResult GetReturnBillByDispenseBill(long BillNo)
        {
            List<ReturnBillHeader> listRetHeader = new List<ReturnBillHeader>();
            List<ReturnBillDeatils> listRetDtls = new List<ReturnBillDeatils>();
            try
            {
                long HospitalId = Convert.ToInt32(HttpContext.Session.GetString("Hospitalid"));
                listRetHeader = _salesReturnRepo.GetRetBillHeaderByDispenseBillNo(BillNo, HospitalId);
                listRetDtls = _salesReturnRepo.GetReturnDtlByDispenseBillNo(BillNo, HospitalId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new { PrintHeader = listRetHeader, PrintDeatils = listRetDtls });
        }
        [HttpGet("GetRetBillHeaderTop100")]
        public JsonResult GetRetBillHeaderTop100()
        {
            List<ReturnBillHeader> listRetHeader = new List<ReturnBillHeader>();
            try
            {
                long HospitalId = Convert.ToInt32(HttpContext.Session.GetString("Hospitalid"));
                long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
                listRetHeader = _salesReturnRepo.GetRetBillHeaderTop100(HospitalId,ClinicID);
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(listRetHeader);
        }
        [HttpGet("RetDrugCalculation")]
        public JsonResult RetDrugCalculation(int Qty, decimal Amt, decimal Tax, int CurrentQty, decimal TaxPrec)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<DrugCalculation> lstResult = new List<DrugCalculation>();
            try
            {
                decimal induTax = Tax / CurrentQty;
#pragma warning disable IDE0017 // Simplify object initialization
                DrugCalculation drugCalculation = new DrugCalculation();
#pragma warning restore IDE0017 // Simplify object initialization
                drugCalculation.NewBilling = Qty * Amt;
                drugCalculation.Tax = decimal.Round(drugCalculation.NewBilling * TaxPrec / 100, 2, MidpointRounding.AwayFromZero);
                drugCalculation.TotalAmt = drugCalculation.NewBilling + drugCalculation.Tax;
                lstResult.Add(drugCalculation);
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(lstResult);
        }
        #region ABdullah
        [HttpGet("GetRetBillDetailByBillNo")]
        public List<ReturnBillHeader> GetRetBillDetailByBillNo(long BillNo)
        {
            List<ReturnBillHeader> listResult = new List<ReturnBillHeader>();
            try
            {
                long HospitalId = Convert.ToInt32(HttpContext.Session.GetString("Hospitalid"));
                listResult = _salesReturnRepo.GetRetBillDetailByBillNo(BillNo, HospitalId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return listResult;
        }
        [HttpGet("GetHeaderSelectedReturnBill")]
        //Changed return type to check Due - Habib 13/09/2021
        //public List<ReturnBillHeader> GetHeaderSelectedReturnBill(long BillNo)
        public JsonResult GetHeaderSelectedReturnBill(long BillNo)
        {
            List<ReturnBillHeader> listRetHeader = new List<ReturnBillHeader>();
            string result = "";
            bool IsDue = false;

            try
            {
                long HospitalId = Convert.ToInt32(HttpContext.Session.GetString("Hospitalid"));
                listRetHeader = _salesReturnRepo.GetCashBillHeaderByBillNo(BillNo, HospitalId);
                if (listRetHeader.Count <= 0)
                {
                    IsDue = _cashBillRepo.IsDueBillByBillNo(BillNo);
                    if (IsDue)
                    {
                        result = "Due Bill";
                    }
                }
                else
                {
                    result = "Returned Bill";
                }
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
                _errorlog.WriteErrorLog(ex.ToString());
            }
            //return listRetHeader;
            return Json(result);
        }
        #endregion

        #region Habib
        [HttpGet("GetReturnCashBillBySearch")]
        public JsonResult GetReturnCashBillBySearch(string Search)
        {
            List<ReturnBillHeader> lstRetHeader = new List<ReturnBillHeader>();
            try
            {
                if (Search == null)
                {
                    Search = "";
                }
                long HospitalId = Convert.ToInt32(HttpContext.Session.GetString("Hospitalid"));
                long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
                lstRetHeader = _salesReturnRepo.GetReturnCashBillBySearch(Search, HospitalId,ClinicID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(new { PrintHeader = lstRetHeader });
        }
        //To check Due for the Bill - Habib 13/09/2021
        [HttpGet("IsDueBillByBillNo")]
        public JsonResult IsDueBillByBillNo(long BillNo)
        {
            string result = "";
            bool IsDue;
            try
            {
                IsDue = _cashBillRepo.IsDueBillByBillNo(BillNo);
                if (IsDue)
                {
                    result = "Due Bill";
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(result);
        }
        #endregion
    }
}