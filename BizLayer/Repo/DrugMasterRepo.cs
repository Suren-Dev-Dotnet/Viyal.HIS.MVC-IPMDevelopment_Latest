using BizLayer.Interface;
using BizLayer.Utilities;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;
using BizLayer.Domain;
using Dapper;
using System.Data;
using System.Data.SqlClient;

namespace BizLayer.Repo
{
    public class DrugMasterRepo:IDrugRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IConfiguration _configuration;
        private readonly IErrorlog _errorlog;
        public DrugMasterRepo(IDBConnection dBConnection, IConfiguration configuration, IErrorlog errorlog)
        {
            _dBConnection = dBConnection;
            _configuration = configuration;
            _errorlog = errorlog;
        }
        public long CreateNewDrug(DrugMasterInfo drugMasterInfo)
        {
            long Result = 0;
            try
            {
                string drug = drugMasterInfo.DrugName.Trim();
                string SpName = "CreateNewDrug";
                var param = new DynamicParameters();
                param.Add("@DrugName", drug);
                param.Add("@Category", drugMasterInfo.Category);
                param.Add("@Uom", drugMasterInfo.Uom);
                param.Add("@Gst", drugMasterInfo.Gst);
                param.Add("@ScheduleType", drugMasterInfo.ScheduleType);
                param.Add("@HSnCode", drugMasterInfo.HSnCode);
                param.Add("@Company", drugMasterInfo.Company);
                param.Add("@Type", drugMasterInfo.Type);
                param.Add("@CreateUser", drugMasterInfo.CreateUser);
                param.Add("@ModifieDatetime",drugMasterInfo.ModifieDatetime);
                param.Add("@ModifedUser", drugMasterInfo.ModifedUser);
                param.Add("@IsActive", drugMasterInfo.IsActive);
                param.Add("@HospitalID", drugMasterInfo.HospitalID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(SpName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        Result = Convert.ToInt64(retValue);
                        CreateNewCommonDrug(drugMasterInfo);
                    }
                }
                
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public long CreateNewCommonDrug(DrugMasterInfo drugMasterInfo)
        {
            long Result = 0;
            try
            {
                string drug = drugMasterInfo.DrugName.Trim();
                string sp = "CheckCommonDrug";
                var parameter = new DynamicParameters();
                parameter.Add("@DrugName", drug);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue1 = db.ExecuteScalar(sp, parameter, commandType: CommandType.StoredProcedure);
                    if (retValue1 == null || Convert.ToInt32(retValue1) == 0)
                    {
                        string SpName = "CreateNewCommonDrug";
                        var param = new DynamicParameters();
                        param.Add("@DrugName", drug);
                        param.Add("@Category", drugMasterInfo.Category);
                        param.Add("@Uom", drugMasterInfo.Uom);
                        param.Add("@Gst", drugMasterInfo.Gst);
                        param.Add("@ScheduleType", drugMasterInfo.ScheduleType);
                        param.Add("@HSnCode", drugMasterInfo.HSnCode);
                        param.Add("@Company", drugMasterInfo.Company);
                        param.Add("@Type", drugMasterInfo.Type);
                        param.Add("@CreateUser", drugMasterInfo.CreateUser);
                        param.Add("@ModifieDatetime", drugMasterInfo.ModifieDatetime);
                        param.Add("@ModifedUser", drugMasterInfo.ModifedUser);
                        param.Add("@IsActive", drugMasterInfo.IsActive);
                        param.Add("@HospitalID", drugMasterInfo.HospitalID);
                        using (IDbConnection db1 = new SqlConnection(_configuration.GetConnectionString("Emr")))
                        {
                            object retValue = db1.ExecuteScalar<object>(SpName, param, commandType: CommandType.StoredProcedure);
                            if (retValue != null)
                            {
                                Result = Convert.ToInt64(retValue);
                            }
                        }
                    }
                }
               
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public List<string> SearchCategoryByText(string Search)
        {
            List<string> lstResult = new List<string>();
            try
            {
                string spName = "SearchCategoryByText";
                var param = new DynamicParameters();
                param.Add("@FreeText", Search);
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
        public List<string> SearchUomByText(string Search)
        {
            List<string> lstResult = new List<string>();
            try
            {
                string spName = "SearchUomByText";
                var param = new DynamicParameters();
                param.Add("@FreeText", Search);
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
        public List<string> ScheduleTypeByText(string Search)
        {
            List<string> lstResult = new List<string>();
            try
            {
                string spName = "ScheduleTypeByText";
                var param = new DynamicParameters();
                param.Add("@FreeText", Search);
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
        public List<string> CompanyByText(string Search)
        {
            List<string> lstResult = new List<string>();
            try
            {
                string spName = "CompanyByText";
                var param = new DynamicParameters();
                param.Add("@FreeText", Search);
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
        public List<string> TypeByText(string Search)
        {
            List<string> lstResult = new List<string>();
            try
            {
                string spName = "TypeByText";
                var param = new DynamicParameters();
                param.Add("@FreeText", Search);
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
        public List<DrugMasterInfo> GetDrugTop100(long HospitalID)
        {
            List<DrugMasterInfo> lstResult = new List<DrugMasterInfo>();
            try
            {
                string spName = "GetDrugTop100";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<DrugMasterInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<DrugMasterInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<DrugMasterInfo> GetDrugBySearch(string Search, long HospitalID)
        {
            List<DrugMasterInfo> lstResult = new List<DrugMasterInfo>();
            try
            {
                string spName = "GetDrugBySearch";
                var param = new DynamicParameters();
                param.Add("@FreeText", Search);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<DrugMasterInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<DrugMasterInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public long UpdateDrugMaster(DrugMasterInfo drugMasterInfo)
        {
            long Result = 0;
            try
            {
                string SpName = "UpdateDrugMaster";
                var param = new DynamicParameters();
                param.Add("@SeqID", drugMasterInfo.SeqID);
                param.Add("@DrugName", drugMasterInfo.DrugName);
                param.Add("@Category", drugMasterInfo.Category);
                param.Add("@Uom", drugMasterInfo.Uom);
                param.Add("@Gst", drugMasterInfo.Gst);
                param.Add("@ScheduleType", drugMasterInfo.ScheduleType);
                param.Add("@HSnCode", drugMasterInfo.HSnCode);
                param.Add("@Company", drugMasterInfo.Company);
                param.Add("@Type", drugMasterInfo.Type);
                param.Add("@ModifieDatetime", drugMasterInfo.ModifieDatetime);
                param.Add("@ModifedUser", drugMasterInfo.ModifedUser);
                param.Add("@HospitalID", drugMasterInfo.HospitalID);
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
        public List<DrugMasterInfo> GetMasterDrugBySearch(string FreeText,long HospitalID)
        {
            List<DrugMasterInfo> lstResult = new List<DrugMasterInfo>();
            try
            {
                string spName = "GetMasterDrugBySearch";
                var param = new DynamicParameters();
                param.Add("@FreeText", FreeText);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<DrugMasterInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<DrugMasterInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public bool GetConnectedPharmacy()
        {
            bool isResult = false;
            try
            {
                string spName = "IsConnectedPharmacy";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, null, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        bool getval = Convert.ToBoolean(retValue);
                        if (getval == true)
                            isResult = true;
                        else
                            isResult = false;
                    }
                }
                
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
        public bool GetConnectedMediview()
        {
            bool isResult = false;
            try
            {
                string spName = "IsConnectedMediview";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, null, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        bool getval = Convert.ToBoolean(retValue);
                        if (getval == true)
                            isResult = true;
                        else
                            isResult = false;
                    }
                }
                
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
    }
}
