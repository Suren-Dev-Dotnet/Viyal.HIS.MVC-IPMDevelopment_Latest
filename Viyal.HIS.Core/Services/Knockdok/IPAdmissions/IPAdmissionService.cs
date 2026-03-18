
using BizLayer.Domain;
using BizLayer.Interface;
using BizLayer.Utilities;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Text;

//using Microsoft.AspNetCore.Mvc;
using PharmacyBizLayer.Interface;



using BizLayer.Domain;
using BizLayer.Interface;
using BizLayer.Utilities;
using PharmacyBizLayer.Domain;
using PharmacyBizLayer.Interface;
using System.Data;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Viyal.HIS.Resource;



using Viyal.HIS.Core.Services.Knockdok.IPAdmissions.Interface;


namespace Viyal.HIS.Core.Services.Knockdok.IPAdmissions
{
    //[Route("api/IPAdmissionApi")]

    public class IPAdmissionService : IIPAdmissionService

    {
        private IPatientRepo _patientRepo;
        private IErrorlog _errorlog;
        private IHospitalRepo _hospitalRepo;
        private IEmrRepo _emrRepo;
        private IBedMasterRepo _bedMasterRepo;
        private IIPAdmissionRepo _iPAdmissionRepo;
        private IPatientAppointmentRepo _patientAppointmentRepo;
        private IMobileUserRepo _mobileUserRepo;
        private IConfiguration _configuration;
        private IDoctorRepo _doctorRepo;
        private IGroupRepo _groupRepo;
        private IOrderRepo _orderRepo;
        private readonly IDrugFreeSearchRepo _drugFreeSearchRepo;

        private object sessionStorage;
        private object HttpContext;


        public IPAdmissionService(IPatientRepo patientRepo, IErrorlog errorlog, IDrugFreeSearchRepo drugFreeSearchRepo,
            IHospitalRepo hospitalRepo, IEmrRepo emrRepo, IBedMasterRepo bedMasterRepo, IIPAdmissionRepo iPAdmissionRepo,
            IPatientAppointmentRepo patientAppointmentRepo, IMobileUserRepo mobileUserRepo, IConfiguration configuration,
            IDoctorRepo doctorRepo, IGroupRepo groupRepo, IOrderRepo orderRepo)
        {
            _patientRepo = patientRepo;
            _errorlog = errorlog;
            _hospitalRepo = hospitalRepo;
            _emrRepo = emrRepo;
            _bedMasterRepo = bedMasterRepo;
            _iPAdmissionRepo = iPAdmissionRepo;
            _patientAppointmentRepo = patientAppointmentRepo;
            _mobileUserRepo = mobileUserRepo;
            _configuration = configuration;
            _doctorRepo = doctorRepo;
            _groupRepo = groupRepo;
            _orderRepo = orderRepo;
            _drugFreeSearchRepo = drugFreeSearchRepo;
        }






        //public string GetPrintAdmissionDetailsByAdmissionId(long AdmissionId, long hospitalId)
        //{
        //    List<IPAdmission> lstResult = new List<IPAdmission>();
        //    List<HospitalMaster> lstHospital = new List<HospitalMaster>();
        //    DataTable dtResult = new DataTable();
        //    IPAdmissionPatient patientView = new IPAdmissionPatient();
        //    List<Patient> PatResult = new List<Patient>();
        //    List<HolderReleationInfo> holderReleationInfos = new List<HolderReleationInfo>();
        //    List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
        //    long ClinicID = logins[0].ClinicID;
        //    try
        //    {
        //        long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
        //        lstHospital = _hospitalRepo.GetClinicByClinicID(ClinicID);
        //        lstResult = _iPAdmissionRepo.GetPrintAdmissionDetailsByAdmissionId(AdmissionId, HospitalID);
        //        long SeqID = Convert.ToInt64(lstResult[0].His_InsuranceRelationshipName);
        //        holderReleationInfos = _iPAdmissionRepo.GetInsuranceHolderRelationship(SeqID);
        //        string PatientId = lstResult[0].HIS_PatientID;
        //        dtResult = _patientRepo.GetPatientIPAdmissionByID(PatientId);
        //        if (dtResult.Rows.Count > 0)
        //        {
        //            for (int count = 0; count < dtResult.Rows.Count; count++)
        //            {
        //                patientView.PatSeqID = Convert.ToInt64(dtResult.Rows[count]["PatSeqID"]);
        //                patientView.PatientID = Convert.ToString(dtResult.Rows[count]["PatientID"]);
        //                patientView.FirstName = Convert.ToString(dtResult.Rows[count]["Title"]) + " " + Convert.ToString(dtResult.Rows[count]["FirstName"]) + " " + Convert.ToString(dtResult.Rows[count]["SecondName"]);
        //                patientView.Gender = Convert.ToString(dtResult.Rows[count]["Gender"]);
        //                patientView.BirthDate = Convert.ToString(dtResult.Rows[count]["BirthDate"]);
        //                patientView.PhoneNumber = Convert.ToString(dtResult.Rows[count]["PhoneNumber"]);
        //                patientView.MobileNumber = Convert.ToInt64(dtResult.Rows[count]["MobileNumber"]);
        //                patientView.Email = Convert.ToString(dtResult.Rows[count]["Email"]);
        //                patientView.RelationName = Convert.ToString(dtResult.Rows[count]["RelationType"]) + " " + Convert.ToString(dtResult.Rows[count]["RelationName"]);
        //                patientView.PatientAddress1 = Convert.ToString(dtResult.Rows[count]["PatientAddress1"]) + " " + Convert.ToString(dtResult.Rows[count]["PatientAddress2"]);
        //                patientView.City = Convert.ToString(dtResult.Rows[count]["City"]);
        //                patientView.CityName = Convert.ToString(dtResult.Rows[count]["CityName"]);
        //                patientView.State = Convert.ToString(dtResult.Rows[count]["State"]);
        //                patientView.Country = Convert.ToString(dtResult.Rows[count]["Country"]);
        //                patientView.DeptID = Convert.ToString(dtResult.Rows[count]["DeptID"]);
        //                patientView.DoctorID = Convert.ToString(dtResult.Rows[count]["DoctorID"]);
        //                patientView.ClinicID = Convert.ToString(dtResult.Rows[count]["ClinicName"]);
        //                patientView.CityCode = dtResult.Rows[count]["CityCode"].ToString();
        //                patientView.CountryCode = dtResult.Rows[count]["CountryCode"].ToString();
        //                patientView.SpecialityID = Convert.ToString(dtResult.Rows[count]["SpecialityID"].ToString());
        //                patientView.RefferdBy = Convert.ToString(dtResult.Rows[count]["RefferdBy"]);
        //                patientView.MaritalStatus = Convert.ToString(dtResult.Rows[count]["MaritalStatus"]);
        //                patientView.Nationality = Convert.ToString(dtResult.Rows[count]["Nationality"]);
        //                patientView.IDcardNumber = Convert.ToString(dtResult.Rows[count]["IDcardNumber"]);
        //                patientView.IDCardType = Convert.ToString(dtResult.Rows[count]["IDCardType"]);
        //                patientView.Occupation = Convert.ToString(dtResult.Rows[count]["Occupation"]);
        //                patientView.Area = Convert.ToString(dtResult.Rows[count]["Area"]);
        //                patientView.RefferalType = Convert.ToString(dtResult.Rows[count]["RefferalType"]);
        //                patientView.AadharNo = Convert.ToString(dtResult.Rows[count]["AadharNo"]);
        //                patientView.Passport = Convert.ToString(dtResult.Rows[count]["Passport"]);
        //                patientView.BloodGroup = Convert.ToString(dtResult.Rows[count]["BloodGroup"].ToString());

        //                if (!string.IsNullOrWhiteSpace(patientView.BirthDate))
        //                {
        //                    DateTime ageDate = DateTime.Now;
        //                    DateTime dob = getDataformat(patientView.BirthDate, ageDate);
        //                    Age age = new Age();
        //                    age = CommonSetting.GetAge(dob, DateTime.Today);
        //                    patientView.AgeYear = age.years;
        //                    patientView.AgeMonth = age.months;
        //                    patientView.AgeDay = age.days;
        //                }
        //                else
        //                {
        //                    patientView.AgeYear = Convert.ToInt32(dtResult.Rows[count]["AgeYear"]);
        //                    patientView.AgeMonth = Convert.ToInt32(dtResult.Rows[count]["AgeMonth"]);
        //                    patientView.AgeDay = Convert.ToInt32(dtResult.Rows[count]["AgeDay"]);
        //                }

