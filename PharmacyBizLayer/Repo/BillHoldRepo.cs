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
    public class BillHoldRepo: IBillHoldRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IHISDBconnection _hISDBconnection;
        private readonly IConfiguration _configuration;
        private readonly IErrorlog _errorlog;
        public BillHoldRepo(IDBConnection dBConnection, IHISDBconnection hISDBconnection, IConfiguration configuration, IErrorlog errorlog)
        {
            _dBConnection = dBConnection;
            _hISDBconnection = hISDBconnection;
            _configuration = configuration;
            _errorlog = errorlog;
        }
        public long CreateNewBillHoldHeader(BillHoldHeaderInfo billHoldHeaderInfo)
        {
            long Result = 0;
            bool isActive = true;
            string spName = "CreateNewBillHoldHeader";
            var param = new DynamicParameters();
            param.Add("@PatientID", billHoldHeaderInfo.PatientID);
            param.Add("@HoldNumber", billHoldHeaderInfo.HoldNumber);
            param.Add("@Name", billHoldHeaderInfo.Name);
            param.Add("@Gender", billHoldHeaderInfo.Gender);
            param.Add("@Age", billHoldHeaderInfo.Age);
            param.Add("@MobileNo", billHoldHeaderInfo.MobileNo);
            param.Add("@Doctor", billHoldHeaderInfo.Doctor);
            param.Add("@Realtion", billHoldHeaderInfo.Realtion);
            param.Add("@StoreName", billHoldHeaderInfo.StoreName);
            param.Add("@IsActive", isActive);
            param.Add("@CreatedUser", billHoldHeaderInfo.CreatedUser);
            param.Add("@CreateDatetime", billHoldHeaderInfo.CreateDatetime);
            param.Add("@HospitalID", billHoldHeaderInfo.HospitalID);
            param.Add("@IsIntent", billHoldHeaderInfo.IsIntent);
            param.Add("@ClinicID", billHoldHeaderInfo.ClinicID);

            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
            {

                object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                if(RetValue!=null)
                {
                    billHoldHeaderInfo.SeqID = Convert.ToInt64(RetValue);
                    Result =billHoldHeaderInfo.SeqID;
                }
            }
            return Result;
        }
        public long CreateNewBillHoldDeatils(BillHoldDeatilsInfo billHoldDeatilsInfo)
        {
            long Result = 0;
            string spName = "CreateNewBillHoldDeatils";
            var param = new DynamicParameters();
            param.Add("@HoldSeqID", billHoldDeatilsInfo.HoldSeqID);
            param.Add("@DrugCode", billHoldDeatilsInfo.DrugCode);
            param.Add("@Batch", billHoldDeatilsInfo.Batch);
            param.Add("@Qty", billHoldDeatilsInfo.Qty);
            param.Add("@DiscountPre", billHoldDeatilsInfo.DiscountPre); // SR_DEV -- issue 3 Ticket no 497
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
            {
                Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
            }
            return Result;
        }

        public List<BillHoldHeaderInfo> GetHoldBillHeader(long HospitalID,string StoreName,long ClinicID)
        {
            List<BillHoldHeaderInfo> lstResult = new List<BillHoldHeaderInfo>();
            try
            {
                string spName = "GetHoldBillHeader";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@StoreName", StoreName);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<BillHoldHeaderInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<BillHoldHeaderInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<BillHoldDeatilsInfo> GetHoldBillDetailsBySeqID(long SeqID)
        {
            List<BillHoldDeatilsInfo> lstResult = new List<BillHoldDeatilsInfo>();
            try
            {
                string spName = "GetHoldBillDetailsBySeqID";
                var param = new DynamicParameters();
                param.Add("@SeqID", SeqID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<BillHoldDeatilsInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<BillHoldDeatilsInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        #region Habib
        public int DeleteHoldBillHeader(long SeqID)
        {
            int result = 0;
            try
            {
                string SpName = "DeleteHoldBillHeader";
                var param = new DynamicParameters();
                param.Add("SeqID", SeqID);
                using(IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    result = db.Execute(SpName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog("DeleteHoldBillHeader "+ex.ToString());
            }
            return result;
        }
        #endregion
        #region Selvendiran
        public List<BillHoldHeaderInfo> GetHoldBillHeaderSearch(long HospitalID, string StoreName, long ClinicID, string SearchTearm)
        {
            List<BillHoldHeaderInfo> lstResult = new List<BillHoldHeaderInfo>();
            try
            {
                string spName = "GetHoldBillHeaderSearch";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@StoreName", StoreName);
                param.Add("@ClinicID", ClinicID);
                param.Add("@SearchTearm", SearchTearm);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<BillHoldHeaderInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<BillHoldHeaderInfo>();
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
