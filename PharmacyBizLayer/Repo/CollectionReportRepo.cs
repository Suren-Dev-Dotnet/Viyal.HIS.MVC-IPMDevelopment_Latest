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
using Dapper;

namespace PharmacyBizLayer.Repo
{
    public class CollectionReportRepo : ICollectionReportRepo
    {
        private readonly IErrorlog _errorlog;
        private readonly IPHDBConnection _IdBConnection;
        private readonly IConfiguration _configuration;
        public CollectionReportRepo(IPHDBConnection idBConnection, IErrorlog errorlog, IConfiguration configuration)
        {
            _IdBConnection = idBConnection;
            _errorlog = errorlog;
            _configuration = configuration;
        }
        public List<CollectionReport> GetCollectionReportDetails(string FromDateTime, string ToDateTime, string Pharmacy)
        {

            List<CollectionReport> lstResult = new List<CollectionReport>();
            string ProcessKey = "";
            if (Pharmacy == "All")
            {
                ProcessKey = "All";
            }
            else
            {
                string Pharma = Pharmacy.Substring(0, 2);
                ProcessKey = "PHBYS" + Pharma;
            }
          
            try
            {

                string spName = "GetCollectionDetailsByDate";
                var param = new DynamicParameters();
                param.Add("@PH_FROMDATE", FromDateTime);
                param.Add("@PH_TODATE", ToDateTime);
                param.Add("@PH_CSH_PROCESSKEY", ProcessKey);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<CollectionReport>(spName, param,
                    commandType: CommandType.StoredProcedure).AsList<CollectionReport>();
                }
                
            }
            catch(Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;

        }

        public List<CollectionReport> GetClientAddress()
        {
            List<CollectionReport> lstresult = new  List<CollectionReport>();
            try
            {
                string spName = "GetClientAddress";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstresult = db.Query<CollectionReport>(spName, null,
                           commandType: CommandType.StoredProcedure).AsList<CollectionReport>();
                }
            }
            catch(Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstresult;


        }

