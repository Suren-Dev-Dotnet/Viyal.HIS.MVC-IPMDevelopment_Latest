using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class Patient
    {
        public long PatSeqID { get; set; }
        public string PatientID { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string Gender { get; set; }
        public DateTime? BirthDate { get; set; }
        public string StateCode { get; set; }
        public string CityCode { get; set; }
        public string PhoneNumber { get; set; }
        public string CountryCode { get; set; }
        public long MobileNumber { get; set; }
        public string Email { get; set; }
        public string RelationName { get; set; }
        public string RelationType { get; set; }
        public string PatientAddress1 { get; set; }
        public string PatientAddress2 { get; set; }
        public int City { get; set; }
        public int State { get; set; }
        public int Country { get; set; }
        public string CreatedDatetime { get; set; }
        public string ModifiedDatetime { get; set; }
        public string CreatedUser { get; set; }
        public string ModifiedUser { get; set; }
        public byte Photo { get; set; }
        public bool IsActive { get; set; }
        public string HospitalID { get; set; }
        public long ClinicID { get; set; }
        public int OrderType {  get; set; } //------ 579
        public int BloodGroup { get; set; }
        public int AgeYear { get; set; }
        public int AgeMonth { get; set; }
        public int AgeDay { get; set; }
        public string VisitID { get; set; }
        public long OrderID { get; set; }
        public string DoctorName { get; set; }

        #region ABdullah 
        public long? RefferdBy { get; set; }
        public int? RefferalType { get; set; }
        public long? MaritalStatus { get; set; }
        public int? Nationality { get; set; }
        public string IDcardNumber { get; set; }
        public int? IDCardType { get; set; }
        public string Area { get; set; }
        public long? Occupation { get; set; }
        public long? Title { get; set; }
        public string TitleName { get; set; }
        public string AadharNo { get; set; }
        public string Passport { get; set; }
        public bool IsPhotoPresent { get; set; }
        public long RegDtlSeqID { get; set; }
        public string DocumentAddress { get; set; }
        public string HIS_AdmitDtTime { get; set; }
        public long HIS_Pat_AdmissionID { get; set; }
        public string HIS_M_BEDDESC { get; set; }
        public string DOB { get; set; }

        #endregion
        #region HIS_Patient Fields Migration
        public int Lis_AgeYear { get; set; }
        public int Lis_AgeMonth { get; set; }
        public int Lis_AgeDays { get; set; }
        public string RowNumber { get; set; }
        #endregion

        public string RefferedDoctor { get; set; }
        public byte[] DoctorSignature { get; set; }
        public string DoctorSignatureUrl { get; set; }
        public string RefferedEmail { get; set; }
        public string PatientType { get; set; }
        public long RefferdById { get; set; }

        public string PatientName { get; set; }
        public string Age { get; set; }
        public string StaffID { get; set; }
        public string StaffDepartment { get; set; }
        public string PatientConsolidated { get; set; }
        public string PatientPhoto { get; set; }
        public string PrintDoctorName { get; set; }
        public long WhatsAppNo { get; set; }

        public string HIS_M_BedCategoryName { get; set; }//add new

        public string HIS_M_BEDWardName { get; set; } //add new
        public int HIS_M_Category_Rate { get; set; } //add new
        public string GroupName { get; set; } // suren code add for company name 
        public string EVitalRxPatientID { get; set; }
        public string AdmissionID { get; set; }
        public string ReportName { get; set; }
        public string ReportParent { get; set; }
        public bool PBI_IsActive { get; set; }

    }
}
