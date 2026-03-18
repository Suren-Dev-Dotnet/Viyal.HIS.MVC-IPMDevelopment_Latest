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
    public class PatientAppointmentRepo : IPatientAppointmentRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IConfiguration _configuration;
        private readonly IErrorlog _errorlog;
        public PatientAppointmentRepo(IDBConnection dBConnection, IConfiguration configuration, IErrorlog errorlog)
        {
            _dBConnection = dBConnection;
            _configuration = configuration;
            _errorlog = errorlog;
        }
        public int CreateNewAppinntment(PatientAppointment patientAppointment)
        {
            int Result = 0;
            try
            {
                string spName = "AppointmentBooking";
                var param = new DynamicParameters();
                param.Add("@DoctorID", patientAppointment.DoctorID);
                param.Add("@HospitalID", patientAppointment.HospitalID);
                param.Add("@PatientSeqID", patientAppointment.PatientSeqID);
                param.Add("@SlotId", patientAppointment.SlotId);
                param.Add("@ConsultationType", patientAppointment.ConsultationType);
                param.Add("@Status", patientAppointment.Status);
                param.Add("@CallDuration", patientAppointment.CallDuration);
                param.Add("@IsAppointmentEnd", patientAppointment.IsAppointmentEnd);
                param.Add("@CreatedDate", patientAppointment.CreatedDate);
                param.Add("@ModifiedDate", patientAppointment.ModifiedDate);
                param.Add("@CreateUserID", patientAppointment.CreateUserID);
                param.Add("@ModifiedUser", patientAppointment.ModifiedUser);
                param.Add("@VisitID", patientAppointment.VisitID);
                param.Add("@OthersSeqID", patientAppointment.OthersSeqID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public string GetStartDateBySlotID(long SlotID)
        {
            string Result = "";
            try
            {
                string spName = "GetStartDateBySlotID";
                var param = new DynamicParameters();
                param.Add("@SlotID", SlotID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        Result = retValue.ToString();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public bool IsCheckSlot(long SlotId)
        {
            bool isCheckSlot = false;
            try
            {
                string spName = "IsCheckSlot";
                var param = new DynamicParameters();
                param.Add("@SlotID", SlotId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        isCheckSlot = Convert.ToBoolean(retValue);
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isCheckSlot;
        }
        public int UpdateBookingStatusBySlotID(long SlotID)
        {
            int Result = 0;
            try
            {
                string spName = "UpdateBookingStatusBySlotID";
                var param = new DynamicParameters();
                param.Add("@SlotID", SlotID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }

        public List<AppointmentHistory> GetAppointHistoryByDoctorID(long DoctorID, long HospitalID)
        {
            List<AppointmentHistory> lstResult = new List<AppointmentHistory>();
            try
            {
                string spName = "GetAppointHistoryByDoctorID";
                var param = new DynamicParameters();
                param.Add("@DoctorID", DoctorID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<AppointmentHistory>(spName, param,
                        commandType: CommandType.StoredProcedure).AsList<AppointmentHistory>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<AppointmentHistory> GetAppointmenttHistoryByPatMobNo(long MobileNo)
        {
            List<AppointmentHistory> lstResult = new List<AppointmentHistory>();
            try
            {
                string spName = "GetAppointHistoryByPatMobNo";
                var param = new DynamicParameters();
                param.Add("@MobileNo", MobileNo);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<AppointmentHistory>(spName, param,
                        commandType: CommandType.StoredProcedure).AsList<AppointmentHistory>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public string DoctorNameByID(long SeqID)
        {
            string Result = "";
            try
            {
                string spName = "DoctorNameByID";
                var param = new DynamicParameters();
                param.Add("@DoctorSeqID", SeqID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        Result = retValue.ToString();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }

        public List<AppointmentHistory> UpCommingDoctorAppointment(long DoctorID, long HospitalID, string StartDate)
        {
            List<AppointmentHistory> lstResult = new List<AppointmentHistory>();
            try
            {
                string spName = "UpCommingDoctorAppointment";
                var param = new DynamicParameters();
                param.Add("@DoctorID", DoctorID);
                param.Add("@HospitalID", HospitalID);
                param.Add("@AppointmentDate", StartDate);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<AppointmentHistory>(spName, param,
                        commandType: CommandType.StoredProcedure).AsList<AppointmentHistory>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<AppointmentHistory> PastDoctorAppointment(long DoctorID, long HospitalID, string StartDate)
        {
            List<AppointmentHistory> lstResult = new List<AppointmentHistory>();
            try
            {
                string spName = "PastDoctorAppointment";
                var param = new DynamicParameters();
                param.Add("@DoctorID", DoctorID);
                param.Add("@HospitalID", HospitalID);
                param.Add("@AppointmentDate", StartDate);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<AppointmentHistory>(spName, param,
                        commandType: CommandType.StoredProcedure).AsList<AppointmentHistory>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<AppointmentHistory> PastPatientAppointment(long MobileNo, string StartDate)
        {
            List<AppointmentHistory> lstResult = new List<AppointmentHistory>();
            try
            {
                string spName = "PastPatientAppointment";
                var param = new DynamicParameters();
                param.Add("@MobileNo", MobileNo);
                param.Add("@AppointmentDate", StartDate);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<AppointmentHistory>(spName, param,
                        commandType: CommandType.StoredProcedure).AsList<AppointmentHistory>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<AppointmentHistory> UpCommingPatientAppointment(long MobileNo, string StartDate)
        {
            List<AppointmentHistory> lstResult = new List<AppointmentHistory>();
            try
            {
                string spName = "UpCommingPatientAppointment";
                var param = new DynamicParameters();
                param.Add("@MobileNo", MobileNo);
                param.Add("@AppointmentDate", StartDate);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<AppointmentHistory>(spName, param,
                commandType: CommandType.StoredProcedure).AsList<AppointmentHistory>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<AppointmentHistory> DirectDoctorAppointment(long DoctorID, long HospitalID)
        {
            List<AppointmentHistory> lstResult = new List<AppointmentHistory>();
            try
            {
                string spName = "DirectDoctorAppointment";
                var param = new DynamicParameters();
                param.Add("@DoctorID", DoctorID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<AppointmentHistory>(spName, param,
                commandType: CommandType.StoredProcedure).AsList<AppointmentHistory>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<AppointmentHistory> DirectPatientAppointment(long MobileNo)
        {
            List<AppointmentHistory> lstResult = new List<AppointmentHistory>();
            try
            {
                string spName = "DirectPatientAppointment";
                var param = new DynamicParameters();
                param.Add("@MobileNo", MobileNo);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<AppointmentHistory>(spName, param,
                        commandType: CommandType.StoredProcedure).AsList<AppointmentHistory>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        #region Habib


        public int UpdateVisitIDInPayment(string VisitID, long SeqId)
        {
            int result = 0;
            try
            {
                string spName = "UpdateVisitIDInPayment";
                var param = new DynamicParameters();
                param.Add("@VisitID", VisitID);
                param.Add("@SeqId", SeqId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return result;
        }

        #endregion

    }
}
