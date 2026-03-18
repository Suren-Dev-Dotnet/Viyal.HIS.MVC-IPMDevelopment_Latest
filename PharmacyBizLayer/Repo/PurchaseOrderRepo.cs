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
    public class PurchaseOrderRepo:IPurchaseOrderRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IErrorlog _errorlog;
        private readonly IPHDBConnection _IdBConnection;
        private readonly IConfiguration _configuration;
        public PurchaseOrderRepo(IPHDBConnection idBConnection, IDBConnection dBConnection, IErrorlog errorlog, IConfiguration configuration)
        {
            _IdBConnection = idBConnection;
            _dBConnection = dBConnection;
            _errorlog = errorlog;
            _configuration = configuration;
        }
        public long CreateNewPurcahseOrder(PurchaseOrderHeader purchaseOrderHeader)
        {
            long retValue = 0;
            try
            {
                string spName = "CreateNewPurcahseOrder";
                var param = new DynamicParameters();
                param.Add("@PurchaseOrderNumber", purchaseOrderHeader.PurchaseOrderNumber);
                param.Add("@SupplierID", purchaseOrderHeader.SupplierID);
                param.Add("@TotalAmount", purchaseOrderHeader.TotalAmount);
                param.Add("@TotalItem", purchaseOrderHeader.TotalItem);
                param.Add("@QuotationNo", purchaseOrderHeader.QuotationNo);
                param.Add("@DeliveryDate", purchaseOrderHeader.DeliveryDate);
                param.Add("@IsAprovedBy", purchaseOrderHeader.IsAprovedBy);
                param.Add("@Status", purchaseOrderHeader.Status);
                param.Add("@WarehouseId", purchaseOrderHeader.WarehouseId);
                param.Add("@WarehouseName", purchaseOrderHeader.WarehouseName);
                param.Add("@CreatedDatetime", purchaseOrderHeader.CreatedDatetime);
                param.Add("@CreatedUser", purchaseOrderHeader.CreatedUser);
                param.Add("@ClinicID", purchaseOrderHeader.ClinicID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (RetValue != null)
                    {
                        retValue = Convert.ToInt64(RetValue);
                    }
                }
                return retValue;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }
        public long CreateNewPurchaseOrderDtl(PurchaseOrderDtl purchaseOrderDtl)
        {
            long retValue = 0;
            try
            {
                string spName = "CreateNewPurchaseOrderDtl";
                var param = new DynamicParameters();
                param.Add("@HDTSeqID", purchaseOrderDtl.HDTSeqID);
                param.Add("@DrugCode", purchaseOrderDtl.DrugCode);
                param.Add("@BrandName", purchaseOrderDtl.BrandName);
                param.Add("@GST", purchaseOrderDtl.GST);
                param.Add("@TaxAmount", purchaseOrderDtl.TaxAmount);
                param.Add("@Cost", purchaseOrderDtl.Cost);
                param.Add("@Qty", purchaseOrderDtl.Qty);
                param.Add("@OrderStripQty", purchaseOrderDtl.OrderStripQty);
                param.Add("@TotalAmount", purchaseOrderDtl.TotalAmount);
                param.Add("@IsMoved", purchaseOrderDtl.IsMoved);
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
        public List<PurchaseOrderHeader> GetPurchaseOrderBySeqID(long SeqID)
        {
            List<PurchaseOrderHeader> lstResult = new List<PurchaseOrderHeader>();
            try
            {
                string spName = "GetPurchaseOrderBySeqID";
                var param = new DynamicParameters();
                param.Add("@SeqID", SeqID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<PurchaseOrderHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<PurchaseOrderHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<PurchaseOrderDtl> GetPurchaseOrderDtlBySeqID(long SeqID)
        {
            List<PurchaseOrderDtl> lstResult = new List<PurchaseOrderDtl>();
            try
            {
                string spName = "GetPurchaseOrderDtlBySeqID";
                var param = new DynamicParameters();
                param.Add("@SeqID", SeqID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<PurchaseOrderDtl>(spName, param, commandType: CommandType.StoredProcedure).AsList<PurchaseOrderDtl>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<PurchaseOrderHeader> GetPurchaseOrderTop100(long HospitalId,long ClinicID)
        {
            List<PurchaseOrderHeader> lstResult = new List<PurchaseOrderHeader>();
            try
            {
                string spName = "GetPurchaseOrderTop100";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<PurchaseOrderHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<PurchaseOrderHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<PurchaseOrderText> GetPurchaseOrderText()
        {
            List<PurchaseOrderText> lstResult = new List<PurchaseOrderText>();
            try
            {
                string spName = "GetPurchaseOrderText";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<PurchaseOrderText>(spName, null, commandType: CommandType.StoredProcedure).AsList<PurchaseOrderText>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<ClientDeatilsInfo> GetClientDeatils()
        {
            List<ClientDeatilsInfo> lstResult = new List<ClientDeatilsInfo>();
            try
            {
                string spName = "GetClientDeatils";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<ClientDeatilsInfo>(spName, null, commandType: CommandType.StoredProcedure).AsList<ClientDeatilsInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<PurchaseOrderDtl> GetPurchaseOrderDrugBySupplierID(int SuplierID)
        {
            List<PurchaseOrderDtl> lstResult = new List<PurchaseOrderDtl>();
            try
            {
                string spName = "GetPurchaseOrderDrugBySupplierID";
                var param = new DynamicParameters();
                param.Add("@SupplierID", SuplierID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<PurchaseOrderDtl>(spName, param, commandType: CommandType.StoredProcedure).AsList<PurchaseOrderDtl>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<PurchaseOrderDtl> GetPurchaseOrderDrugBySeqID(long SeqID)
        {
            List<PurchaseOrderDtl> lstResult = new List<PurchaseOrderDtl>();
            try
            {
                string spName = "GetPurchaseOrderDrugBySeqID";
                var param = new DynamicParameters();
                param.Add("@SeqID", SeqID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<PurchaseOrderDtl>(spName, param, commandType: CommandType.StoredProcedure).AsList<PurchaseOrderDtl>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public long UpdatePurchaseOrderBySeqID(PurchaseOrderHeader purchaseOrderHeader)
        {
            long retValue = 0;
            try
            {
                string spName = "UpdatePurchaseOrderBySeqID";
                var param = new DynamicParameters();
                param.Add("@SeqID", purchaseOrderHeader.SeqID);
                param.Add("@SupplierID", purchaseOrderHeader.SupplierID);
                param.Add("@TotalAmount", purchaseOrderHeader.TotalAmount);
                param.Add("@TotalItem", purchaseOrderHeader.TotalItem);
                param.Add("@QuotationNo", purchaseOrderHeader.QuotationNo);
                param.Add("@DeliveryDate", purchaseOrderHeader.DeliveryDate);
                param.Add("@IsAprovedBy", purchaseOrderHeader.IsAprovedBy);
                param.Add("@Status", purchaseOrderHeader.Status);
                param.Add("@ModifiedUser", purchaseOrderHeader.ModifiedUser);
                param.Add("@ModifiedDatetime", purchaseOrderHeader.ModifiedDatetime);
                param.Add("@WarehouseId", purchaseOrderHeader.WarehouseId);
                param.Add("@WarehouseName", purchaseOrderHeader.WarehouseName);
                param.Add("@ClinicID", purchaseOrderHeader.ClinicID);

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
        public long DeletePurchaseOrderBySeqID(long SeqID)
        {
            long retValue = 0;
            try
            {
                string spName = "DeletePurchaseOrderBySeqID";
                var param = new DynamicParameters();
                param.Add("@SeqID", SeqID);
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
        public List<PurchaseOrderHeader> GetSupllierPurchaseOrderTop100(long SuplierID, long HospitalId,long ClinicID)
        {
            List<PurchaseOrderHeader> lstResult = new List<PurchaseOrderHeader>();
            try
            {
                string spName = "GetSupllierPurchaseOrderTop100";
                var param = new DynamicParameters();
                param.Add("@SupplierID", SuplierID);
                param.Add("@HospitalId", HospitalId);
                param.Add("@ClinicID", ClinicID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<PurchaseOrderHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<PurchaseOrderHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public long UpdatePurchaseDtlBySeqID(long SeqID)
        {
            long retValue = 0;
            try
            {
                string spName = "UpdatePurchaseDtlBySeqID";
                var param = new DynamicParameters();
                param.Add("@SeqID", SeqID);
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
        #region Habib
        public List<ClientDeatilsInfo> GetClientDetailsByWarehouseId(long WarehouseId, long HospitalId)
        {
            List<ClientDeatilsInfo> lstResult = new List<ClientDeatilsInfo>();
            try
            {
                string SpName = "GetClientDetailsByWarehouseId";
                var param = new DynamicParameters();
                param.Add("@WarehouseId", WarehouseId);
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<ClientDeatilsInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<ClientDeatilsInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        #endregion
        #region ABdullah
        public List<PurchaseOrderHeader> GetPoNumberDetails(long HospitalId, long Search, long SupplierId, long ClinicID)
        {
            List<PurchaseOrderHeader> lstResult = new List<PurchaseOrderHeader>();
            try
            {
                string SpName = "GetPoNumberDetailsBySearch";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);
                param.Add("@Search", Search);
                param.Add("@SupplierId", SupplierId);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<PurchaseOrderHeader>(SpName, param, commandType: CommandType.StoredProcedure).AsList<PurchaseOrderHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        #endregion
        public List<ClientDeatilsInfo> GetWarehouseDeatilsByStoreName(string StoreName, long HospitalId)
        {
            List<ClientDeatilsInfo> lstResult = new List<ClientDeatilsInfo>();
            try
            {
                string SpName = "GetWarehouseDeatilsByStoreName";
                var param = new DynamicParameters();
                param.Add("@StoreName", StoreName);
                param.Add("@HospitalID", HospitalId); 
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<ClientDeatilsInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<ClientDeatilsInfo>();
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
