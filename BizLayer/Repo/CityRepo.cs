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
    public class CityRepo : ICityRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IErrorlog _errorlog;
        private readonly IConfiguration _configuration;
        public CityRepo(IDBConnection dBConnection, IErrorlog errorlog, IConfiguration configuration)
        {
            _dBConnection = dBConnection;
            _errorlog = errorlog;
            _configuration = configuration;
        }
        public async Task<IEnumerable<CityMaster>> GetAllcity()
        {
            try
            {
                string spName = "getAllCityMaster";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    var list = await db.QueryAsync<CityMaster>(spName, null, commandType: CommandType.StoredProcedure);
                    return list;
                }


            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return null;
        }
        public int CreateNewCity(CityMaster cityMaster)
        {
            int retvalue = 0;
            try
            {
                string spName = "CreateNewCity";
                var param = new DynamicParameters();
                param.Add("@CountrySeqID", cityMaster.CountrySeqID);
                param.Add("@StateSeqID", cityMaster.StateSeqID);
                param.Add("@CityName", cityMaster.CityName);
                param.Add("@CityCode", cityMaster.CityCode);
                param.Add("@CreatedDatetime", cityMaster.CreatedDatetime);
                param.Add("@ModifiedDatetime", cityMaster.ModifiedDatetime);
                param.Add("@CreatedUser", cityMaster.CreatedUser);
                param.Add("@ModifiedUser", cityMaster.ModifiedUser);
                param.Add("@IsActive", cityMaster.Isactive);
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
        public int UpdateCity(CityMaster cityMaster)
        {
            int retvalue = 0;
            try
            {
                string spName = "UpdateCity";
                var param = new DynamicParameters();
                param.Add("@CitySeqID", cityMaster.CitySeqID);
                param.Add("@CountrySeqID", cityMaster.CountrySeqID);
                param.Add("@StateSeqID", cityMaster.StateSeqID);
                param.Add("@CityName", cityMaster.CityName);
                param.Add("@CityCode", cityMaster.CityCode);
                param.Add("@ModifiedDatetime", cityMaster.ModifiedDatetime);
                param.Add("@ModifiedUser", cityMaster.ModifiedUser);
                param.Add("@IsActive", cityMaster.Isactive);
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
        public int InsertnewCity(string CityName, int CountryID, int StateID, string Userid, string CreatedDatetime, string ModifiedDatetime)
        {
            int retvalue = 0;
            try
            {
                string spName = "CreateNewCity";
                var param = new DynamicParameters();
                param.Add("@CountrySeqID", CountryID);
                param.Add("@StateSeqID", StateID);
                param.Add("@CityName", CityName);
                param.Add("@CityCode", null);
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
        public List<CityMaster> GetCityByName(string CityName)
        {
            List<CityMaster> lstResult = new List<CityMaster>();
            try
            {
                string spName = "GetCityByName";
                var param = new DynamicParameters();
                param.Add("@CityName", CityName);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CityMaster>(spName, param,
                    commandType: CommandType.StoredProcedure).AsList<CityMaster>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<CityMaster> GetCityByCode(string CityCode)
        {
            List<CityMaster> lstResult = new List<CityMaster>();
            try
            {
                string spName = "GetCityByCode";
                var param = new DynamicParameters();
                param.Add("@CityCode", CityCode);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CityMaster>(spName, param,
                         commandType: CommandType.StoredProcedure).AsList<CityMaster>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
    }
}
