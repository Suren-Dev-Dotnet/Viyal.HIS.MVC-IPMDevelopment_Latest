using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class DraftInvoiceSummary
    {
        public decimal TaxPrecentage { get; set; }
        public decimal Amount { get; set; }
        public decimal Tax { get; set; }
        public decimal NetAmount { get; set; }
    }
}
