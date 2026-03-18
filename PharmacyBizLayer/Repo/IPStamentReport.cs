using System;
using PharmacyBizLayer.Domain;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using BizLayer.Utilities;
using BizLayer.Interface;
using Microsoft.Extensions.Configuration;
using PharmacyBizLayer.Interface;
using Dapper;

namespace PharmacyBizLayer.Repo
{
    public class IPStamentReport: IIPStatmentRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IHISDBconnection _hISDBconnection;
        private readonly IConfiguration _configuration;
        private readonly IErrorlog _errorlog;
        public IPStamentReport(IDBConnection dBConnection, IHISDBconnection hISDBconnection, IConfiguration configuration, IErrorlog errorlog)
        {
            _dBConnection = dBConnection;
            _hISDBconnection = hISDBconnection;
            _configuration = configuration;
            _errorlog = errorlog;
        }
        public List<IPStamentHeder> GetIPStamentHeaderByAdmintID(string PatinetID,int AdmintID)
        {
            List<IPStamentHeder> lstResult = new List<IPStamentHeder>();
            try
            {
                string spName = "GetIPStamentHeaderByAdmintID";
                var param = new DynamicParameters();
                param.Add("@HIS_IP_OrderPatID", PatinetID);
                param.Add("@HIS_IP_ADMISSIONID", AdmintID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("HIS")))
                {
                    lstResult = db.Query<IPStamentHeder>(spName, param, commandType: CommandType.StoredProcedure).AsList<IPStamentHeder>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<IPStamentTestInfo> GetServiceWiseTestAmount(string ServiceName, int AdmintID)
        {
            List<IPStamentTestInfo> lstResult = new List<IPStamentTestInfo>();
            try
            {
                string spName = "GetServiceWiseTestAmount";
                var param = new DynamicParameters();
                param.Add("@HIS_M_ServiceName", ServiceName);
                param.Add("@HIS_IP_ADMISSIONID", AdmintID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("HIS")))
                {
                    lstResult = db.Query<IPStamentTestInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<IPStamentTestInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<AdvanceHeader> GetAdvanceByAdmitID(int AdmintID)
        {
            List<AdvanceHeader> lstResult = new List<AdvanceHeader>();
            try
            {
                string spName = "GetAdvanceByAdmitID";
                var param = new DynamicParameters();
                param.Add("@HIS_IP_PatAdmissionID", AdmintID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("HIS")))
                {
                    lstResult = db.Query<AdvanceHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<AdvanceHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<BedHeaderInfo> GetBedDeatilsByPatAdmitID(int AdmintID)
        {
            List<BedHeaderInfo> lstResult = new List<BedHeaderInfo>();
            try
            {
                string spName = "GetBedDeatilsByPatAdmitID";
                var param = new DynamicParameters();
                param.Add("@HIS_IP_ADMITID", AdmintID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("HIS")))
                {
                    lstResult = db.Query<BedHeaderInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<BedHeaderInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<BedTansDeatils> GetBedTransDeatilsByAdmitID(int AdmintID)
        {
            List<BedTansDeatils> lstResult = new List<BedTansDeatils>();
            try
            {
                string spName = "GetBedTransDeatilsByAdmitID";
                var param = new DynamicParameters();
                param.Add("@HIS_IP_ADMITID", AdmintID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("HIS")))
                {
                    lstResult = db.Query<BedTansDeatils>(spName, param, commandType: CommandType.StoredProcedure).AsList<BedTansDeatils>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<IPStatmentPatient> GetIpStatmentPatient()
        {
            List<IPStatmentPatient> lstResult = new List<IPStatmentPatient>();
            try
            {
                string spName = "GetIpStatmentPatient";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("HIS")))
                {
                    lstResult = db.Query<IPStatmentPatient>(spName, null, commandType: CommandType.StoredProcedure).AsList<IPStatmentPatient>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        #region Habib
        public List<IPStatmentPatient> GetIpPatientDetails(int AdmitID,string PatientID)
        {
            List<IPStatmentPatient> lstResult = new List<IPStatmentPatient>();
            try
            {
                string spName = "GetIPPatientDetails";
                var param = new DynamicParameters();
                param.Add("@AdmitID", AdmitID);
                param.Add("@PatientID", PatientID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("HIS")))
                {
                    lstResult = db.Query<IPStatmentPatient>(spName, param, commandType: CommandType.StoredProcedure).AsList<IPStatmentPatient>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        #endregion
    }
}
