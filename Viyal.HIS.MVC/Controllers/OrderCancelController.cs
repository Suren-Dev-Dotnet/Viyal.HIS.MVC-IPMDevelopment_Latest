using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.IO;
using System.Net.Mail;
using System.Text.RegularExpressions;
using BizLayer.Domain;
using BizLayer.Interface;
using BizLayer.Utilities;
using Emr_web.Common;
using Emr_web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using RestSharp;
using Syncfusion.EJ2.Navigations;
using System.Text;

namespace Emr_web.Controllers
{
    public class OrderCancelController : Controller
    {

        private IDBConnection _IDBConnection;
        private IErrorlog _errorlog;
        private IConfiguration _configuration;
        private readonly IOrderRepo _orderRepo;
        private readonly IHospitalRepo _hospitalRepo;

        public OrderCancelController(IDBConnection iDBConnection, IErrorlog errorlog, IConfiguration configuration, IOrderRepo orderRepo,
            IHospitalRepo hospitalRepo)
        {
            _IDBConnection = iDBConnection;
            _errorlog = errorlog;
            _configuration = configuration;
            _orderRepo = orderRepo;
            _hospitalRepo = hospitalRepo;
        }
        public IActionResult OrderCancel()
        {
            return View();
        }
        public IActionResult PatientOrderCancel()
        {
            try
            {
                var myComplexObject = HttpContext.Session.GetObjectFromJsonList<MenuItem>("MenuList");
                ViewBag.mainMenuItems = myComplexObject;
                var myComplexObjectaccount = HttpContext.Session.GetObjectFromJsonList<MenuItem>("AccountList");
                ViewBag.AccountMenuItems = myComplexObjectaccount;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return View();
        }
        [HttpGet]
        public JsonResult GetTestStatusdetails(string OrderId)
        {
            List<OrderTestDetails> orderTestDetails = new List<OrderTestDetails>();

            //long OrderId = 0;
            string HospitalId = "";
            try
            {
                //OrderId = Convert.ToInt64(HttpContext.Session.GetString("CancelOrderId"));
                HospitalId = HttpContext.Session.GetString("Hospitalid");
                orderTestDetails = _orderRepo.GetTestStatusdetails(OrderId,HospitalId);
               
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(new { OrdTest = orderTestDetails });
        }


        [HttpGet]
        public JsonResult GetOrderDetails(long OrderId)
        {
            List<OrderDetails> orderDetails = new List<OrderDetails>();
            List<OrderReprint> orderReprint = new List<OrderReprint>();
            bool overalldis = false;
            bool Currentpendingamt = false;
            //long OrderId = 0;
            long HospitalId = 0;
            long ClinicID = 0;
            try
            {
                //OrderId = Convert.ToInt64(HttpContext.Session.GetString("CancelOrderId"));
                HospitalId = Convert.ToInt16(HttpContext.Session.GetString("Hospitalid"));
                ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
                overalldis = _orderRepo.GetOverallDiscount(OrderId, HospitalId, ClinicID);
                Currentpendingamt = _orderRepo.GetCurrentPendingamt(OrderId, HospitalId, ClinicID);
                orderDetails = _orderRepo.GetOrderDetails(OrderId);
                orderReprint = _orderRepo.GetOrderslist(OrderId, HospitalId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(new { OrdHeader = orderReprint, OrdDet = orderDetails, Overalldis = overalldis, CurrentPendingamt = Currentpendingamt });
        }

        [HttpGet]
        public JsonResult GetOrderCancelPrint(long OrderID)
        {
            string PrintResult = "";
            StringBuilder sb = new StringBuilder();
            List<MyPatient> lstresult = new List<MyPatient>();
            List<HospitalMaster> lstHospital = new List<HospitalMaster>();
            List<OrderReprint> lstorder = new List<OrderReprint>();
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstHospital = _hospitalRepo.GetHospitalDetails(HospitalID);
                lstresult = _orderRepo.GetOrderPatientlist(OrderID, HospitalID);
                lstorder = _orderRepo.GetOrderslist(OrderID, HospitalID);
                var imageString = "";

                if (lstHospital[0].HospitalLogo != null)
                {
                    imageString = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(lstHospital[0].HospitalLogo));
                }
                #region Hospital Header
                sb.Append("<table style='width:95%;'");
                sb.Append("<tr>");
                sb.Append("<td style = 'width:65%'>");
                sb.Append("<table ");
                sb.Append("<tr>");
                sb.Append("<td style='text-align:left;font-size:20px;'>" + lstHospital[0].HospitalName + "</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='text-align:left;font-size:12px;'>" + lstHospital[0].HospitalAddress + "</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='text-align:left;font-size:12px;'>" + lstHospital[0].HospitalAddress1 + "</td>");
                sb.Append("</tr>");
                sb.Append("</table>");
                sb.Append("</td>");
                sb.Append("<td style = 'width:15%;' >");
                sb.Append("<table ");
                sb.Append("<tr>");
                sb.Append("<td style='text-align:right;font-size:12px;'>Phone:" + lstHospital[0].HospitalMobileNo + "</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='text-align:right;font-size:12px;'>Email:</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='text-align:right;font-size:12px;'>Website:</td>");
                sb.Append("</tr>");
                sb.Append("</table>");
                sb.Append("</td>");
                sb.Append("<td style = 'width:20%'>");
                sb.Append("<table ");
                sb.Append("<tr>");
                sb.Append("<td  style='border-left-color: white;border-right-color: white;border-top-color: white;'><img src='" + imageString + "' width='90%' style='margin-left: 25px;'></td>");
                sb.Append("</tr>");
                sb.Append("</table>");
                sb.Append("</td>");
                sb.Append("</tr>");
                sb.Append("  <tr>");
                sb.Append(" <td colspan='3' style='font-weight: bold;border-top: solid 1px black;'></td>");
                sb.Append("  </tr>");
                sb.Append("</table>");

                #endregion

                #region table1

                sb.Append("   <table style='float:left;font-size:10px;width:50%;' class='OrederReprint'>");
                sb.Append(" <tr><td>UHID No</td>");
                sb.Append("    <td>:</td>");
                sb.Append(" <td style='font-size:10px;'>" + lstresult[0].PatientID + "</td> </tr>");
                sb.Append(" <tr><td>Patient Name</td> ");
                sb.Append("    <td>:</td>");
                sb.Append(" <td style='font-size:10px;'>" + lstresult[0].FirstName + "</td> </tr>");
                sb.Append("      <td>Age  </td>");
                sb.Append("      <td>:</td>");
                sb.Append("     <td style='font-size:10px;'>" + lstresult[0].Age + "</td>");
                sb.Append(" </tr>  <tr>");
                sb.Append("      <td>Gender  </td>");
                sb.Append("      <td>:</td>");
                sb.Append("     <td style='font-size:10px;'>" + lstresult[0].Gender + " </td>");
                sb.Append("  </tr>");
                sb.Append("  <tr>");
                sb.Append("      <td>Cell No  </td>");
                sb.Append("      <td>:</td>");
                sb.Append("     <td style='font-size:10px;'>" + lstresult[0].MobileNumber + " </td>");
                sb.Append("  </tr>");
                //if (sefcmp == "Y")
                //{
                //    sb.Append(" <tr><td>Staff ID</td> ");
                //    sb.Append("    <td>:</td>");
                //    sb.Append(" <td style='font-size:10px;'>" + ds.Tables[1].Rows[0]["HIS_StaffCode"] + "</td> </tr>");

                //    sb.Append(" <tr><td>Company</td> ");
                //    sb.Append("    <td>:</td>");
                //    sb.Append(" <td colspan='3' style='font-size:10px;width:250px;'>" + ds.Tables[1].Rows[0]["HIS_PanelName"] + "</td> </tr>");
                //}
                sb.Append(" </table>");
                #endregion

                #region table2

                string font1 = "\"Bar-Code 39\"";
                sb.Append("   <table style='float: right;font-size:10px;width:50%;' class='OrederReprint'>");
                //sb.Append("       <tr>");
                //sb.Append("        <td colspan='3' style='font: bold; margin-top:-20px; font-size: 16px;font-family:" + font1 + ";'>*" + lstresult[0].PatientID + "*</td> "); //+ ds.Tables[0].Rows[0]["Lis_Patient_Id"].ToString() +
                //sb.Append("    </tr>");
                sb.Append("       <tr>");
                sb.Append("         <td>Voucher No</td>");
                sb.Append("        <td>:</td>");
                sb.Append("        <td style='font-size:10px;'>" + lstresult[0].BillNo + " </td>");
                sb.Append("    </tr>");
                sb.Append("       <tr>");
                sb.Append("         <td>Bill No</td>");
                sb.Append("        <td>:</td>");
                sb.Append("        <td style='font-size:10px;'>" + lstresult[0].BillNo + " </td>");
                sb.Append("    </tr>");
                sb.Append("     <tr>");
                sb.Append("        <td>Bill Date </td>");
                sb.Append("       <td>:</td>");
                sb.Append("     <td style='font-size:10px;'>" + lstresult[0].BillDate + "</td>");
                sb.Append("   </tr>");
                sb.Append("   <tr>");
                sb.Append("    <td>Consultant Name</td>");
                sb.Append("    <td>:</td>");
                sb.Append("   <td style='font-size:10px;'>" + lstresult[0].DoctorName + "</td>");
                sb.Append("  </tr>");
                sb.Append("   <tr>");
                sb.Append("      <td>  </td>");
                sb.Append("      <td></td>");
                sb.Append("     <td style='font-size:10px;'></td>");
                sb.Append("  </tr>");

                //if (sefcmp == "Y")
                //{
                //    sb.Append(" <tr><td>Department</td> ");
                //    sb.Append("    <td>:</td>");
                //    sb.Append(" <td style='font-size:10px;'>" + ds.Tables[1].Rows[0]["HIS_DepartmentCode"] + "</td> </tr>");
                //}

                sb.Append("</table>");
                #endregion

                sb.Append("<table style='width:95%' class='OrederReprint'>");
                sb.Append("<tr>");
                sb.Append("<td colspan='7' style='border-top:1px solid black'></td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='font-size:10px;'>SNo</td>");
                sb.Append("<td colspan='2' style='font-size:10px;' >SERVICE</td>");
                sb.Append("<td style='font-size:10px;width:40px;text-align: right;' >QTY</td>");
                sb.Append("<td style='font-size:10px;width:60px;text-align: right;' >RATE</td>");
                sb.Append("<td style='font-size:10px;text-align: right;' >DISCOUNT</td>");
                sb.Append("<td style='font-size:10px;text-align: right;' >AMOUNT (Rs)</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append(" <td colspan='7' style='border-top:1px solid black'></td>");
                sb.Append("</tr>");
                sb.Append("<tbody>");

                for (int i = 0; i < lstorder.Count; i++)
                {
                    sb.Append("<tr style='height:1px'>   ");
                    sb.Append(" <td style='width:10px;font-size:10px;' >" + lstorder[i].SNO + "</td>   ");
                    sb.Append(" <td colspan='2' style='font-size:10px;'>" + lstorder[i].TestName + "</td>   ");
                    sb.Append(" <td style='width:10px;font-size:10px;text-align: right;'>" + lstorder[i].Ordqty + " " + lstorder[i].ServiceUom + "</td>");
                    sb.Append(" <td style='width:10px;font-size:10px;text-align: right;'>" + lstorder[i].Ordprice + "</td>   ");
                    sb.Append(" <td style='font-size:10px;text-align: right;'>" + lstorder[i].Orddiscount + "</td>   ");
                    sb.Append(" <td style='font-size:10px;text-align: right;' >" + lstorder[i].Ordtotal + "</td>   ");
                    sb.Append("</tr>   ");
                }
                sb.Append("<tr>");
                sb.Append("<td colspan='7' style='border-top:1px solid black'></td>");
                sb.Append("</tr>");
                sb.Append("<tr>");

                double cashamount = Convert.ToDouble(lstorder[0].CashReceivedAmt);
                double grandtotal = Convert.ToDouble(lstorder[0].Ord_Grandtotal);
                double chequeamount = Convert.ToDouble(lstorder[0].ChequeAmt);
                double cardamount = Convert.ToDouble(lstorder[0].CreditCardAmt) + Convert.ToDouble(lstorder[0].DebitCardAmt);
                double granddiscount = Convert.ToDouble(lstorder[0].Ord_Granddiscount);
                double collectedamount = Convert.ToDouble(lstorder[0].RECIEVEDAMT);
                double pendingamount = Convert.ToDouble(lstorder[0].Currentpendingamount);
                double bankamount = Convert.ToDouble(lstorder[0].ThroughBankAmt);
                double RefundAmt = Convert.ToDouble(lstorder[0].OP_Current_Refund);

                if (cashamount == 0.00)
                {
                    sb.Append("<td></td>");
                    sb.Append("<td></td>");
                    sb.Append("<td></td>");
                    sb.Append("<td></td>");
                    sb.Append("<td></td>");
                }
                else
                {
                    sb.Append(" <td colspan='2' style='font-weight:bold;font-size:10px;'>Cash  Amt</td>   ");
                    sb.Append(" <td style='font-weight:bold;font-size:10px;'>" + cashamount + ".00/-</td>   ");
                    sb.Append("<td colspan='2'></td>");
                }

                sb.Append(" <td style='font-size:10px;'>Total Bill Amt</td>   ");
                sb.Append(" <td style='font-size:10px;text-align: right;'>" + grandtotal + ".00/-</td>   ");
                sb.Append("</tr>   ");
                sb.Append("<tr>   ");

                if (chequeamount != 0)
                {
                    sb.Append(" <td colspan='2' style='font-weight:bold;font-size:10px;'>Cheque Amt </td>   ");
                    sb.Append(" <td style='font-weight:bold;font-size:10px;'>" + chequeamount + ".00/-</td>   ");
                    sb.Append(" <td colspan='2'></td>   ");
                }
                else
                {
                    sb.Append(" <td></td>   ");
                    sb.Append(" <td></td>   ");
                    sb.Append(" <td></td>   ");
                    sb.Append(" <td></td>   ");
                    sb.Append(" <td></td>   ");
                }

                sb.Append(" <td style='font-size:10px;'>Discount</td>   ");
                sb.Append(" <td style='font-size:10px;text-align: right;'>" + granddiscount + ".00/-</td>   ");

                sb.Append("</tr>   ");
                sb.Append("<tr>   ");
                if (cardamount != 0.00)
                {
                    sb.Append("<td colspan='2' style='font-weight:bold;font-size:10px;'>Card Amt</td>");
                    sb.Append("<td style='font-weight:bold;font-size:10px;'>" + cardamount + ".00/-</td>");
                    sb.Append("<td colspan='2'></td>");
                }
                else
                {
                    sb.Append("<td></td>");
                    sb.Append("<td></td>");
                    sb.Append("<td></td>");
                    sb.Append("<td></td>");
                    sb.Append("<td></td>");
                }

                sb.Append("</tr>   ");
                sb.Append("<tr>   ");

                if (bankamount == 0.00)
                {
                    sb.Append(" <td></td>   ");
                    sb.Append(" <td></td>   ");
                    sb.Append(" <td></td>   ");
                    sb.Append(" <td></td>   ");
                    sb.Append(" <td></td>   ");
                }
                else
                {
                    sb.Append(" <td colspan='2' style='font-weight:bold;font-size:10px;'>Bank Amt </td>   ");
                    sb.Append(" <td style='font-weight:bold;font-size:10px;'>" + bankamount + ".00/-</td>   ");
                    sb.Append(" <td colspan='2'></td>   ");
                }

                sb.Append(" <td style='font-size:10px;'>Collected Amt</td>   ");
                sb.Append(" <td style='font-size:10px;text-align: right;'>" + collectedamount + ".00/-</td>   ");

                sb.Append("</tr>   ");
                sb.Append("<tr>   ");
                sb.Append(" <td colspan='2'></td>   ");
                sb.Append(" <td ></td>   ");
                sb.Append("<td colspan='2'></td>");
                if (pendingamount != 0)
                {
                    sb.Append(" <td style='font-size:10px;'>Pending Amt</td>   ");
                    sb.Append(" <td style='font-size:10px;text-align: right;'>" + pendingamount + ".00/-</td>   ");
                }
                sb.Append("</tr>   ");

                sb.Append("<tr>   ");
                sb.Append(" <td colspan='2'></td>   ");
                sb.Append(" <td ></td>   ");
                sb.Append("<td colspan='2'></td>");
                if (RefundAmt != 0)
                {
                    sb.Append(" <td style='font-size:10px;'>Refund Amt</td>   ");
                    sb.Append(" <td style='font-size:10px;text-align: right;'>" + RefundAmt + ".00/-</td>   ");
                }
                sb.Append("</tr>   ");

                sb.Append("<tr >   ");
                sb.Append("<td></td>");
                sb.Append(" <td style='font-weight:bold;font-size:12px;'>Rupees &nbsp;&nbsp;&nbsp;" + NumberToWords.Amounttowords(collectedamount) + " only </td>   ");
                sb.Append("</tr>   ");




                sb.Append("<tr>   ");
                sb.Append(" <td colspan='7' style='border-top:1px solid black'></td>   ");
                sb.Append("</tr>   ");
                sb.Append(" </tbody>   ");
                sb.Append("</table>   ");

                PrintResult = sb.ToString();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(PrintResult);
        }
    }
}