using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class DraftInfo
    {
        public string SupplierInvoiceNumber { get; set; }
        public int SupplierID { get; set; }
        public string SupplierInvoiceDate { get; set; }
        public string InVoiceTaxType { get; set; }
        public string InvoiceType { get; set; }
        public string WareHouse { get; set; }
        public string DrugName { get; set; }
        public int DrugCode { get; set; }
        public string Batch { get; set; }
        public string ExpiryDate { get; set; }
        public decimal Rate { get; set; }
        public decimal MRP { get; set; }
        public int Qty { get; set; }
        public int FreeQty { get; set; }
        public decimal Amount { get; set; }
        public decimal Tax { get; set; }
        public decimal NetAmount { get; set; }
        public decimal Discount { get; set; }
        public decimal DiscountAmt { get; set; }
        public long SeqID { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal TotalUnit { get; set; }
        public decimal PerUnit { get; set; }
    }
}
