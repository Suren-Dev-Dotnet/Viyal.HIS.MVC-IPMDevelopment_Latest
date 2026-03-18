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
using System.Security.Cryptography;
using BizLayer.Domain;

namespace PharmacyBizLayer.Repo
{
    public class MedicineCostingRepo: IMedicineCostingRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IHISDBconnection _hISDBconnection;
        private readonly IConfiguration _configuration;
        private readonly IErrorlog _errorlog;
        public MedicineCostingRepo(IDBConnection dBConnection, IHISDBconnection hISDBconnection, IConfiguration configuration, IErrorlog errorlog)
        {
            _dBConnection = dBConnection;
            _hISDBconnection = hISDBconnection;
            _configuration = configuration;
            _errorlog = errorlog;
        }
        public List<DrugInfo> GetCurrentStockByDrugCodeByCosting(int DrugCode, long HospitalID,long ClinicID)
        {
            List<DrugInfo> lstResult = new List<DrugInfo>();
            try
            {
                string spName = "GetCurrentStockByDrugCodeByCosting";
                var param = new DynamicParameters();
                param.Add("@PH_CUR_DRUGCODE", DrugCode);
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);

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

        public List<DrugInfo> GetCurrentStockByDrugandBatchByCosting(int DrugCode, string Batch, long HospitalID, long ClinicID,string StoreName)
        {
            List<DrugInfo> lstResult = new List<DrugInfo>();
            try
            {
                string spName = "GetCurrentStockByDrugandBatchByCosting";
                var param = new DynamicParameters();
                param.Add("@PH_CUR_DRUGCODE", DrugCode);
                param.Add("@PH_CUR_STOCK_BATCHNO", Batch);
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
                param.Add("@PH_CUR_STOCK_STORENAME", StoreName);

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

        public List<DrugInfo> GetLoadMoreCurrentStockByDrugCodeByCosting(int DrugCode, long HospitalID, long ClinicID)
        {
            List<DrugInfo> lstResult = new List<DrugInfo>();
            try
            {
                string spName = "GetLoadMoreCurrentStockByDrugCodeByCosting";
                var param = new DynamicParameters();
                param.Add("@PH_CUR_DRUGCODE", DrugCode);
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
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
        public long CreateNewStockAdjustment(StockAdjustmentHeader adjustmentHeader)
        {
            long Result = 0;
            string spName = "CreateNewStockAdjustment";
            var param = new DynamicParameters();
            param.Add("@RefNumber", adjustmentHeader.RefNumber);
            param.Add("@CreatedDatetime", adjustmentHeader.CreatedDatetime);
            param.Add("@CreatedUser", adjustmentHeader.CreatedUser);
            param.Add("@ModifiedDatetime", adjustmentHeader.ModifiedDatetime);
            param.Add("@ModifiedUser", adjustmentHeader.ModifiedUser);
            param.Add("@IsApproved", adjustmentHeader.IsApproved);
            param.Add("@Status", adjustmentHeader.Status);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
            {
                object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                if (RetValue != null)
                {
                    adjustmentHeader.SeqID = Convert.ToInt64(RetValue);
                    Result = adjustmentHeader.SeqID;
                }
            }
            return Result;
        }
        public long CreateNewStockAdjustmentDtl(StockAdjustmentDetails adjustmentDetails)
        {
            long Result = 0;
            string spName = "CreateNewStockAdjustmentDtl";
            var param = new DynamicParameters();
            param.Add("@HeaderSeqID", adjustmentDetails.HeaderSeqID);
            param.Add("@RefNumber",adjustmentDetails.RefNumber);
            param.Add("@DrugCode", adjustmentDetails.DrugCode);
            param.Add("@BeforeBatch", adjustmentDetails.BeforeBatch);
            param.Add("@BeforeExpiry", adjustmentDetails.BeforeExpiry);
            param.Add("@BeforeStock", adjustmentDetails.BeforeStock);
            param.Add("@BeforeCost", adjustmentDetails.BeforeCost);
            param.Add("@BeforeMRP", adjustmentDetails.BeforeMRP);
            param.Add("@AfterBatch", adjustmentDetails.AfterBatch);
            param.Add("@AfterExpiry", adjustmentDetails.AfterExpiry);
            param.Add("@AfterStock", adjustmentDetails.AfterStock);
            param.Add("@AfterCost", adjustmentDetails.AfterCost);
            param.Add("@AfterMRP", adjustmentDetails.AfterMRP);
            param.Add("@StoreName", adjustmentDetails.StoreName);
            param.Add("@User_Comments",adjustmentDetails.User_Comments);
            param.Add("@Approver_Comments", adjustmentDetails.Approver_Comments);
            param.Add("@CreatedDatetime", adjustmentDetails.CreatedDatetime);
            param.Add("@CreatedUser", adjustmentDetails.CreatedUser);
            param.Add("@ModifiedDatetime",adjustmentDetails.ModifiedDatetime);
            param.Add("@ModifiedUser", adjustmentDetails.ModifiedUser);
            param.Add("@IsApprove", adjustmentDetails.IsApprove);
            param.Add("@Status",adjustmentDetails.Status);

            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
            {
                Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
            }
            return Result;
        }
        public long UpdateNewStockAdjustmentDtlForApproval(StockAdjustmentDetails adjustmentDetails)
        {
            long Result = 0;
            string spName = "UpdateNewStockAdjustmentDtlForApproval";
            var param = new DynamicParameters();
            param.Add("@HeaderSeqID", adjustmentDetails.HeaderSeqID);
            //param.Add("@RefNumber", adjustmentDetails.RefNumber);
            param.Add("@DrugCode", adjustmentDetails.DrugCode);
            param.Add("@BeforeBatch", adjustmentDetails.BeforeBatch);
            param.Add("@BeforeExpiry", adjustmentDetails.BeforeExpiry);
            param.Add("@BeforeStock", adjustmentDetails.BeforeStock);
            param.Add("@BeforeCost", adjustmentDetails.BeforeCost);
            param.Add("@BeforeMRP", adjustmentDetails.BeforeMRP);
            param.Add("@AfterBatch", adjustmentDetails.AfterBatch);
            param.Add("@AfterExpiry", adjustmentDetails.AfterExpiry);
            param.Add("@AfterStock", adjustmentDetails.AfterStock);
            param.Add("@AfterCost", adjustmentDetails.AfterCost);
            param.Add("@AfterMRP", adjustmentDetails.AfterMRP);
            param.Add("@StoreName", adjustmentDetails.StoreName);
            param.Add("@Approver_Comments", adjustmentDetails.Approver_Comments);
            param.Add("@CreatedDatetime", adjustmentDetails.CreatedDatetime);
            param.Add("@CreatedUser", adjustmentDetails.CreatedUser);
            param.Add("@ModifiedDatetime", adjustmentDetails.ModifiedDatetime);
            param.Add("@ModifiedUser", adjustmentDetails.ModifiedUser);
            param.Add("@IsApprove", adjustmentDetails.IsApprove);
            param.Add("@Status", adjustmentDetails.Status);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
            {
                Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
            }
            return Result;
        }
        public long UpdateCurrentStockCosting(int DrugCode,string CurBatch, string ChBatch,string ExPiry,int Qty,decimal Cost,decimal MRP,string Store,string Remarks, string RefNumber)
        {
            long Result = 0;
            string spName = "UpdateCurrentStockCosting";
            var param = new DynamicParameters();
            param.Add("@DrugCode", DrugCode);
            param.Add("@CurrentBatch", CurBatch);
            param.Add("@ChangeBatch", ChBatch);
            param.Add("@Cost", Cost);
            param.Add("@MRP", MRP);
            param.Add("@Expiry", ExPiry);
            param.Add("@Stock", Qty);
            param.Add("@StoreName", Store);
            param.Add("@remarks", Remarks);
            param.Add("@RefNumber", RefNumber);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
            {
                Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
            }
            return Result;
        }
        public long IsStockAdjustmentExists(int DrugCode, string CurBatch, string Store)
        {
            long Result = 0;
            string spName = "IsStockAdjustmentExists";
            var param = new DynamicParameters();
            param.Add("@Batch", CurBatch);
            param.Add("@DrugCode", DrugCode);
            param.Add("@StoreName", Store);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
            {
                object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                if (RetValue != null)
                {
                    Result = Convert.ToInt64(RetValue);
                }
            }
            return Result;
        }

        
        public long UpdateStockAdjustmentHeaderBySeqID(StockAdjustmentHeader adjustmentHeader)
        {
            long Result = 0;
            string spName = "UpdateStockAdjustmentHeaderBySeqID";
            var param = new DynamicParameters();
            param.Add("@SeqID", adjustmentHeader.SeqID);
            param.Add("@ModifiedDatetime", adjustmentHeader.ModifiedDatetime);
            param.Add("@ModifiedUser", adjustmentHeader.ModifiedUser);
            param.Add("@IsApproved", adjustmentHeader.IsApproved);
            param.Add("@Status", adjustmentHeader.Status);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
            {
                Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
            }
            return Result;
        }
        public long DeleteStockadjustmentBySeqID(long SeqID)
        {
            long Result = 0;
            string spName = "DeleteStockadjustmentBySeqID";
            var param = new DynamicParameters();
            param.Add("@HeaderSeqID", SeqID);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
            {
                Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
            }
            return Result;
        }
        public List<StockAdjustmentInfo> GetStockAdjustment(long HospitalId,long ClinicID)
        {
            List<StockAdjustmentInfo> lstResult = new List<StockAdjustmentInfo>();
            try
            {
                string spName = "GetStockAdjustment";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<StockAdjustmentInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<StockAdjustmentInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public List<StockAdjustmentInfo> GetStockAdjustmentForApproval(long HospitalId, long ClinicID)
        {
            List<StockAdjustmentInfo> lstResult = new List<StockAdjustmentInfo>();
            try
            {
                string spName = "GetStockAdjustmentForApproval";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<StockAdjustmentInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<StockAdjustmentInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }


        public List<StockAdjustmentInfo> GetStockAdjustmentDetailsByRefNo(long HospitalId, long ClinicID, string RefNo)
        {
            List<StockAdjustmentInfo> lstResult = new List<StockAdjustmentInfo>();
            try
            {
                string spName = "GetStockAdjustmentDetailsByRefNo";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);
                param.Add("@ClinicID", ClinicID);
                param.Add("@RefNo", RefNo);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<StockAdjustmentInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<StockAdjustmentInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public List<StockAdjustmentInfo> GetStockAdjustmentHistoryByDrugCodeAndStore(long HospitalId, long DrugCode, string StoreName,string BatchNo)
        {
            List<StockAdjustmentInfo> lstResult = new List<StockAdjustmentInfo>();
            try
            {
                string spName = "GetStockAdjustmentHistoryByDrugCodeAndStore";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalId);
                param.Add("@DrugCode", DrugCode);
                param.Add("@StoreName", StoreName);
                param.Add("BatchNo", BatchNo);

                
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<StockAdjustmentInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<StockAdjustmentInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public List<StockAdjustmentInfo> IsStockAdjustmentApproved(int DrugCode, string CurBatch, string Store)
        {
            List<StockAdjustmentInfo> lstResult = new List<StockAdjustmentInfo>();
            string spName = "IsStockAdjustmentApproved";
            var param = new DynamicParameters();
            param.Add("@Batch", CurBatch);
            param.Add("@DrugCode", DrugCode);
            param.Add("@StoreName", Store);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
            {
                lstResult = db.Query<StockAdjustmentInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<StockAdjustmentInfo>();

            }
            return lstResult;
        }

        public long UpdateIsApproveforStockAdjustmentDetails(int DrugCode, int IsApprove, string ModifiedDatetime, string ModifiedUser, string StoreName, string Status,string BatchNo,string ApproverComments,string RefNumber)
        {
            long Result = 0;
            string spName = "UpdateIsApproveforStockAdjustmentDetails";
            var param = new DynamicParameters();
            param.Add("@DrugCode",DrugCode);
            param.Add("@IsApprove", IsApprove);
            param.Add("@ModifiedDatetime", ModifiedDatetime);
            param.Add("@ModifiedUser", ModifiedUser);
            param.Add("@StoreName", StoreName);
            param.Add("@Status", Status);
            param.Add("@BatchNo", BatchNo);
            param.Add("@ApproverComments", ApproverComments);
            param.Add("@RefNumber", RefNumber);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
            {
                Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
            }
            return Result;
        }


        public List<DrugInfo> GetCurrentStockHistoryByDrugCodeByCosting(int DrugCode, long HospitalID, long ClinicID)
        {
            List<DrugInfo> lstResult = new List<DrugInfo>();
            try
            {
                string spName = "GetCurrentStockHistoryByDrugCodeByCosting";
                var param = new DynamicParameters();
                param.Add("@PH_CUR_DRUGCODE", DrugCode);
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);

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

        public List<DrugFreeSearch> GetDrugFromDrugMasterByclinic(string SearchTearm, long HospitalID,long ClinicId)
        {
            List<DrugFreeSearch> lstResult = new List<DrugFreeSearch>();
            try
            {
                string spName = "GetDrugFromDrugMasterByclinic";
                var param = new DynamicParameters();
                param.Add("@PH_ITEM_DRUGNAME_BRAND", SearchTearm);
                param.Add("@HospitalId", HospitalID);
                param.Add("@ClinicId", ClinicId);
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

        public List<DrugFreeSearch> GetDrugFromDrugMasterHistoryByclinic(string SearchTearm, long HospitalID, long ClinicId)
        {
            List<DrugFreeSearch> lstResult = new List<DrugFreeSearch>();
            try
            {
                string spName = "GetDrugFromDrugMasterHistoryByclinic";
                var param = new DynamicParameters();
                param.Add("@PH_ITEM_DRUGNAME_BRAND", SearchTearm);
                param.Add("@HospitalId", HospitalID);
                param.Add("@ClinicId", ClinicId);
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
        public List<Login> GetUserDetailsForStockAdjustmentByHospitalId(long HospitalID, long ClinicID,long FeatureId)
        {
            List<Login> lstResult = new List<Login>();
            try
            {
                string spName = "GetUserDetailsForStockAdjustmentByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalID);
                param.Add("@ClinicID", ClinicID);
                param.Add("@FeatureId", FeatureId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<Login>(spName, param, commandType: CommandType.StoredProcedure).AsList<Login>();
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
