using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using BizLayer.Domain;
using BizLayer.Interface;
using BizLayer.Utilities;
using Dapper;
using Microsoft.Extensions.Configuration;

namespace BizLayer.Repo
{
    public class HISAccountPostingRepo : IHISAccountPostingRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IHISDBconnection _hISDBconnection;
        private readonly IConfiguration _configuration;
        private readonly IErrorlog _errorlog;
        public HISAccountPostingRepo(IDBConnection dBConnection, IHISDBconnection hISDBconnection, IConfiguration configuration, IErrorlog errorlog)
        {
            _dBConnection = dBConnection;
            _hISDBconnection = hISDBconnection;
            _configuration = configuration;
            _errorlog = errorlog;
        }
        public List<OPAccountPosting> GetOPAccountPostingByDate(string StartDate, string EndDate, long HospitalID)
        {
            List<OPAccountPosting> lstResult = new List<OPAccountPosting>();
            try
            {
                string spName = "GetOPAccountPostingByDate";
                var param = new DynamicParameters();
                param.Add("@StartDate", StartDate);
                param.Add("@EndDate", EndDate);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<OPAccountPosting>(spName, param, commandType: CommandType.StoredProcedure).AsList<OPAccountPosting>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<IPAccountPosting> GetIPAccountPostingByDate(string StartDate, string EndDate, long HospitalID, long UserID)
        {
            List<IPAccountPosting> lstResult = new();
            try
            {
                string spName = "GetIPAccountPostingByDate";
                if (UserID > 0)
                    spName = "GetIPAccountPostingByUserID";
                var param = new DynamicParameters();
                param.Add("@StartDate", StartDate);
                param.Add("@EndDate", EndDate);
                param.Add("@HospitalID", HospitalID);
                if (UserID > 0)
                    param.Add("@UserID", UserID);

                using IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr"));
                lstResult = db.Query<IPAccountPosting>(spName, param, commandType: CommandType.StoredProcedure).AsList<IPAccountPosting>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<IPCollectionInfo> GetIPFinalBillCollectionByHospital(string StartDate, string EndDate, long HospitalID,int UserID)
        {
            List<IPCollectionInfo> lstResult = new List<IPCollectionInfo>();
            try
            {
                string spName = "GetIPFinalBillCollectionByHospital";
                var param = new DynamicParameters();
                param.Add("@StartDate", StartDate);
                param.Add("@EndDate", EndDate);
                param.Add("@HospitalID", HospitalID);
                param.Add("@UserID", UserID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<IPCollectionInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<IPCollectionInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<IPAdvanceCollectionInfo> GetAdvanceCollectionByHospitalAndUser(string StartDate, string EndDate, long HospitalID, int UserID)
        {
            List<IPAdvanceCollectionInfo> lstResult = new List<IPAdvanceCollectionInfo>();
            try
            {
                string spName = "GetAdvanceCollectionByHospitalAndUser";
                var param = new DynamicParameters();
                param.Add("@StartDate", StartDate);
                param.Add("@EndDate", EndDate);
                param.Add("@HospitalID", HospitalID);
                param.Add("@UserID", UserID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<IPAdvanceCollectionInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<IPAdvanceCollectionInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        
        public List<RefundCollectionInfo> GetIPRefundByHospitalAndUser(string StartDate, string EndDate, long HospitalID, int UserID)
        {
            List<RefundCollectionInfo> lstResult = new List<RefundCollectionInfo>();
            try
            {
                string spName = "GetIPRefundByHospitalAndUser";
                var param = new DynamicParameters();
                param.Add("@StartDate", StartDate);
                param.Add("@EndDate", EndDate);
                param.Add("@HospitalID", HospitalID);
                param.Add("@UserID", UserID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<RefundCollectionInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<RefundCollectionInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public List<DueHeader> GetIPDueByHospitalAndUser(string StartDate, string EndDate, long HospitalID, int UserID)
        {
            List<DueHeader> lstResult = new List<DueHeader>();
            try
            {
                string spName = "GetIPDueByHospitalAndUser";
                var param = new DynamicParameters();
                param.Add("@StartDate", StartDate);
                param.Add("@EndDate", EndDate);
                param.Add("@HospitalID", HospitalID);
                param.Add("@UserID", UserID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<DueHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<DueHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public string GetTallyXmlByName(string TempleateName, long HospitalID)
        {
            string XmlVal = "";
            try
            {
                string spName = "GetTallyXmlByName";
                var param = new DynamicParameters();
                param.Add("@TallyTemplateName", TempleateName);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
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
        public List<IPAccountPosting> GetIPAccountPostingByDateByClinicID(string StartDate, string EndDate, long HospitalID,long ClinicID, long UserID)
        {
            List<IPAccountPosting> lstResult = new List<IPAccountPosting>();
            try
            {
                string spName = "GetIPAccountPostingByDateByClinicID";
                if (UserID > 0)
                    spName = "GetIPAccountPostingByDateByUserID";
                var param = new DynamicParameters();
                param.Add("@StartDate", StartDate);
                param.Add("@EndDate", EndDate);
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
                if (UserID > 0)
                    param.Add("@UserID", UserID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<IPAccountPosting>(spName, param, commandType: CommandType.StoredProcedure).AsList<IPAccountPosting>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<IPCollectionInfo> GetIPFinalBillCollectionByClinicID(string StartDate, string EndDate, long HospitalID, int UserID, long ClinicID)
        {
            List<IPCollectionInfo> lstResult = new List<IPCollectionInfo>();
            try
            {
                string spName = "GetIPFinalBillCollectionByClinicID";
                var param = new DynamicParameters();
                param.Add("@StartDate", StartDate);
                param.Add("@EndDate", EndDate);
                param.Add("@HospitalID", HospitalID);
                param.Add("@UserID", UserID);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<IPCollectionInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<IPCollectionInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<IPAdvanceCollectionInfo> GetAdvanceCollectionByHospitalAndUserAndClinicID(string StartDate, string EndDate, long HospitalID, int UserID, long ClinicID)
        {
            List<IPAdvanceCollectionInfo> lstResult = new List<IPAdvanceCollectionInfo>();
            try
            {
                string spName = "GetAdvanceCollectionByHospitalAndUserAndClinicID";
                var param = new DynamicParameters();
                param.Add("@StartDate", StartDate);
                param.Add("@EndDate", EndDate);
                param.Add("@HospitalID", HospitalID);
                param.Add("@UserID", UserID);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<IPAdvanceCollectionInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<IPAdvanceCollectionInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<RefundCollectionInfo> GetIPRefundByHospitalAndUserAndClinicID(string StartDate, string EndDate, long HospitalID, int UserID, long ClinicID)
        {
            List<RefundCollectionInfo> lstResult = new List<RefundCollectionInfo>();
            try
            {
                string spName = "GetIPRefundByHospitalAndUserAndClinicID";
                var param = new DynamicParameters();
                param.Add("@StartDate", StartDate);
                param.Add("@EndDate", EndDate);
                param.Add("@HospitalID", HospitalID);
                param.Add("@UserID", UserID);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<RefundCollectionInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<RefundCollectionInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<DueHeader> GetIPDueByHospitalAndUserAndClinicID(string StartDate, string EndDate, long HospitalID, int UserID, long ClinicID)
        {
            List<DueHeader> lstResult = new List<DueHeader>();
            try
            {
                string spName = "GetIPDueByHospitalAndUserAndClinicID";
                var param = new DynamicParameters();
                param.Add("@StartDate", StartDate);
                param.Add("@EndDate", EndDate);
                param.Add("@HospitalID", HospitalID);
                param.Add("@UserID", UserID);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<DueHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<DueHeader>();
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
