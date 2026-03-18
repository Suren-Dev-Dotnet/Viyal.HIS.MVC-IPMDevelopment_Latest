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
using System.Globalization;

namespace PharmacyBizLayer.Repo
{
    public class AccountPostingRepo : IAccountPostingRepo
    {
        private readonly IPHDBConnection _dBConnection;
        private readonly IErrorlog _errorlog;
        private readonly IConfiguration _configuration;
        public AccountPostingRepo(IPHDBConnection dBConnection, IErrorlog errorlog, IConfiguration configuration)
        {
            _dBConnection = dBConnection;
            _errorlog = errorlog;
            _configuration = configuration;
        }
        public DataSet GetACcountPostingData(string Fromdate, string Todate, long HosspitalID)
        {
            DataSet ds = new DataSet();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    using (SqlCommand cmd = new SqlCommand("GetAllAccountDetails", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@Fromdate", SqlDbType.NVarChar).Value = Fromdate;
                        cmd.Parameters.Add("@Todate", SqlDbType.NVarChar).Value = Todate;
                        cmd.Parameters.Add("@HospitalID", SqlDbType.BigInt).Value = HosspitalID;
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
        public string GetPharmacyTallyXml()
        {
            string XmlVal = "";
            try
            {
                string spName = "GetPharmacyTallyXml";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, null, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        XmlVal = retValue.ToString();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return XmlVal;
        }
        public long GetCheckAmountByDate(string StartDate, string EndDate, string StoreName,long ClinicID)
        {
            long Result = 0;
            string spName = "GetCheckAmountByDate";
            var param = new DynamicParameters();
            param.Add("@StartDate", StartDate);
            param.Add("@EndDate", EndDate);
            param.Add("@StoreName", StoreName);
            param.Add("@ClinicID", ClinicID);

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
        public string GetXmlByTempleteName(string TempleateName)
        {
            string XmlVal = "";
            try
            {
                string spName = "GetXmlByTempleteName";
                var param = new DynamicParameters();
                param.Add("@TallyTemplateName", TempleateName);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        XmlVal = retValue.ToString();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return XmlVal;
        }
        public List<AccountPosting> GetAllKariKalAccountDetails(string StartDate, string EndDate, long HospitalID)
        {
            List<AccountPosting> lstResult = new List<AccountPosting>();
            try
            {
                string spName = "GetAllKariKalAccountDetails";
                var param = new DynamicParameters();
                param.Add("@Fromdate", StartDate);
                param.Add("@Todate", EndDate);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<AccountPosting>(spName, param, commandType: CommandType.StoredProcedure).AsList<AccountPosting>();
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
