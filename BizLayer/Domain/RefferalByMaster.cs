using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
  public  class RefferalByMaster
    {
        public long SeqId { get; set; }
        public string RefferedByName { get; set; }
        public bool IsActive { get; set; }
    }
}
