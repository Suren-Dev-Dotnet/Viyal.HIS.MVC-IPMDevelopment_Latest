using BizLayer.Interface;
using BizLayer.Utilities;
using System;
using System.Collections.Generic;
using System.Text;
using Dapper;
using BizLayer.Domain;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace BizLayer.Repo
{
    public class HolidayRepo: IHolidayRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IErrorlog _errorlog;
        private readonly IConfiguration _configuration;
        public HolidayRepo(IDBConnection dBConnection, IErrorlog errorlog,IConfiguration configuration)
        {
            _dBConnection = dBConnection;
            _errorlog = errorlog;
            _configuration = configuration;
        }

        public bool InsertHoliday(HolidayMaster holidaymaster)
        {
            try
            {
                string SpName = "InsertHoliday";
                DynamicParameters param = new DynamicParameters();
                param.Add("@HolidayName", holidaymaster.HolidayName);
                param.Add("@HolidayDate", holidaymaster.HolidayDate);
                param.Add("@Content", holidaymaster.Content);
                param.Add("@CreatedDateTime", holidaymaster.CreatedDateTime);
                param.Add("@CreatedUser", holidaymaster.CreatedUser);
                param.Add("@IsActive", holidaymaster.IsActive);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    db.ExecuteScalar<object>(SpName, param, commandType: CommandType.StoredProcedure);
                }

                return true;
            }
            catch(Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }

            return false;
        }

        public bool UpdateHoliday(HolidayMaster holidaymaster)
        {
            try
            {
                string SpName = "UpdateHoliday";
                DynamicParameters param = new DynamicParameters();
                param.Add("@HolidayId", holidaymaster.HolidayId);
                param.Add("@HolidayName", holidaymaster.HolidayName);
                param.Add("@HolidayDate", holidaymaster.HolidayDate);
                param.Add("@Content", holidaymaster.Content);
                param.Add("@ModifiedDateTime", holidaymaster.ModifiedDateTime);
                param.Add("@ModifiedUser", holidaymaster.ModifiedUser);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    db.ExecuteScalar<object>(SpName, param, commandType: CommandType.StoredProcedure);
                }

                return true;
            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }

            return false;
        }

        public bool DeleteHoliday(int HolidayId, bool IsActive)
        {
            try
            {
                string SpName = "FalseHoliday";
                DynamicParameters param = new DynamicParameters();
                param.Add("@HolidayId", HolidayId);
                param.Add("@IsActive", IsActive);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    db.ExecuteScalar<object>(SpName, param, commandType: CommandType.StoredProcedure);
                }

                return true;
            }
            catch(Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }

            return false;
        }

        public bool Check_HolidayExist(string HolidayName)
        {
            bool issucess = true;
            try
            {
                string SpName = "CheckHolidayExist";
                DynamicParameters param = new DynamicParameters();
                param.Add("@HolidayName", HolidayName);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object result = db.ExecuteScalar<object>(SpName, param, commandType: CommandType.StoredProcedure);
                    if (result != null)
                    {
                        issucess = false;
                    }
                }
                
            }
            catch(Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }
            return issucess;
        }
        public List<HolidayMaster> BindHolidayDetails()
        {
            List<HolidayMaster> lstholiday = new List<HolidayMaster>();
            try
            {
                string SpName = "GetHolidayDetails";

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstholiday = db.Query<HolidayMaster>(SpName, null,
                        commandType: CommandType.StoredProcedure).AsList<HolidayMaster>();
                }
                
            }
            catch(Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }

            return lstholiday;
        }

    }
}
