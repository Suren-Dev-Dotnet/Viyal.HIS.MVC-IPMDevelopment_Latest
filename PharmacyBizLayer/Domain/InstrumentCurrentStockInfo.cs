using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class InstrumentCurrentStockInfo
    {
        public long SeqID { get; set; }
        public long ItemID { get; set; }
        public int CurrentStockQty { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal SellingPrice { get; set; }
        public string WarehouseName { get; set; }
        public string ExpiryDate { get; set; }
        public string Remarks { get; set; }
        public long HospitalID { get; set; }
        public long CreatedUser { get; set; }
        public long ModifiedUser { get; set; }
        public string CreatedDttime { get; set; }
        public string ModifiedDttime { get; set; }
        public bool IsActive { get; set; }

        public string ItemName { get; set; }
        public string PH_Model { get; set; }
        public string PH_ModelNo { get; set; }
        public decimal AvgPurchaseCost { get; set; }
        public decimal TotalQty { get; set; }

    }
}
