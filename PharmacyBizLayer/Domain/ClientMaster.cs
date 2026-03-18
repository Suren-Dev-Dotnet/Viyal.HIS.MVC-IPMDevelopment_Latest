using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
   public  class ClientMaster
    {
        public int SeqID { get; set; }
        public string? ClientName { get; set; }
        public string? Address1 { get; set; }
        public string? Address2 { get; set; }
        public string? Email { get; set; }
        public string? PhomeNumber { get; set; }
        public string? MobileNo { get; set; }
        public bool IsActive { get; set; }
        public long CityID { get; set; }
        public long StateID { get; set; }
        public long CountryID { get; set; }
        public long WarehouseID { get; set; }
        public string? WarehouseName { get; set; }
        public string? CityName { get; set; }
        public string? StateName { get; set; }
        public string? CountryName { get; set; }
        public string? Gst { get; set; }
        public string? gstDetails { get; set; }
        public string? GstRequired { get; set; }
        public string? ARNNo { get; set; }
        public string? PurchaseExpiryDays { get; set; }
        public string? DispenseExpiryDays { get; set; }
        public bool BillHeader { get; set; }
        public bool NoDue { get; set; }
        public bool BillRoundOff { get; set; }
        public decimal DiscountPre { get; set; }
        public string? DLNo { get; set; } // Suren code added for DLNo2 28.8.2023
        public string? Expirynotification { get; set; } // vedha
        public ClientWarehouseMapping[] warehouseMappings { get; set; }
    }
}
