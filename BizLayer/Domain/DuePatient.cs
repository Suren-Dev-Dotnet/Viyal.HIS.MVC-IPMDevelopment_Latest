using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class DuePatient
    {
        public int SNO { get; set; }
        public long PatSeqID { get; set; }
        public string PatientID { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string DoctorName { get; set; }
        public string VisitID { get; set; }
        public long DoctorID { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal NetTotal { get; set; }
        public decimal TotalPaid { get; set; }
        public decimal Due { get; set; }
        public string OrderDate { get; set; }
        public long OrderID { get; set; }
        public long DueID { get; set; }
        public virtual decimal DueCollected { get; set; }
        public string PatOrderID { get; set; }
        public decimal Due_CollectedAmt { get; set; }
        public decimal Due_PendingAmt { get; set; }
        public string PatType { get; set; }
        public string Due_VoucherID { get; set; }
        public string Due_CollectedDatetime { get; set; }
        public string PatientName { get; set; }
        public long ClinicID { get; set; } 
        public int TotalDue { get; set; } 
        public decimal Currentpendingamount { get; set; }
        public decimal FirstCollectedamt { get; set; }
        public decimal PENDINGTOPAY { get; set; }
        public int CurrentIndex { get; set; }
        public int TotalPageCount { get; set; }
        public int TotalRecordCount { get; set; }
    }
}
