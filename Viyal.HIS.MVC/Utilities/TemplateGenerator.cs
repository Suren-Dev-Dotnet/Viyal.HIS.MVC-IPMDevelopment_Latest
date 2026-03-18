using BizLayer.Domain;
using BizLayer.Interface;
using BizLayer.Utilities;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Emr_web.Utilities
{
    public class TemplateGenerator
    {
        private static IErrorlog _errorlog;
        private static IWorkflowRepo _workflowRepo;
        private ILabsetupRepo _labsetupRepo;
        private ILoginRepo _loginRepo;
        private readonly IHospitalRepo _hospitalRepo;
        private ILicenceRepo _licenceRepo;
        public TemplateGenerator(IErrorlog errorlog, IWorkflowRepo workflowRepo, ILabsetupRepo labsetupRepo, IHospitalRepo hospitalRepo, ILoginRepo loginRepo, ILicenceRepo licenceRepo
          , IConfiguration configuration)
        {
            _workflowRepo = workflowRepo;
            _errorlog = errorlog;
            _labsetupRepo = labsetupRepo;
            _hospitalRepo = hospitalRepo;
            _loginRepo = loginRepo;
            _licenceRepo = licenceRepo;
        }
        public static string GetHTMLString(List<TestView> lstResult, List<ResultEntryInfo> lstTestInfo, List<ResultEntryInfo> lstMaster,
          List<ComboInfo> lstCombo, List<HospitalMaster> lstHospital, List<Patient> lstPatient,
          List<ResultEntryInfo> lstResultInfo, List<NumericResult> lstnumericResults, List<MachineMaster> lstMachine, List<ResultEntryInfo> lstPackageTestInfo)
        {
            var sb = new StringBuilder();
            var MainHeader = new StringBuilder();
            var PatientHeader = new StringBuilder();
            var ReportHeader = new StringBuilder();
            var ReportFooter = new StringBuilder();
            string html = "";
            //string PatientHeader = "";
            //string ReportHeader = "";
            //string ReportFooter = "";
            long LineHeight = 0;
            string OldDepartmentName = "";
            bool IsPageBreak = false;
            string Age = "";
            long ProfResults = 0;
            long ProfMinValues = 0;
            long ProfMaxValues = 0;
            //string LIS_RESULT_PARAGRAPH = "";
            decimal min = 0;
            decimal max = 0;
            decimal Pmin = 0;
            decimal Pmax = 0;
            string PResults = "";
            string PMinValues = "";
            string PMaxValues = "";
            string ImageRootPath = "";
            bool IsFooterNABL = false;
            try
            {
                ImageRootPath = $"{Directory.GetCurrentDirectory()}{@"\wwwroot\images"}";
                if (lstHospital.Count() > 0)
                {
                    var HospitalName = lstHospital[0].HospitalName;
                    var HospitalAddress = lstHospital[0].HospitalAddress;
                    var HospitalAddress1 = lstHospital[0].HospitalAddress1;
                    var HospitalMobileNo = lstHospital[0].HospitalMobileNo;
                    var HospitalLogoUrl = lstHospital[0].HospitalLogoUrl;
                    var OtherLogoUrl = lstHospital[0].OtherLogoUrl;
                    var HospitalEmail = lstHospital[0].HospitalEmail;
                    var HospitalWebsite = lstHospital[0].HospitalWebsite;

                    MainHeader.Append(@"<table style='width:100%;'>");
                    MainHeader.Append(@"<tr>");
                    MainHeader.Append(@"<td style = 'width:20%'>");
                    MainHeader.Append(@"<table>");
                    MainHeader.Append(@"<tr>");
                    MainHeader.Append(@"<td  style='border-left-color: white;border-right-color: white;border-top-color: white;'><img src='" + HospitalLogoUrl + "' width='90%' style='margin-left: 25px;'></td>");
                    MainHeader.Append(@"</tr>");
                    MainHeader.Append(@"</table>");
                    MainHeader.Append(@"</td>");
                    MainHeader.Append(@"<td style = 'width:60%'>");
                    MainHeader.Append(@"<table style='width:100%;'>");
                    MainHeader.Append(@"<tr>");
                    MainHeader.Append(@"<td style='text-align:center;font-size:30px;width:100%;'>" + HospitalName + "</td>");
                    MainHeader.Append(@"</tr>");
                    MainHeader.Append(@"<tr>");
                    MainHeader.Append(@"<td style='text-align:center;font-size:20px;width:100%;'>" + HospitalAddress + " " + HospitalAddress1 + "</td>");
                    //sb.Append (@"</tr>");
                    //sb.Append (@"<tr>");
                    //sb.Append (@"<td style='text-align:left;font-size:20px;'>" + HospitalAddress1 + "</td>");
                    MainHeader.Append(@"</tr>");
                    MainHeader.Append(@"<tr>");
                    MainHeader.Append(@"<td style='text-align:center;font-size:20px;width:100%;'>Phone: " + HospitalMobileNo + "</td>");
                    MainHeader.Append(@"</tr>");
                    //if (HospitalEmail != "" || HospitalWebsite != "") {
                    if (HospitalEmail != "")
                    {
                        MainHeader.Append(@"<tr>");
                        MainHeader.Append(@"<td style='text-align:center;font-size:20px;width:100%;'>");
                        MainHeader.Append(@"Email: " + HospitalEmail);
                        MainHeader.Append(@"</td>");
                        MainHeader.Append(@"</tr>");
                    }
                    if (HospitalWebsite != "")
                    {
                        MainHeader.Append(@"<tr>");
                        MainHeader.Append(@"<td style='text-align:center;font-size:20px;width:100%;'>");
                        MainHeader.Append(@"Website: " + HospitalWebsite);
                        MainHeader.Append(@"</td>");
                        MainHeader.Append(@"</tr>");
                    }
                    var NABL = false;
                    MainHeader.Append(@"</table>");
                    MainHeader.Append(@"</td>");
                    MainHeader.Append(@"<td style = 'width:20%'>");
                    MainHeader.Append(@"<table> ");
                    MainHeader.Append(@"<tr>");
                    for (int PCHeader = 0; PCHeader < lstMaster.Count(); PCHeader++)
                    {
                        var IsNABL = lstMaster[PCHeader].IsNABL;
                        var IsProfile = lstMaster[PCHeader].IsProfile;
                        var IsPackage = lstMaster[PCHeader].IsPackage;
                        if (IsNABL == true)
                        {
                            NABL = true;
                            break;
                        }

                        if (IsProfile == true)
                        {
                            for (int PCDeatils = 0; PCDeatils < lstMaster.Count(); PCDeatils++)
                            {
                                IsNABL = lstMaster[PCDeatils].IsNABL;
                                if (IsNABL == true)
                                {
                                    NABL = true;
                                    break;
                                }
                            }
                        }
                        if (IsNABL == true)
                        {
                            break;
                        }
                    }
                    if (NABL == true)
                    {
                        MainHeader.Append(@"<td  style='border-left-color: white;border-right-color: white;border-top-color: white;'><img  src='" + ImageRootPath + "\\NABL.png' width='60%' style='margin-left: 25px;'></td>");
                        IsFooterNABL = true;
                    }
                    else
                    {
                        MainHeader.Append(@"<td  style='border-left-color: white;border-right-color: white;border-top-color: white;'><img  src='" + OtherLogoUrl + "' width='80%' style='margin-left: 25px;'></td>");
                        IsFooterNABL = false;
                    }

                    MainHeader.Append(@"</tr>");
                    MainHeader.Append(@"</table>");
                    MainHeader.Append(@"</td>");
                    MainHeader.Append(@"</tr>");
                    MainHeader.Append(@"<tr>");
                    MainHeader.Append(@"<td colspan='3' style='font-weight: bold;border-top: solid 1px black;'></td>");
                    MainHeader.Append(@"</tr>");
                    MainHeader.Append(@"</table>");


                    sb.Append(MainHeader.ToString());

                    if (lstPatient.Count() > 0)
                    {
                        if (lstMaster.Count() > 0)
                        {


                            var AgeYear = lstPatient[0].AgeYear;
                            var AgeMonth = lstPatient[0].AgeMonth;
                            var AgeDay = lstPatient[0].AgeDay;
                            var DoctorName = lstPatient[0].DoctorName;
                            long OrderID = lstPatient[0].OrderID;
                            string PatientID = lstPatient[0].PatientID;
                            string RefferedDoctor = lstPatient[0].RefferedDoctor;
                            if (DoctorName == null)
                            {
                                DoctorName = "";
                            }
                            if (AgeYear == 0 /*|| AgeYear == null*/)
                            {
                                AgeYear = 0;

                                Age += AgeYear + "Y/";
                            }
                            else
                                Age = AgeYear + "Y/";
                            if (AgeMonth == 0 /*|| AgeMonth == null*/)
                            {
                                AgeMonth = 0;
                                Age += AgeMonth + "M/";
                            }
                            else
                                Age += AgeMonth + "M/";
                            if (AgeDay == 0 /*|| AgeDay == null*/)
                            {
                                AgeDay = 0;
                                Age += AgeDay + "D";
                            }
                            else
                                Age += AgeDay + "D";
                            string Name = lstPatient[0].FirstName;
                            if (lstPatient[0].SecondName != null)
                            {
                                Name = Name + lstPatient[0].SecondName;
                            }
                        }


                        PatientHeader.Append(@"<table style='font-size: 12px;font-weight: 500;'>");
                        //font-family:'Helvetica Neue', 'Helvetica','Arial',sans-serif,'-apple-system','BlinkMacSystemFont';
                        PatientHeader.Append(@"<tr><td style='width:196px !important;font-weight:bold;'>Patient Name</td><td>:</td><td style='width:341px !important;'>" + lstPatient[0].FirstName + "</td>");
                        PatientHeader.Append(@"<td style='width:196px !important;font-weight:bold;'>UHID</td><td>:</td><td style='width:341px !important;'>" + lstPatient[0].PatientID + "</td></tr>");
                        //PatientHeader.Append(@"<tr><td style='font-weight:bold;'>Doctor</td><td>:</td><td style='width:341px !important;'>" + lstPatient[0].DoctorName + "</td>");
                        PatientHeader.Append(@"<tr>");
                        PatientHeader.Append(@"<tr><td style='font-weight:bold;'>SampleId</td><td>:</td><td style='width:341px !important;'>" + lstPatient[0].OrderID + "</td>");
                        PatientHeader.Append(@"<td style='font-weight:bold;'>Age/Sex</td><td>:</td><td style='width:341px !important;'>" + Age + " /" + lstPatient[0].Gender + "</td></tr>");
                        PatientHeader.Append(@"</tr>");
                        PatientHeader.Append(@"<tr><td style = 'font-weight:bold;' > Collected </ td >< td >:</ td >< td style = 'width:341px !important;' > " + lstMaster[0].CollectedDatetime + " </ td >");
                        PatientHeader.Append(@"<td style='font-weight:bold;'>Reported</td><td>:</td><td style='width:341px !important;'>" + lstMaster[0].ReportedDatetime + "</td>");
                        PatientHeader.Append(@"</tr>");
                        PatientHeader.Append(@"<tr>");

                        if (lstPatient[0].RefferedDoctor != "")
                        {
                            PatientHeader.Append(@"<td style='font-weight:bold;'>Referred By </td><td>:</td><td style='width:341px !important;'>" + lstPatient[0].RefferedDoctor + "</td>");

                            if (lstPatient[0].AadharNo != "" && lstPatient[0].Passport != "")
                            {
                                PatientHeader.Append(@"<td style='font-weight:bold;'> Aadhar </td><td>:</td><td style='width:341px !important;'>" + lstPatient[0].AadharNo + "</td>");
                                PatientHeader.Append(@"</tr>");
                                PatientHeader.Append(@"<tr>");
                                PatientHeader.Append(@"<td style='font-weight:bold;'> Passport </td><td>:</td><td style='width:341px !important;'>" + lstPatient[0].Passport + "</td>");
                            }
                            else
                            {
                                if (lstPatient[0].AadharNo != "")
                                {
                                    PatientHeader.Append(@"<td style='font-weight:bold;'> Passport </td><td>:</td><td style='width:341px !important;'>" + lstPatient[0].AadharNo + "</td>");
                                }
                                if (lstPatient[0].Passport != "")
                                {
                                    PatientHeader.Append(@"<td style='font-weight:bold;'> Passport </td><td>:</td><td style='width:341px !important;'>" + lstPatient[0].Passport + "</td>");
                                }
                            }
                            PatientHeader.Append(@"</tr>");
                        }
                        else
                        {
                            PatientHeader.Append(@"<tr>");
                            if (lstPatient[0].AadharNo != "")
                                PatientHeader.Append(@"<td style='font-weight:bold;'> Aadhar </td><td>:</td><td style='width:341px !important;'>" + lstPatient[0].AadharNo + "</td>");
                            else if (lstPatient[0].Passport != "")
                                PatientHeader.Append(@"<td style='font-weight:bold;'> Passport </td><td>:</td><td style='width:341px !important;'>" + lstPatient[0].Passport + "</td>");

                            PatientHeader.Append(@"</tr>");
                        }

                        PatientHeader.Append(@"</table>");
                        PatientHeader.Append(@"<br />");
                        sb.Append(PatientHeader.ToString());
                        ReportHeader.Append(@"<table style='width:100%;font-size: 12px;font-weight: 500;'>");
                        ReportHeader.Append(@"<thead>");
                        ReportHeader.Append(@"<tr><td colspan='5' style ='border-top:1px solid black'></td ></tr>");
                        ReportHeader.Append(@"<tr>");
                        ReportHeader.Append(@"<td style='font-weight:bold;'>INVESTIGATION</td>");
                        ReportHeader.Append(@"<td style='font-weight:bold;'>RESULT</td>");
                        ReportHeader.Append(@"<td style='font-weight:bold;'>UNITS</td>");
                        ReportHeader.Append(@"<td style='font-weight:bold;'>REFERENCE RANGE</td>");
                        ReportHeader.Append(@"<td style='font-weight:bold;'>COMMENTS</td>");
                        ReportHeader.Append(@"</tr>");
                        ReportHeader.Append(@"<tr><td colspan='5' style ='border-top:1px solid black'></td ></tr>");
                        ReportHeader.Append(@"</thead>");
                        ReportHeader.Append(@"<tbody style='border-top: 100px solid transparent;'>");
                        sb.Append(ReportHeader.ToString());

                        ReportFooter.Append(@"<tfoot style='position: fixed;bottom:0;'>");
                        ReportFooter.Append(@"<tr>");
                        ReportFooter.Append(@"<td colspan='5' style='border-top:40px solid transparent;' ></td>");
                        ReportFooter.Append(@"</tr>");
                        ReportFooter.Append(@"<tr>");
                        ReportFooter.Append(@"<td>");
                        ReportFooter.Append(@"<table style='width:100%;'>");
                        ReportFooter.Append(@"<tr>");
                        if (IsFooterNABL == true)
                        {
                            ReportFooter.Append(@"<td colspan='5' style='font-weight:bold;font-size:11px;'><img src='" + ImageRootPath + "\\NABL.png' style='width:25px; height: 25px;vertical-align: middle;' /> Test Is NABL Accredited </td>");
                            ReportFooter.Append(@"</tr>");
                            ReportFooter.Append(@"<tr>");
                            ReportFooter.Append(@"<td colspan='5' style='border-top:15px solid transparent;' ></td>");
                            ReportFooter.Append(@"</tr>");
                        }
                        else
                        {
                            ReportFooter.Append(@"<td></td>");
                            ReportFooter.Append(@"</tr>");
                        }
                        ReportFooter.Append(@"</table>");
                        ReportFooter.Append(@"</td>");
                        ReportFooter.Append(@"</tr>");
                        ReportFooter.Append(@"<tr>");
                        ReportFooter.Append(@"<td><img src='" + lstMaster[0].QRCodeImg + "' style='width:100px;height:100px;' /></td>");
                        ReportFooter.Append(@"<td style='font-size:14px;font-weight:bold;margin-left:25px;width:180px;'>");
                        ReportFooter.Append(@"<img  src='' style='width:60%;'/> </br>");
                        ReportFooter.Append(@"Test Done By : " + lstMaster[0].LIS_VERIFYBY + "");
                        ReportFooter.Append(@"</td>");
                        ReportFooter.Append(@"<td style='font-size:14px;font-weight:bold;margin-left:25px;width:180px;'>");
                        ReportFooter.Append(@"<img  src='' style='width:60%;'/> </br>");
                        ReportFooter.Append(@"Authorized By : " + lstMaster[0].LIS_VERIFYBY + "");
                        ReportFooter.Append(@"</td>");
                        if (lstPatient[0].DoctorName != "")
                        {
                            //ReportFooter += "<td>";
                            //ReportFooter += "<table>";

                            if (lstPatient[0].DoctorSignatureUrl != "")
                            {
                                ReportFooter.Append(@"<td style='text-align:right;font-size:14px;font-weight:bold;width:280px;margin-left: 25px;'>");
                                ReportFooter.Append(@"<img  src='" + lstPatient[0].DoctorSignatureUrl + "' style='width:60%;'/> </br>");
                                ReportFooter.Append(@"Reporting Doctor : " + lstPatient[0].DoctorName + "");
                                ReportFooter.Append(@"</td>");
                            }
                            //ReportFooter += "<tr>";
                            ReportFooter.Append(@"<td ></td>");
                            //ReportFooter += "</tr>";
                            //ReportFooter += "</table>";
                            //ReportFooter += "</td>";
                        }
                        else
                        {
                            ReportFooter.Append(@"<td></td>");
                        }
                        ReportFooter.Append(@"</tr>");

                        ReportFooter.Append(@"</tfoot>");
                        ReportFooter.Append(@"</table>");


                        for (int PCHeader = 0; PCHeader < lstMaster.Count(); PCHeader++)
                        {
                            LineHeight = LineHeight + 1;
                            var TestId = lstMaster[PCHeader].TestId;
                            var TestName = lstMaster[PCHeader].TestName;
                            bool IsProfile = lstMaster[PCHeader].IsProfile;
                            bool IsPackage = lstMaster[PCHeader].IsPackage;
                            var HeaderProfile = lstMaster[PCHeader].LIS_ProfileID;
                            var TestUom = lstMaster[PCHeader].TestUom;
                            var TestProperty = lstMaster[PCHeader].TestProperty;
                            var DepartmentName = lstMaster[PCHeader].DepartmentName;
                            var ResultValue = lstMaster[PCHeader].ResultValue;
                            string Comments = lstMaster[PCHeader].Comments;
                            string Result = lstMaster[PCHeader].LIS_RESULT;
                            string MinValue = lstMaster[PCHeader].MinValue;
                            string MaxValue = lstMaster[PCHeader].MaxValue;
                            string LIS_RESULT_PARAGRAPH = lstMaster[PCHeader].LIS_RESULT_PARAGRAPH;

                            if (MinValue != "" && MaxValue != null)
                            {
                                min = Convert.ToDecimal(MinValue);

                            }
                            if (MaxValue != "" && MaxValue != null)
                            {
                                max = Convert.ToDecimal(MaxValue);

                            }
                            if (TestProperty == "Numeric" || TestProperty == "Decimal")
                            {
                                long Results = 0;
                                long MinValues = 0;
                                long MaxValues = 0;
                                Results = Convert.ToInt64(Result);
                                MinValues = Convert.ToInt64(min);
                                MaxValues = Convert.ToInt64(max);
                            }
                            var IsNABL = lstMaster[PCHeader].IsNABL;
                            if (LIS_RESULT_PARAGRAPH == null)
                                LIS_RESULT_PARAGRAPH = "";
                            if (Result == null)
                                Result = "";
                            if (TestUom == null)
                                TestUom = "";

                            if (DepartmentName != OldDepartmentName)
                            {
                                OldDepartmentName = DepartmentName;
                                sb.Append(@"<tr>");
                                sb.Append(@"<td colspan='5' style='font-size:11px; font-weight:bold;'>" + DepartmentName + "</td>");
                                sb.Append(@"</tr>");
                            }
                            if (IsProfile == true)
                            {

                                sb.Append(@"<tr>");
                                if (IsNABL)
                                {
                                    sb.Append(@"<td colspan='5' style='font-weight:bold;font-size:11px;'><img src='/images/NABL.png' style='width:10px; height: 20px;vertical-align: middle;' />" + TestName + "</td>");
                                }
                                else
                                {
                                    sb.Append(@"<td  style='font-weight:bold;font-size:11px;'>" + TestName + "</td>");
                                }
                                sb.Append(@"</tr>");

                                for (int PCDeatils = 0; PCDeatils < lstTestInfo.Count(); PCDeatils++)
                                {
                                    LineHeight = LineHeight + 1;
                                    var DetailsProfile = lstTestInfo[PCDeatils].LIS_ProfileID;
                                    long TestIds = lstTestInfo[PCDeatils].TestId;
                                    var ProfileTestName = lstTestInfo[PCDeatils].TestName;
                                    var TestUoms = lstTestInfo[PCDeatils].TestUom;
                                    var TestPropertys = lstTestInfo[PCDeatils].TestProperty;
                                    var DepartmentNames = lstTestInfo[PCDeatils].DepartmentName;
                                    string ResultValues = lstTestInfo[PCDeatils].ResultValue;
                                    string Commentss = lstTestInfo[PCDeatils].Comments;
                                    string P_LIS_RESULT_PARAGRAPH = lstTestInfo[PCDeatils].LIS_RESULT_PARAGRAPH;
                                    PResults = lstTestInfo[PCDeatils].LIS_RESULT;
                                    PMinValues = lstTestInfo[PCDeatils].MinValue;
                                    PMaxValues = lstTestInfo[PCDeatils].MaxValue;
                                    if (PMinValues != "" && PMinValues != null)
                                    {
                                        Pmin = Convert.ToDecimal(PMinValues);

                                    }
                                    if (PMaxValues != "" && PMaxValues != null)
                                    {
                                        Pmax = Convert.ToDecimal(PMinValues);

                                    }

                                    if (TestPropertys == "Numeric" || TestPropertys == "Decimal")
                                    {
                                        ProfResults = Convert.ToInt32(lstTestInfo[PCDeatils].LIS_RESULT);
                                        ProfMinValues = Convert.ToInt32(Pmin);
                                        ProfMaxValues = Convert.ToInt32(Pmax);
                                    }
                                    if (P_LIS_RESULT_PARAGRAPH == null)
                                    {
                                        P_LIS_RESULT_PARAGRAPH = "";
                                    }
                                    if (PResults == null)
                                        PResults = "";
                                    if (TestUoms == null)
                                        TestUoms = "";


                                    if (HeaderProfile == DetailsProfile)
                                    {
                                        if (TestPropertys == "Paragraph")
                                        {
                                            sb.Append(@"<tr>");
                                            sb.Append(@"<td>" + ProfileTestName + "</td>");
                                            sb.Append(@"</tr>");
                                            sb.Append(@"<tr>");
                                            sb.Append(@"<td colspan='5'>");
                                            sb.Append(@LIS_RESULT_PARAGRAPH);
                                            sb.Append(@"</td>");
                                            sb.Append(@"</tr>");
                                        }
                                        else
                                        {
                                            sb.Append(@"<tr>");
                                            sb.Append(@"<td>" + ProfileTestName + "</td>");
                                            if (TestPropertys == "Numeric" || TestPropertys == "Decimal")
                                            {
                                                if (ProfResults < ProfMinValues)
                                                {
                                                    sb.Append(@"<td>" + PResults + "</td>");
                                                    //  <img src='"+ ImageRootPath + "\\Low Abnormal-24 (2).png' style='width: 15px; height: 15px;vertical-align: middle;'>
                                                }
                                                else if (ProfResults > ProfMaxValues)
                                                {
                                                    sb.Append(@"<td>" + PResults + "</td>");
                                                    //  <img src='"+ ImageRootPath + "\\High Abnormal-24.png' style='width: 15px; height: 15px;vertical-align: middle;'>
                                                }
                                                else
                                                {
                                                    sb.Append(@"<td>" + PResults + "</td>");
                                                }
                                            }
                                            else
                                            {
                                                sb.Append(@"<td>" + PResults + "</td>");
                                            }

                                            sb.Append(@"<td>" + TestUoms + "</td>");
                                            sb.Append(@"<td>" + ResultValues + "</td>");
                                            sb.Append(@"<td>" + Commentss + "</td>");
                                            sb.Append(@"</tr>");
                                        }
                                    }

                                    if (LineHeight % 64 == 0 && LineHeight != 0)
                                    {
                                        sb.Append(@"</tbody>");
                                        sb.Append(ReportFooter.ToString());
                                        sb.Append(@"<div style='page-break-after: always;'></div>");
                                        sb.Append(MainHeader.ToString());
                                        sb.Append(PatientHeader.ToString());
                                        sb.Append(ReportHeader.ToString());
                                        IsPageBreak = true;
                                    }
                                    else
                                    {
                                        IsPageBreak = false;
                                    }
                                }
                            }
                            //else if (IsPackage == true)
                            //{
                            //    sb.Append(@"<tr>");
                            //    sb.Append(@"<td  style='font-weight:bold;font-size:11px;'>" + TestName + "</td>");
                            //    sb.Append(@"</tr>");
                            //    for (int PCDeatils = 0; PCDeatils < lstTestInfo.Count(); PCDeatils++)
                            //    {
                            //        LineHeight = LineHeight + 1;
                            //    }
                            //}
                            else if (IsPackage == true)
                            {
                                html += "<tr>";
                                html += "<td colspan='5' style='font-weight:bold;font-size:14px;'>" + TestName + "</td>";
                                html += "</tr>";
                                for (int PCDeatils = 0; PCDeatils < lstPackageTestInfo.Count; PCDeatils++)
                                {
                                    LineHeight = LineHeight + 1;
                                    var PackageID = lstPackageTestInfo[PCDeatils].LIS_PackageID;
                                    var Pack_TestId = lstPackageTestInfo[PCDeatils].TestId;
                                    var PackageTestName = lstPackageTestInfo[PCDeatils].TestName;
                                    var Pack_TestUom = lstPackageTestInfo[PCDeatils].TestUom;
                                    var Pack_TestProperty = lstPackageTestInfo[PCDeatils].TestProperty;
                                    var Pack_DepartmentName = lstPackageTestInfo[PCDeatils].DepartmentName;
                                    var Pack_ResultValue = lstPackageTestInfo[PCDeatils].ResultValue;
                                    var Pack_Comments = lstPackageTestInfo[PCDeatils].Comments;
                                    var Pack_Result = lstPackageTestInfo[PCDeatils].LIS_RESULT;
                                    var Pack_MinValue = lstPackageTestInfo[PCDeatils].MinValue;
                                    var Pack_MaxValue = lstPackageTestInfo[PCDeatils].MaxValue;
                                    var Pack_IsNABL = lstPackageTestInfo[PCDeatils].IsNABL;
                                    if (TestProperty == "Numeric" || TestProperty == "Decimal")
                                    {
                                        Result = lstPackageTestInfo[PCDeatils].LIS_RESULT;
                                        MinValue = lstPackageTestInfo[PCDeatils].MinValue;
                                        MaxValue = lstPackageTestInfo[PCDeatils].MaxValue;
                                    }
                                    if (Result == null)
                                        Result = "";
                                    if (TestUom == null)
                                        TestUom = "";
                                    var ProfileID = lstPackageTestInfo[PCDeatils].LIS_ProfileID;
                                    if (ProfileID != 0)
                                    {
                                        html += "<tr>";
                                        html += "<td colspan='5' style='font-weight:bold;font-size:14px;'>" + PackageTestName + "</td>";
                                        html += "</tr>";
                                        List<ResultEntryInfo> tData = GetProfileTestMinMaxDetails(ProfileID, lstPatient[0].OrderID, lstPatient[0].VisitID, lstHospital[0].HospitalID);
                                        if (tData.Count() > 0)
                                        {
                                            for (var j = 0; j < tData.Count(); j++)
                                            {
                                                LineHeight = LineHeight + 1;
                                                var DetailsProfile = tData[j].LIS_ProfileID;
                                                var PPTestId = tData[j].TestId;
                                                var ProfileTestName = tData[j].TestName;
                                                var PPTestUom = tData[j].TestUom;
                                                var PPTestProperty = tData[j].TestProperty;
                                                var PPDepartmentName = tData[j].DepartmentName;
                                                var PPResultValue = tData[j].ResultValue;
                                                var PPComments = tData[j].Comments;
                                                var PPResult = tData[j].LIS_RESULT;
                                                var PPMinValue = tData[j].MinValue;
                                                var PPMaxValue = tData[j].MaxValue;
                                                var PPLIS_RESULT_PARAGRAPH = tData[j].LIS_RESULT_PARAGRAPH;
                                                var Pa_Pro_IsNABL = tData[j].IsNABL;
                                                if (TestProperty == "Numeric" || TestProperty == "Decimal")
                                                {
                                                    Result = tData[j].LIS_RESULT;
                                                    MinValue = tData[j].MinValue;
                                                    MaxValue = tData[j].MaxValue;
                                                }
                                                if (Result == null)
                                                    Result = "";
                                                if (TestUom == null)
                                                    TestUom = "";
                                                if (LIS_RESULT_PARAGRAPH == null)
                                                {
                                                    LIS_RESULT_PARAGRAPH = "";
                                                }
                                                if (ProfileID == DetailsProfile)
                                                {
                                                    if (TestProperty == "Paragraph")
                                                    {
                                                        //var numLines = LIS_RESULT_PARAGRAPH.text.Split('\n').Length;

                                                        //var lines = LIS_RESULT_PARAGRAPH.split("\n");
                                                        //alert(lines.length);

                                                        //var lines = LIS_RESULT_PARAGRAPH.split(/\r\n|\r|\n/).length;
                                                        //alert(lines);

                                                        html += "<tr>";
                                                        html += "<td>" + ProfileTestName + "</td>";
                                                        html += "</tr>";
                                                        html += "<tr>";
                                                        html += "<td colspan='5'>";
                                                        html += LIS_RESULT_PARAGRAPH;
                                                        html += "</td>";
                                                        html += "</tr>";
                                                    }
                                                    else
                                                    {
                                                        html += "<tr>";
                                                        if (Pa_Pro_IsNABL)
                                                        {
                                                            html += "<td style='font-size:14px;'><img src='/images/NABL.png' style='width: 20px; height: 20px;vertical-align: middle;' />" + ProfileTestName + "</td>";
                                                        }
                                                        else
                                                        {
                                                            html += "<td style='font-size:14px;'>" + ProfileTestName + "</td>";
                                                        }
                                                        if (TestProperty == "Numeric" || TestProperty == "Decimal")
                                                        {
                                                            if (Convert.ToDecimal(Result) < Convert.ToDecimal(MinValue))
                                                            {
                                                                html += "<td >" + Result + "</td>";
                                                                //  <img src='" + rootUrl + "/Images/Low Abnormal-24 (2).png' style='width: 15px; height: 15px;vertical-align: middle;'>
                                                            }
                                                            else if (Convert.ToDecimal(Result) > Convert.ToDecimal(MaxValue))
                                                            {
                                                                html += "<td>" + Result + "</td>";
                                                                //  <img src='" + rootUrl + "/Images/High Abnormal-24.png' style='width: 15px; height: 15px;vertical-align: middle;'>
                                                            }
                                                            else
                                                            {
                                                                html += "<td>" + Result + "</td>";
                                                            }
                                                        }
                                                        else
                                                        {
                                                            html += "<td>" + Result + "</td>";
                                                        }

                                                        html += "<td>" + TestUom + "</td>";
                                                        html += "<td>" + ResultValue + "</td>";
                                                        html += "<td>" + Comments + "</td>";
                                                        html += "</tr>";
                                                    }
                                                }

                                                if (LineHeight % 21 == 0 && LineHeight != 0)
                                                {
                                                    html += "</tbody>";
                                                    html += ReportFooter;
                                                    html += "<div style='page-break-after: always;'></div>";
                                                    html += MainHeader;
                                                    html += PatientHeader;
                                                    html += ReportHeader;
                                                    IsPageBreak = true;
                                                }
                                                else
                                                {
                                                    IsPageBreak = false;
                                                }
                                            }
                                        }
                                        html += "<tr></tr>";
                                    }
                                    else
                                    {
                                        html += "<tr>";
                                        if (IsNABL)
                                        {
                                            html += "<td style='font-size:12px;'><img src='/images/NABL.png' style='width: 20px; height: 20px;vertical-align: middle;' />" + PackageTestName + "</td>";
                                        }
                                        else
                                        {
                                            html += "<td style='font-size:12px;'>" + PackageTestName + "</td>";
                                        }
                                        if (TestProperty == "Numeric" || TestProperty == "Decimal")
                                        {
                                            if (Convert.ToDecimal(Result) < Convert.ToDecimal(MinValue))
                                            {
                                                html += "<td>" + Result + "</td>";
                                                //  <img src='" + rootUrl + "/Images/Low Abnormal-24 (2).png' style='width: 15px; height: 15px;vertical-align: middle;'>
                                            }
                                            else if (Convert.ToDecimal(Result) > Convert.ToDecimal(MaxValue))
                                            {
                                                html += "<td>" + Result + "</td>";
                                                //  <img src='" + rootUrl + "/Images/High Abnormal-24.png' style='width: 15px; height: 15px;vertical-align: middle;'>
                                            }
                                            else
                                            {
                                                html += "<td>" + Result + "</td>";
                                            }
                                        }
                                        else
                                        {
                                            html += "<td>" + Result + "</td>";
                                        }
                                        html += "<td>" + TestUom + "</td>";
                                        html += "<td>" + ResultValue + "</td>";
                                        html += "<td>" + Comments + "</td>";
                                        html += "</tr>";
                                    }
                                }
                                html += "<tr></tr>";

                                if (LineHeight % 21 == 0 && LineHeight != 0)
                                {
                                    html += "</tbody>";
                                    html += ReportFooter;
                                    html += "<div style='page-break-after: always;'></div>";
                                    html += MainHeader;
                                    html += PatientHeader;
                                    html += ReportHeader;
                                    IsPageBreak = true;
                                }
                                else
                                {
                                    IsPageBreak = false;
                                }
                            }
                            else
                            {
                                if (TestProperty == "Paragraph")
                                {
                                    sb.Append(@"<tr>");
                                    sb.Append(@"<td>" + TestName + "</td>");
                                    sb.Append(@"</tr>");
                                    sb.Append(@"<tr>");
                                    sb.Append(@"<td colspan='5'>");
                                    sb.Append(@LIS_RESULT_PARAGRAPH);
                                    sb.Append(@"</td>");
                                    sb.Append(@"</tr>");
                                }
                                else
                                {
                                    sb.Append(@"<tr>");
                                    if (IsNABL)
                                    {
                                        sb.Append(@"<td><img src='/images/NABL.png' style='width: 20px; height: 20px;vertical-align: middle;' />" + TestName + "</td>");
                                    }
                                    else
                                    {
                                        sb.Append(@"<td>" + TestName + "</td>");
                                    }
                                    if (TestProperty == "Numeric" || TestProperty == "Decimal")
                                    {
                                        if (ProfResults < ProfMinValues)
                                        {
                                            sb.Append(@"<td>" + Result + "</td>");
                                            //  <img src='"+ ImageRootPath + "\\Low Abnormal-24 (2).png' style='width: 15px; height: 15px;vertical-align: middle;'>
                                        }
                                        else if (ProfResults > ProfMaxValues)
                                        {
                                            sb.Append(@"<td>" + Result + "</td>");
                                            //  <img src='"+ ImageRootPath + "\\High Abnormal-24.png' style='width: 15px; height: 15px;vertical-align: middle;'>
                                        }
                                        else
                                        {
                                            sb.Append(@"<td>" + Result + "</td>");
                                        }
                                    }
                                    else
                                    {
                                        sb.Append(@"<td>" + Result + "</td>");
                                    }
                                    sb.Append(@"<td>" + TestUom + "</td>");
                                    sb.Append(@"<td>" + ResultValue + "</td>");
                                    sb.Append(@"<td>" + Comments + "</td>");
                                    sb.Append(@"</tr>");
                                }
                            }
                            if (!IsPageBreak)
                            {
                                if (LineHeight % 24 == 0 && LineHeight != 0)
                                {
                                    sb.Append(@"</tbody>");
                                    sb.Append(@"</table>");
                                    sb.Append(@ReportFooter);
                                    sb.Append(@"<div style='page-break-after: always;'></div>");
                                    sb.Append(@MainHeader);
                                    sb.Append(@PatientHeader);
                                    sb.Append(@ReportHeader);
                                    IsPageBreak = true;
                                }
                                else
                                {
                                    IsPageBreak = false;
                                }

                            }
                        }
                    }
                    sb.Append(@"<tr>");
                    sb.Append(@"<td colspan='5' style='border-top:50px solid transparent;'></td>");
                    sb.Append(@"</tr>");
                    sb.Append(@"<tr>");
                    sb.Append(@"<td style='border-left-color: white;border-right-color: white;border-top-color: white;float:left;'><img src='" + lstHospital[0].HospitalSealUrl + "' width='35%' style='float:left;margin-left: 25px;'></td>");
                    sb.Append(@"</tr>");
                    sb.Append(@"<tr>");
                    sb.Append(@"<td colspan='5' style='text-align:center;' >End Of Report</td>");
                    sb.Append(@"</tr>");
                    sb.Append(@"<tr>");
                    sb.Append(@"<td colspan='5' style='border-top:1px dotted black;' ></td>");
                    sb.Append(@"</tr>");
                    sb.Append(@"</tbody>");
                    if (!IsPageBreak)
                    {
                        sb.Append(@ReportFooter);
                    }
                    //sb.Append(@"</table>");

                }
            }
            catch (Exception ex)
            {

            }

            return sb.ToString();
        }

        public static List<ResultEntryInfo> GetProfileTestMinMaxDetails(int ProfileID, long OrderID, string VisitID, long HospitalID)
        {
            List<ResultEntryInfo> lstTestInfo = new List<ResultEntryInfo>();
            List<Patient> lstPatient = new List<Patient>();
            try
            {
                lstPatient = _workflowRepo.GetPatientDetailsByOrderID(OrderID, VisitID);
                string Genders = lstPatient[0].Gender;
                int AgeYear = Convert.ToInt32(lstPatient[0].AgeYear);
                int AgeMonth = Convert.ToInt32(lstPatient[0].AgeMonth);
                int AgeDays = Convert.ToInt32(lstPatient[0].AgeDay);
                List<ResultEntryInfo> entryInfos = new List<ResultEntryInfo>();
                List<long> lstcheckresult = new List<long>();
                entryInfos = _workflowRepo.GetPrintTestByProfileID(ProfileID, OrderID.ToString(), HospitalID);
                if (entryInfos.Count > 0)
                {
                    for (int i = 0; i < entryInfos.Count; i++)
                    {
                        List<ResultEntryInfo> lstResultInfo = new List<ResultEntryInfo>();
                        long TestID = entryInfos[i].TestId;
                        string Sex = entryInfos[i].Gender;
                        string Method = entryInfos[i].Method;
                        lstResultInfo = _workflowRepo.GetTestReults(TestID, OrderID);
                        string LIS_RESULTS = null;
                        string LIS_RESULT_PARAGRAPHS = null;
                        if (lstResultInfo.Count > 0)
                        {
                            LIS_RESULTS = lstResultInfo[0].LIS_RESULT;
                            LIS_RESULT_PARAGRAPHS = lstResultInfo[0].LIS_RESULT_PARAGRAPH;
                            entryInfos[i].LIS_RESULT = LIS_RESULTS;
                            entryInfos[i].LIS_RESULT_PARAGRAPH = LIS_RESULT_PARAGRAPHS;
                        }
                        if (LIS_RESULTS == null || LIS_RESULTS == "")
                        {
                            if (LIS_RESULT_PARAGRAPHS == null || LIS_RESULT_PARAGRAPHS == "")
                            {
                                lstcheckresult.Add(TestID);
                            }
                        }
                        List<ReferenceValueMappings> referenceValues = _workflowRepo.GetRefRangeByTestId(TestID, Genders, Method);
                        List<RefMinMaxInfo> refMinMaxInfos = GetResult(referenceValues, AgeYear, AgeMonth, AgeDays, Genders);
                        if (refMinMaxInfos.Count > 0)
                        {
                            if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue) && !string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                                entryInfos[i].ResultValue = refMinMaxInfos[0].MinValue + " - " + refMinMaxInfos[0].MaxValue;
                            else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MinValue))
                                entryInfos[i].ResultValue = refMinMaxInfos[0].MinCondition + refMinMaxInfos[0].MinValue;
                            else if (!string.IsNullOrWhiteSpace(refMinMaxInfos[0].MaxValue))
                                entryInfos[i].ResultValue = refMinMaxInfos[0].Maxcondition + refMinMaxInfos[0].MaxValue;
                            else
                                entryInfos[i].ResultValue = "";

                            //entryInfos[i].ResultValue = refMinMaxInfos[0].MinValue + " - " + refMinMaxInfos[0].MaxValue;
                            entryInfos[i].Comments = refMinMaxInfos[0].Comments;
                            entryInfos[i].MinValue = refMinMaxInfos[0].MinValue;
                            entryInfos[i].MaxValue = refMinMaxInfos[0].MaxValue;
                        }
                        else
                        {
                            entryInfos[i].ResultValue = "";
                            entryInfos[i].Comments = "";
                            entryInfos[i].MinValue = "";
                            entryInfos[i].MaxValue = "";
                        }
                    }
                }
                if (lstcheckresult.Count > 0)
                {
                    for (int z = 0; z < lstcheckresult.Count; z++)
                    {
                        entryInfos.RemoveAll(r => r.TestId == lstcheckresult[z]);
                    }
                }
                lstTestInfo.AddRange(entryInfos);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstTestInfo;
        }
        private static List<RefMinMaxInfo> GetResult(List<ReferenceValueMappings> referenceValueMappings, int Year, int Month, int Days, string Gender)
        {
            List<RefMinMaxInfo> refMinMaxInfos = new List<RefMinMaxInfo>();
            if (referenceValueMappings.Count > 0)
            {
                for (int count = 0; count < referenceValueMappings.Count; count++)
                {
                    try
                    {
                        int AgeValue2 = 0;
                        if (!string.IsNullOrWhiteSpace(referenceValueMappings[count].LIR_VALUE2))
                        {
                            AgeValue2 = Convert.ToInt32(referenceValueMappings[count].LIR_VALUE2);
                        }
                        else
                        {
                            AgeValue2 = 0;
                        }
                        string LIR_CONDITION1 = referenceValueMappings[count].LIR_CONDITION1;
                        string LIR_CONDITION2 = referenceValueMappings[count].LIR_CONDITION2;
                        int LIR_VALUE1 = Convert.ToInt32(referenceValueMappings[count].LIR_VALUE1);
                        int LIR_VALUE2 = AgeValue2;
                        string LIR_AGEVALUE1 = referenceValueMappings[count].LIR_AGEVALUE1;
                        string LIR_AGEVALUE2 = referenceValueMappings[count].LIR_AGEVALUE2;
                        string LIS_GENDER = referenceValueMappings[count].LIS_GENDER;
                        string LIR_LOGIC1 = referenceValueMappings[count].LIR_LOGIC1;
                        bool Value1 = false;
                        bool Value2 = false;
                        if (!string.IsNullOrEmpty(LIR_AGEVALUE1))
                        {
                            if (LIR_AGEVALUE1 == "Year")
                            {
                                Value1 = Operator(LIR_CONDITION1, Year, LIR_VALUE1);
                                if (!string.IsNullOrWhiteSpace(LIR_CONDITION2))
                                    Value2 = Operator(LIR_CONDITION2, Year, LIR_VALUE2);
                            }
                            else if (LIR_AGEVALUE1 == "Month")
                            {
                                if (Year <= 0)
                                {
                                    Value1 = Operator(LIR_CONDITION1, Month, LIR_VALUE1);
                                    if (!string.IsNullOrWhiteSpace(LIR_CONDITION2))
                                        Value2 = Operator(LIR_CONDITION2, Month, LIR_VALUE1);
                                }
                            }
                            else
                            {
                                if (Year <= 0 && Month <= 0)
                                {
                                    Value1 = Operator(LIR_CONDITION1, Days, LIR_VALUE1);
                                    if (!string.IsNullOrWhiteSpace(LIR_CONDITION2))
                                        Value2 = Operator(LIR_CONDITION2, Days, LIR_VALUE2);
                                }
                            }
                        }
                        if (!string.IsNullOrEmpty(LIR_LOGIC1))
                        {
                            if (LIR_LOGIC1.Equals("AND"))
                            {
                                if (Value1 && Value2)
                                {
                                    RefMinMaxInfo maxInfo = new RefMinMaxInfo()
                                    {
                                        MinValue = referenceValueMappings[count].LIR_MINIMUM_VALUE,
                                        MaxValue = referenceValueMappings[count].LIR_MAXIMUM_VALUE,
                                        RefResult = referenceValueMappings[count].LIR_RESULTVALUE,
                                        Comments = referenceValueMappings[count].Comments,
                                        MinCondition = referenceValueMappings[count].LIR_MINIMUM_VALUE_CONDITION,
                                        Maxcondition = referenceValueMappings[count].LIR_MAXIMUM_VALUE_CONDITION
                                    };
                                    refMinMaxInfos.Add(maxInfo);
                                    break;
                                }
                            }
                            else if (LIR_LOGIC1.Equals("OR"))
                            {
                                if (Value1 || Value2)
                                {
                                    RefMinMaxInfo maxInfo = new RefMinMaxInfo()
                                    {
                                        MinValue = referenceValueMappings[count].LIR_MINIMUM_VALUE,
                                        MaxValue = referenceValueMappings[count].LIR_MAXIMUM_VALUE,
                                        RefResult = referenceValueMappings[count].LIR_RESULTVALUE,
                                        Comments = referenceValueMappings[count].Comments,
                                    };
                                    refMinMaxInfos.Add(maxInfo);
                                    break;
                                }
                            }
                        }
                        else
                        {
                            if (Value1)
                            {
                                RefMinMaxInfo maxInfo = new RefMinMaxInfo()
                                {
                                    MinValue = referenceValueMappings[count].LIR_MINIMUM_VALUE,
                                    MaxValue = referenceValueMappings[count].LIR_MAXIMUM_VALUE,
                                    RefResult = referenceValueMappings[count].LIR_RESULTVALUE,
                                    Comments = referenceValueMappings[count].Comments,
                                    MinCondition = referenceValueMappings[count].LIR_MINIMUM_VALUE_CONDITION,
                                    Maxcondition = referenceValueMappings[count].LIR_MAXIMUM_VALUE_CONDITION
                                };
                                refMinMaxInfos.Add(maxInfo);
                                break;
                            }
                        }
                    }
                    catch (Exception ex)
                    {

                    }
                }
            }
            return refMinMaxInfos;
        }
        public static bool Operator(string logic, int x, int y)
        {
            switch (logic)
            {
                case ">": return x > y;
                case ">=": return x >= y;
                case "<": return x < y;
                case "<=": return x <= y;
                case "=": return x == y;
                default: throw new Exception("invalid logic");
            }
        }
    }
}
