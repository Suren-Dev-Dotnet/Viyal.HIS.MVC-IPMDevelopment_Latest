using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class RefundPatient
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
        public decimal Refund { get; set; }
        public string OrderDate { get; set; }
        public long OrderID { get; set; }
        public long RefundID { get; set; }
        public virtual decimal RefundCollected { get; set; }
        public string PatOrderID { get; set; }
        public decimal Refund_CollectedAmt { get; set; }
        public string PatType { get; set; }
        public string RefundVoucherID { get; set; }
        public string RefundCreatedtime { get; set; }
        public string PatientName { get; set; }
        public int TotalRefund { get; set; } //add new ticketno 225
        public decimal Ord_Grandtotal { get; set; }
        public decimal Ord_nettotal { get; set; }
        public decimal Refund_PendingAmt { get; set; }
        public int CurrentIndex { get; set; }
        public int TotalPageCount { get; set; }
        public int TotalRecordCount { get; set; }

    }
}
