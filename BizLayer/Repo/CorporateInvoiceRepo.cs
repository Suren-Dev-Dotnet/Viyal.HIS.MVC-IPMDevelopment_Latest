using BizLayer.Domain;
using BizLayer.Interface;
using BizLayer.Utilities;
using Dapper;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace BizLayer.Repo
{
    public class CorporateInvoiceRepo:ICorporateInvoiceRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IHISDBconnection _hISDBconnection;
        private readonly IConfiguration _configuration;
        private readonly IErrorlog _errorlog;
        public CorporateInvoiceRepo(IDBConnection dBConnection, IHISDBconnection hISDBconnection, IConfiguration configuration, IErrorlog errorlog)
        {
            _dBConnection = dBConnection;
            _hISDBconnection = hISDBconnection;
            _configuration = configuration;
            _errorlog = errorlog;
        }
        public bool InsertNewCorporateInvoice(CorporateInvoiceHdrInfo corporateInvoiceHdrInfo)
        {
            bool isResult = false;
            try
            {
                string spName = "InsertNewCorporateInvoice";
                var param = new DynamicParameters();
                param.Add("@HIS_Corporate", corporateInvoiceHdrInfo.HIS_Corporate);
                param.Add("@HIS_FromDate", corporateInvoiceHdrInfo.HIS_FromDate);
                param.Add("@HIS_ToDate", corporateInvoiceHdrInfo.HIS_ToDate);
                param.Add("@HIS_IsSendtoClaim", corporateInvoiceHdrInfo.HIS_IsSendtoClaim);
                param.Add("@HIS_SendClaimAmt", corporateInvoiceHdrInfo.HIS_SendClaimAmt);
                param.Add("@HIS_IsReceiveClaim", corporateInvoiceHdrInfo.HIS_IsReceiveClaim);
                param.Add("@HIS_ReceiveClaimAmt", corporateInvoiceHdrInfo.HIS_ReceiveClaimAmt);
                param.Add("@HIS_ReceiveClaimDate", corporateInvoiceHdrInfo.HIS_ReceiveClaimDate);
                param.Add("@HIS_CurrentPendingAmt", corporateInvoiceHdrInfo.HIS_CurrentPendingAmt);
                param.Add("@HIS_ClaimPendingAmt", corporateInvoiceHdrInfo.HIS_ClaimPendingAmt);
                param.Add("@HIS_ClaimDeduction", corporateInvoiceHdrInfo.HIS_ClaimDeduction);
                param.Add("@HIS_ClaimWriteoff", corporateInvoiceHdrInfo.HIS_ClaimWriteoff);
                param.Add("@HIS_ClaimType", corporateInvoiceHdrInfo.HIS_ClaimType);
                param.Add("@HIS_ClaimComments", corporateInvoiceHdrInfo.HIS_ClaimComments);
                param.Add("@HIS_Active", corporateInvoiceHdrInfo.HIS_Active);
                param.Add("@HIS_CreateDt", corporateInvoiceHdrInfo.HIS_CreateDt);
                param.Add("@HIS_CREATEDBY", corporateInvoiceHdrInfo.HIS_CREATEDBY);
                param.Add("@HIS_MODIFYBY", corporateInvoiceHdrInfo.HIS_MODIFYBY);
                param.Add("@HIS_MODIFYDATE", corporateInvoiceHdrInfo.HIS_MODIFYDATE);
                param.Add("@HIS_ClaimTransType", corporateInvoiceHdrInfo.HIS_ClaimTransType);
                param.Add("@HIS_TransReferenceNo", corporateInvoiceHdrInfo.HIS_TransReferenceNo);
                param.Add("@HIS_BatchID", corporateInvoiceHdrInfo.HIS_BatchID);
                param.Add("@CompanyID", corporateInvoiceHdrInfo.CompanyID);
                param.Add("@HospitalID", corporateInvoiceHdrInfo.HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        corporateInvoiceHdrInfo.HIS_TransID = Convert.ToInt64(retValue);
                        isResult = corporateInvoiceHdrInfo.HIS_TransID > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
        public int InsertCorporateDtl(CorporateInvoiceDtlInfo corporateInvoiceDtl)
        {
            int Result = 0;
            try
            {
                string spName = "InsertCorporateDtl";
                var param = new DynamicParameters();
                param.Add("@HIS_BatchID", corporateInvoiceDtl.HIS_BatchID);
                param.Add("@HIS_BillNO", corporateInvoiceDtl.HIS_BillNO);
                param.Add("@HIS_PatientID", corporateInvoiceDtl.HIS_PatientID);
                param.Add("@HIS_BillAMT", corporateInvoiceDtl.HIS_BillAMT);
                param.Add("@HIS_BillActive", corporateInvoiceDtl.HIS_BillActive);
                param.Add("@HIS_Active", corporateInvoiceDtl.HIS_Active);
                param.Add("@HIS_CreateDt", corporateInvoiceDtl.HIS_CreateDt);
                param.Add("@HIS_CREATEDBY", corporateInvoiceDtl.HIS_CREATEDBY);
                param.Add("@HIS_MODIFYBY", corporateInvoiceDtl.HIS_MODIFYBY);
                param.Add("@HIS_MODIFYDATE", corporateInvoiceDtl.HIS_MODIFYDATE);
                param.Add("@HIS_BILLRECEIVEAMT", corporateInvoiceDtl.HIS_BILLRECEIVEAMT);
                param.Add("@HIS_PAYMENTRECEIVEAMOUNT", corporateInvoiceDtl.HIS_PAYMENTRECEIVEAMOUNT);
                param.Add("@HIS_PAYMENTRECEIVEDATE", corporateInvoiceDtl.HIS_PAYMENTRECEIVEDATE);
                param.Add("@HIS_WITHHELDAMOUNT", corporateInvoiceDtl.HIS_WITHHELDAMOUNT);
                param.Add("@HIS_TransHrdSeqID", corporateInvoiceDtl.HIS_TransHrdSeqID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch(Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public long InvoiceMaxNumber()
        {
            long Result = 0;
            try
            {
                string spName = "InvoiceMaxNumber";

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, null, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        Result = Convert.ToInt64(retValue);
                    }
                    else
                    {
                        Result = 1;
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public List<CorporateInvoiceDtlInfo> GetPrintDeatilsByInvoiceBill(long BillNo, long Hospitalid)
        {
            List<CorporateInvoiceDtlInfo> lstResult = new List<CorporateInvoiceDtlInfo>();
            try
            {
                string SpName = "GetInvioceDetailByBatchId";
                var param = new DynamicParameters();
                param.Add("@BillNo", BillNo);
                param.Add("@HospitalID", Hospitalid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CorporateInvoiceDtlInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<CorporateInvoiceDtlInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }

        public List<CorporateInvoiceDtlInfo> GetPrintInvioceDetailByBatchId(string BatchId, long Hospitalid)
        {
            List<CorporateInvoiceDtlInfo> lstResult = new List<CorporateInvoiceDtlInfo>();
            try
            {
                string SpName = "GetPrintInvioceDetailByBatchId";
                var param = new DynamicParameters();
                param.Add("@BatchNo", BatchId);
                param.Add("@HospitalID", Hospitalid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CorporateInvoiceDtlInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<CorporateInvoiceDtlInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<OrderDetails> GetPrintOrderDeatilsByOrderId(long OrderId , long HospitalId)
        {
            List<OrderDetails> lstResult = new List<OrderDetails>();
            try
            {
                string SpName = "GetOrderDetailsById";
                var param = new DynamicParameters();
                param.Add("@OrderId", OrderId);
                //param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<OrderDetails>(SpName, param, commandType: CommandType.StoredProcedure).AsList<OrderDetails>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<CorporateInvoiceHdrInfo> GetCorporateInvoiceMasterByHospital(long Hospitalid,string FromDate,string ToDate)
        {
            List<CorporateInvoiceHdrInfo> lstResult = new List<CorporateInvoiceHdrInfo>();
            try
            {
                string SpName = "GetCorporateInvoiceMasterByHospital";
                var param = new DynamicParameters();
                param.Add("@HospitalID", Hospitalid);
                param.Add("@StartDate", FromDate);
                param.Add("@EndDate", ToDate);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CorporateInvoiceHdrInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<CorporateInvoiceHdrInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<CorporateInvoiceDtlInfo> GetCorporateInvoiceDtlByBatch(string Batch)
        {
            List<CorporateInvoiceDtlInfo> lstResult = new List<CorporateInvoiceDtlInfo>();
            try
            {
                string SpName = "GetCorporateInvoiceDtlByBatch";
                var param = new DynamicParameters();
                param.Add("@HIS_BatchID", Batch);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CorporateInvoiceDtlInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<CorporateInvoiceDtlInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<CorporateInvoiceHdrInfo> GetCorporateInvoiceMasterByCorporate(long Hospitalid, string FromDate, string ToDate,long Corporate)
        {
            List<CorporateInvoiceHdrInfo> lstResult = new List<CorporateInvoiceHdrInfo>();
            try
            {
                string SpName = "GetCorporateInvoiceMasterByCorporate";
                var param = new DynamicParameters();
                param.Add("@HospitalID", Hospitalid);
                param.Add("@StartDate", FromDate);
                param.Add("@EndDate", ToDate);
                param.Add("@CompanyID", Corporate);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CorporateInvoiceHdrInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<CorporateInvoiceHdrInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        
            
        public List<CorporateInvoiceHdrInfo> GetCorporateInvoiceDueByCompanyID(long Hospitalid,long CompanyID, string FromDate, string ToDate)
        {
            List<CorporateInvoiceHdrInfo> lstResult = new List<CorporateInvoiceHdrInfo>();
            try
            {
                string SpName = "GetCorporateInvoiceDueByCompanyID";
                var param = new DynamicParameters();
                param.Add("@HospitalID", Hospitalid);
                param.Add("@CompanyID", CompanyID);
                param.Add("@StartDate", FromDate);
                param.Add("@EndDate", ToDate);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CorporateInvoiceHdrInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<CorporateInvoiceHdrInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public long UpdateInvoiceMasterByTransID(CorporateInvoiceHdrInfo corporateInvoiceHdrInfo)
        {
            long Result = 0;
            try
            {
                string spName = "UpdateInvoiceMasterByTranId";
                var param = new DynamicParameters();
                param.Add("@HIS_ReceiveClaimAmt", corporateInvoiceHdrInfo.HIS_ReceiveClaimAmt);
                param.Add("@HIS_ReceiveClaimDate", corporateInvoiceHdrInfo.HIS_ReceiveClaimDate);
                param.Add("@HIS_CurrentPendingAmt", corporateInvoiceHdrInfo.HIS_CurrentPendingAmt);
                param.Add("@HIS_ClaimDeduction", corporateInvoiceHdrInfo.HIS_ClaimDeduction);
                param.Add("@HIS_ClaimWriteoff", corporateInvoiceHdrInfo.HIS_ClaimWriteoff);
                param.Add("@HIS_MODIFYBY", corporateInvoiceHdrInfo.HIS_MODIFYBY);
                param.Add("@HIS_MODIFYDATE", corporateInvoiceHdrInfo.HIS_MODIFYDATE);
                param.Add("@HIS_ClaimTransType", corporateInvoiceHdrInfo.HIS_ClaimTransType);
                param.Add("@HIS_TransReferenceNo", corporateInvoiceHdrInfo.HIS_TransReferenceNo);
                param.Add("@HIS_TransID", corporateInvoiceHdrInfo.HIS_TransID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                   object retValue  = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if(retValue != null)
                    {
                        Result = Convert.ToInt64(retValue);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public string GetCorporateFromDateByCompany(long CompanyID)
        {
            string Result = "";
            try
            {
                string spName = "GetCorporateFromDateByCompany";
                var param = new DynamicParameters();
                param.Add("@CompanyID", CompanyID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        Result = retValue.ToString(); ;
                    }
                    else
                    {
                        Result = "";
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }

        public List<CorporateMaster> GetCorporateMastersDeatilsBySearch(string Search, long Hospitalid)
        {
            List<CorporateMaster> lstResult = new List<CorporateMaster>();
            try
            {
                if(Search == null)
                {
                    Search = "";
                }
                string SpName = "GetCorporateMastersDeatilsBySearch";
                var param = new DynamicParameters();
                param.Add("@HospitalID", Hospitalid);
                param.Add("@Search", Search);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CorporateMaster>(SpName, param, commandType: CommandType.StoredProcedure).AsList<CorporateMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }

        public List<CorporateInvoiceDtlInfo> GetCorporateBillNoByBatchId(long TransId, long Hospitalid)
        {
            List<CorporateInvoiceDtlInfo> lstResult = new List<CorporateInvoiceDtlInfo>();
            try
            {
                string SpName = "GetCorporateBillNoByBatchId";
                var param = new DynamicParameters();
                param.Add("@HIS_TransID", TransId);
                param.Add("@HospitalID", Hospitalid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CorporateInvoiceDtlInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<CorporateInvoiceDtlInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public long UpdateCorporateBillByTransID(long ClaimAmt , long OrderId ,string PaymentType, long HospitalId)
        {
            long Result = 0;
            try
            {
                string spName = "UpdateCorporateClaimAmountByBillNo";
                var param = new DynamicParameters();
                param.Add("@ClaimAmt", ClaimAmt);
                param.Add("@OrderId", OrderId);
                param.Add("@PaymentType", PaymentType);
                param.Add("@HospitalId", HospitalId);
  
                
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        Result = Convert.ToInt64(retValue);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }

       public long CreateCorporateClaimBillDetailsByBillno(CompanyTransactionDetails companyTransactionDetails)
        {
            long Result = 0;
            try
            {
                string spName = "CreateReferralBillClaimDetailsByBillNO";
                var param = new DynamicParameters();
                param.Add("@RefBillNO", companyTransactionDetails.BillNO);
                param.Add("@RefReceiveClaimAmt", companyTransactionDetails.ReceiveClaimAmt);
                param.Add("@RefClaimTransType", companyTransactionDetails.ClaimTransType);
                param.Add("@RefCreateDt", companyTransactionDetails.CreateDt);
                param.Add("@RefCREATEDBY", companyTransactionDetails.CREATEDBY);
                param.Add("@HospitalId", companyTransactionDetails.HospitalId);


                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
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
    }
}
