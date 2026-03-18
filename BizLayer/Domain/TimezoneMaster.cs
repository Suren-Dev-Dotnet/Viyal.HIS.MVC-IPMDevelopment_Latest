using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class TimezoneMaster
    {
        public long Seqno { get; set; }
        public string TimezoneID { get; set; }
        public string TimezoneName { get; set; }
        public bool IsActive { get; set; }
    }
}
