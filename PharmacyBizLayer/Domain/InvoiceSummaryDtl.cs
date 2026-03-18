using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class InvoiceSummaryDtl
    {
        public string VatGroup { get; set; }
        public decimal Amount { get; set; }
        public decimal Tax { get; set; }
        public decimal NetAmt { get; set; }
    }
}
