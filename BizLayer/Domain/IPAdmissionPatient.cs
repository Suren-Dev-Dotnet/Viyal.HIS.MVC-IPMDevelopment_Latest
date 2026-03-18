using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
   public class IPAdmissionPatient
    {
        public long? PatSeqID { get; set; }
        public string PatientID { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string Gender { get; set; }
        public string BirthDate { get; set; }
        public string StateCode { get; set; }
        public string CityCode { get; set; }
        public string PhoneNumber { get; set; }
        public string CountryCode { get; set; }
        public long? MobileNumber { get; set; }
        public string Email { get; set; }
        public string RelationName { get; set; }
        public string RelationType { get; set; }
        public string PatientAddress1 { get; set; }
        public string PatientAddress2 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Country { get; set; }
        public string VisitID { get; set; }
        public DateTime? VisitDatetime { get; set; }
        public int? AgeYear { get; set; }
        public int? AgeMonth { get; set; }
        public int? AgeDay { get; set; }
        public string DoctorID { get; set; }
        public string DeptID { get; set; }
        public string Status { get; set; }
        public string RefDoctor { get; set; }
        public string Age { get; set; }
        public string CreatedDatetime { get; set; }
        public string ModifiedDatetime { get; set; }
        public string CreatedUser { get; set; }
        public string ModifiedUser { get; set; }
        public string LetterBody { get; set; }
        public string HIS_VisitID { get; set; }
        public string HIS_DocID { get; set; }
        public string HIS_DeptID { get; set; }
        public string HospitalID { get; set; }
        public string ClinicID { get; set; }
        public string SpecialityID { get; set; }
        public virtual string CityName { get; set; }
        public virtual string StateName { get; set; }
        public virtual string CountryName { get; set; }
        public virtual string SearchMobileNo { get; set; }
        public string BloodGroup { get; set; }
        public string PatientRegistrationCouncil { get; set; }
        public string RefferdBy { get; set; }
        public string RefferalType { get; set; }
        public string MaritalStatus { get; set; }
        public string Nationality { get; set; }
        public string IDcardNumber { get; set; }
        public string IDCardType { get; set; }
        public string Area { get; set; }
        public string Occupation { get; set; }
        public string Title { get; set; }
        public string AadharNo { get; set; }
        public string Passport { get; set; }
        public string PatientPhotoBase64 { get; set; }
        public bool IsPhotoPresent { get; set; }
        public string DoctorName { get; set; }
        public string DoctorDegree { get; set; }
        public bool IsPrescription { get; set; }
        public int PatientTypeID { get; set; }
        public long GroupId { get; set; }
        public string GroupName { get; set; }
        public string StaffID { get; set; }
        public string StaffDepartment { get; set; }
        public string StaffDesignation { get; set; }
        public string StaffAutorizedBy { get; set; }
        public string StaffPhone { get; set; }
    }
}
