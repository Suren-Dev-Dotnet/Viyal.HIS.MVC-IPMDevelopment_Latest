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
using Microsoft.Extensions.Configuration;

namespace BizLayer.Repo
{
    public class RegisterRepo:IRegisterRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IErrorlog _errorlog;
        private readonly IConfiguration _configuration;

        public RegisterRepo(IDBConnection dBConnection,IErrorlog errorlog,IConfiguration configuration)
        {
            _dBConnection = dBConnection;
            _errorlog = errorlog;
            _configuration = configuration;
        }
        public bool CreateNewRegister(Registration registration)
        {
            bool isResult = false;
            try
            {
                string spName = "CreateNewRegister";
                var param = new DynamicParameters();
                param.Add("@AdminUsername", Encrypt_Decrypt.Encrypt(registration.AdminUsername));
                param.Add("@AdminUserid", Encrypt_Decrypt.Encrypt(registration.AdminUserid));
                param.Add("@AdminPassword", Encrypt_Decrypt.Encrypt(registration.AdminPassword));
                param.Add("@AdminEmailid", Encrypt_Decrypt.Encrypt(registration.AdminEmailid));
                param.Add("@ContactNumber", registration.ContactNumber);
                param.Add("@ActivationKey", registration.ActivationKey);
                param.Add("@ModifiedDatetime", registration.ModifiedDatetime);
                param.Add("@CreatedUser", registration.CreatedUser);
                param.Add("@ModifiedUser", registration.ModifiedUser);
                param.Add("@IsActive", registration.IsActive);
                param.Add("@Hospitalid", registration.Hospitalid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        isResult = true;
                }
                
            }
            catch(Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
        public long GetHospitalID(string Hosname)
        {
            long validate = 0;
            try
            {
                var param = new DynamicParameters();
                param.Add("@Hosname", Hosname);
                string spName = "CheckExistHospital";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        validate = Convert.ToInt32(retValue);
                }
                
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return validate;
        }
    }
}
