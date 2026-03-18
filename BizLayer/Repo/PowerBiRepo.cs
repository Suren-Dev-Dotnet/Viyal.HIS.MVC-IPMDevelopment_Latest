using BizLayer.Domain;
using BizLayer.Interface;
using BizLayer.Utilities;
using Dapper;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace BizLayer.Repo
{
    public class PowerBiRepo : IPowerBiRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IHISDBconnection _hISDBconnection;
        private readonly IConfiguration _configuration;
        private readonly IErrorlog _errorlog;
        public PowerBiRepo(IDBConnection dBConnection, IHISDBconnection hISDBconnection, IConfiguration configuration, IErrorlog errorlog)
        {
            _dBConnection = dBConnection;
            _hISDBconnection = hISDBconnection;
            _configuration = configuration;
            _errorlog = errorlog;
        }
        public long InsertPowerBiConfigDetails(PowerBiConfigDetails pbiConfigDtls)
        {
            long Result = 0;
            try
            {
                string spName = "InsertPowerBiConfigDetails";
                var param = new DynamicParameters();
                param.Add("@EnvID", pbiConfigDtls.EnvID);
                param.Add("@EnvName", pbiConfigDtls.EnvName);
                param.Add("@WorkspaceID", pbiConfigDtls.WorkspaceID);
                param.Add("@WorkspaceName", pbiConfigDtls.WorkspaceName);
                param.Add("@ReportID", pbiConfigDtls.ReportID);
                param.Add("@ReportName", pbiConfigDtls.ReportName);
                param.Add("@IsActive", pbiConfigDtls.IsActive);
                param.Add("@Createdby", pbiConfigDtls.Createdby);
                param.Add("@CreatedDatetime", pbiConfigDtls.CreatedDatetime);
                param.Add("@modifiedby", pbiConfigDtls.modifiedby);
                param.Add("@ModifiedDatetime", pbiConfigDtls.ModifiedDatetime);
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
        public List<PowerBiConfigDetails> GetReportId(string WorkspaceID,string ReportName)
        {
            List<PowerBiConfigDetails> lstResult = new List<PowerBiConfigDetails>();
            try
            {
                string spName = "GetReportId";
                var param = new DynamicParameters();
                param.Add("@WorkspaceID", WorkspaceID);
                param.Add("@ReportName", ReportName);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<PowerBiConfigDetails>(spName, param, commandType: CommandType.StoredProcedure).AsList<PowerBiConfigDetails>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<PowerBiConfigDetails> CheckReportIdExist(string ReportName, string WorkspaceName)
        {
            List<PowerBiConfigDetails> lstResult = new List<PowerBiConfigDetails>();
            try
            {
                string spName = "CheckReportIdExist";
                var param = new DynamicParameters();
                param.Add("@WorkspaceName", WorkspaceName);
                param.Add("@ReportName", ReportName);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<PowerBiConfigDetails>(spName, param, commandType: CommandType.StoredProcedure).AsList<PowerBiConfigDetails>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public long InsertPowerBiReportServerDetails(PowerBiReportServerDetails pbiReportServerDetails)
        {
            long Result = 0;
            try
            {
                string spName = "InsertPowerBiConfigDetails";
                var param = new DynamicParameters();
                param.Add("@ServerName", pbiReportServerDetails.ServerName);
                param.Add("@Reports", pbiReportServerDetails.Reports);
                param.Add("@Report", pbiReportServerDetails.Report);
                param.Add("@ReportParent", pbiReportServerDetails.ReportParent);
                param.Add("@ReportName", pbiReportServerDetails.ReportName);
                param.Add("@Keyword", pbiReportServerDetails.Keyword);
                param.Add("@IsActive", pbiReportServerDetails.IsActive);
                param.Add("@HospitalID", pbiReportServerDetails.HospitalID);
                param.Add("@ClinicID", pbiReportServerDetails.ClinicID);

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

        public List<PowerBiReportServerDetails> GetPowerBiReportServerDetails(string ReportName)
        {
            List<PowerBiReportServerDetails> lstResult = new List<PowerBiReportServerDetails>();
            try
            {
                string spName = "GetPowerBiReportServerDetails";
                var param = new DynamicParameters();
                param.Add("@ReportName", ReportName);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<PowerBiReportServerDetails>(spName, param, commandType: CommandType.StoredProcedure).AsList<PowerBiReportServerDetails>();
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