        //                //Habib 08/06/2022
        //                patientView.GroupId = Convert.ToInt64(dtResult.Rows[count]["GroupId"].ToString());
        //                patientView.GroupName = Convert.ToString(dtResult.Rows[count]["GroupName"].ToString());
        //                patientView.StaffID = Convert.ToString(dtResult.Rows[count]["StaffID"].ToString());
        //                patientView.StaffDepartment = Convert.ToString(dtResult.Rows[count]["StaffDepartment"].ToString());
        //                patientView.StaffDesignation = Convert.ToString(dtResult.Rows[count]["StaffDesignation"].ToString());
        //                patientView.StaffAutorizedBy = Convert.ToString(dtResult.Rows[count]["StaffAutorizedBy"].ToString());
        //                patientView.StaffPhone = Convert.ToString(dtResult.Rows[count]["StaffPhone"].ToString());
        //            }

        //            long PatSeqID = Convert.ToInt64(dtResult.Rows[0]["PatSeqID"]);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _errorlog.WriteErrorLog(ex.ToString());
        //    }
        //    return Json(new { Hospital = lstHospital, AdmitDetails = lstResult, PatientDetails = patientView, HolderRelationship = holderReleationInfos });
        //}


        //2nd partically working
        //public string GetPrintAdmissionDetailsByAdmissionId(long AdmissionId, long hospitalId)
        //{
        //    List<IPAdmission> lstResult = new List<IPAdmission>();
        //    List<HospitalMaster> lstHospital = new List<HospitalMaster>();
        //    DataTable dtResult = new DataTable();
        //    IPAdmissionPatient patientView = new IPAdmissionPatient();
        //    List<Patient> PatResult = new List<Patient>();
        //    List<HolderReleationInfo> holderReleationInfos = new List<HolderReleationInfo>();
        //    List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
        //    long ClinicID = logins[0].ClinicID;
        //    try
        //    {
        //        long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
        //        lstHospital = _hospitalRepo.GetClinicByClinicID(ClinicID);
        //        lstResult = _iPAdmissionRepo.GetPrintAdmissionDetailsByAdmissionId(AdmissionId, HospitalID);
        //        long SeqID = Convert.ToInt64(lstResult[0].His_InsuranceRelationshipName);
        //        holderReleationInfos = _iPAdmissionRepo.GetInsuranceHolderRelationship(SeqID);
        //        string PatientId = lstResult[0].HIS_PatientID;
        //        dtResult = _patientRepo.GetPatientIPAdmissionByID(PatientId);


        //        if (dtResult.Rows.Count > 0)
        //        {
        //            for (int count = 0; count < dtResult.Rows.Count; count++)
        //            {

        //                //if (response.Hospital.length > 0)
        //                //{
        //                var html = "";
        //                var HospitalName = lstHospital[0].ClinicName;
        //                var HospitalAddress = lstHospital[0].ClinicAddress;
        //                var HospitalAddress1 = lstHospital[0].ClinicAddress1;
        //                var HospitalAddress2 = lstHospital[0].ClinicAddress2;
        //                var City = lstHospital[0].City;
        //                var HospitalMobileNo = lstHospital[0].ClinicMobileNo;
        //                var HospitalLogoUrl = lstHospital[0].HospitalLogoUrl;
        //                var OtherLogoUrl = lstHospital[0].OtherLogoUrl;
        //                var HospitalEmail = lstHospital[0].EmailAddress;
        //                var HospitalWebsite1 = lstHospital[0].HospitalWebsite1;


        //                var age = " Years ";
        //                html += "<table style='width:100%;'>";
        //                html += "<tr>";
        //                html += "<td style = 'width:20%'>";
        //                //html += "<table> ";
        //                //html += "<tr>";
        //                //html += "<td  style='border-left-color: white;border-right-color: white;border-top-color: white;'><img src='" + HospitalLogoUrl + "' width='90%' style='margin-left: 25px;'></td>";
        //                //html += "</tr>";
        //                //html += "</table>";
        //                html += "</td>";
        //                html += "<td style = 'width:60%'>";
        //                html += "<table style='width:100%;'> ";
        //                html += "<tr>";
        //                html += "<td style='text-align:center;font-size:25px;width:100%;'>" + HospitalName + "</td>";
        //                html += "</tr>";
        //                html += "<tr>";
        //                html += "<td style='text-align:center;font-size:20px;width:100%;'>" + HospitalAddress + " " + HospitalAddress1 + "</td>";
        //                html += "</tr>";
        //                if (HospitalAddress2 != "" || City != "")
        //                {
        //                    html += "<tr>";
        //                    if (HospitalAddress2 != "" && City != "")
        //                    {
        //                        html += "<td style='text-align:center;font-size:20px;width:100%;'>" + HospitalAddress2 + ", " + City + "</td> ";
        //                    }
        //                    else if (HospitalAddress2 != "")
        //                    {
        //                        html += "<td style='text-align:center;font-size:20px;width:100%;'>" + HospitalAddress2 + "</td> ";
        //                    }
        //                    else
        //                    {
        //                        html += "<td style='text-align:center;font-size:20px;width:100%;'>" + City + "</td> ";
        //                    }
        //                    html += "</tr>";
        //                }

        //                html += "<tr>";
        //                html += "<td style='text-align:center;font-size:20px;width:100%;'>Phone: " + HospitalMobileNo + "</td>";
        //                html += "</tr>";
        //                if (HospitalEmail != "")
        //                {
        //                    html += "<tr>";
        //                    html += "<td style='text-align:center;font-size:20px;width:100%;'>";
        //                    html += HospitalEmail;
        //                    html += "</td>";
        //                    html += "</tr>";
        //                }
        //                if (HospitalWebsite1 != "")
        //                {
        //                    html += "<tr>";
        //                    html += "<td style='text-align:center;font-size:20px;width:100%;'>";
        //                    html += HospitalWebsite1;
        //                    html += "</td>";
        //                    html += "</tr>";
        //                }
        //                html += "</table>";
        //                html += "</td>";
        //                html += "<td style = 'width:20%'>";
        //                html += "</table>";
        //                html += "<table style='width:100%;' >";
        //                html += "<tr>";
        //                html += "<td style='border:1px solid gray;width:100%;'>";
        //                html += "</tr>";
        //                html += "<tr>";
        //                html += "<td style='text-align:center;font-size:20px;width:100%;'>IP Registration Details</td>";
        //                html += "</tr>";
        //                html += "<tr>";
        //                html += "<td style='border:1px solid gray;width:100%;'>";
        //                html += "</tr>";
        //                html += "<tr>";
        //                html += "<td style='text-align:left;font-size:14px;width:100%;'>PERSONAL DETAILS</td>";
        //                html += "</tr>";
        //                html += "<tr>";
        //                html += "<td style='border:1px solid gray;width:100%;'>";
        //                html += "</tr>";
        //                html += "</table>";
        //                html += "<table style='width:100%;' >";
        //                html += "<tr>";
        //                html += "<td style='text-align:left;font-size:13px;'>UHID: " + patientView.PatientID + "</td>";
        //                html += "<td style='text-align:left;font-size:13px;'>Admit Id: " + lstResult[0].AdmissionID + "</td>";
        //                html += "<td style='text-align:left;font-size:13px;'>Name: " + patientView.FirstName + "</td>";
        //                html += "</tr>";
        //                html += "<tr>";
        //                html += "<td style='text-align:left;font-size:13px;'>DOB: " + patientView.AgeYear + age + " /" + patientView.Gender + "</td>";
        //                html += "<td style='text-align:left;font-size:13px;'>Mobile: " + patientView.MobileNumber + "</td>";
        //                html += "<td style='text-align:left;font-size:13px;'>Marital Status: " + patientView.MaritalStatus + "</td>";
        //                html += "</tr>";
        //                html += "<tr>";
        //                html += "<td style='text-align:left;font-size:13px;'>Occupation: " + patientView.Occupation + "</td>";
        //                html += "<td style='text-align:left;font-size:13px;'>ID Type: " + patientView.IDCardType + "</td>";
        //                html += "<td style='text-align:left;font-size:13px;'>ID: " + patientView.IDcardNumber + "</td>";
        //                html += "</tr>";
        //                html += "<tr>";
        //                if (patientView.PatientAddress1 != " ")
        //                {
        //                    patientView.PatientAddress1 = patientView.PatientAddress1 + ", ";
        //                }
        //                if (patientView.Area != "")
        //                {
        //                    patientView.Area = patientView.Area + ",";
        //                }
        //                if (patientView.City != "")
        //                {
        //                    patientView.City = patientView.City + ", ";
        //                }
        //                if (patientView.State != "")
        //                {
        //                    patientView.State = patientView.State + ",";
        //                }
        //                if (patientView.Country != "")
        //                {
        //                    patientView.Country = patientView.Country;
        //                }
        //                $('#lblAddress').text(patientView.PatientAddress1 + patientView.Area + patientView.City + patientView.State + patientView.Country);
        //                html += "<td style='text-align:left;font-size:13px;'>Blood Group: " + patientView.BloodGroup + "</td>";
        //                html += "<td style='font-size:13px;'>Address: " + patientView.PatientAddress1 + patientView.Area + patientView.City + patientView.State + patientView.Country + "</td>";
        //                html += "<td style='text-align:left;font-size:13px;'>Nationality: " + patientView.Nationality + "</td>";
        //                html += "</tr>";
        //                html += "<tr>";
        //                html += "<td style='text-align:left;font-size:13px;'>Email: " + patientView.Email + "</td>";
        //                html += "<td style='text-align:left;font-size:13px;'>Phone: " + patientView.PhoneNumber + "</td>";
        //                if (patientView.GroupName != "")
        //                    html += "<td style='text-align:left;font-size:13px;'>Company: " + patientView.GroupName + "</td>";
        //                else
        //                    html += "<td></td>";

