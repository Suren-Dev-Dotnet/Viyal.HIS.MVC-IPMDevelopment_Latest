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
    public  class DueCollectionRepo: IDueCollectionRepo
    {

        private readonly IDBConnection _dBConnection;
        private readonly IHISDBconnection _hISDBconnection;
        private readonly IConfiguration _configuration;
        private readonly IErrorlog _errorlog;
        public DueCollectionRepo(IDBConnection dBConnection, IHISDBconnection hISDBconnection, IConfiguration configuration, IErrorlog errorlog)
        {
            _dBConnection = dBConnection;
            _hISDBconnection = hISDBconnection;
            _configuration = configuration;
            _errorlog = errorlog;
        }
        public List<DuePatient> GetDuePatientsByHospital(long HospitalID, string Flag,long ClinicID, string FromDate, string ToDate)
        {
            List<DuePatient> lstResult = new List<DuePatient>();
            try
            {
                string spName = "GetDuePatientsByHospital";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@SearchTerm", null);
                param.Add("@Flag", Flag);
                param.Add("@ClinicID", ClinicID);
                param.Add("@FromDate", FromDate);
                param.Add("@ToDate", ToDate);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<DuePatient>(spName, param, commandType: CommandType.StoredProcedure).AsList<DuePatient>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<DuePatient> GetDuePatientsByHospital(long HospitalID, string SearchTerm, string Flag, long ClinicID, string FromDate, string ToDate)
        {
            List<DuePatient> lstResult = new List<DuePatient>();
            try
            {
                string spName = "GetDuePatientsByHospital";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@SearchTerm", SearchTerm);
                param.Add("@Flag", Flag);
                param.Add("@ClinicID", ClinicID);
                param.Add("@FromDate", FromDate);
                param.Add("@ToDate", ToDate);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<DuePatient>(spName, param, commandType: CommandType.StoredProcedure).AsList<DuePatient>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<DueBills> GetDueBillByPatinetID(string PatientID, long HospitalID, long ClinicID)
        {
            List<DueBills> lstResult = new List<DueBills>();
            try
            {
                string spName = "GetDueBillByPatinetID";
                var param = new DynamicParameters();
                param.Add("@PH_CSH_PATID", PatientID);
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<DueBills>(spName, param, commandType: CommandType.StoredProcedure).AsList<DueBills>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int UpdateDueCollection(int BillNo,decimal CashAmount,decimal PendingAmt)
        {
            int Result = 0;
            string spName = "UpdateDueCollection";
            var param = new DynamicParameters();
            param.Add("@PH_CSH_BILLNO", BillNo);
            param.Add("@PH_CSH_CASHRECIVEDAMT", CashAmount);
            param.Add("@PH_CSH_PENDINGTOPAY", PendingAmt);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
            {
                Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
            }
            return Result;
        }
        public int CreateDueCollection(DueCollectionInfo dueCollectionInfo)
        {
            int Result = 0;
            string spName = "CreateDueCollection";
            var param = new DynamicParameters();
            param.Add("@BillNo", dueCollectionInfo.BillNo);
            param.Add("@DueAmount", dueCollectionInfo.DueAmount);
            param.Add("@DueCollectedAmt", dueCollectionInfo.DueCollectedAmt);
            param.Add("@CreatedDate", dueCollectionInfo.CreatedDate);
            param.Add("@HospitalID", dueCollectionInfo.HospitalID);
            param.Add("@CreatedUser", dueCollectionInfo.CreatedUser);
            param.Add("@TotalAmount", dueCollectionInfo.TotalAmount);
            param.Add("@CashReceivedAmt", dueCollectionInfo.CashReceivedAmt);
            param.Add("@CreditCardAmt", dueCollectionInfo.CreditCardAmt);
            param.Add("@DebitCardAmt", dueCollectionInfo.DebitCardAmt);
            param.Add("@ThroughBankAmt", dueCollectionInfo.ThroughBankAmt);
            param.Add("@ChequeAmt", dueCollectionInfo.ChequeAmt);
            param.Add("@CreditCardNumber", dueCollectionInfo.CreditCardNumber);
            param.Add("@DebitCardNumber", dueCollectionInfo.DebitCardNumber);
            param.Add("@ChequeNo", dueCollectionInfo.ChequeNo);
            param.Add("@BankRefNum", dueCollectionInfo.BankRefNum);
           
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
            {
                Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
            }
            return Result;
        }
        public List<DueCollectionReport> GetDueCollectionByDate(string StartDt,string EndDt,long HospitalID , string StoreName,long ClinicID)
        {
            List<DueCollectionReport> lstResult = new List<DueCollectionReport>();
            try
            {
                if(StoreName == null)
                {
                    StoreName = "";
                }

                string spName = "GetDueCollectionByDate";
                var param = new DynamicParameters();
                param.Add("@StartDate", StartDt);
                param.Add("@EndDate", EndDt);
                param.Add("@StoreName", StoreName);
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<DueCollectionReport>(spName, param, commandType: CommandType.StoredProcedure).AsList<DueCollectionReport>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<DueBills> GetDueBillByPatinetIDByPaymentMode(string PatientID, long HospitalID, long ClinicID, string PH_CSH_PAYMENTMODE)
        {
            List<DueBills> lstResult = new List<DueBills>();
            try
            {
                string spName = "GetDueBillByPatinetIDByPaymentMode";
                var param = new DynamicParameters();
                param.Add("@PH_CSH_PATID", PatientID);
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
                param.Add("@PH_CSH_PAYMENTMODE", PH_CSH_PAYMENTMODE);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<DueBills>(spName, param, commandType: CommandType.StoredProcedure).AsList<DueBills>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<DueBills> GetDueBillByPatinetName(string PatientName, long HospitalID, long ClinicID, string PH_CSH_PAYMENTMODE)
        {
            List<DueBills> lstResult = new List<DueBills>();
            try
            {
                string spName = "GetDueBillByPatinetName";
                var param = new DynamicParameters();
                param.Add("@PH_CSH_PATNAME", PatientName);
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
                param.Add("@PH_CSH_PAYMENTMODE", PH_CSH_PAYMENTMODE);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<DueBills>(spName, param, commandType: CommandType.StoredProcedure).AsList<DueBills>();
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
