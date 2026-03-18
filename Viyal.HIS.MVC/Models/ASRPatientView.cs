
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;



namespace Viyal.HIS.MVC.Models
{
    public class ASRPatientView
    {

        public long? PatSeqID { get; set; }
 
        public string? PatientID { get; set; }
        public string? VisitID { get; set; }
        public string? FirstName { get; set; }
        public string? SecondName { get; set; }
        public int? AgeYear { get; set; }
        public string Gender { get; set; }

        public long? MobileNumber { get; set; }
        public int? DoctorID { get; set; }


        
        public int? Country { get; set; }
        public string? CountryCode { get; set; }
       
        public int? State { get; set; }
        public int? City { get; set; }

        public long ClinicID { get; set; }
        //public long HospitalIDS { get; set; }

        public long HospitalID { get; set; }
        public string? VisitType { get; set; }
        public int? PatientTypeID { get; set; }


        public long? GroupId { get; set; }
        public string? GroupName { get; set; }
       







        public string? BirthDate { get; set; }
        public string? StateCode { get; set; }
        public string? CityCode { get; set; }
        public string? PhoneNumber { get; set; }
       
       
        public string? Email { get; set; }
        public string? RelationName { get; set; }
        public string? RelationType { get; set; }
        public string? PatientAddress1 { get; set; }
        public string? PatientAddress2 { get; set; }
       
        public DateTime? VisitDatetime { get; set; }
   
      
        public int? AgeMonth { get; set; }
        public int? AgeDay { get; set; }
       
        public int? DeptID { get; set; }
        public string? Status { get; set; }
        public string? RefDoctor { get; set; }
        public string? Age { get; set; }
        public string? CreatedDatetime { get; set; }
        public string? ModifiedDatetime { get; set; }
        public string? CreatedUser { get; set; }
        public string? ModifiedUser { get; set; }
        public string? LetterBody { get; set; }
        public string? HIS_VisitID { get; set; }
        public int? HIS_DocID { get; set; }
        public int? HIS_DeptID { get; set; }
      
        
        public long? SpecialityID { get; set; }
        public virtual string? CityName { get; set; }
        public virtual string? StateName { get; set; }
        public virtual string? CountryName { get; set; }
        public virtual string? SearchMobileNo { get; set; }
        public int? BloodGroup { get; set; }
        public string? PatientRegistrationCouncil { get; set; }
        public int? RefferdBy { get; set; }
        public int? RefferalType { get; set; }
        public int? MaritalStatus { get; set; }
        public int? Nationality { get; set; }
        public string? IDcardNumber { get; set; }
        public int? IDCardType { get; set; }
        public string? Area { get; set; }
        public int? Occupation { get; set; }
        public int? Title { get; set; }
        public string? TitleName { get; set; }
        public string? AadharNo { get; set; }
        public string? Passport { get; set; }
        public string? PatientPhotoBase64 { get; set; }
        public bool? IsPhotoPresent { get; set; }
        public string? DoctorName { get; set; }
        public string? DoctorDegree { get; set; }
        public bool? IsPrescription { get; set; }
        
        public long? Pro { get; set; }
    
        public string? StaffID { get; set; }
        public string? StaffDepartment { get; set; }
        public long? StaffDepartmentID { get; set; }
        public string? StaffDesignation { get; set; }
        public long? StaffDesignationID { get; set; }
        public string? StaffAutorizedBy { get; set; }
        public string? StaffPhone { get; set; }
        public string? IsTodayPatient { get; set; }
        public bool? ToOrderScreen { get; set; }
        public bool? IsCompanyPatient { get; set; }
        public long? CreditLimit { get; set; }
        public long? WhatsAppNo { get; set; }
        public string? EVitalRxPatientID { get; set; }


        public string? WhatsappDesc { get; set; }
      



    }
}