        //                html += "</tr>";
        //                html += "</table>";
        //                html += "<table style='width:100%;' >";
        //                html += "<tr>";
        //                html += "<td style='border:1px solid gray;width:100%;'>";
        //                html += "</tr>";
        //                html += "<tr>";
        //                html += "<td style='text-align:left;font-size:14px;width:100%;'>BED DETAILS</td>";
        //                html += "</tr>";
        //                html += "<tr>";
        //                html += "<td style='border:1px solid gray;width:100%;'>";
        //                html += "</tr>";
        //                html += "</table>";
        //                html += "<table style='width:100%;' >";
        //                html += "<tr>";
        //                html += "<td style='text-align:left;font-size:13px;'>Bed:" + lstResult[0].HIS_M_BEDDESC + "</td>";
        //                html += "<td style='font-size:13px;'>Doctor:" + lstResult[0].DoctorName + "</td>";
        //                html += "<td style='font-size:13px;'>Time Of Admission:" + lstResult[0].HIS_AdmitDtTime + "</td>";
        //                html += "</tr>";
        //                html += "<tr>";
        //                html += "<td style='text-align:left;font-size:13px;'>Next Of Kin:" + lstResult[0].HIS_NEXT_OF_KIN + "</td>";
        //                html += "<td style='font-size:13px;'>NoK Mobile No:" + lstResult[0].HIS_CONTACTNO + "</td>";
        //                html += "<td style='font-size:13px;'>Attender Name:" + lstResult[0].HIS_STANDER_NAME + "</td>";
        //                html += "</tr>";
        //                html += "<tr>";
        //                html += "<td style='text-align:left;font-size:13px;'>Mobile No:" + lstResult[0].HIS_STANDER_CONTACTNO + "</td>";
        //                html += "</tr>";
        //                html += "</table>";
        //                if (lstResult[0].His_Insurancepolicyno != "" && lstResult[0].His_Insurancepolicyno != null)
        //                {
        //                    html += "<table style='width:100%;' >";
        //                    html += "<tr>";
        //                    html += "<td style='border:1px solid gray;width:100%;'>";
        //                    html += "</tr>";
        //                    html += "<tr>";
        //                    html += "<td style='text-align:left;font-size:14px;width:100%;'>INSURANCE(Subject to Approval)</td>";
        //                    html += "</tr>";
        //                    html += "<tr>";
        //                    html += "<td style='border:1px solid gray;width:100%;'>";
        //                    html += "</tr>";
        //                    html += "</table>";
        //                    html += "<table style='width:100%;' >";
        //                    html += "<tr>";
        //                    html += "<td style='text-align:left;font-size:13px;'>Insurance Company:" + lstResult[0].His_Insurancecompany + "</td>";
        //                    html += "<td style='font-size:13px;'>Policy No:" + lstResult[0].His_Insurancepolicyno + "</td>";
        //                    html += "<td style='font-size:13px;'>Policy Expdate:" + lstResult[0].His_InsuranceExpirydate + "</td>";
        //                    html += "</tr>";
        //                    html += "<tr>";
        //                    html += "<td style='text-align:left;font-size:13px;'>Holder Name:" + lstResult[0].His_InsuranceHoldername + "</td>";
        //                    /*html += "<td style='font-size:13px;'>Holder Relationship:" + response.AdmitDetails[0].His_InsuranceRelationshipName + "</td>";*/



        //                    if (!string.IsNullOrEmpty(lstResult[0].His_Insurancepolicyno))


        //                        //if (lstResult[0].His_InsuranceApprovedAmt != "" && lstResult[0].His_InsuranceApprovedAmt != null)
        //                    {
        //                        html += "<td style='font-size:13px;'>Approval Amount:" + lstResult[0].His_InsuranceApprovedAmt + "</td>";
        //                    }
        //                    html += "</tr>";
        //                    html += "</table>";
        //                }

        //                html += "<table style='width:100%;' >";
        //                html += "<tfoot>";
        //                //html += "<tr>";
        //                //html += "<td style='text-align:center;'>Medical Admission Patient Consent Form</td>";
        //                //html += "</tr>";
        //                //html += "<tr>";
        //                html += "</tfoot>";
        //                html += "</table>";
        //                //html += "<tr>";

        //                //html += "</tr>";
        //                //html += "<tr>";

        //                //html += "</tr>";



        //                sessionStorage.setItem("PrintDetails", html);
        //                //object value = sessionStorage.setItem("PrintDetails", html);
        //                //openRequestedPopup();
        //            }


        //        });
        //    }
        // }


        //public string GetPrintAdmissionDetailsByAdmissionId(long AdmissionId, long hospitalId)
        //{

        //    StringBuilder sb = new StringBuilder();
        //    List<IPAdmission> lstResult = new List<IPAdmission>();
        //    List<HospitalMaster> lstHospital = new List<HospitalMaster>();
        //    DataTable dtResult = new DataTable();
        //    IPAdmissionPatient patientView = new IPAdmissionPatient();
        //    List<Patient> PatResult = new List<Patient>();
        //    List<HolderReleationInfo> holderReleationInfos = new List<HolderReleationInfo>();
        //    List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
        //    long ClinicID = logins[0].ClinicID;

        //    try
        //    {
        //        long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
        //        lstHospital = _hospitalRepo.GetClinicByClinicID(ClinicID);
        //        lstResult = _iPAdmissionRepo.GetPrintAdmissionDetailsByAdmissionId(AdmissionId, HospitalID);
        //        long SeqID = Convert.ToInt64(lstResult[0].His_InsuranceRelationshipName);
        //        holderReleationInfos = _iPAdmissionRepo.GetInsuranceHolderRelationship(SeqID);
        //        string PatientId = lstResult[0].HIS_PatientID;
        //        dtResult = _patientRepo.GetPatientIPAdmissionByID(PatientId);

        //        if (dtResult.Rows.Count > 0)
        //        {
        //            for (int count = 0; count < dtResult.Rows.Count; count++)
        //            {
        //                var html = "";
        //                var HospitalName = lstHospital[0].ClinicName;
        //                var HospitalAddress = lstHospital[0].ClinicAddress;
        //                var HospitalAddress1 = lstHospital[0].ClinicAddress1;
        //                var HospitalAddress2 = lstHospital[0].ClinicAddress2;
        //                var City = lstHospital[0].City;
        //                var HospitalMobileNo = lstHospital[0].ClinicMobileNo;
        //                var HospitalLogoUrl = lstHospital[0].HospitalLogoUrl;
        //                var OtherLogoUrl = lstHospital[0].OtherLogoUrl;
        //                var HospitalEmail = lstHospital[0].EmailAddress;
        //                var HospitalWebsite1 = lstHospital[0].HospitalWebsite1;
        //                var age = " Years ";

