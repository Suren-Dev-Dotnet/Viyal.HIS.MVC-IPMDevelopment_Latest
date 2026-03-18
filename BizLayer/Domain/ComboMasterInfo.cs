using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class ComboMasterInfo
    {
        public long ComboSeqID { get; set; }
        public string ComboName { get; set; }
        public bool IsDefault { get; set; }
        public long Testid { get; set; }
        public string CreatedDatetime { get; set; }
        public string ModifiedDatetime { get; set; }
        public int CreatedUser { get; set; }
        public int ModifiedUser { get; set; }
        public long HospitalID { get; set; }
    }
}
