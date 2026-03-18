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
using System.Globalization;

namespace PharmacyBizLayer.Repo
{
    public class InvoiceReportRepo : IInvoiceReportRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IHISDBconnection _hISDBconnection;
        private readonly IConfiguration _configuration;
        private readonly IErrorlog _errorlog;
        private readonly IPHDBConnection _IdBConnection;
        public InvoiceReportRepo(IDBConnection dBConnection, IHISDBconnection hISDBconnection, IConfiguration configuration, IErrorlog errorlog , IPHDBConnection pHDBConnection)
        {
            _dBConnection = dBConnection;
            _hISDBconnection = hISDBconnection;
            _configuration = configuration;
            _errorlog = errorlog;
            _IdBConnection = pHDBConnection;
        }

        public List<InvoiceReport> GetInvoiceReportsDeatislByDate(string FromDate, string ToDate, string invoiceVatType, string invoiceType, long HospitalId)
        {
            List<InvoiceReport> lstResult = new List<InvoiceReport>();
            try
            {
                //string DateString = "11/12/2009";
                //IFormatProvider culture = new CultureInfo("en-US", true);
                //DateTime dateVal = DateTime.ParseExact(FromDate, "yyyy-MM-dd", culture);
               
                //string toDate = DateTime.Now.ToString("yyyy-MM-dd");

                //DateTime From = DateTime.Parse(FromDate);
                //string fromDate = From.ToString("yyyy-MM-dd");
                ////DateTime To = DateTime.Parse(ToDate);
                //string toDate = To.ToString("yyyy-MM-dd");
               


                string spName = "GetInvoiceReportDetails";
                var param = new DynamicParameters();
                param.Add("@fromDate", FromDate);
                param.Add("@toDate", ToDate);
                param.Add("@IvoiceVatType", invoiceVatType);
                param.Add("@InvoiceType", invoiceType);
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<InvoiceReport>(spName, param,
                        commandType: CommandType.StoredProcedure).AsList<InvoiceReport>();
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