        //                html += "<table style='width:100%;'>";
        //                html += "<tr>";
        //                html += "<td style = 'width:20%'>";
        //                html += "</td>";
        //                html += "<td style = 'width:60%'>";
        //                html += "<table style='width:100%;'> ";
        //                html += "<tr>";
        //                html += "<td style='text-align:center;font-size:25px;width:100%;'>" + HospitalName + "</td>";
        //                html += "</tr>";
        //                html += "<tr>";
        //                html += "<td style='text-align:center;font-size:20px;width:100%;'>" + HospitalAddress + " " + HospitalAddress1 + "</td>";
        //                html += "</tr>";

        //                if (HospitalAddress2 != "" || City != "")
        //                {
        //                    html += "<tr>";
        //                    if (HospitalAddress2 != "" && City != "")
        //                    {
        //                        html += "<td style='text-align:center;font-size:20px;width:100%;'>" + HospitalAddress2 + ", " + City + "</td>";
        //                    }
        //                    else if (HospitalAddress2 != "")
        //                    {
        //                        html += "<td style='text-align:center;font-size:20px;width:100%;'>" + HospitalAddress2 + "</td>";
        //                    }
        //                    else
        //                    {
        //                        html += "<td style='text-align:center;font-size:20px;width:100%;'>" + City + "</td>";
        //                    }
        //                    html += "</tr>";
        //                }

        //                html += "<tr>";
        //                html += "<td style='text-align:center;font-size:20px;width:100%;'>Phone: " + HospitalMobileNo + "</td>";
        //                html += "</tr>";

        //                if (HospitalEmail != "")
        //                {
        //                    html += "<tr>";
        //                    html += "<td style='text-align:center;font-size:20px;width:100%;'>" + HospitalEmail + "</td>";
        //                    html += "</tr>";
        //                }

        //                if (HospitalWebsite1 != "")
        //                {
        //                    html += "<tr>";
        //                    html += "<td style='text-align:center;font-size:20px;width:100%;'>" + HospitalWebsite1 + "</td>";
        //                    html += "</tr>";
        //                }

        //                html += "</table>";
        //                html += "</td>";
        //                html += "<td style = 'width:20%'></td>";
        //                html += "</tr>";
        //                html += "</table>";

        //                html += "<table style='width:100%;'>";
        //                html += "<tr>";
        //                html += "<td style='text-align:center;font-size:20px;width:100%;'>IP Registration Details</td>";
        //                html += "</tr>";
        //                html += "<tr>";
        //                html += "<td style='text-align:left;font-size:14px;width:100%;'>PERSONAL DETAILS</td>";
        //                html += "</tr>";

        //                html += "<tr>";
        //                html += "<td style='text-align:left;font-size:13px;'>UHID: " + patientView.PatientID + "</td>";
        //                html += "<td style='text-align:left;font-size:13px;'>Admit Id: " + lstResult[0].AdmissionID + "</td>";
        //                html += "<td style='text-align:left;font-size:13px;'>Name: " + patientView.FirstName + "</td>";
        //                html += "</tr>";

        //                html += "<tr>";
        //                html += "<td style='text-align:left;font-size:13px;'>DOB: " + patientView.AgeYear + age + " /" + patientView.Gender + "</td>";
        //                html += "<td style='text-align:left;font-size:13px;'>Mobile: " + patientView.MobileNumber + "</td>";
        //                html += "<td style='text-align:left;font-size:13px;'>Marital Status: " + patientView.MaritalStatus + "</td>";
        //                html += "</tr>";

        //                html += "<tr>";
        //                html += "<td style='text-align:left;font-size:13px;'>Occupation: " + patientView.Occupation + "</td>";
        //                html += "<td style='text-align:left;font-size:13px;'>ID Type: " + patientView.IDCardType + "</td>";
        //                html += "<td style='text-align:left;font-size:13px;'>ID: " + patientView.IDcardNumber + "</td>";
        //                html += "</tr>";

        //                html += "<tr>";
        //                html += "<td style='text-align:left;font-size:13px;'>Blood Group: " + patientView.BloodGroup + "</td>";
        //                html += "<td style='font-size:13px;'>Address: " + patientView.PatientAddress1 + patientView.Area + patientView.City + patientView.State + patientView.Country + "</td>";
        //                html += "<td style='text-align:left;font-size:13px;'>Nationality: " + patientView.Nationality + "</td>";
        //                html += "</tr>";

        //                html += "<tr>";
        //                html += "<td style='text-align:left;font-size:13px;'>Email: " + patientView.Email + "</td>";
        //                html += "<td style='text-align:left;font-size:13px;'>Phone: " + patientView.PhoneNumber + "</td>";

        //                if (patientView.GroupName != "")
        //                    html += "<td style='text-align:left;font-size:13px;'>Company: " + patientView.GroupName + "</td>";
        //                else
        //                    html += "<td></td>";

        //                html += "</tr>";
        //                html += "</table>";

        //                html += "<table style='width:100%;'>";
        //                html += "<tr>";
        //                html += "<td style='text-align:left;font-size:14px;width:100%;'>BED DETAILS</td>";
        //                html += "</tr>";
        //                html += "<tr>";
        //                html += "<td style='text-align:left;font-size:13px;'>Bed: " + lstResult[0].HIS_M_BEDDESC + "</td>";
        //                html += "<td style='font-size:13px;'>Doctor: " + lstResult[0].DoctorName + "</td>";
        //                html += "<td style='font-size:13px;'>Time Of Admission: " + lstResult[0].HIS_AdmitDtTime + "</td>";
        //                html += "</tr>";
        //                html += "<tr>";
        //                html += "<td style='text-align:left;font-size:13px;'>Next Of Kin: " + lstResult[0].HIS_NEXT_OF_KIN + "</td>";
        //                html += "<td style='font-size:13px;'>NoK Mobile No: " + lstResult[0].HIS_CONTACTNO + "</td>";
        //                html += "<td style='font-size:13px;'>Attender Name: " + lstResult[0].HIS_STANDER_NAME + "</td>";
        //                html += "</tr>";
        //                html += "<tr>";
        //                html += "<td style='text-align:left;font-size:13px;'>Mobile No: " + lstResult[0].HIS_STANDER_CONTACTNO + "</td>";
        //                html += "</tr>";
        //                html += "</table>";

        //                if (lstResult[0].His_Insurancepolicyno != "" && lstResult[0].His_Insurancepolicyno != null)
        //                {
        //                    html += "<table style='width:100%;' >";
        //                    html += "<tr>";
        //                    html += "<td style='border:1px solid gray;width:100%;'>";
        //                    html += "</tr>";
        //                    html += "<tr>";
        //                    html += "<td style='text-align:left;font-size:14px;width:100%;'>INSURANCE(Subject to Approval)</td>";
        //                    html += "</tr>";
        //                    html += "<tr>";
        //                    html += "<td style='border:1px solid gray;width:100%;'>";
        //                    html += "</tr>";
        //                    html += "</table>";
        //                    html += "<table style='width:100%;' >";
        //                    html += "<tr>";
        //                    html += "<td style='text-align:left;font-size:13px;'>Insurance Company:" + lstResult[0].His_Insurancecompany +"</td>";
        //                    html += "<td style='font-size:13px;'>Policy No:" + lstResult[0].His_Insurancepolicyno + "</td>";
        //                    html += "<td style='font-size:13px;'>Policy Expdate:" + lstResult[0].His_InsuranceExpirydate +"</td>";
        //                    html += "</tr>";
        //                    html += "<tr>";
        //                    html += "<td style='text-align:left;font-size:13px;'>Holder Name:" + lstResult[0].His_InsuranceHoldername +"</td>";
        //                    /*html += "<td style='font-size:13px;'>Holder Relationship:" + response.AdmitDetails[0].His_InsuranceRelationshipName + "</td>";*/


