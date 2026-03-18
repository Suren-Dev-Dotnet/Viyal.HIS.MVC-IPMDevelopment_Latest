using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class IPAccountPosting
    {
        public string TRANS_DATE { get; set; }
        public decimal IPBillAmount { get; set; }
        public decimal AdvanceAmt { get; set; }
        public decimal AdvanceAdjusted { get; set; }
        public decimal IPReceviedAmt { get; set; }
        public decimal IPInsReceviedAmt { get; set; }
        public decimal RefundAmt { get; set; }
        public decimal DueAmt { get; set; }
        public decimal Cash { get; set; }
        public decimal CreditCard { get; set; }
        public decimal DebitCard { get; set; }
        public decimal Bank { get; set; }
        public decimal Cheque { get; set; }
        public decimal Discount { get; set; }
        public decimal DoctorAmt { get; set; }
        public decimal CompanyBill { get; set; }
    }
}
