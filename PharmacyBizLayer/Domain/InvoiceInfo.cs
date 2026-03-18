using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class InvoiceInfo
    {
        public string? SupplierInvoiceNumber { get; set; }
        public int SupplierID { get; set; }
        public string? SupplierInvoiceDate { get; set; }
        public string? InVoiceTaxType { get; set; }
        public string? InvoiceType { get; set; }
        public string? WareHouse { get; set; }
        public decimal Amount { get; set; }
        public decimal Tax { get; set; }
        public decimal NetAmount { get; set; }
        public decimal Discount { get; set; }
        public string? DisType { get; set; }
        public decimal DiscountValue { get; set; }
        public long DraftHeaderId { get; set; }
        public DrafView[] DraftDeatils { get; set; }
    }
    public class DrafView
    {
        public string? DrugName { get; set; }
        public int DrugCode { get; set; }
        public string? Batch { get; set; }
        public string? ExpiryDate { get; set; }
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
        public string? OldBatch { get; set; }
        public string? Status { get; set; }
        public int OldStock { get; set; }
        //Dc Strip Calculation
        public int PackQty { get; set; }
        public int PackFreeQty { get; set; }
        public decimal PackRate { get; set; }
        public decimal PackMRP { get; set; }
        public decimal PurDiscountAmt { get; set; }
        public int OrderQty { get; set; }
    }
}
