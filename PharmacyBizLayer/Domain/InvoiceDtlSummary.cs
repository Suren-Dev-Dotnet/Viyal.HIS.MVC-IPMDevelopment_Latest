using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class InvoiceDtlSummary
    {
        public decimal GST { get; set; }
        public decimal PurAmount { get; set; }
        public decimal PurTaxAmount { get; set; }
        public decimal PurNetAmount { get; set; }
        public decimal PurDisAmount { get; set; }
        public decimal PurDiscountAmt { get; set; }
    }
}
