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
    public class BedMasterRepo : IBedMasterRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IErrorlog _errorlog;
        private readonly IConfiguration _configuration;
        public BedMasterRepo(IDBConnection dBConnection, IErrorlog errorlog, IConfiguration configuration)
        {
            _dBConnection = dBConnection;
            _errorlog = errorlog;
            _configuration = configuration;
        }
        public int CreateNewWardMaster(WardMasterInfo wardMasterInfo)
        {
            int retvalue = 0;
            try
            {
                string spName = "CreateNewWardMaster";
                var param = new DynamicParameters();
                param.Add("@HIS_M_BEDWardName", wardMasterInfo.HIS_M_BEDWardName);
                param.Add("@HIS_M_ISWARDactive", wardMasterInfo.HIS_M_ISWARDactive);
                param.Add("@HIS_BED_CREATEDBY", wardMasterInfo.HIS_BED_CREATEDBY);
                param.Add("@HIS_BED_CREATEDTTM", wardMasterInfo.HIS_BED_CREATEDTTM);
                param.Add("@HIS_BED_MODIFIEDBY", wardMasterInfo.HIS_BED_MODIFIEDBY);
                param.Add("@HIS_BED_MODIFIEDTTM", wardMasterInfo.HIS_BED_MODIFIEDTTM);
                param.Add("@HospitalID", wardMasterInfo.HospitalID);
                param.Add("@Gender", wardMasterInfo.Gender);
                param.Add("@@ClinicID", wardMasterInfo.ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    retvalue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
                return retvalue;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
        }
        public long IsWardNameExists(string WardName, long HospitalId,long ClinicID)
        {
            long Result = 0;
            string spName = "IsWardNameExists";
            var param = new DynamicParameters();
            param.Add("@HIS_M_BEDWardName", WardName);
            param.Add("@HospitalID", HospitalId);
            param.Add("@ClinicID", ClinicID);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
            {
                object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                if (RetValue != null)
                {
                    Result = Convert.ToInt64(RetValue);
                }
            }
            return Result;
        }
        public List<WardMasterInfo> GetAllWardNamneByHospital(long HospitalID,long ClinicID)
        {
            List<WardMasterInfo> lstResult = new List<WardMasterInfo>();
            try
            {
                string spName = "GetAllWardNamneByHospital";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<WardMasterInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<WardMasterInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public int CreateNewBedCategory(BedCategoryMasterInfo bedCategoryMasterInfo)
        {
            int retvalue = 0;
            try
            {
                string spName = "CreateNewBedCategory";
                var param = new DynamicParameters();
                param.Add("@HIS_M_BedCategoryName", bedCategoryMasterInfo.HIS_M_BedCategoryName);
                param.Add("@HIS_M_Category_Rate", bedCategoryMasterInfo.HIS_M_Category_Rate);
                param.Add("@HIS_M_isCategoryActive", bedCategoryMasterInfo.HIS_M_isCategoryActive);
                param.Add("@HIS_BED_CREATEDBY", bedCategoryMasterInfo.HIS_BED_CREATEDBY);
                param.Add("@HIS_BED_CREATEDTTM", bedCategoryMasterInfo.HIS_BED_CREATEDTTM);
                param.Add("@HIS_BED_MODIFIEDBY", bedCategoryMasterInfo.HIS_BED_MODIFIEDBY);
                param.Add("@HIS_BED_MODIFIEDTTM", bedCategoryMasterInfo.HIS_BED_MODIFIEDTTM);
                param.Add("@HospitalID", bedCategoryMasterInfo.HospitalID);
                param.Add("@ClinicID", bedCategoryMasterInfo.ClinicID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    retvalue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
                return retvalue;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
        }
        public long IsBedCategoryExists(string CategoryName, long HospitalId,long ClinicID)
        {
            long Result = 0;
            string spName = "IsBedCategoryExists";
            var param = new DynamicParameters();
            param.Add("@HIS_M_BedCategoryName", CategoryName);
            param.Add("@HospitalID", HospitalId);
            param.Add("@ClinicID", ClinicID);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
            {
                object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                if (RetValue != null)
                {
                    Result = Convert.ToInt64(RetValue);
                }
            }
            return Result;
        }
        public List<BedCategoryMasterInfo> GetAllBedCategoryByHospital(long HospitalID,long ClinicID)
        {
            List<BedCategoryMasterInfo> lstResult = new List<BedCategoryMasterInfo>();
            try
            {
                string spName = "GetAllBedCategoryByHospital";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<BedCategoryMasterInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<BedCategoryMasterInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public long GetBedCategoryRateByID(int BedCategoryID)
        {
            long Result = 0;
            string spName = "GetBedCategoryRateByID";
            var param = new DynamicParameters();
            param.Add("@CategoryID", BedCategoryID);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
            {
                object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                if (RetValue != null)
                {
                    Result = Convert.ToInt64(RetValue);
                }
            }
            return Result;
        }
        public int CreateNewBedMaster(BedMasterInfo bedMasterInfo)
        {
            int retvalue = 0;
            try
            {
                string spName = "CreateNewBedMaster";
                var param = new DynamicParameters();
                param.Add("@HIS_M_BEDCONCATALL", bedMasterInfo.HIS_M_BEDCONCATALL);
                param.Add("@HIS_M_BEDDESC", bedMasterInfo.HIS_M_BEDDESC);
                param.Add("@HIS_M_BED_CATEGORYID", bedMasterInfo.HIS_M_BED_CATEGORYID);
                param.Add("@HIS_M_BEDWARDID", bedMasterInfo.HIS_M_BEDWARDID);
                param.Add("@HIS_ISACTIVE", bedMasterInfo.HIS_ISACTIVE);
                param.Add("@HIS_BED_CREATEDBY", bedMasterInfo.HIS_BED_CREATEDBY);
                param.Add("@HIS_BED_CREATEDTTM", bedMasterInfo.HIS_BED_CREATEDTTM);
                param.Add("@HIS_BED_MODIFIEDBY", bedMasterInfo.HIS_BED_MODIFIEDBY);
                param.Add("@HIS_BED_MODIFIEDTTM", bedMasterInfo.HIS_BED_MODIFIEDTTM);
                param.Add("@HospitalID", bedMasterInfo.HospitalID);
                param.Add("@ClinicID", bedMasterInfo.ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    retvalue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
                return retvalue;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
        }
        public long IsBedNameExists(string BedName, long HospitalId, long ClinicID)
        {
            long Result = 0;
            string spName = "IsBedNameExists";
            var param = new DynamicParameters();
            param.Add("@HIS_M_BEDDESC", BedName);
            param.Add("@HospitalID", HospitalId);
            param.Add("@ClinicID", ClinicID);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
            {
                object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                if (RetValue != null)
                {
                    Result = Convert.ToInt64(RetValue);
                }
            }
            return Result;
        }
        public List<BedInfo> GetBedMasterByHospitalID(long HospitalID,long ClinicID)
        {
            List<BedInfo> lstResult = new List<BedInfo>();
            try
            {
                string spName = "GetBedMasterByHospitalID";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<BedInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<BedInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public List<string> BedNameFreeSearch(string SearchTearm, long HospitalID, long ClinicID)
        {
            List<string> lstResult = new List<string>();
            try
            {
                string spName = "BedNameFreeSearch";
                var param = new DynamicParameters();
                param.Add("@HIS_M_BEDDESC", SearchTearm);
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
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
        public int UpdateBedMasterByID(BedMasterInfo bedMasterInfo)
        {
            int retvalue = 0;
            try
            {
                string spName = "UpdateBedMasterByID";
                var param = new DynamicParameters();
                param.Add("@HIS_M_BEDID", bedMasterInfo.HIS_M_BEDID);
                param.Add("@HIS_M_BEDDESC", bedMasterInfo.HIS_M_BEDDESC);
                param.Add("@HIS_M_BED_CATEGORYID", bedMasterInfo.HIS_M_BED_CATEGORYID);
                param.Add("@HIS_M_BEDWARDID", bedMasterInfo.HIS_M_BEDWARDID);
                param.Add("@HIS_ISACTIVE", bedMasterInfo.HIS_ISACTIVE);
                param.Add("@HIS_BED_MODIFIEDBY", bedMasterInfo.HIS_BED_MODIFIEDBY);
                param.Add("@HIS_BED_MODIFIEDTTM", bedMasterInfo.HIS_BED_MODIFIEDTTM);


                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    retvalue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
                return retvalue;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
        }
        public List<BedInfo> GetBedMasterBySearch(long HospitalID, string SearchTearm,long ClinicID)
        {
            List<BedInfo> lstResult = new List<BedInfo>();
            try
            {
                string spName = "GetBedMasterBySearch";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@SearchTearm", SearchTearm);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<BedInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<BedInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public long GetActiveBedCount(long HospitalId, long ClinicID)
        {
            long Result = 0;
            string spName = "GetActiveBedCount";
            var param = new DynamicParameters();
            param.Add("@HospitalID", HospitalId);
            param.Add("@ClinicID", ClinicID);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
            {
                object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                if (RetValue != null)
                {
                    Result = Convert.ToInt64(RetValue);
                }
            }
            return Result;
        }
        public int UpdateBedCategory(BedCategoryMasterInfo bedCategoryMasterInfo)
        {
            int retvalue = 0;
            try
            {
                string spName = "UpdateBedCategory";
                var param = new DynamicParameters();
                param.Add("@HIS_M_BedCategoryName", bedCategoryMasterInfo.HIS_M_BedCategoryName);
                param.Add("@HIS_M_Category_Rate", bedCategoryMasterInfo.HIS_M_Category_Rate);
                param.Add("@HIS_BED_MODIFIEDBY", bedCategoryMasterInfo.HIS_BED_MODIFIEDBY);
                param.Add("@HIS_BED_MODIFIEDTTM", bedCategoryMasterInfo.HIS_BED_MODIFIEDTTM);
                param.Add("@HIS_M_BedCategoryID", bedCategoryMasterInfo.HIS_M_BedCategoryID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    retvalue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
                return retvalue;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
        }
        public List<BedMasterInfo> GetBedMasterDetailsByGender(string Gender, long HospitalID,long ClinicID)
        {
            List<BedMasterInfo> lstResult = new List<BedMasterInfo>();
            try
            {
                string spName = "GetBedMasterDetailsByGender";
                var param = new DynamicParameters();
                param.Add("@Gender", Gender);
                param.Add("@HospitalId", HospitalID);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<BedMasterInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<BedMasterInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        #region BedManagement - Habib
        public List<BedMasterInfo> GetBedDetailsByHospitalId(long HospitalID)
        {
            List<BedMasterInfo> lstResult = new List<BedMasterInfo>();
            try
            {
                string spName = "GetBedDetailsByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<BedMasterInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<BedMasterInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<AdmissionInfo> GetAdmissionDtlByID(int AdmitID, long HospitalID)
        {
            List<AdmissionInfo> list = new List<AdmissionInfo>();
            try
            {
                string spName = "GetAdmissionDtlByID";
                var param = new DynamicParameters();
                param.Add("@HIS_Pat_AdmissionID", AdmitID);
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
        public int InsertBedPatMovement(Bedmovement bedmovement)
        {
            int retvalue = 0;
            try
            {
                string spName = "InsertBedPatMovement";
                var param = new DynamicParameters();
                param.Add("@HIS_IP_ADMITID", bedmovement.HIS_IP_ADMITID);
                param.Add("@HIS_IP_BEDID", bedmovement.HIS_IP_BEDID);
                param.Add("@HIS_IP_BED_INDATE", bedmovement.HIS_IP_BED_INDATE);
                param.Add("@HIS_IP_BED_INTIME", bedmovement.HIS_IP_BED_INTIME);
                param.Add("@HIS_IP_BED_OUTDATE", bedmovement.HIS_IP_BED_OUTDATE);
                param.Add("@HIS_IP_BED_PRIMARY", bedmovement.HIS_IP_BED_PRIMARY);
                param.Add("@HIS_IP_BED_OUT_TIME", bedmovement.HIS_IP_BED_OUT_TIME);
                param.Add("@HIS_IP_BED_STAY_TIME", bedmovement.HIS_IP_BED_STAY_TIME);
                param.Add("@HIS_IP_BED_SECOND_BEDID", bedmovement.HIS_IP_BED_SECOND_BEDID);
                param.Add("@HIS_IP_TRANSFER_USERCODE", bedmovement.HIS_IP_TRANSFER_USERCODE);
                param.Add("@HIS_IP_TRANSACT_DTTIME", bedmovement.HIS_IP_TRANSACT_DTTIME);
                param.Add("@HIS_IP_IS_BEDMOVEMENT_Active", bedmovement.HIS_IP_IS_BEDMOVEMENT_Active);
                param.Add("@HIS_IP_CREATEDDATETIME", bedmovement.HIS_IP_CREATEDDATETIME);
                param.Add("@HIS_IP_CREATEDUSER", bedmovement.HIS_IP_CREATEDUSER);
                param.Add("@HIS_IP_MODIFIEDDATETIME", bedmovement.HIS_IP_MODIFIEDDATETIME);
                param.Add("@HIS_IP_MODIFIEDUSER", bedmovement.HIS_IP_MODIFIEDUSER);
                param.Add("@HospitalID", bedmovement.HospitalID);
                param.Add("@Comments", bedmovement.Comments);
                param.Add("@HIS_IP_MOVEMENT_TYPE", bedmovement.HIS_IP_MOVEMENT_TYPE);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    retvalue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
                return retvalue;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
        }
        public int UpdateBedPatMovement(Bedmovement bedmovement)
        {
            int retvalue = 0;
            try
            {
                string spName = "UpdateBedPatMovement";
                var param = new DynamicParameters();
                param.Add("@HIS_IP_ADMITID", bedmovement.HIS_IP_ADMITID);
                param.Add("@HIS_IP_BEDID", bedmovement.HIS_IP_BEDID);
                param.Add("@HIS_IP_BED_OUTDATE", bedmovement.HIS_IP_BED_OUTDATE);
                param.Add("@HIS_IP_BED_OUT_TIME", bedmovement.HIS_IP_BED_OUT_TIME);
                param.Add("@HIS_IP_MODIFIEDDATETIME", bedmovement.HIS_IP_MODIFIEDDATETIME);
                param.Add("@HIS_IP_MODIFIEDUSER", bedmovement.HIS_IP_MODIFIEDUSER);
                param.Add("@Comments", bedmovement.Comments);
                param.Add("@HIS_IP_MOVEMENT_TYPE", bedmovement.HIS_IP_MOVEMENT_TYPE);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    retvalue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
                return retvalue;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
        }
        public int GetStatusIDByDesc(string Description)
        {
            int Result = 0;
            string spName = "GetStatusIDByDesc";
            var param = new DynamicParameters();
            param.Add("@HIS_STATUSDesc", Description);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
            {
                object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                if (RetValue != null)
                {
                    Result = Convert.ToInt32(RetValue);
                }
            }
            return Result;
        }
        public int UpdateBedStatusByBedID(int StatusID, int BedID)
        {
            int retvalue = 0;
            try
            {
                string spName = "UpdateBedStatusByBedID";
                var param = new DynamicParameters();
                param.Add("@HIS_BED_STATUSID", StatusID);
                param.Add("@HIS_M_BEDID", BedID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    retvalue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
                return retvalue;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
        }
        public int UpdateIpAdmissionBedStatus(int AdmitID, int BedID, int SecondBedID)
        {
            int retvalue = 0;
            try
            {
                string spName = "UpdateIpAdmissionBedStatus";
                var param = new DynamicParameters();
                param.Add("@HIS_Pat_AdmissionID", AdmitID);
                param.Add("@HIS_Primary_BedID", BedID);
                param.Add("@HIS_Second_BedID", SecondBedID);
                param.Add("@HIS_CurrentBedID", BedID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    retvalue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
                return retvalue;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
        }
        public List<BedMasterInfo> GetAllBedByAdmitID(int AdmitID, long HospitalID,long ClinicID)
        {
            List<BedMasterInfo> lstResult = new List<BedMasterInfo>();
            try
            {
                string spName = "GetAllBedByAdmitID";
                var param = new DynamicParameters();
                param.Add("@HIS_IP_ADMITID", AdmitID);
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<BedMasterInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<BedMasterInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<AdmissionInfo> GetAllBedManagementPatients(long HospitalID,long ClinicID)
        {
            List<AdmissionInfo> list = new List<AdmissionInfo>();
            try
            {
                string spName = "GetAllBedManagementPatients";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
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
        #endregion

        #region ABdullah
        public List<BedMasterInfo> GetIPBedMasterDetails(long HospitalId,long ClinicID)
        {
            List<BedMasterInfo> lstResult = new List<BedMasterInfo>();
            try
            {
                string spName = "GetIPBedMasterDetails";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<BedMasterInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<BedMasterInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        /* public List<BedMasterInfo> GetWardWiseBeds(long HospitalId, string Ward, string Type) //full comment getwardwisebeds
         {
             List<BedMasterInfo> lstResult = new List<BedMasterInfo>();
             try
             {

                 string spName = "GetWardWiseBeds";
                 var param = new DynamicParameters();
                 param.Add("@HospitalId", HospitalId);
                 param.Add("@WardName", Ward);
                 param.Add("@Type", Type);
                 using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                 {
                     lstResult = db.Query<BedMasterInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<BedMasterInfo>();
                 }
             }
             catch (Exception ex)
             {
                 _errorlog.WriteErrorLog(ex.ToString());
             }
             return lstResult;
         }*/

        public List<BedMasterInfo> GetBedDetailsBySearch(long HospitalId, string Search, string BedDESC, string Category, string Ward, string Type, long ClinicID)
        {
            List<BedMasterInfo> lstResult = new List<BedMasterInfo>();
            try
            {
                if (BedDESC == null) //add new if condition start
                {
                    BedDESC = "";
                }//add new if condition end

                if (Search == null)
                {
                    Search = "";
                }
                string spName = "GetBedDetailsBySearch";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);
                param.Add("@BedDesc", BedDESC); // add new parm 
                param.Add("@Search", Search);
                param.Add("@CategoryName", Category);
                param.Add("@WardName", Ward);
                param.Add("@Type", Type);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<BedMasterInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<BedMasterInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public List<Patient> GetPatientDetailsByBeds(long HospitalID, long AdmissionId)
        {
            List<Patient> lstResult = new List<Patient>();
            try
            {
                string spName = "GetPatientDetailsByBed";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalID);
                param.Add("@AdmissionId", AdmissionId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<Patient>(spName, param, commandType: CommandType.StoredProcedure).AsList<Patient>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        #endregion

        #region IPBedResolve - Habib 23/06/2022
        public List<BedResolve> GetConflictBedsByAdmitID(int AdmitID, long HospitalID)
        {
            List<BedResolve> lstResult = new List<BedResolve>();
            try
            {
                string SpName = "GetConflictBedsByAdmitID";
                var param = new DynamicParameters();
                param.Add("@AdmitID", AdmitID);
                param.Add("@HospitalID", HospitalID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<BedResolve>(SpName, param, commandType: CommandType.StoredProcedure).AsList<BedResolve>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int CreateNewBedResolveDetail(IPBedResolveDetails iPBedResolveDetails)
        {
            int result = 0;
            try
            {
                string SpName = "CreateNewBedResolveDetail";
                var param = new DynamicParameters();
                param.Add("@HIS_IP_BED_MOVEMENTID", iPBedResolveDetails.HIS_IP_BED_MOVEMENTID);
                param.Add("@HIS_IP_ADMITID", iPBedResolveDetails.HIS_IP_ADMITID);
                param.Add("@HIS_IP_BEDID", iPBedResolveDetails.HIS_IP_BEDID);
                param.Add("@HIS_IP_BED_DATE", iPBedResolveDetails.HIS_IP_BED_DATE);
                param.Add("@HIS_IP_BED_TIME", iPBedResolveDetails.HIS_IP_BED_TIME);
                param.Add("@HIS_IP_BED_AMOUNT", iPBedResolveDetails.HIS_IP_BED_AMOUNT);
                param.Add("@IsActive", iPBedResolveDetails.IsActive);
                param.Add("@CREATEDUSER", iPBedResolveDetails.CREATEDUSER);
                param.Add("@CREATEDDATETIME", iPBedResolveDetails.CREATEDDATETIME);
                param.Add("@HospitalID", iPBedResolveDetails.HospitalID);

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
        public List<IPBedResolveDetails> GetIPBedResolveDetails(int AdmitID, long HospitalID)
        {
            List<IPBedResolveDetails> lstResult = new List<IPBedResolveDetails>();
            try
            {
                string SpName = "GetIPBedResolveDetails";
                var param = new DynamicParameters();
                param.Add("@AdmitID", AdmitID);
                param.Add("@HospitalID", HospitalID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<IPBedResolveDetails>(SpName, param, commandType: CommandType.StoredProcedure).AsList<IPBedResolveDetails>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<IPBedResolveDetails> GetIPBedResolveByMovement(int AdmitID, long HospitalID)
        {
            List<IPBedResolveDetails> lstResult = new List<IPBedResolveDetails>();
            try
            {
                string SpName = "GetIPBedResolveByMovement";
                var param = new DynamicParameters();
                param.Add("@AdmitID", AdmitID);
                param.Add("@HospitalID", HospitalID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<IPBedResolveDetails>(SpName, param, commandType: CommandType.StoredProcedure).AsList<IPBedResolveDetails>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        #endregion


        /* public List<BedMasterInfo> GetBedDetailsByBedNumber(long HospitalId, string Search)//RK // comment the get beddetailsbybednumber
         {
             List<BedMasterInfo> lstResult = new List<BedMasterInfo>();
             try
             {
                 if ( Search == null )
                 {
                     Search = "";
                 }
                 string spName = "GetBedDetailsByBedNumber";
                 var param = new DynamicParameters();
                 param.Add("@HospitalId", HospitalId);
                 param.Add("@Search", Search);
                 using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                 {
                     lstResult = db.Query<BedMasterInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<BedMasterInfo>();
                 }
             }
             catch (Exception ex)
             {
                 _errorlog.WriteErrorLog(ex.ToString());
             }
             return lstResult;
         }*/
    }
}
