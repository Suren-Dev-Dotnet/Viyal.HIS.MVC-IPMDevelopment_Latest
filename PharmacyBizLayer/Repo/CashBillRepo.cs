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
using Dapper;
using System.Collections;
using BizLayer.Domain;
using System.Linq;

namespace PharmacyBizLayer.Repo
{
    public class CashBillRepo : ICashBillRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IHISDBconnection _hISDBconnection;
        private readonly IConfiguration _configuration;
        private readonly IErrorlog _errorlog;
        private readonly IPHDBConnection _IdBConnection;
        public CashBillRepo(IDBConnection dBConnection, IHISDBconnection hISDBconnection, IConfiguration configuration, IErrorlog errorlog, IPHDBConnection iDBConnection)
        {
            _dBConnection = dBConnection;
            _hISDBconnection = hISDBconnection;
            _configuration = configuration;
            _errorlog = errorlog;
            _IdBConnection = iDBConnection;
        }
        public int CreateNewCashBillHeader(CashBillPatInfo cashBillPatInfo)
        {
            int Result = 0;
            try
            {
                string spName = "CreateNewCashBillHeader";
                var param = new DynamicParameters();
                param.Add("@PH_CSH_BILLNO", cashBillPatInfo.BillNo);
                param.Add("@PH_CSH_BILLDT", cashBillPatInfo.BillDate);
                param.Add("@PH_CSH_PATID", cashBillPatInfo.PatientID);
                param.Add("@PH_CSH_PATTYPE", cashBillPatInfo.PatientType);
                param.Add("@PH_CSH_PROCESSKEY", cashBillPatInfo.ProcessKey);
                param.Add("@PH_CSH_PATNAME", cashBillPatInfo.PatientName);
                param.Add("@PH_CSH_PATSALUTATION", cashBillPatInfo.PatSaluation);
                param.Add("@PH_CSH_PATSEX", cashBillPatInfo.PatSex);
                param.Add("@PH_CSH_PHONE", cashBillPatInfo.PhoneNumber);
                param.Add("@PH_CSH_NETTAMOUNT", cashBillPatInfo.NetAmount);
                param.Add("@PH_CSH_ROUNDOFF", cashBillPatInfo.Roundoff);
                param.Add("@PH_CSH_TAXAMOUNT", cashBillPatInfo.TaxAmount);
                param.Add("@PH_CSH_CONCESSION", cashBillPatInfo.consession);
                param.Add("@PH_CSH_TOTAMOUNT", cashBillPatInfo.TotalAmount);
                param.Add("@PH_CSH_FINYEAR", cashBillPatInfo.FinYear);
                param.Add("@PH_CSH_PAYMENTMODE", cashBillPatInfo.Paymentmode);
                param.Add("@PH_CSH_CASHRECIVEDAMT", cashBillPatInfo.CashRecivedAmont);
                param.Add("@PH_CSH_CCARDRECIEVEDAMT", cashBillPatInfo.CardRecivedAmount);
                param.Add("@PH_CSH_PENDINGTOPAY", cashBillPatInfo.pendingtoPay);
                param.Add("@PH_CSH_ADVANCEADJUSTED", cashBillPatInfo.CashAdvanceAdjusted);
                param.Add("@PH_CSH_ADVANCEVOUCHERNO", cashBillPatInfo.CashAdvanceVoucherNo);
                param.Add("@PH_CSH_CURRENTPENDING_AMOUNT", cashBillPatInfo.CurrentPendingAmount);
                param.Add("@PH_CSH_ISactive", cashBillPatInfo.IsActive);
                param.Add("@PH_CSH_CreateDUser", cashBillPatInfo.CreatedUser);
                param.Add("@PH_CSH_PRECRIPTIONID", cashBillPatInfo.PRECRIPTIONID);
                param.Add("@PH_CSH_REFUNDAMT", cashBillPatInfo.RefoundAmount);
                param.Add("@PH_CSH_CURREFUNDAMT", cashBillPatInfo.CurrentRefoundAmount);
                param.Add("@PH_REF_DOCTOR", cashBillPatInfo.RefDoctor);
                param.Add("@PH_FreeGroupName", cashBillPatInfo.GroupName);
                param.Add("@IsFree", cashBillPatInfo.isFree);
                param.Add("@PH_CSH_Relation", cashBillPatInfo.Relation);
                param.Add("@PH_CSH_TidNum", cashBillPatInfo.TidNumber);
                param.Add("@PH_CSH_CHEQUENO", cashBillPatInfo.Chequeno);
                param.Add("@PH_CSH_BANKNAME", cashBillPatInfo.Bankname);
                param.Add("@PH_CSH_CHEQUEDATE", cashBillPatInfo.Chequedate);
                param.Add("@PH_CSH_UTR_NO", cashBillPatInfo.Urnno);
                param.Add("@PH_CSH_LAST_FOURNUM", cashBillPatInfo.fournum);
                param.Add("@DiscountType", cashBillPatInfo.DiscountType);
                param.Add("@DiscountRate", cashBillPatInfo.DiscountRate);
                param.Add("@CashAmt", cashBillPatInfo.CashAmt);
                param.Add("@CreditCardAmt", cashBillPatInfo.CreditCardAmt);
                param.Add("@DebitCardAmt", cashBillPatInfo.DebitCardAmt);
                param.Add("@ThroughBankAmt", cashBillPatInfo.ThroughBankAmt);
                param.Add("@ChequeAmt", cashBillPatInfo.ChequeAmt);
                param.Add("@CreditCardNumber", cashBillPatInfo.CreditCardNumber);
                param.Add("@DebitCardNumber", cashBillPatInfo.DebitCardNumber);
                param.Add("@ChequeNo", cashBillPatInfo.Chequeno);
                param.Add("@HospitalID", cashBillPatInfo.HospitalID);
                param.Add("@StoreName", cashBillPatInfo.StoreName);
                param.Add("@IsCompanyBill", cashBillPatInfo.IsCompanyBill);
                param.Add("@PH_CSH_CompanyId", cashBillPatInfo.PH_CSH_CompanyId);
                param.Add("@PH_CSH_Company", cashBillPatInfo.PH_CSH_Company);
                param.Add("@PH_CSH_StaffCode", cashBillPatInfo.PH_CSH_StaffCode);
                param.Add("@PH_CSH_Department", cashBillPatInfo.PH_CSH_Department);
                param.Add("@PH_CSH_IsResponse", cashBillPatInfo.PH_CSH_IsResponse);
                param.Add("@PatinetAge", cashBillPatInfo.PatinetAge);
                param.Add("@IsIntent", cashBillPatInfo.IsIntent);
                param.Add("@IsInsuranceBill", cashBillPatInfo.IsInsuranceBill);
                param.Add("@InsuranceId", cashBillPatInfo.InsuranceId);
                param.Add("@InsuranceName", cashBillPatInfo.InsuranceName);
                param.Add("@ClinicID", cashBillPatInfo.ClinicID);
                param.Add("@Isroundoff", cashBillPatInfo.Isroundoff);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }

        public int CreateNewCashBillDetails(CashBillDeatilsInfo cashBillDeatilsInfo)
        {
            int Result = 0;
            try
            {
                string spName = "CreateNewCashBillDetails";
                var param = new DynamicParameters();
                param.Add("@PH_CSHDTL_BILLNO", cashBillDeatilsInfo.PH_CSHDTL_BILLNO);
                param.Add("@PH_CSHDTL_DRUGCODE", cashBillDeatilsInfo.PH_CSHDTL_DRUGCODE);
                param.Add("@PH_CSHDTL_DRUG_QTY", cashBillDeatilsInfo.PH_CSHDTL_DRUG_QTY);
                param.Add("@PH_CSHDTL_DRUGBATCHNO", cashBillDeatilsInfo.PH_CSHDTL_DRUGBATCHNO);
                param.Add("@PH_CSHDTL_DRUGEXPIRYDT", cashBillDeatilsInfo.PH_CSHDTL_DRUGEXPIRYDT);
                param.Add("@PH_CSHDTL_DRUG_AMTEACH", cashBillDeatilsInfo.PH_CSHDTL_DRUG_AMTEACH);
                param.Add("@PH_CSHDTL_DRUG_ROWTOTALAMT", cashBillDeatilsInfo.PH_CSHDTL_DRUG_ROWTOTALAMT);
                param.Add("@PH_CSHDTL_DRUG_CONCESSION_AMT", cashBillDeatilsInfo.PH_CSHDTL_DRUG_CONCESSION_AMT);
                param.Add("@PH_CSHDTL_DRUG_TAXPERCENT", cashBillDeatilsInfo.PH_CSHDTL_DRUG_TAXPERCENT);
                param.Add("@PHCSHDTL_DRUG_TAXVALUE", cashBillDeatilsInfo.PHCSHDTL_DRUG_TAXVALUE);
                param.Add("@PH_CSHDTL_DRUG_NETTAMT", cashBillDeatilsInfo.PH_CSHDTL_DRUG_NETTAMT);
                param.Add("@PH_CSHDTL_DRUG_ISACTIVE", cashBillDeatilsInfo.PH_CSHDTL_DRUG_ISACTIVE);
                param.Add("@PH_CSHDTL_DRUGSTOCK_BEFOREDISPENSE", cashBillDeatilsInfo.PH_CSHDTL_DRUGSTOCK_BEFOREDISPENSE);
                param.Add("@DiscountPrecenatge", cashBillDeatilsInfo.DiscountPrecenatge);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int InsertStockMovement(StockMovement stockMovement)
        {
            int Result = 0;
            try
            {
                string spName = "InsertStockMovement";
                var param = new DynamicParameters();
                param.Add("@PH_RUN_PROCESSIDKEY", stockMovement.PH_RUN_PROCESSIDKEY);
                param.Add("@PH_RUN_STORENAME", stockMovement.PH_RUN_STORENAME);
                param.Add("@PH_RUN_DRUGCODE", stockMovement.PH_RUN_DRUGCODE);
                param.Add("@PH_RUN_STOCK_TRANSACTVALUE", stockMovement.PH_RUN_STOCK_TRANSACTVALUE);
                param.Add("@PH_RUN_STOCK_AFTERTRANSACT", stockMovement.PH_RUN_STOCK_AFTERTRANSACT);
                param.Add("@PH_RUN_STOCK_LEFTOUTINBATCH", stockMovement.PH_RUN_STOCK_LEFTOUTINBATCH);
                param.Add("@PH_RUN_BATCHNO", stockMovement.PH_RUN_BATCHNO);
                param.Add("@PH_RUN_EXPIRYDT", stockMovement.PH_RUN_EXPIRYDT);
                param.Add("@PH_RUN_DOC_HDRNO", stockMovement.PH_RUN_DOC_HDRNO);
                param.Add("@PH_RUN_DOC_DTLNO", stockMovement.PH_RUN_DOC_DTLNO);
                param.Add("@PH_RUN_PROCESSDATE", stockMovement.PH_RUN_PROCESSDATE);
                param.Add("@PH_RUN_FINYEAR", stockMovement.PH_RUN_FINYEAR);
                param.Add("@PH_RUN_TRANSACT_ISACTIVE", stockMovement.PH_RUN_TRANSACT_ISACTIVE);
                param.Add("@PH_RUN_CREATEDUSER", stockMovement.PH_RUN_CREATEDUSER);
                param.Add("@PH_RUN_CREATEDDTTIME", stockMovement.PH_RUN_CREATEDDTTIME);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int UpdateCurrentStockMinus(int Stock, string StoreName, string Batch, int DrugCode, string Remarks, string Reference)
        {
            int Result = 0;
            try
            {
                string spName = "UpdateCurrentStockMinus";
                var param = new DynamicParameters();
                param.Add("@PH_CUR_STOCK", Stock);
                param.Add("@PH_CUR_STOCK_STORENAME", StoreName);
                param.Add("@PH_CUR_STOCK_BATCHNO", Batch);
                param.Add("@PH_CUR_DRUGCODE", DrugCode);
                param.Add("@remarks", Remarks);
                param.Add("@Reference", Reference);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }

        #region ToUpdateStockWithMRP_Rate Habib 21/10/2021
        public int UpdateCurrentStock_With_PurCost_MRP(int Stock, decimal PurchaseCost, decimal MRP, string StoreName, string Batch, int DrugCode, string Remarks, string Reference)
        {
            int Result = 0;

            try
            {
                string spName = "UpdateCurrentStock_With_PurCost_MRP";
                var param = new DynamicParameters();
                param.Add("@PH_CUR_STOCK", Stock);
                param.Add("@PH_CUR_STOCK_PURCHCOST", PurchaseCost);
                param.Add("@PH_CUR_STOCK_BILLINGPRICE", MRP);
                param.Add("@PH_CUR_STOCK_STORENAME", StoreName);
                param.Add("@PH_CUR_STOCK_BATCHNO", Batch);
                param.Add("@PH_CUR_DRUGCODE", DrugCode);
                param.Add("@remarks", Remarks);
                param.Add("@Reference", Reference);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Result;
        }
        #endregion
        public List<CurrentStockTimeStamp> GetTimeStampByBatch(string Batch, int DurgCode, string StoreName)
        {
            List<CurrentStockTimeStamp> lstResult = new List<CurrentStockTimeStamp>();
            try
            {
                string spName = "GetTimeStampByBatch";
                var param = new DynamicParameters();
                param.Add("@PH_CUR_STOCK_BATCHNO", Batch);
                param.Add("@PH_CUR_STOCK_STORENAME", StoreName);
                param.Add("@PH_CUR_DRUGCODE", DurgCode);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<CurrentStockTimeStamp>(spName, param, commandType: CommandType.StoredProcedure).AsList<CurrentStockTimeStamp>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<CurrentStockTimeStamp> GetTimeStampByTimeStamp(string Batch, int DurgCode, string StoreName, byte[] LastTimeUpdate)
        {
            List<CurrentStockTimeStamp> lstResult = new List<CurrentStockTimeStamp>();
            try
            {
                string spName = "GetTimeStampByTimeStamp";
                var param = new DynamicParameters();
                param.Add("@PH_CUR_STOCK_BATCHNO", Batch);
                param.Add("@PH_CUR_STOCK_STORENAME", StoreName);
                param.Add("@PH_CUR_DRUGCODE", DurgCode);
                param.Add("@LastTimeStamp", LastTimeUpdate);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<CurrentStockTimeStamp>(spName, param, commandType: CommandType.StoredProcedure).AsList<CurrentStockTimeStamp>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        private long GetMaxBillNumber()
        {
            long MaxBillNo = 0;
            try
            {
                string spName = "GetMaxBillNumber";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, null, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        MaxBillNo = Convert.ToInt64(retValue);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return MaxBillNo;
        }
        private long GetBillNumber()
        {
            long MaxBillNo = 0;
            string spName = "GetBillNumber";
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
            {
                object retValue = db.ExecuteScalar<object>(spName, null, commandType: CommandType.StoredProcedure);
                if (retValue != null)
                {
                    MaxBillNo = Convert.ToInt64(retValue);
                }
            }
            return MaxBillNo;
        }
        public long GetCashBillNo()
        {
            long Result = 0;
            long MaxBillNo = GetMaxBillNumber();
            long BillConfig = GetBillNumber();
            BillConfig = BillConfig + 1;
            if (BillConfig <= MaxBillNo)
            {
                Result = MaxBillNo + 1;
            }
            else
            {
                Result = BillConfig;
            }
            return Result;
        }
        public List<BillHeader> GetCashBillHeaderByBillNo(long BillNumber)
        {
            List<BillHeader> lstResult = new List<BillHeader>();
            try
            {
                string spName = "GetCashBillHeaderByBillNo";
                var param = new DynamicParameters();
                param.Add("@PH_CSH_BILLNO", BillNumber);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<BillHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<BillHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }


        public List<SalesInfo> GetSalesReturnDtlforPrintByBillNo(long BillNumber,long HospitalID)
        {
            List<SalesInfo> lstResult = new List<SalesInfo>();
            try
            {
                string spName = "GetSalesReturnDtlforPrintByBillNo";
                var param = new DynamicParameters();
                param.Add("@PH_CSH_BILLNO", BillNumber);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<SalesInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<SalesInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        
        public List<BillHeader> GetBillnumberSearchbyClinicID(long BillNumber,long ClinicId)
        {
            List<BillHeader> lstResult = new List<BillHeader>();
            try
            {
                string spName = "GetBillnumberSearchbyClinicID";
                var param = new DynamicParameters();
                param.Add("@PH_CSH_BILLNO", BillNumber);
                param.Add("@ClinicID", ClinicId);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<BillHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<BillHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<CashBillDeatilsInfo> GetCashBillDeatilsByBillNo(long BillNumber)
        {
            List<CashBillDeatilsInfo> lstResult = new List<CashBillDeatilsInfo>();
            try
            {
                string spName = "GetCashBillDeatilsByBillNo";
                var param = new DynamicParameters();
                param.Add("@PH_CSH_BILLNO", BillNumber);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<CashBillDeatilsInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<CashBillDeatilsInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int UpdateBillConfig(long BillNo)
        {
            int Result = 0;
            string spName = "UpdateBillConfig";
            var param = new DynamicParameters();
            param.Add("@PH_BillNo", BillNo);

            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
            {
                Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
            }
            return Result;
        }
        public List<BillHeader> GetLast100BillHeader(long HospitalID, string StoreName,long ClinicID)
        {
            List<BillHeader> lstResult = new List<BillHeader>();
            try
            {
                string spName = "GetLast100BillHeader";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@StoreName", StoreName);
                param.Add("@ClinicID", ClinicID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<BillHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<BillHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int UpdateBillCancel(long BillNo)
        {
            int Result = 0;
            string spName = "UpdateBillCancel";
            var param = new DynamicParameters();
            param.Add("@PH_CSH_BILLNO", BillNo);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
            {
                Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
            }
            return Result;
        }
        public int UpdateBillDeatilsCancel(long BillNo)
        {
            int Result = 0;
            string spName = "UpdateBillDeatilsCancel";
            var param = new DynamicParameters();
            param.Add("@PH_CSHDTL_BILLNO", BillNo);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
            {
                Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
            }
            return Result;
        }

        public List<BillHeader> GetCashBillBySearch(string Search,long ClinicID)
        {
            List<BillHeader> lstResult = new List<BillHeader>();
            try
            {
                string spName = "GetCashBillBySearch";
                var param = new DynamicParameters();
                param.Add("@SearchTeram", Search);
                param.Add("@ClinicID", ClinicID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<BillHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<BillHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public int CreateStorePinDeatils(long userSeqid, string StoreName, long StoreCode)
        {
            int Result = 0;
            bool IsActive = false;
            try
            {
                string spName = "InsertStoreCodePin";
                var param = new DynamicParameters();
                param.Add("@UserSeqId", userSeqid);
                param.Add("@StoreName", StoreName);
                param.Add("@StoreCode", StoreCode);
                param.Add("@IsActive", IsActive = true);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;

        }
        public int UpdateStorePinDeatils(long userSeqid, string StoreName, long StoreCode)
        {
            int Result = 0;
            bool IsActive = false;
            try
            {
                string spName = "UpdateStoreCodePin";
                var param = new DynamicParameters();
                param.Add("@UserSeqId", userSeqid);
                param.Add("@StoreName", StoreName);
                param.Add("@StoreCode", StoreCode);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;

        }

        public List<DispensePin> GetStorePinDeatils()
        {

            List<DispensePin> lstResult = new List<DispensePin>();
            try
            {
                string spName = "GetStorePinDeatils";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<DispensePin>(spName, null,
                         commandType: CommandType.StoredProcedure).AsList<DispensePin>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<DispensePin> GetStorePinDeatilsByUserId(long userSeqid)
        {

            List<DispensePin> lstResult = new List<DispensePin>();
            try
            {
                string spName = "GetStorePinDeatilsByUserId";
                var param = new DynamicParameters();
                param.Add("@UserSeqId", userSeqid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<DispensePin>(spName, param,
                         commandType: CommandType.StoredProcedure).AsList<DispensePin>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<PatientDeatils> GetPatDeatilsBySearch(string Search, string StoreName, long HospitalId)
        {
            List<PatientDeatils> lstResult = new List<PatientDeatils>();
            try
            {
                if (Search == null)
                {
                    Search = "";
                }
                string spName = "GetPatDeatilsByMobileNo";
                var param = new DynamicParameters();
                param.Add("@Search", Search);
                param.Add("@StoreName", StoreName);
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<PatientDeatils>(spName, param, commandType: CommandType.StoredProcedure).AsList<PatientDeatils>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int UpdatePackQtyINDrugMaster(int DrugCode, int PackQty)
        {
            int Result = 0;
            string spName = "UpdatePackQtyINDrugMaster";
            var param = new DynamicParameters();
            param.Add("@DrugCode", DrugCode);
            param.Add("@PakQty", PackQty);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
            {
                Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
            }
            return Result;
        }
        public int UpdateGSTDrugMasterByCode(int DrugCode, decimal Gst)
        {
            int Result = 0;
            string spName = "UpdateGSTDrugMasterByCode";
            var param = new DynamicParameters();
            param.Add("@DrugCode", DrugCode);
            param.Add("@PH_ITEM_DRUG_VAT", Gst);
            param.Add("@PH_ITEM_GST", Gst);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
            {
                Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
            }
            return Result;
        }
        #region Habib
        public List<CashBillPatInfo> GetScheduleTypeReportData(string ScheduleType, string FromDate, string ToDate, string StoreName)
        {
            List<CashBillPatInfo> lstResult = new List<CashBillPatInfo>();
            try
            {
                if (StoreName == null)
                {
                    StoreName = "";
                }
                string SpName = "GetScheduleTypeReportData";
                var param = new DynamicParameters();
                param.Add("@ScheduleType", ScheduleType);
                param.Add("@StoreName", StoreName);
                param.Add("@FromDate", FromDate);
                param.Add("@ToDate", ToDate);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<CashBillPatInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<CashBillPatInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<HIS_Pat_AdmissionMain> GetIPDetailsByPatientID(string PatientID)
        {
            List<HIS_Pat_AdmissionMain> lstresult = new List<HIS_Pat_AdmissionMain>();
            try
            {
                string SpName = "GetIPDetailsByPatientID";
                var param = new DynamicParameters();
                param.Add("@PatientID", PatientID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("HIS")))
                {
                    lstresult = db.Query<HIS_Pat_AdmissionMain>(SpName, param, commandType: CommandType.StoredProcedure).AsList<HIS_Pat_AdmissionMain>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog("GetIPDetailsByPatientID " + ex.ToString());
            }

            return lstresult;
        }
        public int GetMaxIPOrderId_Config()
        {
            int result = 0;
            try
            {
                string SpName = "GetMaxIPOrderId_Config";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("HIS")))
                {
                    object retValue = db.ExecuteScalar<object>(SpName, null, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        result = Convert.ToInt32(retValue);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog("GetMaxIPOrderId_Config " + ex.ToString());
            }

            return result;
        }
        public int CreateNewHIS_IP_Order(HIS_IP_ORDER hIS_IP_ORDER)
        {
            int result = 0;
            try
            {
                string SpName = "CreateNewHIS_IP_Order";
                var param = new DynamicParameters();
                param.Add("@HIS_IP_ORDERID", hIS_IP_ORDER.HIS_IP_ORDERID);
                param.Add("@HIS_IP_ORDERStartDate", hIS_IP_ORDER.HIS_IP_ORDERStartDate);
                param.Add("@HIS_IP_OrderPatID", hIS_IP_ORDER.HIS_IP_OrderPatID);
                param.Add("@HIS_IP_ADMISSIONID", hIS_IP_ORDER.HIS_IP_ADMISSIONID);
                param.Add("@HIS_IP_ORDERTYPE", hIS_IP_ORDER.HIS_IP_ORDERTYPE);
                param.Add("@HIS_IP_OrderDt", hIS_IP_ORDER.HIS_IP_OrderDt);
                param.Add("@HIS_IP_ORDER_PayFlag", hIS_IP_ORDER.HIS_IP_ORDER_PayFlag);
                param.Add("@HIS_IP_FirstAdmitBedID", hIS_IP_ORDER.HIS_IP_FirstAdmitBedID);
                param.Add("@HIS_IP_CurrentBedID", hIS_IP_ORDER.HIS_IP_CurrentBedID);
                param.Add("@HIS_IP_OrdersClosed_Status", hIS_IP_ORDER.HIS_IP_OrdersClosed_Status);
                param.Add("@HIS_IP_OrderCreateDttime", hIS_IP_ORDER.HIS_IP_OrderCreateDttime);
                param.Add("@HIS_IP_OrderIsActive", hIS_IP_ORDER.HIS_IP_OrderIsActive);
                param.Add("@HIS_IP_LocationId", hIS_IP_ORDER.HIS_IP_LocationId);
                param.Add("@HIS_IP_Order_DocID", hIS_IP_ORDER.HIS_IP_Order_DocID);
                param.Add("@PH_Bill_no", hIS_IP_ORDER.PH_Bill_no);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("HIS")))
                {
                    result = db.Execute(SpName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog("CreateNewHIS_IP_Order " + ex.ToString());
            }

            return result;
        }
        public long CreateNewHIS_IP_OrderDtl(HIS_IP_ORDERDTL hIS_IP_ORDERDTL)
        {
            long result = 0;
            try
            {
                string SpName = "CreateNewHIS_IP_OrderDtl";
                var param = new DynamicParameters();
                param.Add("@HIS_IP_PatAdmissionID", hIS_IP_ORDERDTL.HIS_IP_PatAdmissionID);
                param.Add("@HIS_IP_ORDERID", hIS_IP_ORDERDTL.HIS_IP_ORDERID);
                param.Add("@HIS_IP_BedID_whileOrder", hIS_IP_ORDERDTL.HIS_IP_BedID_whileOrder);
                param.Add("@HIS_IP_ORDER_TestID", hIS_IP_ORDERDTL.HIS_IP_ORDER_TestID);
                param.Add("@HIS_IP_Order_Trans_Dt", hIS_IP_ORDERDTL.HIS_IP_Order_Trans_Dt);
                param.Add("@HIS_IP_ORDER_isStat", hIS_IP_ORDERDTL.HIS_IP_ORDER_isStat);
                param.Add("@HIS_IP_OrdQty", hIS_IP_ORDERDTL.HIS_IP_OrdQty);
                param.Add("@HIS_IP_OrdPrice", hIS_IP_ORDERDTL.HIS_IP_OrdPrice);
                param.Add("@HIS_IP_Ord_RowTotal", hIS_IP_ORDERDTL.HIS_IP_Ord_RowTotal);
                param.Add("@HIS_IP_ORDER_CancelFlag", hIS_IP_ORDERDTL.HIS_IP_ORDER_CancelFlag);
                param.Add("@HIS_IP_LocationId", hIS_IP_ORDERDTL.HIS_IP_LocationId);
                param.Add("@HIS_IP_Order_DocID", hIS_IP_ORDERDTL.HIS_IP_Order_DocID);
                param.Add("@HIS_IP_OrderCreatedUserCode", hIS_IP_ORDERDTL.HIS_IP_OrderCreatedUserCode);
                param.Add("@HIS_IP_OrderCreatedDttime", hIS_IP_ORDERDTL.HIS_IP_OrderCreatedDttime);
                param.Add("@ISPACKAGE", hIS_IP_ORDERDTL.ISPACKAGE);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("HIS")))
                {
                    object retvalue = db.ExecuteScalar<object>(SpName, param, commandType: CommandType.StoredProcedure);
                    if (retvalue != null)
                    {
                        result = Convert.ToInt64(retvalue);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog("CreateNewHIS_IP_OrderDtl " + ex.ToString());
            }

            return result;
        }
        public int UpdateIPOrder_Config(int HIS_IPOrderId)
        {
            int result = 0;
            try
            {
                string SpName = "UpdateIPOrder_Config";
                var param = new DynamicParameters();
                param.Add("@HIS_IPOrderID", HIS_IPOrderId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("HIS")))
                {
                    result = db.Execute(SpName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog("UpdateIPOrder_Config " + ex.ToString());
            }
            return result;
        }
        public int GetTestId_PHARM()
        {
            int result = 0;
            try
            {
                string SpName = "GetTestId_PHARM";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("HIS")))
                {
                    object retValue = db.ExecuteScalar<object>(SpName, null, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        result = Convert.ToInt32(retValue);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return result;
        }
        public bool IsDueBillByBillNo(long BillNo)
        {
            bool result = false;
            try
            {
                string SpName = "IsDueBillByBillNo";
                var param = new DynamicParameters();
                param.Add("@BillNo", BillNo);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    object retvalue = db.ExecuteScalar(SpName, param, commandType: CommandType.StoredProcedure);
                    if (retvalue != null)
                    {
                        result = true;
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return result;
        }
        #endregion

        #region ABdullah
        public List<BillHeader> GetDispenseBillBySearch(long HospitalID, string BillNo,long ClinicID)
        {
            List<BillHeader> lstResult = new List<BillHeader>();
            try
            {
                string spName = "GetDispenseBillBySearch";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@BillNo", BillNo);
                param.Add("@ClinicID", ClinicID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<BillHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<BillHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public string GetDispnesePurchaseExpiry(long HospitalId, long WareHouse)
        {
            string retValue = "";

            try
            {
                string spName = "GetDispenseExpiryDaysByWareHouse";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalId);
                param.Add("@WareHouse", WareHouse);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    object retvalue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    retValue = retvalue.ToString();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }
        public List<ClientWarehouseMapping> GetNoDueDetailsByHospitalId(long HospitalId, long WareHouse)
        {
            List<ClientWarehouseMapping> lstResult = new List<ClientWarehouseMapping>();
            try
            {
                string spName = "GetNoDueDetailsByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalId);
                param.Add("@WareHouse", WareHouse);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<ClientWarehouseMapping>(spName, param, commandType: CommandType.StoredProcedure).AsList<ClientWarehouseMapping>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        #endregion
        #region Selvendiran
        public List<BillHeader> GetDispenseBillBySearchAllCondtion(long HospitalID, string SearchTearm,long ClinicID)
        {
            List<BillHeader> lstResult = new List<BillHeader>();
            try
            {
                string spName = "GetDispenseBillBySearchAllCondtion";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@SearchTearm", SearchTearm);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<BillHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<BillHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<BillHeader> GetLast100CanceledBills(long HospitalID, string StoreName)
        {
            List<BillHeader> lstResult = new List<BillHeader>();
            try
            {
                string spName = "GetLast100CanceledBills";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@StoreName", StoreName);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<BillHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<BillHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<BillHeader> GetLast100CanceledBillsByDate(long HospitalID, string StoreName, string FromDt, string ToDt)
        {
            List<BillHeader> lstResult = new List<BillHeader>();
            try
            {
                string spName = "GetLast100CanceledBillsByDate";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@StoreName", StoreName);
                param.Add("@FromDate", FromDt);
                param.Add("@ToDate", ToDt);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<BillHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<BillHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<FreeDispanseInfo> GetFreeDispaneReport(long HospitalID, string FromDt, string ToDt)
        {
            List<FreeDispanseInfo> lstResult = new List<FreeDispanseInfo>();
            try
            {
                string spName = "GetFreeDispaneReport";
                var param = new DynamicParameters();
                param.Add("@StartDate", FromDt);
                param.Add("@EndDate", ToDt);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<FreeDispanseInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<FreeDispanseInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<FreeDispanseInfo> GetFreeDispaneReportByStoreName(long HospitalID, string FromDt, string ToDt, string StoreName)
        {
            List<FreeDispanseInfo> lstResult = new List<FreeDispanseInfo>();
            try
            {
                string spName = "GetFreeDispaneReportByStoreName";
                var param = new DynamicParameters();
                param.Add("@StartDate", FromDt);
                param.Add("@EndDate", ToDt);
                param.Add("@HospitalID", HospitalID);
                param.Add("@StoreName", StoreName);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<FreeDispanseInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<FreeDispanseInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public List<PatientDeatils> GetOtcDetailsBywareHouse(string StoreName, long HospitalId)
        {
            List<PatientDeatils> lstResult = new List<PatientDeatils>();
            try
            {
                string spName = "GetOtcDetailsBywareHouse";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalId);
                param.Add("@StoreName", StoreName);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<PatientDeatils>(spName, param, commandType: CommandType.StoredProcedure).AsList<PatientDeatils>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public List<PatientDeatils> GetOtcDetailsByBillNo(long BillNo, long HospitalId)
        {
            List<PatientDeatils> lstResult = new List<PatientDeatils>();
            try
            {
                string spName = "GetOtcDetailsByBillNo";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalId);
                param.Add("@BillNo", BillNo);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<PatientDeatils>(spName, param, commandType: CommandType.StoredProcedure).AsList<PatientDeatils>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public long GetMaxBillNoForOTC(long HospitalId)
        {
            long retValue = 0;
            try
            {
                string spName = "GetBillNoforOTC";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    object result = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);

                    retValue = Convert.ToInt64(result);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }
        public List<BillHeader> GetReprintDetailsByDate(long HospitalId, string BillNo, string BillSearch,
            string FromDate, string ToDate, string StoreName,int PageIndex,int PageSize,out int RecordCount,long ClinicId)

        {
            int Count = 0;
            List<BillHeader> lstResult = new List<BillHeader>();
            try
            {
                string spName = "GetDispenseDetailsByDate";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);
                param.Add("@BillNo", BillNo);
                param.Add("@BillSearch", BillSearch);
                param.Add("@FromDate", FromDate);
                param.Add("@ToDate", ToDate);
                param.Add("@StoreName", StoreName);
                param.Add("@PageIndex", PageIndex);
                param.Add("@PageSize", PageSize);
                param.Add("@RecordCount", dbType: DbType.Int32, direction: ParameterDirection.Output);
                param.Add("@ClinicId", ClinicId);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<BillHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<BillHeader>();
                }
                Count = param.Get<int>("@RecordCount");
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            RecordCount = Count;
            return lstResult;
        }
        public List<BillHeader> GetOtcEditPatDetails(long HospitalId, long BillNo)
        {
            List<BillHeader> lstResult = new List<BillHeader>();
            try
            {
                string spName = "GetOtcEditPatientDetailsByBillNo";
                var param = new DynamicParameters();
                param.Add("@BillNo", BillNo);
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                    lstResult = db.Query<BillHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<BillHeader>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;

        }

        public long UpdateOtcPatDetails(long HospitalId, BillHeader billHeader)
        {
            long retValue = 0;
            try
            {
                string spName = "UpdateOtcPatDetails";
                var param = new DynamicParameters();
                param.Add("@PH_CSH_BILLNO", billHeader.PH_CSH_BILLNO);
                param.Add("@PH_CSH_PATNAME", billHeader.PH_CSH_PATNAME);
                param.Add("@PH_CSH_PATSEX", billHeader.PH_CSH_PATSEX);
                param.Add("@PH_CSH_Relation", billHeader.PH_CSH_Relation);
                param.Add("@PH_REF_DOCTOR", billHeader.PH_REF_DOCTOR);
                param.Add("@PH_CSH_PHONE", billHeader.Mobile);
                param.Add("@PatinetAge", billHeader.PatinetAge);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                    retValue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }


        public long CreateIntentDetails(IntentDetails intentDetails, long HospitalId)
        {
            long retValue = 0;
            try
            {
                string spName = "CreateIntentDetails";
                var param = new DynamicParameters();
                param.Add("@PH_IntentName", intentDetails.PH_IntentName);
                param.Add("@PH_IntentAddress1", intentDetails.PH_IntentAddress1);
                param.Add("@PH_IntentAddress2", intentDetails.PH_IntentAddress2);
                param.Add("@PH_IntentCity", intentDetails.PH_IntentCityId);
                param.Add("@PH_IntentState", intentDetails.PH_IntentStateId);
                param.Add("@PH_IntentCountry", intentDetails.PH_IntentCountryId);
                param.Add("@PH_IntentEmail", intentDetails.PH_IntentEmail);
                param.Add("@PH_IntentTel", intentDetails.PH_IntentTel);
                param.Add("@PH_Mobile", intentDetails.PH_Mobile);
                param.Add("@HospitalId", HospitalId);
                param.Add("@IsActive", intentDetails.IsActive = true);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                    retValue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }


        public List<IntentDetails> GetIntentDetailsByHospitalId(long HospitalId)
        {
            List<IntentDetails> lstResult = new List<IntentDetails>();
            try
            {
                string spName = "GetIntentDetailsByHospitalId";
                var param = new DynamicParameters();

                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                    lstResult = db.Query<IntentDetails>(spName, param, commandType: CommandType.StoredProcedure).AsList<IntentDetails>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public List<IntentDetails> GetIntentDetailsBySeqId(long SeqId)
        {
            List<IntentDetails> lstResult = new List<IntentDetails>();
            try
            {
                string spName = "GetIntentDetailsBySeqId";
                var param = new DynamicParameters();
                param.Add("@SeqId", SeqId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                    lstResult = db.Query<IntentDetails>(spName, param, commandType: CommandType.StoredProcedure).AsList<IntentDetails>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public long UpdateIntentDetails(IntentDetails intentDetails)
        {
            long retValue = 0;
            try
            {
                string spName = "UpdateIntentDetails";
                var param = new DynamicParameters();
                param.Add("@SeqId", intentDetails.SeqId);
                param.Add("@PH_IntentName", intentDetails.PH_IntentName);
                param.Add("@PH_IntentAddress1", intentDetails.PH_IntentAddress1);
                param.Add("@PH_IntentAddress2", intentDetails.PH_IntentAddress2);
                param.Add("@PH_IntentCity", intentDetails.PH_IntentCityId);
                param.Add("@PH_IntentState", intentDetails.PH_IntentStateId);
                param.Add("@PH_IntentCountry", intentDetails.PH_IntentCountryId);
                param.Add("@PH_IntentEmail", intentDetails.PH_IntentEmail);
                param.Add("@PH_IntentTel", intentDetails.PH_IntentTel);
                param.Add("@PH_Mobile", intentDetails.PH_Mobile);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                    retValue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }

        public List<IntentDetails> GetIntentGroupSearch(string Search, long HospitalId)
        {
            List<IntentDetails> lstResult = new List<IntentDetails>();
            try
            {
                string spName = "GetIntentGroupSearch";
                var param = new DynamicParameters();
                param.Add("@Search", Search);
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                    lstResult = db.Query<IntentDetails>(spName, param, commandType: CommandType.StoredProcedure).AsList<IntentDetails>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;

        }

        #endregion

        public long GetPHARM_TestIDByHospitalId(long HospitalID)
        {
            long result = 0;
            try
            {
                string SpName = "GetPHARM_TestIDByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(SpName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        result = Convert.ToInt64(retValue);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return result;
        }
        public List<CashBillDeatilsInfo> GetCashBillTaxTotalByBatch(string BatchNo, long HospitalId)
        {
            List<CashBillDeatilsInfo> lstResult = new List<CashBillDeatilsInfo>();
            string StrQuery = "";
            string conn = "";
            try
            {
                //string SpName = "GetCashBillTaxTotalByBatch";
                //var param = new DynamicParameters();
                //param.Add("@BatchNo", BatchNo);
                //param.Add("@HospitalId", HospitalId);

                conn = _configuration.GetConnectionString("Pharmacy");
                var csb = new SqlConnectionStringBuilder(conn);
                string InitialCatalog = csb.InitialCatalog;


                StrQuery = @"With T1 As(Select C.HIS_BatchID,HIS_BillNO,HIS_BillAMT
                         From CompanyInvoiceMaster_Dtl C  
                         Inner Join CompanyInvoiceMaster CI ON CI.HIS_BatchID = C.HIS_BatchID                   
                         Where C.HIS_BatchID = " + BatchNo + @" and CI.HospitalID=" + HospitalId + @" 
                         And  HIS_BillActive = 1 and C.HIS_Active = 1  group by C.HIS_BatchID,HIS_BillNO,HIS_BillAMT)

                         Select PH_CSHDTL_DRUG_TAXPERCENT,SUM(PHCSHDTL_DRUG_TAXVALUE) as PHCSHDTL_DRUG_TAXVALUE,
                         SUM(PH_CSHDTL_DRUG_ROWTOTALAMT) as PH_CSHDTL_DRUG_ROWTOTALAMT,
                         SUM(PH_CSHDTL_DRUG_NETTAMT) as PH_CSHDTL_DRUG_NETTAMT
                         From " + InitialCatalog + @".[dbo].[HIS_PH_T_CSHBILL_DOC_DTL] as CSD
                         Inner join T1 on T1.HIS_BillNO = CSD.PH_CSHDTL_BILLNO
                         Group by PH_CSHDTL_DRUG_TAXPERCENT";


                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    //lstResult = db.Query<CashBillDeatilsInfo>(SpName, param,
                    //     commandType: CommandType.StoredProcedure).AsList<CashBillDeatilsInfo>();

                    lstResult = db.Query<CashBillDeatilsInfo>(StrQuery).AsList<CashBillDeatilsInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<CashBillDeatilsInfo>GetCashBillTaxTotalByBatchForBillingClinic(string BatchNo, long HospitalId, long Clinicid)
        {
            List<CashBillDeatilsInfo> lstResult = new List<CashBillDeatilsInfo>();
            try
            {
                string SpName = "GetCashBillTaxTotalByBatchForBillingClinic";
                var param = new DynamicParameters();
                param.Add("@BatchNo", BatchNo);
                param.Add("@HospitalId", HospitalId);
                param.Add("@Clinicid", Clinicid);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CashBillDeatilsInfo>(SpName, param,
                         commandType: CommandType.StoredProcedure).AsList<CashBillDeatilsInfo>();
                  
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<CashBillHeaderInfo> GetCashBillHeaderByBatch(string BatchNo, long HospitalId)
        {
            List<CashBillHeaderInfo> lstResult = new List<CashBillHeaderInfo>();
            string StrQuery = "";
            string conn = "";
            try
            {
                conn = _configuration.GetConnectionString("Pharmacy");
                var csb = new SqlConnectionStringBuilder(conn);
                string InitialCatalog = csb.InitialCatalog;


                StrQuery = @"With T1 As(Select C.HIS_BatchID,HIS_BillNO,HIS_BillAMT
                         From CompanyInvoiceMaster_Dtl C  
                         Inner Join CompanyInvoiceMaster CI ON CI.HIS_BatchID = C.HIS_BatchID                   
                         Where C.HIS_BatchID = " + BatchNo + @" and CI.HospitalID=" + HospitalId + @" 
                         And  HIS_BillActive = 1 and C.HIS_Active = 1 group by C.HIS_BatchID,HIS_BillNO,HIS_BillAMT)

                         Select SUM(PH_CSH_NETTAMOUNT) as PH_CSH_NETTAMOUNT,SUM(PH_CSH_ROUNDOFF) as PH_CSH_ROUNDOFF,
                         SUM(PH_CSH_TOTAMOUNT) as PH_CSH_TOTAMOUNT,SUM(PH_CSH_TAXAMOUNT) as PH_CSH_TAXAMOUNT
                         From " + InitialCatalog + @".[dbo].[HIS_PH_T_CSHBILL_DOC_HDR] as CSH  
                         Inner join T1 on T1.HIS_BillNO = CSH.PH_CSH_BILLNO  
                         Group by T1.HIS_BatchID ";


                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    //lstResult = db.Query<CashBillDeatilsInfo>(SpName, param,
                    //     commandType: CommandType.StoredProcedure).AsList<CashBillDeatilsInfo>();

                    lstResult = db.Query<CashBillHeaderInfo>(StrQuery).AsList<CashBillHeaderInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<CashBillHeaderInfo> GetCashBillHeaderByBatchForBillingClinic(string BatchNo, long HospitalId, long Clinicid)
        {
            List<CashBillHeaderInfo> lstResult = new List<CashBillHeaderInfo>();
            try
            {
                string SpName = "GetCashBillHeaderByBatchForBillingClinic";
                var param = new DynamicParameters();
                param.Add("@BatchNo", BatchNo);
                param.Add("@HospitalId", HospitalId);
                param.Add("@Clinicid", Clinicid);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CashBillHeaderInfo>(SpName, param,commandType: CommandType.StoredProcedure).AsList<CashBillHeaderInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public bool UpdatePatientInDispense(CashBillPatInfo cashBillPatInfo)
        {
            bool result = false;
            try
            {
                string SpName = "UpdatePatientInDispense";
                var param = new DynamicParameters();
                param.Add("@PatientID", cashBillPatInfo.PatientID);
                param.Add("@PatSaluation", cashBillPatInfo.PatSaluation);
                param.Add("@PatientName", cashBillPatInfo.PatientName);
                param.Add("@PatSex", cashBillPatInfo.PatSex);
                param.Add("@PatinetAge", cashBillPatInfo.PatinetAge);
                param.Add("@Relation", cashBillPatInfo.Relation);
                param.Add("@HospitalID", cashBillPatInfo.HospitalID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    int retvalue = db.Execute(SpName, param, commandType: CommandType.StoredProcedure);
                    if (retvalue > 0)
                        result = true;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return result;
        }
        public List<BillHeader> GetEditPatientDetailsByBillNo(long HospitalId, long BillNo)
        {
            List<BillHeader> lstResult = new List<BillHeader>();
            try
            {
                string spName = "GetEditPatientDetailsByBillNo";
                var param = new DynamicParameters();
                param.Add("@BillNo", BillNo);
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                    lstResult = db.Query<BillHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<BillHeader>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;

        }
        public int UpdateCompanyByBillNo(int BillNo,int CompanyID,string ComapnyName)
        {
            int retValue = 0;
            try
            {
                string spName = "UpdateCompanyByBillNo";
                var param = new DynamicParameters();
                param.Add("@PH_CSH_BILLNO", BillNo);
                param.Add("@PH_CSH_CompanyId", CompanyID);
                param.Add("@PH_CSH_Company", ComapnyName);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                    retValue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }
        public int UpdatePharmacyPatDeatilsByPatID(string Gender,string Name,string Age,string PatID,string Releation)
        {
            int retValue = 0;
            try
            {
                string spName = "UpdatePharmacyPatDeatilsByPatID";
                var param = new DynamicParameters();
                param.Add("@PH_CSH_PATSEX", Gender);
                param.Add("@PH_CSH_PATNAME", Name);
                param.Add("@PatinetAge", Age);
                param.Add("@PH_CSH_PATID", PatID);
                param.Add("@PH_CSH_Relation", Releation);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                    retValue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }
        public long IsPharmacyBillExists(long BillNo)
        {
            long result = 0;
            try
            {
                string SpName = "IsPharmacyBillExists";
                var param = new DynamicParameters();
                param.Add("@PH_CSH_BILLNO", BillNo);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    object retValue = db.ExecuteScalar<object>(SpName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        result = Convert.ToInt64(retValue);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return result;
        }
        public List<BillHeader> GetLast100CanceledBillsByDate(long HospitalID, string StoreName, string FromDt, string ToDt, long ClinicID)
        {
            List<BillHeader> lstResult = new List<BillHeader>();
            try
            {
                string spName = "GetLast100CanceledBillsByDate";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@StoreName", StoreName);
                param.Add("@FromDate", FromDt);
                param.Add("@ToDate", ToDt);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<BillHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<BillHeader>();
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
