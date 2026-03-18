using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
   public class OccupationMaster
    {
        public long SeqId { get; set; }
        public string Occupation { get; set; }
        public bool IsActive { get; set; }
    }
}
