using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class OPAccountPosting
    {
        public string TRANS_DATE { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal Discount { get; set; }
        public decimal ReceviedAmt { get; set; }
        public decimal DoctorAmt { get; set; }
        public decimal CashReceivedAmt { get; set; }
        public decimal CreditCardAmt { get; set; }
        public decimal DebitCardAmt { get; set; }
        public decimal ChequeAmt { get; set; }
        public decimal ThroughBankAmt { get; set; }
    }
}
