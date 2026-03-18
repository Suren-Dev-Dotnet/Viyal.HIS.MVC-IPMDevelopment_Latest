using System;
using PharmacyBizLayer.Domain;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using BizLayer.Utilities;
using BizLayer.Interface;
using Microsoft.Extensions.Configuration;
using PharmacyBizLayer.Interface;
using Dapper;

namespace PharmacyBizLayer.Repo
{
    public class InvoiceRepo:INewInvoiceRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IHISDBconnection _hISDBconnection;
        private readonly IConfiguration _configuration;
        private readonly IErrorlog _errorlog;
        public InvoiceRepo(IDBConnection dBConnection, IHISDBconnection hISDBconnection, IConfiguration configuration, IErrorlog errorlog)
        {
            _dBConnection = dBConnection;
            _hISDBconnection = hISDBconnection;
            _configuration = configuration;
            _errorlog = errorlog;
        }
        public long CreateNewDraftHeader(DraftInfoHeader draftInfoHeader)
        {
            long Result = 0;
            string spName = "CreateNewDraftHeader";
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
            param.Add("@ClinicID", draftInfoHeader.ClinicID);

            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
            {
                object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                if (RetValue != null)
                {
                    draftInfoHeader.SeqID = Convert.ToInt64(RetValue);
                    Result = draftInfoHeader.SeqID;
                }
            }
            return Result;
        }
        public long CreateNewDraftDeatils(DraftDeatils draftDeatils)
        {
            long Result = 0;
            string spName = "CreateNewDraftDeatils";
            var param = new DynamicParameters();
            param.Add("@DraftSeqID", draftDeatils.DraftSeqID);
            param.Add("@DrugName", draftDeatils.DrugName);
            param.Add("@DrugCode", draftDeatils.DrugCode);
            param.Add("@Batch", draftDeatils.Batch);
            param.Add("@ExpiryDate", draftDeatils.ExpiryDate);
            param.Add("@Rate", draftDeatils.Rate);
            param.Add("@MRP", draftDeatils.MRP);
            param.Add("@Qty", draftDeatils.Qty);
            param.Add("@FreeQty", draftDeatils.FreeQty);
            param.Add("@Amount", draftDeatils.Amount);
            param.Add("@Tax", draftDeatils.Tax);
            param.Add("@NetAmount", draftDeatils.NetAmount);
            param.Add("@TaxPrecentage", draftDeatils.TaxPrecentage);
            param.Add("@Discount", draftDeatils.Discount);
            param.Add("@DiscountAmt", draftDeatils.DiscountAmt);
            param.Add("@TotalUnit", draftDeatils.TotalUnit);
            param.Add("@PerUnit", draftDeatils.PerUnit);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
            {
                Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
            }
            return Result;
        }
        public List<SupplierInfo> GetAllSupplierMaster(long HospitalID)
        {
            List<SupplierInfo> lstResult = new List<SupplierInfo>();
            try
            {
                string spName = "GetAllSupplierMaster";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<SupplierInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<SupplierInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<StoreNameInfo> GetStoreName(long HospitalID)
        {
            List<StoreNameInfo> lstResult = new List<StoreNameInfo>();
            try
            {
                string spName = "GetStoreName";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<StoreNameInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<StoreNameInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public List<StoreNameInfo> GetStoreNameByGST(string Gst,long HospitalID, long WarehouseID)
        {
            List<StoreNameInfo> lstResult = new List<StoreNameInfo>();
            try
            {
                string spName = "GetStoreNameByGST";
                var param = new DynamicParameters();
                param.Add("@Gst", Gst);
                param.Add("@HospitalID", HospitalID);
                param.Add("@WarehouseID", WarehouseID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<StoreNameInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<StoreNameInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public string GetGstnumByStore(long WarehouseID)
        {
            string Gst = "";
            try
            {
                string SpName = "GetGstnumByStore";
                var param = new DynamicParameters();
                param.Add("@WarehouseID", WarehouseID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    object retValue = db.ExecuteScalar(SpName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        Gst = retValue.ToString(); ;
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Gst;
        }

        public List<StoreNameInfo> GetStoreNameByClinicID(long ClinicID)
        {
            List<StoreNameInfo> lstResult = new List<StoreNameInfo>();
            try
            {
                string spName = "GetStoreNameByClinicID";
                var param = new DynamicParameters();
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<StoreNameInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<StoreNameInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<DrugMaster> GetDrugByDrugCode(int DrugCode,long HospitalID)
        {
            List<DrugMaster> lstResult = new List<DrugMaster>();
            try
            {
                string spName = "GetDrugByDrugCode";
                var param = new DynamicParameters();
                param.Add("@PH_ITEM_DrugCode", DrugCode);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<DrugMaster>(spName, param, commandType: CommandType.StoredProcedure).AsList<DrugMaster>();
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
            string spName = "IsExitsSupplierInvoiceNum";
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
            return Result;
        }
        public List<DraftInfoHeader> GetTop50DraftBill(long HospitalID,long ClinicID)
        {
            List<DraftInfoHeader> lstResult = new List<DraftInfoHeader>();
            try
            {
                string spName = "GetTop50DraftBill";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<DraftInfoHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<DraftInfoHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<DraftInfoHeader> GetDraftBillSeqID(long SeqID)
        {
            List<DraftInfoHeader> lstResult = new List<DraftInfoHeader>();
            try
            {
                string spName = "GetDraftBillSeqID";
                var param = new DynamicParameters();
                param.Add("@SeqID", SeqID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<DraftInfoHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<DraftInfoHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<DraftDeatils> GetDraftDeatailsBy(long SeqID)
        {
            List<DraftDeatils> lstResult = new List<DraftDeatils>();
            try
            {
                string spName = "GetDraftDeatailsBy";
                var param = new DynamicParameters();
                param.Add("@DraftSeqID", SeqID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<DraftDeatils>(spName, param, commandType: CommandType.StoredProcedure).AsList<DraftDeatils>();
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
                string spName = "GetInvoiceBillGroupByTax";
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
                string spName = "GetInvoiceTotalSumBySeID";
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
        public long DeleteDraftDtlBySeqID(long DtlSeqID)
        {
            long Result = 0;
            string spName = "DeleteDraftDtlBySeqID";
            var param = new DynamicParameters();
            param.Add("@DtlSeqID", DtlSeqID);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
            {
                Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
            }
            return Result;
        }
        public long IsExitsDrugByInvoice(long DraftSeqID,int DrugCode,string BatchNo)
        {
            long Result = 0;
            string spName = "IsExitsDrugByInvoice";
            var param = new DynamicParameters();
            param.Add("@DraftSeqID", DraftSeqID);
            param.Add("@DrugCode", DrugCode);
            param.Add("@Batch", BatchNo);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
            {
                object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                if (RetValue != null)
                {
                    Result = Convert.ToInt64(RetValue);
                }
            }
            return Result;
        }
        public long DeleteDraftDtlByDrugCode(long DtlSeqID,int DrugCode,string BatchNo)
        {
            long Result = 0;
            string spName = "DeleteDraftDtlByDrugCode";
            var param = new DynamicParameters();
            param.Add("@DtlSeqID", DtlSeqID);
            param.Add("@DrugCode", DrugCode);
            param.Add("@Batch", BatchNo);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
            {
                Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
            }
            return Result;
        }
        public long CreateNewInvoiceHeader(InvoiceHeader invoiceHeader)
        {
            long Result = 0;
            string spName = "CreateNewInvoiceHeader";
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
            param.Add("@ClinicID", invoiceHeader.ClinicID);

            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
            {
                object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                if (RetValue != null)
                {
                    invoiceHeader.PH_IN_SEQID = Convert.ToInt64(RetValue);
                    Result = invoiceHeader.PH_IN_SEQID;
                }
            }
            return Result;
        }
        public long NewInvoiceDeatils(InvoiceDeatils invoiceDeatils)
        {
            long Result = 0;
            string spName = "NewInvoiceDeatils";
            var param = new DynamicParameters();
            param.Add("@PH_IN_SEQID", invoiceDeatils.PH_IN_SEQID);
            param.Add("@PH_INDTL_DOCNO", invoiceDeatils.PH_INDTL_DOCNO);
            param.Add("@PH_INDTL_DRUGCODE", invoiceDeatils.PH_INDTL_DRUGCODE);
            param.Add("@PH_INDTL_DRUGUOM", invoiceDeatils.PH_INDTL_DRUGUOM);
            param.Add("@PH_INDTL_DRUGBATCHNO", invoiceDeatils.PH_INDTL_DRUGBATCHNO);
            param.Add("@PH_INDTL_DRUGEXPIRY", invoiceDeatils.PH_INDTL_DRUGEXPIRY);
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
            param.Add("@PackQty", invoiceDeatils.PackQty);
            param.Add("@DrugUnitQty", invoiceDeatils.DrugUnitQty);
            param.Add("@PH_INDTL_MRPEACH", invoiceDeatils.PH_INDTL_MRPEACH);
            param.Add("@PurDiscountAmt", invoiceDeatils.PurDiscountAmt);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
            {
                Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
            }
            return Result;
        }
        public long GetCurrentStockSeqID()
        {
            long Result = 0;
            string spName = "GetCurrentStockSeqID";
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
            {
                object RetValue = db.ExecuteScalar(spName, null, commandType: CommandType.StoredProcedure);
                if (RetValue != null)
                {
                    Result = Convert.ToInt64(RetValue);
                }
            }
            return Result;
        }
        public long UpdateCurrentStockInConfig(long CurrentSeqID)
        {
            long Result = 0;
            string spName = "UpdateCurrentStockInConfig";
            var param = new DynamicParameters();
            param.Add("@CurrentSeqID", CurrentSeqID);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
            {
                Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
            }
            return Result;
        }
        public long CreateNewStock(CurrentStockInfo currentStockInfo)
        {
            long Result = 0;
            string spName = "CreateNewStock";
            var param = new DynamicParameters();
            param.Add("@PH_CUR_SEQID", currentStockInfo.PH_CUR_SEQID);
            param.Add("@PH_CUR_DRUGCODE", currentStockInfo.PH_CUR_DRUGCODE);
            param.Add("@PH_CUR_OLDDRUGCODE", currentStockInfo.PH_CUR_OLDDRUGCODE);
            param.Add("@PH_CUR_DRUGBRANDNAME", currentStockInfo.PH_CUR_DRUGBRANDNAME);
            param.Add("@PH_CUR_OPSEQID", currentStockInfo.PH_CUR_OPSEQID);
            param.Add("@PH_CUR_STOCK", currentStockInfo.PH_CUR_STOCK);
            param.Add("@PH_CUR_STOCKUOM", currentStockInfo.PH_CUR_STOCKUOM);
            param.Add("@PH_CUR_STOCK_INLOCK", currentStockInfo.PH_CUR_STOCK_INLOCK);
            param.Add("@PH_CUR_STOCK_BATCHNO", currentStockInfo.PH_CUR_STOCK_BATCHNO);
            param.Add("@PH_CUR_STOCK_EXPIRYDT", currentStockInfo.PH_CUR_STOCK_EXPIRYDT);
            param.Add("@PH_CUR_STOCK_PURCHCOST", currentStockInfo.PH_CUR_STOCK_PURCHCOST);
            param.Add("@PH_CUR_STOCK_BILLINGPRICE", currentStockInfo.PH_CUR_STOCK_BILLINGPRICE);
            param.Add("@PH_CUR_STOCKISZERO", currentStockInfo.PH_CUR_STOCKISZERO);
            param.Add("@PH_CUR_STOCK_STORENAME", currentStockInfo.PH_CUR_STOCK_STORENAME);
            param.Add("@PH_CUR_LAST_PROCESSKEY", currentStockInfo.PH_CUR_LAST_PROCESSKEY);
            param.Add("@PH_CUR_LAST_TRANSID", currentStockInfo.PH_CUR_LAST_TRANSID);
            param.Add("@PH_CUR_isROWACTIVE", currentStockInfo.PH_CUR_isROWACTIVE);
            param.Add("@PH_CUR_LAST_TRANSDTTIME", currentStockInfo.PH_CUR_LAST_TRANSDTTIME);
            param.Add("@remarks", currentStockInfo.remarks);
            param.Add("@HospitalID", currentStockInfo.HospitalID);
            param.Add("@Reference", currentStockInfo.Reference);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
            {
                Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
            }
            return Result;
        }
        public long IsSupplierInvoiceExist(string InvoiceNumber,long HospitalId)
        {
            long Result = 0;
            string spName = "IsSupplierInvoiceExist";
            var param = new DynamicParameters();
            param.Add("@PH_IN_SUPP_INVNO", InvoiceNumber);
            param.Add("@HospitalID", HospitalId);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
            {
                object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                if (RetValue != null)
                {
                    Result = Convert.ToInt64(RetValue);
                }
            }
            return Result;
        }
        public long DeleteSupplierInvoice(string SupplierInvoiceNum)
        {
            long Result = 0;
            string spName = "DeleteSupplierInvoice";
            var param = new DynamicParameters();
            param.Add("@PH_IN_SUPP_INVNO", SupplierInvoiceNum);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
            {
                Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
            }
            return Result;
        }
        public List<InvoiceHeader> GetTop50Invoice(long HospitalId,long ClinicID)
        {
            List<InvoiceHeader> lstResult = new List<InvoiceHeader>();
            try
            {
                string spName = "GetTop50Invoice";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<InvoiceHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<InvoiceHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<InvoiceDeatils> GetInvoiceDrugDeatils(long SeqID)
        {
            List<InvoiceDeatils> lstResult = new List<InvoiceDeatils>();
            try
            {
                string spName = "GetInvoiceDrugDeatils";
                var param = new DynamicParameters();
                param.Add("@PH_IN_SEQID", SeqID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<InvoiceDeatils>(spName, param, commandType: CommandType.StoredProcedure).AsList<InvoiceDeatils>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<InvoiceDtlSummary> GetInvoiceDeatilsSummaryBySeqID(long SeqID)
        {
            List<InvoiceDtlSummary> lstResult = new List<InvoiceDtlSummary>();
            try
            {
                string spName = "GetInvoiceDeatilsSummaryBySeqID";
                var param = new DynamicParameters();
                param.Add("@PH_IN_SEQID", SeqID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<InvoiceDtlSummary>(spName, param, commandType: CommandType.StoredProcedure).AsList<InvoiceDtlSummary>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<InvoiceHeader> GetSupplierTop50Invoice(long SupplierID,long HospitalID,long ClinicID)
        {
            List<InvoiceHeader> lstResult = new List<InvoiceHeader>();
            try
            {
                string spName = "GetSupplierTop50Invoice";
                var param = new DynamicParameters();
                param.Add("@SupplierID", SupplierID);
                param.Add("@HospitalId", HospitalID);
                param.Add("@ClinicID", ClinicID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<InvoiceHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<InvoiceHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public List<InvoiceHeader> GetSavedInvoiceDetails(long HospitalId, long ClinicID)
        {
            List<InvoiceHeader> lstResult = new List<InvoiceHeader>();
            try
            {
                string spName = "GetSavedInvoiceDetails";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);
                param.Add("@ClinicID", ClinicID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<InvoiceHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<InvoiceHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public List<InvoiceHeader> GetSavedInvoiceDetailsBySearch(DateTime FromDate, DateTime ToDate, string InvoiceNumber, string DrugName, string SupplierName, long HospitalID,long ClinicID)//add new from and to date
        {
            List<InvoiceHeader> lstResult = new List<InvoiceHeader>();
            try
            {
                string spName = "GetSavedInvoiceDetailsBySearch";
                var param = new DynamicParameters();
                param.Add("@SupplierName", SupplierName);
                param.Add("@InvoiceNumber", InvoiceNumber);
                param.Add("@DrugName", DrugName);
                param.Add("@HospitalId", HospitalID);
                param.Add("@FromDate", FromDate);
                param.Add("@Todate", ToDate);
                param.Add("@ClinicID", ClinicID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<InvoiceHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<InvoiceHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public List<DrugFreeSearch> GetSearchSavedInvoiceDetailDrug(string SearchTearm, long HospitalID)
        {
            List<DrugFreeSearch> lstResult = new List<DrugFreeSearch>();
            try
            {
                string spName = "GetSearchSavedInvoiceDetailDrug";
                var param = new DynamicParameters();
                param.Add("@PH_ITEM_DRUGNAME_BRAND", SearchTearm);
                param.Add("@HospitalId", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<DrugFreeSearch>(spName, param, commandType: CommandType.StoredProcedure).AsList<DrugFreeSearch>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public List<InvoiceReturnDetails> GetInvoiceRetDeatilsBySeqID(long SeqID)
        {
            List<InvoiceReturnDetails> lstResult = new List<InvoiceReturnDetails>();
            try
            {
                string spName = "GetInvoiceRetDeatilsBySeqID";
                var param = new DynamicParameters();
                param.Add("@Ph_Ret_SeqID", SeqID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<InvoiceReturnDetails>(spName, param, commandType: CommandType.StoredProcedure).AsList<InvoiceReturnDetails>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<InvoiceReturnHeader> GetInvoiceRetBySeqID(long SeqID)
        {
            List<InvoiceReturnHeader> lstResult = new List<InvoiceReturnHeader>();
            try
            {
                string spName = "GetInvoiceRetBySeqID";
                var param = new DynamicParameters();
                param.Add("@Ph_Ret_SeqID", SeqID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<InvoiceReturnHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<InvoiceReturnHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<InvoiceReturnHeader> GetInvoiceReturnPrint(long HospitalID)
        {
            List<InvoiceReturnHeader> lstResult = new List<InvoiceReturnHeader>();
            try
            {
                string spName = "GetInvoiceReturnPrint";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<InvoiceReturnHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<InvoiceReturnHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<StoreNameInfo> GetBindStoreNamebyClientID(long HospitalID)
        {
            List<StoreNameInfo> lstResult = new List<StoreNameInfo>();
            try
            {
                string spName = "GetBindStoreNamebyClientID";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<StoreNameInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<StoreNameInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        #region Habib
        public List<InvoiceHeader> GetInvoiceHeaderBySeqID(long SeqID)
        {
            List<InvoiceHeader> lstResult = new List<InvoiceHeader>();
            try
            {
                string SpName = "GetInvoiceHeaderBySeqId";
                var param = new DynamicParameters();
                param.Add("@PH_IN_SEQID", SeqID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<InvoiceHeader>(SpName, param, commandType: CommandType.StoredProcedure).AsList<InvoiceHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
                throw;
            }

            return lstResult;
        }
        public List<InvoiceHeader> GetInvoiceBySuppSeqID(long SeqID, long HospitalId,long ClinicID)
        {
            List<InvoiceHeader> lstResult = new List<InvoiceHeader>();
            try
            {
                string SpName = "GetInvoiceBySuppSeqID";
                var param = new DynamicParameters();
                param.Add("@PH_IN_SUPID", SeqID);
                param.Add("@HospitalId", HospitalId);
                param.Add("@ClinicID", ClinicID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<InvoiceHeader>(SpName, param, commandType: CommandType.StoredProcedure).AsList<InvoiceHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog("GetInvoiceBySuppSeqID " + ex.ToString());
                throw;
            }

            return lstResult;
        }
        public long CreateNewInvoiceReturnHeader(InvoiceReturnHeader invoiceRetHeader)
        {
            long Result = 0;
            try
            {
                string spName = "CreateNewInvoiceReturnHeader";
                var param = new DynamicParameters();
                param.Add("@Ph_Ret_SupplierID", invoiceRetHeader.Ph_Ret_SupplierID);
                param.Add("@Ph_Ret_InvoiceNo", invoiceRetHeader.Ph_Ret_InvoiceNo);
                param.Add("@Ph_Ret_Processkey", invoiceRetHeader.Ph_Ret_Processkey);
                param.Add("@Ph_Stock_ReturnType", invoiceRetHeader.Ph_Stock_ReturnType);
                param.Add("@Ph_Ret_DateTime", invoiceRetHeader.Ph_Ret_DateTime);
                param.Add("@Ph_Ret_Comments", invoiceRetHeader.Ph_Ret_Comments);
                param.Add("@Ph_Ret_IsActive", invoiceRetHeader.Ph_Ret_IsActive);
                param.Add("@Ph_Ret_CreatedUser", invoiceRetHeader.Ph_Ret_CreatedUser);
                param.Add("@Ph_Ret_CreatedDate", invoiceRetHeader.Ph_Ret_CreatedDate);
                param.Add("@Ph_Ret_StoreName", invoiceRetHeader.Ph_Ret_StoreName);
                param.Add("@Ph_Ret_UserName", invoiceRetHeader.Ph_Ret_UserName);
                param.Add("@Ph_Ret_Amount", invoiceRetHeader.Ph_Ret_Amount);
                param.Add("@Ph_Ret_Tax", invoiceRetHeader.Ph_Ret_Tax);
                param.Add("@Ph_Ret_Roundoff", invoiceRetHeader.Ph_Ret_Roundoff);
                param.Add("@Ph_Ret_NetAmt", invoiceRetHeader.Ph_Ret_NetAmt);
                param.Add("@Ph_Ret_CashReceived", invoiceRetHeader.Ph_Ret_CashReceived);
                param.Add("@Ph_Ret_Concession", invoiceRetHeader.Ph_Ret_Concession);
                param.Add("@HospitalID", invoiceRetHeader.HospitalID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (RetValue != null)
                    {
                        invoiceRetHeader.Ph_Ret_SeqID = Convert.ToInt64(RetValue);
                        Result = invoiceRetHeader.Ph_Ret_SeqID;
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }

            return Result;
        }
        public long CreateNewInvoiceReturnDeatils(InvoiceReturnDetails invoiceRetDetails)
        {
            long Result = 0;
            try
            {
                string spName = "CreateNewInvoiceReturnDeatils";
                var param = new DynamicParameters();
                param.Add("@Ph_Ret_SeqID", invoiceRetDetails.Ph_Ret_SeqID);
                param.Add("@Ph_Ret_DrugCode", invoiceRetDetails.Ph_Ret_DrugCode);
                param.Add("@Ph_Ret_BrandName", invoiceRetDetails.Ph_Ret_BrandName);
                param.Add("@Ph_Ret_Batch", invoiceRetDetails.Ph_Ret_Batch);
                param.Add("@Ph_Ret_Cat_Name", invoiceRetDetails.Ph_Ret_Cat_Name);
                param.Add("@Ph_Ret_ExpiryDate", invoiceRetDetails.Ph_Ret_ExpiryDate);
                param.Add("@Ph_Ret_Qty", invoiceRetDetails.Ph_Ret_Qty);
                param.Add("@Ph_Ret_CreatedDateTime", invoiceRetDetails.Ph_Ret_CreatedDateTime);
                param.Add("@Ph_Ret_EachRate", invoiceRetDetails.Ph_Ret_EachRate);
                param.Add("@Ph_Ret_RowAmt", invoiceRetDetails.Ph_Ret_RowAmt);
                param.Add("@Ph_Ret_RowTax", invoiceRetDetails.Ph_Ret_RowTax);
                param.Add("@Ph_Ret_RowNetAmt", invoiceRetDetails.Ph_Ret_RowNetAmt);
                param.Add("@Ph_Ret_ReminQty", invoiceRetDetails.Ph_Ret_ReminQty);
                param.Add("@Ph_Ret_GST", invoiceRetDetails.Ph_Ret_GST);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                //throw;
            }

            return Result;
        }
        public List<InvoiceReturnDetails> GetRetInvoiceQtyByInvoiceNo(string InvoiceNo)
        {
            List<InvoiceReturnDetails> lstResult = new List<InvoiceReturnDetails>();
            try
            {
                string SpName = "GetRetInvoiceQtyByInvoiceNo";
                var param = new DynamicParameters();
                param.Add("@InvoiceNo", InvoiceNo);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<InvoiceReturnDetails>(SpName, param, commandType: CommandType.StoredProcedure).AsList<InvoiceReturnDetails>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        #endregion

        #region Abdullah
        public int GetStateDeatilsForGst(int SupplierId , long HospitalId)
        {
            int retValue = 0;
            try
            {
                string spName = "GetGstDeatilsBySupplierId";
                var param = new DynamicParameters();
                param.Add("@SupplierID", SupplierId);
                param.Add("@HospitalId", HospitalId);
                    using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                    {
                        object retId  = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                       retValue = Convert.ToInt32(retId);
                    }
           
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;

        }
        public List<InvoiceHeader> GetInvoiceNumberDetailsBySearch(long HospitalId, string Search, long SupplierId,long ClinicID)
        {
            List<InvoiceHeader> lstResult = new List<InvoiceHeader>();
            try
            {
                string spName = "GetSavedInvoiceNumberDetailsBySearch";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);
                param.Add("@Search", Search);
                param.Add("@SupplierId", SupplierId);
                param.Add("@ClinicID", ClinicID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<InvoiceHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<InvoiceHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public string GetPurchaseExpiryDays(long HospitalId, long wareHouse)
        {
            string retValue = "";
            try
            {
                string spName = "GetPurchaseExpiryDaysBySupplierId";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);
                param.Add("@WareHouse", wareHouse);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    object retvalue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    retValue =Convert.ToString(retvalue);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }

        public long DeleteDraftHeaderDetail(long DraftHeaderId)
        {
            long Result = 0;
            try
            {
               
                string spName = "DeleteDraftHeaderDetails";
                var param = new DynamicParameters();
                param.Add("@DraftHeaderId", DraftHeaderId);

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

        public long GetDraftHeaderInvoiceNumber(string inVoiceNumber)
        {
            long Result = 0;
           
            try
            {

                string spName = "GetDraftHeaderInvoiceNumber";
                var param = new DynamicParameters();
                param.Add("@inVoiceNumber", inVoiceNumber);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    object Seqid = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    Result = Convert.ToInt64(Seqid);

                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Result;

        }

        public long UpdateInvoiceHeader(InvoiceHeader invoiceHeader, long HospitalId)
        {
            long Result = 0;

            try
            {

                string spName = "UpdateInvoiceHeader";
                var param = new DynamicParameters();
                param.Add("@PH_IN_SUPID", invoiceHeader.PH_IN_SUPID);
                param.Add("@PH_IN_INVOiCENO", invoiceHeader.PH_IN_SUPP_INVNO);
                param.Add("@PH_IN_ENTRYDATE", invoiceHeader.PH_IN_ENTRYDATE);
                param.Add("@PH_INWareHouse", invoiceHeader.PH_INWareHouse);
                param.Add("@PH_INReceivedBy", invoiceHeader.PH_INWareHouse);
                param.Add("@PH_IN_SEQID", invoiceHeader.PH_IN_SEQID);
                param.Add("@HospitalID", HospitalId);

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

        public List<InvoiceHeader> GetInvoiceHeaderBySearch(long HospitalId , string Search,long ClinicID)
        {
            List<InvoiceHeader> lstResult = new List<InvoiceHeader>();
            try
            {
                if(Search == null)
                {
                    Search = "";
                }
                string spName = "GetInvoiceHeaderBySearch";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);
                param.Add("@Search", Search);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<InvoiceHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<InvoiceHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        #endregion
    }
}
