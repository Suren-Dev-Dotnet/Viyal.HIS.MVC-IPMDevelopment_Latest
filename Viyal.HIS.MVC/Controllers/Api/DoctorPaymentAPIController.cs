using BizLayer.Domain;
using BizLayer.Interface;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Text;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Emr_web.Controllers.Api
{
    [Route("api/DoctorPaymentAPI")]
    [ApiController]
    public class DoctorPaymentAPIController : Controller
    {
        private readonly IErrorlog _errorlog;
        private readonly IPatientRepo _patientRepo;
        private readonly IDoctorPaymentRepo _doctorPaymentRepo;
        private readonly IHospitalRepo _hospitalRepo;
        public DoctorPaymentAPIController(IErrorlog errorlog, IPatientRepo patientRepo, IDoctorPaymentRepo doctorPaymentRepo, IHospitalRepo hospitalRepo)
        {
            _errorlog = errorlog;
            _patientRepo = patientRepo;
            _doctorPaymentRepo = doctorPaymentRepo;
            _hospitalRepo = hospitalRepo;
        }
        [HttpGet("GetDoctorList")]
        public JsonResult GetDoctorList()
        {
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<DoctorMaster> lstDoctor = new List<DoctorMaster>();
            try
            {
                lstDoctor = _patientRepo.GetDoctorByHospitalID(HospitalId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new { Doctor = lstDoctor });
        }

        [HttpGet("GetPerforamingDoctorFromdate")]
        public JsonResult GetPerforamingDoctorFromdate(int PerfomaingDr, string Types)
        {
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            string Fromdate = "";
            try
            {
                Fromdate = _doctorPaymentRepo.GetPerforamingDoctorFromdate(HospitalId, PerfomaingDr, Types);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new {Fromdate});
        }

        [HttpGet("GetPerforamingDoctorAmt")]
        public JsonResult GetPerforamingDoctorAmt(string FromDate, string ToDate, int PerfomaingDr,string Types)
        {
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<DoctorAmtInfo> lstDoctor = new List<DoctorAmtInfo>();
            List<DoctorAmtInfo> lstRefDoctor = new List<DoctorAmtInfo>();
            DateTime ExDate = DateTime.Now;
            DateTime StDate = GetDataformat(FromDate, ExDate);
            FromDate = StDate.ToString("yyyy-MM-dd 00:00:00");
            StDate = GetDataformat(ToDate, ExDate);
            ToDate = StDate.ToString("yyyy-MM-dd 23:59:59");
            try
            {
                if (Types == "All")
                {
                    lstDoctor = _doctorPaymentRepo.GetAllDoctorAmt(FromDate, ToDate, HospitalId, PerfomaingDr);
                }
                else if (Types == "OP")
                {
                    lstDoctor = _doctorPaymentRepo.GetRefDoctorAmt(FromDate, ToDate, HospitalId, PerfomaingDr);
                }
                else if(Types == "IP")
                {
                    lstDoctor = _doctorPaymentRepo.GetPerforamingDoctorAmt(FromDate, ToDate, HospitalId, PerfomaingDr);
                }
                else { 

                }              
                //if (lstRefDoctor.Count > 0)
                //{                    
                //    lstDoctor.AddRange(lstRefDoctor);
                //}                      
                //lstDoctor = lstDoctor.OrderBy(X => X.BillDate).ToList();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new { Doctor = lstDoctor });
        }
        [HttpPost("SaveDoctorPayment")]
        public JsonResult SaveDoctorPayment([FromBody] DoctorPaymentInfo doctorPaymentInfo)
        {
            string Result = "";
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            if (doctorPaymentInfo.doctorAmtInfos.Length > 0)
            {

                DateTime ExDate = DateTime.Now;
                DateTime StDate = GetDataformat(doctorPaymentInfo.FromDate, ExDate);
                doctorPaymentInfo.FromDate = StDate.ToString("yyyy-MM-dd 00:00:00");
                doctorPaymentInfo.EndDate = GetDataformat(doctorPaymentInfo.EndDate, ExDate).ToString("yyyy-MM-dd 00:00:00");
                doctorPaymentInfo.PaymentDate = GetDataformat(doctorPaymentInfo.PaymentDate, ExDate).ToString("yyyy-MM-dd 00:00:00");
                DoctorPaymentHeadr doctorPaymentHeadr = new DoctorPaymentHeadr()
                {
                    DoctorId = doctorPaymentInfo.DoctorId,
                    FromDate = doctorPaymentInfo.FromDate,
                    EndDate = doctorPaymentInfo.EndDate,
                    DrTotalAmt = doctorPaymentInfo.DrTotalAmt,
                    WriteOff = doctorPaymentInfo.WriteOff,
                    TDSPre = doctorPaymentInfo.TDSPre,
                    TDSAmt = doctorPaymentInfo.TDSAmt,
                    NetTotalAmt = doctorPaymentInfo.NetTotalAmt,
                    DrPaidAmt = doctorPaymentInfo.DrPaidAmt,
                    PaymentMode = doctorPaymentInfo.PaymentMode,
                    PaymentRef = doctorPaymentInfo.PaymentRef,
                    PaymentDate = doctorPaymentInfo.PaymentDate,
                    CreatedDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    CreatedUser = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                    HospitalID = HospitalId
                };
                bool IsSuccess = _doctorPaymentRepo.CreateNewDocPaymentHdr(doctorPaymentHeadr);
                if (IsSuccess)
                {
                    for (int Count = 0; Count < doctorPaymentInfo.doctorAmtInfos.Length; Count++)
                    {
                        DoctorPaymentDtl doctorPaymentDtl = new DoctorPaymentDtl()
                        {
                            PaymentHdrId = doctorPaymentHeadr.SeqId,
                            PatientID = doctorPaymentInfo.doctorAmtInfos[Count].PatientID,
                            Name = doctorPaymentInfo.doctorAmtInfos[Count].FirstName,
                            BillNo = doctorPaymentInfo.doctorAmtInfos[Count].PatOrderID,
                            BillDate = GetDataformat(doctorPaymentInfo.doctorAmtInfos[Count].BillDate, ExDate).ToString("yyyy-MM-dd 00:00:00"),
                            BillAmount = doctorPaymentInfo.doctorAmtInfos[Count].DoctorAmt,
                            OrderSeqID = doctorPaymentInfo.doctorAmtInfos[Count].OrderId,
                            DoctorID = doctorPaymentInfo.DoctorId
                        };
                        int ResultDtl = _doctorPaymentRepo.CreateNewPaymentDtl(doctorPaymentDtl);
                        if (ResultDtl > 0)
                        {
                            Result = "Save Success";
                        }
                    }
                }
            }
            Result = DrPrint_detail(doctorPaymentInfo.DoctorId, HospitalId);
            return Json(Result);
        }
        [HttpGet("GetAllDoctorPaymentHdrByDrID")]
        public JsonResult GetAllDoctorPaymentHdrByDrID(int PerfomaingDr)
        {
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<DoctorPaymentHeadr> lstDoctor = new List<DoctorPaymentHeadr>();
            try
            {
                lstDoctor = _doctorPaymentRepo.GetAllDoctorPaymentHdrByDrID(HospitalId, PerfomaingDr);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new { Doctor = lstDoctor });
        }
        [HttpGet("SearchAllDoctorByHospitlID")]
        public JsonResult SearchAllDoctorByHospitlID(string Search)
        {
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<DoctorMaster> lstDoctor = new List<DoctorMaster>();
            try
            {
                lstDoctor = _doctorPaymentRepo.SearchAllDoctorByHospitlID(Search, HospitalId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstDoctor);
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
        private static string NumberToWords(double total_price)
        {
            string words = "";
            try
            {
                int number = Convert.ToInt32(total_price);
                if (number == 0)
                {
                    //Session["Money_Words"] = "Zero";
                    return "Zero";
                }
                if (number < 0)
                    return "minus " + NumberToWords(Math.Abs(number));



                if ((number / 1000000) > 0)
                {
                    words += NumberToWords(number / 1000000) + " million ";
                    number %= 1000000;
                }

                if ((number / 1000) > 0)
                {
                    words += NumberToWords(number / 1000) + " Thousand ";
                    number %= 1000;
                }

                if ((number / 100) > 0)
                {
                    words += NumberToWords(number / 100) + " Hundred ";
                    number %= 100;
                }

                if (number > 0)
                {
                    if (words != "")
                        words += "and ";

                    var unitsMap = new[] { "Zero", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen", "Seventeen", "Eighteen", "Nineteen" };
                    var tensMap = new[] { "Zero", "Ten", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety" };

                    if (number < 20)
                        words += unitsMap[number];
                    else
                    {
                        words += tensMap[number / 10];
                        if ((number % 10) > 0)
                            words += "-" + unitsMap[number % 10];
                    }

                }
                // Session["Money_Words"] = words;

            }
            catch (Exception ex)
            {
                //logfile.WriteErrorLog(ex.ToString());
            }
            finally { }
            return words;
        }
        public string DrPrint_detail(int DoctorID, long HospitalID)
        {
            List<DoctorPaymentHeadr> doctorPaymentHeadrs = new List<DoctorPaymentHeadr>();
            List<HospitalMaster> lstHospital = new List<HospitalMaster>();
            StringBuilder sb = new StringBuilder();
            string Result = "";
            lstHospital = _hospitalRepo.GetHospitalDetails(HospitalID);
            if (lstHospital.Count > 0)
            {
                var HospitalIDName = lstHospital[0].HospitalName;
                var HospitalAddress = lstHospital[0].HospitalAddress;
                var HospitalAddress1 = lstHospital[0].HospitalAddress1;
                var HospitalMobileNo = lstHospital[0].HospitalMobileNo;
                var HospitalEmail = lstHospital[0].HospitalEmail;
                doctorPaymentHeadrs = _doctorPaymentRepo.GetDoctorPaymentHdrByDrID(HospitalID, DoctorID);
                if (doctorPaymentHeadrs.Count > 0)
                {
                    double amt = 0;
                    amt = Convert.ToDouble(doctorPaymentHeadrs[0].DrTotalAmt);
                    int TDSPre = Convert.ToInt32(doctorPaymentHeadrs[0].TDSPre);
                    double writeOff = Convert.ToDouble(doctorPaymentHeadrs[0].WriteOff);
                    sb.Append(@"<table><thead><tr><th> <b> </b></th></tr></thead><tbody>
                        <tr style='height:10px;text-align: center;'><td> <b>" + HospitalIDName + @" </b> </td><td></td></tr>
                        <tr style='height:10px;text-align: center;'><td> <b>" + HospitalAddress + @" </b> </td><td></td></tr>
                        <tr style='height:10px;text-align: center;'><td> <b>" + HospitalAddress1 + @" </b> </td><td></td></tr>
                        <tr style='height:10px;text-align: center;'><td> <b>" + HospitalMobileNo + @" </b> </td><td></td></tr>
                         <tr style='height:10px;text-align: center;'><td> <b>" + HospitalEmail + @" </b> </td><td></td></tr>
                        <td colspan='10' style='font-weight: bold;border-top: solid 1px black;'></td>
                        <thead><tr><th> <b> PAYMENT VOUCHER </b></th></tr></thead><tbody>
                        <tr style='height:60px;'><td style='float: right;'> NO : <b>" + doctorPaymentHeadrs[0].SeqId + @" </b> </td></tr>
                        <tr style='height:40px;'><td>Dear <b>" + doctorPaymentHeadrs[0].DoctorName + @" </b> </td><td></td></tr>            
                        <tr style='height:30px;'><td>Period: From " + doctorPaymentHeadrs[0].FromDate + @" To " + doctorPaymentHeadrs[0].EndDate + @"</td></tr>
                        <tr style='height:30px;'><td>Total Payable: Rs " + amt + @"/-</td></tr>");
                        if (writeOff > 0) {
                      //sb.Append(@"< tr style = 'height:30px;' >< td > WriteOff: Rs " + doctorPaymentHeadrs[0].WriteOff + @" / -</ td ></ tr >");
                        sb.Append(@" <tr style='height:30px;'><td>WriteOff: Rs " + doctorPaymentHeadrs[0].WriteOff + @"/-</td></tr>");
                    }
                        sb.Append(@"<tr style='height:30px;'><td>Net Paid: Rs " + doctorPaymentHeadrs[0].NetTotalAmt + @"/-</td></tr>
                        <tr style='height:30px;'><td>TDS @ " + TDSPre + @" %: Rs" + Convert.ToDouble(doctorPaymentHeadrs[0].TDSAmt) + @"/-</td></tr>
                        <tr style='height:30px;'><td>Paid Amount: Rs " + Convert.ToDouble(doctorPaymentHeadrs[0].DrPaidAmt) + @"/ (" + NumberToWords(Convert.ToDouble(doctorPaymentHeadrs[0].DrPaidAmt)) + @" only) by " + doctorPaymentHeadrs[0].PaymentMode + @"/ " + doctorPaymentHeadrs[0].PaymentRef + @"</td></tr>
                        <tr style='height:40px;'><td> Please Contact Administration for any queries in this regards </td><td></td></tr>
                        <tr style='height:40px;'><td> For " + lstHospital[0].HospitalName + @" </td><td></td></tr>
                        <tr style='height:40px;'><td>Authorised Signatory<td></td></tr> </tbody></table>
                        <tr style='height:10px;'><td><td></td></tr> </tbody></table>");             
                }             
            }
            Result = sb.ToString();
            return Result;
        }
        [HttpGet("GetDoctorPaymentHdrByVocID")]
        public JsonResult GetDoctorPaymentHdrByVocID(int VoucherID)
        {
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<DoctorPaymentHeadr> doctorPaymentHeadrs = new List<DoctorPaymentHeadr>();
            List<HospitalMaster> lstHospital = new List<HospitalMaster>();
            lstHospital = _hospitalRepo.GetHospitalDetails(HospitalId);
            string Result = "";
            StringBuilder sb = new StringBuilder();
            try
            {
                if (lstHospital.Count > 0)
                {
                    var HospitalIDName = lstHospital[0].HospitalName;
                    var HospitalAddress = lstHospital[0].HospitalAddress;
                    var HospitalAddress1 = lstHospital[0].HospitalAddress1;
                    var HospitalMobileNo = lstHospital[0].HospitalMobileNo;
                    var HospitalEmail = lstHospital[0].HospitalEmail;
                    sb.Append(@"  <table style='margin:0 auto;'><thead><tr><th> <b> </b></th></tr></thead><tbody>
                    <tr style='height:10px;text-align: center;'><td> <b>" + HospitalIDName + @" </b> </td><td></td></tr>
                    <tr style='height:10px;text-align: center;'><td> <b>" + HospitalAddress + @" </b> </td><td></td></tr>
                    <tr style='height:10px;text-align: center;'><td> <b>" + HospitalAddress1 + @" </b> </td><td></td></tr>
                    <tr style='height:10px;text-align: center;'><td> <b>" + HospitalMobileNo + @" </b> </td><td></td></tr>
                     <tr style='height:10px;text-align: center;'><td> <b>" + HospitalEmail + @" </b> </td><td></td></tr>
                    <td colspan='10' style='font-weight: bold;border-top: solid 1px black;'></td>
                    <tr style='height:10px;'><td><td></td></tr> </tbody></table>");
                   
                    doctorPaymentHeadrs = _doctorPaymentRepo.GetDoctorPaymentHdrByVocID(VoucherID);
                    if (doctorPaymentHeadrs.Count > 0)
                    {
                        double amt = 0;
                        amt = Convert.ToDouble(doctorPaymentHeadrs[0].DrTotalAmt);
                        int TDSPre = Convert.ToInt32(doctorPaymentHeadrs[0].TDSPre);
                        sb.Append(@"  <table style='margin:0 auto;'><thead><tr><th> <b> PAYMENT VOUCHER </b></th></tr></thead><tbody>
                 <tr style='height:60px;'><td style='float: right;'> NO : <b>" + doctorPaymentHeadrs[0].SeqId + @" </b> </td></tr>
                 <tr style='height:40px;'><td>Dear <b>" + doctorPaymentHeadrs[0].DoctorName + @" </b> </td><td></td></tr>            
                 <tr style='height:30px;'><td>Period: From " + doctorPaymentHeadrs[0].FromDate + @" To " + doctorPaymentHeadrs[0].EndDate + @"</td></tr>
                 <tr style='height:30px;'><td>Total Payable: Rs " + amt + @"/-</td></tr>");
                        if (doctorPaymentHeadrs[0].WriteOff > 0)
                        {
                            sb.Append(@" <tr style='height:30px;'><td>WriteOff: Rs " + doctorPaymentHeadrs[0].WriteOff + @"/-</td></tr>");
                        }
                 sb.Append(@" <tr style='height:30px;'><td>Net Paid: Rs " + doctorPaymentHeadrs[0].NetTotalAmt + @"/-</td></tr>
                 <tr style='height:30px;'><td>TDS @ " + TDSPre + @" %: Rs" + Convert.ToDouble(doctorPaymentHeadrs[0].TDSAmt) + @"/-</td></tr>
                 <tr style='height:30px;'><td>Paid Amount: Rs " + Convert.ToDouble(doctorPaymentHeadrs[0].DrPaidAmt) + @"/ (" + NumberToWords(Convert.ToDouble(doctorPaymentHeadrs[0].DrPaidAmt)) + @" only) by " + doctorPaymentHeadrs[0].PaymentMode + @"/ " + doctorPaymentHeadrs[0].PaymentRef + @"</td></tr>
                 <tr style='height:40px;'><td> Please Contact Administration for any queries in this regards </td><td></td></tr>
                 <tr style='height:40px;'><td> For " + lstHospital[0].HospitalName + @" </td><td></td></tr>
                 <tr style='height:40px;'><td>Authorised Signatory<td></td></tr> </tbody></table>");
                    }
                }                
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            Result = sb.ToString();
            return Json(Result);
        }
        [HttpGet("GetAllDoctorPaymentHdrByHospital")]
        public JsonResult GetAllDoctorPaymentHdrByHospital()
        {
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<DoctorPaymentHeadr> lstDoctor = new List<DoctorPaymentHeadr>();
            try
            {
                lstDoctor = _doctorPaymentRepo.GetAllDoctorPaymentHdrByHospital(HospitalId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new { Doctor = lstDoctor });
        }
        [HttpGet("GetPerforamingDoctorAmtByDate")]
        public JsonResult GetPerforamingDoctorAmtByDate(string FromDate, string ToDate, int DoctorID)
        {
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<DoctorAmtInfo> lstDoctor = new List<DoctorAmtInfo>();
            DateTime ExDate = DateTime.Now;
            DateTime StDate = GetDataformat(FromDate, ExDate);
            FromDate = StDate.ToString("yyyy-MM-dd 00:00:00");
            StDate = GetDataformat(ToDate, ExDate);
            ToDate = StDate.ToString("yyyy-MM-dd 23:59:59");
            try
            {
                if (DoctorID > 0)
                    lstDoctor = _doctorPaymentRepo.GetPerforamingDoctorAmtByDoctID(FromDate, ToDate, HospitalId, DoctorID);
                else
                    lstDoctor = _doctorPaymentRepo.GetPerforamingDoctorAmtByDate(FromDate, ToDate, HospitalId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new { Doctor = lstDoctor });
        }
        [HttpGet("GetPerforamingDoctorAmtByDoctID")]
        public JsonResult GetPerforamingDoctorAmtByDoctID(string FromDate, string ToDate, int DoctorID)
        {
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<DoctorAmtInfo> lstDoctor = new List<DoctorAmtInfo>();
            DateTime ExDate = DateTime.Now;
            DateTime StDate = GetDataformat(FromDate, ExDate);
            FromDate = StDate.ToString("yyyy-MM-dd 00:00:00");
            StDate = GetDataformat(ToDate, ExDate);
            ToDate = StDate.ToString("yyyy-MM-dd 23:59:59");
            try
            {
                lstDoctor = _doctorPaymentRepo.GetPerforamingDoctorAmtByDoctID(FromDate, ToDate, HospitalId, DoctorID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new { Doctor = lstDoctor });
        }

    }
}
