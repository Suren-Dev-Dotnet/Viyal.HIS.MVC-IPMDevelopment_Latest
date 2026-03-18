using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class IPCollectionInfo
    {
        public string PatName { get; set; }
        public string PatientID { get; set; }
        public string IPFinalBillNo { get; set; }
        public string BillDate { get; set; }
        public decimal IPBillAmount { get; set; }
        public decimal AdvanceAmt { get; set; }
        public decimal AdvanceAdjusted { get; set; }
        public decimal IPReceviedAmt { get; set; }
        public decimal RefundAmt { get; set; }
        public decimal Cash { get; set; }
        public decimal CreditCard { get; set; }
        public decimal DebitCard { get; set; }
        public decimal Bank { get; set; }
        public decimal Cheque { get; set; }
        public decimal Discount { get; set; }
        public decimal DoctorAmt { get; set; }
        public decimal CompanyBill { get; set; }
        public string UserName { get; set; }
        public bool HIS_Autobed { get; set; }
        public string HIS_IP_Final_AdmitID { get; set; }
        public decimal InsuranceAmt { get; set; }
        public decimal CompanyAmt { get; set; }
        public decimal DueAmount { get; set; }
        public decimal RefundAmount { get; set; }
        public string? AdmissionID { get; set; }
    }
}
