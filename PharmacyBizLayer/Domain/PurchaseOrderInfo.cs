using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class PurchaseOrderInfo
    {
        public long SeqID { get; set; }
        public int SupplierID { get; set; }
        public decimal TotalAmount { get; set; }
        public string? QuotationNo { get; set; }
        public string? DeliveryDate { get; set; }
        public bool IsAprovedBy { get; set; }
        public string? Status { get; set; }
        public long WarehouseId { get; set; }
        public string? WarehouseName { get; set; }
        public PurchaseOrderDtlInfo[] purchaseOrderDtlInfos { get; set; }
    }
    public class PurchaseOrderDtlInfo
    {
        public int DrugCode { get; set; }
        public string? BrandName { get; set; }
        public decimal GST { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal Cost { get; set; }
        public int Qty { get; set; }
        public int OrderStripQty { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
