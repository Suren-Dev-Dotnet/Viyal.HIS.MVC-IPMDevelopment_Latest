using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
   public  class SubstanceMapping
    {
       public long DrugSeqId { get; set; }
       public long UserId { get; set; }
       public long FormulaSeqId { get; set; }
       public bool IsActive { get; set; }
    }
}
