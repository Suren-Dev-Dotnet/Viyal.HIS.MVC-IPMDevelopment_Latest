using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
   public class ManufactureMaster
    {
        public long PH_ManufactureID { get; set; }
        public string PH_ManufactureName { get; set; }
        public bool PH_MANF_Isactive { get; set; }
        public string PH_MF_ShortCode { get; set; }
    }
}
