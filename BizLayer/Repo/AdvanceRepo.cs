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
    public class AdvanceRepo:IAdvanceRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IErrorlog _errorlog;
        private readonly IConfiguration _configuration;
        public AdvanceRepo(IDBConnection dBConnection, IErrorlog errorlog, IConfiguration configuration)
        {
            _dBConnection = dBConnection;
            _errorlog = errorlog;
            _configuration = configuration;
        }
        public int CreateNewOPIPAdvanceEntry(AdvanceInfo advanceInfo)
        {
            int retvalue = 0;
            try
            {
                string spName = "CreateNewOPIPAdvanceEntry";
                var param = new DynamicParameters();
                param.Add("@HIS_OPIP_PatiendID", advanceInfo.HIS_OPIP_PatiendID);
                param.Add("@HIS_OPIP_RecvdAmt", advanceInfo.HIS_OPIP_RecvdAmt);
                param.Add("@HIS_OPIP_CASH", advanceInfo.HIS_OPIP_CASH);
                param.Add("@HIS_OPIP_CCARD", advanceInfo.HIS_OPIP_CCARD);
                param.Add("@HIS_OPIP_DCARD", advanceInfo.HIS_OPIP_DCARD);
                param.Add("@HIS_OPIP_ISAdvanceActive", advanceInfo.HIS_OPIP_ISAdvanceActive);
                param.Add("@HIS_OPIP_CollectedUsercode", advanceInfo.HIS_OPIP_CollectedUsercode);
                param.Add("@HIS_OPIP_CollectedDt", advanceInfo.HIS_OPIP_CollectedDt);
                param.Add("@HIS_OPIP_AdvanceCollection_Remarks", advanceInfo.HIS_OPIP_AdvanceCollection_Remarks);
                param.Add("@HIS_IP_PatAdmissionID", advanceInfo.HIS_IP_PatAdmissionID);
                param.Add("@HIS_Cheq_Amt", advanceInfo.HIS_Cheq_Amt);
                param.Add("@HospitalID", advanceInfo.HospitalID);
                param.Add("@BankAmt", advanceInfo.BankAmt);
                param.Add("@CreditRefNum", advanceInfo.CreditRefNum);
                param.Add("@DebitRefNum", advanceInfo.DebitRefNum);
                param.Add("@BankRef", advanceInfo.BankRef);
                param.Add("@CheckNo", advanceInfo.CheckNo);
                param.Add("@ClinicID", advanceInfo.ClinicID);
                param.Add("@AdvanceVoucherNo", advanceInfo.AdvanceVoucherNo);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object value = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if(value != null)
                    {
                        retvalue = Convert.ToInt32(value);
                    }

                }
                return retvalue;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
        }
        public long GetTotalAdvanceCollected(string PatientID, int AdmitID,long HospitalID)
        {
            long Result = 0;
            string spName = "GetTotalAdvanceCollected";
            var param = new DynamicParameters();
            param.Add("@HIS_OPIP_PatiendID", PatientID);
            param.Add("@HIS_IP_PatAdmissionID", AdmitID);
            param.Add("@HospitalID", HospitalID);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
            {
                object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                if (RetValue != null)
                {
                    Result = Convert.ToInt64(RetValue);
                }
            }
            return Result;
        }
        public List<AdvanceInfo> GetPrintAdavnceDetailsByAdvanceId(long AdvanceId, long HospitalID)
        {
            List<AdvanceInfo> lstResult = new List<AdvanceInfo>();
            try
            {
                string spName = "GetIPAdvancePrintAdvanceId";
                var param = new DynamicParameters();
                param.Add("@AdvanceId", AdvanceId);
                param.Add("@HospitalId", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<AdvanceInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<AdvanceInfo>();
                }
            }
          
            catch(Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
    }
}
