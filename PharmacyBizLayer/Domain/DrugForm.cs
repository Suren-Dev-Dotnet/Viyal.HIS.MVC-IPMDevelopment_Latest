using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
   public class DrugForm
    {
      public long  PH_DrugFormSeqid { get; set; }
      public string PH_DrugFormName { get; set; }
      public bool PH_IsActive { get; set; }
    }
}
