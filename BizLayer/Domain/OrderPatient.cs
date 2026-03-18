using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class OrderPatient
    {
        public int SNO { get; set; }
        public long PatSeqID { get; set; }
        public string PatientID { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string PatientName { get; set; }
        public string Gender { get; set; }
        public string DoctorName { get; set; }
        public string Status { get; set; }
        public long MobileNumber { get; set; }
        public string VisitID { get; set; }
        public string VisitDatetime { get; set; }
        public long DoctorID { get; set; }
        public decimal DueAmt { get; set; }
        public string PatientType { get; set; }
        public string PatientTypeName { get; set; }
        public string StatusName { get; set; }
        public string Specialityname { get; set; }        
        public long SpecialityID { get; set; }
        public string DepartmentName { get; set; }
        public long DeptID { get; set; }
        public long OrderID { get; set; }
        public string PatType { get; set; }
        public long RefferdById { get; set; }
        public long RefferdBy { get; set; }
        public long GroupId { get; set; }
        public string GroupName { get; set; }
        public string RELATION_NAME { get; set; }
        public string Age { get; set; }

        public int CurrentIndex { get; set; }// SS Add New
        public int TotalPageCount { get; set; }// SS Add New
        public int TotalRecordCount { get; set; }// SS Add New


        public string? WhatsappDesc { get; set; }
    }

    public class QueueOrderPatient
    {
        public string PatientID { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string PatientName { get; set; }
        public string Gender { get; set; }
        public long MobileNumber { get; set; }
        public string DoctorName { get; set; }
        public string VisitID { get; set; }
        public decimal DueAmt { get; set; }
        public string Specialityname { get; set; }
        public int SpecialityID { get; set; }
        public string DepartmentName { get; set; }
        public int DeptID { get; set; }
        public long DoctorID { get; set; }
        public long OrderID { get; set; }
        public string PatType { get; set; } = "OP";
        public string GroupId { get; set; }
        public string Age { get; set; } // formatted like "30Y/5M/10D"
        public int ClinicID { get; set; }
        public int HospitalId { get; set; }

        // Order details
        public string OrderBillNo { get; set; }
        public decimal Ord_Grandtotal { get; set; }
        public decimal Ord_nettotal { get; set; }
        public decimal RECIEVEDAMT { get; set; }
        public decimal PENDINGTOPAY { get; set; }

        // Service info
        public int ServiceId { get; set; }
        public string ServiceName { get; set; }
    }
}
