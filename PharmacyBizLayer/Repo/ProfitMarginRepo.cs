using BizLayer.Interface;
using BizLayer.Utilities;
using Dapper;
using Microsoft.Extensions.Configuration;
using PharmacyBizLayer.Domain;
using PharmacyBizLayer.Interface;
using System.Data;
using System.Data.SqlClient;

namespace PharmacyBizLayer.Repo
{
    public class ProfitMarginRepo : IProfitMarginRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IErrorlog _errorlog;
        private readonly IPHDBConnection _IdBConnection;
        private readonly IConfiguration _configuration;
        public ProfitMarginRepo(IPHDBConnection idBConnection, IDBConnection dBConnection, IErrorlog errorlog, IConfiguration configuration)
        {
            _IdBConnection = idBConnection;
            _dBConnection = dBConnection;
            _errorlog = errorlog;
            _configuration = configuration;
        }

        public List<ProfitMargin> GetProfitMarginDetails(ProfitMarginModel profitMarginModel, long Hospitalid)
        {
            List<ProfitMargin> lstResult = new List<ProfitMargin>();
            try
            {
                string spName = "GetProfitMarginDetails";
                var param = new DynamicParameters();
                param.Add("@ClientID", profitMarginModel.ClientID);
                param.Add("@HospitalID", Hospitalid);
                param.Add("@fromdate", profitMarginModel.FromDate);
                param.Add("@todate", profitMarginModel.ToDate);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<ProfitMargin>(spName, param,
                   commandType: CommandType.StoredProcedure).AsList<ProfitMargin>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public List<ProfitMargin> GetProfitMarginDetailsBySearch(ProfitMarginModel profitMarginModel, long Hospitalid,long ClinicID)
        {
            List<ProfitMargin> lstResult = new List<ProfitMargin>();
            try
            {
                string spName = "GetProfitMarginDetailsBySearch";
                var param = new DynamicParameters();
                param.Add("@HospitalID", Hospitalid);
                param.Add("@ClientID", profitMarginModel.ClientID);
                param.Add("@WarehouseID", profitMarginModel.WarehouseID);
                param.Add("@fromdate", profitMarginModel.FromDate);
                param.Add("@todate", profitMarginModel.ToDate);
                param.Add("@Drugname", profitMarginModel.Drugname);
                param.Add("@Top", profitMarginModel.Top);
                param.Add("@ClinicID", ClinicID);
                

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<ProfitMargin>(spName, param,
                   commandType: CommandType.StoredProcedure).AsList<ProfitMargin>();
                }
            }

            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public List<ProfitMargin> GetWarehouseNameProfitMargin(long HospitalId, int ClientID)
        {
            List<ProfitMargin> lstResult = new List<ProfitMargin>();
            try
            {
                string spName = "GetWarehouseNameProfitMargin";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);
                param.Add("@ClientID", ClientID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<ProfitMargin>(spName, param,
                   commandType: CommandType.StoredProcedure).AsList<ProfitMargin>();
                }
            }

            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<ProfitMargin> GetProfitMarginDetailsTotalLine(ProfitMarginModel profitMarginModel, long Hospitalid, string Type)
        {
            List<ProfitMargin> lstResult = new List<ProfitMargin>();
            try
            {
                string spName = "GetProfitMarginDetailsTotalLine";
                var param = new DynamicParameters();
                param.Add("@HospitalID", Hospitalid);
                param.Add("@ClientID", profitMarginModel.ClientID);
                param.Add("@WarehouseID", profitMarginModel.WarehouseID);
                param.Add("@fromdate", profitMarginModel.FromDate);
                param.Add("@todate", profitMarginModel.ToDate);
                param.Add("@Drugname", profitMarginModel.Drugname);
                param.Add("@Top", profitMarginModel.Top);
                param.Add("@Type", Type);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<ProfitMargin>(spName, param,
                   commandType: CommandType.StoredProcedure).AsList<ProfitMargin>();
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
