using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BizLayer.Domain
{
    public class SurgicalLabReagent1
    {

        public long SeqId { get; set; }
        public string PH_Name { get; set; }
        public string PH_BrandName { get; set; }
        public string PH_Package { get; set; }
        public string PH_Qty { get; set; }
        // public string PH_ReagentUOM { get; set; }
        public string PH_HSNCode { get; set; }
        public string PH_Gst { get; set; }
        public long PH_Manufacture { get; set; }
        public string PH_ManufactureName { get; set; }
        public string PH_Notes { get; set; }
        public string PH_Rack { get; set; }

        public string PH_UOM { get; set; }

        public bool IsActive { get; set; }

        public bool? PH_ITEM_ISACTIVE { get; set; }

        public bool? IsReagent { get; set; }

        public long? PH_ITEM_DrugCode { get; set; }
        public string? PH_ITEM_DRUGNAME_BRAND { get; set; }
        public string? PH_ITEM_DRUG_UOM { get; set; }
    }
}
