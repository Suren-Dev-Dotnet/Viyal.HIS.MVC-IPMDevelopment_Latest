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

namespace BizLayer.Repo
{
    public class MobileUserRepo:IMobileUserRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IConfiguration _configuration;
        private readonly IErrorlog _errorlog;
        public MobileUserRepo(IDBConnection dBConnection, IConfiguration configuration, IErrorlog errorlog)
        {
            _dBConnection = dBConnection;
            _configuration = configuration;
            _errorlog = errorlog;
        }
        public int CreateNewMobileUser(MobileUserInfo mobileUser)
        {
            int Result = 0;
            try
            {
                string spName = "CreateNewMobileUser";
                var param = new DynamicParameters();
                param.Add("@FirstName", mobileUser.FirstName);
                param.Add("@LastName", mobileUser.LastName);
                param.Add("@Gender", mobileUser.Gender);
                param.Add("@MobileNo", mobileUser.MobileNo);
                param.Add("@Email", mobileUser.Email);
                param.Add("@IsActive", mobileUser.IsActive);
                param.Add("@UserType", mobileUser.UserType);
                param.Add("@City", mobileUser.City);
                param.Add("@ZipCode", mobileUser.ZipCode);
                param.Add("@CreateDatetime", mobileUser.CreateDatetime);
                param.Add("@Age", mobileUser.Age);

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
        public bool IsUserAlreadyExist(long MobileNo)
        {
            bool IsSuccess = false;
            try
            {
                string SpName = "IsUserAlreadyExist";
                var param = new DynamicParameters();
                param.Add("@MobileNo", MobileNo);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(SpName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        int Result = Convert.ToInt32(retValue);
                        IsSuccess = Result > 0;
                    }
                }
                
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return IsSuccess;
        }
        public MobileUserInfo GetMobileUserInfoByMobile(long MobileNo)
        {
            MobileUserInfo mobileUserInfo = new MobileUserInfo();
            try
            {
                string spName = "GetMobileUserByPhone";
                var parm = new DynamicParameters();
                parm.Add("@MobileNo", MobileNo);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    mobileUserInfo = db.QuerySingle<MobileUserInfo>(spName, parm, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return mobileUserInfo;
        }
        public bool CheckMobileUserLogin(long MobileNo)
        {
            bool IsSuccess = false;
            try
            {
                string SpName = "CheckMobileUserLogin";
                var param = new DynamicParameters();
                param.Add("@MobileNo", MobileNo);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(SpName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        int Result = Convert.ToInt32(retValue);
                        IsSuccess = Result > 0;
                    }
                }
                
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return IsSuccess;
        }
    }
}
