using System;
using System.Collections.Generic;
using System.Text;
using BizLayer.Domain;
using BizLayer.Utilities;
using Dapper;
using System.Data.SqlClient;
using System.Data.Common;
using System.Data;
using BizLayer.Interface;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace BizLayer.Repo
{
    public class VitalsRepo:IVitlasRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IConfiguration _configuration;
        private readonly IErrorlog _errorlog;
        public VitalsRepo(IDBConnection dBConnection, IConfiguration configuration, IErrorlog errorlog)
        {
            _dBConnection = dBConnection;
            _configuration = configuration;
            _errorlog = errorlog;
        }
        public bool CreateNewVitalsHeader(VitalsHeader vitals)
        {
            bool isResult = false;
            try
            {
                string spName = "CreateNewVitalsHeader";
                var param = new DynamicParameters();
                param.Add("@VisitId", vitals.VisitId);
                param.Add("@PatientID", vitals.PatientID);
                param.Add("@DoctorId", vitals.DoctorId);
                param.Add("@CreatedUser", vitals.CreatedUser);
                param.Add("@ModifiedUser", vitals.ModifiedUser);
                param.Add("@CreayedDate", vitals.CreatedDate);
                param.Add("@ModifiedDatetime", vitals.ModifiedDate);
                param.Add("@HospitalID", vitals.HospitalID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        vitals.VitlasSeqId = Convert.ToInt64(retValue);
                        isResult = vitals.VitlasSeqId > 0;
                    }
                }
                
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
        public int CreateNewVitals(VitalsDetails details)
        {
            string spName = "CreateNewVitals";
            int retValue = 0;
            try
            {
                var param = new DynamicParameters();
                param.Add("@VitalSeqId", details.VitalSeqId);
                param.Add("@Weight", details.Weight);
                param.Add("@Height", details.Height);
                param.Add("@BPSystolic", details.BPSystolic);
                param.Add("@BPDiastolic", details.BPDiastolic);
                param.Add("@Pulse", details.Pulse);
                param.Add("@Respiration", details.Respiration);
                param.Add("@Temperature", details.Temperature);
                param.Add("@OxygenSaturation", details.OxygenSaturation);
                param.Add("@BMI", details.BMI);
                param.Add("@BloodSugar", details.BloodSugar);
                param.Add("@Notes", details.Notes);
                param.Add("@CreatedUser", details.CreatedUser);
                param.Add("@CreatedDate", details.CreatedDate);
                param.Add("@ModifiedDate", details.ModifiedDate);
                param.Add("@ModifiedUser", details.ModifiedUser);
                param.Add("@IsVerfied", details.IsVerfied);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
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
        public long IsVerfiedVitals(string VisitSeqID, string CurrentDateTime)
        {
            long VitlsSeqID = 0;
            try
            {
                string spName = "IsVitlasVerified";
                var param = new DynamicParameters();
                param.Add("@VisitId", VisitSeqID);
                param.Add("@StartDatetime", CurrentDateTime);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        VitlsSeqID = Convert.ToInt64(retValue);
                    }
                }
                
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());

            }
            return VitlsSeqID;
        }
        public int UpdateVitlas(VitalsDetails details)
        {
            int Result = 0;
            try
            {
                string SpName = "UpdateVitlas";
                var param = new DynamicParameters();
                param.Add("@VitalSeqId", details.VitalSeqId);
                param.Add("@Weight", details.Weight);
                param.Add("@Height", details.Height);
                param.Add("@BPSystolic", details.BPSystolic);
                param.Add("@BPDiastolic", details.BPDiastolic);
                param.Add("@Pulse", details.Pulse);
                param.Add("@Respiration", details.Respiration);
                param.Add("@Temperature", details.Temperature);
                param.Add("@OxygenSaturation", details.OxygenSaturation);
                param.Add("@BMI", details.BMI);
                param.Add("@Notes", details.Notes);
                param.Add("@BloodSugar", details.BloodSugar);
                param.Add("@ModifiedDate", details.ModifiedDate);
                param.Add("@ModifiedUser", details.ModifiedUser);
                param.Add("@IsVerfied", details.IsVerfied);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    Result = db.Execute(SpName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public List<VitalsView> GetVitalsByVisitID(string PatientID, long HospitalID)
        {
            List<VitalsView> lstResult = new List<VitalsView>();
            try
            {
                string spName = "getVitalsbyVisitIDTop2";
                var param = new DynamicParameters();
                param.Add("@PatientID", PatientID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<VitalsView>(spName, param, commandType: CommandType.StoredProcedure).AsList<VitalsView>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<VitalsView> GetVitalsByLatestVisit(string PatientID)
        {
            List<VitalsView> lstResult = new List<VitalsView>();
            try
            {
                string spName = "GetLatestVitalsVisitById";
                var param = new DynamicParameters();
                param.Add("@PatientId", PatientID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<VitalsView>(spName, param, commandType: CommandType.StoredProcedure).AsList<VitalsView>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<VitalsView> GetAllVitalsByVisitID(string PatientID)
        {
            List<VitalsView> lstResult = new List<VitalsView>();
            try
            {
                string spName = "getVitalsbyVisitID";
                var param = new DynamicParameters();
                param.Add("@PatientID", PatientID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<VitalsView>(spName, param, commandType: CommandType.StoredProcedure).AsList<VitalsView>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<VitalsView> GetReportVitalsbyVisitID(string VisitID)
        {
            List<VitalsView> lstResult = new List<VitalsView>();
            try
            {
                string spName = "GetReportVitalsbyVisitID";
                var param = new DynamicParameters();
                param.Add("@VisitId", VisitID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<VitalsView>(spName, param, commandType: CommandType.StoredProcedure).AsList<VitalsView>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<VitalsView> GetToponeReportVitalsbyVisitID(string VisitID)
        {
            List<VitalsView> lstResult = new List<VitalsView>();
            try
            {
                string spName = "GetToponeReportVitalsbyVisitID";
                var param = new DynamicParameters();
                param.Add("@VisitId", VisitID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<VitalsView>(spName, param, commandType: CommandType.StoredProcedure).AsList<VitalsView>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<string> GetVitalsDateByPatID(string PatientId)
        {
            List<string> lstResult = new List<string>();
            try
            {
                string spName = "getVitalsDate";
                var param = new DynamicParameters();
                param.Add("@PatientID", PatientId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<string>(spName, param, commandType: CommandType.StoredProcedure).AsList<string>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<string> GetVitalsDateByLastVisit(string PatientId)
        {
            List<string> lstResult = new List<string>();
            try
            {
                string spName = "getLatestVitalsDateByPatientId";
                var param = new DynamicParameters();
                param.Add("@PatientId", PatientId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<string>(spName, param, commandType: CommandType.StoredProcedure).AsList<string>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public List<string> GetVitalsDateByVisitId(string VisitId)
        {
            List<string> lstResult = new List<string>();
            try
            {
                string spName = "getVitalsDateByVisitId";
                var param = new DynamicParameters();
                param.Add("@VisitId", VisitId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<string>(spName, param, commandType: CommandType.StoredProcedure).AsList<string>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<decimal> GetBloodSugarByPatID(string PatientId)
        {
            List<decimal> lstResult = new List<decimal>();
            try
            {
                string spName = "getBloodSugar";
                var param = new DynamicParameters();
                param.Add("@PatientID", PatientId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<decimal>(spName, param, commandType: CommandType.StoredProcedure).AsList<decimal>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<decimal> GetBPSystolicByPatID(string PatientId)
        {
            List<decimal> lstResult = new List<decimal>();
            try
            {
                string spName = "getBPSystolic";
                var param = new DynamicParameters();
                param.Add("@PatientID", PatientId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<decimal>(spName, param, commandType: CommandType.StoredProcedure).AsList<decimal>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<decimal> GetBPSystolicByLastVisit(string PatientId)
        {
            List<decimal> lstResult = new List<decimal>();
            try
            {
                string spName = "getLatestVisitBPSystolic";
                var param = new DynamicParameters();
                param.Add("@PatientId", PatientId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<decimal>(spName, param, commandType: CommandType.StoredProcedure).AsList<decimal>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<decimal> GetBPSystolicByVisitId(string VisitId)
        {
            List<decimal> lstResult = new List<decimal>();
            try
            {
                string spName = "getBPSystolicByVisitId";
                var param = new DynamicParameters();
                param.Add("@VisitId", VisitId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<decimal>(spName, param, commandType: CommandType.StoredProcedure).AsList<decimal>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<decimal> GetBPDiastolicByPatID(string PatientId)
        {
            List<decimal> lstResult = new List<decimal>();
            try
            {
                string spName = "getBPDiastolic";
                var param = new DynamicParameters();
                param.Add("@PatientID", PatientId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<decimal>(spName, param, commandType: CommandType.StoredProcedure).AsList<decimal>();
                }
            }
            catch (Exception ex) { _errorlog.WriteErrorLog(ex.ToString()); }
            return lstResult;
        }
        public List<decimal> GetBPDiastolicByLastVisit(string PatientId)
        {
            List<decimal> lstResult = new List<decimal>();
            try
            {
                string spName = "getLatestVisitBPDiastolic";
                var param = new DynamicParameters();
                param.Add("@PatientId", PatientId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<decimal>(spName, param, commandType: CommandType.StoredProcedure).AsList<decimal>();
                }
            }
            catch (Exception ex) { _errorlog.WriteErrorLog(ex.ToString()); }
            return lstResult;
        }
        
        public List<decimal> GetBPDiastolicByVisitId(string VisitId)
        {
            List<decimal> lstResult = new List<decimal>();
            try
            {
                string spName = "getBPDiastolicByVisitId";
                var param = new DynamicParameters();
                param.Add("@VisitId", VisitId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<decimal>(spName, param, commandType: CommandType.StoredProcedure).AsList<decimal>();
                }
            }
            catch (Exception ex) { _errorlog.WriteErrorLog(ex.ToString()); }
            return lstResult;
        }
        public List<decimal> GetTemperatureByPatID(string PatientId)
        {
            List<decimal> lstResult = new List<decimal>();
            try
            {
                string spName = "getTemperature";
                var param = new DynamicParameters();
                param.Add("@PatientID", PatientId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<decimal>(spName, param, commandType: CommandType.StoredProcedure).AsList<decimal>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<decimal> GetTemperatureByLastVisit(string PatientId)
        {
            List<decimal> lstResult = new List<decimal>();
            try
            {
                string spName = "getLatestVisitTemperature";
                var param = new DynamicParameters();
                param.Add("@PatientId", PatientId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<decimal>(spName, param, commandType: CommandType.StoredProcedure).AsList<decimal>();
                }
            }
            catch (Exception ex) { _errorlog.WriteErrorLog(ex.ToString()); }
            return lstResult;
        } 
        public List<decimal> GetTemperatureByVisitId(string VisitId)
        {
            List<decimal> lstResult = new List<decimal>();
            try
            {
                string spName = "getTemperatureByVisitId";
                var param = new DynamicParameters();
                param.Add("@VisitId", VisitId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<decimal>(spName, param, commandType: CommandType.StoredProcedure).AsList<decimal>();
                }
            }
            catch (Exception ex) { _errorlog.WriteErrorLog(ex.ToString()); }
            return lstResult;
        }
        public List<decimal> GetBloodSugarByLastVisit(string PatientId)
        {
            List<decimal> lstResult = new List<decimal>();
            try
            {
                string spName = "getLatestVisitBloodSugar";
                var param = new DynamicParameters();
                param.Add("@PatientId", PatientId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<decimal>(spName, param, commandType: CommandType.StoredProcedure).AsList<decimal>();
                }
            }
            catch (Exception ex) { _errorlog.WriteErrorLog(ex.ToString()); }
            return lstResult;
        }
        public List<decimal> GetBloodSugarByVisitId(string VisitId)
        {
            List<decimal> lstResult = new List<decimal>();
            try
            {
                string spName = "getBloodSugarByVisitId";
                var param = new DynamicParameters();
                param.Add("@VisitId", VisitId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<decimal>(spName, param, commandType: CommandType.StoredProcedure).AsList<decimal>();
                }
            }
            catch (Exception ex) { _errorlog.WriteErrorLog(ex.ToString()); }
            return lstResult;
        }
        public List<decimal> GetRespirationByLastVisit(string PatientId)
        {
            List<decimal> lstResult = new List<decimal>();
            try
            {
                string spName = "getLatestVisitRespiration";
                var param = new DynamicParameters();
                param.Add("@PatientId", PatientId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<decimal>(spName, param, commandType: CommandType.StoredProcedure).AsList<decimal>();
                }
            }
            catch (Exception ex) { _errorlog.WriteErrorLog(ex.ToString()); }
            return lstResult;
        }
        public List<decimal> GetRespirationByVisitId(string VisitId)
        {
            List<decimal> lstResult = new List<decimal>();
            try
            {
                string spName = "getRespirationByVisitId";
                var param = new DynamicParameters();
                param.Add("@VisitId", VisitId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<decimal>(spName, param, commandType: CommandType.StoredProcedure).AsList<decimal>();
                }
            }
            catch (Exception ex) { _errorlog.WriteErrorLog(ex.ToString()); }
            return lstResult;
        }
        public List<decimal> GetPulseByLastVisit(string PatientId)
        {
            List<decimal> lstResult = new List<decimal>();
            try
            {
                string spName = "getLatestVisitPulse";
                var param = new DynamicParameters();
                param.Add("@PatientId", PatientId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<decimal>(spName, param, commandType: CommandType.StoredProcedure).AsList<decimal>();
                }
            }
            catch (Exception ex) { _errorlog.WriteErrorLog(ex.ToString()); }
            return lstResult;
        }
        public List<decimal> GetPulseByVisitId(string VisitId)
        {
            List<decimal> lstResult = new List<decimal>();
            try
            {
                string spName = "getPulseByVisitId";
                var param = new DynamicParameters();
                param.Add("@VisitId", VisitId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<decimal>(spName, param, commandType: CommandType.StoredProcedure).AsList<decimal>();
                }
            }
            catch (Exception ex) { _errorlog.WriteErrorLog(ex.ToString()); }
            return lstResult;
        }
        public List<decimal> GetOxygenSaturationByLastVisit(string PatientId)
        {
            List<decimal> lstResult = new List<decimal>();
            try
            {
                string spName = "getLatestVisitOxygenSaturation";
                var param = new DynamicParameters();
                param.Add("@PatientId", PatientId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<decimal>(spName, param, commandType: CommandType.StoredProcedure).AsList<decimal>();
                }
            }
            catch (Exception ex) { _errorlog.WriteErrorLog(ex.ToString()); }
            return lstResult;
        }
        public List<decimal> GetOxygenSaturationByVisitId(string VisitId)
        {
            List<decimal> lstResult = new List<decimal>();
            try
            {
                string spName = "getOxygenSaturationByVisitId";
                var param = new DynamicParameters();
                param.Add("@VisitId", VisitId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<decimal>(spName, param, commandType: CommandType.StoredProcedure).AsList<decimal>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public DataSet GetLastNotVerifyVitals(string PatSeqid, string Visitid)
        {
            DataSet ds = new DataSet();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    using (SqlCommand cmd = new SqlCommand("GetLastNotVerifyVitals", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@Patientid", SqlDbType.VarChar).Value = PatSeqid;
                        cmd.Parameters.Add("@Visitid", SqlDbType.VarChar).Value = Visitid;
                        con.Open();
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(ds);
                        ds.Tables[0].TableName = "LastVitalsDetails";
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return ds;
        }
    }
}
