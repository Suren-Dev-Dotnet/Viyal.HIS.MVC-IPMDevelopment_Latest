using Dapper;
using PharmacyBizLayer.Domain;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using BizLayer.Utilities;
using BizLayer.Interface;
using Microsoft.Extensions.Configuration;
using PharmacyBizLayer.Interface;

namespace PharmacyBizLayer.Repo
{
    public class DrugFreeSearchRepo : IDrugFreeSearchRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IHISDBconnection _hISDBconnection;
        private readonly IConfiguration _configuration;
        private readonly IErrorlog _errorlog;
        public DrugFreeSearchRepo(IDBConnection dBConnection, IHISDBconnection hISDBconnection, IConfiguration configuration, IErrorlog errorlog)
        {
            _dBConnection = dBConnection;
            _hISDBconnection = hISDBconnection;
            _configuration = configuration;
            _errorlog = errorlog;
        }

        public List<DrugFreeSearch> GetDrugSearchByFreeText(string SearchTearm, long HospitalID, string StoreName)
        {
            List<DrugFreeSearch> lstResult = new List<DrugFreeSearch>();
            try
            {
                string spName = "GetDrugSearchByFreeText";
                var param = new DynamicParameters();
                param.Add("@PH_CUR_DRUGBRANDNAME", SearchTearm);
                param.Add("@PH_CUR_STOCK_STORENAME", StoreName);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<DrugFreeSearch>(spName, param, commandType: CommandType.StoredProcedure).AsList<DrugFreeSearch>();
                }
            }
           catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }


        //Ticket no 425

        public List<DrugFreeSearch> GetStockTransferSearchByFreeText(string SearchTearm, long HospitalID, string StoreName)
        {
            List<DrugFreeSearch> lstResult = new List<DrugFreeSearch>();
            try
            {
                string spName = "GetStockTransferSearchByFreeText";
                var param = new DynamicParameters();
                param.Add("@PH_CUR_DRUGBRANDNAME", SearchTearm);
                param.Add("@PH_CUR_STOCK_STORENAME", StoreName);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<DrugFreeSearch>(spName, param, commandType: CommandType.StoredProcedure).AsList<DrugFreeSearch>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }



        public List<DrugInfo> GetCurrentStockByDrugCode(int DrugCode, long HospitalID, string StoreName, string GstType)
        {
            List<DrugInfo> lstResult = new List<DrugInfo>();
            try
            {
                string spName = "GetCurrentStockByDrugCode";
                var param = new DynamicParameters();
                param.Add("@PH_CUR_DRUGCODE", DrugCode);
                param.Add("@PH_CUR_STOCK_STORENAME", StoreName);
                param.Add("@GstType", GstType);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<DrugInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<DrugInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<DrugInfo> GetCurrentStockByDrugCodeAndBatch(int DrugCode, long HospitalID, string StoreName, string Batch, string GstType)
        {
            List<DrugInfo> lstResult = new List<DrugInfo>();
            try
            {
                string spName = "GetCurrentStockByDrugCodeAndBatch";
                var param = new DynamicParameters();
                param.Add("@PH_CUR_DRUGCODE", DrugCode);
                param.Add("@PH_CUR_STOCK_STORENAME", StoreName);
                param.Add("@HospitalID", HospitalID);
                param.Add("@PH_CUR_STOCK_BATCHNO", Batch);
                param.Add("@GstType", GstType);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<DrugInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<DrugInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<string> GetPatientIDByFreeSearch(string SearchTearm)
        {
            List<string> lstResult = new List<string>();
            try
            {
                string spName = "GetPatientIDByFreeSearch";
                var param = new DynamicParameters();
                param.Add("@Lis_Patient_Id", SearchTearm);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("HIS")))
                {
                    lstResult = db.Query<string>(spName, param, commandType: CommandType.StoredProcedure).AsList<string>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<PatientInfo> GetPatDeatilsByPatID(string PatientID)
        {
            List<PatientInfo> lstResult = new List<PatientInfo>();
            try
            {
                string spName = "GetPatDeatilsByPatID";
                var param = new DynamicParameters();
                param.Add("@Lis_Patient_Id", PatientID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("HIS")))
                {
                    lstResult = db.Query<PatientInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<PatientInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<PatientInfo> GetSearchPatDeatils()
        {
            List<PatientInfo> lstResult = new List<PatientInfo>();
            try
            {
                string spName = "GetSearchPatDeatils";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("HIS")))
                {
                    lstResult = db.Query<PatientInfo>(spName, null, commandType: CommandType.StoredProcedure).AsList<PatientInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<PatientInfo> GetSearchPatDeatilsBySearchTearm(string Search, string PatientType)
        {
            List<PatientInfo> lstResult = new List<PatientInfo>();
            try
            {
                string spName = "GetSearchPatDeatilsBySearchTearm";
                var param = new DynamicParameters(); 
                param.Add("@SearchTearm", Search);
                param.Add("@PatientType", PatientType);
                //param.Add("@FromDate", FromDate);
                //param.Add("@ToDate", ToDate);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("HIS")))
                {
                    lstResult = db.Query<PatientInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<PatientInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public List<DrugFreeSearch> GetDrugFromDrugMaster(string SearchTearm, long HospitalID)
        {
            List<DrugFreeSearch> lstResult = new List<DrugFreeSearch>();
            try
            {
                string spName = "GetDrugFromDrugMaster";
                var param = new DynamicParameters();
                param.Add("@PH_ITEM_DRUGNAME_BRAND", SearchTearm);
                param.Add("@HospitalId", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<DrugFreeSearch>(spName, param, commandType: CommandType.StoredProcedure).AsList<DrugFreeSearch>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        // Not Connedted HIS
        public List<string> GetPatientIDBySearchTeram(string SearchTearm, long HospitalID)
        {
            List<string> lstResult = new List<string>();
            try
            {
                string spName = "GetPatientIDBySearchTeram";
                var param = new DynamicParameters();
                param.Add("@PatientID", SearchTearm);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<string>(spName, param, commandType: CommandType.StoredProcedure).AsList<string>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<PatientInfo> GetNonHISPatinetDeatilsByPatID(string PatientID,long HospitalID, long ClinicID)
        {
            List<PatientInfo> lstResult = new List<PatientInfo>();
            try
            {
                string spName = "GetNonHISPatinetDeatilsByPatID";
                var param = new DynamicParameters();
                param.Add("@PatientID", PatientID);
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<PatientInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<PatientInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<PatientInfo> GetNonConnectedHISPatDeatils(string Fromdate, string Todate, long HospitalID)
        {
            List<PatientInfo> lstResult = new List<PatientInfo>();
            try
            {
                string spName = "GetNonConnectedHISPatDeatils";
                var param = new DynamicParameters();
                param.Add("@Fromdate", Fromdate);
                param.Add("@Todate", Todate);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<PatientInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<PatientInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<PatientInfo> GetNonConnectedHISPatDeatilsBySearch(string Fromdate, string Todate, long HospitalID, string SearchTearm, string PatientType)
        {
            List<PatientInfo> lstResult = new List<PatientInfo>();
            try
            {
                string spName = "GetNonConnectedHISPatDeatilsBySearch";
                var param = new DynamicParameters();
                param.Add("@Fromdate", Fromdate);
                param.Add("@Todate", Todate);
                param.Add("@HospitalID", HospitalID);
                param.Add("@SearchTearm", SearchTearm);
                param.Add("@PatientType", PatientType);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<PatientInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<PatientInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<PatTreatmentHeader> GetTreatmentHeaderByPatientID(string PatinetID, long HospitalID)
        {
            List<PatTreatmentHeader> lstResult = new List<PatTreatmentHeader>();
            try
            {
                string spName = "GetTreatmentHeaderByPatientID";
                var param = new DynamicParameters();
                param.Add("@PatinetID", PatinetID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<PatTreatmentHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<PatTreatmentHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<PatientDrugDeatils> GetPatientDrugDeatilsBySeqID(long PHeaderSeqID)
        {
            List<PatientDrugDeatils> lstResult = new List<PatientDrugDeatils>();
            try
            {
                string spName = "GetPatientDrugDeatilsBySeqID";
                var param = new DynamicParameters();
                param.Add("@PatDrugHdtID", PHeaderSeqID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<PatientDrugDeatils>(spName, param, commandType: CommandType.StoredProcedure).AsList<PatientDrugDeatils>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<PatientInfo> GetIPPatientDetails(long HospitalID, string SearchTearm)
        {
            List<PatientInfo> lstResult = new List<PatientInfo>();
            try
            {
                string spName = "GetIPPatientDetails";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@SearchTearm", SearchTearm);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<PatientInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<PatientInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<PatientInfo> GetIPPatientDetailsByPatID(string PatientID,long HospitalID,long ClinicID)
        {
            List<PatientInfo> lstResult = new List<PatientInfo>();
            try
            {
                string spName = "GetIPPatientDetailsByPatID";
                var param = new DynamicParameters();
                param.Add("@PatientID", PatientID);
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<PatientInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<PatientInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<DrugCalculation> DrugCalculation(int Qty,int DrugCode, long HospitalID, string StoreName, string Batch, bool Intent)
        {
            List<DrugCalculation> lstResult = new List<DrugCalculation>();
            try
            {
                string spName = "DrugCalculation";
                var param = new DynamicParameters();
                param.Add("@Qty", Qty);
                param.Add("@PH_CUR_DRUGCODE", DrugCode);
                param.Add("@PH_CUR_STOCK_BATCHNO", Batch);
                param.Add("@PH_CUR_STOCK_STORENAME", StoreName);
                param.Add("@HospitalID", HospitalID);
                param.Add("@Intent", Intent);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<DrugCalculation>(spName, param, commandType: CommandType.StoredProcedure).AsList<DrugCalculation>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        //Sales Return
        public List<DrugFreeSearch> GetDrugReturnSearchByFreeText(string SearchTearm, long HospitalID, string StoreName)
        {
            List<DrugFreeSearch> lstResult = new List<DrugFreeSearch>();
            try
            {
                string spName = "GetDrugReturnSearchByFreeText";
                var param = new DynamicParameters();
                param.Add("@PH_CUR_DRUGBRANDNAME", SearchTearm);
                param.Add("@PH_CUR_STOCK_STORENAME", StoreName);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<DrugFreeSearch>(spName, param, commandType: CommandType.StoredProcedure).AsList<DrugFreeSearch>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<DrugInfo> GetReturnCurrentStockByDrugCode(int DrugCode, long HospitalID, string StoreName, string GstType)
        {
            List<DrugInfo> lstResult = new List<DrugInfo>();
            try
            {
                string spName = "GetReturnCurrentStockByDrugCode";
                var param = new DynamicParameters();
                param.Add("@PH_CUR_DRUGCODE", DrugCode);
                param.Add("@PH_CUR_STOCK_STORENAME", StoreName);
                param.Add("@GstType", GstType);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<DrugInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<DrugInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<DrugInfo> GetReturnCurrentStockByDrugCodeAndBatch(int DrugCode, long HospitalID, string StoreName, string Batch, string GstType)
        {
            List<DrugInfo> lstResult = new List<DrugInfo>();
            try
            {
                string spName = "GetReturnCurrentStockByDrugCodeAndBatch";
                var param = new DynamicParameters();
                param.Add("@PH_CUR_DRUGCODE", DrugCode);
                param.Add("@PH_CUR_STOCK_STORENAME", StoreName);
                param.Add("@HospitalID", HospitalID);
                param.Add("@PH_CUR_STOCK_BATCHNO", Batch);
                param.Add("@GstType", GstType);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<DrugInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<DrugInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<BillHoldInfo> GetBillHoldDeatilsBySeqID(long SeqID, decimal DiscountPre, string StoreName,long HospitalID)
        {
            List<BillHoldInfo> lstResult = new List<BillHoldInfo>();
            try
            {
                string spName = "GetBillHoldDeatilsBySeqID";
                var param = new DynamicParameters();
                param.Add("@SeqID", SeqID);
                param.Add("@DiscountPre", DiscountPre);
                param.Add("@StoreName", StoreName);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<BillHoldInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<BillHoldInfo>();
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
