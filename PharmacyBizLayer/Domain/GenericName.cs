using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
   public class GenericName
    {
        public long PH_DRUG_GENERICSEQID { get; set; }
        public string PH_DRUG_GENERICNAME { get; set; }
        public bool PH_DRUG_GENERIC_ISACTIVE { get; set; }
    }
}
