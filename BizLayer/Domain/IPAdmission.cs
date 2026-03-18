using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class IPAdmission
    {
        public int SNO { get; set; }
        public int HIS_Pat_AdmissionID { get; set; }
        public string HIS_PatientID { get; set; }
        public bool? HIS_ISNEWBORN { get; set; }
        public string? HIS_MOTHERID { get; set; }
        public int HIS_MOTHERADMIT_ID { get; set; }
        public int HIS_AdmitBedID { get; set; }
        public int HIS_Primary_BedID { get; set; }
        public int HIS_Second_BedID { get; set; }
        public string HIS_AdmitDtTime { get; set; }
        public int HIS_Admit_DrID { get; set; }
        public bool HIS_AdmitConSentfilled { get; set; }
        public bool HIS_IS_DISCHARGE { get; set; }
        public string HIS_NEXT_OF_KIN { get; set; }
        public string HIS_CONTACTNO { get; set; }
        public string HIS_STANDER_NAME { get; set; }
        public string HIS_STANDER_CONTACTNO { get; set; }
        public int HIS_CurrentBedID { get; set; }
        public string HIS_LocationID { get; set; }
        public string HIS_TransHospitalID { get; set; }
        public string HIS_TransForm { get; set; }
        public bool HIS_Insuranceactive { get; set; }
        public int HIS_InsuranceCompanyID { get; set; }
        public string His_Insurancecompany { get; set; }
        public string His_Insurancepolicyno { get; set; }
        public string His_InsuranceExpirydate { get; set; }
        public string His_InsuranceHoldername { get; set; }
        public string His_InsuranceRelationship { get; set; }
        public bool His_InsuranceAuthoriseactive { get; set; }
        public long His_InsuranceRequestAmt { get; set; }
        public long His_InsuranceApprovedAmt { get; set; }
        public string His_InsuranceReferenceId { get; set; }
        public string His_InsuranceAuthorisationDate { get; set; }
        public string His_InsuranceRelationshipName { get; set; }
        public bool His_Clinicaldischarge { get; set; }
        public string His_Clinicaldischargedttm { get; set; }
        public bool His_PhysicalDischarge { get; set; }
        public string His_PhysicalDischargedttm { get; set; }
        public string Clinical_Discharge_Date { get; set; }
        public string Physical_Discharge_Date { get; set; }

        public string? HIS_DELIVERY_TYPE { get; set; }
        public string? HIS_DELIVERY_TIME { get; set; }
        public int HIS_TotalnoofBabys { get; set; }
        public int HIS_BabyIdentificationno { get; set; }
        public bool ISPACKAGE { get; set; }
        public int PACKAGEID { get; set; }
        public bool ISFREEPATIENT { get; set; }
        public string Admission_Remarks { get; set; }
        public string HIS_BabyWeight { get; set; }
        public string HIS_ICD10 { get; set; }
        public long HospitalID { get; set; }
        public string HIS_ReasonForAdmission { get; set; }
        public string HIS_Comments { get; set; }
        public int HIS_DepartmentID { get; set; }
        public int HIS_DISCHARGE_TYPE { get; set; }
        public bool HIS_IsCompany { get; set; }
        public long HIS_CompanyID { get; set; }
        public string HIS_M_BEDCONCATALL { get; set; }
        public string PATIENT_NAME { get; set; }
        public string DoctorName { get; set; }
        public int HIS_M_BEDID { get; set; }
        public string RELATION_NAME { get; set; }
        public long PatSeqID { get; set; }
        public decimal Advance { get; set; }
        public decimal Billed { get; set; }
        public decimal Balance { get; set; }
        public decimal BedAmt { get; set; }
        public string HIS_M_BEDDESC { get; set; }
        public string HIS_IP_BED_INDATE { get; set; }
        public string HIS_IP_BED_INTIME { get; set; }
        public bool HIS_IP_BED_PRIMARY { get; set; }
        public bool HIS_IP_IS_BEDMOVEMENT_Active { get; set; }
        public string CreatedDateTime { get; set; }
        public int CreatedUser { get; set; }
        public string Status { get; set; }
        public long PatientMobileNo { get; set; }
        public List<IPAdmission> lstBabyPatient { get; set; }
        public string Gender { get; set; }
        public string BirthDate { get; set; }
        public int AgeDay { get; set; }
        public string GroupName { get; set; }
        public string StaffID { get; set; }
        public string StaffDepartment { get; set; }
        public string StaffDesignation { get; set; }
        public string StaffAutorizedBy { get; set; }
        public string StaffPhone { get; set; }
        public string AdmitDate { get; set; }
        public long HIS_IP_FinalTransID { get; set; }
        public string HIS_Remarks { get; set; }//add new
        public long ClinicID { get; set; }
        public string AdmissionID { get; set; }

        public string? WhatsappDesc { get; set; }
        public string VisitID { get; set; }
       public string  TimeZone { get; set; }
    }
}
