using BizLayer.Domain;
using BizLayer.Interface;
using BizLayer.Utilities;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Net.Http;
using System.Text;
using Viyal.HIS.Core.Services.Knockdok.Order.Interface;
using System.Linq;
namespace Viyal.HIS.Core.Services.Knockdok.Order
{
    public class IPOrderService: IIPOrderService
    {
        private readonly IDBConnection _IDBConnection;
        private readonly IErrorlog _errorlog;
        private readonly IOrderRepo _orderRepo;
        private IPatientRepo _patientRepo;
        private readonly IHospitalRepo _hospitalRepo;
        private ICorporateMasterRepo _corporateMasterRepo;
        private readonly IFinalBillRepo _finalBillRepo;
        private readonly IUserRoleRepo _userRoleRepo;
        private readonly IWorkflowRepo _workflowRepo;
        private readonly IInvestRepo _investrepo;
        private readonly IEmrRepo _emrRepo;
        private IConfiguration _configuration;
        private IMobileUserRepo _mobileUserRepo;
        private IPatientAppointmentRepo _patientAppointmentRepo;
        private readonly IEVitalRxRepo _eVitalRxRepo;

        public object HttpContext { get; private set; }

        public IPOrderService(IDBConnection dBConnection, IErrorlog errorlog, IOrderRepo orderRepo, IPatientRepo patientRepo,
            IHospitalRepo hospitalRepo, ICorporateMasterRepo corporateMasterRepo, IFinalBillRepo finalBillRepo, IUserRoleRepo userRoleRepo,
            IWorkflowRepo workflowRepo, IInvestRepo investRepo, IEmrRepo emrRepo, IConfiguration configuration, IMobileUserRepo mobileUserRepo,
            IPatientAppointmentRepo patientAppointmentRepo, IEVitalRxRepo eVitalRxRepo)
        {
            _IDBConnection = dBConnection;
            _errorlog = errorlog;
            _orderRepo = orderRepo;
            _patientRepo = patientRepo;
            _hospitalRepo = hospitalRepo;
            _corporateMasterRepo = corporateMasterRepo;
            _finalBillRepo = finalBillRepo;
            _userRoleRepo = userRoleRepo;
            _workflowRepo = workflowRepo;
            _investrepo = investRepo;
            _emrRepo = emrRepo;
            _configuration = configuration;
            _mobileUserRepo = mobileUserRepo;
            _patientAppointmentRepo = patientAppointmentRepo;
            _eVitalRxRepo = eVitalRxRepo;
        }

