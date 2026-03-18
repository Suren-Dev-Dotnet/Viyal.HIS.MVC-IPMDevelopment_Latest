using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
  public  class SurgicalOthers
    {
        public long SeqId { get; set; }
        public string PH_Name { get; set; }
        public string PH_BrandName { get; set; }
        public string PH_Package { get; set; }
        public string PH_Qty { get; set; }
        public string PH_HSNCode { get; set; }
        public string PH_Gst { get; set; }
        public long PH_Manufacture { get; set; }
        public string PH_ManufactureName { get; set; }
        public string PH_Notes { get; set; }
        public string PH_Rack { get; set; }
        public bool IsActive { get; set; }
    }
}
