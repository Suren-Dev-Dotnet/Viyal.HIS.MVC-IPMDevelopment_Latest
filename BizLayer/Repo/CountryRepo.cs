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
    public class CountryRepo : ICountryRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IErrorlog _errorlog;
        private readonly IConfiguration _configuration;
        public CountryRepo(IDBConnection dBConnection, IErrorlog errorlog, IConfiguration configuration)
        {
            _dBConnection = dBConnection;
            _errorlog = errorlog;
            _configuration = configuration;
        }
        public async Task<IEnumerable<CountryMaster>> GetAllCountry()
        {
            try
            {
                string spName = "GetAllCountry";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    var list = await db.QueryAsync<CountryMaster>(spName, null, commandType: CommandType.StoredProcedure);
                    return list;
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return null;
        }
        public int CreateNewCountry(CountryMaster countryMaster)
        {
            int retvalue = 0;
            try
            {
                string spName = "CreateNewCountry";
                var param = new DynamicParameters();
                param.Add("@CountryName", countryMaster.CountryName);
                param.Add("@CountryCode", countryMaster.CountryCode);
                param.Add("@CurrencyCode", countryMaster.CurrencyCode);
                param.Add("@MobileDigits", countryMaster.MobileDigits);
                param.Add("@CreatedDatetime", countryMaster.CreatedDatetime);
                param.Add("@ModifiedDatetime", countryMaster.ModifiedDatetime);
                param.Add("@CreatedUser", countryMaster.CreatedUser);
                param.Add("@ModifiedUser", countryMaster.ModifiedUser);
                param.Add("@IsActive", countryMaster.Isactive);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        retvalue = Convert.ToInt32(retValue);
                    }
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
        }
        public int UpdateCountry(CountryMaster countryMaster)
        {
            int retvalue = 0;
            try
            {
                string spName = "UpdateCountry";
                var param = new DynamicParameters();
                param.Add("@CountrySeqId", countryMaster.CountrySeqId);
                param.Add("@CountryName", countryMaster.CountryName);
                param.Add("@CountryCode", countryMaster.CountryCode);
                param.Add("@CurrencyCode", countryMaster.CurrencyCode);
                param.Add("@MobileDigits", countryMaster.MobileDigits);
                param.Add("@ModifiedDatetime", countryMaster.ModifiedDatetime);
                param.Add("@ModifiedUser", countryMaster.ModifiedUser);
                param.Add("@IsActive", countryMaster.Isactive);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    retvalue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
        }
        public string GetCountryNameByCode(string Countrycode)
        {
            string CountryName = "";
            try
            {
                string spName = "GetCountryNameByCode";
                var param = new DynamicParameters();
                param.Add("@Countrycode", Countrycode);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null && retValue.ToString() != "")
                        CountryName = retValue.ToString();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return CountryName;
        }
        public List<CountryMaster> GetCountryByName(string CountryName)
        {
            List<CountryMaster> lstResult = new List<CountryMaster>();
            try
            {
                string spName = "GetCountryByName";
                var param = new DynamicParameters();
                param.Add("@CountryName", CountryName);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CountryMaster>(spName, param, commandType: CommandType.StoredProcedure).AsList<CountryMaster>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<CountryMaster> GetCountryByCode(string CountryCode)
        {
            List<CountryMaster> lstResult = new List<CountryMaster>();
            try
            {
                string spName = "GetCountryByCode";
                var param = new DynamicParameters();
                param.Add("@CountryCode", CountryCode);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CountryMaster>(spName, param, commandType: CommandType.StoredProcedure).AsList<CountryMaster>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<CountryMaster> GetCurrencyCode(string CurrencyCode)
        {
            List<CountryMaster> lstResult = new List<CountryMaster>();
            try
            {
                string spName = "GetCurrencyCode";
                var param = new DynamicParameters();
                param.Add("@CurrencyCode", CurrencyCode);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CountryMaster>(spName, param, commandType: CommandType.StoredProcedure).AsList<CountryMaster>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int InsertnewCountry(string CountryName, string CountryCode, string Userid, string CreatedDatetime, string ModifiedDatetime)
        {
            int retvalue = 0;
            try
            {
                string spName = "CreateNewCountry";
                var param = new DynamicParameters();
                param.Add("@CountryName", CountryName);
                param.Add("@CountryCode", CountryCode);
                param.Add("@CurrencyCode", null);
                param.Add("@MobileDigits", 0);
                param.Add("@CreatedDatetime", CreatedDatetime);
                param.Add("@ModifiedDatetime", ModifiedDatetime);
                param.Add("@CreatedUser", Userid);
                param.Add("@ModifiedUser", Userid);
                param.Add("@IsActive", true);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        retvalue = Convert.ToInt32(retValue);
                    }
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
        }
    }
}
