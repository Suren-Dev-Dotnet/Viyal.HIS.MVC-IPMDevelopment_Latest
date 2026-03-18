using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class PatientRegistrationDetails
    {
        public long RegDtlSeqID { get; set; }
        public long PatSeqID { get; set; }
        public string PatientID { get; set; }
        public string VisitID { get; set; }
        public string VisitDatetime { get; set; }
        public string VisitType { get; set; }
        public int AgeYear { get; set; }
        public int AgeMonth { get; set; }
        public int AgeDay { get; set; }
        public int DoctorID { get; set; }
        public int DeptID { get; set; }
        public string Status { get; set; }
        public string CreatedDatetime { get; set; }
        public string ModifiedDatetime { get; set; }
        public string CreatedUser { get; set; }
        public string ModifiedUser { get; set; }
        public bool IsActive { get; set; }
        public string HIS_VisitID { get; set; }
        public int HIS_DocID { get; set; }
        public int HIS_DeptID { get; set; }
        public long ClinicID { get; set; }
        public long SpecialityID { get; set; }
        public int HIS_PatType { get; set; }
        public int? RefferdBy { get; set; }
        public int? PatientTypeID { get; set; }
        public long PRO { get; set; }
        public long GroupId { get; set; }
        public string GroupName { get; set; }
        public string StaffID { get; set; }
        public string StaffDepartment { get; set; }
        public long StaffDepartmentID { get; set; }
        public string StaffDesignation { get; set; }
        public long StaffDesignationID { get; set; }
        public string StaffAutorizedBy { get; set; }
        public string StaffPhone { get; set; }
        public int AdmissionID { get; set; }
        public decimal GroupCreditLimit { get; set; }
        public string VisitConcat { get; set; }


        //public long? MobileNumber { get; set; }//add mobile number for whatsapp
    }
}
