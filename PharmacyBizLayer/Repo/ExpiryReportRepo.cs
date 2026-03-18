using Dapper;
using PharmacyBizLayer.Domain;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using BizLayer.Utilities;
using BizLayer.Interface;
using Microsoft.Extensions.Configuration;
using PharmacyBizLayer.Interface;

namespace PharmacyBizLayer.Repo
{
    public class ExpiryReportRepo : IExpiryReportRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IErrorlog _errorlog;
        private readonly IPHDBConnection _IdBConnection;
        private readonly IConfiguration _configuration;
        public ExpiryReportRepo(IPHDBConnection idBConnection, IDBConnection dBConnection, IErrorlog errorlog, IConfiguration configuration)
        {
            _IdBConnection = idBConnection;
            _dBConnection = dBConnection;
            _errorlog = errorlog;
            _configuration = configuration;
        }

        public List<CurrentStockInfo> GetExpiryDateDetailsBySearch(int Search, long HospitalID, string Warehouse, int ClientID,long ClinicID)
        {
            List<CurrentStockInfo> lstResult = new List<CurrentStockInfo>();
            try
            {
                string spName = "GetExpiryDateReportByMonth";
                var param = new DynamicParameters();
                param.Add("@SearchDays", Search);
                param.Add("@StoreName", Warehouse);
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClientID", ClientID);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<CurrentStockInfo>(spName, param,
                   commandType: CommandType.StoredProcedure).AsList<CurrentStockInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<CurrentStockInfo> GetWarehouseNameByCilentID(long HospitalID, int ClientID)
        {
            List<CurrentStockInfo> lstResult = new List<CurrentStockInfo>();
            try
            {
                string spName = "GetWarehouseNameByCilentID";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClientID", ClientID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<CurrentStockInfo>(spName, param,
                   commandType: CommandType.StoredProcedure).AsList<CurrentStockInfo>();
                }
            }

            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<ClientMaster>GetClientDetailsByWarehosueIDExpiryReport (long HospitalID, int WarehouseID)
        { 
            List<ClientMaster> lstResult = new List<ClientMaster>();
            try
            {
                string spName = "GetClientDetailsByWarehosueIDExpiryReport";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@WarehouseID", WarehouseID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<ClientMaster>(spName, param,
                   commandType: CommandType.StoredProcedure).AsList<ClientMaster>();
                }
            }

            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<CurrentStockInfo> GetExpiredDateDetailsBySearch(int Search, long HospitalID, string Warehouse, int ClientID,long ClinicID)
        {
            List<CurrentStockInfo> lstResult = new List<CurrentStockInfo>();
            try
            {
                string spName = "GetExpiredDateReportByMonth";
                var param = new DynamicParameters();
                param.Add("@SearchDays", Search);
                param.Add("@StoreName", Warehouse);
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClientID", ClientID);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<CurrentStockInfo>(spName, param,commandType: CommandType.StoredProcedure).AsList<CurrentStockInfo>();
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
