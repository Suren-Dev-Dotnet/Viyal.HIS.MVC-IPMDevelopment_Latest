using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class DCDrugCost
    {
        public string PH_SupplierName { get; set; }
        public string PH_DC_ENTRYDATE { get; set; }
        public string PH_DC_DOCNO { get; set; }
        public string PH_DCDTL_DRUGBATCHNO { get; set; }
        public string PH_ITEM_DRUG_UOM { get; set; }
        public decimal PH_DCDTL_RATEEACH { get; set; }
        public decimal MRP { get; set; }
        public decimal DiscountPrec { get; set; }
    }
}
