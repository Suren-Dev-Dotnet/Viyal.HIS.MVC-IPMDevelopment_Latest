using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class OrderCancel
    {
        public int SNO { get; set; }
        public long PatSeqID { get; set; }
        public string PatientID { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string DoctorName { get; set; }
        public string VisitID { get; set; }
        public long DoctorID { get; set; }
        public decimal Nettotal { get; set; }
        public string OrderDate { get; set; }
        public long OrderID { get; set; }
        public decimal Due { get; set; }
        public decimal Currentpendingamount { get; set; }
        public string PatOrderID { get; set; }
        public int CancelStatus { get; set; }
        public string PatientName { get; set; }
        public long GroupId { get; set; }
        public long CorporateId { get; set; }
        public string PatientTypeName { get; set; }
        public string PatientTypeUrl { get; set; }
        public string CancelStatusName { get; set; }
        public bool IsCompanyBill { get; set; }
        public bool IsCreditBill { get; set; }
        public int CurrentIndex { get; set; }
        public int TotalPageCount { get; set; }
        public int TotalRecordCount { get; set; }
        public bool HIS_Active { get; set; }

    }
}
