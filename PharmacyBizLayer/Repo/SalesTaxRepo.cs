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
    public class SalesTaxRepo:ISalesTaxRepo
    {
        private readonly IPHDBConnection _dBConnection;
        private readonly IErrorlog _errorlog;
        private readonly IConfiguration _configuration;
        public SalesTaxRepo(IPHDBConnection dBConnection, IErrorlog errorlog, IConfiguration configuration)
        {
            _dBConnection = dBConnection;
            _errorlog = errorlog;
            _configuration = configuration;
        }
        public DataTable getDatewiseCollectedAmountSalesTax(string StartDate, string EndDate, long HospitalID)
        {
            DataTable dtResult = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                   
                    con.Open();
                    string SpName = "GetSalesCollection";
                    SqlCommand command = new SqlCommand(SpName, con);
                    command.Parameters.Add("@StartDate", SqlDbType.NVarChar).Value = StartDate;
                    command.Parameters.Add("@EndDate", SqlDbType.NVarChar).Value = EndDate;
                    command.Parameters.Add("@HospitalID", SqlDbType.BigInt).Value = HospitalID;
                    command.CommandType = CommandType.StoredProcedure;
                    SqlDataReader dr = command.ExecuteReader();
                    dtResult.Load(dr);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return dtResult;
        }
        public DataTable getReturnAmountSalesTax(string StartDate, string EndDate, long HospitalID)
        {
            DataTable dtResult = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {

                    con.Open();
                    string SpName = "GetReturnAmountSalesTax";
                    SqlCommand command = new SqlCommand(SpName, con);
                    command.Parameters.Add("@StartDate", SqlDbType.NVarChar).Value = StartDate;
                    command.Parameters.Add("@EndDate", SqlDbType.NVarChar).Value = EndDate;
                    command.Parameters.Add("@HospitalID", SqlDbType.BigInt).Value = HospitalID;
                    command.CommandType = CommandType.StoredProcedure;
                    SqlDataReader dr = command.ExecuteReader();
                    dtResult.Load(dr);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return dtResult;
        }
        public DataTable getGroupofCollectAmount(string StartDate, string EndDate, long HospitalID)
        {
            DataTable dtResult = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {

                    con.Open();
                    string SpName = "GetGroupofCollectAmount";
                    SqlCommand command = new SqlCommand(SpName, con);
                    command.Parameters.Add("@StartDate", SqlDbType.NVarChar).Value = StartDate;
                    command.Parameters.Add("@EndDate", SqlDbType.NVarChar).Value = EndDate;
                    command.Parameters.Add("@HospitalID", SqlDbType.BigInt).Value = HospitalID;
                    command.CommandType = CommandType.StoredProcedure;
                    SqlDataReader dr = command.ExecuteReader();
                    dtResult.Load(dr);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return dtResult;
        }
        public DataTable getGroupofReturnCollectAmount(string StartDate, string EndDate, long HospitalID)
        {
            DataTable dtResult = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {

                    con.Open();
                    string SpName = "GetGroupofReturnCollectAmount";
                    SqlCommand command = new SqlCommand(SpName, con);
                    command.Parameters.Add("@StartDate", SqlDbType.NVarChar).Value = StartDate;
                    command.Parameters.Add("@EndDate", SqlDbType.NVarChar).Value = EndDate;
                    command.Parameters.Add("@HospitalID", SqlDbType.BigInt).Value = HospitalID;
                    command.CommandType = CommandType.StoredProcedure;
                    SqlDataReader dr = command.ExecuteReader();
                    dtResult.Load(dr);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return dtResult;
        }
        public List<SalesTaxInfo> GetSalesTaxByDate(string StartDt, string EndDt, long HospitalID)
        {
            List<SalesTaxInfo> lstResult = new List<SalesTaxInfo>();
            try
            {
                string spName = "GetSalesTaxByDate";
                var param = new DynamicParameters();
                param.Add("@StartDate", StartDt);
                param.Add("@EndDate", EndDt);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<SalesTaxInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<SalesTaxInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<SalesTaxInfo> GetNewSalesTaxByDate(string StartDt, string EndDt, long HospitalID)
        {
            List<SalesTaxInfo> lstResult = new List<SalesTaxInfo>();
            try
            {
                string spName = "GetNewSalesTaxByDate";
                var param = new DynamicParameters();
                param.Add("@StartDate", StartDt);
                param.Add("@EndDate", EndDt);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<SalesTaxInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<SalesTaxInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<SalesTaxInfo> GetReturnSalesTaxByDate(string StartDt, string EndDt, long HospitalID)
        {
            List<SalesTaxInfo> lstResult = new List<SalesTaxInfo>();
            try
            {
                string spName = "GetReturnSalesTaxByDate";
                var param = new DynamicParameters();
                param.Add("@StartDate", StartDt);
                param.Add("@EndDate", EndDt);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<SalesTaxInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<SalesTaxInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<SalesTaxInfo> GetSalesTaxByConsolidate(string StartDt, string EndDt, long HospitalID)
        {
            List<SalesTaxInfo> lstResult = new List<SalesTaxInfo>();
            try
            {
                string spName = "GetSalesTaxByConsolidate";
                var param = new DynamicParameters();
                param.Add("@StartDate", StartDt);
                param.Add("@EndDate", EndDt);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<SalesTaxInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<SalesTaxInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<SalesTaxInfo> GetNewSalesTaxByConsolidate(string StartDt, string EndDt, long HospitalID)
        {
            List<SalesTaxInfo> lstResult = new List<SalesTaxInfo>();
            try
            {
                string spName = "GetNewSalesTaxByConsolidate";
                var param = new DynamicParameters();
                param.Add("@StartDate", StartDt);
                param.Add("@EndDate", EndDt);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<SalesTaxInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<SalesTaxInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<HsnCodeReportInfo> GetSalesTaxByHSNCode(string StartDt, string EndDt, long HospitalID, string StoreName)
        {
            List<HsnCodeReportInfo> lstResult = new List<HsnCodeReportInfo>();
            try
            {
                if(StoreName == null || StoreName == "--Select--")
                {
                    StoreName = "";
                }
                string spName = "GetSalesTaxByHSNCode";
                var param = new DynamicParameters();
                param.Add("@FromDate", StartDt);
                param.Add("@ToDate", EndDt);
                param.Add("@StoreName", StoreName);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<HsnCodeReportInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<HsnCodeReportInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<HsnCodeReportInfo> GetRetrunSalesByHsnCode(string StartDt, string EndDt, long HospitalID , string StoreName)
        {
            List<HsnCodeReportInfo> lstResult = new List<HsnCodeReportInfo>();
            try
            {
                string spName = "GetRetrunSalesByHsnCode";
                var param = new DynamicParameters();
                param.Add("@FromDate", StartDt);
                param.Add("@ToDate", EndDt);
                param.Add("@StoreName", StoreName);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<HsnCodeReportInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<HsnCodeReportInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<SalesTaxImportInfo> GetSalesTaxXmlImport(string StartDt, string EndDt, long HospitalID)
        {
            List<SalesTaxImportInfo> lstResult = new List<SalesTaxImportInfo>();
            try
            {
                string spName = "GetSalesTaxXmlImport";
                var param = new DynamicParameters();
                param.Add("@FromDate", StartDt);
                param.Add("@ToDate", EndDt);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<SalesTaxImportInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<SalesTaxImportInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<SalesTaxImportInfo> GetRetrunSalesTaxXmlImport(string StartDt, string EndDt, long HospitalID)
        {
            List<SalesTaxImportInfo> lstResult = new List<SalesTaxImportInfo>();
            try
            {
                string spName = "GetRetrunSalesTaxXmlImport";
                var param = new DynamicParameters();
                param.Add("@FromDate", StartDt);
                param.Add("@ToDate", EndDt);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<SalesTaxImportInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<SalesTaxImportInfo>();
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
