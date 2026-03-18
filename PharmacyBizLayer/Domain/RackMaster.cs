using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
 public  class RackMaster
    {
        public long PH_Rack_SeqId { get; set; }
        public string PH_Rack_Name { get; set; }
        public bool PH_Rack_IsActive { get; set; }
    }
}
