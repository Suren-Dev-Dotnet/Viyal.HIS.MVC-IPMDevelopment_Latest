using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
  public  class SubstanceMaster
    {
        public long FormulaSeqId { set; get; }
        public string FormulaName { set; get; }
        public bool IsActive { set; get; }
    }
}
