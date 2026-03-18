using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class InvoiceSummaryHeader
    {
        public int ID { get; set; }
        public string PH_Supplier_GSTRegNo { get; set; }
        public string SupplierName { get; set; }
        public string SupplierInvoiceNum { get; set; }
        public string SupplierInvoiceDate { get; set; }
        public string VatGroup { get; set; }
        public decimal RowTax { get; set; }
        public decimal RowNetAmount { get; set; }
        public decimal SGST { get; set; }
        public decimal IGST { get; set; }
        public string InvoiceVatType { get; set; }
    }
}
