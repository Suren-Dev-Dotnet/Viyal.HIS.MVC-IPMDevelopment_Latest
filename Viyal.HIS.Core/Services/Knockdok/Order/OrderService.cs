using BizLayer.Domain;
using BizLayer.Interface;
using BizLayer.Utilities;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Text;



namespace Viyal.HIS.Core.Services.Knockdok.Order
{
    public class OrderService : IOrderService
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

        public OrderService(IDBConnection dBConnection, IErrorlog errorlog, IOrderRepo orderRepo, IPatientRepo patientRepo,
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
        public string GetOrderReprint(long orderId, long hospitalId, long ClinicID)
        {
            string PrintResult = "";
            StringBuilder sb = new StringBuilder();
            List<MyPatient> lstresult = new List<MyPatient>();
            List<HospitalMaster> lstHospital = new List<HospitalMaster>();
            List<OrderReprint> lstorder = new List<OrderReprint>();
            List<DueHeader> lstdue = new List<DueHeader>();
            List<OrderReprint> lstorderCancel = new List<OrderReprint>();
            List<TestView> lstPackageTest = new List<TestView>();
            try
            {


                lstHospital = _hospitalRepo.GetClinicByClinicID(ClinicID);//addclinic id

               // lstHospital = _hospitalRepo.GetHospitalDetails(hospitalId);
                lstresult = _orderRepo.GetOrderPatientlist(orderId, hospitalId);
                lstorder = _orderRepo.GetOrderslist(orderId, hospitalId);
                lstdue = _orderRepo.GetDueOrderslist(orderId, hospitalId);
                lstorderCancel = _orderRepo.GetCancelledOrderlist(orderId, hospitalId);
                //lstorderCancel = lstorder.Where(a => a.IsCancelled).ToList();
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
                sb.Append("<td style='text-align:left;font-size:12px;'>" + lstHospital[0].ClinicAddress1 + ", " + lstHospital[0].ClinicAddress2 + "</td>"); // suren code 
                sb.Append("</tr>");
                sb.Append("<tr>");
                sb.Append("<td style='text-align:left;font-size:12px;'>" + lstHospital[0].City + "-" + lstHospital[0].Pin + "</td>"); // suren code 
                sb.Append("</tr>");
                sb.Append("</table>");
                sb.Append("</td>");
                sb.Append("<td style = 'width:20%;' >"); // suren code alignment
                sb.Append("<table ");
                sb.Append("<tr>");
                sb.Append("<td style='text-align:left;font-size:12px;'>Tel:" + lstHospital[0].ClinicLandlineNo + "," + lstHospital[0].ClinicLandlineNo1 + "</td>"); // suren code 
                sb.Append("</tr>");

                sb.Append("<tr>");
                sb.Append("<td style='text-align:left;font-size:12px;'>Mobile:" + lstHospital[0].ClinicMobileNo + "</td>"); // suren code 
                sb.Append("</tr>");

                if (lstHospital[0].EmailAddress != "")
                {
                    sb.Append("<tr>");
                    sb.Append("<td style='text-align:left;font-size:12px;'>" + lstHospital[0].EmailAddress + "</td>");
                    sb.Append("</tr>");
                }

                if (lstHospital[0].HospitalWebsite != "")
                {
                    sb.Append("<tr>");
                    sb.Append("<td style='text-align:left;font-size:12px;'>" + lstHospital[0].HospitalWebsite + "</td>");
                    sb.Append("</tr>");
                }
                else
                {
                    sb.Append("<tr>");
                    sb.Append("<td style='text-align:left;font-size:12px;'>" + lstHospital[0].HospitalWebsite1 + "</td>");
                    sb.Append("</tr>");
                }

                sb.Append("</table>");
                sb.Append("</td>");
                //sb.Append("<td style = 'width:10%'>");
                //sb.Append("<table ");
                //sb.Append("<tr>");
                //sb.Append("<td  style='border-left-color: white;border-right-color: white;border-top-color: white;'><img src='" + imageString + "' width='90%' style='margin-left: 25px;'></td>");
                //sb.Append("</tr>");
                //sb.Append("</table>");
                //sb.Append("</td>");
                sb.Append("</tr>");

                if (lstresult.Count > 0)
                {
                    if (lstresult[0].IsCompanyBill)
                    {
                        sb.Append("  <tr>");
                        sb.Append(" <td colspan='3' style='font-size:12px;font-weight: bold;text-align:center;'>(Credit Bill)</td>");
                        sb.Append("</tr>");
                    }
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
                    sb.Append("      <td>Mobile No  </td>");
                    sb.Append("      <td>:</td>");
                    sb.Append("     <td style='font-size:10px;'>" + lstresult[0].MobileNumber + " </td>");
                    sb.Append("  </tr>");

                    if (lstresult[0].CancelStatus == 2)
                    {
                        sb.Append("   <tr>");
                        sb.Append("      <td style='font-weight:bold;'> (Cancelled) </td>");
                        sb.Append("      <td></td>");
                        sb.Append("     <td style='font-size:10px;'></td>");
                        sb.Append("  </tr>");
                    }

                    if (lstresult[0].IsCompanyBill)
                    {
                        sb.Append("   <tr>");
                        sb.Append("      <td>Company</td>");
                        sb.Append("      <td>:</td>");
                        sb.Append("     <td style='font-size:10px;'>" + lstresult[0].GroupName + "</td>");
                        sb.Append("  </tr>");
                    }
                    //else
                    //{
                    //    sb.Append("   <tr>");
                    //    sb.Append("      <td>  </td>");
                    //    sb.Append("      <td></td>");
                    //    sb.Append("     <td style='font-size:10px;'></td>");
                    //    sb.Append("  </tr>");
                    //}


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
                    //sb.Append("        <td style='font-size:10px;'>" + lstresult[0].BillNo + " </td>");
                    sb.Append("        <td style='font-size:10px;'>" + lstresult[0].PatOrderID + " </td>");
                    sb.Append("    </tr>");
                    sb.Append("     <tr>");
                    sb.Append("        <td>Bill Date </td>");
                    sb.Append("       <td>:</td>");
                    sb.Append("     <td style='font-size:10px;'>" + lstresult[0].BillDate + "</td>");
                    sb.Append("   </tr>");
                    if (lstresult[0].DoctorName != "")
                    {
                        sb.Append("   <tr>");
                        sb.Append("    <td>Consultant Name</td>");
                        sb.Append("    <td>:</td>");
                        sb.Append("   <td style='font-size:10px;'>" + lstresult[0].DoctorName + "</td>");
                        sb.Append("  </tr>");
                    }
                    else
                    {
                        sb.Append("   <tr>");
                        sb.Append("    <td>Consultant Name</td>");
                        sb.Append("    <td>:</td>");
                        sb.Append("   <td style='font-size:10px;'>" + lstresult[0].OPDoctorName + "</td>");
                        sb.Append("  </tr>");
                    }

                    if (lstresult[0].CorporateName != "")
                    {
                        sb.Append("   <tr>");
                        sb.Append("    <td>Referral</td>");
                        sb.Append("    <td>:</td>");
                        if (lstresult[0].CorporateMobileNo != 0)
                            sb.Append("   <td style='font-size:10px;'>" + lstresult[0].CorporateName + " (" + lstresult[0].CorporateMobileNo + ")</td>");
                        else
                            sb.Append("   <td style='font-size:10px;'>" + lstresult[0].CorporateName + "</td>");
                        sb.Append("  </tr>");
                    }
                    else if (lstresult[0].IsCompanyBill)
                    {
                        sb.Append("   <tr>");
                        sb.Append("      <td>Staff ID</td>");
                        sb.Append("      <td>:</td>");
                        sb.Append("     <td style='font-size:10px;'>" + lstresult[0].StaffID + "</td>");
                        sb.Append("  </tr>");

                        sb.Append("<tr>");
                        sb.Append("<td>Staff Department</td>");
                        sb.Append("<td>:</td>");
                        sb.Append("<td style='font-size:10px;'>" + lstresult[0].StaffDepartment + "</td>");
                        sb.Append("</tr>");


                        //sb.Append("   <tr>");
                        //sb.Append("      <td> (Credit Bill) </td>");
                        //sb.Append("      <td></td>");
                        //sb.Append("     <td style='font-size:10px;'></td>");
                        //sb.Append("  </tr>");
                    }

                    //if (sefcmp == "Y")
                    //{
                    //    sb.Append(" <tr><td>Department</td> ");
                    //    sb.Append("    <td>:</td>");
                    //    sb.Append(" <td style='font-size:10px;'>" + ds.Tables[1].Rows[0]["HIS_DepartmentCode"] + "</td> </tr>");
                    //}

                    sb.Append("</table>");
                    #endregion

                }
                else
                {
                    sb.Append("  <tr>");
                    sb.Append(" <td colspan='3' style='font-weight: bold;border-top: solid 1px black;'></td>");
                    sb.Append("  </tr>");
                    sb.Append("</table>");
                }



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
                    int PackageID = lstorder[i].PackageID;
                    if (PackageID > 0)
                    {
                        lstPackageTest = _orderRepo.GetPackageTestDetails(PackageID, hospitalId);
                    }
                    sb.Append("<tr style='height:1px'>");
                    sb.Append("<td style='width:10px;font-size:10px;' >" + lstorder[i].SNO + "</td>");
                    sb.Append("<td colspan='2' style='font-size:10px;'>" + lstorder[i].TestName + "</td>");
                    sb.Append("<td style='width:10px;font-size:10px;text-align: right;'>" + lstorder[i].Ordqty + " " + lstorder[i].ServiceUom + "</td>");
                    sb.Append("<td style='width:10px;font-size:10px;text-align: right;'>" + lstorder[i].Ordprice + "</td>");
                    sb.Append("<td style='font-size:10px;text-align: right;'>" + lstorder[i].Orddiscount + "</td>");
                    sb.Append("<td style='font-size:10px;text-align: right;' >" + lstorder[i].Ordtotal + "</td>");
                    sb.Append("</tr>");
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
                double ordnettotal = Convert.ToDouble(lstorder[0].Ord_nettotal);
                double totalrecieved = (ordnettotal - pendingamount);
                double bankamount = Convert.ToDouble(lstorder[0].ThroughBankAmt);
                double RefundAmt = Convert.ToDouble(lstorder[0].OP_Current_Refund);

                if (!lstresult[0].IsCompanyBill && lstorder[0].IsCreditBill == false && cashamount != 0.00)
                {

                    sb.Append("<td colspan='2' style='font-weight:bold;font-size:10px;'>Cash  Amt</td>");
                    sb.Append("<td style='font-weight:bold;font-size:10px;;text-align: right;'>" + cashamount.ToString("0.00") + "/-</td>");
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

                sb.Append("<td style='font-size:10px;text-align: right;'>Total Bill Amt</td>");
                sb.Append("<td style='font-size:10px;text-align: right;'>" + grandtotal.ToString("0.00") + "/-</td>");
                sb.Append("</tr>");
                if (!lstresult[0].IsCompanyBill && lstorder[0].IsCreditBill == false)
                {
                    sb.Append("<tr>");

                    if (chequeamount != 0)
                    {
                        sb.Append("<td colspan='2' style='font-weight:bold;font-size:10px;'>Cheque Amt </td>");
                        sb.Append("<td style='font-weight:bold;font-size:10px;;text-align: right;'>" + chequeamount.ToString("0.00") + "/-</td>");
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
                    if (granddiscount > 0)
                    {
                        sb.Append("<td style='font-size:10px;text-align: right;'>Discount</td>");
                        sb.Append("<td style='font-size:10px;text-align: right;'>" + granddiscount.ToString("0.00") + "/-</td>");
                    }
                    else
                    {
                        sb.Append("<td></td>");
                        sb.Append("<td></td>");
                    }
                    sb.Append("</tr>   ");
                }

                if (!lstresult[0].IsCompanyBill && lstorder[0].IsCreditBill == false)
                {
                    sb.Append("<tr>   ");
                    if (cardamount != 0.00)
                    {
                        sb.Append("<td colspan='2' style='font-weight:bold;font-size:10px;'>Card Amt</td>");
                        sb.Append("<td style='font-weight:bold;font-size:10px;text-align: right;'>" + cardamount.ToString("0.00") + "/-</td>");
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

                    sb.Append("</tr>");

                }

                if (!lstresult[0].IsCompanyBill && lstorder[0].IsCreditBill == false)
                {
                    sb.Append("<tr>");

                    if (bankamount == 0.00)
                    {
                        sb.Append("<td></td>");
                        sb.Append("<td></td>");
                        sb.Append("<td></td>");
                        sb.Append("<td></td>");
                        sb.Append("<td></td>");
                    }
                    else
                    {
                        sb.Append("<td colspan='2' style='font-weight:bold;font-size:10px;'>Bank Amt </td>");
                        sb.Append("<td style='font-weight:bold;font-size:10px;text-align: right;'>" + bankamount.ToString("0.00") + "/-</td>");
                        sb.Append("<td colspan='2'></td>");
                    }

                    sb.Append("<td style='font-size:10px;text-align: right;'>Collected Amt</td>");
                    sb.Append("<td style='font-size:10px;text-align: right;text-align: right;'>" + collectedamount.ToString("0.00") + "/-</td>");
                    //sb.Append(" <td style='font-size:10px;text-align: right;'>" + totalrecieved + ".00/-</td>   ");

                    sb.Append("</tr>");
                }

                if (!lstresult[0].IsCompanyBill && lstorder[0].IsCreditBill == false)
                {
                    if (lstdue.Count > 0)
                    {
                        for (int due = 0; due < lstdue.Count; due++)
                        {
                            sb.Append("<tr>");
                            sb.Append("<td></td>");
                            sb.Append("<td></td>");
                            sb.Append("<td></td>");
                            sb.Append("<td></td>");
                            sb.Append("<td></td>");
                            sb.Append("<td style='font-size:10px;text-align: right;'>Due Collected (Voucher No): " + lstdue[due].Due_VoucherID + "</td>");
                            sb.Append("<td style='font-size:10px;text-align: right;'>" + lstdue[due].Due_NetAmt + "/-</td>");
                            sb.Append("</tr>");
                        }
                    }

                    sb.Append("<tr>");
                    sb.Append("<td colspan='2'></td>");
                    sb.Append("<td></td>");
                    sb.Append("<td colspan='2'></td>");
                    if (pendingamount != 0)
                    {
                        sb.Append("<td style='font-size:10px;font-weight:bold;text-align: right;'>Due Amt</td>");
                        sb.Append("<td style='font-size:10px;text-align: right;'>" + pendingamount.ToString("0.00") + "/-</td>");
                    }
                    sb.Append("</tr>");

                    sb.Append("<tr>");
                    sb.Append("<td colspan='2'></td>");
                    sb.Append("<td></td>");
                    sb.Append("<td colspan='2'></td>");
                    if (RefundAmt != 0)
                    {
                        sb.Append("<td style='font-size:10px;text-align: right;'>Refund Amt</td>");
                        sb.Append("<td style='font-size:10px;text-align: right;'>" + RefundAmt.ToString("0.00") + "/-</td>");
                    }
                    sb.Append("</tr>");
                }

                if (!lstresult[0].IsCompanyBill && lstorder[0].IsCreditBill == false)
                {
                    sb.Append("<tr>");
                    sb.Append("<td></td>");
                    sb.Append("<td style='font-weight:bold;font-size:12px;'>Rupees &nbsp;&nbsp;&nbsp;" + NumberToWords.Amounttowords(totalrecieved) + " only </td>   ");
                    sb.Append("</tr>");
                }
                else if (lstresult[0].IsCompanyBill)
                {
                    sb.Append("<tr>");
                    sb.Append("<td style='font-size:10px;' colspan='4'>Credited to :  " + lstresult[0].GroupName + " <br /> ");
                    sb.Append("Staff Name : " + lstresult[0].FirstName + " " + lstresult[0].SecondName);
                    sb.Append("&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Staff ID : " + lstresult[0].StaffID + "</td>");
                    sb.Append("<td></td>");
                    sb.Append("<td></td>");
                    sb.Append("<td></td>");
                    sb.Append("</tr>");



                }

                sb.Append("<tr>");
                sb.Append("<td colspan='7' style='border-top:1px solid black'></td>");
                sb.Append("</tr>");

                sb.Append("</tbody>");
                sb.Append("</table>");

                if (lstorderCancel.Count > 0)
                {
                    double totalcancelledamount = 0;
                    sb.Append("<table style='width:95%' class='OrederReprint'>");
                    sb.Append("<tr>");
                    sb.Append("<td style='font-size:12px;font-weight:bold;'>Cancellation</td>");
                    sb.Append("</tr>");
                    sb.Append("<td colspan='7' style='border-top:1px solid black'></td>");
                    sb.Append("</tr>");
                    sb.Append("<tr>");
                    sb.Append("<td style='font-size:10px;'>SNo</td>");
                    sb.Append("<td colspan='2' style='font-size:10px;' >SERVICE</td>");
                    sb.Append("<td style='font-size:10px;width:40px;text-align: right;' >QTY</td>");
                    sb.Append("<td style='font-size:10px;padding-left:20px;' >REASON</td>");
                    sb.Append("<td style='font-size:10px;' >CANCELLED BY</td>");
                    sb.Append("<td style='font-size:10px;text-align:right;' >AMOUNT (Rs)</td>");
                    sb.Append("</tr>");
                    sb.Append("<tr>");
                    sb.Append(" <td colspan='7' style='border-top:1px solid black'></td>");
                    sb.Append("</tr>");
                    sb.Append("<tbody>");

                    for (int i = 0; i < lstorderCancel.Count; i++)
                    {
                        sb.Append("<tr style='height:1px'>");
                        sb.Append("<td style='width:10px;font-size:10px;' >" + (i + 1) + "</td>");
                        sb.Append("<td colspan='2' style='font-size:10px;'>" + lstorderCancel[i].TestName + "</td>");
                        sb.Append("<td style='width:10px;font-size:10px;text-align: right;'>" + lstorderCancel[i].Ordqty + " " + lstorderCancel[i].ServiceUom + "</td>");
                        sb.Append("<td style='font-size:10px;padding-left:20px;'>" + lstorderCancel[i].CancelReason + "</td>");
                        sb.Append("<td style='font-size:10px;'>" + Encrypt_Decrypt.Decrypt(lstorderCancel[i].UserName) + "</td>");
                        sb.Append("<td style='font-size:10px;text-align: right;' >" + lstorderCancel[i].Ordtotal + "</td>");
                        sb.Append("</tr>");

                    }

                    totalcancelledamount = Convert.ToDouble(lstorderCancel.Sum(a => a.Ordtotal));

                    sb.Append("<tr>");
                    sb.Append("<td colspan='7' style='border-top:1px solid black'></td>");
                    sb.Append("</tr>");

                    sb.Append("<tr>");
                    sb.Append("<td colspan='5' ></td>");
                    sb.Append("<td style='font-size:10px;'>Total Cancelled Amount </td>");
                    sb.Append("<td style='font-size:10px;text-align: right;'>" + totalcancelledamount + "</td>");
                    sb.Append("</tr>");

                    if (lstresult[0].IsCompanyBill)
                    {
                        sb.Append("<tr>");
                        sb.Append("<td style='font-size:10px;' colspan='3'>Debited to :  " + lstresult[0].GroupName + " <br />");
                        //sb.Append(" Rupees &nbsp;&nbsp;&nbsp;" + NumberToWords.Amounttowords(totalcancelledamount) + " only. <br /> ");
                        sb.Append("Staff Name : " + lstresult[0].FirstName + " " + lstresult[0].SecondName);
                        sb.Append("&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Staff ID : " + lstresult[0].StaffID + "</td>");
                        sb.Append("<td></td>");
                        sb.Append("<td></td>");
                        sb.Append("<td></td>");
                        sb.Append("<td></td>");
                        sb.Append("</tr>");
                    }

                }

                sb.Append("<table style='float: left;font-size:14px;width:60%' >");
                sb.Append("</tr>");
                sb.Append("<td colspan='2' style='font-size:12px;text-align:left;'><span style='color:red;font-weight:bold;'>*</span>&nbsp; The amount is only indicative and not directly applied to the line item</td>");
                sb.Append("<tr>");
                sb.Append("</table>");


                sb.Append("<table style='float: right;font-weight:bold;font-size:14px;width:30%' >");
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