        public DataTable GetCollectionReportbyIP(string StartDate, string EndDate)
        {
            DataTable dtResult = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {

                    con.Open();
                    string SpName = "GetCollectionReportbyIP";
                    SqlCommand command = new SqlCommand(SpName, con);
                    command.Parameters.Add("@StartDate", SqlDbType.NVarChar).Value = StartDate;
                    command.Parameters.Add("@EndDate", SqlDbType.NVarChar).Value = EndDate;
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
        public DataTable GetCollectionReportbyCashandOP(string StartDate, string EndDate)
        {
            DataTable dtResult = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {

                    con.Open();
                    string SpName = "GetCollectionReportbyCashandOP";
                    SqlCommand command = new SqlCommand(SpName, con);
                    command.Parameters.Add("@StartDate", SqlDbType.NVarChar).Value = StartDate;
                    command.Parameters.Add("@EndDate", SqlDbType.NVarChar).Value = EndDate;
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
        public DataTable GetCollectionReportbyOPandIP(string StartDate, string EndDate,string StoreName,long HospitalID,long ClinicID)
        {
            DataTable dtResult = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    con.Open();
                    string SpName = "GetCollectionReportbyOPandIP";
                    SqlCommand command = new SqlCommand(SpName, con);
                    command.Parameters.Add("@StartDate", SqlDbType.NVarChar).Value = StartDate;
                    command.Parameters.Add("@EndDate", SqlDbType.NVarChar).Value = EndDate;
                    command.Parameters.Add("@StoreName", SqlDbType.NVarChar).Value = StoreName;
                    command.Parameters.Add("@HospitalID", SqlDbType.BigInt).Value = HospitalID;
                    command.Parameters.Add("@ClinicID", SqlDbType.BigInt).Value = ClinicID;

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
        public DataTable getFreegroup(long HospitalID)
        {
            DataTable dtResult = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {

                    con.Open();
                    string SpName = "getFreegroup";
                    SqlCommand command = new SqlCommand(SpName, con);
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("@HospitalID", SqlDbType.BigInt).Value = HospitalID;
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
        public DataTable GetFreeCollectionReportbyCashandIP(string StartDate, string EndDate, string FreeType, long HospitalID)
        {
            DataTable dtResult = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {

                    con.Open();
                    string SpName = "GetFreeCollectionReportbyCashandIP";
                    SqlCommand command = new SqlCommand(SpName, con);
                    command.Parameters.Add("@StartDate", SqlDbType.NVarChar).Value = StartDate;
                    command.Parameters.Add("@EndDate", SqlDbType.NVarChar).Value = EndDate;
                    command.Parameters.Add("@FreeType", SqlDbType.NVarChar).Value = FreeType;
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
        public DataTable GetFreeCollectionReportbyCashandIPwithallfree(string StartDate, string EndDate, long HospitalID)
        {
            DataTable dtResult = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {

                    con.Open();
                    string SpName = "GetFreeCollectionReportbyCashandIPwithallfree";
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
        public DataTable GetFreeCollectionReportbyCashandOP(string StartDate, string EndDate, string FreeType, long HospitalID)
        {
            DataTable dtResult = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {

                    con.Open();
                    string SpName = "GetFreeCollectionReportbyCashandOP";
                    SqlCommand command = new SqlCommand(SpName, con);
                    command.Parameters.Add("@StartDate", SqlDbType.NVarChar).Value = StartDate;
                    command.Parameters.Add("@EndDate", SqlDbType.NVarChar).Value = EndDate;
                    command.Parameters.Add("@FreeType", SqlDbType.NVarChar).Value = FreeType;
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
        public DataTable GetFreeCollectionReportbyCashandOPwithallfree(string StartDate, string EndDate, long HospitalID)
        {
            DataTable dtResult = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {

                    con.Open();
                    string SpName = "GetFreeCollectionReportbyCashandOPwithallfree";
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
        public DataTable GetFreeCollectionReportbyIPandOP(string StartDate, string EndDate, string FreeType, long HospitalID)
        {
            DataTable dtResult = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {

                    con.Open();
                    string SpName = "GetFreeCollectionReportbyIPandOP";
                    SqlCommand command = new SqlCommand(SpName, con);
                    command.Parameters.Add("@StartDate", SqlDbType.NVarChar).Value = StartDate;
                    command.Parameters.Add("@EndDate", SqlDbType.NVarChar).Value = EndDate;
                    command.Parameters.Add("@FreeType", SqlDbType.NVarChar).Value = FreeType;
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
        public DataTable GetFreeCollectionReportbyIPandOPwithallfree(string StartDate, string EndDate, long HospitalID)
        {
            DataTable dtResult = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {

                    con.Open();
                    string SpName = "GetFreeCollectionReportbyIPandOPwithallfree";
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
        public DataTable GetCollectionReturnReportbyIP(string StartDate, string EndDate, long HospitalID)
        {
            DataTable dtResult = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {

                    con.Open();
                    string SpName = "GetCollectionReturnReportbyIP";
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
        public DataTable GetCollectionReturnReportbyCashandOP(string StartDate, string EndDate, long HospitalID)
        {
            DataTable dtResult = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {

                    con.Open();
                    string SpName = "GetCollectionReturnReportbyCashandOP";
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
        public DataTable GetCollectionReturnReportbyIPandOP(string StartDate, string EndDate, long HospitalID)
        {
            DataTable dtResult = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {

                    con.Open();
                    string SpName = "GetCollectionReturnReportbyIPandOP";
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
        public List<CashBillHeaderInfo> GetCollectionReportbyDate(string FromDate, string ToDate,string StoreName,long HospitalID,long ClinicID)
        {
            List<CashBillHeaderInfo> lstResult = new List<CashBillHeaderInfo>();
            try
            {
                string SpName = "GetCollectionReportbyOPandIP";
                var param = new DynamicParameters();
                param.Add("@StartDate", FromDate);
                param.Add("@EndDate", ToDate);
                param.Add("@StoreName", StoreName);
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<CashBillHeaderInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<CashBillHeaderInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<SalesInfo> GetCollectionReturnReportbyDate(string FromDate, string ToDate,long HospitalID,long ClinicID)
        {
            List<SalesInfo> lstResult = new List<SalesInfo>();
            try
            {
                string SpName = "GetCollectionReturnReportbyIPandOP";
                var param = new DynamicParameters();
                param.Add("@StartDate", FromDate);
                param.Add("@EndDate", ToDate);
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<SalesInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<SalesInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<SalesInfo> GetCollectionReturnReportbyStoreName(string FromDate, string ToDate, long HospitalID, string StoreName)
        {
            List<SalesInfo> lstResult = new List<SalesInfo>();
            try
            {
                string SpName = "GetCollectionReturnReportbyStoreName";
                var param = new DynamicParameters();
                param.Add("@StartDate", FromDate);
                param.Add("@EndDate", ToDate);
                param.Add("@HospitalID", HospitalID);
                param.Add("@StoreName", StoreName);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<SalesInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<SalesInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<CollectionSummary> GetSummaryCollectionByDate(string FromDate, string ToDate, long HospitalID, string StoreName,long ClinicID)
        {
            List<CollectionSummary> lstResult = new List<CollectionSummary>();
            try
            {
                string SpName = "GetSummaryCollectionByDate";
                var param = new DynamicParameters();
                param.Add("@StartDate", FromDate);
                param.Add("@EndDate", ToDate);
                param.Add("@HospitalID", HospitalID);
                param.Add("@StoreName", StoreName);
                param.Add("@ClinicID", ClinicID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<CollectionSummary>(SpName, param, commandType: CommandType.StoredProcedure).AsList<CollectionSummary>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<CollectionSummary> GetReturnSummaryByDate(string FromDate, string ToDate, long HospitalID, string StoreName, long ClinicID)
        {
            List<CollectionSummary> lstResult = new List<CollectionSummary>();
            try
            {
                string SpName = "GetReturnSummaryByDate";
                var param = new DynamicParameters();
                param.Add("@StartDate", FromDate);
                param.Add("@EndDate", ToDate);
                param.Add("@HospitalID", HospitalID);
                param.Add("@StoreName", StoreName);
                param.Add("@ClinicID", ClinicID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<CollectionSummary>(SpName, param, commandType: CommandType.StoredProcedure).AsList<CollectionSummary>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<CollectionSummary> GetDueCollectionSummaryByDate(string FromDate, string ToDate, long HospitalID, string StoreName,long ClinicID)
        {
            List<CollectionSummary> lstResult = new List<CollectionSummary>();
            try
            {
                string SpName = "GetDueCollectionSummaryByDate";
                var param = new DynamicParameters();
                param.Add("@StartDate", FromDate);
                param.Add("@EndDate", ToDate);
                param.Add("@HospitalID", HospitalID);
                param.Add("@StoreName", StoreName);
                param.Add("@ClinicID", ClinicID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<CollectionSummary>(SpName, param, commandType: CommandType.StoredProcedure).AsList<CollectionSummary>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<PaymentModeSummary> GetSummaryPaymentModeByDate(string FromDate, string ToDate, long HospitalID, string StoreName,long ClinicID)
        {
            List<PaymentModeSummary> lstResult = new List<PaymentModeSummary>();
            try
            {
                string SpName = "GetSummaryPaymentModeByDate";
                var param = new DynamicParameters();
                param.Add("@StartDate", FromDate);
                param.Add("@EndDate", ToDate);
                param.Add("@HospitalID", HospitalID);
                param.Add("@StoreName", StoreName);
                param.Add("@ClinicID", ClinicID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<PaymentModeSummary>(SpName, param, commandType: CommandType.StoredProcedure).AsList<PaymentModeSummary>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<CashBillHeaderInfo> GetFreeCollectionbyOPandIP(string FromDate, string ToDate, string StoreName, long HospitalID)
        {
            List<CashBillHeaderInfo> lstResult = new List<CashBillHeaderInfo>();
            try
            {
                string SpName = "GetFreeCollectionbyOPandIP";
                var param = new DynamicParameters();
                param.Add("@StartDate", FromDate);
                param.Add("@EndDate", ToDate);
                param.Add("@StoreName", StoreName);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<CashBillHeaderInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<CashBillHeaderInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<FreeSummaryInfo> GetFreeSummaryReportByDate(string FromDate, string ToDate, string StoreName, long HospitalID,long ClinicID)
        {
            List<FreeSummaryInfo> lstResult = new List<FreeSummaryInfo>();
            try
            {
                string SpName = "GetFreeSummaryReportByDate";
                var param = new DynamicParameters();
                param.Add("@StartDate", FromDate);
                param.Add("@EndDate", ToDate);
                param.Add("@StoreName", StoreName);
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<FreeSummaryInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<FreeSummaryInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<FreeSummaryInfo> GetFreeSummaryByGroupByDate(string FromDate, string ToDate, string StoreName, long HospitalID)
        {
            List<FreeSummaryInfo> lstResult = new List<FreeSummaryInfo>();
            try
            {
                string SpName = "GetFreeSummaryByGroupByDate";
                var param = new DynamicParameters();
                param.Add("@StartDate", FromDate);
                param.Add("@EndDate", ToDate);
                param.Add("@StoreName", StoreName);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<FreeSummaryInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<FreeSummaryInfo>();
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
