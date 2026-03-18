using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Emr_web.Models;
using BizLayer.Utilities;
using BizLayer.Interface;
using BizLayer.Domain;
using Microsoft.AspNetCore.Http;
using Syncfusion.EJ2.Navigations;
using Emr_web.Common;
using Microsoft.AspNetCore.Authorization;
using System.Data;
using Microsoft.Extensions.Configuration;
using System.Text;
using System.Globalization;
namespace Emr_web.Controllers
{
    public class MedicalExaminationController : Controller
    {
        private IDBConnection _IDBConnection;
        private IErrorlog _errorlog;
        private ILabsetupRepo _labsetupRepo;
        private IPatientRepo _patientRepo;
        private IHospitalRepo _hospitalRepo;
        private IBedMasterRepo _bedMasterRepo;
        private IMedicalExaminationRepo _MedicalExaminationRepo;
        public MedicalExaminationController(IDBConnection iDBConnection, IErrorlog errorlog, ILabsetupRepo labsetupRepo, IPatientRepo patientRepo, IHospitalRepo hospitalRepo, IBedMasterRepo bedMasterRepo,IMedicalExaminationRepo medicalExaminationRepo)
        {
            _IDBConnection = iDBConnection;
            _labsetupRepo = labsetupRepo;
            _errorlog = errorlog;
            _patientRepo = patientRepo;
            _hospitalRepo = hospitalRepo;
            _bedMasterRepo = bedMasterRepo;
            _MedicalExaminationRepo = medicalExaminationRepo;
        }
        public IActionResult MedicalExamination()
        {
            return View();
        }
        public IActionResult MedicalExaminationPatient()
        {
            return View();
        }
        [HttpPost]
        public JsonResult UpdateMedicalExamination([FromBody] MedicalExaminationInfo medicalExaminationInfo)
        {
            string Result = "";
            DateTime ExDate = DateTime.Now;
            DateTime RunningExpiryDate = GetDataformat(medicalExaminationInfo.dateonly, ExDate);
            medicalExaminationInfo.dateonly = RunningExpiryDate.ToString("yyyy-MM-dd");
            if (medicalExaminationInfo.timeonly != "")
                medicalExaminationInfo.timeonly += ":00";
            int Count = _MedicalExaminationRepo.UpdateMedicalExaminationByPa(medicalExaminationInfo);
            if (Count > 0)
                Result = "Save Success";
            Result = PrintData(medicalExaminationInfo.EMR_SeqID,medicalExaminationInfo.patient_id);
            return Json(Result);
        }
        [HttpPost]
        public JsonResult SaveNewMedicalExamination([FromBody] MedicalExaminationInfo medicalExaminationInfo)
        {
            string Result = "";
            DateTime ExDate = DateTime.Now;
            DateTime RunningExpiryDate = GetDataformat(medicalExaminationInfo.dateonly, ExDate);
            medicalExaminationInfo.dateonly = RunningExpiryDate.ToString("yyyy-MM-dd");
            if (medicalExaminationInfo.timeonly != "")
                medicalExaminationInfo.timeonly += ":00";
           
            int Count = _MedicalExaminationRepo.CreateNewMedicalExamination(medicalExaminationInfo);
            if (Count > 0)
                Result = "Save Success";
            Result = PrintData(medicalExaminationInfo.EMR_SeqID,medicalExaminationInfo.patient_id);
            return Json(Result);
        }
        [HttpGet]
        public JsonResult GetAllExaminationByHospitalID(string PatientID)
        {
            List<MedicalExaminationInfo> lstResult = _MedicalExaminationRepo.GetAllExaminationByHospitalID(PatientID);
            return Json(lstResult);
        }
        [HttpGet]
        public JsonResult GetMedicalExaminationBySeqID(long SeqID)
        {
            List<MedicalExaminationInfo> lstResult = _MedicalExaminationRepo.GetMedicalExaminationBySeqID(SeqID);
            return Json(lstResult);
        }
        [HttpGet]
        public JsonResult GetMedicalExaminationByPatientID(string PatientID)
        {
            List<MedicalExaminationInfo> lstResult = _MedicalExaminationRepo.GetMedicalExaminationByPatientID(PatientID);
            return Json(lstResult);
        }
        [HttpGet]
        public JsonResult PrintDetailsMedicalExamination(long SeqID,string PatientID)
        {
            string Result = PrintData(SeqID, PatientID);
            return Json(Result);
        }
        public string PrintData(long SeqID, string PatientID)
        {
            PatientView patientView = new PatientView();
            long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            DataTable dtResult = _patientRepo.GetPatientByID(PatientID, Hospitalid);
            if (dtResult.Rows.Count > 0)
            {
                for (int count = 0; count < dtResult.Rows.Count; count++)
                {
                    patientView.PatientID = Convert.ToString(dtResult.Rows[count]["PatientID"]);
                    patientView.FirstName = Convert.ToString(dtResult.Rows[count]["FirstName"]);
                    patientView.SecondName = Convert.ToString(dtResult.Rows[count]["SecondName"]);
                    patientView.GroupId = Convert.ToInt64(dtResult.Rows[count]["GroupId"].ToString());
                    patientView.GroupName = Convert.ToString(dtResult.Rows[count]["GroupName"].ToString());
                    patientView.StaffID = Convert.ToString(dtResult.Rows[count]["StaffID"].ToString());
                    patientView.StaffDepartment = Convert.ToString(dtResult.Rows[count]["StaffDepartment"].ToString());
                    patientView.StaffDesignation = Convert.ToString(dtResult.Rows[count]["StaffDesignation"].ToString());
                    patientView.Gender = Convert.ToString(dtResult.Rows[count]["Gender"]);
                    if (!string.IsNullOrWhiteSpace(patientView.BirthDate))
                    {
                        DateTime ageDate = DateTime.Now;
                        DateTime dob = GetDataformat(patientView.BirthDate, ageDate);
                        Age age = new Age();
                        age = CommonSetting.GetAge(dob, DateTime.Today);
                        patientView.AgeYear = age.years;
                        patientView.AgeMonth = age.months;
                        patientView.AgeDay = age.days;
                    }
                    else
                    {
                        patientView.AgeYear = Convert.ToInt32(dtResult.Rows[count]["AgeYear"]);
                        patientView.AgeMonth = Convert.ToInt32(dtResult.Rows[count]["AgeMonth"]);
                        patientView.AgeDay = Convert.ToInt32(dtResult.Rows[count]["AgeDay"]);
                    }
                }
            }
            List<MedicalExaminationInfo> lstResult = _MedicalExaminationRepo.GetMedicalExaminationBySeqID(SeqID);
            StringBuilder printvalues = new StringBuilder();
            if (lstResult.Count > 0)
            {
                printvalues.Append(@"<div style='margin-left:10px; margin-top:10px;'>");
                printvalues.Append(@" <div style='font-weight: bold;font-size:14px; margin-bottom:15px; text-align:center;'>MEDICAL EXAMINATION REPORT</div> ");
                printvalues.Append(@"<table cellspacing='5' style='float:left;margin-left:9px; '>");
                printvalues.Append(@" <tr><td style='font-weight: bold;font-size: 13px; ' >Patient Name</td><td>:</td><td style='font-size: 12px;'>" + patientView.FirstName + "</td> </tr>");
                printvalues.Append(@"<tr><td style='font-weight: bold;font-size: 13px; ' >UHID</td><td>:</td><td style='font-size: 12px;'>" + patientView.PatientID + "</td> </tr>");
                if (!string.IsNullOrWhiteSpace(patientView.GroupName))
                {
                    printvalues.Append(@"<tr><td style='font-weight: bold;font-size: 13px; ' >Company name</td><td>:</td><td style='font-size: 12px;'>" + patientView.GroupName + "</td></tr>");
                }
                printvalues.Append(@"</table>");
                printvalues.Append(@"<table cellspacing='5' style='float:right; margin-right:35px;'>");
                //printvalues.Append(@" <tr><td style='font-weight: bold;font-size: 13px; ' >Date</td><td>:</td><td style='font-size: 12px;'>" + Convert.ToString(dtrow[53])  + "</td> </tr>");
                printvalues.Append(@" <tr><td style='font-weight: bold;font-size: 13px; ' >Date/Time</td><td>:</td><td style='font-size: 12px;'>" + lstResult[0].dateonly + "/" + lstResult[0].timeonly + "</td> </tr>");

                printvalues.Append(@"<tr><td style='font-weight: bold;font-size: 13px; ' >Age/Gender</td><td>:</td><td style='font-size: 12px;'>" + patientView.AgeYear + "/" + patientView.Gender + "</td></tr>");

                //printvalues.Append(@"<tr><td style='font-weight: bold;font-size: 13px; ' >Date</td><td>:</td><td>" + Convert.ToString(dtrow[53]) + "</td> </tr>");
                if (!string.IsNullOrWhiteSpace(patientView.StaffID))
                {
                    printvalues.Append(@"<tr><td style='font-weight: bold;font-size: 13px; ' >Staff ID</td><td>:</td><td style='font-size: 12px;'>" + patientView.StaffID + "</td></tr>");
                }
                printvalues.Append(@"</table>");
                //printvalues.Append(@"</br>");

                //<tr><td></td><td></td><td></td></tr>
                //<tr><td></td><td>:</td><td></td></tr>
                printvalues.Append(@"<table  style='width:100%;'><tr><td colspan='5' style='border-top:1px solid black'></td></tr></table>");

                #region table 1

                printvalues.Append(@"<table cellspacing='5' style='float:left;font-size: 12px;width:50%;'> ");
                printvalues.Append(@"<tr><td colspan='3' style='font-size: 13px;' ><b>MEDICAL HISTORY</b></td> </tr>");
                printvalues.Append(@"<tr><td>Mental illness</td><td>:</td><td>" + lstResult[0].Mental_illness + "</td> </tr>");
                printvalues.Append(@"<tr><td>Epilepsy</td><td>:</td><td>" + lstResult[0].Epliepsy + "</td> </tr>");
                printvalues.Append(@"<tr><td>Chronic Asthma</td><td>:</td><td>" + lstResult[0].Chronic_Asthma + "</td> </tr>");
                printvalues.Append(@"<tr><td>Diabetes Mellitus</td><td>:</td><td>" + lstResult[0].Diabetes_Mellitus + "</td> </tr>");
                printvalues.Append(@"<tr><td>Hypertension</td><td>:</td><td>" + lstResult[0].Hypertension + "</td> </tr>");
                printvalues.Append(@"<tr><td>Tuberculosis</td><td>:</td><td>" + lstResult[0].Tuberculosis + "</td> </tr>");
                printvalues.Append(@"<tr><td>Heart Disease</td><td>:</td><td>" + lstResult[0].Heart_Disease + "</td> </tr>");
                printvalues.Append(@"<tr><td>Malaria</td><td>:</td><td>" + lstResult[0].Malaria + "</td> </tr>");
                printvalues.Append(@"<tr><td>Operations</td><td>:</td><td>" + lstResult[0].Operations + "</td> </tr>");
                printvalues.Append(@"<tr style='height:15px;' ></tr>");

                printvalues.Append(@"<tr><td colspan='3' style='font-size: 13px;' ><b>CLINICAL EXAMINATION</b></td> </tr>");
                printvalues.Append(@"<tr><td>CVS</td><td>:</td><td>" + lstResult[0].CVS + "</td> </tr>");
                printvalues.Append(@"<tr><td>Respiratory System</td><td>:</td><td>" + lstResult[0].Respiratory_System + "</td> </tr>");
                printvalues.Append(@"<tr><td>Per Abdomen</td><td>:</td><td>" + lstResult[0].Per_Abdomen + "</td> </tr>");
                printvalues.Append(@"<tr><td>CNS</td><td>:</td><td>" + lstResult[0].CNS + "</td> </tr>");
                printvalues.Append(@"<tr style='height:15px;' ></tr>");

                printvalues.Append(@"<tr><td colspan='3' style='font-size: 13px;' ><b>GENERAL EXAMINATION</b></td> </tr>");
                printvalues.Append(@"<tr><td>Pulse</td><td>:</td><td>" + lstResult[0].Pulse + "/Min</td> </tr>");
                printvalues.Append(@"<tr><td>BP</td><td>:</td><td>" + lstResult[0].BP + "/mmHg</td> </tr>");
                printvalues.Append(@"<tr><td>Height</td><td>:</td><td>" + lstResult[0].Height + "/Cms</td> </tr>");
                printvalues.Append(@"<tr><td>Weight</td><td>:</td><td>" + lstResult[0].Weight + "/Kgs</td> </tr>");
                printvalues.Append(@"<tr><td>Pallor</td><td>:</td><td>" + lstResult[0].Pallor + "</td> </tr>");
                printvalues.Append(@"<tr><td>Icterus</td><td>:</td><td>" + lstResult[0].Icterus + "</td> </tr>");
                printvalues.Append(@"<tr><td>Oedema</td><td>:</td><td>" + lstResult[0].Oedema + "</td> </tr>");
                printvalues.Append(@"<tr style='height:15px;' ></tr>");

                printvalues.Append(@"<tr><td colspan='3' style='font-size: 13px;' ><b>Other report</b></td> </tr>");
                printvalues.Append(@"<tr><td>XRAY chest PA View</td><td>:</td><td>" + lstResult[0].XRay_Chest_PA_View + "</td> </tr>");
                printvalues.Append(@"<tr><td>MultiChannel ECG</td><td>:</td><td>" + lstResult[0].Multichannel_ECG_Rpt + "</td> </tr>");
                printvalues.Append(@"<tr><td>PFT</td><td>:</td><td>" + lstResult[0].PFT + "</td> </tr>");
                printvalues.Append(@"<tr style='height:15px;' ></tr>");



                printvalues.Append(@"</table>");

                #endregion

                #region table two
                printvalues.Append(@"<table cellspacing='5' style='font-size: 12px;width:50%;'> ");

                printvalues.Append(@"<tr><td style='font-size: 13px;'><b>HABITS</b></td><td></td><td></td></tr>");

                printvalues.Append(@"<tr><td>Smoking</td><td>:</td><td>" + lstResult[0].smoking + "</td></tr>");
                printvalues.Append(@"<tr><td>Alcohol</td><td>:</td><td>" + lstResult[0].alcohol + "</td></tr>");
                printvalues.Append(@"<tr><td>Tobacco</td><td>:</td><td>" + lstResult[0].tobacco + "</td></tr>");
                printvalues.Append(@"<tr style='height:15px;' ></tr>");

                printvalues.Append(@"<tr><td><b>SKIN</b></td><td>:</td><td>" + lstResult[0].skin + "</td></tr>");
                printvalues.Append(@"<tr><td>Chronic Illness</td><td>:</td><td>" + lstResult[0].chronic_illness + "</td></tr>");
                printvalues.Append(@"<tr style='height:15px;' ></tr>");


                printvalues.Append(@"<tr><td style='font-size: 13px;'><b>EYE SIGHT</b></td><td></td><td style='width: 75px;'><b>(R)</b></td><td><b>(L)</b></td></tr>");
                printvalues.Append(@"<tr><td>Distant Vision</td><td>:</td><td>" + lstResult[0].Distant_Verson_R + "</td><td>" + lstResult[0].Distant_Verson_L + "</td></tr>");
                printvalues.Append(@"<tr><td>Color Vision</td><td>:</td><td>" + lstResult[0].Color_Verson_R + "</td><td>" + lstResult[0].Color_Verson_L + "</td></tr>");
                printvalues.Append(@"<tr style='height:15px;' ></tr>");


                printvalues.Append(@"<tr><td style='font-size: 13px;'><b>NERVOUS SYSTEM</b></td><td></td><td></td></tr>");
                printvalues.Append(@"<tr><td>Tremors</td><td>:</td><td>" + lstResult[0].Tremors + "</td></tr>");
                printvalues.Append(@"<tr><td>Reflex</td><td>:</td><td>" + lstResult[0].Reflex + "</td></tr>");
                printvalues.Append(@"<tr style='height:15px;' ></tr>");


                printvalues.Append(@"<tr><td style='font-size: 13px;'><b>EXTREMITIES</b></td><td></td><td></td></tr>");
                printvalues.Append(@"<tr><td>Upper</td><td>:</td><td>" + lstResult[0].Upper + "</td></tr>");
                printvalues.Append(@"<tr><td>Lower</td><td>:</td><td>" + lstResult[0].Lower + "</td></tr>");
                printvalues.Append(@"<tr style='height:15px;' ></tr>");


                printvalues.Append(@"<tr><td style='font-size: 13px;'><b>HEAD & NECK</b></td><td></td><td></td></tr>");
                printvalues.Append(@"<tr><td>Ear</td><td>:</td><td>(R)" + lstResult[0].Ear_R + "</td><td>(L)" + lstResult[0].Ear_L + "</td></tr>");
                printvalues.Append(@"<tr><td>Throat</td><td>:</td><td>" + lstResult[0].Throat + "</td></tr>");
                printvalues.Append(@"<tr><td>Teeth</td><td>:</td><td>" + lstResult[0].Teeth + "</td></tr>");
                printvalues.Append(@"<tr style='height:15px;' ></tr>");


                printvalues.Append(@"<tr><td style='font-size: 13px;'><b>LAB INVESTIGATION</b></td><td></td><td></td></tr>");
                printvalues.Append(@"<tr><td>Lab Investigation</td><td>:</td><td>" + lstResult[0].Lab_Investigation + "</td></tr>");
                printvalues.Append(@"<tr><td>(Report Enclosed)</td><td></td><td></td></tr>");
                printvalues.Append(@"<tr><td>Audiometry Report</td><td>:</td><td>" + lstResult[0].Audiometry_Report + "</td></tr>");
                //printvalues.Append(@"<tr><td>VRDL</td><td>:</td><td>" + lstResult[0].VRDL + "</td></tr>");
                //printvalues.Append(@"<tr><td>Blood_Grouping</td><td>:</td><td>" + lstResult[0].Blood_Grouping + "</td></tr>");
                //printvalues.Append(@"<tr><td>Hb</td><td>:</td><td>" + lstResult[0].Hb + "</td></tr>");
                //printvalues.Append(@"<tr><td>HIV_I_II</td><td>:</td><td>" + lstResult[0].HIV_I_II + "</td></tr>");
                //printvalues.Append(@"<tr><td>HBSAG_Chord</td><td>:</td><td>" + lstResult[0].HBSAG_Chord + "</td></tr>");
                printvalues.Append(@"<tr style='height:15px;' ></tr>");


                printvalues.Append(@"</table>");
                #endregion
                printvalues.Append(@"<table style='float:center;width: 100%;font-size: 15px;'><tbody><tr><td style='text-align: left;'><b>OPINION  :</b></td></tr>");
                printvalues.Append(@"<tr><td><b>" + lstResult[0].opinion.ToString().Replace("\n", "<br/>") + "</b></td></tr></tbody></table>");
                //printvalues.Append("<br/><br/>");
                //printvalues.Append("OPINION  :" + Convert.ToString(dtrow[49]));


                //printvalues.Append(@"<table style='width:100%; '><tr><td colspan='5' style='border-top:1px solid black'></td></tr></table>");
                DateTime prnt = DateTime.Now;
                string UserName = "";
                //printvalues.Append(@"<table style='width:100%;float:left;'> <tr><td > Printed date  :  " + prnt.ToString("dd'/'MM'/'yyyy") + "</td><td style='text-align:right;'>User  :  " + UserName + "</td> </tr>");
                //printvalues.Append(@"<tr><td > Printed time   :  " + string.Format("{0:hh:mm tt}", DateTime.Now) + "</td></tr></table>");
            }
            string chck = printvalues.ToString();
            return chck;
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
