using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class IPDischargeTypeMaster
    {
        public long DisTypeID { get; set; }
        public string DischargeType { get; set; }
        public bool IsActive { get; set; }
    }
}
