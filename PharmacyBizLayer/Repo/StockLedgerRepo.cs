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
    public class StockLedgerRepo:IStockLedgerRepo
    {
        private readonly IPHDBConnection _dBConnection;
        private readonly IErrorlog _errorlog;
        private readonly IConfiguration _configuration;
        public StockLedgerRepo(IPHDBConnection dBConnection, IErrorlog errorlog, IConfiguration configuration)
        {
            _dBConnection = dBConnection;
            _errorlog = errorlog;
            _configuration = configuration;
        }
        public List<DrugInfo> GetBatchno(string Drugname, string StoreName, string UOM, string ItemShortCode,long HospitalID)
        {
            List<DrugInfo> lstResult = new List<DrugInfo>();
            try
            {
                string spName = "DrugInfoByBrandName";
                var param = new DynamicParameters();
                param.Add("@PH_CUR_DRUGBRANDNAME", Drugname);
                param.Add("@PH_CUR_STOCK_STORENAME", StoreName);
                param.Add("@PH_CUR_STOCKUOM", UOM);
                param.Add("@PH_ItemCatShortCode", ItemShortCode);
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
        public DataTable getAllDcStockLedgerDetails(string BatchNumber, string FromDate, string ToDate)
        {
            DataTable dtResult = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {

                    con.Open();
                    string SpName = "getAllDcStockLedgerDetails";
                    SqlCommand command = new SqlCommand(SpName, con);
                    command.Parameters.Add("@FromDate", SqlDbType.NVarChar).Value = FromDate;
                    command.Parameters.Add("@ToDate", SqlDbType.NVarChar).Value = FromDate;
                    command.Parameters.Add("@PH_DCDTL_DRUGBATCHNO", SqlDbType.NVarChar).Value = BatchNumber;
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
        public DataTable getOpRetStockLedgerDetails(string BatchNumber, string FromDate, string ToDate)
        {
            DataTable dtResult = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {

                    con.Open();
                    string SpName = "getOpRetStockLedgerDetails";
                    SqlCommand command = new SqlCommand(SpName, con);
                    command.Parameters.Add("@FromDate", SqlDbType.NVarChar).Value = FromDate;
                    command.Parameters.Add("@ToDate", SqlDbType.NVarChar).Value = FromDate;
                    command.Parameters.Add("@PH_RETDTL_DRUGBATCHNO", SqlDbType.NVarChar).Value = BatchNumber;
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
        public DataSet getAllOPStockLedgerDetails(string BatchNumber, string FromDate, string ToDate)
        {
            DataSet ds = new DataSet();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    using (SqlCommand cmd = new SqlCommand("getAllOPStockLedgerDetails", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@Fromdate", SqlDbType.NVarChar).Value = FromDate;
                        cmd.Parameters.Add("@Todate", SqlDbType.NVarChar).Value = ToDate;
                        cmd.Parameters.Add("@PH_CSHDTL_DRUGBATCHNO", SqlDbType.NVarChar).Value = BatchNumber;
                        con.Open();
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(ds);
                        ds.Tables[0].TableName = "Receipt";
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return ds;
        }
        public DataTable OPStockLedgerSumByBatchNum(string BatchNumber, string FromDate, string ToDate)
        {
            DataTable dtResult = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {

                    con.Open();
                    string SpName = "OPStockLedgerSumByBatchNum";
                    SqlCommand command = new SqlCommand(SpName, con);
                    command.Parameters.Add("@FromDate", SqlDbType.NVarChar).Value = FromDate;
                    command.Parameters.Add("@ToDate", SqlDbType.NVarChar).Value = FromDate;
                    command.Parameters.Add("@PH_CSHDTL_DRUGBATCHNO", SqlDbType.NVarChar).Value = BatchNumber;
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
        public DataTable getOpRetStockSum(string BatchNumber, string FromDate, string ToDate)
        {
            DataTable dtResult = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {

                    con.Open();
                    string SpName = "getOpRetStockSum";
                    SqlCommand command = new SqlCommand(SpName, con);
                    command.Parameters.Add("@FromDate", SqlDbType.NVarChar).Value = FromDate;
                    command.Parameters.Add("@ToDate", SqlDbType.NVarChar).Value = FromDate;
                    command.Parameters.Add("@PH_CSHDTL_DRUGBATCHNO", SqlDbType.NVarChar).Value = BatchNumber;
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
        public DataTable getAllDCSum(string BatchNumber, string FromDate, string ToDate)
        {
            DataTable dtResult = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {

                    con.Open();
                    string SpName = "getAllDCSum";
                    SqlCommand command = new SqlCommand(SpName, con);
                    command.Parameters.Add("@FromDate", SqlDbType.NVarChar).Value = FromDate;
                    command.Parameters.Add("@ToDate", SqlDbType.NVarChar).Value = FromDate;
                    command.Parameters.Add("@PH_CSHDTL_DRUGBATCHNO", SqlDbType.NVarChar).Value = BatchNumber;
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
        public DataTable getTransferDeatilsbyBatchNumber(string BatchNumber, string FromDate, string ToDate)
        {
            DataTable dtResult = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {

                    con.Open();
                    string SpName = "getTransferDeatilsbyBatchNumber";
                    SqlCommand command = new SqlCommand(SpName, con);
                    command.Parameters.Add("@FromDate", SqlDbType.NVarChar).Value = FromDate;
                    command.Parameters.Add("@ToDate", SqlDbType.NVarChar).Value = FromDate;
                    command.Parameters.Add("@PH_CSHDTL_DRUGBATCHNO", SqlDbType.NVarChar).Value = BatchNumber;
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
    }
}
