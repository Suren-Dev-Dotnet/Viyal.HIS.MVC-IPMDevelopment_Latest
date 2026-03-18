using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class SurgicalCurrentStockInfo
    {
        public long SeqID { get; set; }
        public long ItemID { get; set; }
        public int CurrentStockQty { get; set; }
        public decimal SellingPrice { get; set; }
        public decimal PurchasePrice { get; set; }
        public string WarehouseName { get; set; }
        public string ExpiryDate { get; set; }
        public string PH_Name { get; set; }
        public string PH_BrandName { get; set; }
        public string ProductName { get; set; }
        public string PH_Model { get; set; }
        public string PH_ModelNo { get; set; }
        public decimal PH_Gst { get; set; }
    }
}
