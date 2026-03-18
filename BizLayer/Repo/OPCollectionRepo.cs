using BizLayer.Domain;
using BizLayer.Interface;
using BizLayer.Utilities;
using Dapper;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Xml.Linq;


namespace BizLayer.Repo
{
    public class OPCollectionRepo : IOPCollectionRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IHISDBconnection _hISDBconnection;
        private readonly IConfiguration _configuration;
        private readonly IErrorlog _errorlog;
        public OPCollectionRepo(IDBConnection dBConnection, IHISDBconnection hISDBconnection, IConfiguration configuration, IErrorlog errorlog)
        {
            _dBConnection = dBConnection;
            _hISDBconnection = hISDBconnection;
            _configuration = configuration;
            _errorlog = errorlog;
        }
        public DataTable Get_AllPatient_CollectionReport(string StartDate, string EndDate, long HospitalID, string PatientType, string User,long ClinicID)
        {
            DataTable dtResult = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    con.Open();
                   
                    string SpName = "GetAllPatientCollectionReport";
                    if (ClinicID > 0)
                        SpName = "GetAllPatientCollectionReportByClinicID";
                    SqlCommand command = new SqlCommand(SpName, con);
                    command.Parameters.Add("@StartDate", SqlDbType.NVarChar).Value = StartDate;
                    command.Parameters.Add("@EndDate", SqlDbType.NVarChar).Value = EndDate;
                    command.Parameters.Add("@HospitalID", SqlDbType.BigInt).Value = HospitalID;
                    command.Parameters.Add("@Type", SqlDbType.NVarChar).Value = PatientType;
                    command.Parameters.Add("@User", SqlDbType.NVarChar).Value = User;
                    if(ClinicID>0)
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
        public DataTable Get_AllPatient_DueCollectionReport(string StartDate, string EndDate, long HospitalID, string PatientType, string User, long ClinicID)
        {
            DataTable dtResult = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    con.Open();
                    string SpName = "GetAllPatientDueCollectionReport";
                    if (ClinicID > 0)
                        SpName = "GetAllPatientDueCollectionReportByClinicID";
                    SqlCommand command = new SqlCommand(SpName, con);
                    command.Parameters.Add("@StartDate", SqlDbType.NVarChar).Value = StartDate;
                    command.Parameters.Add("@EndDate", SqlDbType.NVarChar).Value = EndDate;
                    command.Parameters.Add("@HospitalID", SqlDbType.BigInt).Value = HospitalID;
                    command.Parameters.Add("@Type", SqlDbType.NVarChar).Value = PatientType;
                    command.Parameters.Add("@User", SqlDbType.NVarChar).Value = User;
                    if (ClinicID > 0)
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
        public DataTable Get_AllPatient_RefundCollectionReport(string StartDate, string EndDate, long HospitalID, string PatientType, string User, long ClinicID)
        {
            DataTable dtResult = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    con.Open();
                    string SpName = "GetAllPatientRefundCollectionReport";
                    if (ClinicID > 0)
                        SpName = "GetAllPatientRefundCollectionReportByClinicID";
                    SqlCommand command = new SqlCommand(SpName, con);
                    command.Parameters.Add("@StartDate", SqlDbType.NVarChar).Value = StartDate;
                    command.Parameters.Add("@EndDate", SqlDbType.NVarChar).Value = EndDate;
                    command.Parameters.Add("@HospitalID", SqlDbType.BigInt).Value = HospitalID;
                    command.Parameters.Add("@Type", SqlDbType.NVarChar).Value = PatientType;
                    command.Parameters.Add("@User", SqlDbType.NVarChar).Value = User;
                    if (ClinicID > 0)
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

        public List<OPCollectionReport> GetUserCollectionDeatilsByUserId(string StartDate, string EndDate, long HospitalID, string PatientType, string User, long ClinicID)
        {
            List<OPCollectionReport> lstResult = new List<OPCollectionReport>();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    //con.Open();
                    string SpName = "GetUserDeatilsByUserId";
                    if (ClinicID > 0)
                        SpName = "GetUserDeatilsByUserIdByClinicID";

                    var param = new DynamicParameters();
                    param.Add("@StartDate", StartDate);
                    param.Add("@EndDate", EndDate);
                    param.Add("@HospitalID", HospitalID);
                    param.Add("@Type", PatientType);
                    param.Add("@User", User);
                    if (ClinicID > 0)
                        param.Add("@ClinicID", ClinicID);

                    lstResult = con.Query<OPCollectionReport>(SpName, param, commandType: CommandType.StoredProcedure).AsList<OPCollectionReport>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }


        public List<OPCollectionReport> GetUserDueDeatilsByUserId(string StartDate, string EndDate, long HospitalID, string PatientType, string User, long ClinicID)
        {
            List<OPCollectionReport> lstResult = new List<OPCollectionReport>();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    con.Open();
                    string SpName = "GetUserDueDeatilsByUserId";
                    if (ClinicID > 0)
                        SpName = "GetUserDueDeatilsByUserIdByClinicID";
                    var param = new DynamicParameters();
                    param.Add("@StartDate", StartDate);
                    param.Add("@EndDate", EndDate);
                    param.Add("@HospitalID", HospitalID);
                    param.Add("@Type", PatientType);
                    param.Add("@User", User);
                    if (ClinicID > 0)
                        param.Add("@ClinicID", ClinicID);
                    lstResult = con.Query<OPCollectionReport>(SpName, param, commandType: CommandType.StoredProcedure)
                        .AsList<OPCollectionReport>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public List<OPCollectionReport> GetUserRefundDeatilsByUserId(string StartDate, string EndDate, long HospitalID, string PatientType, string User, long ClinicID)
        {
            List<OPCollectionReport> lstResult = new List<OPCollectionReport>();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    string spName = "GetUserRefundDeatilsByUserId";
                    if (ClinicID > 0)
                        spName = "GetUserRefundDeatilsByUserIdByClinicID";
                    var param = new DynamicParameters();
                    param.Add("@StartDate", StartDate);
                    param.Add("@EndDate", EndDate);
                    param.Add("@HospitalID", HospitalID);
                    param.Add("@Type", PatientType);
                    param.Add("@User", User);
                    if (ClinicID > 0)
                        param.Add("@ClinicID", ClinicID);
                    lstResult = con.Query<OPCollectionReport>(spName, param, commandType: CommandType.StoredProcedure).AsList<OPCollectionReport>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<OPCollectionReport> GetDoctorDeatilsByUserId(string StartDate, string EndDate, long HospitalID, string PatientType, string User, long ClinicID)
        {
            List<OPCollectionReport> lstResult = new List<OPCollectionReport>();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    string spName = "GetDoctorDeatilsByUserId";
                    if (ClinicID > 0)
                        spName = "GetDoctorDeatilsByUserIdByClinicID";
                    var param = new DynamicParameters();
                    param.Add("@StartDate", StartDate);
                    param.Add("@EndDate", EndDate);
                    param.Add("@HospitalID", HospitalID);
                    param.Add("@Type", PatientType);
                    param.Add("@User", User);
                    if (ClinicID > 0)
                        param.Add("@ClinicID", ClinicID);
                    lstResult = con.Query<OPCollectionReport>(spName, param, commandType: CommandType.StoredProcedure).AsList<OPCollectionReport>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<Login> GetUserListByHospitalId(long HospitalId,long ClinicID)
        {
            List<Login> lstResult = new List<Login>();
            try
            {
                string spName = "GetAllUserDetailsByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);
                param.Add("@ClinicID", ClinicID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<Login>(spName, param, commandType: CommandType.StoredProcedure).AsList<Login>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public List<OPCollectionReport> GetReferralDueDeatilsByUserId(string StartDate, string EndDate, long HospitalID, string PatientType, string User, long ClinicID)
        {
            List<OPCollectionReport> lstResult = new List<OPCollectionReport>();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    string spName = "GetReferrslDeatilsByUserId";
                    if (ClinicID > 0)
                        spName = "GetReferrslDeatilsByUserIdByClinicID";
                    var param = new DynamicParameters();
                    param.Add("@StartDate", StartDate);
                    param.Add("@EndDate", EndDate);
                    param.Add("@HospitalID", HospitalID);
                    param.Add("@Type", PatientType);
                    param.Add("@User", User);
                    if (ClinicID > 0)
                        param.Add("@ClinicID", ClinicID);
                    lstResult = con.Query<OPCollectionReport>(spName, param, commandType: CommandType.StoredProcedure).AsList<OPCollectionReport>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public List<OPCollectionReport> GetReferralRefundDeatilsByUserId(string StartDate, string EndDate, long HospitalID, string PatientType, string User, long ClinicID)
        {
            List<OPCollectionReport> lstResult = new List<OPCollectionReport>();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    string spName = "GetReferralRefundDeatilsByUserId";
                    if (ClinicID > 0)
                        spName = "GetReferralRefundDeatilsByUserIdByClinicID";
                    var param = new DynamicParameters();
                    param.Add("@StartDate", StartDate);
                    param.Add("@EndDate", EndDate);
                    param.Add("@HospitalID", HospitalID);
                    param.Add("@Type", PatientType);
                    param.Add("@User", User);
                    if (ClinicID > 0)
                        param.Add("@ClinicID", ClinicID);
                    lstResult = con.Query<OPCollectionReport>(spName, param, commandType: CommandType.StoredProcedure).AsList<OPCollectionReport>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }


        public List<OPCollectionReport> GetReferralCurrentDueDeatilsByUserId(string StartDate, string EndDate, long HospitalID, string PatientType, string User, long ClinicID)
        {
            List<OPCollectionReport> lstResult = new List<OPCollectionReport>();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    string spName = "GetReferralDueDeatilsByUserId";
                    if (ClinicID > 0)
                        spName = "GetReferralDueDeatilsByUserIdByClinicID";
                    var param = new DynamicParameters();
                    param.Add("@StartDate", StartDate);
                    param.Add("@EndDate", EndDate);
                    param.Add("@HospitalID", HospitalID);
                    param.Add("@Type", PatientType);
                    param.Add("@User", User);
                    if (ClinicID > 0)
                        param.Add("@ClinicID", ClinicID);
                    lstResult = con.Query<OPCollectionReport>(spName, param, commandType: CommandType.StoredProcedure).AsList<OPCollectionReport>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int FromTimePinclick(OrderScreenPin orderScreenPin)
        {
            int result = 0;
            try
            {
                string SpName = "CreateOrUpdateFromTimePin";
                var param = new DynamicParameters();
                param.Add("@FromTime", orderScreenPin.FromTime);
                param.Add("@UserId", orderScreenPin.UserId);
                param.Add("@CreatedDatetime", orderScreenPin.CreatedDatetime);
                param.Add("@ModifiedDatetime", orderScreenPin.ModifiedDatetime);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    result = db.Execute(SpName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return result;
        }

        public int ToTimePinclick(OrderScreenPin orderScreenPin)
        {
            int result = 0;
            try
            {
                string SpName = "CreateOrUpdateToTimePin";
                var param = new DynamicParameters();
                param.Add("@FromTime", orderScreenPin.FromTime);
                param.Add("@ToTime", orderScreenPin.ToTime);
                param.Add("@UserId", orderScreenPin.UserId);
                param.Add("@CreatedDatetime", orderScreenPin.CreatedDatetime);
                param.Add("@ModifiedDatetime", orderScreenPin.ModifiedDatetime);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    result = db.Execute(SpName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return result;
        }
        public List<OrderScreenPin> GetPinFromToTime(long UserId)
        {
            List<OrderScreenPin> result = new List<OrderScreenPin>();
            try
            {
                string SpName = "GetOrderPinnedFromToTime";
                var param = new DynamicParameters();
                param.Add("@UserId", UserId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    result = db.Query<OrderScreenPin>(SpName, param, commandType: CommandType.StoredProcedure).AsList<OrderScreenPin>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return result;
        }
        public List<IPCollectionReport> Get_AllIP_CollectionReport(string StartDate, string EndDate, long HospitalID, string PatientType, string User)
        {
            List<IPCollectionReport> lstResult = new List<IPCollectionReport>();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    string spName = "GetIPCollectionReportByUser";
                    var param = new DynamicParameters();
                    param.Add("@StartDate", StartDate);
                    param.Add("@EndDate", EndDate);
                    param.Add("@HospitalID", HospitalID);
                    param.Add("@Type", PatientType);
                    param.Add("@User", User);
                    lstResult = con.Query<IPCollectionReport>(spName, param, commandType: CommandType.StoredProcedure).AsList<IPCollectionReport>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public DataTable GetAllPatientStudyWiseReport(string StartDate, string EndDate, long HospitalID, string PatientType, string User, long ClinicID)
        {
            DataTable dtResult = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    con.Open();
                    string SpName = "GetAllPatientStudyWiseReport";
                    if (ClinicID > 0)
                        SpName = "GetAllPatientStudyWiseReportByClinicID";
                    SqlCommand command = new SqlCommand(SpName, con);
                    command.Parameters.Add("@StartDate", SqlDbType.NVarChar).Value = StartDate;
                    command.Parameters.Add("@EndDate", SqlDbType.NVarChar).Value = EndDate;
                    command.Parameters.Add("@HospitalID", SqlDbType.BigInt).Value = HospitalID;
                    command.Parameters.Add("@Type", SqlDbType.NVarChar).Value = PatientType;
                    command.Parameters.Add("@User", SqlDbType.NVarChar).Value = User;
                    if (ClinicID > 0)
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

        public List<DepartmentMaster> GetDepartmentWiseReport(long HospitalId)
        {
            List<DepartmentMaster> lstResult = new List<DepartmentMaster>();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    string spName = "getAllDeptByHospitalId";
                    //var param = new DynamicParameters();
                    //param.Add("@HospitalID", HospitalId);
                    lstResult = con.Query<DepartmentMaster>(spName, null, commandType: CommandType.StoredProcedure).AsList<DepartmentMaster>();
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
