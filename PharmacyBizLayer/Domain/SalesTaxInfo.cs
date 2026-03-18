using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class SalesTaxInfo
    {
        public decimal GST { get; set; }
        public decimal TaxPer { get; set; }
        public decimal Amount { get; set; }
        public decimal CGST { get; set; }
        public decimal SGST { get; set; }
        public decimal NetAmount { get; set; }
        public string TRANS_DATE { get; set; }
        public string BillDate { get; set; }
    }
}
