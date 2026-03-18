using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class BedInfo
    {
        public int BedID { get; set; }
        public string BedName { get; set; }
        public string WardName { get; set; }
        public string CategoryName { get; set; }
        public int BedRate { get; set; }
        public bool IsActive { get; set; }
        public string HIS_STATUSDesc { get; set; }
    }
}
