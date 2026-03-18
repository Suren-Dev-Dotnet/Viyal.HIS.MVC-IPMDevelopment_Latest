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
using System.Globalization;


namespace BizLayer.Repo
{
    public class IPDischargeRepo : IIPDischargeRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IErrorlog _errorlog;
        private readonly IConfiguration _configuration;
        public IPDischargeRepo(IDBConnection dBConnection, IErrorlog errorlog, IConfiguration configuration)
        {
            _dBConnection = dBConnection;
            _errorlog = errorlog;
            _configuration = configuration;
        }
        public List<AdmissionInfo> GetDischagePatientDeatils(long HospitalID, string searchText, long ClinicID)
        {
            List<AdmissionInfo> list = new List<AdmissionInfo>();
            try
            {
                string spName = "GetDischagePatientDeatils";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@SearchText", searchText);//add new
                param.Add("@ClinicID", ClinicID);//add new
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<AdmissionInfo>(spName, param,
                     commandType: CommandType.StoredProcedure).AsList<AdmissionInfo>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }

        public List<AdmissionInfo> GetDischageReprintPatientDeatils(long HospitalID, long ClinicID)
        {
            List<AdmissionInfo> list = new List<AdmissionInfo>();
            try
            {
                string spName = "GetFinalbillPatientDeatils";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);//add new parameter ipdischarereprint 
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<AdmissionInfo>(spName, param,
                     commandType: CommandType.StoredProcedure).AsList<AdmissionInfo>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<AdmissionInfo> GetDischageReprintPatientDeatilsBySearch(string Search, long HospitalID, long ClinicID)
        {
            List<AdmissionInfo> list = new List<AdmissionInfo>();
            try
            {
                string spName = "GetFinalbillPatientDeatilsBySearch";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@Search", Search);
                param.Add("@ClinicID", ClinicID);//add new parameter ipdischarereprint 
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<AdmissionInfo>(spName, param,
                     commandType: CommandType.StoredProcedure).AsList<AdmissionInfo>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }


        public List<PickList> GetDischargePickListByHospital(long HospitalID)
        {
            List<PickList> list = new List<PickList>();
            try
            {
                string spName = "GetDischargePickListByHospital";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<PickList>(spName, param,
                        commandType: CommandType.StoredProcedure).AsList<PickList>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<PickList> GetDischargePickListByID(int PickListID)
        {
            List<PickList> list = new List<PickList>();
            try
            {
                string spName = "GetDischargePickListByID";
                var param = new DynamicParameters();
                param.Add("@LIS_PICKLIST_ID", PickListID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<PickList>(spName, param,
                        commandType: CommandType.StoredProcedure).AsList<PickList>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public int CreateNewDischargeSummary(DischargeSummaryInfo dischargeSummaryInfo)
        {
            int Result = 0;
            try
            {
                string spName = "CreateNewDischargeSummary";
                var param = new DynamicParameters();
                param.Add("@ADMISSIONID", dischargeSummaryInfo.ADMISSIONID);
                param.Add("@HEADERNAME", dischargeSummaryInfo.HEADERNAME);
                param.Add("@SUMMARY", dischargeSummaryInfo.SUMMARY);
                param.Add("@ISACTIVE", dischargeSummaryInfo.ISACTIVE);
                param.Add("@TEMPLATEID", dischargeSummaryInfo.TEMPLATEID);
                param.Add("@ISVERIFIED", dischargeSummaryInfo.ISVERIFIED);
                param.Add("@CREATEDDATE", dischargeSummaryInfo.CREATEDDATE);
                param.Add("@HospitalID", dischargeSummaryInfo.HospitalID);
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
        public long IsDischargeSummaryExists(int AdmitID, long HospitalID)
        {
            long Result = 0;
            try
            {
                string spName = "IsDischargeSummaryExists";
                var param = new DynamicParameters();
                param.Add("@ADMISSIONID", AdmitID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (RetValue != null)
                    {
                        Result = Convert.ToInt64(RetValue);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public List<AdmissionInfo> GetDischargeSummaryByHospital(long HospitalID)
        {
            List<AdmissionInfo> list = new List<AdmissionInfo>();
            try
            {
                string spName = "GetDischargeSummaryByHospital";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<AdmissionInfo>(spName, param,
                    commandType: CommandType.StoredProcedure).AsList<AdmissionInfo>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<DischargeTestDetails> GetIPTestDetailsByAdmitID(int AdmitID, long HospitalID)
        {
            List<DischargeTestDetails> list = new List<DischargeTestDetails>();
            try
            {
                string spName = "GetIPTestDetailsByAdmitID";
                var param = new DynamicParameters();
                param.Add("@HIS_IP_PatAdmissionID", AdmitID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<DischargeTestDetails>(spName, param,
                     commandType: CommandType.StoredProcedure).AsList<DischargeTestDetails>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public AdmissionInfo UpdateClinicalDischargeStatus(bool isClinicalDischarge, int AdmitID, string CurrentDateTime,
            int DischargeType, long HospitalID, string remarks = null)//add new remarks
        {
            AdmissionInfo Result = new AdmissionInfo();
            try
            {
                string spName = "UpdateClinicalDischargeStatus";
                var param = new DynamicParameters();
                param.Add("@HIS_Pat_AdmissionID", AdmitID);
                param.Add("@His_Clinicaldischarge", isClinicalDischarge);
                param.Add("@His_Clinicaldischargedttm", CurrentDateTime);
                param.Add("@HIS_DISCHARGE_TYPE", DischargeType);
                param.Add("@HospitalID", HospitalID);
                param.Add("@HIS_Remarks", remarks); //add new remarks
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    Result = db.QueryFirstOrDefault<AdmissionInfo>(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public List<DischargeSummaryInfo> GetDischargeSummatyByAdmitID(int AdmitID, long HospitalID)
        {
            List<DischargeSummaryInfo> list = new List<DischargeSummaryInfo>();
            try
            {
                string spName = "GetDischargeSummatyByAdmitID";
                var param = new DynamicParameters();
                param.Add("@ADMISSIONID", AdmitID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<DischargeSummaryInfo>(spName, param,
                     commandType: CommandType.StoredProcedure).AsList<DischargeSummaryInfo>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public int UpdateDischargeSummary(DischargeSummaryInfo dischargeSummaryInfo)
        {
            int Result = 0;
            try
            {
                string spName = "UpdateDischargeSummary";
                var param = new DynamicParameters();
                param.Add("@SEQID", dischargeSummaryInfo.SEQID);
                param.Add("@SUMMARY", dischargeSummaryInfo.SUMMARY);
                param.Add("@TEMPLATEID", dischargeSummaryInfo.TEMPLATEID);
                param.Add("@ISVERIFIED", dischargeSummaryInfo.ISVERIFIED);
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
        public string GetTestResultByOrderAndTest(int OrderID, int TestID)
        {
            string Result = "";
            string spName = "GetTestResultByOrderAndTest";
            var param = new DynamicParameters();
            param.Add("@LIS_ORDERID", OrderID);
            param.Add("@LIS_TESTID", TestID);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
            {
                object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                if (RetValue != null)
                {
                    Result = RetValue.ToString();
                }
            }
            return Result;
        }
        public AdmissionInfo UpdatePhysicalDischargeStatus(bool isPhysicalDischarge, int AdmitID, string CurrentDateTime, long HospitalID)
        {
            AdmissionInfo Result = new AdmissionInfo();
            try
            {
                string spName = "UpdatePhysicalDischargeStatus";
                var param = new DynamicParameters();
                param.Add("@HIS_Pat_AdmissionID", AdmitID);
                param.Add("@His_PhysicalDischarge", isPhysicalDischarge);
                param.Add("@His_PhysicalDischargedttm", CurrentDateTime);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    Result = db.QueryFirstOrDefault<AdmissionInfo>(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int UpdateBedOutTimeByBedID(int BedID, string OutDate, string OutTime, int AdmitID, long HospitalID)
        {
            int Result = 0;
            try
            {
                string SpName = "UpdateBedOutTimeByBedID";
                var param = new DynamicParameters();
                param.Add("@HIS_IP_BEDID", BedID);
                param.Add("@HIS_IP_BED_OUTDATE", OutDate);
                param.Add("@HIS_IP_BED_OUT_TIME", OutTime);
                param.Add("@HIS_IP_ADMITID", AdmitID);
                param.Add("@HospitalID", HospitalID);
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
        public List<IPDischargeTypeMaster> GetDischargeType()
        {
            List<IPDischargeTypeMaster> lstResult = new List<IPDischargeTypeMaster>();
            try
            {
                string SpName = "GetDischargeType";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<IPDischargeTypeMaster>(SpName, null, commandType: CommandType.StoredProcedure).AsList<IPDischargeTypeMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<AdmissionInfo> GetDischagePatientDetailsByAdmitID(int AdmitID, long HospitalID)
        {
            List<AdmissionInfo> list = new List<AdmissionInfo>();
            try
            {
                string spName = "GetDischagePatientDetailsByAdmitID";
                var param = new DynamicParameters();
                param.Add("@AdmitID", AdmitID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<AdmissionInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<AdmissionInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<AdmissionInfo> CheckBabyAdmitExists(int AdmitID, long HospitalID)
        {
            List<AdmissionInfo> list = new List<AdmissionInfo>();
            try
            {
                string spName = "CheckBabyAdmitExists";
                var param = new DynamicParameters();
                param.Add("@AdmitID", AdmitID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<AdmissionInfo>(spName, param,
                     commandType: CommandType.StoredProcedure).AsList<AdmissionInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
    }
}
