using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class MyPatient
    {
        public int RowNumber { get; set; }
        public long PatSeqID { get; set; }
        public string PatientID { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string Gender { get; set; }
        public string DoctorName { get; set; }
        public string OPDoctorName { get; set; }
        public string Status { get; set; }
        public long MobileNumber { get; set; }
        public string RefDoctor { get; set; }
        public string Age { get; set; }
        public string VisitID { get; set; }
        public string HISVisitID { get; set; }
        public int HISDocID { get; set; }
        public int HISDeptID { get; set; }
        public string VisitDate { get; set; }
        public string RelationName { get; set; }
        public string PatientAddress { get; set; }
        public string CityName { get; set; }
        public long DoctorID { get; set; }
        public bool DoctorCompare { get; set; }
        public long ClinicID { get; set; }
        public virtual string Speciality_Name { get; set; }
        public virtual long DoctorMobileno { get; set; }
        public virtual string imagebind { get; set; }
        public virtual int Interval { get; set; }
        public string StartDatetime { get; set; }
        public string EndDatetime { get; set; }
        public long BillNo { get; set; }
        public string BillDate { get; set; }
        public int CancelStatus { get; set; }
        public int HIS_PatType { get; set; }
        public string CorporateName { get; set; }
        public long CorporateMobileNo { get; set; }
        public string PatOrderID { get; set; }
        public string UserName { get; set; }
        public string PatientName { get; set; } //Patient Name with Title - Habib
        public string BillingDate { get; set; }
        public string ClinicalDisDateTime { get; set; }// Clinical Discharge date only
        public string Clinical_Discharge_Date { get; set; }// Clinical Discharge date Time
        public string Physical_Discharge_Date { get; set; }
        public string DischargeType { get; set; }
        public string RoomNo { get; set; }
        public bool IsCompanyBill { get; set; }
        public string GroupName { get; set; }
        public string StaffID { get; set; }
        public string StaffDepartment { get; set; }
        public string HIS_Pat_AdmissionID { get; set; }
        public string HIS_M_BEDDESC { get; set; }
        public string His_Insurancepolicyno { get; set; }
        public string His_InsuranceHoldername { get; set; }
        public bool GroupId { get; set; }
        public bool His_InsuranceAuthoriseactive { get; set; }
        public string PatientType { get; set; }
        public string MediaclExaminationStatus { get; set; }
        public string AdmissionID { get; set; }
        public string Email { get; set; }
        public long ApprovalNo { get; set; }
        public string ApprovalDate { get; set; }
        public string PolicyExpiry { get; set; }
        public string InsuranceName { get; set; }
        public string His_InsuranceReferenceId { get; set; }
        public string Payment_Mode { get; set; }
        public string Payment_Amounts { get; set; }
        public decimal PENDINGTOPAY { get; set; }
        public decimal Ord_Granddiscount { get; set; }
        public decimal Nettotal { get; set; }
        public decimal granddiscount { get; set; }



    }
}
