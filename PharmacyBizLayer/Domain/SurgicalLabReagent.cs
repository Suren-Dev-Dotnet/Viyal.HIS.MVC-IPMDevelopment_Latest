using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PharmacyBizLayer.Domain
{
    public class SurgicalLabReagent
    {
        //public long SeqId { get; set; }
        //public string PH_ReagentName { get; set; }
        //public string PH_ReagentBrandName { get; set; }
        //public string PH_ReagentPackage { get; set; }
        //public string PH_ReagentQty { get; set; }

        //public string PH_ReagentUOM { get; set; }
        //public string PH_ReagentHSNCode { get; set; }
        //public string PH_ReagentGst { get; set; }
        //public long PH_ReagentManufacture { get; set; }
        //public string PH_ReagentManufactureName { get; set; }
        //public string PH_ReagentNotes { get; set; }
        //public string PH_ReagentRack { get; set; }
        //public bool IsActive { get; set; }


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




    }
}
