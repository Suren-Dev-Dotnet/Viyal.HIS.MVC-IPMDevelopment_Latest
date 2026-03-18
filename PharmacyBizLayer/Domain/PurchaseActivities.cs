using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
   public class PurchaseActivities
    {
        public string PH_SUPPLIERNAME { get; set; }
        public string PH_ITEM_DRUGNAME_BRAND { get; set; }
        public string PH_ITEM_HSNCODE { get; set; }
        public string PH_ITEM_GST { get; set; }
        public long PH_ITEM_DRUG_QTY { get; set; }
        public bool PH_ITEM_ISACTIVE { get; set; }
        public string PH_ITEM_CREATEDDATETIME { get; set; }
        public long PH_ITEM_HEADERID { get; set; }
        
    }
}
