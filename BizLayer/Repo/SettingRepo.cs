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
    public class SettingRepo : ISettingRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IConfiguration _configuration;
        private readonly IErrorlog _errorlog;
        public SettingRepo(IDBConnection dBConnection, IConfiguration configuration, IErrorlog errorlog)
        {
            _dBConnection = dBConnection;
            _configuration = configuration;
            _errorlog = errorlog;
        }
        public DataTable GetAllReportConfig()
        {
            DataTable dtResult = new DataTable();
            try
            {
                Common common = new Common(_dBConnection, _configuration, _errorlog);
                string spname = "GetVisitConfigDetails";
                dtResult = common.Getdatatabledata(spname);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return dtResult;
        }
        public DataTable GetCollectionReportConfig()
        {
            DataTable dtResult = new DataTable();
            try
            {
                Common common = new Common(_dBConnection, _configuration, _errorlog);
                string spname = "GetCollectionReportConfig";
                dtResult = common.Getdatatabledata(spname);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return dtResult;
        }
        public bool UpdateConfigDetails(long ReportSeqid, string ReportName, bool IsActive)
        {
            bool isResult = false;
            try
            {
                string spName = "UpdateConfigDetails";
                var param = new DynamicParameters();
                param.Add("@ReportSeqID", ReportSeqid);
                param.Add("@Report_Name", ReportName);
                param.Add("@IsActive", IsActive);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    isResult = true;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
        public bool UpdateAllConfigDetails(long ReportSeqid, string ReportName, bool AllIsActive)
        {
            bool isResult = false;
            try
            {
                string spName = "UpdateAllConfigDetails";
                var param = new DynamicParameters();
                param.Add("@ReportSeqID", ReportSeqid);
                param.Add("@Report_Name", ReportName);
                param.Add("@IsActive", AllIsActive);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                }

                isResult = true;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
        public bool UpdateCollectionConfigDetails(long ReportSeqid, string ReportName, bool IsActive)
        {
            bool isResult = false;
            try
            {
                string spName = "UpdateCollectionConfigDetails";
                var param = new DynamicParameters();
                param.Add("@ReportSeqID", ReportSeqid);
                param.Add("@Report_Name", ReportName);
                param.Add("@IsActive", IsActive);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param,
                    commandType: CommandType.StoredProcedure);
                }

                isResult = true;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
        public DataTable GetAllDiagnosisReportConfig()
        {
            DataTable dtResult = new DataTable();
            try
            {
                Common common = new Common(_dBConnection, _configuration, _errorlog);
                string spname = "GetAllDiagnosisReportConfig";
                dtResult = common.Getdatatabledata(spname);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return dtResult;
        }
        public bool GetAllDiagnosisReportConfig(long ReportSeqid, string ReportName, bool AllIsActive)
        {
            bool isResult = false;
            try
            {
                string spName = "UpdateGetAllDiagnosisReportConfig";
                var param = new DynamicParameters();
                param.Add("@ReportSeqID", ReportSeqid);
                param.Add("@Report_Name", ReportName);
                param.Add("@IsActive", AllIsActive);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                }

                isResult = true;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
    }
}
