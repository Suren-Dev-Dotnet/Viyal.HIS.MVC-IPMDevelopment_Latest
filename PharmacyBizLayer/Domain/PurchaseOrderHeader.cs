using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class PurchaseOrderHeader
    {
        public long SeqID { get; set; }
        public string PurchaseOrderNumber { get; set; }
        public int SupplierID { get; set; }
        public decimal TotalAmount { get; set; }
        public int TotalItem { get; set; }
        public string CreatedDatetime { get; set; }
        public string CreatedUser { get; set; }
        public string QuotationNo { get; set; }
        public string DeliveryDate { get; set; }
        public bool IsAprovedBy { get; set; }
        public string Status { get; set; }
        public long WarehouseId { get; set; }
        public string WarehouseName { get; set; }
        public string ModifiedDatetime { get; set; }
        public string ModifiedUser { get; set; }
        public string PH_SupplierName { get; set; }
        public string PH_Supplier_Address1 { get; set; }
        public string PH_Supplier_Address2 { get; set; }
        public string PH_Supplier_City { get; set; }
        public string PH_Supplier_State { get; set; }
        public string PH_Supplier_Country { get; set; }
        public string PH_Supplier_Office_Contact1 { get; set; }
        public string PH_Supplier_Office_Contact2 { get; set; }
        public string PH_Supplier_EmailId { get; set; }
        public string PH_Supplier_GSTRegNo { get; set; }
        public string PH_Supplier_Url { get; set; }
        public string UserName { get; set; }
        public long ClinicID { get;set; }
    }
}
