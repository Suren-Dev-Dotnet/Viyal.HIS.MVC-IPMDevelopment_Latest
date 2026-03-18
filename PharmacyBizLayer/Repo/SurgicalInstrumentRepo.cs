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
    public class SurgicalInstrumentRepo : ISurgicalInstrumentRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IHISDBconnection _hISDBconnection;
        private readonly IConfiguration _configuration;
        private readonly IErrorlog _errorlog;
        public SurgicalInstrumentRepo(IDBConnection dBConnection, IHISDBconnection hISDBconnection, IConfiguration configuration, IErrorlog errorlog)
        {
            _dBConnection = dBConnection;
            _hISDBconnection = hISDBconnection;
            _configuration = configuration;
            _errorlog = errorlog;
        }
        public List<SurgicalInstruments> GetSurgicalInstrumentsSearch(string SearchTearm, long HospitalID)
        {
            List<SurgicalInstruments> lstResult = new List<SurgicalInstruments>();
            try
            {
                string spName = "GetSurgicalInstrumentsSearch";
                var param = new DynamicParameters();
                param.Add("@SearchTeram", SearchTearm);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<SurgicalInstruments>(spName, null, commandType: CommandType.StoredProcedure).AsList<SurgicalInstruments>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<SurgicalCurrentStockInfo> GetSurgicalCurrentStock(string SearchTearm, long HospitalID, string Wahrehouse)
        {
            List<SurgicalCurrentStockInfo> lstResult = new List<SurgicalCurrentStockInfo>();
            try
            {
                string spName = "GetSurgicalCurrentStock";
                var param = new DynamicParameters();
                param.Add("@SearchTeram", SearchTearm);
                param.Add("@WarehouseName", Wahrehouse);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<SurgicalCurrentStockInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<SurgicalCurrentStockInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<SurgicalCurrentStockInfo> GetSurgicalCurrentStockByItemCode(long ItemCode, long HospitalID, string Wahrehouse)
        {
            List<SurgicalCurrentStockInfo> lstResult = new List<SurgicalCurrentStockInfo>();
            try
            {
                string spName = "GetSurgicalCurrentStockByItemCode";
                var param = new DynamicParameters();
                param.Add("@ItemCode", ItemCode);
                param.Add("@WarehouseName", Wahrehouse);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<SurgicalCurrentStockInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<SurgicalCurrentStockInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<SurgicalCurrentStockInfo> GetSurgicalCurrentStockByItemName(string ItemName, long HospitalID, string Wahrehouse)
        {
            List<SurgicalCurrentStockInfo> lstResult = new List<SurgicalCurrentStockInfo>();
            try
            {
                string spName = "GetSurgicalCurrentStockByItemName";
                var param = new DynamicParameters();
                param.Add("@PH_Name", ItemName);
                param.Add("@WarehouseName", Wahrehouse);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<SurgicalCurrentStockInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<SurgicalCurrentStockInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public long GetCashBillNo()
        {
            long Result = 0;
            try
            {
                long MaxBillNo = GetMaxBillNumber();
                Result = MaxBillNo + 1;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        private long GetMaxBillNumber()
        {
            long MaxBillNo = 0;
            try
            {
                string spName = "GetInstrumentMaxBillNumber";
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
            try
            {
                string spName = "GetBillNumber";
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
        public int CreateNewCashBillHeader(CashBillCustInfo cashBillPatInfo)
        {
            int Result = 0;
            try
            {
                string spName = "CreateNewInstrumentCashBillHeader";
                var param = new DynamicParameters();
                param.Add("@PH_CSH_BILLDT", cashBillPatInfo.BillDate);
                param.Add("@PH_CSH_PROCESSKEY", cashBillPatInfo.ProcessKey);
                param.Add("@PH_CSH_PATNAME", cashBillPatInfo.CustomerName);
                param.Add("@PH_CSH_PATSALUTATION", cashBillPatInfo.Address);
                param.Add("@PH_CSH_PATSEX", cashBillPatInfo.City);
                param.Add("@PH_CSH_PHONE", cashBillPatInfo.Country);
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
                //param.Add("@PH_REF_DOCTOR", cashBillPatInfo.RefDoctor);
                param.Add("@PH_FreeGroupName", cashBillPatInfo.GroupName);
                param.Add("@IsFree", cashBillPatInfo.isFree);
                //param.Add("@PH_CSH_Relation", cashBillPatInfo.Relation);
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
        public int CreateNewCashBillDetails(CashBillCustDtlInfo cashBillDeatilsInfo)
        {
            int Result = 0;
            try
            {
                string spName = "CreateNewInstrumentCashBillDetails";
                var param = new DynamicParameters();
                param.Add("@PH_CSHDTL_BILLNO", cashBillDeatilsInfo.PH_CSHDTL_BILLNO);
                param.Add("@PH_CSHDTL_DRUGCODE", cashBillDeatilsInfo.PH_CSHDTL_DRUGCODE);
                param.Add("@PH_CSHDTL_DRUG_QTY", cashBillDeatilsInfo.PH_CSHDTL_DRUG_QTY);
                param.Add("@PH_CSHDTL_DRUGBATCHNO", cashBillDeatilsInfo.PH_CSHDTL_MODELNAME);
                param.Add("@PH_CSHDTL_DRUGEXPIRYDT", cashBillDeatilsInfo.PH_CSHDTL_MODELNO);
                param.Add("@PH_CSHDTL_DRUG_AMTEACH", cashBillDeatilsInfo.PH_CSHDTL_DRUG_AMTEACH);
                param.Add("@PH_CSHDTL_DRUG_ROWTOTALAMT", cashBillDeatilsInfo.PH_CSHDTL_DRUG_ROWTOTALAMT);
                param.Add("@PH_CSHDTL_DRUG_CONCESSION_AMT", cashBillDeatilsInfo.PH_CSHDTL_DRUG_CONCESSION_AMT);
                param.Add("@PH_CSHDTL_DRUG_TAXPERCENT", cashBillDeatilsInfo.PH_CSHDTL_DRUG_TAXPERCENT);
                param.Add("@PHCSHDTL_DRUG_TAXVALUE", cashBillDeatilsInfo.PHCSHDTL_DRUG_TAXVALUE);
                param.Add("@PH_CSHDTL_DRUG_NETTAMT", cashBillDeatilsInfo.PH_CSHDTL_DRUG_NETTAMT);
                param.Add("@PH_CSHDTL_DRUG_ISACTIVE", cashBillDeatilsInfo.PH_CSHDTL_DRUG_ISACTIVE);
                param.Add("@PH_CSHDTL_DRUGSTOCK_BEFOREDISPENSE", cashBillDeatilsInfo.PH_CSHDTL_DRUGSTOCK_BEFOREDISPENSE);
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
        public List<InstrumentBillHeader> GetCashBillHeaderByBillNo(long BillNumber)
        {
            List<InstrumentBillHeader> lstResult = new List<InstrumentBillHeader>();
            try
            {
                string spName = "GetInstrumentCashBillHeaderByBillNo";
                var param = new DynamicParameters();
                param.Add("@PH_CSH_BILLNO", BillNumber);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<InstrumentBillHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<InstrumentBillHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<InstrumentCashBillDtlInfo> GetCashBillDeatilsByBillNo(long BillNumber)
        {
            List<InstrumentCashBillDtlInfo> lstResult = new List<InstrumentCashBillDtlInfo>();
            try
            {
                string spName = "GetInstrumentCashBillDeatilsByBillNo";
                var param = new DynamicParameters();
                param.Add("@PH_CSH_BILLNO", BillNumber);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<InstrumentCashBillDtlInfo>(spName, param, 
                        commandType: CommandType.StoredProcedure).AsList<InstrumentCashBillDtlInfo>();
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
