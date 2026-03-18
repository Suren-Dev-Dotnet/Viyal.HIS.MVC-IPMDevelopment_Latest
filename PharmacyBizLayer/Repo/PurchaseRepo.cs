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
    public class PurchaseRepo : IPurchaseRepo
    {
        private readonly IErrorlog _errorlog;
        private readonly IPHDBConnection _IdBConnection;
        private readonly IConfiguration _configuration;
        public PurchaseRepo(IPHDBConnection idBConnection, IErrorlog errorlog, IConfiguration configuration)
        {
            _IdBConnection = idBConnection;
            _errorlog = errorlog;
            _configuration = configuration;
        }
        public List<DrugMaster> GetDrugDeatilsBypurchase(long DrugPurchases)
        {
            List<DrugMaster> lstresult = new List<DrugMaster>();

            try
            {
                string spName = "";
                var param = new DynamicParameters();
                param.Add("@Search", DrugPurchases);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstresult = db.Query<DrugMaster>(spName, param,
                     commandType: CommandType.StoredProcedure).AsList<DrugMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstresult;
        }
        public long InsertPurchaseOrder(PurchaseOrder purchaseOrder, string CreatedDatetime, long PH_ITEM_HEADERID,long Hospitalid)
        {
            long retValue = 0;
            try
            {
                string spName = "InsertPurchaseOrder";
                var param = new DynamicParameters();
                param.Add("@HospitalID", Hospitalid);
                param.Add("@PH_ITEM_HEADERID", PH_ITEM_HEADERID);
                param.Add("@PH_SUPPLIERNAME", purchaseOrder.PH_SUPPLIERNAME);
                param.Add("@PH_ITEM_DRUGNAME_BRAND", purchaseOrder.PH_ITEM_DRUGNAME_BRAND);
                param.Add("@PH_ITEM_DRUG_GENERIC", purchaseOrder.PH_ITEM_DRUG_GENERIC);
                param.Add("@PH_ITEM_HSNCODE", purchaseOrder.PH_ITEM_HSNCODE);
                param.Add("@PH_ITEM_GST", purchaseOrder.PH_ITEM_GST);
                param.Add("@PH_ITEM_ISACTIVE", purchaseOrder.PH_ITEM_ISACTIVE = true);
                param.Add("@PH_PREVIOUSPRICE", purchaseOrder.PH_PREVIOUSPRICE = 2);
                param.Add("@PH_ITEM_DRUG_QTY", purchaseOrder.PH_ITEM_DRUG_QTY = 5);
                param.Add("@PH_ITEM_TOTALPRICE", purchaseOrder.PH_ITEM_TOTALPRICE = 1000);
                param.Add("@PH_STOCK", purchaseOrder.PH_STOCK = 1000);
                param.Add("@PH_ITEM_CREATEDDATETIME", CreatedDatetime);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    retValue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                {
                    _errorlog.WriteErrorLog(ex.ToString());
                }
            }
            return retValue;
        }
        public List<PurchaseOrder> GetSupplierNameBySearch(string Search,long HospitalId)
        {
            List<PurchaseOrder> lstResult = new List<PurchaseOrder>();
            try
            {
                string spName = "GetSupplierNameBySearch";
                var param = new DynamicParameters();
                param.Add("@Search", Search);
                param.Add("@HospitalId", HospitalId);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<PurchaseOrder>(spName, param,
                   commandType: CommandType.StoredProcedure).AsList<PurchaseOrder>();
                }
               
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<PurchaseOrder> GetSupplierDataBySupplierName(string SupplierName, long PH_ITEM_HEADERID)
        {
            List<PurchaseOrder> lstResult = new List<PurchaseOrder>();
            try
            {
                string spName = "GetSupplierDataBySupplierName";
                var param = new DynamicParameters();
                param.Add("@SupplierName", SupplierName);
                param.Add("@PH_ITEM_HEADERID", PH_ITEM_HEADERID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<PurchaseOrder>(spName, param,
                    commandType: CommandType.StoredProcedure).AsList<PurchaseOrder>();
                }
                
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<DrugMaster> GetDrugDetailsBySearch(string Search)
        {
            List<DrugMaster> lstResult = new List<DrugMaster>();
            try
            {
                string spName = "GetDrugMasterBySearch";
                var param = new DynamicParameters();
                param.Add("@Search", Search);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<DrugMaster>(spName, param,
                    commandType: CommandType.StoredProcedure).AsList<DrugMaster>();
                }
                
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<PurchaseActivities> GetPurchaseOrderByHospitalId()
        {
            List<PurchaseActivities> lstResult = new List<PurchaseActivities>();
            try
            {
                string spName = "GetPurchaseDetailsByHospitalId";
                var param = new DynamicParameters();
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<PurchaseActivities>(spName, null,
                     commandType: CommandType.StoredProcedure).AsList<PurchaseActivities>();
                }
                
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public long CreatePurchaseOrderHDR(PurchaseOrder purchaseOrder, string CreatedDatetime)
        {
            long retValue = 0;
            try
            {
                string spName = "CreatePurchaseOrder_HDR";
                var param = new DynamicParameters();
                param.Add("@PH_SUPPLIERNAME", purchaseOrder.PH_SUPPLIERNAME);
                param.Add("@PH_ITEM_DRUGNAME_BRAND", purchaseOrder.PH_ITEM_DRUGNAME_BRAND);
                param.Add("@PH_ITEM_HSNCODE", purchaseOrder.PH_ITEM_HSNCODE);
                param.Add("@PH_ITEM_GST", purchaseOrder.PH_ITEM_GST);
                param.Add("@PH_ITEM_ISACTIVE", purchaseOrder.PH_ITEM_ISACTIVE);
                param.Add("@PH_ITEM_DRUG_QTY", purchaseOrder.PH_ITEM_DRUG_QTY = 5);
                param.Add("@PH_ITEM_CREATEDDATETIME", CreatedDatetime);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    object result = db.ExecuteScalar<Object>(spName, param, commandType: CommandType.StoredProcedure);
                    retValue = Convert.ToInt64(result);
                }
            }
            catch (Exception ex)
            {
                {
                    _errorlog.WriteErrorLog(ex.ToString());
                }
            }
            return retValue;
        }
        public List<PurchaseOrder> GetPurchaseDetailsbyHeaderId(long PH_ITEM_HEADERID)
        {
            List<PurchaseOrder> lstResult = new List<PurchaseOrder>();
            try
            {
                string spName = "GetPurchaseDetailsbyHeaderId";
                var param = new DynamicParameters();
                param.Add("@PH_ITEM_HEADERID", PH_ITEM_HEADERID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<PurchaseOrder>(spName, param,
                    commandType: CommandType.StoredProcedure).AsList<PurchaseOrder>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public long UpdatePurchaseOrder(PurchaseOrder purchaseOrder, string PH_ITEM_MODIFIDEDDATETIME, long PH_ITEM_HEADERID)
        {
            long retValue = 0;
            try
            {
                string spName = "UpdatePurchaseOrder";
                var param = new DynamicParameters();
                param.Add("@PH_ITEM_HEADERID", PH_ITEM_HEADERID);
                param.Add("@PH_SUPPLIERNAME", purchaseOrder.PH_SUPPLIERNAME);
                param.Add("@PH_ITEM_DRUGNAME_BRAND", purchaseOrder.PH_ITEM_DRUGNAME_BRAND);
                param.Add("@PH_ITEM_DRUG_GENERIC", purchaseOrder.PH_ITEM_DRUG_GENERIC);
                param.Add("@PH_ITEM_HSNCODE", purchaseOrder.PH_ITEM_HSNCODE);
                param.Add("@PH_ITEM_GST", purchaseOrder.PH_ITEM_GST);
                param.Add("@PH_ITEM_ISACTIVE", purchaseOrder.PH_ITEM_ISACTIVE);
                param.Add("@PH_PREVIOUSPRICE", purchaseOrder.PH_PREVIOUSPRICE = 2);
                param.Add("@PH_ITEM_DRUG_QTY", purchaseOrder.PH_ITEM_DRUG_QTY = 5);
                param.Add("@PH_ITEM_TOTALPRICE", purchaseOrder.PH_ITEM_TOTALPRICE = 1000);
                param.Add("@PH_STOCK", purchaseOrder.PH_STOCK = 1000);
                param.Add("@PH_ITEM_CREATEDDATETIME", PH_ITEM_MODIFIDEDDATETIME);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    retValue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }
        public long DeletePurchaseDrugDetails(string PH_ITEM_DRUGNAME_BRAND, long PH_ITEM_HEADERID)
        {
            long retValue = 0;
            try
            {
                string spName = "DeletePurchaseorder";
                var param = new DynamicParameters();
                param.Add("@PH_ITEM_DRUGNAME_BRAND", PH_ITEM_DRUGNAME_BRAND);
                param.Add("@PH_ITEM_HEADERID", PH_ITEM_HEADERID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    retValue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch(Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }
        public List<DrugMaster> GetDrugBySearch(string Search,long HospitalID)
        {
            List<DrugMaster> lstResult = new List<DrugMaster>();
            try
            {
                string spName = "GetDrugBySearch";
                var param = new DynamicParameters();
                param.Add("@Search", Search);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<DrugMaster>(spName, param,
                     commandType: CommandType.StoredProcedure).AsList<DrugMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<DrugInfo> GetPurDrugByDrugCode(int DrugCode, long HospitalID)
        {
            List<DrugInfo> lstResult = new List<DrugInfo>();
            try
            {
                string spName = "GetPurDrugByDrugCode";
                var param = new DynamicParameters();
                param.Add("@PH_CUR_DRUGCODE", DrugCode);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<DrugInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<DrugInfo>();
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

