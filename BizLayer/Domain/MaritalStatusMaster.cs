using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
   public class MaritalStatusMaster
    {
        public long SeqId { get; set; }
        public string MartialStatusName { get; set; }
        public bool IsActive { get; set; }
    }
}

