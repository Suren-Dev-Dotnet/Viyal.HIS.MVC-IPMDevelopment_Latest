using BizLayer.Interface;
using BizLayer.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PharmacyBizLayer.Domain;
using PharmacyBizLayer.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Globalization;
using System.Data;
using System.Xml;
using Microsoft.Extensions.Configuration;
using Emr_web.Common;
using System.Security.Cryptography;
using System.Text;

namespace Emr_web.Areas.Pharmacy.Api
{
    [Produces("application/json")]
    [Area("Pharmacy")]
    [Route("api/[controller]")]
    [ApiController]
    public class SalesTaxApiController : Controller
    {
        private readonly IDBConnection _dBConnection;
        private readonly IErrorlog _errorlog;
        private readonly ISalesTaxRepo _salesTaxRepo;
        private IConfiguration _configuration;
        private readonly IAccountPostingRepo _accountPostingRepo;
        public SalesTaxApiController(IDBConnection dBConnection, IErrorlog errorlog, ISalesTaxRepo salesTaxRepo, IConfiguration configuration, IAccountPostingRepo accountPostingRepo)
        {
            _dBConnection = dBConnection;
            _errorlog = errorlog;
            _salesTaxRepo= salesTaxRepo;
            _configuration = configuration;
            _accountPostingRepo = accountPostingRepo;
        }
        [HttpGet("GetSalesTax")]
        public string GetSalesTax(string StartDate, string EndDate)
        {
            DataSet dsResult = new DataSet();
            try
            {
                DateTime dtFrom = DateTime.Now;
                StartDate = CommonSetting.getDataformat(StartDate, dtFrom).ToString("yyyy-MM-dd 00:00:00");
                DateTime dtTodate = DateTime.Now;
                EndDate = CommonSetting.getDataformat(EndDate, dtTodate).ToString("yyyy-MM-dd 23:59:59");
                long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                DataTable dtResult = _salesTaxRepo.getDatewiseCollectedAmountSalesTax(StartDate, EndDate, HospitalId);
                if (dtResult.Rows.Count > 0)
                {
                    dtResult.Columns[0].ReadOnly = false;
                    dtResult.Columns[1].ReadOnly = false;
                    dtResult.Columns[2].ReadOnly = false;

                    for (int count = 0; count < dtResult.Rows.Count; count++)
                    {
                        string FromDate = CommonSetting.getDataformat(dtResult.Rows[count]["Date"].ToString(), dtFrom).ToString("yyyy-MM-dd 00:00:00");
                        string ToDate = CommonSetting.getDataformat(dtResult.Rows[count]["Date"].ToString(), dtFrom).ToString("yyyy-MM-dd 23:59:59");
                        DataTable dtReturn = _salesTaxRepo.getReturnAmountSalesTax(FromDate, ToDate, HospitalId);
                        if (dtReturn.Rows.Count > 0)
                        {
                            decimal Amount = Convert.ToDecimal(dtResult.Rows[count]["Amount"]) - Convert.ToDecimal(dtReturn.Rows[dtReturn.Rows.Count - 1]["Amt"]);
                            decimal Tax = Convert.ToDecimal(dtResult.Rows[count]["Tax"]) - Convert.ToDecimal(dtReturn.Rows[dtReturn.Rows.Count - 1]["Tax"]);
                            DataRow[] foundedRow = dtResult.Select("Date LIKE '%" + dtResult.Rows[count]["Date"].ToString() + "%'");
                            if (foundedRow.Length > 0)
                            {
                                foundedRow[0]["Amount"] = Amount;
                                foundedRow[0]["Tax"] = Tax;
                            }
                        }
                    }
                }
                DataTable dtCollect = _salesTaxRepo.getGroupofCollectAmount(StartDate, EndDate, HospitalId);
                if (dtCollect.Rows.Count > 0)
                {
                    dtCollect.Columns[0].ReadOnly = false;
                    dtCollect.Columns[1].ReadOnly = false;
                    dtCollect.Columns[2].ReadOnly = false;
                    dtCollect.Columns[3].ReadOnly = false;
                    dtCollect.Columns[4].ReadOnly = false;

                   DataTable dtReturnCollect = _salesTaxRepo.getGroupofReturnCollectAmount(StartDate, EndDate, HospitalId);
                    if (dtReturnCollect.Rows.Count > 0)
                    {
                        for (int count = 0; count < dtCollect.Rows.Count; count++)
                        {
                            decimal TaxPercetage = Convert.ToDecimal(dtCollect.Rows[count]["PH_CSHDTL_DRUG_TAXPERCENT"]);
                            string Cat = dtCollect.Rows[count]["Cat"].ToString();
                            DataRow[] foundrow = dtReturnCollect.Select("PH_RETDTL_DRUG_TAXPERCENT=" + TaxPercetage + " AND Cat='" + Cat + "'");
                            if (foundrow.Length > 0)
                            {
                                decimal Amount = Convert.ToDecimal(dtCollect.Rows[count]["Amount"]) - Convert.ToDecimal(foundrow[0]["Amount"]);
                                decimal Tax = Convert.ToDecimal(dtCollect.Rows[count]["Tax"]) - Convert.ToDecimal(foundrow[0]["Tax"]);
                                DataRow[] rowFound = dtCollect.Select("PH_CSHDTL_DRUG_TAXPERCENT=" + TaxPercetage + " And Cat='" + Cat + "'");
                                if (rowFound.Length > 0)
                                {
                                    rowFound[0]["Amount"] = Amount;
                                    rowFound[0]["Tax"] = Tax;
                                }
                            }
                        }
                    }
                }
                decimal TotalAmount = dtResult.AsEnumerable().Sum(x => x.Field<decimal>("Amount"));
                decimal TotalTax = dtResult.AsEnumerable().Sum(x => x.Field<decimal>("Tax"));
                decimal SGST = TotalTax / 2;
                decimal CGST = TotalTax / 2;
                dtResult.Rows.Add("SGST", 0, SGST);
                dtResult.Rows.Add("CGST", 0, CGST);
                dtResult.Rows.Add("Total", TotalAmount, TotalTax);

                decimal GroupTotalAmount = dtCollect.AsEnumerable().Sum(x => x.Field<decimal>("Amount"));
                decimal GroupTotalTax = dtCollect.AsEnumerable().Sum(x => x.Field<decimal>("Tax"));
                dtCollect.Rows.Add("Tot", "Total", 0, GroupTotalAmount, GroupTotalTax);

                dsResult.Tables.Add(dtResult);
                dsResult.Tables[0].TableName = "Sales";
                dsResult.Tables.Add(dtCollect);
                dsResult.Tables[1].TableName = "Group";
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return dsResult.GetXml();
        }
        [HttpGet("GetSalesTaxByDate")]
        public JsonResult GetSalesTaxByDate(string StartDate, string EndDate)
        {
            List<SalesTaxInfo> lstResult = new List<SalesTaxInfo>();
            List<SalesTaxInfo> lstReturn = new List<SalesTaxInfo>();
            List<SalesTaxInfo> lstSalesTax = new List<SalesTaxInfo>();
            try
            {
                DateTime ExDate = DateTime.Now;
                DateTime StartingDate = GetDataformat(StartDate, ExDate);
                StartDate = StartingDate.ToString("yyyy-MM-dd 00:00:00");
                DateTime EnDate = GetDataformat(EndDate, ExDate);
                EndDate = EnDate.ToString("yyyy-MM-dd 23:59:59");
                long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                
                lstSalesTax = _salesTaxRepo.GetNewSalesTaxByConsolidate(StartDate, EndDate, HospitalId);               
                lstResult = _salesTaxRepo.GetNewSalesTaxByDate(StartDate, EndDate, HospitalId);
                //lstSalesTax = _salesTaxRepo.GetSalesTaxByConsolidate(StartDate, EndDate, HospitalId);
                //lstResult = _salesTaxRepo.GetSalesTaxByDate(StartDate, EndDate, HospitalId);
                //lstReturn = _salesTaxRepo.GetReturnSalesTaxByDate(StartDate, EndDate, HospitalId);
                //if (lstReturn.Count > 0)
                //{
                //    for (int count = 0; count < lstReturn.Count; count++)
                //    {
                //        decimal GST = lstReturn[count].GST;
                //        decimal Amount = lstReturn[count].Amount;
                //        decimal CGST = lstReturn[count].CGST;
                //        decimal SGST = lstReturn[count].SGST;
                //        decimal NetAmount = lstReturn[count].NetAmount;
                //        foreach (var SalesTax in lstResult.Where(c => c.GST == GST))
                //        {
                //            SalesTax.Amount = SalesTax.Amount - Amount;
                //            SalesTax.CGST = SalesTax.CGST - CGST;
                //            SalesTax.SGST = SalesTax.SGST - SGST;
                //            SalesTax.NetAmount = SalesTax.NetAmount - NetAmount;
                //        }
                //    }
                //}
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new { Header = lstResult, Return = lstReturn, SalesTax = lstSalesTax });
        }
        [HttpGet("GetSalesTaxByHSNCode")]
        public JsonResult GetSalesTaxByHSNCode(string StartDate, string EndDate , string StoreName)
        {
            List<HsnCodeReportInfo> lstResult = new List<HsnCodeReportInfo>();
            List<HsnCodeReportInfo> lstSalesRetrunResult = new List<HsnCodeReportInfo>();
            try
            {
                DateTime ExDate = DateTime.Now;
                DateTime StartingDate = GetDataformat(StartDate, ExDate);
                StartDate = StartingDate.ToString("yyyy-MM-dd 00:00:00");
                DateTime EnDate = GetDataformat(EndDate, ExDate);
                EndDate = EnDate.ToString("yyyy-MM-dd 23:59:59");
                long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _salesTaxRepo.GetSalesTaxByHSNCode(StartDate, EndDate, HospitalId, StoreName);
                lstSalesRetrunResult = _salesTaxRepo.GetRetrunSalesByHsnCode(StartDate, EndDate, HospitalId ,StoreName);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new { Return = lstSalesRetrunResult, SalesTax = lstResult });
        }
        [HttpGet("GetSalesTaxXmlImport")]
        public JsonResult GetSalesTaxXmlImport(string StartDate, string EndDate)
        {
            List<SalesTaxImportInfo> lstResult = new List<SalesTaxImportInfo>();
            List<SalesTaxImportInfo> lstSalesRetrunResult = new List<SalesTaxImportInfo>();
            try
            {
                DateTime ExDate = DateTime.Now;
                DateTime StartingDate = GetDataformat(StartDate, ExDate);
                StartDate = StartingDate.ToString("yyyy-MM-dd 00:00:00");
                DateTime EnDate = GetDataformat(EndDate, ExDate);
                EndDate = EnDate.ToString("yyyy-MM-dd 23:59:59");
                long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _salesTaxRepo.GetSalesTaxXmlImport(StartDate, EndDate, HospitalId);
                lstSalesRetrunResult = _salesTaxRepo.GetRetrunSalesTaxXmlImport(StartDate, EndDate, HospitalId);
                if (lstSalesRetrunResult.Count > 0)
                {
                    List<SalesTaxImportInfo> lst0 = lstSalesRetrunResult.Where(x => x.TaxPre == 0).ToList();
                    if (lst0.Count > 0)
                    {
                        decimal RetAmt = lst0[0].Amount;
                        decimal RetTax = lst0[0].TaxAmount;
                        lst0= lstResult.Where(x => x.TaxPre == 0).ToList();
                        if (lst0.Count > 0)
                        {
                            decimal SaleAmt = lst0[0].Amount-RetAmt;
                            decimal SaleTaxAmt = lst0[0].TaxAmount - RetTax;
                            lstResult.Where(w => w.TaxPre == 0).ToList().ForEach(i => i.Amount = SaleAmt);
                            lstResult.Where(w => w.TaxPre == 0).ToList().ForEach(i => i.TaxAmount = SaleTaxAmt);
                        }
                    }
                    List<SalesTaxImportInfo> lst5 = lstSalesRetrunResult.Where(x => x.TaxPre == 5).ToList();
                    if (lst5.Count > 0)
                    {
                        decimal RetAmt = lst5[0].Amount;
                        decimal RetTax = lst5[0].TaxAmount;
                        lst5 = lstResult.Where(x => x.TaxPre == 5).ToList();
                        if (lst5.Count > 0)
                        {
                            decimal SaleAmt = lst5[0].Amount - RetAmt;
                            decimal SaleTaxAmt = lst5[0].TaxAmount - RetTax;
                            lstResult.Where(w => w.TaxPre == 5).ToList().ForEach(i => i.Amount = SaleAmt);
                            lstResult.Where(w => w.TaxPre == 5).ToList().ForEach(i => i.TaxAmount = SaleTaxAmt);
                        }
                    }
                    List<SalesTaxImportInfo> lst12 = lstSalesRetrunResult.Where(x => x.TaxPre == 12).ToList();
                    if (lst12.Count > 0)
                    {
                        decimal RetAmt = lst12[0].Amount;
                        decimal RetTax = lst12[0].TaxAmount;
                        lst12 = lstResult.Where(x => x.TaxPre == 12).ToList();
                        if (lst12.Count > 0)
                        {
                            decimal SaleAmt = lst12[0].Amount - RetAmt;
                            decimal SaleTaxAmt = lst12[0].TaxAmount - RetTax;
                            lstResult.Where(w => w.TaxPre == 12).ToList().ForEach(i => i.Amount = SaleAmt);
                            lstResult.Where(w => w.TaxPre == 12).ToList().ForEach(i => i.TaxAmount = SaleTaxAmt);
                        }
                    }
                    List<SalesTaxImportInfo> lst18 = lstSalesRetrunResult.Where(x => x.TaxPre == 18).ToList();
                    if (lst18.Count > 0)
                    {
                        decimal RetAmt = lst18[0].Amount;
                        decimal RetTax = lst18[0].TaxAmount;
                        lst18 = lstResult.Where(x => x.TaxPre == 18).ToList();
                        if (lst18.Count > 0)
                        {
                            decimal SaleAmt = lst18[0].Amount - RetAmt;
                            decimal SaleTaxAmt = lst18[0].TaxAmount - RetTax;
                            lstResult.Where(w => w.TaxPre == 18).ToList().ForEach(i => i.Amount = SaleAmt);
                            lstResult.Where(w => w.TaxPre == 18).ToList().ForEach(i => i.TaxAmount = SaleTaxAmt);
                        }
                    }

                    string RemoteID = Guid.NewGuid().ToString();
                    string RandomNum1 = GetUniqueKeyOriginal_BIASED(8);
                    string RandomNum2 = GetUniqueKeyOriginal_BIASED(8);

                    string VCHKEY =RemoteID+"-"+RandomNum1 + ":" + RandomNum2;
                    string Vouchernumber = MasterOriginal_BIASED(2);
                    string alterid = MasterOriginal_BIASED(4);
                    string MasterID = MasterOriginal_BIASED(4);
                    string VoucherKey = MasterOriginal_BIASED(2);

                    string XMLs = _accountPostingRepo.GetXmlByTempleteName("Sales");
                    string FileName = "";
                    FileName = "PH-" + lstResult[0].TransDate;
                   
                    string Date = lstResult[0].TransDate;
                    string ReplaceXMl = XMLs.Replace("Date", Date.ToString());
                    ReplaceXMl = ReplaceXMl.Replace("Effective", Date.ToString());
                    ReplaceXMl = ReplaceXMl.Replace("RV0l1", RemoteID);
                    ReplaceXMl = ReplaceXMl.Replace("VKey", VCHKEY);
                    ReplaceXMl = ReplaceXMl.Replace("VNumber", Vouchernumber);
                    ReplaceXMl = ReplaceXMl.Replace("Avalue", alterid);
                    ReplaceXMl = ReplaceXMl.Replace("Mvalue", MasterID);
                    ReplaceXMl = ReplaceXMl.Replace("VocKey", VoucherKey);


                    lst0 = lstResult.Where(x => x.TaxPre == 0).ToList();
                    decimal ExemptedAmt1 = 0;
                    if (lst0.Count > 0)
                    {
                        ExemptedAmt1 = lst0[0].Amount;
                        ReplaceXMl = ReplaceXMl.Replace("ExemptedAmt1", ExemptedAmt1.ToString());
                        ReplaceXMl = ReplaceXMl.Replace("ExemptedAmt2", ExemptedAmt1.ToString());
                    }
                    else
                    {
                        ReplaceXMl = ReplaceXMl.Replace("ExemptedAmt1", "0");
                        ReplaceXMl = ReplaceXMl.Replace("ExemptedAmt2", "0");
                    }

                    lst5 = lstResult.Where(x => x.TaxPre == 5).ToList();
                    decimal Sale5Amt1 = 0;
                    decimal Sale2CGST1 = 0;
                    if (lst5.Count > 0)
                    {
                        Sale5Amt1 = lst5[0].Amount;
                        ReplaceXMl = ReplaceXMl.Replace("Sale5Amt1", Sale5Amt1.ToString());
                        ReplaceXMl = ReplaceXMl.Replace("Sale5Amt2", Sale5Amt1.ToString());
                        Sale2CGST1 = decimal.Round(lst5[0].TaxAmount/2,2,MidpointRounding.AwayFromZero);
                        ReplaceXMl = ReplaceXMl.Replace("Sale2CGST1", Sale2CGST1.ToString());
                        ReplaceXMl = ReplaceXMl.Replace("Sale2CGST2", Sale2CGST1.ToString());
                        ReplaceXMl = ReplaceXMl.Replace("Sale2SGST1", Sale2CGST1.ToString());
                        ReplaceXMl = ReplaceXMl.Replace("Sale2SGST2", Sale2CGST1.ToString());
                    }
                    else
                    {
                        ReplaceXMl = ReplaceXMl.Replace("Sale5Amt1", "0");
                        ReplaceXMl = ReplaceXMl.Replace("Sale5Amt2", "0");
                       
                        ReplaceXMl = ReplaceXMl.Replace("Sale2CGST1", "0");
                        ReplaceXMl = ReplaceXMl.Replace("Sale2CGST2", "0");
                        ReplaceXMl = ReplaceXMl.Replace("Sale2SGST1", "0");
                        ReplaceXMl = ReplaceXMl.Replace("Sale2SGST2", "0");

                    }
                   
                    decimal Sale12Amt1 = 0;
                    decimal Sale6CGST1 = 0;
                    lst12 = lstResult.Where(x => x.TaxPre == 12).ToList();
                    if (lst12.Count > 0)
                    {
                        Sale12Amt1 = lst12[0].Amount;
                        ReplaceXMl = ReplaceXMl.Replace("Sale12Amt1", Sale12Amt1.ToString());
                        ReplaceXMl = ReplaceXMl.Replace("Sale12Amt2", Sale12Amt1.ToString());
                        Sale6CGST1 = decimal.Round(lst12[0].TaxAmount / 2,2,MidpointRounding.AwayFromZero);
                        ReplaceXMl = ReplaceXMl.Replace("Sale6CGST1", Sale6CGST1.ToString());
                        ReplaceXMl = ReplaceXMl.Replace("Sale6CGST2", Sale6CGST1.ToString());
                        ReplaceXMl = ReplaceXMl.Replace("Sale6SGST1", Sale6CGST1.ToString());
                        ReplaceXMl = ReplaceXMl.Replace("Sale6SGST2", Sale6CGST1.ToString());
                    }
                    else
                    {
                        ReplaceXMl = ReplaceXMl.Replace("Sale12Amt1", Sale12Amt1.ToString());
                        ReplaceXMl = ReplaceXMl.Replace("Sale12Amt2", Sale12Amt1.ToString());

                        ReplaceXMl = ReplaceXMl.Replace("Sale6CGST1", Sale6CGST1.ToString());
                        ReplaceXMl = ReplaceXMl.Replace("Sale6CGST2", Sale6CGST1.ToString());
                        ReplaceXMl = ReplaceXMl.Replace("Sale6SGST1", Sale6CGST1.ToString());
                        ReplaceXMl = ReplaceXMl.Replace("Sale6SGST2", Sale6CGST1.ToString());

                    }

                    decimal Sale18Amt1 = 0;
                    decimal Sale9CGST1 = 0;
                    lst18 = lstResult.Where(x => x.TaxPre == 18).ToList();
                    if (lst18.Count > 0)
                    {
                        Sale18Amt1 = lst18[0].Amount;
                        ReplaceXMl = ReplaceXMl.Replace("Sale18Amt1", Sale18Amt1.ToString());
                        ReplaceXMl = ReplaceXMl.Replace("Sale18Amt2", Sale18Amt1.ToString());
                        Sale9CGST1 = decimal.Round(lst18[0].TaxAmount / 2,2,MidpointRounding.AwayFromZero);
                        ReplaceXMl = ReplaceXMl.Replace("Sale9CGST1", Sale9CGST1.ToString());
                        ReplaceXMl = ReplaceXMl.Replace("Sale9CGST2", Sale9CGST1.ToString());
                        ReplaceXMl = ReplaceXMl.Replace("Sale9SGST1", Sale9CGST1.ToString());
                        ReplaceXMl = ReplaceXMl.Replace("Sale9SGST2", Sale9CGST1.ToString());
                    }
                    else
                    {
                        ReplaceXMl = ReplaceXMl.Replace("Sale18Amt1", "0");
                        ReplaceXMl = ReplaceXMl.Replace("Sale18Amt2", "0");

                        ReplaceXMl = ReplaceXMl.Replace("Sale9CGST1", "0");
                        ReplaceXMl = ReplaceXMl.Replace("Sale9CGST2", "0");
                        ReplaceXMl = ReplaceXMl.Replace("Sale9SGST1", "0");
                        ReplaceXMl = ReplaceXMl.Replace("Sale9SGST2", "0");

                    }
                    decimal NetTotalAmount = ExemptedAmt1 + Sale5Amt1 + Sale2CGST1 + Sale2CGST1 + Sale12Amt1 + Sale6CGST1 + Sale6CGST1
                           + Sale18Amt1 + Sale9CGST1 + Sale9CGST1;
                    decimal GrandTotalAmt = decimal.Round(NetTotalAmount, 0, MidpointRounding.AwayFromZero);
                    decimal Roundoff = GrandTotalAmt - NetTotalAmount;
                    if (GrandTotalAmt > NetTotalAmount)
                    {
                        Roundoff = GrandTotalAmt - NetTotalAmount;
                        ReplaceXMl = ReplaceXMl.Replace("RoundOff1", Roundoff.ToString());
                        ReplaceXMl = ReplaceXMl.Replace("RoundOff2", Roundoff.ToString());
                    }
                    else
                    {
                        Roundoff = NetTotalAmount - GrandTotalAmt;
                        ReplaceXMl = ReplaceXMl.Replace("RoundOff1", "-" + Roundoff.ToString());
                        ReplaceXMl = ReplaceXMl.Replace("RoundOff2", "-" + Roundoff.ToString());
                    }
                    ReplaceXMl = ReplaceXMl.Replace("CashAmt1", "-" + GrandTotalAmt.ToString());
                    ReplaceXMl = ReplaceXMl.Replace("CashAmt2", "-" + GrandTotalAmt.ToString());

                    XmlDocument xd = new XmlDocument();
                    xd.LoadXml(ReplaceXMl);

                    string Dir = _configuration.GetConnectionString("PharmacyAccountDir");
                    Dir = Dir + FileName + ".xml";
                    xd.Save(Dir);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new { Return = lstSalesRetrunResult, SalesTax = lstResult });
        }
        public static DateTime GetDataformat(string DateValue, DateTime date)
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
        public static string GetUniqueKeyOriginal_BIASED(int size)
        {
            char[] chars =
                "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890".ToCharArray();
            byte[] data = new byte[size];
            using (RNGCryptoServiceProvider crypto = new RNGCryptoServiceProvider())
            {
                crypto.GetBytes(data);
            }
            StringBuilder result = new StringBuilder(size);
            foreach (byte b in data)
            {
                result.Append(chars[b % (chars.Length)]);
            }
            return result.ToString();
        }
        public static string MasterOriginal_BIASED(int size)
        {
            char[] chars =
                "1234567890".ToCharArray();
            byte[] data = new byte[size];
            using (RNGCryptoServiceProvider crypto = new RNGCryptoServiceProvider())
            {
                crypto.GetBytes(data);
            }
            StringBuilder result = new StringBuilder(size);
            foreach (byte b in data)
            {
                result.Append(chars[b % (chars.Length)]);
            }
            return result.ToString();
        }
    }
}
