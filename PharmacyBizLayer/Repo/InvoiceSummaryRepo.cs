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
using System.Globalization;

namespace PharmacyBizLayer.Repo
{
    public class InvoiceSummaryRepo : IInvoiceSummaryRepo
    {
        private readonly IPHDBConnection _dBConnection;
        private readonly IErrorlog _errorlog;
        private readonly IConfiguration _configuration;
        public InvoiceSummaryRepo(IPHDBConnection dBConnection, IErrorlog errorlog, IConfiguration configuration)
        {
            _dBConnection = dBConnection;
            _errorlog = errorlog;
            _configuration = configuration;
        }
        public List<InvoiceSummaryHeader> NewInvoiceDetailedReportbySupplierID(string datefrom, string dateto, int SupplierId
             , string InvoiceType, long HospitalID)
        {
            List<InvoiceSummaryHeader> list = new List<InvoiceSummaryHeader>();
            try
            {
                //if (InvoiceType == "SGST + CGST")
                //{
                //    InvoiceType = "GST purchase";
                //}
                //else if (InvoiceType == "IGST")
                //{
                //    InvoiceType = "IGST purchase";
                //}
                string StrQuery = "";
                StrQuery += @"Select c.PH_INDTL_SEQID as ID,b.PH_Supplier_GSTRegNo,b.PH_SupplierName as SupplierName,
                a.PH_IN_SUPP_INVNO as SupplierInvoiceNum,CONVERT(varchar,a.PH_IN_ENTRYDATE,103) as SupplierInvoiceDate, 
                c.GST as VatGroup,c.PurTaxAmount as RowTax,c.PurNetAmount as RowNetAmount,
                case when a.InvoiceGSTType='GST purchase' then Cast(c.PurTaxAmount/2 as decimal(18,2))else null End as SGST , 
                case when a.InvoiceGSTType!='GST purchase' then c.PurTaxAmount   else
                null End as IGST,a.InvoiceGSTType as InvoiceVatType
                from HIS_PH_T_InvoiceDOC_HDR a
                INNER JOIN HIS_PH_T_InvoiceDOC_DTL c on a.PH_IN_SEQID=c.PH_IN_SEQID
                INNER JOIN HIS_PH_M_Supplier as b on a.PH_IN_SUPID=b.PH_SupplierID
                where b.HospitalID=" + HospitalID + "  and c.PurNetAmount>0";
                if (SupplierId != 0)
                {
                    StrQuery += @" and b.PH_SupplierID=" + SupplierId + "";
                }
                if (datefrom != "" && dateto != "" && datefrom != null && dateto != null)
                {
                    DateTime dtFrom = DateTime.Now;
                    datefrom = getDataformat(datefrom, dtFrom).ToString("yyyy-MM-dd 00:00:00");
                    DateTime dtTodate = DateTime.Now;
                    dateto = getDataformat(dateto, dtTodate).ToString("yyyy-MM-dd 23:59:59");
                    StrQuery += @" and a.PH_IN_ENTRYDATE >= '" + datefrom + "' and a.PH_IN_ENTRYDATE <='" + dateto + "' ";
                }
                if (InvoiceType != "" && InvoiceType != null)
                {
                    StrQuery += @" and a.InvoiceGSTType='" + InvoiceType + "'";
                }
                StrQuery += @" order by a.PH_IN_SEQID";

                using (SqlConnection connection = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    list = connection.Query<InvoiceSummaryHeader>(StrQuery).AsList<InvoiceSummaryHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<InvoiceSummaryDtl> NewSummaryInvoicebySupplierID(string datefrom, string dateto, int SupplierId
            , string InvoiceType, long HospitalID)
        {
            List<InvoiceSummaryDtl> list = new List<InvoiceSummaryDtl>();
            try
            {
                //if (InvoiceType == "SGST + CGST")
                //{
                //    InvoiceType = "GST purchase";
                //}
                //else if (InvoiceType == "IGST")
                //{
                //    InvoiceType = "IGST purchase";
                //}
                string StrQuery = "";
                StrQuery += @"select c.GST as VatGroup, sum(c.PurAmount)Amount,
                sum(c.PurTaxAmount)Tax,sum(c.PurNetAmount)NetAmt 
                from HIS_PH_T_InvoiceDOC_HDR a
                INNER JOIN HIS_PH_T_InvoiceDOC_DTL c on a.PH_IN_SEQID=c.PH_IN_SEQID
                INNER JOIN HIS_PH_M_Supplier as b on a.PH_IN_SUPID=b.PH_SupplierID
                where b.HospitalID=" + HospitalID + "";
                if (SupplierId != 0)
                {
                    StrQuery += @" and b.PH_SupplierID=" + SupplierId + "";
                }
                if (datefrom != "" && dateto != "" && datefrom != null && dateto != null)
                {
                    DateTime dtFrom = DateTime.Now;
                    datefrom = getDataformat(datefrom, dtFrom).ToString("yyyy-MM-dd 00:00:00");
                    DateTime dtTodate = DateTime.Now;
                    dateto = getDataformat(dateto, dtTodate).ToString("yyyy-MM-dd 23:59:59");
                    StrQuery += @" and a.PH_IN_ENTRYDATE >= '" + datefrom + "' and a.PH_IN_ENTRYDATE <='" + dateto + "' ";
                }
                if (InvoiceType != "" && InvoiceType != null)
                {
                    StrQuery += @" and a.InvoiceGSTType='" + InvoiceType + "'";
                }
                StrQuery += @" group by  c.GST";

                using (SqlConnection connection = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    list = connection.Query<InvoiceSummaryDtl>(StrQuery).AsList<InvoiceSummaryDtl>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public static DateTime getDataformat(string DateValue, DateTime date)
        {
            string sysFormat = CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern;
            try
            {
                if (DateValue != null || DateValue != "")
                {
                    IFormatProvider cultureDDMMYYYY = new CultureInfo("fr-Fr", true);
                    IFormatProvider cultureMMDDYYYY = new CultureInfo("en-US", true);
                    DateTime currentDate = DateTime.Now;
                    IFormatProvider culture = cultureDDMMYYYY;
                    DateTime.TryParse(DateValue, culture, DateTimeStyles.NoCurrentDateDefault, out date);
                }
            }
            catch (Exception ex)
            {

            }
            return date;
        }
        public List<InvoiceSummaryInfo> GetInvoiceSummaryByDate(string StartDt,string EndDt,long HospitalID,long ClinicID)
        {
            List<InvoiceSummaryInfo> lstResult = new List<InvoiceSummaryInfo>();
            try
            {
                string spName = "GetInvoiceSummaryByDate";
                var param = new DynamicParameters();
                param.Add("@StartDate", StartDt);
                param.Add("@EndDate", EndDt);
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<InvoiceSummaryInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<InvoiceSummaryInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<InvoiceSumDtl> GetInvoiceTotalSummaryByDate(string StartDt, string EndDt, long HospitalID,long ClinicID)
        {
            List<InvoiceSumDtl> lstResult = new List<InvoiceSumDtl>();
            try
            {
                string spName = "GetInvoiceTotalSummaryByDate";
                var param = new DynamicParameters();
                param.Add("@StartDate", StartDt);
                param.Add("@EndDate", EndDt);
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<InvoiceSumDtl>(spName, param, commandType: CommandType.StoredProcedure).AsList<InvoiceSumDtl>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public List<InvoiceSummaryInfo> GetInvoiceSummaryByInvoiceType(string StartDt, string EndDt, long HospitalID,string InvoiceType,long ClinicID)
        {
            List<InvoiceSummaryInfo> lstResult = new List<InvoiceSummaryInfo>();
            try
            {
                string spName = "GetInvoiceSummaryByInvoiceType";
                var param = new DynamicParameters();
                param.Add("@StartDate", StartDt);
                param.Add("@EndDate", EndDt);
                param.Add("@HospitalID", HospitalID);
                param.Add("@InvoiceGSTType", InvoiceType);
                param.Add("@ClinicID", ClinicID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<InvoiceSummaryInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<InvoiceSummaryInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<InvoiceSumDtl> GetInvoiceTotalSummaryByInvoiceType(string StartDt, string EndDt, long HospitalID, string InvoiceType,long ClinicID)
        {
            List<InvoiceSumDtl> lstResult = new List<InvoiceSumDtl>();
            try
            {
                string spName = "GetInvoiceTotalSummaryByInvoiceType";
                var param = new DynamicParameters();
                param.Add("@StartDate", StartDt);
                param.Add("@EndDate", EndDt);
                param.Add("@HospitalID", HospitalID);
                param.Add("@InvoiceGSTType", InvoiceType);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<InvoiceSumDtl>(spName, param, commandType: CommandType.StoredProcedure).AsList<InvoiceSumDtl>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public List<InvoiceSummaryInfo> GetInvoiceSummaryBySupplier(string StartDt, string EndDt, long HospitalID, string InvoiceType,int Supplier,long ClinicID)
        {
            List<InvoiceSummaryInfo> lstResult = new List<InvoiceSummaryInfo>();
            try
            {
                string spName = "GetInvoiceSummaryBySupplier";
                var param = new DynamicParameters();
                param.Add("@StartDate", StartDt);
                param.Add("@EndDate", EndDt);
                param.Add("@HospitalID", HospitalID);
                param.Add("@InvoiceGSTType", InvoiceType);
                param.Add("@PH_IN_SUPID", Supplier);
                param.Add("@ClinicID", ClinicID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<InvoiceSummaryInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<InvoiceSummaryInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<InvoiceSumDtl> GetInvoiceTotalSummaryBySupplier(string StartDt, string EndDt, long HospitalID, string InvoiceType, int Supplier,long ClinicID)
        {
            List<InvoiceSumDtl> lstResult = new List<InvoiceSumDtl>();
            try
            {
                string spName = "GetInvoiceTotalSummaryBySupplier";
                var param = new DynamicParameters();
                param.Add("@StartDate", StartDt);
                param.Add("@EndDate", EndDt);
                param.Add("@HospitalID", HospitalID);
                param.Add("@InvoiceGSTType", InvoiceType);
                param.Add("@PH_IN_SUPID", Supplier);
                param.Add("@ClinicID", ClinicID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<InvoiceSumDtl>(spName, param, commandType: CommandType.StoredProcedure).AsList<InvoiceSumDtl>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<InvoiceSummaryInfo> GetInvoiceSummaryBySuppInvoice(string InvoiceNum, string GstType, long HospitalID)
        {
            List<InvoiceSummaryInfo> lstResult = new List<InvoiceSummaryInfo>();
            try
            {
                string spName = "GetInvoiceSummaryBySuppInvoice";
                var param = new DynamicParameters();
                param.Add("@PH_IN_SUPP_INVNO", InvoiceNum);
                param.Add("@InvoiceGSTType", GstType);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<InvoiceSummaryInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<InvoiceSummaryInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        //Return Purchase Summary
        public List<RetInvoiceHeaderSummary> GetRetInvoiceSummaryByDate(string StartDt, string EndDt, long HospitalID,long ClinicID)
        {
            List<RetInvoiceHeaderSummary> lstResult = new List<RetInvoiceHeaderSummary>();
            try
            {
                string spName = "GetRetInvoiceSummaryByDate";
                var param = new DynamicParameters();
                param.Add("@StartDate", StartDt);
                param.Add("@EndDate", EndDt);
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<RetInvoiceHeaderSummary>(spName, param, commandType: CommandType.StoredProcedure).AsList<RetInvoiceHeaderSummary>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<ReturnInvoiceSummaryDeatils> GetRetInvoiceTotalSummaryByDate(string StartDt, string EndDt, long HospitalID,long ClinicID)
        {
            List<ReturnInvoiceSummaryDeatils> lstResult = new List<ReturnInvoiceSummaryDeatils>();
            try
            {
                string spName = "GetRetInvoiceTotalSummaryByDate";
                var param = new DynamicParameters();
                param.Add("@StartDate", StartDt);
                param.Add("@EndDate", EndDt);
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<ReturnInvoiceSummaryDeatils>(spName, param, commandType: CommandType.StoredProcedure).AsList<ReturnInvoiceSummaryDeatils>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public List<RetInvoiceHeaderSummary> GetRetInvoiceSummaryByInvoiceType(string StartDt, string EndDt, long HospitalID, string InvoiceType,long ClinicID)
        {
            List<RetInvoiceHeaderSummary> lstResult = new List<RetInvoiceHeaderSummary>();
            try
            {
                string spName = "GetRetInvoiceSummaryByInvoiceType";
                var param = new DynamicParameters();
                param.Add("@StartDate", StartDt);
                param.Add("@EndDate", EndDt);
                param.Add("@HospitalID", HospitalID);
                param.Add("@InvoiceGSTType", InvoiceType);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<RetInvoiceHeaderSummary>(spName, param, commandType: CommandType.StoredProcedure).AsList<RetInvoiceHeaderSummary>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<ReturnInvoiceSummaryDeatils> GetRetInvoiceTotalSummaryByInvoiceType(string StartDt, string EndDt, long HospitalID, string InvoiceType,long ClinicID)
        {
            List<ReturnInvoiceSummaryDeatils> lstResult = new List<ReturnInvoiceSummaryDeatils>();
            try
            {
                string spName = "GetRetInvoiceTotalSummaryByInvoiceType";
                var param = new DynamicParameters();
                param.Add("@StartDate", StartDt);
                param.Add("@EndDate", EndDt);
                param.Add("@HospitalID", HospitalID);
                param.Add("@InvoiceGSTType", InvoiceType);
                param.Add("@ClinicID", ClinicID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<ReturnInvoiceSummaryDeatils>(spName, param, commandType: CommandType.StoredProcedure).AsList<ReturnInvoiceSummaryDeatils>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public List<RetInvoiceHeaderSummary> GetRetInvoiceSummaryByInvoiceBySupplier(string StartDt, string EndDt, long HospitalID, string InvoiceType, int Supplier,long ClinicID)
        {
            List<RetInvoiceHeaderSummary> lstResult = new List<RetInvoiceHeaderSummary>();
            try
            {
                string spName = "GetRetInvoiceSummaryByInvoiceType";
                var param = new DynamicParameters();
                param.Add("@StartDate", StartDt);
                param.Add("@EndDate", EndDt);
                param.Add("@HospitalID", HospitalID);
                param.Add("@InvoiceGSTType", InvoiceType);
                param.Add("@SupplierID", Supplier);
                param.Add("@ClinicID", ClinicID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<RetInvoiceHeaderSummary>(spName, param, commandType: CommandType.StoredProcedure).AsList<RetInvoiceHeaderSummary>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<ReturnInvoiceSummaryDeatils> GetRetInvoiceTotalSummaryBySupplier(string StartDt, string EndDt, long HospitalID, string InvoiceType, int Supplier,long ClinicID)
        {
            List<ReturnInvoiceSummaryDeatils> lstResult = new List<ReturnInvoiceSummaryDeatils>();
            try
            {
                string spName = "GetRetInvoiceTotalSummaryBySupplier";
                var param = new DynamicParameters();
                param.Add("@StartDate", StartDt);
                param.Add("@EndDate", EndDt);
                param.Add("@HospitalID", HospitalID);
                param.Add("@InvoiceGSTType", InvoiceType);
                param.Add("@SupplierID", Supplier);
                param.Add("@ClinicID", ClinicID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<ReturnInvoiceSummaryDeatils>(spName, param, commandType: CommandType.StoredProcedure).AsList<ReturnInvoiceSummaryDeatils>();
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
