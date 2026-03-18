using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
 public class ProMaster
    {
        public long SeqId { get; set; }
        public string ProName { get; set; }
        public long ProId { get; set; }
        public long MobileNo { get; set; }
        public bool IsActive { get; set; }
        public long  HospitalId { get; set; }
    }
}
