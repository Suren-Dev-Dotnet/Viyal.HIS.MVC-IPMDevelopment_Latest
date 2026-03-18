using BizLayer.Interface;
using BizLayer.Utilities;
using Dapper;
using Microsoft.Extensions.Configuration;
using PharmacyBizLayer.Domain;
using PharmacyBizLayer.Interface;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;

namespace PharmacyBizLayer.Repo
{
    public class PrescriptionReportRepo : IPrescriptionReportRepo
    {
        private readonly IErrorlog _errorlog;
        private readonly IPHDBConnection _IdBConnection;
        private readonly IConfiguration _configuration;
        public PrescriptionReportRepo
            (IPHDBConnection idBConnection, IErrorlog errorlog, IConfiguration configuration)
        {
            _IdBConnection = idBConnection;
            _errorlog = errorlog;
            _configuration = configuration;
        }
        public List<PrescriptionReportInfo> GetPrescriptionReportDetails(String Warehouse, long HospitalId)
        {
            List<PrescriptionReportInfo> lstResult = new List<PrescriptionReportInfo>();
            try
            {
                string SpName = "GetPrescriptionReportDetails";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);
                param.Add("@WarehouseName", Warehouse);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<PrescriptionReportInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<PrescriptionReportInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<PrescriptionReportInfo> GetPrescriptionReportDetailsBySearch(string FromDate, string ToDate, string Warehouse, string PatientType, long HospitalId,long ClinicID)
        {
            List<PrescriptionReportInfo> lstResult = new List<PrescriptionReportInfo>();
            try
            {
                string SpName = "GetPrescriptionReportDetailsBySearch";
                var param = new DynamicParameters();
                param.Add("@FromDate", FromDate);
                param.Add("@ToDate", ToDate);
                param.Add("@WarehouseName", Warehouse);
                param.Add("@PatientType", PatientType);
                param.Add("@HospitalId", HospitalId);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<PrescriptionReportInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<PrescriptionReportInfo>();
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
