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
using System.Threading;
using System.Security.Cryptography.X509Certificates;

namespace PharmacyBizLayer.Repo
{
    public class StockTransferRepo : IStockTransferRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IErrorlog _errorlog;
        private readonly IPHDBConnection _IdBConnection;
        private readonly IConfiguration _configuration;
        public StockTransferRepo(IPHDBConnection idBConnection, IDBConnection dBConnection, IErrorlog errorlog, IConfiguration configuration)
        {
            _IdBConnection = idBConnection;
            _dBConnection = dBConnection;
            _errorlog = errorlog;
            _configuration = configuration;
        }
        public List<StockTransfer> GetDrugDetailsBySearch(string search, string storeName)
        {
            List<StockTransfer> lstresult = new List<StockTransfer>();
            try
            {
                string spName = "GetDrugBrandDeatilsByDrugName";
                var param = new DynamicParameters();
                param.Add("@PH_CUR_DRUGBRANDNAME", search);
                param.Add("@StockStoreName", storeName);
                lstresult = SqlMapper.Query<StockTransfer>(_IdBConnection.Connection(), spName, param,
                      commandType: CommandType.StoredProcedure).AsList<StockTransfer>();
                if (lstresult.Count > 0)
                {
                    for (int count = 0; count < lstresult.Count; count++)
                    {
                        string BrandName = lstresult[count].PH_CUR_DRUGBRANDNAME.ToString();
                        string CurrentStock = lstresult[count].PH_CUR_STOCK.ToString();
                        string StockUom = lstresult[count].PH_CUR_STOCKUOM.ToString();
                        string Itemcat = lstresult[count].PH_ItemCatShortCode.ToString();
                        string BrandCurstock = BrandName + "^" + CurrentStock + "^" + StockUom + "^" + Itemcat;
                        lstresult[count].BrandCurstock = BrandCurstock;
                        //lstresult[count].PH_ItemCatShortCode = ;
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstresult;
        }
        public List<StockTransfer> GetDrugInfoByDrugName(string drugName, string storeName, string stockUom, string shortCode)
        {
            List<StockTransfer> lstresult = new List<StockTransfer>();
            try
            {
                string spName = "GetDrugInfoByDrugName";
                var param = new DynamicParameters();
                param.Add("@PH_CUR_DRUGBRANDNAME", drugName);
                param.Add("@PH_CUR_STOCK_STORENAME", storeName);
                param.Add("@PH_CUR_STOCKUOM", stockUom);
                param.Add("@PH_ItemCatShortCode", shortCode);
                lstresult = SqlMapper.Query<StockTransfer>(_IdBConnection.Connection(), spName, param,
                      commandType: CommandType.StoredProcedure).AsList<StockTransfer>();
                for (int count = 0; count < lstresult.Count; count++)
                {
                    StockTransfer objDrug = new StockTransfer();
                    objDrug.PH_CUR_DRUGBRANDNAME = lstresult[count].PH_CUR_DRUGBRANDNAME.ToString();
                    objDrug.PH_CUR_STOCK_BILLINGPRICE = Convert.ToDecimal(lstresult[count].PH_CUR_STOCK_BILLINGPRICE);
                    objDrug.PH_CUR_STOCK_BATCHNO = lstresult[count].PH_CUR_STOCK_BATCHNO.ToString();
                    objDrug.PH_CUR_STOCK = Convert.ToDecimal(lstresult[count].PH_CUR_STOCK);
                    objDrug.PH_CUR_STOCK_EXPIRYDT = lstresult[count].PH_CUR_STOCK_EXPIRYDT.ToString();
                    objDrug.PH_CUR_DRUGCODE = Convert.ToInt32(lstresult[count].PH_CUR_DRUGCODE);
                    objDrug.PH_ITEM_DRUG_VAT = Convert.ToDecimal(lstresult[count].PH_ITEM_DRUG_VAT);
                    //objDrug.StockUom = lstresult[count].PH_CUR_STOCKUOM.ToString();
                    //objDrug.ItemCatName = ItemCat;
                    objDrug.PH_ITEM_DRUG_MFGID = lstresult[count].PH_ITEM_DRUG_MFGID.ToString();
                    objDrug.PH_ITEM_HSNCODE = lstresult[count].PH_ITEM_HSNCODE.ToString();
                    objDrug.BillCost = Convert.ToDecimal(lstresult[count].BillCost);
                    if (objDrug.PH_CUR_STOCK > 0)
                        lstresult[count] = objDrug;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstresult;
        }
        public long CreateNewStockTransfer(StockTransferHeader stockTransferHeader, long HospitalId)
        {
            long Result = 0;
            try
            {
                string spName = "CreateNewStockTransfer";
                var param = new DynamicParameters();
                param.Add("@PH_TRANSFERID", stockTransferHeader.PH_TRANSFERID);
                param.Add("@PH_TRAN_PROCESSIDKEY", stockTransferHeader.PH_TRAN_PROCESSIDKEY);
                param.Add("@PH_TRAN_FROMSTORENAME", stockTransferHeader.PH_TRAN_FROMSTORENAME);
                param.Add("@PH_TRAN_TOSTORENAME", stockTransferHeader.PH_TRAN_TOSTORENAME);
                param.Add("@PH_TRAN_PROCESSCOMPLETED", stockTransferHeader.PH_TRAN_PROCESSCOMPLETED);
                param.Add("@PH_TRAN_TRANSFERDATE", stockTransferHeader.PH_TRAN_TRANSFERDATE);
                param.Add("@PH_TRAN_USERNAME", stockTransferHeader.PH_TRAN_USERNAME);
                param.Add("@PH_TRAN_ISACTIVE", stockTransferHeader.PH_TRAN_ISACTIVE);
                param.Add("@HospitalId", HospitalId);
                param.Add("@ClinicID", stockTransferHeader.ClinicID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch(Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Result;
        }
        public long CreateNewStockTransferDeatils(StockTransferDeatils stockTransferDeatils)
        {
            long Result = 0;
            string spName = "CreateNewStockTransferDeatils";
            var param = new DynamicParameters();
            param.Add("@PH_SEQUENCEID", stockTransferDeatils.PH_SEQUENCEID);
            param.Add("@PH_TRANSFERID", stockTransferDeatils.PH_TRANSFERID);
            param.Add("@PH_TRAN_BRANDNAME", stockTransferDeatils.PH_TRAN_BRANDNAME);
            param.Add("@PH_TRAN_EXPIRYDATE", stockTransferDeatils.PH_TRAN_EXPIRYDATE);
            param.Add("@PH_TRAN_BATCH", stockTransferDeatils.PH_TRAN_BATCH);
            param.Add("@PH_TRAN_STOCKTOTRANSFER", stockTransferDeatils.PH_TRAN_STOCKTOTRANSFER);
            param.Add("@PH_TRAN_STOCKTRANSFER", stockTransferDeatils.PH_TRAN_STOCKTRANSFER);
            param.Add("@PH_TRAN_STOCKBALANCE", stockTransferDeatils.PH_TRAN_STOCKBALANCE);
            param.Add("@PH_TRAN_ISACTIVE", stockTransferDeatils.PH_TRAN_ISACTIVE);
            param.Add("@PH_TRAN_DRUGCODE", stockTransferDeatils.PH_TRAN_DRUGCODE);
            param.Add("@MRP", stockTransferDeatils.MRP);
            param.Add("@Cost", stockTransferDeatils.Cost);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
            {
                Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
            }
            return Result;
        }
        
        public long GetTransferHeaderSeqID()
        {
            long Result = 0;
            string spName = "GetTransferHeaderSeqID";
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
            {
                object RetValue = db.ExecuteScalar(spName, null, commandType: CommandType.StoredProcedure);
                if (RetValue != null)
                {
                    Result = Convert.ToInt64(RetValue);
                }
                else
                {
                    Result = 1;
                }
            }
            return Result;
        }

        public long GetTransferHeaderSeqIDAddress()
        {
            long Result = 0;
            string spName = "GetTransferHeaderSeqID";
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
            {
                object RetValue = db.ExecuteScalar(spName, null, commandType: CommandType.StoredProcedure);
                if (RetValue != null)
                {
                    Result = Convert.ToInt64(RetValue);
                }
                else
                {
                    Result = 1;
                }
            }
            return Result;
        }
        public long GetTransferDtlSeqID()
        {
            long Result = 0;
            string spName = "GetTransferDtlSeqID";
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
            {
                object RetValue = db.ExecuteScalar(spName, null, commandType: CommandType.StoredProcedure);
                if (RetValue != null)
                {
                    Result = Convert.ToInt64(RetValue);
                }
                else
                {
                    Result = 1;
                }
            }
            return Result;
        }
        public List<StockTransferHeader> GetStockTransferHeader(long HospitalId,long ClinicID)
        {
            List<StockTransferHeader> lstResult = new List<StockTransferHeader>();
            try
            {
                string spName = "GetStockTransferHeader";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);
                param.Add("@ClinicID", ClinicID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<StockTransferHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<StockTransferHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<StockTransferDeatils> GetStockTransferDetailsBySeqID(int SeqID, long HospitalId)
        {
            List<StockTransferDeatils> lstResult = new List<StockTransferDeatils>();
            try
            {
                string spName = "GetStockTransferDetailsBySeqID";
                var param = new DynamicParameters();
                param.Add("@PH_TRANSFERID", SeqID);
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<StockTransferDeatils>(spName, param, commandType: CommandType.StoredProcedure).AsList<StockTransferDeatils>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<StockTransferHeader> GetStockTransferHeaderBySeqID(int SeqID, long HospitalId, string FromStoreName, string ToStoreName)
        {
            List<StockTransferHeader> lstResult = new List<StockTransferHeader>();
            try
            {
                string spName = "GetStockTransferHeaderBySeqID";
                var param = new DynamicParameters();
                param.Add("@PH_TRANSFERID", SeqID);
                param.Add("@HospitalId", HospitalId);
                param.Add("@FromStoreName", FromStoreName);
                param.Add("@ToStoreName", ToStoreName);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<StockTransferHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<StockTransferHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<StockTransferHeader> GetStockTransferHeaderByAddress(int SeqID, long HospitalId,string FromStoreName,string ToStoreName)
        {
            List<StockTransferHeader> lstResult = new List<StockTransferHeader>();
            try
            {
                string spName = "GetStockTransferHeaderBySeqID";
                var param = new DynamicParameters();
                param.Add("@PH_TRANSFERID", SeqID);
                param.Add("@HospitalId", HospitalId);
                param.Add("@FromStoreName", FromStoreName);
                param.Add("@ToStoreName", ToStoreName);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<StockTransferHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<StockTransferHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public long UpdateStockTransferHeader(int SeqID)
        {
            long Result = 0;
            try
            {
                string spName = "UpdateStockTransferHeader";
                var param = new DynamicParameters();
                param.Add("@PH_TRANSFERID", SeqID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Result;
        }
        public List<StockTransferDeatils> GetStockTransferReport(long HospitalId, string StDate,string EndDate,string FromStorName,string ToStoreName)
        {
            List<StockTransferDeatils> lstResult = new List<StockTransferDeatils>();
            try
            {
                string spName = "GetStockTransferReport";
                var param = new DynamicParameters();
                param.Add("@FromDate", StDate);
                param.Add("@ToDate", EndDate);
                param.Add("@FromStoreName", FromStorName);
                param.Add("@ToStoreName", ToStoreName);
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<StockTransferDeatils>(spName, param, commandType: CommandType.StoredProcedure).AsList<StockTransferDeatils>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public bool IsStockTransferExists(int TransferID)
        {
            bool isResult = false;
            try
            {
                string spName = "IsStockTransferExists";
                var param = new DynamicParameters();
                param.Add("@PH_TRANSFERID", TransferID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        int count = Convert.ToInt16(retValue);
                        isResult = count > 0;
                    }
                    return isResult;
                }
            }
            catch (Exception ex)
            {
                return isResult;
            }
        }
    }
}
