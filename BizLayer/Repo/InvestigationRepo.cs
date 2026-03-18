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
    public class InvestigationRepo : IInvestigationRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IHISDBconnection _hISDBconnection;
        private readonly IErrorlog _errorlog;
        private readonly IConfiguration _configuration;

        public InvestigationRepo(IDBConnection dBConnection, IHISDBconnection hISDBconnection, IErrorlog errorlog, IConfiguration configuration)
        {
            _dBConnection = dBConnection;
            _hISDBconnection = hISDBconnection;
            _errorlog = errorlog;
            _configuration = configuration;
        }
        public async Task<IEnumerable<InvestigationMaster>> GetAllInvestigation(long Hospitalid)
        {
            try
            {
                string spName = "GetAllInvestigation";
                var param = new DynamicParameters();
                param.Add("@Hospitalid", Hospitalid);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    var list = await db.QueryAsync<InvestigationMaster>(spName, param, commandType: CommandType.StoredProcedure);
                    return list;
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return null;
        }
        public int CreateNewInvestigation(InvestigationMaster investigationMaster)
        {
            int retvalue = 0;
            try
            {
                string spName = "CreateNewInvestigationMaster";
                var param = new DynamicParameters();
                param.Add("@Investigation_Name", investigationMaster.Investigation_Name);
                param.Add("@Investigation_Rate", investigationMaster.Investigation_Rate);
                param.Add("@CreatedDatetime", investigationMaster.CreatedDatetime);
                param.Add("@ModifiedDatetime", investigationMaster.ModifiedDatetime);
                param.Add("@CreatedUser", investigationMaster.CreatedUser);
                param.Add("@ModifiedUser", investigationMaster.ModifiedUser);
                param.Add("@HospitalID", investigationMaster.HospitalID);
                param.Add("@IsActive", investigationMaster.Isactive);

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
        public int UpdateInvestigation(InvestigationMaster investigationMaster)
        {
            int retvalue = 0;
            try
            {
                string spName = "UpdateInvestigationMaster";
                var param = new DynamicParameters();
                param.Add("@Investigation_Seqid", investigationMaster.Investigation_Seqid);
                param.Add("@Investigation_Name", investigationMaster.Investigation_Name);
                param.Add("@Investigation_Rate", investigationMaster.Investigation_Rate);
                param.Add("@ModifiedDatetime", investigationMaster.ModifiedDatetime);
                param.Add("@ModifiedUser", investigationMaster.ModifiedUser);
                param.Add("@IsActive", investigationMaster.Isactive);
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
        public List<InvestPickHeader> GetInvestPickListHeaderSearch(string Search, string IsConnectedHIS, long Hospitalid)
        {
            List<InvestPickHeader> lstResult = new List<InvestPickHeader>();
            try
            {
                if (IsConnectedHIS == "0")
                {
                    string spName = "GetInvestPickListHeaderSearch";
                    var param = new DynamicParameters();
                    param.Add("@Search", Search);
                    param.Add("@HospitalID", Hospitalid);
                    using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                    {
                        lstResult = db.Query<InvestPickHeader>(spName, param,
                        commandType: CommandType.StoredProcedure).AsList<InvestPickHeader>();
                    }

                }
                else
                {
                    string spName = "GetInvestPickListSearch";
                    var param = new DynamicParameters();
                    param.Add("@Search", Search);
                    param.Add("@HospitalID", Hospitalid);
                    using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                    {
                        lstResult = db.Query<InvestPickHeader>(spName, param,
                        commandType: CommandType.StoredProcedure).AsList<InvestPickHeader>();
                    }

                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public bool GetConnectedHIS()
        {
            bool isResult = false;
            try
            {
                string spName = "CheckConnectedHIS";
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
