using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class ReturnInvoiceSummaryDeatils
    {
        public decimal Ph_Ret_GST { get; set; }
        public decimal Amount { get; set; }
        public decimal NetAmount { get; set; }
        public decimal CGST { get; set; }
        public decimal SGST { get; set; }
        public decimal IGST { get; set; }
        public string InvoiceGSTType { get; set; }
    }
}
