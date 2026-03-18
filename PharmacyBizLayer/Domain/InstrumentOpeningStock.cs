using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class InstrumentOpeningStock
    {
        public long OPSeqId { get; set; }
        public long ItemID { get; set; }
        public int ItemCatId { get; set; }
        public string ItemName { get; set; }
        public decimal OPStock { get; set; }
        public string ExpiryDate { get; set; }
        public string UOM { get; set; }
        public int StoreId { get; set; }
        public string Stock_TakeDate { get; set; }
        public decimal Damage_Qty { get; set; }
        public string SubstoreName { get; set; }
        public bool IsMainstore { get; set; }
        public string Movement_Done { get; set; }
        public string Movement_StartDate { get; set; }
        public string OPStockHashCode { get; set; }
        public decimal StockQty { get; set; }
        public decimal StockRate { get; set; }
        public decimal StockValue { get; set; }
        public decimal MRP { get; set; }
        public long HospitalID { get; set; }
        public long CreatedUser { get; set; }
        public long ModifiedUser { get; set; }
        public string CreatedDatetime { get; set; }
        public string ModifiedDatetime { get; set; }
        public bool IsActive { get; set; }
    }
}
