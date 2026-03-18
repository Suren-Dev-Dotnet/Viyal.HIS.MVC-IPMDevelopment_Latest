using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class InvoiceSummaryInfo
    {
        public string PH_IN_SUPP_INVNO { get; set; }
        public string PH_SupplierName { get; set; }
        public string PH_Supplier_GSTRegNo { get; set; }
        public string PH_IN_ENTRYDATE { get; set; }
        public decimal GST { get; set; }
        public decimal Amount { get; set; }
        public decimal IGST { get; set; }
        public decimal CGST { get; set; }
        public decimal SGST { get; set; }
        public decimal NetAmount { get; set; }
        public string InvoiceGSTType { get; set; }
        public string PH_IN_SEQID { get; set; }
        public decimal PurTax { get; set; }
    }
}
