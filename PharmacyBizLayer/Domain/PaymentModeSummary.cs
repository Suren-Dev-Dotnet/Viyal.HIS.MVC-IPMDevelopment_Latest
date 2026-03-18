using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class PaymentModeSummary
    {
        public decimal Cash { get; set; }
        public decimal CreditCard { get; set; }
        public decimal DebitCard { get; set; }
        public decimal ThroughBank { get; set; }
        public decimal Cheque { get; set; }
    }
}
