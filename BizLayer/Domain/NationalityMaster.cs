using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
   public class NationalityMaster
    {
        public long SeqId { get; set; }
        public string NationalityName { get; set; }
        public bool IsActive { get; set; }
    }
}
