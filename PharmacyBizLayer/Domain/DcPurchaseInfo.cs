using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class DcPurchaseInfo
    {
        public string SupplierDCNumber { get; set; }
        public int SupplierID { get; set; }
        public string SupplierDCDate { get; set; }
        public string WareHouse { get; set; }
        public decimal Amount { get; set; }
        public decimal Tax { get; set; }
        public decimal NetAmount { get; set; }
        public decimal Discount { get; set; }
        public string DisType { get; set; }
        public decimal DiscountValue { get; set; }
        public string DcTaxType { get; set; }
        public DrafView[] DraftDeatils { get; set; }
    }
   
}
