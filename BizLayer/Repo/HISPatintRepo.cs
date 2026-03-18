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
    public class HISPatintRepo : IHISPatientRepo
    {
        private readonly IHISDBconnection _dBConnection;
        private readonly IConfiguration _configuration;
        private readonly IErrorlog _errorlog;

        public HISPatintRepo(IHISDBconnection dBConnection, IConfiguration configuration, IErrorlog errorlog)
        {
            _dBConnection = dBConnection;
            _configuration = configuration;
            _errorlog = errorlog;
        }
        public async Task<IEnumerable<HISPatient>> GetAllHISPatientByDate(string StdateTime, string Endatetime)
        {
            try
            {
                string spName = "GetAllPatienByDate";
                var param = new DynamicParameters();
                param.Add("@StartDate", StdateTime);
                param.Add("@EndDate", Endatetime);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("HIS")))
                {
                    var list = await db.QueryAsync<HISPatient>(spName, param, commandType: CommandType.StoredProcedure);
                    return list;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
                return null;
            }
        }
        public async Task<IEnumerable<HISPatient>> GetTop500HISPatient()
        {
            try
            {
                string spName = "GetTop500Patient";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("HIS")))
                {
                    var list = await db.QueryAsync<HISPatient>(spName, null, commandType: CommandType.StoredProcedure);
                    return list;
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
                return null;
            }

        }
        public async Task<IEnumerable<HISPatient>> GetAllPatientByPageIndex(int PageIndex, int PageSize, string Fromdate, string Todate)
        {
            try
            {
                string spName = "GetAllPatientByPageIndex";
                var param = new DynamicParameters();
                param.Add("@PageIndex", PageIndex);
                param.Add("@PageSize", PageSize);
                param.Add("@Fromdate", Fromdate);
                param.Add("@Todate", Todate);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("HIS")))
                {
                    var list = await db.QueryAsync<HISPatient>(spName, param, commandType: CommandType.StoredProcedure);
                    return list;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
                return null;
            }
        }
        public List<HISPatient> GetAllPatientByToday(string Fromdate, string Todate, long Doctorid)
        {
            try
            {
                string spName = "GetAllPatientByToday";
                var param = new DynamicParameters();
                param.Add("@Fromdate", Fromdate);
                param.Add("@Todate", Todate);
                param.Add("@Doctorid", Doctorid);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("HIS")))
                {
                    var list = db.Query<HISPatient>(spName, param, commandType: CommandType.StoredProcedure).AsList<HISPatient>();
                    return list;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
                return null;
            }
        }
        public List<HISPatient> GetAllPatientByTodayBySearch(string Fromdate, string Todate, string SearchTerm, long Doctorid)
        {
            try
            {
                string spName = "GetAllPatientByTodayBySearch";
                var param = new DynamicParameters();
                param.Add("@Fromdate", Fromdate);
                param.Add("@Todate", Todate);
                param.Add("@SearchTerm", SearchTerm);
                param.Add("@Doctorid", Doctorid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("HIS")))
                {
                    var list = db.Query<HISPatient>(spName, param, commandType: CommandType.StoredProcedure).AsList<HISPatient>();
                    return list;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
                return null;
            }
        }
    }
}
