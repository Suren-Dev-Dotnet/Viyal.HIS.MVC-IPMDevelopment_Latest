using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class DraftDeatils
    {
        public long DtlSeqID { get; set; }
        public long DraftSeqID { get; set; }
        public string ?DrugName { get; set; }
        public int DrugCode { get; set; }
        public string ?Batch { get; set; }
        public string  ?ExpiryDate { get; set; }
        public decimal Rate { get; set; }
        public decimal MRP { get; set; }
        public int Qty { get; set; }
        public int FreeQty { get; set; }
        public decimal Amount { get; set; }
        public decimal Tax { get; set; }
        public decimal NetAmount { get; set; }
        public decimal TaxPrecentage { get; set; }
        public decimal Discount { get; set; }
        public decimal DiscountAmt { get; set; }
        public int PH_ITEM_DRUG_QTY { get; set; }
        public decimal TotalUnit { get; set; }
        public decimal PerUnit { get; set;}
    }
}
