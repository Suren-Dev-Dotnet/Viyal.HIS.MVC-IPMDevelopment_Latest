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
    public class FreeDispenseRepo:IFreeDispenseRepo
    {
        private readonly IPHDBConnection _dBConnection;
        private readonly IErrorlog _errorlog;
        private readonly IConfiguration _configuration;
        public FreeDispenseRepo(IPHDBConnection dBConnection, IErrorlog errorlog, IConfiguration configuration)
        {
            _dBConnection = dBConnection;
            _errorlog = errorlog;
            _configuration = configuration;
        }
        public List<FreeGroup> GetDefaultGroups()
        {
            List<FreeGroup> list = new List<FreeGroup>();
            try
            {
                string spName = "GetAllFreeGroup";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    list = db.Query<FreeGroup>(spName, null, commandType: CommandType.StoredProcedure).AsList<FreeGroup>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<DrugFreeSearch> GetFreeDrugSearchByFreeText(string SearchTearm, long HospitalID, string StoreName)
        {
            List<DrugFreeSearch> lstResult = new List<DrugFreeSearch>();
            try
            {
                string spName = "GetFreeDrugSearchByFreeText";
                var param = new DynamicParameters();
                param.Add("@PH_CUR_DRUGBRANDNAME", SearchTearm);
                param.Add("@PH_CUR_STOCK_STORENAME", StoreName);
                param.Add("@HospitalID", HospitalID);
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
        public List<BillHeader> GetLast100FreeBillHeader(string StoreName, long HospitalId,long ClinicID)
        {
            List<BillHeader> lstResult = new List<BillHeader>();
            try
            {
                string spName = "GetLast100FreeBillHeader";
                var param = new DynamicParameters();
                param.Add("@StoreName", StoreName);
                param.Add("@HospitalId", HospitalId);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<BillHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<BillHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<BillHeader> GetFreeCashBillHeaderByBillNo(long BillNumber)
        {
            List<BillHeader> lstResult = new List<BillHeader>();
            try
            {
                string spName = "GetFreeCashBillHeaderByBillNo";
                var param = new DynamicParameters();
                param.Add("@PH_CSH_BILLNO", BillNumber);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<BillHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<BillHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<BillHeader> GetFreeCashBillBySearch(string Search)
        {
            List<BillHeader> lstResult = new List<BillHeader>();
            try
            {
                string spName = "GetFreeCashBillBySearch";
                var param = new DynamicParameters();
                param.Add("@SearchTeram", Search);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<BillHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<BillHeader>();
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