        //                    //if (lstResult[0].His_InsuranceApprovedAmt != "" && lstResult[0].His_InsuranceApprovedAmt != null)

        //                    if (lstResult[0].His_InsuranceApprovedAmt != null)

        //                    {
        //                        html += "<td style='font-size:13px;'>Approval Amount:" + lstResult[0].His_InsuranceApprovedAmt +"</td>";
        //                    }
        //                    html += "</tr>";
        //                    html += "</table>";
        //                }

        //                html += "<table style='width:100%;' >";
        //                html += "<tfoot>";
        //                //html += "<tr>";
        //                //html += "<td style='text-align:center;'>Medical Admission Patient Consent Form</td>";
        //                //html += "</tr>";
        //                //html += "<tr>";
        //                html += "</tfoot>";
        //                html += "</table>";


        //                return html;
        //            }
        //        }
        //        else
        //        {
        //            return "No data found";
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _errorlog.WriteErrorLog(ex.ToString());
        //    }
        //}


        //public string GetPrintAdmissionDetailsByAdmissionId(long AdmissionId, long hospitalId, long ClinicID)


        //Now Print parcially working 
        //public string GetPrintAdmissionDetailsByAdmissionId(long AdmissionId, long hospitalId, long ClinicID)

        //{
        //    string PrintResult = "";

        //    StringBuilder sb = new StringBuilder();
        //    List<IPAdmission> lstResult = new List<IPAdmission>();
        //    List<HospitalMaster> lstHospital = new List<HospitalMaster>();
        //    DataTable dtResult = new DataTable();
        //    IPAdmissionPatient patientView = new IPAdmissionPatient();
        //    List<Patient> PatResult = new List<Patient>();
        //    List<HolderReleationInfo> holderReleationInfos = new List<HolderReleationInfo>();
        //    //List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
        //    //long ClinicID = logins[0].ClinicID;

        //    try
        //    {
        //        lstHospital = _hospitalRepo.GetClinicByClinicID(ClinicID);//addclinic id
        //      //  long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
        //       // lstHospital = _hospitalRepo.GetClinicByClinicID(ClinicID);
        //        lstResult = _iPAdmissionRepo.GetPrintAdmissionDetailsByAdmissionId(AdmissionId, hospitalId);

        //        if (lstResult.Count > 0)
        //        {
        //            long SeqID = Convert.ToInt64(lstResult[0].His_InsuranceRelationshipName);
        //            holderReleationInfos = _iPAdmissionRepo.GetInsuranceHolderRelationship(SeqID);
        //            string PatientId = lstResult[0].HIS_PatientID;
        //            dtResult = _patientRepo.GetPatientIPAdmissionByID(PatientId);

        //            if (dtResult.Rows.Count > 0)
        //            {
        //                for (int count = 0; count < dtResult.Rows.Count; count++)
        //                {
        //                    var html = new StringBuilder();
        //                    var HospitalName = lstHospital[0].ClinicName;
        //                    var HospitalAddress = lstHospital[0].ClinicAddress;
        //                    var HospitalAddress1 = lstHospital[0].ClinicAddress1;
        //                    var HospitalAddress2 = lstHospital[0].ClinicAddress2;
        //                    var City = lstHospital[0].City;
        //                    var HospitalMobileNo = lstHospital[0].ClinicMobileNo;
        //                    var HospitalLogoUrl = lstHospital[0].HospitalLogoUrl;
        //                    var OtherLogoUrl = lstHospital[0].OtherLogoUrl;
        //                    var HospitalEmail = lstHospital[0].EmailAddress;
        //                    var HospitalWebsite1 = lstHospital[0].HospitalWebsite1;
        //                    var age = " Years ";

        //                    html.Append("<table style='width:100%;'>");
        //                    html.Append("<tr>");
        //                    html.Append("<td style = 'width:20%'></td>");
        //                    html.Append("<td style = 'width:60%'>");
        //                    html.Append("<table style='width:100%;'>");
        //                    html.Append("<tr>");
        //                    html.Append("<td style='text-align:center;font-size:25px;width:100%;'>" + HospitalName + "</td>");
        //                    html.Append("</tr>");
        //                    html.Append("<tr>");
        //                    html.Append("<td style='text-align:center;font-size:20px;width:100%;'>" + HospitalAddress + " " + HospitalAddress1 + "</td>");
        //                    html.Append("</tr>");

        //                    if (!string.IsNullOrEmpty(HospitalAddress2) || !string.IsNullOrEmpty(City))
        //                    {
        //                        html.Append("<tr>");
        //                        if (!string.IsNullOrEmpty(HospitalAddress2) && !string.IsNullOrEmpty(City))
        //                        {
        //                            html.Append("<td style='text-align:center;font-size:20px;width:100%;'>" + HospitalAddress2 + ", " + City + "</td>");
        //                        }
        //                        else if (!string.IsNullOrEmpty(HospitalAddress2))
        //                        {
        //                            html.Append("<td style='text-align:center;font-size:20px;width:100%;'>" + HospitalAddress2 + "</td>");
        //                        }
        //                        else
        //                        {
        //                            html.Append("<td style='text-align:center;font-size:20px;width:100%;'>" + City + "</td>");
        //                        }
        //                        html.Append("</tr>");
        //                    }

        //                    html.Append("<tr>");
        //                    html.Append("<td style='text-align:center;font-size:20px;width:100%;'>Phone: " + HospitalMobileNo + "</td>");
        //                    html.Append("</tr>");

        //                    if (!string.IsNullOrEmpty(HospitalEmail))
        //                    {
        //                        html.Append("<tr>");
        //                        html.Append("<td style='text-align:center;font-size:20px;width:100%;'>" + HospitalEmail + "</td>");
        //                        html.Append("</tr>");
        //                    }

        //                    if (!string.IsNullOrEmpty(HospitalWebsite1))
        //                    {
        //                        html.Append("<tr>");
        //                        html.Append("<td style='text-align:center;font-size:20px;width:100%;'>" + HospitalWebsite1 + "</td>");
        //                        html.Append("</tr>");
        //                    }

        //                    html.Append("</table>");
        //                    html.Append("</td>");
        //                    html.Append("<td style = 'width:20%'></td>");
        //                    html.Append("</tr>");
        //                    html.Append("</table>");

        //                    html.Append("<table style='width:100%;'>");
        //                    html.Append("<tr>");
        //                    html.Append("<td style='text-align:center;font-size:20px;width:100%;'>IP Registration Details</td>");
        //                    html.Append("</tr>");
        //                    html.Append("<tr>");
        //                    html.Append("<td style='text-align:left;font-size:14px;width:100%;'>PERSONAL DETAILS</td>");
        //                    html.Append("</tr>");

        //                    html.Append("<tr>");
        //                    html.Append("<td style='text-align:left;font-size:13px;'>UHID: " + patientView.PatientID + "</td>");
        //                    html.Append("<td style='text-align:left;font-size:13px;'>Admit Id: " + lstResult[0].AdmissionID + "</td>");
        //                    html.Append("<td style='text-align:left;font-size:13px;'>Name: " + patientView.FirstName + "</td>");
        //                    html.Append("</tr>");

        //                    html.Append("<tr>");
        //                    html.Append("<td style='text-align:left;font-size:13px;'>DOB: " + patientView.AgeYear + age + " /" + patientView.Gender + "</td>");
        //                    html.Append("<td style='text-align:left;font-size:13px;'>Mobile: " + patientView.MobileNumber + "</td>");
        //                    html.Append("<td style='text-align:left;font-size:13px;'>Marital Status: " + patientView.MaritalStatus + "</td>");
        //                    html.Append("</tr>");

        //                    html.Append("<tr>");
        //                    html.Append("<td style='text-align:left;font-size:13px;'>Occupation: " + patientView.Occupation + "</td>");
        //                    html.Append("<td style='text-align:left;font-size:13px;'>ID Type: " + patientView.IDCardType + "</td>");
        //                    html.Append("<td style='text-align:left;font-size:13px;'>ID: " + patientView.IDcardNumber + "</td>");
        //                    html.Append("</tr>");

