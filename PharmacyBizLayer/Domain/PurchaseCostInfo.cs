using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public  class PurchaseCostInfo
    {
        public int PH_DCDTL_DRUGCODE { get; set; }
        public long PH_IN_SEQID { get; set; }
        public decimal PH_DCDTL_RATEEACH { get; set; }
        public string PH_SupplierName { get; set; }
        public string PH_IN_INV_CONVERTDT { get; set; }
        public string PH_INDTL_DRUGBATCHNO { get; set; }
        public decimal PurchaseCost { get; set; }
        public decimal PH_INDTL_RATEEACH { get; set; }
        public decimal PH_INDTL_BONUSQTY { get; set; }
        public decimal PH_INDTL_RECVDQTY { get; set; }
        public string PH_ITEM_DRUG_UOM { get; set; }
        public long GST { get; set; }
        public decimal PurAmount { get; set; }
        public string PH_IN_SUPP_INVNO { get; set; }
        public decimal BillCost { get; set; }
    }
}
