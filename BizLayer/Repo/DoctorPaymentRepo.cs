using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using BizLayer.Domain;
using BizLayer.Interface;
using BizLayer.Utilities;
using Dapper;
using Microsoft.Extensions.Configuration;

namespace BizLayer.Repo
{
    public class DoctorPaymentRepo: IDoctorPaymentRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IHISDBconnection _hISDBconnection;
        private readonly IConfiguration _configuration;
        private readonly IErrorlog _errorlog;
        public DoctorPaymentRepo(IDBConnection dBConnection, IHISDBconnection hISDBconnection, IConfiguration configuration, IErrorlog errorlog)
        {
            _dBConnection = dBConnection;
            _hISDBconnection = hISDBconnection;
            _configuration = configuration;
            _errorlog = errorlog;
        }
        public List<DoctorAmtInfo> GetPerforamingDoctorAmt(string StartDate, string EndDate, long HospitalID,int PerfomaingDr)
        {
            List<DoctorAmtInfo> lstResult = new List<DoctorAmtInfo>();
            try
            {
                string spName = "GetPerforamingDoctorAmt";
                var param = new DynamicParameters();
                param.Add("@StartDate", StartDate);
                param.Add("@EndDate", EndDate);
                param.Add("@PerformingDoctorID", PerfomaingDr);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<DoctorAmtInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<DoctorAmtInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public string GetPerforamingDoctorFromdate(long HospitalID, int PerfomaingDr,string Types)
        {
            string lstResult = "";
            try
            {
                string spName = "GetPerforamingDoctorFromdate";
                var param = new DynamicParameters();              
                param.Add("@PerformingDoctorID", PerfomaingDr);
                param.Add("@HospitalID", HospitalID);
                param.Add("@Type", Types);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    //lstResult = db.Query<DoctorAmtInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<DoctorAmtInfo>();
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        lstResult = retValue.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<DoctorAmtInfo> GetAllDoctorAmt(string StartDate, string EndDate, long HospitalID, int PerfomaingDr)
        {
            List<DoctorAmtInfo> lstResult = new List<DoctorAmtInfo>();
            try
            {
                string spName = "GetAllDoctorAmt";
                var param = new DynamicParameters();
                param.Add("@StartDate", StartDate);
                param.Add("@EndDate", EndDate);
                param.Add("@PerformingDoctorID", PerfomaingDr);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<DoctorAmtInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<DoctorAmtInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<DoctorAmtInfo> GetRefDoctorAmt(string StartDate, string EndDate, long HospitalID, int PerfomaingDr)
        {
            List<DoctorAmtInfo> lstResult = new List<DoctorAmtInfo>();
            try
            {
                string spName = "GetRefDoctorAmt";
                var param = new DynamicParameters();
                param.Add("@StartDate", StartDate);
                param.Add("@EndDate", EndDate);
                param.Add("@PerformingDoctorID", PerfomaingDr);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<DoctorAmtInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<DoctorAmtInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public bool CreateNewDocPaymentHdr(DoctorPaymentHeadr doctorPaymentHeadr)
        {
            bool isResult = false;
            string spName = "CreateNewDocPaymentHdr";
            try
            {
                var param = new DynamicParameters();
                param.Add("@DoctorId", doctorPaymentHeadr.DoctorId);
                param.Add("@FromDate", doctorPaymentHeadr.FromDate);
                param.Add("@EndDate", doctorPaymentHeadr.EndDate);
                param.Add("@DrTotalAmt", doctorPaymentHeadr.DrTotalAmt);
                param.Add("@WriteOff", doctorPaymentHeadr.WriteOff);
                param.Add("@TDSPre", doctorPaymentHeadr.TDSPre);
                param.Add("@TDSAmt", doctorPaymentHeadr.TDSAmt);
                param.Add("@NetTotalAmt", doctorPaymentHeadr.NetTotalAmt);
                param.Add("@DrPaidAmt", doctorPaymentHeadr.DrPaidAmt);
                param.Add("@PaymentMode", doctorPaymentHeadr.PaymentMode);
                param.Add("@PaymentRef", doctorPaymentHeadr.PaymentRef);
                param.Add("@PaymentDate", doctorPaymentHeadr.PaymentDate);
                param.Add("@CreatedUser", doctorPaymentHeadr.CreatedUser);
                param.Add("@CreatedDate", doctorPaymentHeadr.CreatedDate);
                param.Add("@HospitalID", doctorPaymentHeadr.HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        doctorPaymentHeadr.SeqId = Convert.ToInt32(retValue);
                        isResult = doctorPaymentHeadr.SeqId > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
        public int CreateNewPaymentDtl(DoctorPaymentDtl doctorPaymentDtl)
        {
            int Result = 0;
            string spName = "CreateNewPaymentDtl";
            var param = new DynamicParameters();
            param.Add("@PaymentHdrId", doctorPaymentDtl.PaymentHdrId);
            param.Add("@PatientID", doctorPaymentDtl.PatientID);
            param.Add("@Name", doctorPaymentDtl.Name);
            param.Add("@BillNo", doctorPaymentDtl.BillNo);
            param.Add("@BillDate", doctorPaymentDtl.BillDate);
            param.Add("@BillAmount", doctorPaymentDtl.BillAmount);
            param.Add("@OrderSeqID", doctorPaymentDtl.OrderSeqID);
            param.Add("@DoctorID", doctorPaymentDtl.DoctorID);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
            {
                Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
            }
            return Result;
        }
        public List<DoctorPaymentHeadr> GetDoctorPaymentHdrByDrID(long HospitalID, int PerfomaingDr)
        {
            List<DoctorPaymentHeadr> lstResult = new List<DoctorPaymentHeadr>();
            try
            {
                string spName = "GetDoctorPaymentHdrByDrID";
                var param = new DynamicParameters();
                param.Add("@DoctorId", PerfomaingDr);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<DoctorPaymentHeadr>(spName, param, commandType: CommandType.StoredProcedure).AsList<DoctorPaymentHeadr>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<DoctorPaymentHeadr> GetAllDoctorPaymentHdrByDrID(long HospitalID, int PerfomaingDr)
        {
            List<DoctorPaymentHeadr> lstResult = new List<DoctorPaymentHeadr>();
            try
            {
                string spName = "GetAllDoctorPaymentHdrByDrID";
                var param = new DynamicParameters();
                param.Add("@DoctorId", PerfomaingDr);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<DoctorPaymentHeadr>(spName, param, commandType: CommandType.StoredProcedure).AsList<DoctorPaymentHeadr>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<DoctorPaymentHeadr> GetDoctorPaymentHdrByVocID(int VocID)
        {
            List<DoctorPaymentHeadr> lstResult = new List<DoctorPaymentHeadr>();
            try
            {
                string spName = "GetDoctorPaymentHdrByVocID";
                var param = new DynamicParameters();
                param.Add("@SeqId", VocID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<DoctorPaymentHeadr>(spName, param, commandType: CommandType.StoredProcedure).AsList<DoctorPaymentHeadr>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public List<DoctorMaster> SearchAllDoctorByHospitlID(string Search, long Hospitalid)
        {
            List<DoctorMaster> lstResult = new List<DoctorMaster>();
            try
            {
                string SpName = "SearchAllDoctorByHospitlID";
                var param = new DynamicParameters();
                param.Add("@Search", Search);
                param.Add("@HospitalID", Hospitalid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<DoctorMaster>(SpName, param, commandType: CommandType.StoredProcedure).AsList<DoctorMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<DoctorPaymentHeadr> GetAllDoctorPaymentHdrByHospital(long HospitalID)
        {
            List<DoctorPaymentHeadr> lstResult = new List<DoctorPaymentHeadr>();
            try
            {
                string spName = "GetAllDoctorPaymentHdrByHospital";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<DoctorPaymentHeadr>(spName, param, commandType: CommandType.StoredProcedure).AsList<DoctorPaymentHeadr>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<DoctorAmtInfo> GetPerforamingDoctorAmtByDate(string StartDate, string EndDate, long HospitalID)
        {
            List<DoctorAmtInfo> lstResult = new List<DoctorAmtInfo>();
            try
            {
                string spName = "GetPerforamingDoctorAmtByDate";
                var param = new DynamicParameters();
                param.Add("@StartDate", StartDate);
                param.Add("@EndDate", EndDate);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<DoctorAmtInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<DoctorAmtInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<DoctorAmtInfo> GetPerforamingDoctorAmtByDoctID(string StartDate, string EndDate, long HospitalID, int PerfomaingDr)
        {
            List<DoctorAmtInfo> lstResult = new List<DoctorAmtInfo>();
            try
            {
                string spName = "GetPerforamingDoctorAmtByDoctID";
                var param = new DynamicParameters();
                param.Add("@StartDate", StartDate);
                param.Add("@EndDate", EndDate);
                param.Add("@DoctorID", PerfomaingDr);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<DoctorAmtInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<DoctorAmtInfo>();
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
