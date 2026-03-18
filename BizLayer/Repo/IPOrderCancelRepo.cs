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
    public class IPOrderCancelRepo : IIPOrderCancelRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IErrorlog _errorlog;
        private readonly IConfiguration _configuration;
        public IPOrderCancelRepo(IDBConnection dBConnection, IErrorlog errorlog, IConfiguration configuration)
        {
            _dBConnection = dBConnection;
            _errorlog = errorlog;
            _configuration = configuration;
        }

        public List<IPOrderCancel> GetIPPatientDetailsByHospitalId(long HospitalId,long ClinicID, string Fromdate, string Todate)
        {
            List<IPOrderCancel> lstResult = new List<IPOrderCancel>();
            try
            {
                string spName = "GetIPPatientDetailsByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);
                param.Add("@ClinicID", ClinicID);
                param.Add("@Fromdate", Fromdate);
                param.Add("@Todate", Todate);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<IPOrderCancel>(spName, param, commandType: CommandType.StoredProcedure).AsList<IPOrderCancel>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public List<IPOrderCancel> GetIPOrderDetails(long HospitalId , long OrderId)
        {
            List<IPOrderCancel> lstResult = new List<IPOrderCancel>();
            try
            {
                string spName = "GetOrderDetailsByOrderId";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);
                param.Add("@OrderId", OrderId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<IPOrderCancel>(spName, param, commandType: CommandType.StoredProcedure).AsList<IPOrderCancel>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }


        public int IPOrderCancel(IPOrderCancel iPOrderCancel)
        {
            int retValue = 0;
            try
            {
                string spName = "IPOrderCancel";
                var param = new DynamicParameters();
                param.Add("@AdmissionId", iPOrderCancel.HIS_PAT_ADMISSIONID);
                param.Add("@OrderId", iPOrderCancel.HIS_IP_ORDERID);
                param.Add("@CancelReason", iPOrderCancel.Reason);
                param.Add("@TestId", iPOrderCancel.TestId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    retValue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }

        public int UpdateIPCancelledTestsInNumericResult(IPOrderCancel iPOrderCancel, long HospitalID)
        {
            int retValue = 0;
            try
            {
                string spName = "UpdateIPCancelledTestsInNumericResult";
                var param = new DynamicParameters();
                param.Add("@OrderId", iPOrderCancel.HIS_OP_Orderid);
                param.Add("@TestId", iPOrderCancel.TestId);
                param.Add("@HospitalID",HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    retValue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }

        public int UpdateLandingScreenForIPCancelledTests(IPOrderCancel iPOrderCancel, long HospitalID)
        {
            int retValue = 0;
            try
            {
                string spName = "UpdateLandingScreenForIPCancelledTests";
                var param = new DynamicParameters();
                param.Add("@OrderId", iPOrderCancel.HIS_OP_Orderid);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    retValue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }
        

        public List<IPOrderCancel> GetIPPatientDetailsBySearch(long HospitalID, string Search, long ClinicID,string Fromdate,string Todate)
        {
            List<IPOrderCancel> lstResult = new List<IPOrderCancel>();
            try
            {
                string spName = "GetIPPatientDetailsBySearch";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalID);
                param.Add("@Search", Search);
                param.Add("@ClinicID", ClinicID);
                param.Add("@Fromdate", Fromdate);
                param.Add("@Todate", Todate);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<IPOrderCancel>(spName, param, commandType: CommandType.StoredProcedure).AsList<IPOrderCancel>();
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
