using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class DrugFreeSearch
    {
        public string PH_CUR_DRUGBRANDNAME { get; set; }
        public string PH_CUR_STOCKUOM { get; set; }
        public string PH_ItemCatShortCode { get; set; }
        public int PH_CUR_DRUGCODE { get; set; }
    }
}
