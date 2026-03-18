using Dapper;
using PharmacyBizLayer.Domain;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using BizLayer.Utilities;
using BizLayer.Interface;
using Microsoft.Extensions.Configuration;
using PharmacyBizLayer.Interface;
using BizLayer.Domain;

namespace PharmacyBizLayer.Repo
{
    public class InstrumentDIRepo:IInstrumentDIRepo
    {
        private readonly IPHDBConnection _dBConnection;
        private readonly IErrorlog _errorlog;
        private readonly IConfiguration _configuration;
        public InstrumentDIRepo(IPHDBConnection dBConnection, IErrorlog errorlog, IConfiguration configuration)
        {
            _dBConnection = dBConnection;
            _errorlog = errorlog;
            _configuration = configuration;
        }
        public List<SurgicalInstruments> GetInstrumentFromMaster(string SearchTearm, long HospitalID)
        {
            List<SurgicalInstruments> lstResult = new List<SurgicalInstruments>();
            try
            {
                string spName = "GetInstrumentFromMaster";
                var param = new DynamicParameters();
                param.Add("@PH_ITEM_DRUGNAME_BRAND", SearchTearm);
                param.Add("@HospitalId", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<SurgicalInstruments>(spName, param, commandType: CommandType.StoredProcedure).AsList<SurgicalInstruments>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public long IsExitsSupplierInvoiceNum(string InvoiceNumber,long HospitalId)
        {
            long Result = 0;
            try
            {
                string spName = "IsInstrumentExitsSupplierInvoiceNum";
                var param = new DynamicParameters();
                param.Add("@SupplierInvoice", InvoiceNumber);
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (RetValue != null)
                    {
                        Result = Convert.ToInt64(RetValue);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public long IsExitsDrugByInvoice(long DraftSeqID, int DrugCode)
        {
            long Result = 0;
            try
            {
                string spName = "IsExitsInstrumentByInvoice";
                var param = new DynamicParameters();
                param.Add("@DraftSeqID", DraftSeqID);
                param.Add("@DrugCode", DrugCode);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (RetValue != null)
                    {
                        Result = Convert.ToInt64(RetValue);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public long DeleteDraftDtlByDrugCode(int DrugCode)
        {
            long Result = 0;
            try
            {
                string spName = "DeleteDraftDtlByInstrumentCode";
                var param = new DynamicParameters();
                param.Add("@DrugCode", DrugCode);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public long CreateNewDraftDeatils(InstrumentDraftInfoDetails draftDeatils)
        {
            long Result = 0;
            try
            {
                string spName = "CreateNewInstrumentDraftDeatils";
                var param = new DynamicParameters();
                param.Add("@DraftSeqID", draftDeatils.DraftSeqID);
                param.Add("@Instrumentame", draftDeatils.Instrumentame);
                param.Add("@InstrumentCode", draftDeatils.InstrumentCode);
                param.Add("@ModelName", draftDeatils.ModelName);
                param.Add("@ModelNo", draftDeatils.ModelNo);
                param.Add("@CompanyName", draftDeatils.CompanyName);
                param.Add("@Rate", draftDeatils.Rate);
                param.Add("@MRP", draftDeatils.MRP);
                param.Add("@Qty", draftDeatils.Qty);
                param.Add("@FreeQty", draftDeatils.FreeQty);
                param.Add("@Amount", draftDeatils.Amount);
                param.Add("@Tax", draftDeatils.Tax);
                param.Add("@NetAmount", draftDeatils.NetAmount);
                param.Add("@TaxPrecentage", draftDeatils.TaxPrecentage);
                param.Add("@Discount", draftDeatils.Discount);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public long CreateNewDraftHeader(InstrumentDraftInfoHeader draftInfoHeader)
        {
            long Result = 0;
            try
            {
                string spName = "CreateNewInstrumentDraftHeader";
                var param = new DynamicParameters();
                param.Add("@SupplierInvoiceNumber", draftInfoHeader.SupplierInvoiceNumber);
                param.Add("@SupplierID", draftInfoHeader.SupplierID);
                param.Add("@SupplierInvoiceDate", draftInfoHeader.SupplierInvoiceDate);
                param.Add("@InVoiceTaxType", draftInfoHeader.InVoiceTaxType);
                param.Add("@InvoiceType", draftInfoHeader.InvoiceType);
                param.Add("@Amount", draftInfoHeader.Amount);
                param.Add("@Discount", draftInfoHeader.Discount);
                param.Add("@Tax", draftInfoHeader.Tax);
                param.Add("@NetAmount", draftInfoHeader.NetAmount);
                param.Add("@HospitalID", draftInfoHeader.HospitalID);
                param.Add("@WareHouse", draftInfoHeader.WareHouse);
                param.Add("@CreateDatetime", draftInfoHeader.CreatedDatime);
                param.Add("@CreatedUser", draftInfoHeader.CreatedUser);
                param.Add("@ModifiedDatetime", draftInfoHeader.ModifiedDatetime);
                param.Add("@ModifiedUser", draftInfoHeader.ModifiedUser);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (RetValue != null)
                    {
                        draftInfoHeader.SeqID = Convert.ToInt64(RetValue);
                        Result = draftInfoHeader.SeqID;
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public List<InstrumentDraftInfoHeader> GetDraftBillSeqID(long SeqID,long HospitalID)
        {
            List<InstrumentDraftInfoHeader> lstResult = new List<InstrumentDraftInfoHeader>();
            try
            {
                string spName = "GetInstrumentDraftBillSeqID";
                var param = new DynamicParameters();
                param.Add("@SeqID", SeqID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<InstrumentDraftInfoHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<InstrumentDraftInfoHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<InstrumentDraftInfoDetails> GetDraftDeatailsBySeqID(long SeqID)
        {
            List<InstrumentDraftInfoDetails> lstResult = new List<InstrumentDraftInfoDetails>();
            try
            {
                string spName = "GetInstrumentDraftDeatailsBySeqID";
                var param = new DynamicParameters();
                param.Add("@DraftSeqID", SeqID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<InstrumentDraftInfoDetails>(spName, param, commandType: CommandType.StoredProcedure).AsList<InstrumentDraftInfoDetails>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<DraftInvoiceSummary> GetInvoiceBillGroupByTax(long SeqID)
        {
            List<DraftInvoiceSummary> lstResult = new List<DraftInvoiceSummary>();
            try
            {
                string spName = "GetInstrumentInvoiceBillGroupByTax";
                var param = new DynamicParameters();
                param.Add("@DraftSeqID", SeqID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<DraftInvoiceSummary>(spName, param, commandType: CommandType.StoredProcedure).AsList<DraftInvoiceSummary>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<InvoiceTotalSum> GetInvoiceTotalSumBySeID(long SeqID)
        {
            List<InvoiceTotalSum> lstResult = new List<InvoiceTotalSum>();
            try
            {
                string spName = "GetInstrumentInvoiceTotalSumBySeID";
                var param = new DynamicParameters();
                param.Add("@DraftSeqID", SeqID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<InvoiceTotalSum>(spName, param, commandType: CommandType.StoredProcedure).AsList<InvoiceTotalSum>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<CurrentStockTimeStamp> GetTimeStampByModel(string ModelNo, int InstrumentCode, string StoreName)
        {
            List<CurrentStockTimeStamp> lstResult = new List<CurrentStockTimeStamp>();
            try
            {
                string spName = "GetInstrumentTimeStampByBatch";
                var param = new DynamicParameters();
                param.Add("@PH_CUR_STOCK_BATCHNO", ModelNo);
                param.Add("@PH_CUR_STOCK_STORENAME", StoreName);
                param.Add("@PH_CUR_DRUGCODE", InstrumentCode);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<CurrentStockTimeStamp>(spName, param, commandType: CommandType.StoredProcedure).AsList<CurrentStockTimeStamp>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<CurrentStockTimeStamp> GetTimeStampByTimeStamp(string ModelNo, int InstrumentCode, string StoreName, byte[] LastTimeUpdate)
        {
            List<CurrentStockTimeStamp> lstResult = new List<CurrentStockTimeStamp>();
            try
            {
                string spName = "GetInstrumentTimeStampByTimeStamp";
                var param = new DynamicParameters();
                param.Add("@PH_CUR_STOCK_BATCHNO", ModelNo);
                param.Add("@PH_CUR_STOCK_STORENAME", StoreName);
                param.Add("@PH_CUR_DRUGCODE", InstrumentCode);
                param.Add("@LastTimeStamp", LastTimeUpdate);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<CurrentStockTimeStamp>(spName, param, commandType: CommandType.StoredProcedure).AsList<CurrentStockTimeStamp>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int UpdateCurrentStockMinus(int Stock, string StoreName, string ModelNo, int InstrumentCode, string Remarks)
        {
            int Result = 0;
            try
            {
                string spName = "UpdateInstrumentCurrentStockMinus";
                var param = new DynamicParameters();
                param.Add("@PH_CUR_STOCK", Stock);
                param.Add("@PH_CUR_STOCK_STORENAME", StoreName);
                param.Add("@PH_CUR_STOCK_BATCHNO", ModelNo);
                param.Add("@PH_CUR_DRUGCODE", InstrumentCode);
                param.Add("@remarks", Remarks);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int InsertStockMovement(InstrumentStockMovements stockMovement)
        {
            int Result = 0;
            try
            {
                string spName = "InsertInstrumentStockMovement";
                var param = new DynamicParameters();
                param.Add("@PH_RUN_PROCESSIDKEY", stockMovement.PH_RUN_PROCESSIDKEY);
                param.Add("@PH_RUN_STORENAME", stockMovement.PH_RUN_STORENAME);
                param.Add("@PH_RUN_INSTRUMENTCODE", stockMovement.PH_RUN_INSTRUMENTCODE);
                param.Add("@PH_RUN_STOCK_TRANSACTVALUE", stockMovement.PH_RUN_STOCK_TRANSACTVALUE);
                param.Add("@PH_RUN_STOCK_AFTERTRANSACT", stockMovement.PH_RUN_STOCK_AFTERTRANSACT);
                param.Add("@PH_RUN_STOCK_LEFTOUTINBATCH", stockMovement.PH_RUN_STOCK_LEFTOUTINBATCH);
                param.Add("@PH_RUN_MODELNAME", stockMovement.PH_RUN_MODELNAME);
                param.Add("@PH_RUN_MODELNO", stockMovement.PH_RUN_MODELNO);
                param.Add("@PH_RUN_COMPANYNAME", stockMovement.PH_RUN_COMPANYNAME);
                param.Add("@PH_RUN_DOC_HDRNO", stockMovement.PH_RUN_DOC_HDRNO);
                param.Add("@PH_RUN_DOC_DTLNO", stockMovement.PH_RUN_DOC_DTLNO);
                param.Add("@PH_RUN_PROCESSDATE", stockMovement.PH_RUN_PROCESSDATE);
                param.Add("@PH_RUN_FINYEAR", stockMovement.PH_RUN_FINYEAR);
                param.Add("@PH_RUN_TRANSACT_ISACTIVE", stockMovement.PH_RUN_TRANSACT_ISACTIVE);
                param.Add("@PH_RUN_CREATEDUSER", stockMovement.PH_RUN_CREATEDUSER);
                param.Add("@PH_RUN_CREATEDDTTIME", stockMovement.PH_RUN_CREATEDDTTIME);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public long GetCurrentStockSeqID()
        {
            long Result = 0;
            try
            {
                string spName = "GetInstrumentCurrentStockSeqID";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    object RetValue = db.ExecuteScalar(spName, null, commandType: CommandType.StoredProcedure);
                    if (RetValue != null)
                    {
                        Result = Convert.ToInt64(RetValue);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public long CreateNewStock(InstrumentCurrentStockInfo currentStockInfo)
        {
            long Result = 0;
            try
            {
                string spName = "CreateInstrumentCurrentStock";
                var param = new DynamicParameters();
                //param.Add("@SeqID", currentStockInfo.SeqID);
                param.Add("@ItemID", currentStockInfo.ItemID);
                param.Add("@CurrentStockQty", currentStockInfo.CurrentStockQty);
                param.Add("@PurchasePrice", currentStockInfo.PurchasePrice);
                param.Add("@SellingPrice", currentStockInfo.SellingPrice);
                param.Add("@WarehouseName", currentStockInfo.WarehouseName);
                param.Add("@Remarks", currentStockInfo.Remarks);
                param.Add("@HospitalID", currentStockInfo.HospitalID);
                param.Add("@CreatedUser", currentStockInfo.CreatedUser);
                param.Add("@CreatedDttime", currentStockInfo.CreatedDttime);
                param.Add("@IsActive", currentStockInfo.IsActive);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    object retValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        Result = Convert.ToInt64(retValue);
                    }
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public long CreateNewInvoiceHeader(InstrumentInvoiceHeader invoiceHeader)
        {
            long Result = 0;
            try
            {
                string spName = "CreateNewInstrumentInvoiceHeader";
                var param = new DynamicParameters();
                param.Add("@PH_IN_DOCNO", invoiceHeader.PH_IN_DOCNO);
                param.Add("@PH_IN_SUPID", invoiceHeader.PH_IN_SUPID);
                param.Add("@PH_IN_POREFNO", invoiceHeader.PH_IN_POREFNO);
                param.Add("@PH_IN_UniqueKey", invoiceHeader.PH_IN_UniqueKey);
                param.Add("@PH_IN_ENTRYDATE", invoiceHeader.PH_IN_ENTRYDATE);
                param.Add("@PH_IN_ITEMCOUNT", invoiceHeader.PH_IN_ITEMCOUNT);
                param.Add("@PH_IN_ISTOINVOICEDONE", invoiceHeader.PH_IN_ISTOINVOICEDONE);
                param.Add("@PH_IN_INVOiCENO", invoiceHeader.PH_IN_INVOiCENO);
                param.Add("@PH_IN_SUPP_INVNO", invoiceHeader.PH_IN_SUPP_INVNO);
                param.Add("@PH_IN_INV_CONVERTDT", invoiceHeader.PH_IN_INV_CONVERTDT);
                param.Add("@PH_IN_TOTAL_AMOUNT", invoiceHeader.PH_IN_TOTAL_AMOUNT);
                param.Add("@PH_IN_CreatedUser", invoiceHeader.PH_IN_CreatedUser);
                param.Add("@PH_IN_ModifiedBy", invoiceHeader.PH_IN_ModifiedBy);
                param.Add("@PH_IN_ModifiedDTtime", invoiceHeader.PH_IN_ModifiedDTtime);
                param.Add("@PH_INReceivedBy", invoiceHeader.PH_INReceivedBy);
                param.Add("@PH_INWareHouse", invoiceHeader.PH_INWareHouse);
                param.Add("@Amount", invoiceHeader.Amount);
                param.Add("@Tax", invoiceHeader.Tax);
                param.Add("@NetAmount", invoiceHeader.NetAmount);
                param.Add("@@HospitalID", invoiceHeader.HospitalID);
                param.Add("@DisType", invoiceHeader.DisType);
                param.Add("@DiscountValue", invoiceHeader.DiscountValue);
                param.Add("@DiscountAmt", invoiceHeader.DiscountAmt);
                param.Add("@InvoiceType", invoiceHeader.InvoiceType);
                param.Add("@InvoiceGSTType", invoiceHeader.InvoiceGSTType);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (RetValue != null)
                    {
                        invoiceHeader.PH_IN_SEQID = Convert.ToInt64(RetValue);
                        Result = invoiceHeader.PH_IN_SEQID;
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public long NewInvoiceDeatils(InstrumentInvoiceDetail invoiceDeatils)
        {
            long Result = 0;
            try
            {
                string spName = "NewInstrumentInvoiceDeatils";
                var param = new DynamicParameters();
                param.Add("@PH_IN_SEQID", invoiceDeatils.PH_IN_SEQID);
                param.Add("@PH_INDTL_DOCNO", invoiceDeatils.PH_INDTL_DOCNO);
                param.Add("@PH_INDTL_INSTRUMENTCODE", invoiceDeatils.PH_INDTL_INSTRUMENTCODE);
                param.Add("@PH_INDTL_DRUGUOM", invoiceDeatils.PH_INDTL_DRUGUOM);
                param.Add("@PH_INDTL_MODELNAME", invoiceDeatils.PH_INDTL_MODELNAME);
                param.Add("@PH_INDTL_MODELNO", invoiceDeatils.PH_INDTL_MODELNO);
                param.Add("@PH_INDTL_COMPANYNAME", invoiceDeatils.PH_INDTL_COMPANYNAME);
                param.Add("@PH_INDTL_RECVDQTY", invoiceDeatils.PH_INDTL_RECVDQTY);
                param.Add("@PH_INDTL_BONUSQTY", invoiceDeatils.PH_INDTL_BONUSQTY);
                param.Add("@PH_INDTL_RATEEACH", invoiceDeatils.PH_INDTL_RATEEACH);
                param.Add("@PH_INDTL_AMOUNT", invoiceDeatils.PH_INDTL_AMOUNT);
                param.Add("@PH_INDTL_MOVEDTO_CSTOCK", invoiceDeatils.PH_INDTL_MOVEDTO_CSTOCK);
                param.Add("@PH_INDTL_POBYREF", invoiceDeatils.PH_INDTL_POBYREF);
                param.Add("@PH_INDTL_ISACTIVE", invoiceDeatils.PH_INDTL_ISACTIVE);
                param.Add("@GST", invoiceDeatils.GST);
                param.Add("@PurchaseCost", invoiceDeatils.PurchaseCost);
                param.Add("@BillCost", invoiceDeatils.BillCost);
                param.Add("@PurAmount", invoiceDeatils.PurAmount);
                param.Add("@PurTaxAmount", invoiceDeatils.PurTaxAmount);
                param.Add("@PurNetAmount", invoiceDeatils.PurNetAmount);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public long DeleteSupplierInvoice(string SupplierInvoiceNum)
        {
            long Result = 0;
            try
            {
                string spName = "DeleteInstrumentSupplierInvoice";
                var param = new DynamicParameters();
                param.Add("@PH_IN_SUPP_INVNO", SupplierInvoiceNum);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public List<InstrumentDraftInfoHeader> GetTop50DraftBill(long HospitalID)
        {
            List<InstrumentDraftInfoHeader> lstResult = new List<InstrumentDraftInfoHeader>();
            try
            {
                string spName = "GetTop50InstrumentDraftBill";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<InstrumentDraftInfoHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<InstrumentDraftInfoHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        #region Habib
        public int UpdateCurrentStock(InstrumentCurrentStockInfo currentStockInfo)
        {
            int Result = 0;
            try
            {
                string spName = "UpdateInstrumentCurrentStock";
                var param = new DynamicParameters();
                param.Add("@SeqID", currentStockInfo.SeqID);
                param.Add("@ItemID", currentStockInfo.ItemID);
                param.Add("@CurrentStockQty", currentStockInfo.CurrentStockQty);
                param.Add("@PurchasePrice", currentStockInfo.PurchasePrice);
                param.Add("@SellingPrice", currentStockInfo.SellingPrice);
                param.Add("@WarehouseName", currentStockInfo.WarehouseName);
                param.Add("@Remarks", currentStockInfo.Remarks);
                param.Add("@ModifiedUser", currentStockInfo.ModifiedUser);
                param.Add("@ModifiedDttime", currentStockInfo.ModifiedDttime);
                param.Add("@IsActive", currentStockInfo.IsActive);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public List<InstrumentCurrentStockInfo> GetStockByItemId_Warehouse(long ItemId, string WarehouseName, long HospitalId)
        {
            List<InstrumentCurrentStockInfo> lstResult = new List<InstrumentCurrentStockInfo>();
            try
            {
                string SpName = "GetStockByItemId_Warehouse";
                var param = new DynamicParameters();
                param.Add("@ItemID", ItemId);
                param.Add("@WarehouseName", WarehouseName);
                param.Add("@HospitalId", HospitalId);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<InstrumentCurrentStockInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<InstrumentCurrentStockInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<InstrumentCurrentStockInfo> GetSurgicalStockStatement(long ItemCatId, string WarehouseName, string Search, long HospitalId)
        {
            List<InstrumentCurrentStockInfo> lstResult = new List<InstrumentCurrentStockInfo>();
            try
            {
                string SpName = "GetSurgicalStockStatement";
                var param = new DynamicParameters();
                param.Add("@ItemCatId", ItemCatId);
                param.Add("@StoreName", WarehouseName);
                param.Add("@Search", Search);
                param.Add("@HospitalId", HospitalId);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<InstrumentCurrentStockInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<InstrumentCurrentStockInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public long IsExistInvoiceNumInInvoiceHeader(string InvoiceNumber, long HospitalId)
        {
            long Result = 0;
            try
            {
                string spName = "IsExistInvoiceNumInInvoiceHeader";
                var param = new DynamicParameters();
                param.Add("@SupplierInvoiceNo", InvoiceNumber);
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (RetValue != null)
                    {
                        Result = Convert.ToInt64(RetValue);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Result;
        }
        #endregion
    }
}
