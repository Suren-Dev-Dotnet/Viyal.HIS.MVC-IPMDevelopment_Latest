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
    public class SalesReturnRepo : ISalesReturnRepo
    {
        private readonly IPHDBConnection _dBConnection;
        private readonly IConfiguration _configuration;
        private readonly IErrorlog _errorlog;
        public SalesReturnRepo(IPHDBConnection dBConnection, IConfiguration configuration, IErrorlog errorlog)
        {
            _dBConnection = dBConnection;
            _configuration = configuration;
            _errorlog = errorlog;
        }
        public List<SalesReturn> GetSalesRetDetailByBillNo(long BillNo)
        {
            List<SalesReturn> lstresult = new List<SalesReturn>();
            try
            {
                string spName = "GetSalesRetDetailByBillNo";
                var param = new DynamicParameters();
                param.Add("@BILLNO", BillNo);

                lstresult = SqlMapper.Query<SalesReturn>(_dBConnection.Connection(), spName, param,
                      commandType: CommandType.StoredProcedure).AsList<SalesReturn>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstresult;
        }
        public List<SalesReturn> GetRetBillDrugDetailByBillNo(long BillNo, string storeName)
        {
            List<SalesReturn> lstresult = new List<SalesReturn>();
            try
            {
                string spName = "GetSalesRetDrugDetails";
                var param = new DynamicParameters();
                param.Add("@BILLNO", BillNo);
                param.Add("@storeName", storeName);

                lstresult = SqlMapper.Query<SalesReturn>(_dBConnection.Connection(), spName, param,
                      commandType: CommandType.StoredProcedure).AsList<SalesReturn>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstresult;
        }
        public long CreateSalesReturnHDR(SalesInfo salesInfo , long HospitalId)
        {
            long retValue = 0;
            try
            {
                string spName = "CreateRetBillDetailsHDR";
                var param = new DynamicParameters();
                param.Add("@PH_RET_BILLDT" , salesInfo.PH_RET_BILLDT);
                param.Add("@PH_RET_PATID", salesInfo.PH_RET_PATID);
                param.Add("@PH_RET_PATTYPE", salesInfo.PH_RET_PATTYPE="Cash");
                param.Add("@PH_RET_PROCESSKEY", salesInfo.PH_RET_PROCESSKEY="PHBYSIP");
                param.Add("@PH_RET_PATNAME", salesInfo.PH_RET_PATNAME);
                param.Add("@PH_RET_PHONE", salesInfo.PH_RET_PHONE);
                param.Add("@PH_RET_NETTAMOUNT", salesInfo.PH_RET_NETTAMOUNT);
                param.Add("@PH_RET_ROUNDOFF", salesInfo.PH_RET_ROUNDOFF);
                param.Add("@PH_RET_TAXAMOUNT", salesInfo.PH_RET_TAXAMOUNT);
                param.Add("@PH_RET_CONCESSION", salesInfo.PH_RET_CONCESSION);
                param.Add("@PH_RET_TOTAMOUNT", salesInfo.PH_RET_TOTAMOUNT);
                param.Add("@PH_RET_FINYEAR", salesInfo.PH_RET_FINYEAR);
                param.Add("@PH_RET_PAYMENTMODE", salesInfo.PH_RET_PAYMENTMODE ="Cash");
                param.Add("@PH_RET_CASHRECIVEDAMT", salesInfo.PH_RET_CASHRECIVEDAMT);
                param.Add("@PH_RET_ADVANCEADJUSTED", salesInfo.PH_RET_ADVANCEADJUSTED);
                param.Add("@PH_RET_ADVANCEVOUCHERNO", salesInfo.PH_RET_ADVANCEVOUCHERNO);
                param.Add("@PH_RET_ISactive", salesInfo.PH_RET_ISactive);
                param.Add("@PH_RET_CreateDUser ", salesInfo.PH_RET_CreateDUser);
                param.Add("@PH_RET_PRECRIPTIONID  ", salesInfo.PH_RET_PRECRIPTIONID ="Test");
                param.Add("@PH_RET_REFUNDAMT  ", salesInfo.PH_RET_REFUNDAMT);
                param.Add("@PH_RET_CURREFUNDAMT  ", salesInfo.PH_RET_CURREFUNDAMT);
                param.Add("@PH_REF_DOCTOR  ", salesInfo.PH_REF_DOCTOR);
                param.Add("@PH_RET_CURRENTPENDING_AMOUNT", salesInfo.PH_RET_CURRENTPENDING_AMOUNT);
                param.Add("@PH_RET_CCARDRECIEVEDAMT", salesInfo.PH_RET_CCARDRECIEVEDAMT);
                param.Add("@PH_RET_PENDINGTOPAY", salesInfo.PH_RET_PENDINGTOPAY);
                param.Add("@PH_CSH_BILLNO", salesInfo.PH_CSH_BILLNO);
                param.Add("@PH_CSH_BILLDT", salesInfo.PH_CSH_BILLDT);
                param.Add("@HospitalId", HospitalId);
                param.Add("@StoreName", salesInfo.StoreName);
                param.Add("@ClinicID", salesInfo.ClinicID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    object result = db.ExecuteScalar<Object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (result != null)
                    {
                        retValue = Convert.ToInt64(result);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }
        public long CreateSalesReturnDTL (SalesInfo salesInfo)
        {
            long retValue = 0;
            try
            {
                string spName = "CreateRetBillDetailsDTL";
                var param = new DynamicParameters();
                param.Add("@PH_RETDTL_BILLNO", salesInfo.PH_RET_BILLNO);
                param.Add("@PH_RETDTL_DRUGCODE", salesInfo.PH_RETDTL_DRUGCODE);
                param.Add("@PH_RETDTL_DRUG_QTY", salesInfo.PH_RETDTL_DRUG_QTY);
                param.Add("@PH_RETDTL_DRUGBATCHNO", salesInfo.PH_RETDTL_DRUGBATCHNO);
                param.Add("@PH_RETDTL_DRUGEXPIRYDT", salesInfo.PH_RETDTL_DRUGEXPIRYDT);
                param.Add("@PH_RETDTL_DRUG_AMTEACH", salesInfo.PH_RETDTL_DRUG_AMTEACH);
                param.Add("@PH_RETDTL_DRUG_ROWTOTALAMT", salesInfo.PH_RETDTL_DRUG_ROWTOTALAMT);
                param.Add("@PH_RETDTL_DRUG_CONCESSION_AMT", salesInfo.PH_RETDTL_DRUG_CONCESSION_AMT);
                param.Add("@PH_RETDTL_DRUG_TAXPERCENT", salesInfo.PH_RETDTL_DRUG_TAXPERCENT);
                param.Add("@PHRETDTL_DRUG_TAXVALUE", salesInfo.PH_RET_TAXAMOUNT);
                param.Add("@PH_RETDTL_DRUG_NETTAMT", salesInfo.PH_RET_NETTAMOUNT);
                param.Add("@PH_RETDTL_DRUG_ISACTIVE", salesInfo.PH_RET_ISactive= true);
                param.Add("@PH_RETDTL_DRUGSTOCK_BEFOREDISPENSE", salesInfo.PH_RETDTL_DRUGSTOCK_BEFOREDISPENSE);
                param.Add("@DiscountPrecenatge", salesInfo.DiscountPrecenatge);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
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
        public List<SalesReturn> GetStoreDeatailsByHospitalId(long HospitalID)
        {
            List<SalesReturn> lstresult = new List<SalesReturn>();
            try
            {
                // string spName = "GetStoreName";
                string spName = "GetNewStockTransferStore";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstresult = db.Query<SalesReturn>(spName, param,
                      commandType: CommandType.StoredProcedure).AsList<SalesReturn>();
                }
            }
            catch(Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstresult;
        }
        public List<ReturnBillHeader> GetRetBillHeaderByBillNo(long BillNo, long HospitalId)
        {
            List<ReturnBillHeader> lstresult = new List<ReturnBillHeader>();
            try
            {
                string spName = "GetRetBillHeaderByBillNo";
                var param = new DynamicParameters();
                param.Add("@PH_RET_BILLNO", BillNo);
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstresult = db.Query<ReturnBillHeader>(spName, param,
                       commandType: CommandType.StoredProcedure).AsList<ReturnBillHeader>();
                }
                
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstresult;
        }
        public List<ReturnBillHeader> GetRetBillHeaderByBillNoandClinic(long BillNo, long HospitalId, long ClinicID)
        {
            List<ReturnBillHeader> lstresult = new List<ReturnBillHeader>();
            try
            {
                string spName = "GetRetBillHeaderByBillNoandClinic";
                var param = new DynamicParameters();
                param.Add("@PH_RET_BILLNO", BillNo);
                param.Add("@HospitalId", HospitalId);
                param.Add("@ClinicID", ClinicID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstresult = db.Query<ReturnBillHeader>(spName, param,
                       commandType: CommandType.StoredProcedure).AsList<ReturnBillHeader>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstresult;
        }
        public List<ReturnBillDeatils> GetReturnDtlByBillNo(long BillNo, long HospitalId)
        {
            List<ReturnBillDeatils> lstresult = new List<ReturnBillDeatils>();
            try
            {
                string spName = "GetReturnDtlByBillNo";
                var param = new DynamicParameters();
                param.Add("@PH_RETDTL_BILLNO", BillNo);
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstresult = db.Query<ReturnBillDeatils>(spName, param,
                       commandType: CommandType.StoredProcedure).AsList<ReturnBillDeatils>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstresult;
        }
        public List<ReturnBillDeatils> GetReturnDtlByBillNoandClinic(long BillNo, long HospitalId,long ClinicID)
        {
            List<ReturnBillDeatils> lstresult = new List<ReturnBillDeatils>();
            try
            {
                string spName = "GetReturnDtlByBillNo";
                var param = new DynamicParameters();
                param.Add("@PH_RETDTL_BILLNO", BillNo);
                param.Add("@HospitalId", HospitalId);
                param.Add("@ClinicID", ClinicID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstresult = db.Query<ReturnBillDeatils>(spName, param,
                       commandType: CommandType.StoredProcedure).AsList<ReturnBillDeatils>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstresult;
        }
        public List<ReturnBillHeader> GetRetBillHeaderByDispenseBillNo(long BillNo, long HospitalId)
        {
            List<ReturnBillHeader> lstresult = new List<ReturnBillHeader>();
            try
            {
                string spName = "GetRetBillHeaderByDispenseBillNo";
                var param = new DynamicParameters();
                param.Add("@PH_CSH_BILLNO", BillNo);
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstresult = db.Query<ReturnBillHeader>(spName, param,
                       commandType: CommandType.StoredProcedure).AsList<ReturnBillHeader>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstresult;
        }
        public List<ReturnBillDeatils> GetReturnDtlByDispenseBillNo(long BillNo, long HospitalId)
        {
            List<ReturnBillDeatils> lstresult = new List<ReturnBillDeatils>();
            try
            {
                string spName = "GetReturnDtlByDispenseBillNo";
                var param = new DynamicParameters();
                param.Add("@PH_CSH_BILLNO", BillNo);
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstresult = db.Query<ReturnBillDeatils>(spName, param,
                       commandType: CommandType.StoredProcedure).AsList<ReturnBillDeatils>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstresult;
        }
        public List<ReturnBillHeader> GetRetBillHeaderTop100(long HospitalId,long ClinicID)
        {
            List<ReturnBillHeader> lstresult = new List<ReturnBillHeader>();
            try
            {
                string spName = "GetRetBillHeaderTop100";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);
                param.Add("@ClinicID", ClinicID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstresult = db.Query<ReturnBillHeader>(spName, param,
                      commandType: CommandType.StoredProcedure).AsList<ReturnBillHeader>();
                }
                
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstresult;
        }
        public List<ReturnQtyInfo> GetRetrunBillQtyByCSHBill(long BillNo)
        {
            List<ReturnQtyInfo> lstresult = new List<ReturnQtyInfo>();
            try
            {
                string spName = "GetRetrunBillQtyByCSHBill";
                var param = new DynamicParameters();
                param.Add("@PH_CSH_BILLNO", BillNo);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstresult = db.Query<ReturnQtyInfo>(spName, param,
                      commandType: CommandType.StoredProcedure).AsList<ReturnQtyInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstresult;
        }
        #region ABdullah
        public List<ReturnBillHeader> GetRetBillDetailByBillNo(long BillNo, long HospitalId)
        {
            List<ReturnBillHeader> lstresult = new List<ReturnBillHeader>();
            try
            {
                string spName = "GetRetBillDetailByBillNo";
                var param = new DynamicParameters();
                param.Add("@@BillNo", BillNo);
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstresult = db.Query<ReturnBillHeader>(spName, param,
                     commandType: CommandType.StoredProcedure).AsList<ReturnBillHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstresult;
        }
        public List<ReturnBillHeader> GetCashBillHeaderByBillNo(long BillNo, long HospitalId)
        {
            List<ReturnBillHeader> lstresult = new List<ReturnBillHeader>();
            try
            {
                string spName = "GetCahBillNoByBillNo";
                var param = new DynamicParameters();
                param.Add("@PH_CSH_BILLNO", BillNo);
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstresult = db.Query<ReturnBillHeader>(spName, param,
                      commandType: CommandType.StoredProcedure).AsList<ReturnBillHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstresult;
        }
        #endregion
        #region Habib 
        //Method to search in Sales Return Reprint - Habib 06/09/2021
        public List<ReturnBillHeader> GetReturnCashBillBySearch(string Search,long HospitalId,long ClinicId)
        {
            List<ReturnBillHeader> lstResult = new List<ReturnBillHeader>();
            try
            {
                string spName = "GetReturnCashBillBySearch";
                var param = new DynamicParameters();
                param.Add("@Search", Search);
                param.Add("@HospitalId", HospitalId);
                param.Add("@ClinicID", ClinicId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<ReturnBillHeader>(spName, param,
                        commandType: CommandType.StoredProcedure).AsList<ReturnBillHeader>();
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
