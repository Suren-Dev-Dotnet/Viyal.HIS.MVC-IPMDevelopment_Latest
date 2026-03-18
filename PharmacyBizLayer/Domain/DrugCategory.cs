using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
   public class DrugCategory
    {
        public long PH_ItemCatID {get; set;}
        public string PH_ItemCatName {get; set;}
        public string PH_ItemCatShortCode  {get; set;}
        public bool PH_ItemCatIsActive   {get; set;}
        public string PH_ItemCatHeadID { get; set;}
        public long PH_OldItemCatId { get; set; }
    }
}