        //                    html.Append("<tr>");
        //                    html.Append("<td style='text-align:left;font-size:13px;'>Blood Group: " + patientView.BloodGroup + "</td>");
        //                    html.Append("<td style='font-size:13px;'>Address: " + patientView.PatientAddress1 + patientView.Area + patientView.City + patientView.State + patientView.Country + "</td>");
        //                    html.Append("<td style='text-align:left;font-size:13px;'>Nationality: " + patientView.Nationality + "</td>");
        //                    html.Append("</tr>");

        //                    html.Append("<tr>");
        //                    html.Append("<td style='text-align:left;font-size:13px;'>Email: " + patientView.Email + "</td>");
        //                    html.Append("<td style='text-align:left;font-size:13px;'>Phone: " + patientView.PhoneNumber + "</td>");

        //                    if (!string.IsNullOrEmpty(patientView.GroupName))
        //                        html.Append("<td style='text-align:left;font-size:13px;'>Company: " + patientView.GroupName + "</td>");
        //                    else
        //                        html.Append("<td></td>");

        //                    html.Append("</tr>");
        //                    html.Append("</table>");

        //                    html.Append("<table style='width:100%;'>");
        //                    html.Append("<tr>");
        //                    html.Append("<td style='text-align:left;font-size:14px;width:100%;'>BED DETAILS</td>");
        //                    html.Append("</tr>");
        //                    html.Append("<tr>");
        //                    html.Append("<td style='text-align:left;font-size:13px;'>Bed: " + lstResult[0].HIS_M_BEDDESC + "</td>");
        //                    html.Append("<td style='font-size:13px;'>Doctor: " + lstResult[0].DoctorName + "</td>");
        //                    html.Append("<td style='font-size:13px;'>Time Of Admission: " + lstResult[0].HIS_AdmitDtTime + "</td>");
        //                    html.Append("</tr>");
        //                    html.Append("<tr>");
        //                    html.Append("<td style='text-align:left;font-size:13px;'>Next Of Kin: " + lstResult[0].HIS_NEXT_OF_KIN + "</td>");
        //                    html.Append("<td style='font-size:13px;'>NoK Mobile No: " + lstResult[0].HIS_CONTACTNO + "</td>");
        //                    html.Append("<td style='font-size:13px;'>Attender Name: " + lstResult[0].HIS_STANDER_NAME + "</td>");
        //                    html.Append("</tr>");
        //                    html.Append("<tr>");
        //                    html.Append("<td style='text-align:left;font-size:13px;'>Mobile No: " + lstResult[0].HIS_STANDER_CONTACTNO + "</td>");
        //                    html.Append("</tr>");
        //                    html.Append("</table>");

        //                    if (!string.IsNullOrEmpty(lstResult[0].His_Insurancepolicyno))
        //                    {
        //                        html.Append("<table style='width:100%;'>");
        //                        html.Append("<tr>");
        //                        html.Append("<td style='border:1px solid gray;width:100%;'></td>");
        //                        html.Append("</tr>");
        //                        html.Append("<tr>");
        //                        html.Append("<td style='text-align:left;font-size:14px;width:100%;'>INSURANCE(Subject to Approval)</td>");
        //                        html.Append("</tr>");
        //                        html.Append("<tr>");
        //                        html.Append("<td style='border:1px solid gray;width:100%;'></td>");
        //                        html.Append("</tr>");
        //                        html.Append("</table>");
        //                        html.Append("<table style='width:100%;'>");
        //                        html.Append("<tr>");
        //                        html.Append("<td style='text-align:left;font-size:13px;'>Insurance Company: " + lstResult[0].His_Insurancecompany + "</td>");
        //                        html.Append("<td style='font-size:13px;'>Policy No: " + lstResult[0].His_Insurancepolicyno + "</td>");
        //                        html.Append("<td style='font-size:13px;'>Policy Expdate: " + lstResult[0].His_InsuranceExpirydate + "</td>");
        //                        html.Append("</tr>");
        //                        html.Append("<tr>");
        //                        html.Append("<td style='text-align:left;font-size:13px;'>Holder Name: " + lstResult[0].His_InsuranceHoldername + "</td>");


        //                        // if (!string.IsNullOrEmpty(lstResult[0].His_InsuranceApprovedAmt))
        //                        if (lstResult[0].His_InsuranceApprovedAmt != null)



        //                        {
        //                            html.Append("<td style='font-size:13px;'>Approval Amount: " + lstResult[0].His_InsuranceApprovedAmt + "</td>");
        //                        }
        //                        html.Append("</tr>");
        //                        html.Append("</table>");
        //                    }

        //                    html.Append("<table style='width:100%;'>");
        //                    html.Append("<tfoot>");
        //                    html.Append("</tfoot>");
        //                    html.Append("</table>");

        //                    //return html.ToString();
        //                    PrintResult = html.ToString();
        //                }
        //            }
        //           // return "No data found";




        //            return PrintResult;
        //        }
        //    }
        //    //catch (Exception ex)
        //    //{
        //    //    _errorlog.WriteErrorLog(ex.ToString());
        //    //    return "An error occurred";
        //    //}


        //    catch (Exception ex)
        //    {
        //        _errorlog.WriteErrorLog(ex.ToString());
        //    }
        //    return PrintResult;


        //}


