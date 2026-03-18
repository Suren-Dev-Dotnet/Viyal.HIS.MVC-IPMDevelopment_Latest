using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class PurchaseOrderDtl
    {
        public long DtlSeqID { get; set; }
        public long HDTSeqID { get; set; }
        public int DrugCode { get; set; }
        public string BrandName { get; set; }
        public decimal GST { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal Cost { get; set; }
        public int Qty { get; set; }
        public decimal OrderStripQty { get; set; }
        public decimal TotalAmount { get; set; }
        public string PH_ITEM_HSNCODE { get; set; }
        public string PH_ITEM_DRUG_GENERIC { get; set; }
        public string PH_ITEM_DRUG_UOM { get; set; }
        public int PH_ITEM_DRUG_QTY { get; set; }
        public bool IsMoved { get; set; }

    }
}
