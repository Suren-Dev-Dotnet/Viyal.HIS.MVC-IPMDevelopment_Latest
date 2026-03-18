using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
   public  class PurchaseOrder
    {
        public long PH_SUPPLIERID { get; set; }
        public long PH_PURCHASEID { get; set; }
        public long PH_ITEM_HEADERID { get; set; }
        public string PH_SUPPLIERNAME { get; set; }
        public string PH_ITEM_DRUGNAME_BRAND { get; set; }
        public string PH_ITEM_DRUG_GENERIC { get; set; }
        public long PH_STOCK { get; set; }
        public string PH_ITEM_HSNCODE { get; set; }
        public string PH_ITEM_GST { get; set; }
        public long PH_PREVIOUSPRICE { get; set; }
        public long PH_ITEM_DRUG_QTY { get; set; }
        public long PH_ITEM_TOTALPRICE { get; set; }
        public bool PH_ITEM_ISACTIVE { get; set; }
        public long PH_ITEM_TOTALITEMS { get; set; }
        public long PH_ITEM_ESTIMATTEDTOTALVALUE { get; set; }
        public string PH_ITEM_CREATEDDATETIME { get; set; }
        public List<PurchaseActivities> purchaseActivities { get; set; }

    }
}