        public string GetPrintAdmissionDetailsByAdmissionId(long AdmissionId, long hospitalId, long ClinicID)
        {
            string PrintResult = "";
            StringBuilder html = new StringBuilder();
            List<IPAdmission> lstResult = new List<IPAdmission>();
            List<HospitalMaster> lstHospital = new List<HospitalMaster>();
            DataTable dtResult = new DataTable();
            IPAdmissionPatient patientView = new IPAdmissionPatient();
            List<Patient> PatResult = new List<Patient>();
            List<HolderReleationInfo> holderReleationInfos = new List<HolderReleationInfo>();

            try
            {
                lstHospital = _hospitalRepo.GetClinicByClinicID(ClinicID);
                lstResult = _iPAdmissionRepo.GetPrintAdmissionDetailsByAdmissionId(AdmissionId, hospitalId);

                if (lstResult.Count > 0)

                {
                    long SeqID = Convert.ToInt64(lstResult[0].His_InsuranceRelationshipName);
                    holderReleationInfos = _iPAdmissionRepo.GetInsuranceHolderRelationship(SeqID);
                    string PatientId = lstResult[0].HIS_PatientID;
                    dtResult = _patientRepo.GetPatientIPAdmissionByID(PatientId);

                    if (dtResult.Rows.Count > 0)
                    {


                        for (int count = 0; count < dtResult.Rows.Count; count++)
                        {
                            patientView.PatSeqID = Convert.ToInt64(dtResult.Rows[count]["PatSeqID"]);
                            patientView.PatientID = Convert.ToString(dtResult.Rows[count]["PatientID"]);
                            patientView.FirstName = Convert.ToString(dtResult.Rows[count]["Title"]) + " " + Convert.ToString(dtResult.Rows[count]["FirstName"]) + " " + Convert.ToString(dtResult.Rows[count]["SecondName"]);
                            patientView.Gender = Convert.ToString(dtResult.Rows[count]["Gender"]);
                            patientView.BirthDate = Convert.ToString(dtResult.Rows[count]["BirthDate"]);
                            patientView.PhoneNumber = Convert.ToString(dtResult.Rows[count]["PhoneNumber"]);
                            patientView.MobileNumber = Convert.ToInt64(dtResult.Rows[count]["MobileNumber"]);
                            patientView.Email = Convert.ToString(dtResult.Rows[count]["Email"]);
                            patientView.RelationName = Convert.ToString(dtResult.Rows[count]["RelationType"]) + " " + Convert.ToString(dtResult.Rows[count]["RelationName"]);
                            patientView.PatientAddress1 = Convert.ToString(dtResult.Rows[count]["PatientAddress1"]) + " " + Convert.ToString(dtResult.Rows[count]["PatientAddress2"]);
                            patientView.City = Convert.ToString(dtResult.Rows[count]["City"]);
                            patientView.CityName = Convert.ToString(dtResult.Rows[count]["CityName"]);
                            patientView.State = Convert.ToString(dtResult.Rows[count]["State"]);
                            patientView.Country = Convert.ToString(dtResult.Rows[count]["Country"]);
                            patientView.DeptID = Convert.ToString(dtResult.Rows[count]["DeptID"]);
                            patientView.DoctorID = Convert.ToString(dtResult.Rows[count]["DoctorID"]);
                            patientView.ClinicID = Convert.ToString(dtResult.Rows[count]["ClinicName"]);
                            patientView.CityCode = dtResult.Rows[count]["CityCode"].ToString();
                            patientView.CountryCode = dtResult.Rows[count]["CountryCode"].ToString();
                            patientView.SpecialityID = Convert.ToString(dtResult.Rows[count]["SpecialityID"].ToString());
                            patientView.RefferdBy = Convert.ToString(dtResult.Rows[count]["RefferdBy"]);
                            patientView.MaritalStatus = Convert.ToString(dtResult.Rows[count]["MaritalStatus"]);
                            patientView.Nationality = Convert.ToString(dtResult.Rows[count]["Nationality"]);
                            patientView.IDcardNumber = Convert.ToString(dtResult.Rows[count]["IDcardNumber"]);
                            patientView.IDCardType = Convert.ToString(dtResult.Rows[count]["IDCardType"]);
                            patientView.Occupation = Convert.ToString(dtResult.Rows[count]["Occupation"]);
                            patientView.Area = Convert.ToString(dtResult.Rows[count]["Area"]);
                            patientView.RefferalType = Convert.ToString(dtResult.Rows[count]["RefferalType"]);
                            patientView.AadharNo = Convert.ToString(dtResult.Rows[count]["AadharNo"]);
                            patientView.Passport = Convert.ToString(dtResult.Rows[count]["Passport"]);
                            patientView.BloodGroup = Convert.ToString(dtResult.Rows[count]["BloodGroup"].ToString());

                            //if (!string.IsNullOrWhiteSpace(patientView.BirthDate))
                            //{
                            //    DateTime ageDate = DateTime.Now;
                            //    DateTime dob = getDataformat(patientView.BirthDate, ageDate);
                            //    Age age = new Age();
                            //    age = CommonSetting.GetAge(dob, DateTime.Today);
                            //    patientView.AgeYear = age.years;
                            //    patientView.AgeMonth = age.months;
                            //    patientView.AgeDay = age.days;
                            //}
                            //else
                            //{
                                patientView.AgeYear = Convert.ToInt32(dtResult.Rows[count]["AgeYear"]);
                                patientView.AgeMonth = Convert.ToInt32(dtResult.Rows[count]["AgeMonth"]);
                                patientView.AgeDay = Convert.ToInt32(dtResult.Rows[count]["AgeDay"]);
                            //}

                            //Habib 08/06/2022
                            patientView.GroupId = Convert.ToInt64(dtResult.Rows[count]["GroupId"].ToString());
                            patientView.GroupName = Convert.ToString(dtResult.Rows[count]["GroupName"].ToString());
                            patientView.StaffID = Convert.ToString(dtResult.Rows[count]["StaffID"].ToString());
                            patientView.StaffDepartment = Convert.ToString(dtResult.Rows[count]["StaffDepartment"].ToString());
                            patientView.StaffDesignation = Convert.ToString(dtResult.Rows[count]["StaffDesignation"].ToString());
                            patientView.StaffAutorizedBy = Convert.ToString(dtResult.Rows[count]["StaffAutorizedBy"].ToString());
                            patientView.StaffPhone = Convert.ToString(dtResult.Rows[count]["StaffPhone"].ToString());
                        }

                        //long PatSeqID = Convert.ToInt64(dtResult.Rows[0]["PatSeqID"]);
                   // }
                //}




                var HospitalName = lstHospital[0].ClinicName;
                        var HospitalAddress = lstHospital[0].ClinicAddress;
                        var HospitalAddress1 = lstHospital[0].ClinicAddress1;
                        var HospitalAddress2 = lstHospital[0].ClinicAddress2;
                        var City = lstHospital[0].City;
                        var HospitalMobileNo = lstHospital[0].ClinicMobileNo;
                        var HospitalLogoUrl = lstHospital[0].HospitalLogoUrl;
                        var OtherLogoUrl = lstHospital[0].OtherLogoUrl;
                        var HospitalEmail = lstHospital[0].EmailAddress;
                        var HospitalWebsite1 = lstHospital[0].HospitalWebsite1;

                        var age = " Years ";

                        // Build HTML content
                        html.Append("<table style='width:100%;'>");
                        html.Append("<tr>");
                        html.Append("<td style='width:20%'></td>");

                        html.Append("</td>");//new


                        html.Append("<td style='width:60%'>");
                        html.Append("<table style='width:100%;'>");

                        html.Append("<tr>");
                        html.Append("<td style='text-align:center;font-size:25px;width:100%;'>" + HospitalName + "</td>");
                        html.Append("</tr>");

                        html.Append("<tr>");
                        html.Append("<td style='text-align:center;font-size:20px;width:100%;'>" + HospitalAddress + " " + HospitalAddress1 + "</td>");
                        html.Append("</tr>");

                        if (!string.IsNullOrEmpty(HospitalAddress2) || !string.IsNullOrEmpty(City))
                        {
                            html.Append("<tr>");
                            if (!string.IsNullOrEmpty(HospitalAddress2) && !string.IsNullOrEmpty(City))
                            {
                                html.Append("<td style='text-align:center;font-size:20px;width:100%;'>" + HospitalAddress2 + ", " + City + "</td>");
                            }
                            else if (!string.IsNullOrEmpty(HospitalAddress2))
                            {
                                html.Append("<td style='text-align:center;font-size:20px;width:100%;'>" + HospitalAddress2 + "</td>");
                            }
                            else
                            {
                                html.Append("<td style='text-align:center;font-size:20px;width:100%;'>" + City + "</td>");
                            }
                            html.Append("</tr>");
                        }

                        html.Append("<tr>");
                        html.Append("<td style='text-align:center;font-size:20px;width:100%;'>Phone: " + HospitalMobileNo + "</td>");
                        html.Append("</tr>");

                        if (!string.IsNullOrEmpty(HospitalEmail))
                        {
                            html.Append("<tr>");
                            html.Append("<td style='text-align:center;font-size:20px;width:100%;'>" + HospitalEmail + "</td>");
                            html.Append("</tr>");
                        }

                        if (!string.IsNullOrEmpty(HospitalWebsite1))
                        {
                            html.Append("<tr>");
                            html.Append("<td style='text-align:center;font-size:20px;width:100%;'>" + HospitalWebsite1 + "</td>");
                            html.Append("</tr>");
                        }

                        html.Append("</table>");
                        html.Append("</td>");
                        html.Append("<td style='width:20%'></td>");
                        html.Append("</tr>");
                        html.Append("</table>");

                        // Additional tables for patient details, insurance details, etc.
                        //html.Append("<table style='width:100%;'>");


                        //html.Append("<tr>");
                        //html.Append("<td style='border:1px solid gray;width:100%;'>");
                        //html.Append("</tr>");
                        //html.Append("<tr>");
                        //html.Append("<td style='text-align:center;font-size:20px;width:100%;'>IP Registration Details</td>");
                        //html.Append("</tr>");


                        //html.Append("<tr>");
                        //html.Append("<td style='border:1px solid gray;width:100%;'>");
                        //html.Append("</tr>");
                        //html.Append("<tr>");


                        //// Personal details
                        //html.Append("<tr><td>PERSONAL DETAILS</td></tr>");

                        //html.Append("<tr>");


                        html.Append("<table style='width:100%;' >");
                        html.Append("<tr>");
                        html.Append("<td style='border:1px solid gray;width:100%;'>");
                        html.Append("</tr>");
                        html.Append("<tr>");
                        html.Append("<td style='text-align:center;font-size:20px;width:100%;'>IP Registration Details</td>");
                        html.Append("</tr>");
                        html.Append("<tr>");
                        html.Append("<td style='border:1px solid gray;width:100%;'>");
                        html.Append("</tr>");
                        html.Append("<tr>");
                        html.Append("<td style='text-align:left;font-size:14px;width:100%;'>PERSONAL DETAILS</td>");
                        html.Append("</tr>");
                        html.Append("<tr>");
                        html.Append("<td style='border:1px solid gray;width:100%;'>");
                        html.Append("</tr>");
                        html.Append("</table>");


                        // html.Append("<td style='border:1px solid gray;width:100%;'>");



                        html.Append( "<table style='width:100%;' >");
                        //html.Append("</tr>");
                        //html.Append("<tr><td>UHID: " + patientView.PatientID + "</td>");
                        //html.Append("<td>Admit Id: " + lstResult[0].AdmissionID + "</td>");
                        //html.Append("<td>Name: " + patientView.FirstName + "</td></tr>");

                        html.Append("<tr>");
                        html.Append("<td style='text-align:left;font-size:13px;'>UHID: " + patientView.PatientID + "</td>");
                        html.Append("<td style='text-align:left;font-size:13px;'>Admit Id: " + lstResult[0].AdmissionID + "</td>");
                        html.Append("<td style='text-align:left;font-size:13px;'>Name: " + patientView.FirstName + "</td>");
                        html.Append("</tr>");




                        //html.Append("<tr><td>DOB: " + patientView.AgeYear + age + " / " + patientView.Gender + "</td>");
                        //html.Append("<td>Mobile: " + patientView.MobileNumber + "</td>");
                        //html.Append("<td>Marital Status: " + patientView.MaritalStatus + "</td></tr>");
                        html.Append("<tr>");
                        html.Append("<td style='text-align:left;font-size:13px;'>DOB: " + patientView.AgeYear + age + " /" + patientView.Gender + "</td>");
                        html.Append("<td style='text-align:left;font-size:13px;'>Mobile: " + patientView.MobileNumber + "</td>");
                        html.Append("<td style='text-align:left;font-size:13px;'>Marital Status: " + patientView.MaritalStatus + "</td>");
                        html.Append("</tr>");




                        //html.Append("<tr><td>Occupation: " + patientView.Occupation + "</td>");
                        //html.Append("<td>ID Type: " + patientView.IDCardType + "</td>");
                        //html.Append("<td>ID: " + patientView.IDcardNumber + "</td></tr>");

                        html.Append("<tr>");
                        html.Append("<td style='text-align:left;font-size:13px;'>Occupation: " + patientView.Occupation + "</td>");
                        html.Append("<td style='text-align:left;font-size:13px;'>ID Type: " + patientView.IDCardType + "</td>");
                        html.Append("<td style='text-align:left;font-size:13px;'>ID: " + patientView.IDcardNumber + "</td>");
                        html.Append("</tr>");


                        html.Append("<tr>");
                        if (patientView.PatientAddress1 != " ")
                        {
                            patientView.PatientAddress1 = patientView.PatientAddress1 + ", ";
                        }
                        if (patientView.Area != "")
                        {
                            patientView.Area = patientView.Area + ",";
                        }
                        if (patientView.City != "")
                        {
                            patientView.City = patientView.City + ", ";
                        }
                        if (patientView.State != "")
                        {
                            patientView.State = patientView.State + ",";
                        }
                        if (patientView.Country != "")
                        {
                            patientView.Country = patientView.Country;
                        }


                      // $('#lblAddress').text(patientView.PatientAddress1 + patientView.Area + patientView.City + patientView.State + patientView.Country);



                        html.Append("<td style='text-align:left;font-size:13px;'>Blood Group: " + patientView.BloodGroup + "</td>");
                        html.Append("<td style='font-size:13px;'>Address: " + patientView.PatientAddress1 + patientView.Area + patientView.City + patientView.State + patientView.Country + "</td>");
                        html.Append("<td style='text-align:left;font-size:13px;'>Nationality: " + patientView.Nationality + "</td>");
                        html.Append("</tr>");

                        html.Append("<tr>");
                        html.Append("<tr><td style='text-align:left;font-size:13px;'>Email: " + patientView.Email + "</td>");
                        html.Append("<td style='text-align:left;font-size:13px;'>Phone: " + patientView.PhoneNumber + "</td>");


                        if (patientView.GroupName != "")
                            html.Append("<td style='text-align:left;font-size:13px;'>Company: " + patientView.GroupName + "</td>");
                        else
                            html.Append("<td></td>");

                        html.Append("</tr>");
                        html.Append("</table>");


                       




                        //// Address
                        //html.Append("<tr><td>Blood Group: " + patientView.BloodGroup + "</td>");
                        //html.Append("<td>Address: " + patientView.PatientAddress1 + patientView.Area + patientView.City + patientView.State + patientView.Country + "</td>");
                        //html.Append("<td>Nationality: " + patientView.Nationality + "</td></tr>");
                        //html.Append("<tr><td>Email: " + patientView.Email + "</td>");
                        //html.Append("<td>Phone: " + patientView.PhoneNumber + "</td></tr>");


                        //if (patientView.GroupName != "")
                        //    html.Append("<td style='text-align:left;font-size:13px;'>Company: " + patientView.GroupName + "</td>");
                        //else
                        //    html.Append("<td></td>");
                        //html.Append("</table>");


                        html.Append("<table style='width:100%;' >");
                        html.Append("<tr>");
                        html.Append("<td style='border:1px solid gray;width:100%;'>");
                        html.Append("</tr>");
                        html.Append("<tr>");
                        html.Append("<td style='text-align:left;font-size:14px;width:100%;'>BED DETAILS</td>");
                        html.Append("</tr>");
                        html.Append("<tr>");
                        html.Append("<td style='border:1px solid gray;width:100%;'>");
                        html.Append("</tr>");
                        html.Append("</table>");


                        // Bed details
                        html.Append("<table style='width:100%;'>");
                        html.Append("<tr>");
                        html.Append("<td style='text-align:left;font-size:13px;'>Bed: " + lstResult[0].HIS_M_BEDDESC + "</td>");
                        html.Append("<td  style='font-size:13px;'>Doctor: " + lstResult[0].DoctorName + "</td>");
                        html.Append("<td style='font-size:13px;'>Time Of Admission: " + lstResult[0].HIS_AdmitDtTime + "</td>");
                        html.Append("</tr>");

                        html.Append("<tr>");
                        html.Append("<td style='text-align:left;font-size:13px;'>Next Of Kin:" + lstResult[0].HIS_NEXT_OF_KIN +"</td>");
                        html.Append("<td style='font-size:13px;'>NoK Mobile No:" + lstResult[0].HIS_CONTACTNO + "</td>");
                        html.Append("<td style='font-size:13px;'>Attender Name:" + lstResult[0].HIS_STANDER_NAME +"</td>");
                        html.Append("</tr>");
                        html.Append("<tr>");
                        html.Append("<td style='text-align:left;font-size:13px;'>Mobile No:" + lstResult[0].HIS_STANDER_CONTACTNO +"</td>");
                        html.Append("</tr>");







                        html.Append("</table>");

                        // Insurance details (if available)
                        if (!string.IsNullOrEmpty(lstResult[0].His_Insurancepolicyno))
                        {
                            html.Append("<table style='width:100%;' >");
                            html.Append("<tr>");
                            html.Append("<td style='border:1px solid gray;width:100%;'>");
                            html.Append("</tr>");
                            html.Append("<tr>");
                            html.Append("<td style='text-align:left;font-size:14px;width:100%;'>INSURANCE(Subject to Approval)</td>");
                            html.Append("</tr>");
                            html.Append("<tr>");
                            html.Append("<td style='border:1px solid gray;width:100%;'>");
                            html.Append("</tr>");
                            html.Append("</table>");


                            
                            html.Append("<table style='width:100%;'>");
                            html.Append("<tr>");
                            html.Append("<td>Insurance Company: " + lstResult[0].His_Insurancecompany + "</td>");
                            html.Append("<td>Policy No: " + lstResult[0].His_Insurancepolicyno + "</td>");
                            html.Append("<td>Policy Expdate: " + lstResult[0].His_InsuranceExpirydate + "</td>");
                            html.Append("</tr>");
                            html.Append("<tr>");
                            html.Append("<td>Holder Name: " + lstResult[0].His_InsuranceHoldername + "</td>");
                           
                            if (lstResult[0].His_InsuranceApprovedAmt != null)
                            {
                                html.Append("<td>Approval Amount: " + lstResult[0].His_InsuranceApprovedAmt + "</td>");
                            }

                            html.Append("</tr></table>");
                        }

                        PrintResult = html.ToString();
                    }
                }

                return PrintResult;
            }
            catch (Exception ex)
            {
                // Handle exceptions (log error, etc.)
                return "";
            }
        }




    }
}






