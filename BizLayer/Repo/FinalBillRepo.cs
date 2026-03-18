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
    public class FinalBillRepo : IFinalBillRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IHISDBconnection _hISDBconnection;
        private readonly IConfiguration _configuration;
        private readonly IErrorlog _errorlog;
        public FinalBillRepo(IDBConnection dBConnection, IHISDBconnection hISDBconnection, IConfiguration configuration, IErrorlog errorlog)
        {
            _dBConnection = dBConnection;
            _hISDBconnection = hISDBconnection;
            _configuration = configuration;
            _errorlog = errorlog;
        }
        public bool CreateNewFinalBillHdr(IPFinalBillHeader iPFinalBillHeader)
        {
            bool isResult = false;
            string spName = "CreateNewFinalBillHdr";
            try
            {
                var param = new DynamicParameters();
                param.Add("@HIS_IP_Final_BillID", iPFinalBillHeader.HIS_IP_Final_BillID);
                param.Add("@HIS_IP_Final_PatID", iPFinalBillHeader.HIS_IP_Final_PatID);
                param.Add("@HIS_IP_Final_AdmitID", iPFinalBillHeader.HIS_IP_Final_AdmitID);
                param.Add("@HIS_IP_Final_BillNo", iPFinalBillHeader.HIS_IP_Final_BillNo);
                param.Add("@HIS_IP_Final_Prefix", iPFinalBillHeader.HIS_IP_Final_Prefix);
                param.Add("@HIS_IP_Final_Amount", iPFinalBillHeader.HIS_IP_Final_Amount);
                param.Add("@HIS_IP_Final_Tot_Disc", iPFinalBillHeader.HIS_IP_Final_Tot_Disc);
                param.Add("@HIS_Granddiscount", iPFinalBillHeader.HIS_Granddiscount);
                param.Add("@HIS_IP_Final_NetAmt", iPFinalBillHeader.HIS_IP_Final_NetAmt);
                param.Add("@HIS_IP_GranddisType", iPFinalBillHeader.HIS_IP_GranddisType);
                param.Add("@HIS_FINYEAR", iPFinalBillHeader.HIS_FINYEAR);
                param.Add("@HIS_CASHRECIEVEDAMT", iPFinalBillHeader.HIS_CASHRECIEVEDAMT);
                param.Add("@HIS_CCARDRECIEVEDAMT", iPFinalBillHeader.HIS_CCARDRECIEVEDAMT);
                param.Add("@HIS_DCARDRECEIVEDAMT", iPFinalBillHeader.HIS_DCARDRECEIVEDAMT);
                param.Add("@HIS_PENDINGTOPAY", iPFinalBillHeader.HIS_PENDINGTOPAY);
                param.Add("@HIS_ADVANCEADJUSTED", iPFinalBillHeader.HIS_ADVANCEADJUSTED);
                param.Add("@HIS_CCARDNO", iPFinalBillHeader.HIS_CCARDNO);
                param.Add("@HIS_DCARDNO", iPFinalBillHeader.HIS_DCARDNO);
                param.Add("@HIS_CurrentPendingAmount", iPFinalBillHeader.HIS_CurrentPendingAmount);
                param.Add("@HIS_IP_FinalIsActive", iPFinalBillHeader.HIS_IP_FinalIsActive);
                param.Add("@HIS_IP_CreateDTtm", iPFinalBillHeader.HIS_IP_CreateDTtm);
                param.Add("@HIS_IP_CreatedUSer", iPFinalBillHeader.HIS_IP_CreatedUSer);
                param.Add("@HIS_IP_DISCOUNT_TYPE", iPFinalBillHeader.HIS_IP_DISCOUNT_TYPE);
                param.Add("@HIS_IP_HasRefund", iPFinalBillHeader.HIS_IP_HasRefund);
                param.Add("@HIS_IP_RefundAmt", iPFinalBillHeader.HIS_IP_RefundAmt);
                param.Add("@HIS_IP_RefundSettled", iPFinalBillHeader.HIS_IP_RefundSettled);
                param.Add("@HIS_IP_Current_Refund", iPFinalBillHeader.HIS_IP_Current_Refund);
                param.Add("@DISCHARGE_DATE", iPFinalBillHeader.DISCHARGE_DATE);
                param.Add("@HIS_IPFINALBILL", iPFinalBillHeader.HIS_IPFINALBILL);
                param.Add("@HIS_INS_TOTALBILLAMT", iPFinalBillHeader.HIS_INS_TOTALBILLAMT);
                param.Add("@HIS_IsClaim", iPFinalBillHeader.HIS_IsClaim);
                param.Add("@HIS_BatchID", iPFinalBillHeader.HIS_BatchID);
                param.Add("@HIS_IS_THROUGHBANK", iPFinalBillHeader.HIS_IS_THROUGHBANK);
                param.Add("@HIS_THROUGHBANKAMT", iPFinalBillHeader.HIS_THROUGHBANKAMT);
                param.Add("@HIS_TRANSATIONID", iPFinalBillHeader.HIS_TRANSATIONID);
                param.Add("@HIS_ServiceTax", iPFinalBillHeader.HIS_ServiceTax);
                param.Add("@HIS_ServiceTaxAmt", iPFinalBillHeader.HIS_ServiceTaxAmt);
                param.Add("@HIS_Chqno", iPFinalBillHeader.HIS_Chqno);
                param.Add("@HospitalID", iPFinalBillHeader.HospitalID);
                param.Add("@ChqAmount", iPFinalBillHeader.ChqAmount);
                param.Add("@HIS_Autobed", iPFinalBillHeader.HIS_Autobed);
                param.Add("@HIS_IsSentForAuthorise", iPFinalBillHeader.HIS_IsSentForAuthorise);
                param.Add("@HIS_INS_Claim", iPFinalBillHeader.HIS_INS_Claim);
                param.Add("@HIS_AuthoriseUserCode", iPFinalBillHeader.HIS_AuthoriseUserCode);
                param.Add("@InsuranceAmt", iPFinalBillHeader.InsuranceAmt);
                param.Add("@InsuranceApprovedAmt", iPFinalBillHeader.InsuranceApprovedAmt);
                param.Add("@CompanyAmt", iPFinalBillHeader.CompanyAmt);
                param.Add("@HIS_Header", iPFinalBillHeader.HIS_Header);
                param.Add("@HIS_DtldReport", iPFinalBillHeader.HIS_DtldReport);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        iPFinalBillHeader.HIS_IP_FinalTransID = Convert.ToInt32(retValue);
                        isResult = iPFinalBillHeader.HIS_IP_FinalTransID > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
        public int UpdateIPInsuranceOderDetails(IPFinalBillDeatils iPFinalBillOrderRateDetails)
        {
            int Result = 0;
            try
            {
                string spName = "UpdateIPInsuranceOderDetails";
                var param = new DynamicParameters();
                param.Add("@BilledRate", iPFinalBillOrderRateDetails.BilledRate);
                param.Add("@LIS_TestID", iPFinalBillOrderRateDetails.LIS_TestID);
                param.Add("@HIS_IP_FINALADMISSIONID", iPFinalBillOrderRateDetails.HIS_IP_FINALADMISSIONID);
                param.Add("@HIS_IP_FINALOrderPatID", iPFinalBillOrderRateDetails.HIS_IP_FINALOrderPatID);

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
        public int CreateIpFinalBillDtl(IPFinalBillDeatils iPFinalBillDeatils)
        {
            int Result = 0;
            try
            {
                string spName = "CreateIpFinalBillDtl";
                var param = new DynamicParameters();
                param.Add("@HIS_IP_FINALORDERID", iPFinalBillDeatils.HIS_IP_FINALORDERID);
                param.Add("@HIS_IP_FINALBILLID", iPFinalBillDeatils.HIS_IP_FINALBILLID);
                param.Add("@HIS_IP_FINALORDERStartDate", iPFinalBillDeatils.HIS_IP_FINALORDERStartDate);
                param.Add("@HIS_IP_FINALOrderPatID", iPFinalBillDeatils.HIS_IP_FINALOrderPatID);
                param.Add("@HIS_IP_FINALADMISSIONID", iPFinalBillDeatils.HIS_IP_FINALADMISSIONID);
                param.Add("@HIS_IP_FINALORDERTYPE", iPFinalBillDeatils.HIS_IP_FINALORDERTYPE);
                param.Add("@HIS_IP_FINALOrderDt", iPFinalBillDeatils.HIS_IP_FINALOrderDt);
                param.Add("@HIS_IP_FINALORDER_PayFlag", iPFinalBillDeatils.HIS_IP_FINALORDER_PayFlag);
                param.Add("@HIS_IP_FINALFirstAdmitBedID", iPFinalBillDeatils.HIS_IP_FINALFirstAdmitBedID);
                param.Add("@HIS_IP_FINALCurrentBedID", iPFinalBillDeatils.HIS_IP_FINALCurrentBedID);
                param.Add("@HIS_IP_FINALOrdersClosed_Status", iPFinalBillDeatils.HIS_IP_FINALOrdersClosed_Status);
                param.Add("@HIS_IP_FINALOrdersClosedDttime", iPFinalBillDeatils.HIS_IP_FINALOrdersClosedDttime);
                param.Add("@HIS_IP_FINALOrderCreateDttime", iPFinalBillDeatils.HIS_IP_FINALOrderCreateDttime);
                param.Add("@HIS_IP_FINALOrderIsActive", iPFinalBillDeatils.HIS_IP_FINALOrderIsActive);
                param.Add("@HIS_IP_FINALLocationId", iPFinalBillDeatils.HIS_IP_FINALLocationId);
                param.Add("@LIS_TestID", iPFinalBillDeatils.LIS_TestID);
                param.Add("@HIS_IP_Disc", iPFinalBillDeatils.HIS_IP_Disc);
                param.Add("@HIS_IP_without_Disc_Amount", iPFinalBillDeatils.HIS_IP_without_Disc_Amount);
                param.Add("@HIS_IP_with_Disc_Amount", iPFinalBillDeatils.HIS_IP_with_Disc_Amount);
                param.Add("@DoctorID", iPFinalBillDeatils.DoctorID);
                param.Add("@DoctorAmt", iPFinalBillDeatils.DoctorAmt);
                param.Add("@OrderID", iPFinalBillDeatils.OrderID);
                param.Add("@InsuranceAmt", iPFinalBillDeatils.InsuranceAmt);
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
        public int UpdateIpInsuranceFinalBillDtl(IPFinalBillDeatils iPFinalBillDeatils, long FinalBill)
        {
            int Result = 0;
            try
            {
                string spName = "UpdateIPFinalInsuranceDetails";
                var param = new DynamicParameters();
                param.Add("@HIS_IP_FINALADMISSIONID", iPFinalBillDeatils.HIS_IP_FINALADMISSIONID);
                param.Add("@HIS_IP_FINALOrderPatID", iPFinalBillDeatils.HIS_IP_FINALOrderPatID);
                param.Add("@LIS_TestID", iPFinalBillDeatils.LIS_TestID);
                param.Add("@OrderID", iPFinalBillDeatils.OrderID);
                param.Add("@InsuranceAmt", iPFinalBillDeatils.InsuranceAmt);
                param.Add("@TotalBedAmount", iPFinalBillDeatils.TotalBedAmount);
                param.Add("@HIS_IP_FinalTransID", FinalBill);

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
        public List<IPOrderDtl> GetIporderDtlByAdmitID(int AdmitID)
        {
            List<IPOrderDtl> lstResult = new List<IPOrderDtl>();
            try
            {
                string spName = "GetIporderDtlByAdmitID";
                var param = new DynamicParameters();
                param.Add("@HIS_IP_PatAdmissionID", AdmitID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<IPOrderDtl>(spName, param, commandType: CommandType.StoredProcedure).AsList<IPOrderDtl>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int GetCurrentBedID(int AdmitID)
        {
            int Result = 0;
            string spName = "GetCurrentBedID";
            var param = new DynamicParameters();
            param.Add("@HIS_Pat_AdmissionID", AdmitID);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
            {
                object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                if (retValue != null)
                {
                    Result = Convert.ToInt32(retValue);
                }
            }
            return Result;
        }
        public int UpdateDischrageStatusByAdmitID(int AdmitID, long HospitalID, bool IsInsurance)
        {
            int Result = 0;
            try
            {
                string spName = "UpdateDischrageStatusByAdmitID";
                var param = new DynamicParameters();
                param.Add("@HIS_Pat_AdmissionID", AdmitID);
                param.Add("@HospitalID", HospitalID);
                param.Add("@IsInsurance", IsInsurance);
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
        public int UpdateInsurnaceClaimStatusByAdmitID(int AdmitID, long HospitalID)
        {
            int Result = 0;
            try
            {
                string spName = "UpdateInsurnaceClaimStatusByAdmitID";
                var param = new DynamicParameters();
                param.Add("@HIS_Pat_AdmissionID", AdmitID);
                param.Add("@HospitalID", HospitalID);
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
        public List<IPFinalBillHeader> GetFinalBillHeaderForCompanyByAdmintID(int AdmitID, long HospitalID)
        {
            List<IPFinalBillHeader> lstResult = new List<IPFinalBillHeader>();
            try
            {
                string spName = "GetFinalBillHeaderForCompanyByAdmintID";
                var param = new DynamicParameters();
                param.Add("@HIS_IP_Final_AdmitID", AdmitID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<IPFinalBillHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<IPFinalBillHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<IPFinalBillHeader> GetFinalBillHeaderByAdmintID(int AdmitID, long HospitalID)
        {
            List<IPFinalBillHeader> lstResult = new List<IPFinalBillHeader>();
            try
            {
                string spName = "GetFinalBillHeaderByAdmintID";
                var param = new DynamicParameters();
                param.Add("@HIS_IP_Final_AdmitID", AdmitID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<IPFinalBillHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<IPFinalBillHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public List<IPFinalBillHeader> GetIPMFinalBillHeaderByAdmissionID(int AdmitID, long HospitalID)
        {
            List<IPFinalBillHeader> lstResult = new List<IPFinalBillHeader>();
            try
            {
                string spName = "GetIPMFinalBillHeaderByAdmissionID";
                var param = new DynamicParameters();
                param.Add("@HIS_IP_Final_AdmitID", AdmitID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<IPFinalBillHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<IPFinalBillHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public List<IPFinalBillHeader> GetInsFinalBillHeaderByAdmintID(int AdmitID, long HospitalID)
        {
            List<IPFinalBillHeader> lstResult = new List<IPFinalBillHeader>();
            try
            {
                string spName = "GetInsuranceFinalBillHeaderByAdmintID";
                var param = new DynamicParameters();
                param.Add("@HIS_IP_Final_AdmitID", AdmitID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<IPFinalBillHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<IPFinalBillHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<IPFinalBillHeader> GetCompanyFinalBillHeaderByAdmitID(int AdmitID, long HospitalID)
        {
            List<IPFinalBillHeader> lstResult = new List<IPFinalBillHeader>();
            try
            {
                string spName = "GetCompanyFinalBillHeaderByAdmitID";
                var param = new DynamicParameters();
                param.Add("@HIS_IP_Final_AdmitID", AdmitID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<IPFinalBillHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<IPFinalBillHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<IPFinalBillHeader> GetInsuranceFinalBillHeaderByAdmitID(int AdmitID, long HospitalID)
        {
            List<IPFinalBillHeader> lstResult = new List<IPFinalBillHeader>();
            try
            {
                string spName = "GetInsuranceFinalBillHeaderByAdmitID";
                var param = new DynamicParameters();
                param.Add("@HIS_IP_Final_AdmitID", AdmitID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<IPFinalBillHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<IPFinalBillHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<IPFinalBillDeatils> GetFinalBillDetailsByBillNo(long FinalBillNo, long HospitalID)
        {
            List<IPFinalBillDeatils> lstResult = new List<IPFinalBillDeatils>();
            try
            {
                string spName = "GetFinalBillDetailsByBillNo";
                var param = new DynamicParameters();
                param.Add("@HIS_IP_FinalTransID", FinalBillNo);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<IPFinalBillDeatils>(spName, param, commandType: CommandType.StoredProcedure).AsList<IPFinalBillDeatils>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<IPFinalBillHeader> GetAllFinalBillList(string Search, long HospitalID,long ClinicID)
        {
            List<IPFinalBillHeader> lstResult = new List<IPFinalBillHeader>();
            try
            {
                string spName = "GetAllFinalBillList";
                var param = new DynamicParameters();
                param.Add("@Search", Search);
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<IPFinalBillHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<IPFinalBillHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<IPFinalBillHeader> GetFinalBillDueAmountByDate(string StartDate, string EndDate, long HospitalID, long ClinicID, string RowCount, int pageIndex, out int RecordCount, string Search)
        {
            List<IPFinalBillHeader> lstResult = new List<IPFinalBillHeader>();
            int Count = 0;
            try
            {
                string spName = "GetFinalBillDueAmountByDate";
                var param = new DynamicParameters();
                param.Add("@StartDate", StartDate);
                param.Add("@EndDate", EndDate);
                param.Add("@HospitalID", HospitalID);
                param.Add("@Search", Search);
                param.Add("@ClinicID", ClinicID);
                param.Add("@PageIndex", pageIndex);
                param.Add("@PageSize", RowCount);
                param.Add("@RecordCount", dbType: DbType.Int32, direction: ParameterDirection.Output);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<IPFinalBillHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<IPFinalBillHeader>();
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
        public List<IPFinalBillHeader> GetIPDuePatientsByDate(string StartDate, string EndDate, long HospitalID, long ClinicID, string RowCount, int pageIndex, out int RecordCount, string Search)
        {
            List<IPFinalBillHeader> lstResult = new List<IPFinalBillHeader>();
            int Count = 0;
            try
            {
                string spName = "GetIPDuePatientsByDate";
                var param = new DynamicParameters();
                param.Add("@StartDate", StartDate);
                param.Add("@EndDate", EndDate);
                param.Add("@HospitalID", HospitalID);
                param.Add("@Search", Search);
                param.Add("@ClinicID", ClinicID);
                param.Add("@PageIndex", pageIndex);
                param.Add("@PageSize", RowCount);
                param.Add("@RecordCount", dbType: DbType.Int32, direction: ParameterDirection.Output);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<IPFinalBillHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<IPFinalBillHeader>();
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
        
        public int UpdateFinalBillDueByBillNo(int BillNon, decimal DueAmount, decimal due_discount, decimal Collected)
        {
            int Result = 0;
            try
            {
                string spName = "UpdateFinalBillDueByBillNo";
                var param = new DynamicParameters();
                param.Add("@HIS_IP_FinalTransID", BillNon);
                param.Add("@HIS_CurrentPendingAmount", DueAmount);
                param.Add("@Due_Discount", due_discount);
                param.Add("@Collected",Collected);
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
        public List<IPFinalBillHeader> GetFinalRefundAmountByDate(string StartDate, string EndDate, long HospitalID, long ClinicID, string RowCount,int pageIndex,out int RecordCount,string Search) 
        {
            List<IPFinalBillHeader> lstResult = new List<IPFinalBillHeader>();
            int Count = 0;
            try
            {
                string spName = "GetFinalRefundAmountByDate";
                var param = new DynamicParameters();
                param.Add("@StartDate", StartDate);
                param.Add("@EndDate", EndDate);
                param.Add("@HospitalID", HospitalID);
                param.Add("@Search", Search); //Ticket no 443
                param.Add("@ClinicID", ClinicID);
                param.Add("@PageIndex", pageIndex);
                param.Add("@PageSize", RowCount);
                param.Add("@RecordCount", dbType: DbType.Int32, direction: ParameterDirection.Output);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<IPFinalBillHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<IPFinalBillHeader>();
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
        public List<IPFinalBillHeader> GetRefundReprintDetailsByDate(string StartDate, string EndDate, long HospitalID, long ClinicID, string RowCount,int pageIndex, out int RecordCount, string Search) //Ticket no 443
        {
            List<IPFinalBillHeader> lstResult = new List<IPFinalBillHeader>();
            int Count = 0;
            try
            {
                string spName = "GetRefundReprintDetailsByDate";
                var param = new DynamicParameters();
                param.Add("@StartDate", StartDate);
                param.Add("@EndDate", EndDate);
                param.Add("@HospitalID", HospitalID);
                param.Add("@Search", Search); //Ticket no 443
                param.Add("@ClinicID", ClinicID);
                param.Add("@PageIndex", pageIndex);
                param.Add("@PageSize", RowCount);
                param.Add("@RecordCount", dbType: DbType.Int32, direction: ParameterDirection.Output);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<IPFinalBillHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<IPFinalBillHeader>();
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
        public int UpdateFinalBillRefundByBillNo(int BillNon, decimal RefundAmount)
        {
            int Result = 0;
            try
            {
                string spName = "UpdateFinalBillRefundByBillNo";
                var param = new DynamicParameters();
                param.Add("@HIS_IP_FinalTransID", BillNon);
                param.Add("@HIS_IP_Current_Refund", RefundAmount);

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
        public List<IPFinalBillHeader> GetFinalBillByHospital(string Search, long HospitalID,long ClinicID)
        {
            List<IPFinalBillHeader> lstResult = new List<IPFinalBillHeader>();
            try
            {
                string spName = "GetFinalBillByHospital";
                var param = new DynamicParameters();
                param.Add("@Search", Search);
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<IPFinalBillHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<IPFinalBillHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<IPFinalBillHeader> GetFinalBillByID(int FinalBill)
        {
            List<IPFinalBillHeader> lstResult = new List<IPFinalBillHeader>();
            try
            {
                string spName = "GetFinalBillByID";
                var param = new DynamicParameters();
                param.Add("@HIS_IP_FinalTransID", FinalBill);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<IPFinalBillHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<IPFinalBillHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<IPFinalBillHeader> GetFinalBillByIDByAdmitID(long AdmitID,long HospitalID, long FinalBill)
        {
            List<IPFinalBillHeader> lstResult = new List<IPFinalBillHeader>();
            try
            {
                string spName = "GetFinalBillByIDByAdmitID";
                var param = new DynamicParameters();
                param.Add("@HIS_IP_FinalTransID", FinalBill);
                param.Add("@AdmitID", AdmitID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<IPFinalBillHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<IPFinalBillHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int CancelFinalBillByID(long BillNo, string Comments)
        {
            int Result = 0;
            try
            {
                string spName = "CancelFinalBillByID";
                var param = new DynamicParameters();
                param.Add("@HIS_IP_FinalTransID", BillNo);
                param.Add("@HIS_SPLCOMMENT", Comments);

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
        public int CancelDischrageStatusByAdmitID(int AdmitID, long HospitalID)
        {
            int Result = 0;
            try
            {
                string spName = "CancelDischrageStatusByAdmitID";
                var param = new DynamicParameters();
                param.Add("@HIS_Pat_AdmissionID", AdmitID);
                param.Add("@HospitalID", HospitalID);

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
        public List<IPFinalBillHeader> IsIPFinalBillIDExist(string BillID, long HospitalID)
        {
            List<IPFinalBillHeader> lstResult = new List<IPFinalBillHeader>();
            try
            {
                string SpName = "IsIPFinalBillIDExist";
                var param = new DynamicParameters();
                param.Add("@BillID", BillID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<IPFinalBillHeader>(SpName, param, commandType: CommandType.StoredProcedure).AsList<IPFinalBillHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public int UpdateFinalBillHdr(IPFinalBillHeader iPFinalBillHeader)
        {
            int Result = 0;
            try
            {
                string spName = "UpdateFinalBillHdr";
                var param = new DynamicParameters();
                param.Add("@HIS_IP_FinalTransID", iPFinalBillHeader.HIS_IP_FinalTransID);
                param.Add("@HIS_IP_Final_BillID", iPFinalBillHeader.HIS_IP_Final_BillID);
                param.Add("@HIS_IP_Final_PatID", iPFinalBillHeader.HIS_IP_Final_PatID);
                param.Add("@HIS_IP_Final_AdmitID", iPFinalBillHeader.HIS_IP_Final_AdmitID);
                param.Add("@HIS_IP_Final_BillNo", iPFinalBillHeader.HIS_IP_Final_BillNo);
                param.Add("@HIS_IP_Final_Prefix", iPFinalBillHeader.HIS_IP_Final_Prefix);
                param.Add("@HIS_IP_Final_Amount", iPFinalBillHeader.HIS_IP_Final_Amount);
                param.Add("@HIS_IP_Final_Tot_Disc", iPFinalBillHeader.HIS_IP_Final_Tot_Disc);
                param.Add("@HIS_IP_Final_NetAmt", iPFinalBillHeader.HIS_IP_Final_NetAmt);
                param.Add("@HIS_IP_GranddisType", iPFinalBillHeader.HIS_IP_GranddisType);
                param.Add("@HIS_FINYEAR", iPFinalBillHeader.HIS_FINYEAR);
                param.Add("@HIS_CASHRECIEVEDAMT", iPFinalBillHeader.HIS_CASHRECIEVEDAMT);
                param.Add("@HIS_CCARDRECIEVEDAMT", iPFinalBillHeader.HIS_CCARDRECIEVEDAMT);
                param.Add("@HIS_DCARDRECEIVEDAMT", iPFinalBillHeader.HIS_DCARDRECEIVEDAMT);
                param.Add("@HIS_PENDINGTOPAY", iPFinalBillHeader.HIS_PENDINGTOPAY);
                param.Add("@HIS_ADVANCEADJUSTED", iPFinalBillHeader.HIS_ADVANCEADJUSTED);
                param.Add("@HIS_CCARDNO", iPFinalBillHeader.HIS_CCARDNO);
                param.Add("@HIS_DCARDNO", iPFinalBillHeader.HIS_DCARDNO);
                param.Add("@HIS_CurrentPendingAmount", iPFinalBillHeader.HIS_CurrentPendingAmount);
                param.Add("@HIS_IP_FinalIsActive", iPFinalBillHeader.HIS_IP_FinalIsActive);
                param.Add("@HIS_IP_CreateDTtm", iPFinalBillHeader.HIS_IP_CreateDTtm);
                param.Add("@HIS_IP_CreatedUSer", iPFinalBillHeader.HIS_IP_CreatedUSer);
                param.Add("@HIS_IP_DISCOUNT_TYPE", iPFinalBillHeader.HIS_IP_DISCOUNT_TYPE);
                param.Add("@HIS_IP_HasRefund", iPFinalBillHeader.HIS_IP_HasRefund);
                param.Add("@HIS_IP_RefundSettled", iPFinalBillHeader.HIS_IP_RefundSettled);
                param.Add("@HIS_IP_Current_Refund", iPFinalBillHeader.HIS_IP_Current_Refund);
                param.Add("@DISCHARGE_DATE", iPFinalBillHeader.DISCHARGE_DATE);
                param.Add("@HIS_IPFINALBILL", iPFinalBillHeader.HIS_IPFINALBILL);
                param.Add("@HIS_INS_TOTALBILLAMT", iPFinalBillHeader.HIS_INS_TOTALBILLAMT);
                param.Add("@HIS_IsClaim", iPFinalBillHeader.HIS_IsClaim);
                param.Add("@HIS_BatchID", iPFinalBillHeader.HIS_BatchID);
                param.Add("@HIS_IS_THROUGHBANK", iPFinalBillHeader.HIS_IS_THROUGHBANK);
                param.Add("@HIS_THROUGHBANKAMT", iPFinalBillHeader.HIS_THROUGHBANKAMT);
                param.Add("@HIS_TRANSATIONID", iPFinalBillHeader.HIS_TRANSATIONID);
                param.Add("@HIS_ServiceTax", iPFinalBillHeader.HIS_ServiceTax);
                param.Add("@HIS_ServiceTaxAmt", iPFinalBillHeader.HIS_ServiceTaxAmt);
                param.Add("@HIS_Chqno", iPFinalBillHeader.HIS_Chqno);
                param.Add("@HospitalID", iPFinalBillHeader.HospitalID);
                param.Add("@ChqAmount", iPFinalBillHeader.ChqAmount);
                param.Add("@HIS_Autobed", iPFinalBillHeader.HIS_Autobed);
                param.Add("@HIS_IsSentForAuthorise", iPFinalBillHeader.HIS_IsSentForAuthorise);
                param.Add("@HIS_AuthoriseUserCode", iPFinalBillHeader.HIS_AuthoriseUserCode);
                param.Add("@InsuranceAmt", iPFinalBillHeader.InsuranceAmt);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex) { _errorlog.WriteErrorLog(ex.ToString()); }
            return Result;
        }
        public int DeleteFinalBillDtl(int FinalBillNo)
        {
            int Result = 0;
            try
            {
                string spName = "DeleteFinalBillDtl";
                var param = new DynamicParameters();
                param.Add("@HIS_IP_FINALORDERID", FinalBillNo);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex) { _errorlog.WriteErrorLog(ex.ToString()); }
            return Result;
        }
        public List<IPFinalBillHeader> GetUnAunthoriseBillByAdmitID(int AdmitID)
        {
            List<IPFinalBillHeader> lstResult = new List<IPFinalBillHeader>();
            try
            {
                string spName = "GetUnAunthoriseBillByAdmitID";
                var param = new DynamicParameters();
                param.Add("@HIS_IP_Final_AdmitID", AdmitID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<IPFinalBillHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<IPFinalBillHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<IPFinalBillHeader> GetIPFinalBillCollectionByDate(string StartDate, string EndDate, long HospitalID, string Department, string User)
        {
            List<IPFinalBillHeader> lstResult = new List<IPFinalBillHeader>();
            try
            {
                string SpName = "GetIPFinalBillCollectionByDate";
                var param = new DynamicParameters();
                param.Add("@StartDate", StartDate);
                param.Add("@EndDate", EndDate);
                param.Add("@Department", Department);
                param.Add("@User", User);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<IPFinalBillHeader>(SpName, param, commandType: CommandType.StoredProcedure).AsList<IPFinalBillHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<AdvanceInfo> GetIPAdvanceByDate(string StartDate, string EndDate, long HospitalID, string Department, string User)
        {
            List<AdvanceInfo> lstResult = new List<AdvanceInfo>();
            try
            {
                string spName = "GetIPAdvanceByDate";
                var param = new DynamicParameters();
                param.Add("@StartDate", StartDate);
                param.Add("@EndDate", EndDate);
                param.Add("@HospitalId", HospitalID);
                param.Add("@Department", Department);
                param.Add("@User", User);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<AdvanceInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<AdvanceInfo>();
                }
            }

            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<DueHeader> GetDueCollectionByDate(string StartDate, string EndDate, long HospitalID, string Department, string User)
        {
            List<DueHeader> list = new List<DueHeader>();
            try
            {
                string spName = "GetDueCollectionByDate";
                var param = new DynamicParameters();
                param.Add("@StartDate", StartDate);
                param.Add("@EndDate", EndDate);
                param.Add("@HospitalId", HospitalID);
                param.Add("@User", User);
                param.Add("@Department", Department);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<DueHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<DueHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<Refund> GetIPRefundByDate(string StartDate, string EndDate, long HospitalID, string Department, string User)
        {
            List<Refund> list = new List<Refund>();
            try
            {
                string spName = "GetIPRefundByDate";
                var param = new DynamicParameters();
                param.Add("@StartDate", StartDate);
                param.Add("@EndDate", EndDate);
                param.Add("@HospitalId", HospitalID);
                param.Add("@User", User);
                param.Add("@Department", Department);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<Refund>(spName, param, commandType: CommandType.StoredProcedure).AsList<Refund>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public int GetInsuranceAmtByAdmitID(int AdmitID, long HospitalID)
        {
            int Result = 0;
            try
            {
                string spName = "GetInsuranceAmtByAdmitID";
                var param = new DynamicParameters();
                param.Add("@HIS_IP_PatAdmissionID", AdmitID);
                param.Add("@HospitalID", HospitalID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        Result = Convert.ToInt32(retValue);
                    }
                }
            }
            catch (Exception ex) { _errorlog.WriteErrorLog(ex.ToString()); }
            return Result;
        }
        public int GetCompanyAmtByAdmitID(int AdmitID, long HospitalID)
        {
            int Result = 0;
            try
            {
                string spName = "GetCompanyAmtByAdmitID";
                var param = new DynamicParameters();
                param.Add("@HIS_IP_PatAdmissionID", AdmitID);
                param.Add("@HospitalID", HospitalID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        Result = Convert.ToInt32(retValue);
                    }
                }
            }
            catch (Exception ex) { _errorlog.WriteErrorLog(ex.ToString()); }
            return Result;
        }
        public int UpdateFinalBillClaimByBillNo(long BillNo, bool IsClaim, string BatchID, decimal Amount)
        {
            int result = 0;
            try
            {
                string SpName = "UpdateFinalBillClaimByBillNo";
                var param = new DynamicParameters();
                param.Add("@HIS_IP_FinalTransID", BillNo);
                param.Add("@HIS_IsClaim", IsClaim);
                param.Add("@HIS_BatchID", BatchID);
                param.Add("@BillValue", Amount);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    result = db.Execute(SpName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return result;
        }
        public List<IPFinalBillHeader> GetAllInsuranceBills(string Search, string FromDate, string ToDate, long HospitalID,long ClinicID)
        {
            List<IPFinalBillHeader> lstresult = new List<IPFinalBillHeader>();
            try
            {
                string SpName = "GetAllInsuranceBills";
                var param = new DynamicParameters();
                param.Add("@Search", Search);
                param.Add("@FromDate", FromDate);
                param.Add("@ToDate", ToDate);
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstresult = db.Query<IPFinalBillHeader>(SpName, param, commandType: CommandType.StoredProcedure)
                        .AsList<IPFinalBillHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstresult;
        }
        public List<IPFinalBillHeader> GetInsuranceBillsByBillNo(long BillNo, long HospitalID)
        {
            List<IPFinalBillHeader> lstresult = new List<IPFinalBillHeader>();
            try
            {
                string SpName = "GetInsuranceBillsByBillNo";
                var param = new DynamicParameters();
                param.Add("@BillNo", BillNo);
                param.Add("@HospitalID", HospitalID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstresult = db.Query<IPFinalBillHeader>(SpName, param, commandType: CommandType.StoredProcedure)
                        .AsList<IPFinalBillHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstresult;
        }
        public string GetInsuraceFromDate(long InsuranceID, long HospitalID)
        {
            string Result = "";
            try
            {
                string spName = "GetInsuraceFromDate";
                var param = new DynamicParameters();
                param.Add("@InsuranceID", InsuranceID);
                param.Add("@HospitalID", HospitalID);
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
        public List<IpFinalBillDtlEditInfo> IpFinalBillDtlEdit(long BillNo)
        {
            List<IpFinalBillDtlEditInfo> lstresult = new List<IpFinalBillDtlEditInfo>();
            try
            {
                string SpName = "IpFinalBillDtlEdit";
                var param = new DynamicParameters();
                param.Add("@HIS_IP_FINALORDERID", BillNo);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstresult = db.Query<IpFinalBillDtlEditInfo>(SpName, param, commandType: CommandType.StoredProcedure)
                        .AsList<IpFinalBillDtlEditInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstresult;
        }
        public List<IPCollectionInfo> GetIPFinalBillEditHeaderByID(int SeqID)
        {
            List<IPCollectionInfo> lstResult = new List<IPCollectionInfo>();
            try
            {
                string spName = "GetIPFinalBillEditHeaderByID";
                var param = new DynamicParameters();
                param.Add("@HIS_IP_FinalTransID", SeqID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<IPCollectionInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<IPCollectionInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int UpdateFinalBillHdrByBillID(IPFinalBillHeader iPFinalBillHeader)
        {
            int Result = 0;
            try
            {
                string spName = "UpdateFinalBillHdrByBillID";
                var param = new DynamicParameters();
                param.Add("@HIS_IP_FinalTransID", iPFinalBillHeader.HIS_IP_FinalTransID);
                param.Add("@HIS_IP_Final_Amount", iPFinalBillHeader.HIS_IP_Final_Amount);
                param.Add("@HIS_IP_Final_Tot_Disc", iPFinalBillHeader.HIS_IP_Final_Tot_Disc);
                param.Add("@HIS_IP_Final_NetAmt", iPFinalBillHeader.HIS_IP_Final_NetAmt);
                param.Add("@HIS_IP_GranddisType", iPFinalBillHeader.HIS_IP_GranddisType);
                param.Add("@HIS_CurrentPendingAmount", iPFinalBillHeader.HIS_CurrentPendingAmount);
                param.Add("@HIS_IP_FinalIsActive", iPFinalBillHeader.HIS_IP_FinalIsActive);
                param.Add("@HIS_IP_DISCOUNT_TYPE", iPFinalBillHeader.HIS_IP_DISCOUNT_TYPE);
                param.Add("@HIS_IP_Current_Refund", iPFinalBillHeader.HIS_IP_Current_Refund);
                param.Add("@HIS_IPFINALBILL", iPFinalBillHeader.HIS_IPFINALBILL);
                param.Add("@HIS_INS_TOTALBILLAMT", iPFinalBillHeader.HIS_INS_TOTALBILLAMT);
                param.Add("@HIS_IsSentForAuthorise", iPFinalBillHeader.HIS_IsSentForAuthorise);
                param.Add("@HIS_AuthoriseUserCode", iPFinalBillHeader.HIS_AuthoriseUserCode);
                param.Add("@ModifiedUser", iPFinalBillHeader.ModifiedUser);
                param.Add("@ModifiedDatetime", iPFinalBillHeader.ModifiedDatetime);
                param.Add("@HIS_CASHRECIEVEDAMT", iPFinalBillHeader.HIS_CASHRECIEVEDAMT);
                param.Add("@HIS_CCARDRECIEVEDAMT", iPFinalBillHeader.HIS_CCARDRECIEVEDAMT);
                param.Add("@HIS_DCARDRECEIVEDAMT", iPFinalBillHeader.HIS_DCARDRECEIVEDAMT);
                param.Add("@HIS_THROUGHBANKAMT", iPFinalBillHeader.HIS_THROUGHBANKAMT);
                param.Add("@ChqAmount", iPFinalBillHeader.ChqAmount);
                param.Add("@InsuranceAmt", iPFinalBillHeader.InsuranceAmt);
                param.Add("@CompanyAmt", iPFinalBillHeader.CompanyAmt);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex) { _errorlog.WriteErrorLog(ex.ToString()); }
            return Result;
        }
        public int UpdateIpOrderDtlBySeqID(IpFinalBillDtlEditInfo ipFinalBillDtlEditInfo)
        {
            int Result = 0;
            try
            {
                string spName = "UpdateFinalBillSeqID";
                var param = new DynamicParameters();
                param.Add("@HIS_IP_FINALORDERID", ipFinalBillDtlEditInfo.SeqID);
                param.Add("@HIS_IP_without_Disc_Amount", ipFinalBillDtlEditInfo.HIS_IP_Ord_RowTotal);
                param.Add("@LIS_TestID", ipFinalBillDtlEditInfo.LIS_TestID);
                param.Add("@DoctorID", ipFinalBillDtlEditInfo.DoctorID);
                param.Add("@HIS_IP_FINALORDERID", ipFinalBillDtlEditInfo.FinalTrnsID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex) { _errorlog.WriteErrorLog(ex.ToString()); }
            return Result;
        }
        public int UpdateIporderDtlByAdmitID(IPOrderDtl iPOrderDtl)
        {
            int Result = 0;
            try
            {
                string spName = "UpdateIporderDtlByAdmitID";
                var param = new DynamicParameters();
                param.Add("@HIS_IP_PatAdmissionID", iPOrderDtl.HIS_IP_PatAdmissionID);
                param.Add("@HIS_IP_ORDER_TestID", iPOrderDtl.HIS_IP_ORDER_TestID);
                param.Add("@HIS_IP_OrdQty", iPOrderDtl.HIS_IP_OrdQty);
                param.Add("@HIS_IP_OrdPrice", iPOrderDtl.HIS_IP_OrdPrice);
                param.Add("@HIS_IP_Ord_RowTotal", iPOrderDtl.HIS_IP_Ord_RowTotal);
                param.Add("@UPDATE_USER", iPOrderDtl.UPDATE_USER);
                param.Add("@UPDATE_DATETIME", iPOrderDtl.UPDATE_DATETIME);
                param.Add("@DoctorID", iPOrderDtl.DoctorID);
                param.Add("@HIS_IP_ORDER_TRANSID", iPOrderDtl.HIS_IP_ORDER_TRANSID);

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
        public int UpdateFinalBillSeqID(IpFinalBillDtlEditInfo ipFinalBillDtlEditInfo)
        {
            int Result = 0;
            try
            {
                string spName = "UpdateFinalBillSeqID";
                var param = new DynamicParameters();
                param.Add("@HIS_IP_without_Disc_Amount", ipFinalBillDtlEditInfo.HIS_IP_Ord_RowTotal);
                param.Add("@LIS_TestID", ipFinalBillDtlEditInfo.LIS_TestID);
                param.Add("@DoctorID", ipFinalBillDtlEditInfo.DoctorID);
                param.Add("@HIS_IP_FINALTRANSDTL_ID", ipFinalBillDtlEditInfo.FinalTrnsID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex) { _errorlog.WriteErrorLog(ex.ToString()); }
            return Result;
        }
        public long CreateInsuranceBedDeatilsByAdmitId(string BedName, long AdmitId, decimal InsuranceAmt, string date, long BedId, long HospitalId, long TotalBedAmount,bool HIS_IP_FINALOrderIsActive, int HIS_IP_FINALTRANSID, bool HIS_Ins_Claim)
        {
            int Result = 0;
            try
            {
                string spName = "CreateInsuranceBedDeatilsByAdmitId";
                var param = new DynamicParameters();
                param.Add("@BedName", BedName);
                param.Add("@AdmitId", AdmitId);
                param.Add("@BedClaimAmount", InsuranceAmt);
                param.Add("@CreatedDateTime", date);
                param.Add("@HospitalId", HospitalId);
                param.Add("@BedId", BedId);
                param.Add("@BedTotalClaimAmount", TotalBedAmount);
                param.Add("@HIS_IP_FINALOrderIsActive", HIS_IP_FINALOrderIsActive);
                param.Add("@HIS_IP_FINALTRANSID", HIS_IP_FINALTRANSID);
                param.Add("@HIS_Ins_Claim", HIS_Ins_Claim);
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

        public long UpdateInsuranceBedDeatilsByAdmitId(string BedName, long AdmitId, long InsuranceAmt, string date, long HospitalId,long BedId,long TotalBedAmount)
        {
            int Result = 0;
            try
            {
                string spName = "UpdateInsuranceBedDeatilsByAdmitId";
                var param = new DynamicParameters();
                //param.Add("@BedName", BedName);
                param.Add("@AdmitId", AdmitId);
                param.Add("@BedClaimAmount", InsuranceAmt);
                param.Add("@HospitalId", HospitalId);
                param.Add("@BedId", BedId);
                param.Add("@TotalBedAmount", TotalBedAmount);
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


        public List<ServiceWiseInfo> GetServicewiseAmount(int ServiceId, string FromDate, string ToDate, long HospitalID)
        {
            List<ServiceWiseInfo> lstresult = new List<ServiceWiseInfo>();
            try
            {
                string SpName = "GetServicewiseAmount";
                var param = new DynamicParameters();
                param.Add("@ServiceId", ServiceId);
                param.Add("@StartDate", FromDate);
                param.Add("@EndDate", ToDate);
                param.Add("@HospitalID", HospitalID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstresult = db.Query<ServiceWiseInfo>(SpName, param, commandType: CommandType.StoredProcedure)
                        .AsList<ServiceWiseInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstresult;
        }
        public List<OPServicewiseInfo> GetOPorderServicewise(int ServiceId, string FromDate, string ToDate, long HospitalID)
        {
            List<OPServicewiseInfo> lstresult = new List<OPServicewiseInfo>();
            try
            {
                string SpName = "GetOPorderServicewise";
                var param = new DynamicParameters();
                param.Add("@ServiceId", ServiceId);
                param.Add("@StartDate", FromDate);
                param.Add("@EndDate", ToDate);
                param.Add("@HospitalID", HospitalID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstresult = db.Query<OPServicewiseInfo>(SpName, param, commandType: CommandType.StoredProcedure)
                        .AsList<OPServicewiseInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstresult;
        }
        public List<ServiceWiseInfo> GetServiceWiseCountByDate(int ServiceId, string FromDate, string ToDate, long HospitalID,string Type)
        {
            List<ServiceWiseInfo> lstresult = new List<ServiceWiseInfo>();
            try
            {
                string SpName = "GetServiceWiseCountByDate";
                var param = new DynamicParameters();
                param.Add("@SeviceID", ServiceId);
                param.Add("@FromDate", FromDate);
                param.Add("@ToDate", ToDate);
                param.Add("@HospitalID", HospitalID);
                param.Add("@Type", Type);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstresult = db.Query<ServiceWiseInfo>(SpName, param, commandType: CommandType.StoredProcedure)
                        .AsList<ServiceWiseInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstresult;
        }
        public string GetFinalBillDateByFinalNo(int FinalBillNo)
        {
            string isResult = "";
            string spName = "GetFinalBillDateByFinalNo";
            try
            {
                var param = new DynamicParameters();
                param.Add("@HIS_IP_FinalTransID", FinalBillNo);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        isResult = retValue.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
        public List<ServiceWiseInfo> GetWeekServiceWiseCountByDate(int ServiceId,long HospitalID, string Type)
        {
            List<ServiceWiseInfo> lstresult = new List<ServiceWiseInfo>();
            try
            {
                string SpName = "GetWeekServiceWiseCountByDate";
                var param = new DynamicParameters();
                param.Add("@SeviceID", ServiceId);
                param.Add("@HospitalID", HospitalID);
                param.Add("@Type", Type);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstresult = db.Query<ServiceWiseInfo>(SpName, param, commandType: CommandType.StoredProcedure)
                        .AsList<ServiceWiseInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstresult;
        }
        public List<ServiceWiseInfo> GetMonthServiceWiseCountByDate(int ServiceId, long HospitalID, string Type)
        {
            List<ServiceWiseInfo> lstresult = new List<ServiceWiseInfo>();
            try
            {
                string SpName = "GetMonthServiceWiseCountByDate";
                var param = new DynamicParameters();
                param.Add("@SeviceID", ServiceId);
                param.Add("@HospitalID", HospitalID);
                param.Add("@Type", Type);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstresult = db.Query<ServiceWiseInfo>(SpName, param, commandType: CommandType.StoredProcedure)
                        .AsList<ServiceWiseInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstresult;
        }
        public List<ServiceWiseInfo> GetServiceWiseCountByDateByClinicID(int ServiceId, string FromDate, string ToDate, long HospitalID, string Type,long ClinicID)
        {
            List<ServiceWiseInfo> lstresult = new List<ServiceWiseInfo>();
            try
            {
                string SpName = "GetServiceWiseCountByDateByClinicID";
                var param = new DynamicParameters();
                param.Add("@SeviceID", ServiceId);
                param.Add("@FromDate", FromDate);
                param.Add("@ToDate", ToDate);
                param.Add("@HospitalID", HospitalID);
                param.Add("@Type", Type);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstresult = db.Query<ServiceWiseInfo>(SpName, param, commandType: CommandType.StoredProcedure)
                        .AsList<ServiceWiseInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstresult;
        }
        public List<ServiceWiseInfo> GetWeekServiceWiseCountByDateByClinicID(int ServiceId, long HospitalID, string Type, long ClinicID)
        {
            List<ServiceWiseInfo> lstresult = new List<ServiceWiseInfo>();
            try
            {
                string SpName = "GetWeekServiceWiseCountByDateByClinicID";
                var param = new DynamicParameters();
                param.Add("@SeviceID", ServiceId);
                param.Add("@HospitalID", HospitalID);
                param.Add("@Type", Type);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstresult = db.Query<ServiceWiseInfo>(SpName, param, commandType: CommandType.StoredProcedure)
                        .AsList<ServiceWiseInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstresult;
        }
        public List<ServiceWiseInfo> GetMonthServiceWiseCountByDateByClinicID(int ServiceId, long HospitalID, string Type, long ClinicID)
        {
            List<ServiceWiseInfo> lstresult = new List<ServiceWiseInfo>();
            try
            {
                string SpName = "GetMonthServiceWiseCountByDateByClinicID";
                var param = new DynamicParameters();
                param.Add("@SeviceID", ServiceId);
                param.Add("@HospitalID", HospitalID);
                param.Add("@Type", Type);
                param.Add("@ClinicID", ClinicID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstresult = db.Query<ServiceWiseInfo>(SpName, param, commandType: CommandType.StoredProcedure)
                        .AsList<ServiceWiseInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstresult;
        }
        public List<IPFinalBillHeader> GetCompanyAmountbyTransId(int HIS_IP_FinalTransID, long HospitalID)
        {
            List<IPFinalBillHeader> lstresult = new List<IPFinalBillHeader>();

            try
            {
                string spName = "GetCompanyAmountbyTransId";
                var param = new DynamicParameters();
                param.Add("@HIS_IP_FinalTransID", HIS_IP_FinalTransID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstresult = db.Query<IPFinalBillHeader>(spName, param, commandType: CommandType.StoredProcedure)
                        .AsList<IPFinalBillHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstresult;
        }
        public List<ServiceWiseInfo> GetServicewiseDetailsByDate(int ServiceId, string FromDate, string ToDate, long HospitalID, string Type,string ServiceName)
        {
            List<ServiceWiseInfo> lstresult = new List<ServiceWiseInfo>();
            try
            {
                string SpName = "GetServicewiseDetailsByDate";
                var param = new DynamicParameters();
                param.Add("@SeviceID", ServiceId);
                param.Add("@FromDate", FromDate);
                param.Add("@ToDate", ToDate);
                param.Add("@HospitalID", HospitalID);
                param.Add("@Type", Type);
                param.Add("@ServiceName", ServiceName);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstresult = db.Query<ServiceWiseInfo>(SpName, param, commandType: CommandType.StoredProcedure)
                        .AsList<ServiceWiseInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstresult;
        }

        public List<ServiceWiseInfo> GetServiceDetailsByClinicAndDate(int ServiceId, string FromDate, string ToDate, long HospitalID, string Type, string ServiceName,long ClinicID)
        {
            List<ServiceWiseInfo> lstresult = new List<ServiceWiseInfo>();
            try
            {
                string SpName = "GetServiceDetailsByClinicAndDate";
                var param = new DynamicParameters();
                param.Add("@SeviceID", ServiceId);
                param.Add("@FromDate", FromDate);
                param.Add("@ToDate", ToDate);
                param.Add("@HospitalID", HospitalID);
                param.Add("@Type", Type);
                param.Add("@ServiceName", ServiceName);
                param.Add("@@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstresult = db.Query<ServiceWiseInfo>(SpName, param, commandType: CommandType.StoredProcedure)
                        .AsList<ServiceWiseInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstresult;
        }

        public List<ServiceWiseInfo> GetServiceDetailsForExcel(int ServiceId, string FromDate, string ToDate, long HospitalID, string Type)
        {
            List<ServiceWiseInfo> lstresult = new List<ServiceWiseInfo>();
            try
            {
                string SpName = "GetServiceDetailsForExcel";
                var param = new DynamicParameters();
                param.Add("@SeviceID", ServiceId);
                param.Add("@FromDate", FromDate);
                param.Add("@ToDate", ToDate);
                param.Add("@HospitalID", HospitalID);
                param.Add("@Type", Type);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstresult = db.Query<ServiceWiseInfo>(SpName, param, commandType: CommandType.StoredProcedure)
                        .AsList<ServiceWiseInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstresult;
        }

        public List<ServiceWiseInfo> GetServiceDetailsForExcelByClinic(int ServiceId, string FromDate, string ToDate, long HospitalID, string Type, long ClinicID)
        {
            List<ServiceWiseInfo> lstresult = new List<ServiceWiseInfo>();
            try
            {
                string SpName = "GetServiceDetailsForExcelByClinic";
                var param = new DynamicParameters();
                param.Add("@SeviceID", ServiceId);
                param.Add("@FromDate", FromDate);
                param.Add("@ToDate", ToDate);
                param.Add("@HospitalID", HospitalID);
                param.Add("@Type", Type);
                param.Add("@@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstresult = db.Query<ServiceWiseInfo>(SpName, param, commandType: CommandType.StoredProcedure)
                        .AsList<ServiceWiseInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstresult;
        }

        public List<AdmissionInfo> GetAdmissionInfoByAdmissionID(string AdmissionID, long HospitalID)
        {
            List<AdmissionInfo> lstresult = new List<AdmissionInfo>();
            try
            {
                 string SpName = "GetAdmissionInfoByAdmissionID";
                 var param = new DynamicParameters();
                 param.Add("@AdmissionID", AdmissionID);
                 param.Add("@HospitalID", HospitalID);
                     using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstresult = db.Query<AdmissionInfo>(SpName, param, commandType: CommandType.StoredProcedure)
                        .AsList();
                }
}
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstresult;
        }
       

    }
}
