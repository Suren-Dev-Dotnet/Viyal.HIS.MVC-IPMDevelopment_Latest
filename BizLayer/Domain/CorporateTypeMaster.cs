using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class CorporateTypeMaster
    {
        public long SeqId { get; set; }
        public string TypeName { get; set; }
        public bool IsActive { get; set; }
        public long HospitalId { get; set; }
    }
}
