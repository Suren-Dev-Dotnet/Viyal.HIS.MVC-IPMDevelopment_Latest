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
    public class StateRepo : IStateRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IErrorlog _errorlog;
        private readonly IConfiguration _configuration;
        public StateRepo(IDBConnection dBConnection, IErrorlog errorlog, IConfiguration configuration)
        {
            _dBConnection = dBConnection;
            _errorlog = errorlog;
            _configuration = configuration;
        }
        public async Task<IEnumerable<StateMaster>> GetAllstate()
        {
            try
            {
                string spName = "getAllStateByID";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    var list = await db.QueryAsync<StateMaster>(spName, null, commandType: CommandType.StoredProcedure);
                    return list;
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return null;
        }
        public int CreateNewState(StateMaster stateMaster)
        {
            int retvalue = 0;
            try
            {
                string spName = "CreateNewState";
                var param = new DynamicParameters();
                param.Add("@CountrySeqID", stateMaster.CountrySeqID);
                param.Add("@StateName", stateMaster.StateName);
                param.Add("@StateCode", stateMaster.StateCode);
                param.Add("@CreatedDatetime", stateMaster.CreatedDatetime);
                param.Add("@ModifiedDatetime", stateMaster.ModifiedDatetime);
                param.Add("@CreatedUser", stateMaster.CreatedUser);
                param.Add("@ModifiedUser", stateMaster.ModifiedUser);
                param.Add("@IsActive", stateMaster.Isactive);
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
        public int UpdateState(StateMaster stateMaster)
        {
            int retvalue = 0;
            try
            {
                string spName = "UpdateState";
                var param = new DynamicParameters();
                param.Add("@StateSeqID", stateMaster.StateSeqID);
                param.Add("@CountrySeqID", stateMaster.CountrySeqID);
                param.Add("@StateName", stateMaster.StateName);
                param.Add("@StateCode", stateMaster.StateCode);
                param.Add("@ModifiedDatetime", stateMaster.ModifiedDatetime);
                param.Add("@ModifiedUser", stateMaster.ModifiedUser);
                param.Add("@IsActive", stateMaster.Isactive);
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
        public int InsertnewState(string StateName, int CountryID, string Userid, string CreatedDatetime, string ModifiedDatetime)
        {
            int retvalue = 0;
            try
            {
                string spName = "CreateNewState";
                var param = new DynamicParameters();
                param.Add("@CountrySeqID", CountryID);
                param.Add("@StateName", StateName);
                param.Add("@StateCode", null);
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
        public List<StateMaster> GetStateByName(string StateName)
        {
            List<StateMaster> lstResult = new List<StateMaster>();
            try
            {
                string spName = "GetStateByName";
                var param = new DynamicParameters();
                param.Add("@StateName", StateName);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<StateMaster>(spName, param,
                   commandType: CommandType.StoredProcedure).AsList<StateMaster>();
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
