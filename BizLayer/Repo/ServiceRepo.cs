using BizLayer.Domain;
using BizLayer.Interface;
using BizLayer.Utilities;
using System;
using System.Collections.Generic;
using System.Text;
using Dapper;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace BizLayer.Repo
{
    public class ServiceRepo:IServiceRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IErrorlog _errorlog;
        private readonly IConfiguration _configuration;
        public ServiceRepo(IDBConnection dBConnection, IErrorlog errorlog,IConfiguration configuration)
        {
            _dBConnection = dBConnection;
            _errorlog = errorlog;
            _configuration = configuration;
        }
        #region Habib
        public List<ServiceMaster> GetServiceByHospitalID(int HospitalId)
        {
            List<ServiceMaster> list = new List<ServiceMaster>();
            try
            {
                string spName = "GetAllServiceByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<ServiceMaster>(spName, param, commandType: CommandType.StoredProcedure).AsList<ServiceMaster>();
                }

            }
            catch(Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }

            return list;
        }

        public List<ServiceMaster> GetAllService()
        {
            List<ServiceMaster> list = new List<ServiceMaster>();
            try
            {
                string spName = "GetAllService";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<ServiceMaster>(spName, null, commandType: CommandType.StoredProcedure).AsList<ServiceMaster>();
                }

            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }

            return list;
        }

        public List<ServiceTestMaster> GetTestListByServiceId(int HospitalId, int ServiceId)
        {
            List<ServiceTestMaster> lsttest = new List<ServiceTestMaster>();
            try
            {
                string SpName = "GetTestAsList";
                DynamicParameters param = new DynamicParameters();
                param.Add("@ServiceId", ServiceId);
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lsttest = db.Query<ServiceTestMaster>(SpName, param,commandType: CommandType.StoredProcedure).AsList<ServiceTestMaster>();
                }
            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }

            return lsttest;
        }
        public List<ServiceTestMaster> GetAllTestByHospitalId(int HospitalId)
        {
            List<ServiceTestMaster> lsttest = new List<ServiceTestMaster>();
            try
            {
                string SpName = "GetAllTestByHospitalId";
                DynamicParameters param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lsttest = db.Query<ServiceTestMaster>(SpName,param,commandType: CommandType.StoredProcedure).AsList<ServiceTestMaster>();
                }

            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }

            return lsttest;
        }
        public DataSet BindTestByService(int HospitalId, int ServiceId, int PageIndex, int PageSize)
        {
            DataSet ds = new DataSet();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("GetTestByService", con);
                    cmd.CommandTimeout = 0;
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlParameter[] param = new SqlParameter[5];
                    param[0] = new SqlParameter("@PageSize", PageSize);
                    param[1] = new SqlParameter("@PageIndex", PageIndex);
                    param[2] = new SqlParameter("@RecordCount", SqlDbType.BigInt);
                    param[2].Direction = ParameterDirection.Output;
                    param[3] = new SqlParameter("@HospitalId", HospitalId);
                    param[4] = new SqlParameter("@ServiceId", ServiceId);

                    cmd.Parameters.AddRange(param);
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);

                    sda.Fill(ds);

                    if (ds.Tables.Count > 0)
                    {
                        ds.Tables[0].TableName = "ServiceTest";
                        DataTable dt = new DataTable("Pager");
                        dt.Columns.Add("PageIndex");
                        dt.Columns.Add("PageSize");
                        dt.Columns.Add("RecordCount");
                        dt.Rows.Add();
                        dt.Rows[0]["PageIndex"] = PageIndex;
                        dt.Rows[0]["PageSize"] = PageSize;
                        dt.Rows[0]["RecordCount"] = param[2].Value.ToString();
                        ds.Tables.Add(dt);
                    }
                }
            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }

            ////finally
            ////{
            ////    con.Close();
            ////}
            return ds;
        }
        public int GetMaxServiceId(string HospitalID)
        {
            int MaxServiceId = 0;
            try
            {
                string SpName = "GetMaxServiceId";
                DynamicParameters param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(SpName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        MaxServiceId = Convert.ToInt32(retValue);
                }
            }
            catch(Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }

            return MaxServiceId;
        }
        public int GetMaxTestId(string HospitalID)
        {
            int MaxTestId = 0;
            try
            {
                string SpName = "GetMaxTestId";
                DynamicParameters param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(SpName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        MaxTestId = Convert.ToInt32(retValue);
                }
            }
            catch(Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }

            return MaxTestId;
        }
        public void SaveService(ServiceMaster servicemaster)
        {
            try
            {
                string SpName = "InsertService";
                DynamicParameters param = new DynamicParameters();
                param.Add("@ServiceId", servicemaster.ServiceId);
                param.Add("@ServiceName", servicemaster.ServiceName);
                param.Add("@ServiceShortCode", servicemaster.ServiceShortCode);
                param.Add("@ServiceAlias", servicemaster.ServiceAlias);
                param.Add("@IsActive", servicemaster.IsActive);
                param.Add("@HospitalID", servicemaster.HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    db.ExecuteScalar<object>(SpName, param, commandType: CommandType.StoredProcedure);
                }

                UpdateServiceId_HospitalMaster(servicemaster.ServiceId,servicemaster.HospitalID);
            }
            catch(Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }
        }
        private void UpdateServiceId_HospitalMaster(int ServiceId,string HospitalID)
        {
            try
            {
                string SpName = "UpdateServiceId_HospitalMaster";
                DynamicParameters param = new DynamicParameters();
                param.Add("@ServiceId", ServiceId);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    db.ExecuteScalar<object>(SpName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch(Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());

            }
        }
        public int SaveTestByService(ServiceTestMaster testmaster)
        {
            int value = 0;
            try
            {
                string SpName = "InsertTestByService";
                DynamicParameters param = new DynamicParameters();
                param.Add("@ServiceId", testmaster.ServiceId);
                //param.Add("@TestId", testmaster.TestId);
                param.Add("@TestName", testmaster.TestName);
                param.Add("@TestShortCode", testmaster.TestShortCode);
                param.Add("@TestAlias", testmaster.TestAliasNames);
                param.Add("@TestIsActive", testmaster.TestActive);
                param.Add("@EnableQty", testmaster.QTY_Enable);
                param.Add("@EnableRate", testmaster.RATE_Enable);
                param.Add("@CreatedDateTime", testmaster.CreatedDateTime);
                param.Add("@HospitalID", testmaster.HospitalID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(SpName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        value = Convert.ToInt32(retValue);
                }
            }
            catch(Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }
            return value;
        }
        public void InsertTestRate(ServiceTestMaster testmaster)
        {
            try
            {
                string SpName = "InsertTestRate";
                DynamicParameters param = new DynamicParameters();
                param.Add("@ServiceId", testmaster.ServiceId);
                param.Add("@TestId", testmaster.TestId);
                param.Add("@TestRateCommon", testmaster.TestRateCommon);
                param.Add("@RateCommonCreatDt", testmaster.CreatedDateTime);
                param.Add("@TestIsActive", testmaster.TestActive);
                param.Add("@HospitalID", testmaster.HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    db.ExecuteScalar<object>(SpName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch(Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }
        }
        public void UpdateTestByService(ServiceTestMaster testmaster)
        {
            try
            {
                string SpName = "UpdateTestByService";
                DynamicParameters param = new DynamicParameters();
                param.Add("@ServiceId", testmaster.ServiceId);
                param.Add("@TestId", testmaster.TestId);
                param.Add("@TestName", testmaster.TestName);
                param.Add("@TestShortCode", testmaster.TestShortCode);
                param.Add("@TestAlias", testmaster.TestAliasNames);
                param.Add("@TestIsActive", testmaster.TestActive);
                param.Add("@EnableQty", testmaster.QTY_Enable);
                param.Add("@EnableRate", testmaster.RATE_Enable);
                param.Add("@HospitalID", testmaster.HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    db.ExecuteScalar<object>(SpName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }
        }
        public void UpdateTestRate(ServiceTestMaster testmaster)
        {
            try
            {
                string SpName = "UpdateTestRate";
                DynamicParameters param = new DynamicParameters();
                param.Add("@ServiceId", testmaster.ServiceId);
                param.Add("@TestId", testmaster.TestId);
                param.Add("@TestRateCommon", testmaster.TestRateCommon);
                param.Add("@TestIsActive", testmaster.TestActive);
                param.Add("@HospitalID", testmaster.HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    db.ExecuteScalar<object>(SpName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch(Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }
        }
        public void UpdateHospitalMaster(int TestId,string HospitalID)
        {
            try
            {
                string SpName = "UpdateTestidHospitalMaster";
                DynamicParameters param = new DynamicParameters();
                param.Add("@TestId", TestId);
                param.Add("@HospitalID", HospitalID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    db.ExecuteScalar<object>(SpName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch(Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }
        }
        public bool CheckService_Exist(string ServiceName,string HospitalId)
        {
            bool Service_Exist = false;
            string Exist_ServiceName;
            try
            {
                string SpName = "CheckService_Exist";
                DynamicParameters param = new DynamicParameters();
                param.Add("@ServiceName", ServiceName);
                param.Add("@HospitalID", HospitalId);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    Exist_ServiceName = db.ExecuteScalar<object>(SpName, param, commandType: CommandType.StoredProcedure).ToString();
                }

                if (Exist_ServiceName != "" && Exist_ServiceName != null)
                {
                    Service_Exist = true;
                }
            }
            catch(Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }

            return Service_Exist;
        }
        #endregion
    }
}
