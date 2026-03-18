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
using BizLayer.Domain;

namespace PharmacyBizLayer.Repo
{
    public class CurrentStockRepo : ICurrentStockRepo
    {
        private readonly IPHDBConnection _dBConnection;
        private readonly IConfiguration _configuration;
        private readonly IErrorlog _errorlog;

        public CurrentStockRepo(IPHDBConnection dBConnection,IConfiguration configuration, IErrorlog errorlog)
        {
            _dBConnection = dBConnection;
            _configuration = configuration;
            _errorlog = errorlog;
        }
        public List<CurrentStockInfo> GetCurrentStockDetailsBySearch(string storeName, string search)
        {
            List<CurrentStockInfo> lstResult = new List<CurrentStockInfo>();
            try
            {

                string spName = "GetCurrentStockReport";
                var param = new DynamicParameters();
                param.Add("@StoreName", storeName);
                param.Add("@Search", search);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<CurrentStockInfo>(spName, param,
                     commandType: CommandType.StoredProcedure).AsList<CurrentStockInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<CurrentStockInfo> GetStockStatementProductList(long ItemCatId, string StoreName, string Search, long HospitalId, long Clinicid)
        {
            List<CurrentStockInfo> lstresult = new List<CurrentStockInfo>();
            try
            {
                string SpName = "GetStockStatementProductList";
                var param = new DynamicParameters();
                param.Add("@ItemCatId", ItemCatId);
                param.Add("@StoreName", StoreName);
                param.Add("@Search", Search);
                param.Add("@HospitalId", HospitalId);
                param.Add("@ClinicID", Clinicid);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstresult = db.Query<CurrentStockInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<CurrentStockInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog("GetStockStatementProductList " + ex.ToString());
            }

            return lstresult;
        }


        public List<CurrentStockInfo> GetLabreagentStatementProductList(long ItemCatId, string StoreName, string Search, long HospitalId) // labreagent 425
        {
            List<CurrentStockInfo> lstresult = new List<CurrentStockInfo>();
            try
            {
                string SpName = "GetLabreagentStatementProductList";
                var param = new DynamicParameters();
                param.Add("@ItemCatId", ItemCatId);
                param.Add("@StoreName", StoreName);
                param.Add("@Search", Search);
                param.Add("@HospitalId", HospitalId);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstresult = db.Query<CurrentStockInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<CurrentStockInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog("GetLabreagentStatementProductList " + ex.ToString());
            }

            return lstresult;
        }


        //Ticket no 425 Labreage loade more stock statment
        public List<CurrentStockInfo> GetLabReagentStockStatementProductList(long ItemCatId, string StoreName, string Search, long HospitalId)
        {
            List<CurrentStockInfo> lstresult = new List<CurrentStockInfo>();
            try
            {
                string SpName = "GetLabReagentStockStatementProductList";
                var param = new DynamicParameters();
                param.Add("@ItemCatId", ItemCatId);
                param.Add("@StoreName", StoreName);
                param.Add("@Search", Search);
                param.Add("@HospitalId", HospitalId);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstresult = db.Query<CurrentStockInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<CurrentStockInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog("GetLabReagentStockStatementProductList " + ex.ToString());
            }

            return lstresult;
        }


        public List<CurrentStockInfo> GetLoadMoreStockStatementProductList(long ItemCatId, string StoreName, string Search, long HospitalId)
        {
            List<CurrentStockInfo> lstresult = new List<CurrentStockInfo>();
            try
            {
                string SpName = "GetLoadMoreStockStatementProductList";
                var param = new DynamicParameters();
                param.Add("@ItemCatId", ItemCatId);
                param.Add("@StoreName", StoreName);
                param.Add("@Search", Search);
                param.Add("@HospitalId", HospitalId);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstresult = db.Query<CurrentStockInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<CurrentStockInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog("GetLoadMoreStockStatementProductList " + ex.ToString());
            }

            return lstresult;
        }

        //Ticket no 425 Drug Stock statement labreagent
        public List<CurrentStockInfo> CreateLabreagentStockStatementByPrint(long HospitalId, string StoreName, string search, long ItemCatId)
        {
            List<CurrentStockInfo> lstresult = new List<CurrentStockInfo>();
            try
            {
                string SpName = "CreateLabreagentStockStatementByPrint";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);
                param.Add("@StoreName", StoreName);
                param.Add("@Search", search);
                param.Add("@ItemCatId", ItemCatId);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstresult = db.Query<CurrentStockInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<CurrentStockInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog("CreateLabreagentStockStatementByPrint " + ex.ToString());
            }

            return lstresult;
        }
        public List<StockMovementDetails> GetStockMovementDetailsByDrugCode(long DrugCode)
        {
            List<StockMovementDetails> lstResult = new List<StockMovementDetails>();
            try
            {
                string SpName = "GetStockMovementDetailsByDrugCode";
                var param = new DynamicParameters();
                param.Add("@DrugCode", DrugCode);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<StockMovementDetails>(SpName, param, commandType: CommandType.StoredProcedure).AsList<StockMovementDetails>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog("GetStockMovementDetailsByDrugCode " + ex.ToString());
            }

            return lstResult;
        }
        public List<CurrentStockInfo> GetCurrentStockDetailsByHospitalId(long HospitalId)
        {
            List<CurrentStockInfo> lstResult = new List<CurrentStockInfo>();
            try
            {

                string spName = "GetCurrentStockByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<CurrentStockInfo>(spName, param,
                      commandType: CommandType.StoredProcedure).AsList<CurrentStockInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int GetCurrentStockDetailsBySeqId(int SeqId, long HospitalId)
        {
            int retValue = 0;

            try
            {

                string spName = "GetCurrentStockBySeqId";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);
                param.Add("@DrugCode", SeqId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    object value = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (value != null)
                    {
                        retValue = Convert.ToInt32(value);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }
        public List<StockMovementInfo> GetStockMovementByDate(string FromDate, string ToDate, long HospitalID)
        {
            List<StockMovementInfo> lstResult = new List<StockMovementInfo>();
            try
            {
                string SpName = "GetStockMovementByDate";
                var param = new DynamicParameters();
                param.Add("@FromDate", FromDate);
                param.Add("@ToDate", ToDate);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<StockMovementInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<StockMovementInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog("GetStockMovementDetailsByDrugCode " + ex.ToString());
            }

            return lstResult;
        }
        public List<StockMovementInfo> GetStockMovementByDrugCode(string FromDate, string ToDate, long HospitalID, long DrugCode)
        {
            List<StockMovementInfo> lstResult = new List<StockMovementInfo>();
            try
            {
                string SpName = "GetStockMovementByDrugCode";
                var param = new DynamicParameters();
                param.Add("@FromDate", FromDate);
                param.Add("@ToDate", ToDate);
                param.Add("@HospitalID", HospitalID);
                param.Add("@DrugCode", DrugCode);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<StockMovementInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<StockMovementInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog("GetStockMovementDetailsByDrugCode " + ex.ToString());
            }

            return lstResult;
        }
        public List<StockMovementInfo> GetStockMovementByDrugCodeAndStore(string FromDate, string ToDate, long HospitalID, long DrugCode, string Store)
        {
            List<StockMovementInfo> lstResult = new List<StockMovementInfo>();
            try
            {
                string SpName = "GetStockMovementHeaderByDrugCodeAndStore";
                var param = new DynamicParameters();
                param.Add("@FromDate", FromDate);
                param.Add("@ToDate", ToDate);
                param.Add("@HospitalID", HospitalID);
                param.Add("@DrugCode", DrugCode);
                param.Add("@StoreName", Store);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<StockMovementInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<StockMovementInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog("GetStockMovementDetailsByDrugCode " + ex.ToString());
            }

            return lstResult;
        }
        public List<StockMovementInfo> GetStockMovementByStore(string FromDate, string ToDate, long HospitalID, string Store)
        {
            List<StockMovementInfo> lstResult = new List<StockMovementInfo>();
            try
            {
                string SpName = "GetStockMovementByStore";
                var param = new DynamicParameters();
                param.Add("@FromDate", FromDate);
                param.Add("@ToDate", ToDate);
                param.Add("@HospitalID", HospitalID);
                param.Add("@StoreName", Store);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<StockMovementInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<StockMovementInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog("GetStockMovementDetailsByDrugCode " + ex.ToString());
            }

            return lstResult;
        }
        public List<StockMovementInfo> GetStockMovementDetailsByDrugCodeAndStore(string Start, string To, long HospitalID, int DrugCode, string Waherhoues, string BatchNo)
        {
            List<StockMovementInfo> lstResult = new List<StockMovementInfo>();
            try
            {
                string SpName = "GetStockMovementByDrugCodeAndStore";
                var param = new DynamicParameters();
                param.Add("@FromDate", Start);
                param.Add("@ToDate", To);
                param.Add("@HospitalID", HospitalID);
                param.Add("@DrugCode", DrugCode);
                param.Add("@StoreName", Waherhoues);
                param.Add("@BatchNo", BatchNo);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<StockMovementInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<StockMovementInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog("GetStockMovementDetailsByDrugCodeAndStore " + ex.ToString());
            }

            return lstResult;

        }
        public List<CurrentStockInfo> GetCurrentStockByBatchNo(string batchNumber, string StoreName)
        {
            List<CurrentStockInfo> lstResult = new List<CurrentStockInfo>();
            try
            {
                string SpName = "GetCurrentStockByBatchNumber";
                var param = new DynamicParameters();
                param.Add("@StoreName", StoreName);
                param.Add("@BatchNo", batchNumber);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<CurrentStockInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<CurrentStockInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog("GetCurrentStockByBatchNo " + ex.ToString());
            }

            return lstResult;
        }
        public List<StockMovementInfo> GetStockMovementsByCond(int DrugCode, string FromDate, string ToDate, long HospitalID, string Store)
        {
            List<StockMovementInfo> lstResult = new List<StockMovementInfo>();
            try
            {
                string SpName = "GetStockMovementsByCond";
                var param = new DynamicParameters();
                param.Add("@DrugCode", DrugCode);
                param.Add("@HospitalID", HospitalID);
                param.Add("@StartDate", FromDate);
                param.Add("@EndDate", ToDate);
                param.Add("@StoreName", Store);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<StockMovementInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<StockMovementInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog("GetStockMovementDetailsByDrugCode " + ex.ToString());
            }

            return lstResult;
        }
        public int GetCureentStockByCond(int DrugCode, string Batch, string Store)
        {
            int retValue = 0;

            try
            {
                string spName = "GetCureentStockByCond";
                var param = new DynamicParameters();
                param.Add("@PH_CUR_DRUGCODE", DrugCode);
                param.Add("@PH_CUR_STOCK_BATCHNO", Batch);
                param.Add("@PH_CUR_STOCK_STORENAME", Store);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    object value = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (value != null)
                    {
                        retValue = Convert.ToInt32(value);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }

        #region Selvendiran
        public List<CurrentStockInfo> GetExpiredDrugByStore(string storeName, int HospitalID)
        {
            List<CurrentStockInfo> lstResult = new List<CurrentStockInfo>();
            try
            {

                string spName = "GetExpiredDrugByStore";
                var param = new DynamicParameters();
                param.Add("@PH_CUR_STOCK_STORENAME", storeName);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<CurrentStockInfo>(spName, param,
                      commandType: CommandType.StoredProcedure).AsList<CurrentStockInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        #endregion
        #region ABdullah
        public List<CurrentStockInfo> CreateStockStatementByPrint(long HospitalId, string StoreName, string search, long ItemCatId, long ClinicID)
        {
            List<CurrentStockInfo> lstresult = new List<CurrentStockInfo>();
            try
            {
                string SpName = "CreateStockStatementByPrint";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);
                param.Add("@StoreName", StoreName);
                param.Add("@Search", search);
                param.Add("@ItemCatId", ItemCatId);
                param.Add("@ClinicID", ClinicID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstresult = db.Query<CurrentStockInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<CurrentStockInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog("CreateStockStatementByPrint " + ex.ToString());
            }

            return lstresult;
        }

        public List<ClientDeatilsInfo> GetClientDetailsById(long HospitalId)
        {
            List<ClientDeatilsInfo> lstresult = new List<ClientDeatilsInfo>();
            try
            {
                string SpName = "GetClientDetailsByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstresult = db.Query<ClientDeatilsInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<ClientDeatilsInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog("GetClientDetailsById " + ex.ToString());
            }

            return lstresult;
        }
        #endregion
    }
}
