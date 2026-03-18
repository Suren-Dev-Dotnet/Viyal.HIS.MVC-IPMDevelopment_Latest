using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class InstrumentInvoiceInfo
    {
        public string SupplierInvoiceNumber { get; set; }
        public int SupplierID { get; set; }
        public string SupplierInvoiceDate { get; set; }
        public string InVoiceTaxType { get; set; }
        public string InvoiceType { get; set; }
        public string WareHouse { get; set; }
        public decimal Amount { get; set; }
        public decimal Tax { get; set; }
        public decimal NetAmount { get; set; }
        public decimal Discount { get; set; }
        public string DisType { get; set; }
        public decimal DiscountValue { get; set; }
        public InstrumentDrafView[] DraftDeatils { get; set; }
    }
    public class InstrumentDrafView
    {
        public string InstrumentName { get; set; }
        public int InstrumentCode { get; set; }
        public string ModelName { get; set; }
        public string ModelNo { get; set; }
        public string CompanyName { get; set; }
        public decimal Rate { get; set; }
        public decimal MRP { get; set; }
        public int Qty { get; set; }
        public int FreeQty { get; set; }
        public decimal Amount { get; set; }
        public decimal Tax { get; set; }
        public decimal NetAmount { get; set; }
        public decimal TaxPrecentage { get; set; }
        public decimal Discount { get; set; }
        public long DtlSeqID { get; set; }
    }
}
