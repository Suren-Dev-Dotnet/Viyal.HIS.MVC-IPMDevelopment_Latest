using BizLayer.Interface;
using BizLayer.Utilities;
using Microsoft.AspNetCore.Mvc;
using PharmacyBizLayer.Domain;
using PharmacyBizLayer.Interface;
using System.Data;
using System.Globalization;
//using Syncfusion.JavaScript.DataVisualization.Models;
using System.Text.RegularExpressions;
using System.Xml;

namespace Emr_web.Areas.Pharmacy.Api
{
    [Produces("application/json")]
    [Area("Pharmacy")]
    [Route("api/InvoiceSummary")]
    [ApiController]
    public class InvoiceSummaryApiController : Controller
    {
        private readonly IDBConnection _dBConnection;
        private readonly IErrorlog _errorlog;
        private readonly IInvoiceSummaryRepo _invoiceSummaryRepo;
        private readonly IAccountPostingRepo _accountPostingRepo;
        private IConfiguration _configuration;
        public InvoiceSummaryApiController(IDBConnection dBConnection, IErrorlog errorlog, IInvoiceSummaryRepo invoiceSummaryRepo, IAccountPostingRepo accountPostingRepo, IConfiguration configuration)
        {
            _dBConnection = dBConnection;
            _errorlog = errorlog;
            _invoiceSummaryRepo = invoiceSummaryRepo;
            _accountPostingRepo = accountPostingRepo;
            _configuration = configuration;
        }
        [HttpGet("getAllInvoicebySuppplierID")]
        public JsonResult getAllInvoicebySuppplierID(string StartDate, string EndDate, int SupplierId, string InvoiceType)
        {
            List<InvoiceSummaryHeader> lstResult = new List<InvoiceSummaryHeader>();
            List<InvoiceSummaryDtl> lstResultDtl = new List<InvoiceSummaryDtl>();
            try
            {
                long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _invoiceSummaryRepo.NewInvoiceDetailedReportbySupplierID(StartDate, EndDate, SupplierId, InvoiceType, HospitalId);
                lstResultDtl = _invoiceSummaryRepo.NewSummaryInvoicebySupplierID(StartDate, EndDate, SupplierId, InvoiceType, HospitalId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new { Header = lstResult, Deatils = lstResultDtl });
        }

        [HttpGet("getAllInvoice")]
        public JsonResult getAllInvoice(string fromyear, string toyear, int frommonth, string tomonth)
        {
            List<InvoiceSummaryHeader> lstResult = new List<InvoiceSummaryHeader>();
            List<InvoiceSummaryDtl> lstResultDtl = new List<InvoiceSummaryDtl>();
            try
            {
                int fromyr = Convert.ToInt32(fromyear);
                int toyr = Convert.ToInt32(toyear);
                int frommth = Convert.ToInt32(frommonth);
                int tomth = Convert.ToInt32(tomonth);
                long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                var fromstartDate = new DateTime(fromyr, frommth, 1);
                var fromendDate = fromstartDate.AddMonths(1).AddDays(-1);
                var tostartDate = new DateTime(toyr, tomth, 1);
                var toendDate = tostartDate.AddMonths(1).AddDays(-1);
                //lstResult = _invoiceSummaryRepo.NewInvoiceDetailedReportbySupplierID(StartDate, EndDate, SupplierId, InvoiceType, HospitalId);
                //lstResultDtl = _invoiceSummaryRepo.NewSummaryInvoicebySupplierID(StartDate, EndDate, SupplierId, InvoiceType, HospitalId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new { Header = lstResult, Deatils = lstResultDtl });
        }

        [HttpGet("GetInvoiceSummaryByDate")]
        public JsonResult GetInvoiceSummaryByDate(string? StartDate, string? EndDate, int SupplierId, string? InvoiceType)
        {
            List<InvoiceSummaryInfo> lstResult = new List<InvoiceSummaryInfo>();
            List<InvoiceSumDtl> lstSumary = new List<InvoiceSumDtl>();
            List<RetInvoiceHeaderSummary> lstReturnHeader = new List<RetInvoiceHeaderSummary>();
            List<ReturnInvoiceSummaryDeatils> lstReturnDeatils = new List<ReturnInvoiceSummaryDeatils>();
            long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
            try
            {
                DateTime ExDate = DateTime.Now;
                DateTime StartingDate = GetDataformat(StartDate, ExDate);
                StartDate = StartingDate.ToString("yyyy-MM-dd");
                DateTime EnDate = GetDataformat(EndDate, ExDate);
                EndDate = EnDate.ToString("yyyy-MM-dd");
                string RetStartDate = StartingDate.ToString("yyyy-MM-dd 00:00:00");
                string RetEndDate = EnDate.ToString("yyyy-MM-dd 23:59:59");
                long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                if (string.IsNullOrEmpty(InvoiceType))
                    InvoiceType = "";
                if (!InvoiceType.Equals("Select") && SupplierId > 0)
                {
                    lstResult = _invoiceSummaryRepo.GetInvoiceSummaryBySupplier(StartDate, EndDate, HospitalId, InvoiceType, SupplierId,ClinicID);
                    lstSumary = _invoiceSummaryRepo.GetInvoiceTotalSummaryBySupplier(StartDate, EndDate, HospitalId, InvoiceType, SupplierId,ClinicID);
                    lstReturnHeader = _invoiceSummaryRepo.GetRetInvoiceSummaryByInvoiceBySupplier(RetStartDate, RetEndDate, HospitalId, InvoiceType, SupplierId,ClinicID);
                    lstReturnDeatils = _invoiceSummaryRepo.GetRetInvoiceTotalSummaryBySupplier(RetStartDate, RetEndDate, HospitalId, InvoiceType, SupplierId, ClinicID);
                }
                else if (!InvoiceType.Equals("Select") && InvoiceType != "")
                {
                    lstResult = _invoiceSummaryRepo.GetInvoiceSummaryByInvoiceType(StartDate, EndDate, HospitalId, InvoiceType, ClinicID);
                    lstSumary = _invoiceSummaryRepo.GetInvoiceTotalSummaryByInvoiceType(StartDate, EndDate, HospitalId, InvoiceType, ClinicID);
                    lstReturnHeader = _invoiceSummaryRepo.GetRetInvoiceSummaryByInvoiceType(RetStartDate, RetEndDate, HospitalId, InvoiceType, ClinicID);
                    lstReturnDeatils = _invoiceSummaryRepo.GetRetInvoiceTotalSummaryByInvoiceType(RetStartDate, RetEndDate, HospitalId, InvoiceType,ClinicID);
                }
                else
                {
                    lstResult = _invoiceSummaryRepo.GetInvoiceSummaryByDate(StartDate, EndDate, HospitalId, ClinicID);
                    lstSumary = _invoiceSummaryRepo.GetInvoiceTotalSummaryByDate(StartDate, EndDate, HospitalId, ClinicID);
                    lstReturnHeader = _invoiceSummaryRepo.GetRetInvoiceSummaryByDate(RetStartDate, RetEndDate, HospitalId,ClinicID);
                    lstReturnDeatils = _invoiceSummaryRepo.GetRetInvoiceTotalSummaryByDate(RetStartDate, RetEndDate, HospitalId,ClinicID);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new { Header = lstResult, Summary = lstSumary, RetHeader = lstReturnHeader, RetSummary = lstReturnDeatils });
        }
        [HttpGet("CreateSalesLedger")]
        public long CreateSalesLedger(string InvoiceNum, string GstType)
        {
            long retvalue = 0;
            List<InvoiceSummaryInfo> lstResult = new List<InvoiceSummaryInfo>();
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            try
            {
                string FileName = "";
                lstResult = _invoiceSummaryRepo.GetInvoiceSummaryBySuppInvoice(InvoiceNum, GstType, HospitalId);
                if (GstType == "GST purchase")
                {
                    if (lstResult.Count > 0)
                    {
                        string XMLs = _accountPostingRepo.GetXmlByTempleteName("GST");

                        string Date = lstResult[0].PH_IN_ENTRYDATE;
                        string VocherNumber = lstResult[0].PH_IN_SEQID;
                        string SupplierName = lstResult[0].PH_SupplierName;
                        string GstNo = lstResult[0].PH_Supplier_GSTRegNo;
                        string SupInvoiceNum = lstResult[0].PH_IN_SUPP_INVNO;
                        string ReplaceXMl = XMLs.Replace("SuppDate1", Date.ToString());
                        ReplaceXMl = ReplaceXMl.Replace("SuppDate2", Date.ToString());
                        ReplaceXMl = ReplaceXMl.Replace("EffectiveDate", Date.ToString());
                        ReplaceXMl = ReplaceXMl.Replace("VoucherNumber", VocherNumber.ToString());
                        ReplaceXMl = ReplaceXMl.Replace("Suppliername1", SupplierName.ToString());
                        ReplaceXMl = ReplaceXMl.Replace("Suppliername2", SupplierName.ToString());
                        ReplaceXMl = ReplaceXMl.Replace("Suppliername3", SupplierName.ToString());
                        ReplaceXMl = ReplaceXMl.Replace("Suppliername4", SupplierName.ToString());
                        ReplaceXMl = ReplaceXMl.Replace("RefNum", SupInvoiceNum.ToString());
                        ReplaceXMl = ReplaceXMl.Replace("RefNum1", SupInvoiceNum.ToString());
                        ReplaceXMl = ReplaceXMl.Replace("GSTNum", GstNo.ToString());
                        FileName = "IN-" + Regex.Replace(SupplierName, @"\s+", "") + lstResult[0].PH_IN_ENTRYDATE;
                        decimal Pur18Amt1 = 0;
                        decimal CGST9Amt1 = 0;
                        decimal Pur12Amt1 = 0;
                        decimal CGST6Amt1 = 0;
                        decimal Pur5Amt1 = 0;
                        decimal CGST2Amt1 = 0;
                        decimal Pur0Amt1 = 0;
                        List<InvoiceSummaryInfo> lst18 = lstResult.Where(x => x.GST == 18).ToList();
                        if (lst18 != null)
                        {
                            if (lst18.Count > 0)
                            {
                                Pur18Amt1 = lst18[0].Amount;
                                ReplaceXMl = ReplaceXMl.Replace("Pur18Amt1", "-" + Pur18Amt1.ToString());
                                ReplaceXMl = ReplaceXMl.Replace("Pur18Amt2", "-" + Pur18Amt1.ToString());
                                ReplaceXMl = ReplaceXMl.Replace("Pur18Amt3", "-" + Pur18Amt1.ToString());

                                CGST9Amt1 = lst18[0].CGST;
                                ReplaceXMl = ReplaceXMl.Replace("CGST9Amt1", "-" + CGST9Amt1.ToString());
                                ReplaceXMl = ReplaceXMl.Replace("CGST9Amt2", "-" + CGST9Amt1.ToString());
                                ReplaceXMl = ReplaceXMl.Replace("SGST9Amt1", "-" + CGST9Amt1.ToString());
                                ReplaceXMl = ReplaceXMl.Replace("SGST9Amt2", "-" + CGST9Amt1.ToString());
                            }
                            else
                            {
                                ReplaceXMl = ReplaceXMl.Replace("Pur18Amt1", "-" + "0");
                                ReplaceXMl = ReplaceXMl.Replace("Pur18Amt2", "-" + "0");
                                ReplaceXMl = ReplaceXMl.Replace("Pur18Amt3", "-" + "0");
                                ReplaceXMl = ReplaceXMl.Replace("CGST9Amt1", "-" + "0");
                                ReplaceXMl = ReplaceXMl.Replace("CGST9Amt2", "-" + "0");
                                ReplaceXMl = ReplaceXMl.Replace("SGST9Amt1", "-" + "0");
                                ReplaceXMl = ReplaceXMl.Replace("SGST9Amt2", "-" + "0");
                            }
                        }
                        List<InvoiceSummaryInfo> lst12 = lstResult.Where(x => x.GST == 12).ToList();
                        if (lst12 != null)
                        {
                            if (lst12.Count > 0)
                            {
                                Pur12Amt1 = lst12[0].Amount;
                                ReplaceXMl = ReplaceXMl.Replace("Pur12Amt1", "-" + Pur12Amt1.ToString());
                                ReplaceXMl = ReplaceXMl.Replace("Pur12Amt2", "-" + Pur12Amt1.ToString());
                                ReplaceXMl = ReplaceXMl.Replace("Pur12Amt3", "-" + Pur12Amt1.ToString());

                                CGST6Amt1 = lst12[0].CGST;
                                ReplaceXMl = ReplaceXMl.Replace("CGST6Amt1", "-" + CGST6Amt1.ToString());
                                ReplaceXMl = ReplaceXMl.Replace("CGST6Amt2", "-" + CGST6Amt1.ToString());
                                ReplaceXMl = ReplaceXMl.Replace("SGST6Amt1", "-" + CGST6Amt1.ToString());
                                ReplaceXMl = ReplaceXMl.Replace("SGST6Amt2", "-" + CGST6Amt1.ToString());
                            }
                            else
                            {
                                ReplaceXMl = ReplaceXMl.Replace("Pur12Amt1", "-" + "0");
                                ReplaceXMl = ReplaceXMl.Replace("Pur12Amt2", "-" + "0");
                                ReplaceXMl = ReplaceXMl.Replace("Pur12Amt3", "-" + "0");

                                ReplaceXMl = ReplaceXMl.Replace("CGST6Amt1", "-" + "0");
                                ReplaceXMl = ReplaceXMl.Replace("CGST6Amt2", "-" + "0");
                                ReplaceXMl = ReplaceXMl.Replace("SGST6Amt1", "-" + "0");
                                ReplaceXMl = ReplaceXMl.Replace("SGST6Amt2", "-" + "0");
                            }
                        }
                        List<InvoiceSummaryInfo> lst5 = lstResult.Where(x => x.GST == 5).ToList();
                        if (lst5 != null)
                        {
                            if (lst5.Count > 0)
                            {
                                Pur5Amt1 = lst5[0].Amount;
                                ReplaceXMl = ReplaceXMl.Replace("Pur5Amt1", "-" + Pur5Amt1.ToString());
                                ReplaceXMl = ReplaceXMl.Replace("Pur5Amt2", "-" + Pur5Amt1.ToString());
                                ReplaceXMl = ReplaceXMl.Replace("Pur5Amt3", "-" + Pur5Amt1.ToString());
                                CGST2Amt1 = lst5[0].CGST;
                                ReplaceXMl = ReplaceXMl.Replace("CGST2.5Amt1", "-" + CGST2Amt1.ToString());
                                ReplaceXMl = ReplaceXMl.Replace("CGST2.5Amt2", "-" + CGST2Amt1.ToString());
                                ReplaceXMl = ReplaceXMl.Replace("SGST2.5Amt1", "-" + CGST2Amt1.ToString());
                                ReplaceXMl = ReplaceXMl.Replace("SGST2.5Amt2", "-" + CGST2Amt1.ToString());
                            }
                            else
                            {

                                ReplaceXMl = ReplaceXMl.Replace("Pur5Amt1", "-" + "0");
                                ReplaceXMl = ReplaceXMl.Replace("Pur5Amt2", "-" + "0");
                                ReplaceXMl = ReplaceXMl.Replace("Pur5Amt3", "-" + "0");

                                ReplaceXMl = ReplaceXMl.Replace("CGST2.5Amt1", "-" + "0");
                                ReplaceXMl = ReplaceXMl.Replace("CGST2.5Amt2", "-" + "0");
                                ReplaceXMl = ReplaceXMl.Replace("SGST2.5Amt1", "-" + "0");
                                ReplaceXMl = ReplaceXMl.Replace("SGST2.5Amt2", "-" + "0");
                            }
                        }
                        List<InvoiceSummaryInfo> lst0 = lstResult.Where(x => x.GST == 0).ToList();
                        if (lst0 != null)
                        {
                            if (lst0.Count > 0)
                            {
                                Pur0Amt1 = lst5[0].Amount;
                                ReplaceXMl = ReplaceXMl.Replace("Pur0Amt1", "-" + Pur0Amt1.ToString());
                                ReplaceXMl = ReplaceXMl.Replace("Pur0Amt2", "-" + Pur0Amt1.ToString());
                                ReplaceXMl = ReplaceXMl.Replace("Pur0Amt3", "-" + Pur0Amt1.ToString());
                            }
                            else
                            {
                                ReplaceXMl = ReplaceXMl.Replace("Pur0Amt1", "-" + "0");
                                ReplaceXMl = ReplaceXMl.Replace("Pur0Amt2", "-" + "0");
                                ReplaceXMl = ReplaceXMl.Replace("Pur0Amt3", "-" + "0");
                            }
                        }

                        decimal NetTotalAmount = Pur18Amt1 + CGST9Amt1 + CGST9Amt1 + Pur12Amt1 + CGST6Amt1 + CGST6Amt1
                            + Pur5Amt1 + CGST2Amt1 + CGST2Amt1 + Pur0Amt1;
                        decimal GrandTotalAmt = decimal.Round(NetTotalAmount, 0, MidpointRounding.AwayFromZero);
                        //decimal GrandTotalAmt = lstResult.Sum(x => x.NetAmount);
                        decimal Roundoff = GrandTotalAmt - NetTotalAmount;
                        if (GrandTotalAmt > NetTotalAmount)
                        {
                            Roundoff = GrandTotalAmt - NetTotalAmount;
                            ReplaceXMl = ReplaceXMl.Replace("RoundofACValue1", "-" + Roundoff.ToString());
                            ReplaceXMl = ReplaceXMl.Replace("RoundofACValue2", "-" + Roundoff.ToString());
                        }
                        else
                        {
                            Roundoff = NetTotalAmount - GrandTotalAmt;
                            ReplaceXMl = ReplaceXMl.Replace("RoundofACValue1", Roundoff.ToString());
                            ReplaceXMl = ReplaceXMl.Replace("RoundofACValue2", Roundoff.ToString());
                        }
                        ReplaceXMl = ReplaceXMl.Replace("PurTotalAmount1", GrandTotalAmt.ToString());
                        ReplaceXMl = ReplaceXMl.Replace("PurTotalAmount2", GrandTotalAmt.ToString());

                        XmlDocument xd = new XmlDocument();
                        xd.LoadXml(ReplaceXMl);

                        string Dir = _configuration.GetConnectionString("PharmacyAccountDir");
                        Dir = Dir + FileName + ".xml";
                        xd.Save(Dir);
                    }
                }
                else
                {
                    if (lstResult.Count > 0)
                    {
                        string XMLs = _accountPostingRepo.GetXmlByTempleteName("IGST");


                        string Date = lstResult[0].PH_IN_ENTRYDATE;
                        string VocherNumber = lstResult[0].PH_IN_SEQID;
                        string SupplierName = lstResult[0].PH_SupplierName;
                        string GstNo = lstResult[0].PH_Supplier_GSTRegNo;
                        string SupInvoiceNum = lstResult[0].PH_IN_SUPP_INVNO;
                        string ReplaceXMl = XMLs.Replace("SuppDate1", Date.ToString());
                        ReplaceXMl = ReplaceXMl.Replace("SuppDate2", Date.ToString());
                        ReplaceXMl = ReplaceXMl.Replace("EffectiveDate", Date.ToString());
                        ReplaceXMl = ReplaceXMl.Replace("VoucherNumber", VocherNumber.ToString());
                        ReplaceXMl = ReplaceXMl.Replace("Suppliername1", SupplierName.ToString());
                        ReplaceXMl = ReplaceXMl.Replace("Suppliername2", SupplierName.ToString());
                        ReplaceXMl = ReplaceXMl.Replace("Suppliername3", SupplierName.ToString());
                        ReplaceXMl = ReplaceXMl.Replace("Suppliername4", SupplierName.ToString());
                        ReplaceXMl = ReplaceXMl.Replace("RefNum", SupInvoiceNum.ToString());
                        ReplaceXMl = ReplaceXMl.Replace("RefNum1", SupInvoiceNum.ToString());
                        // ReplaceXMl = ReplaceXMl.Replace("GSTNum", GstNo.ToString());

                        FileName = "IN-" + Regex.Replace(SupplierName, @"\s+", "") + lstResult[0].PH_IN_ENTRYDATE;
                        decimal Pur18Amt1 = 0;
                        decimal CGST18Amt1 = 0;
                        List<InvoiceSummaryInfo> lst18 = lstResult.Where(x => x.GST == 18).ToList();
                        if (lst18 != null)
                        {
                            if (lst18.Count > 0)
                            {
                                Pur18Amt1 = lst18[0].Amount;
                                ReplaceXMl = ReplaceXMl.Replace("Pur18Amt1", "-" + Pur18Amt1.ToString());
                                ReplaceXMl = ReplaceXMl.Replace("Pur18Amt2", "-" + Pur18Amt1.ToString());
                                ReplaceXMl = ReplaceXMl.Replace("Pur18Amt3", "-" + Pur18Amt1.ToString());

                                CGST18Amt1 = lst18[0].IGST;
                                ReplaceXMl = ReplaceXMl.Replace("IGST18Amt1", "-" + CGST18Amt1.ToString());
                                ReplaceXMl = ReplaceXMl.Replace("IGST18Amt2", "-" + CGST18Amt1.ToString());
                            }
                            else
                            {
                                ReplaceXMl = ReplaceXMl.Replace("Pur18Amt1", "-" + "0");
                                ReplaceXMl = ReplaceXMl.Replace("Pur18Amt2", "-" + "0");
                                ReplaceXMl = ReplaceXMl.Replace("Pur18Amt3", "-" + "0");
                                ReplaceXMl = ReplaceXMl.Replace("IGST18Amt1", "-" + "0");
                                ReplaceXMl = ReplaceXMl.Replace("IGST18Amt2", "-" + "0");
                            }
                        }
                        decimal Pur12Amt1 = 0;
                        decimal CGST6Amt1 = 0;
                        List<InvoiceSummaryInfo> lst12 = lstResult.Where(x => x.GST == 12).ToList();
                        if (lst12 != null)
                        {
                            if (lst12.Count > 0)
                            {
                                Pur12Amt1 = lst12[0].Amount;
                                ReplaceXMl = ReplaceXMl.Replace("Pur12Amt1", "-" + Pur12Amt1.ToString());
                                ReplaceXMl = ReplaceXMl.Replace("Pur12Amt2", "-" + Pur12Amt1.ToString());
                                ReplaceXMl = ReplaceXMl.Replace("Pur12Amt3", "-" + Pur12Amt1.ToString());

                                CGST6Amt1 = lst12[0].IGST;
                                ReplaceXMl = ReplaceXMl.Replace("IGST12Amt1", "-" + CGST6Amt1.ToString());
                                ReplaceXMl = ReplaceXMl.Replace("IGST12Amt2", "-" + CGST6Amt1.ToString());
                            }
                            else
                            {
                                ReplaceXMl = ReplaceXMl.Replace("Pur12Amt1", "-" + "0");
                                ReplaceXMl = ReplaceXMl.Replace("Pur12Amt2", "-" + "0");
                                ReplaceXMl = ReplaceXMl.Replace("Pur12Amt3", "-" + "0");
                                ReplaceXMl = ReplaceXMl.Replace("IGST12Amt1", "-" + "0");
                                ReplaceXMl = ReplaceXMl.Replace("IGST12Amt2", "-" + "0");
                            }
                        }
                        decimal Pur5Amt1 = 0;
                        decimal CGST5Amt1 = 0;
                        List<InvoiceSummaryInfo> lst5 = lstResult.Where(x => x.GST == 5).ToList();
                        if (lst5 != null)
                        {
                            if (lst5.Count > 0)
                            {
                                Pur5Amt1 = lst5[0].Amount;
                                ReplaceXMl = ReplaceXMl.Replace("Pur5Amt1", "-" + Pur5Amt1.ToString());
                                ReplaceXMl = ReplaceXMl.Replace("Pur5Amt2", "-" + Pur5Amt1.ToString());
                                ReplaceXMl = ReplaceXMl.Replace("Pur5Amt3", "-" + Pur5Amt1.ToString());

                                CGST5Amt1 = lst5[0].IGST;
                                ReplaceXMl = ReplaceXMl.Replace("IGST5Amt1", "-" + CGST5Amt1.ToString());
                                ReplaceXMl = ReplaceXMl.Replace("IGST5Amt2", "-" + CGST5Amt1.ToString());
                            }
                            else
                            {
                                ReplaceXMl = ReplaceXMl.Replace("Pur5Amt1", "-" + "0");
                                ReplaceXMl = ReplaceXMl.Replace("Pur5Amt1", "-" + "0");
                                ReplaceXMl = ReplaceXMl.Replace("Pur5Amt1", "-" + "0");
                                ReplaceXMl = ReplaceXMl.Replace("IGST5Amt1", "-" + "0");
                                ReplaceXMl = ReplaceXMl.Replace("IGST5Amt2", "-" + "0");
                            }
                        }
                        decimal Pur0Amt1 = 0;
                        List<InvoiceSummaryInfo> lst0 = lstResult.Where(x => x.GST == 0).ToList();
                        if (lst0 != null)
                        {
                            if (lst0.Count > 0)
                            {
                                Pur5Amt1 = lst0[0].Amount;
                                ReplaceXMl = ReplaceXMl.Replace("Pur0Amt1", "-" + Pur0Amt1.ToString());
                                ReplaceXMl = ReplaceXMl.Replace("Pur0Amt2", "-" + Pur0Amt1.ToString());
                                ReplaceXMl = ReplaceXMl.Replace("Pur0Amt3", "-" + Pur0Amt1.ToString());
                            }
                            else
                            {
                                ReplaceXMl = ReplaceXMl.Replace("Pur0Amt1", "-" + "0");
                                ReplaceXMl = ReplaceXMl.Replace("Pur0Amt2", "-" + "0");
                                ReplaceXMl = ReplaceXMl.Replace("Pur0Amt3", "-" + "0");
                            }
                        }
                        decimal NetTotalAmount = Pur12Amt1 + CGST6Amt1 + Pur18Amt1 + CGST18Amt1 + Pur5Amt1 + CGST5Amt1 + Pur0Amt1;

                        decimal GrandTotalAmt = decimal.Round(NetTotalAmount, 0, MidpointRounding.AwayFromZero);
                        //decimal GrandTotalAmt = lstResult.Sum(x => x.NetAmount);
                        decimal Roundoff = GrandTotalAmt - NetTotalAmount;
                        if (GrandTotalAmt > NetTotalAmount)
                        {
                            Roundoff = GrandTotalAmt - NetTotalAmount;
                            ReplaceXMl = ReplaceXMl.Replace("RoundofACValue1", "-" + Roundoff.ToString());
                            ReplaceXMl = ReplaceXMl.Replace("RoundofACValue2", "-" + Roundoff.ToString());
                        }
                        else
                        {
                            Roundoff = NetTotalAmount - GrandTotalAmt;
                            ReplaceXMl = ReplaceXMl.Replace("RoundofACValue1", Roundoff.ToString());
                            ReplaceXMl = ReplaceXMl.Replace("RoundofACValue2", Roundoff.ToString());
                        }
                        ReplaceXMl = ReplaceXMl.Replace("PurTotalAmount1", GrandTotalAmt.ToString());
                        ReplaceXMl = ReplaceXMl.Replace("PurTotalAmount2", GrandTotalAmt.ToString());

                        XmlDocument xd = new XmlDocument();
                        xd.LoadXml(ReplaceXMl);

                        string Dir = _configuration.GetConnectionString("PharmacyAccountDir");
                        Dir = Dir + FileName + ".xml";
                        xd.Save(Dir);
                    }
                }

            }
            catch (Exception ex)
            {
                retvalue = 0;
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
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

    }
}
