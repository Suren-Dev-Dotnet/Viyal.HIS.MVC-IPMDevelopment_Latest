using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class RetInvoiceHeaderSummary
    {
        public int ID { get; set; }
        public string PH_Supplier_GSTRegNo { get; set; }
        public string PH_SupplierName { get; set; }
        public string Ph_Ret_InvoiceNo { get; set; }
        public string PH_IN_ENTRYDATE { get; set; }
        public decimal Ph_Ret_GST { get; set; }
        public decimal Amount { get; set; }
        public decimal NetAmount { get; set; }
        public decimal SGST { get; set; }
        public decimal CGST { get; set; }
        public decimal IGST { get; set; }
        public string InvoiceGSTType { get; set; }
    }
}