        public string GetIPOrderReprint(long OrderID, long hospitalId,long ClinicID)
        {
            string PrintResult = "";
            StringBuilder sb = new StringBuilder();
            List<MyPatient> lstresult = new List<MyPatient>();
            List<HospitalMaster> lstHospital = new List<HospitalMaster>();
            List<OrderReprint> lstorder = new List<OrderReprint>();
            List<TestView> lstPackageTest = new List<TestView>();

            List<ClinicMaster> list = new List<ClinicMaster>();

            List<Login> lists = new List<Login>();

            try
            {
                //lstHospital = _hospitalRepo.GetHospitalDetails(hospitalId);
                //lstHospital = _hospitalRepo.GetHospitalDetails(ClinicID);//addclinic id

                lstHospital = _hospitalRepo.GetClinicByClinicID(ClinicID);//addclinic id

                //long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                //List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
                //long ClinicID = logins[0].ClinicID;


                // lstHospital = _hospitalRepo.GetClinicList(ClinicID);

                //lstHospital = _hospitalRepo.GetClinicByClinicID(ClinicID);
                lstresult = _orderRepo.GetOrderPatientlist(OrderID, hospitalId);
                lstorder = _orderRepo.GetOrderslist(OrderID, hospitalId);
                var imageString = "";

                if (lstHospital[0].CliniclLogo != null)
                {
                    imageString = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(lstHospital[0].CliniclLogo));
                }
                sb.Append("<table style='width:95%;'");
                sb.Append("<tr>");
                sb.Append("<td style = 'width:65%'>");
                sb.Append("<table ");
                sb.Append("<tr>");
                sb.Append("<td style='text-align:left;font-size:20px;'>" + lstHospital[0].ClinicName + "</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='text-align:left;font-size:12px;'>" + lstHospital[0].ClinicAddress + "</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='text-align:left;font-size:12px;'>" + lstHospital[0].ClinicAddress1 + "</td>");
                sb.Append("</tr>");
                sb.Append("</table>");
                sb.Append("</td>");
                sb.Append("<td style = 'width:15%;' >");
                sb.Append("<table ");
                sb.Append("<tr>");
                sb.Append("<td style='text-align:right;font-size:12px;'>Phone:" + lstHospital[0].ClinicMobileNo + "</td>");
                sb.Append("</tr>");
                if (lstHospital[0].HospitalEmail != "")
                {
                    sb.Append("<tr>");
                    sb.Append("<td style='text-align:right;font-size:12px;'>Email:" + lstHospital[0].EmailAddress + "</td>");
                    sb.Append("</tr>");
                }

                if (lstHospital[0].HospitalWebsite1 != "")
                {
                    sb.Append("<tr>");
                    sb.Append("<td style='text-align:right;font-size:12px;'>Website:" + lstHospital[0].HospitalWebsite1 + "</td>");
                    sb.Append("</tr>");
                }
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

                #region table1

                sb.Append("   <table style='float:left;font-size:10px;width:50%;' class='OrederReprint'>");
                sb.Append(" <tr><td>UHID No</td>");
                sb.Append("    <td>:</td>");
                sb.Append(" <td style='font-size:10px;'>" + lstresult[0].PatientID + "</td> </tr>");
                sb.Append(" <tr><td>Patient Name</td> ");
                sb.Append("    <td>:</td>");
                sb.Append(" <td style='font-size:10px;'>" + lstresult[0].FirstName + " " + lstresult[0].SecondName + "</td> </tr>");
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
                sb.Append("       <tr>");
                sb.Append("        <td colspan='3' style='font: bold; margin-top:-20px; font-size: 16px;font-family:" + font1 + ";'>*" + lstresult[0].PatientID + "*</td> "); //+ ds.Tables[0].Rows[0]["Lis_Patient_Id"].ToString() +
                sb.Append("    </tr>");
                sb.Append("       <tr>");
                sb.Append("         <td>Bill No</td>");
                sb.Append("        <td>:</td>");
                sb.Append("        <td style='font-size:10px;'>" + lstresult[0].PatOrderID + " </td>");
                //sb.Append("        <td style='font-size:10px;'>" + lstresult[0].BillNo + " </td>");
                sb.Append("    </tr>");
                sb.Append("     <tr>");
                sb.Append("        <td>Bill Date </td>");
                sb.Append("       <td>:</td>");
                sb.Append("     <td style='font-size:10px;'>" + lstresult[0].BillDate + "</td>");
                sb.Append("   </tr>");
                sb.Append("   <tr>");
                sb.Append("    <td>Admit Doctor Name</td>");
                sb.Append("    <td>:</td>");
                sb.Append("   <td style='font-size:10px;'>" + lstresult[0].DoctorName + "</td>");
                sb.Append("  </tr>");
                if (lstresult[0].CancelStatus == 2)
                {
                    sb.Append("   <tr>");
                    sb.Append("      <td style='font-weight:bold;'> (Cancelled) </td>");
                    sb.Append("      <td></td>");
                    sb.Append("     <td style='font-size:10px;'></td>");
                    sb.Append("  </tr>");
                }
                else
                {
                    sb.Append("   <tr>");
                    sb.Append("      <td>  </td>");
                    sb.Append("      <td></td>");
                    sb.Append("     <td style='font-size:10px;'></td>");
                    sb.Append("  </tr>");
                }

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
                sb.Append("<td colspan='8' style='border-top:1px solid black'></td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='font-size:10px;'>SNo</td>");
                sb.Append("<td colspan='2' style='font-size:10px;' >SERVICE</td>");
                sb.Append("<td style='font-size:10px;text-align: left;' >DOCTOR</td>");
                sb.Append("<td style='font-size:10px;width:40px;text-align: right;' >QTY</td>");
                sb.Append("<td style='font-size:10px;width:60px;text-align: right;' >RATE</td>");
                sb.Append("<td style='font-size:10px;text-align: right;' >DISCOUNT</td>");
                sb.Append("<td style='font-size:10px;text-align: right;' >AMOUNT (Rs)</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append(" <td colspan='8' style='border-top:1px solid black'></td>");
                sb.Append("</tr>");
                sb.Append("<tbody>");

                for (int i = 0; i < lstorder.Count; i++)
                {
                    int PackageID = lstorder[i].PackageID;
                    if (PackageID > 0)
                    {
                        lstPackageTest = _orderRepo.GetPackageTestDetails(PackageID, hospitalId);
                    }
                    sb.Append("<tr style='height:1px'>   ");
                    sb.Append(" <td style='width:10px;font-size:10px;' >" + lstorder[i].SNO + "</td>   ");
                    sb.Append(" <td colspan='2' style='font-size:10px;'>" + lstorder[i].TestName + "</td>   ");
                    sb.Append(" <td style='font-size:10px;text-align: left;'>" + lstorder[i].DoctorName + "</td>   ");
                    sb.Append(" <td style='width:10px;font-size:10px;text-align: right;'>" + lstorder[i].Ordqty + " " + lstorder[i].ServiceUom + "</td>");
                    sb.Append(" <td style='width:10px;font-size:10px;text-align: right;'>" + lstorder[i].Ordprice + "</td>   ");
                    sb.Append(" <td style='font-size:10px;text-align: right;'>" + lstorder[i].Orddiscount + "</td>   ");
                    sb.Append(" <td style='font-size:10px;text-align: right;' >" + lstorder[i].Ordtotal + "</td>   ");
                    sb.Append("</tr>   ");
                    if (lstPackageTest.Count > 0)
                    {
                        for (int count = 0; count < lstPackageTest.Count; count++)
                        {
                            sb.Append("<tr style='height:1px'>");
                            sb.Append("<td style='width:10px;font-size:10px;' ></td>");
                            sb.Append("<td colspan='2' style='font-size:10px;'>" + lstPackageTest[count].TestName + "</td>");
                            sb.Append("<td style='width:10px;font-size:10px;text-align: right;'></td>");
                            sb.Append("<td style='width:10px;font-size:10px;text-align: right;'></td>");
                            sb.Append("<td style='font-size:10px;text-align: right;'></td>");
                            sb.Append("<td style='font-size:10px;text-align: right;' ></td>");
                            sb.Append("</tr>");
                        }
                        lstPackageTest.Clear();
                    }
                }
                sb.Append("<tr>");
                sb.Append(" <td colspan='8' style='border-top:1px solid black'></td>");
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

                //if (cashamount == 0.00)
                //{
                sb.Append("<td></td>");
                sb.Append("<td></td>");
                sb.Append("<td></td>");
                sb.Append("<td></td>");
                sb.Append("<td></td>");
                //}
                //else
                //{
                //    sb.Append(" <td colspan='2' style='font-weight:bold;font-size:10px;'>Cash  Amt</td>   ");
                //    sb.Append(" <td style='font-weight:bold;font-size:10px;'>" + cashamount + ".00/-</td>   ");
                //    sb.Append("<td colspan='2'></td>");
                //}

                sb.Append(" <td style='font-weight:bold;font-size:10px;'> </td>   ");
                sb.Append(" <td style='font-weight:bold;font-size:10px;text-align: right;'>Total Bill Amt</td>   ");
                sb.Append(" <td style='font-weight:bold;font-size:10px;text-align: right;'>" + grandtotal.ToString("0.00") + "/-</td>   ");
                sb.Append("</tr>   ");
                sb.Append("<tr>   ");

                //if (chequeamount != 0)
                //{
                //    sb.Append(" <td colspan='2' style='font-weight:bold;font-size:10px;'>Cheque Amt </td>   ");
                //    sb.Append(" <td style='font-weight:bold;font-size:10px;'>" + chequeamount + ".00/-</td>   ");
                //    sb.Append(" <td colspan='2'></td>   ");
                //}
                //else
                //{
                //    sb.Append(" <td></td>   ");
                //    sb.Append(" <td></td>   ");
                //    sb.Append(" <td></td>   ");
                //    sb.Append(" <td></td>   ");
                //    sb.Append(" <td></td>   ");
                //}

                //sb.Append(" <td style='font-size:10px;'>Discount</td>   ");
                //sb.Append(" <td style='font-size:10px;text-align: right;'>" + granddiscount + ".00/-</td>   ");

                //sb.Append("</tr>   ");
                //sb.Append("<tr>   ");
                //if (cardamount != 0.00)
                //{
                //    sb.Append("<td colspan='2' style='font-weight:bold;font-size:10px;'>Card Amt</td>");
                //    sb.Append("<td style='font-weight:bold;font-size:10px;'>" + cardamount + ".00/-</td>");
                //    sb.Append("<td colspan='2'></td>");
                //}
                //else
                //{
                //    sb.Append("<td></td>");
                //    sb.Append("<td></td>");
                //    sb.Append("<td></td>");
                //    sb.Append("<td></td>");
                //    sb.Append("<td></td>");
                //}

                //sb.Append("</tr>   ");
                //sb.Append("<tr>   ");

                //if (bankamount == 0.00)
                //{
                //    sb.Append(" <td></td>   ");
                //    sb.Append(" <td></td>   ");
                //    sb.Append(" <td></td>   ");
                //    sb.Append(" <td></td>   ");
                //    sb.Append(" <td></td>   ");
                //}
                //else
                //{
                //    sb.Append(" <td colspan='2' style='font-weight:bold;font-size:10px;'>Bank Amt </td>   ");
                //    sb.Append(" <td style='font-weight:bold;font-size:10px;'>" + bankamount + ".00/-</td>   ");
                //    sb.Append(" <td colspan='2'></td>   ");
                //}

                //sb.Append(" <td style='font-size:10px;'>Collected Amt</td>   ");
                //sb.Append(" <td style='font-size:10px;text-align: right;'>" + collectedamount + ".00/-</td>   ");

                //sb.Append("</tr>   ");
                //sb.Append("<tr>   ");
                //sb.Append(" <td colspan='2'></td>   ");
                //sb.Append(" <td ></td>   ");
                //sb.Append("<td colspan='2'></td>");
                //if (pendingamount != 0)
                //{
                //    sb.Append(" <td style='font-size:10px;'>Pending Amt</td>   ");
                //    sb.Append(" <td style='font-size:10px;text-align: right;'>" + pendingamount + ".00/-</td>   ");
                //}
                //sb.Append("</tr>   ");

                //sb.Append("<tr>   ");
                //sb.Append(" <td colspan='2'></td>   ");
                //sb.Append(" <td ></td>   ");
                //sb.Append("<td colspan='2'></td>");
                //if (RefundAmt != 0)
                //{
                //    sb.Append(" <td style='font-size:10px;'>Refund Amt</td>   ");
                //    sb.Append(" <td style='font-size:10px;text-align: right;'>" + RefundAmt + ".00/-</td>   ");
                //}
                sb.Append("</tr>   ");

                sb.Append("<tr >   ");
                sb.Append("<td></td>");
                sb.Append(" <td style='font-weight:bold;font-size:12px;'>Rupees &nbsp;&nbsp;&nbsp;" + NumberToWords.Amounttowords(grandtotal) + " only </td>   ");
                sb.Append("</tr>   ");
                sb.Append("<tr>   ");
                sb.Append(" <td colspan='8' style='border-top:1px solid black'></td>   ");
                sb.Append("</tr>   ");
                sb.Append(" </tbody>   ");
                sb.Append("</table>   ");

                sb.Append("<table  style='float: right;font-weight:bold;font-size:14px;width:30%' >");
                sb.Append("<tr>");
                sb.Append("<td></td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td></td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td></td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td></td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td></td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td></td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='text-align:center'>" + Encrypt_Decrypt.Decrypt(lstorder[0].UserName) + "</td>");
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='text-align:center'>Bill Prepared By</td>");
                sb.Append("</tr>");
                sb.Append("</table>");

                PrintResult = sb.ToString();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return PrintResult;
        }


    }
}
