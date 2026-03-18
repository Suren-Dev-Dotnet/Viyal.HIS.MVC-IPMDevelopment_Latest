using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class BillHoldDeatilsInfo
    {
        public long DSeqID { get; set; }
        public long HoldSeqID { get; set; }
        public int DrugCode { get; set; }
        public string Batch { get; set; }
        public int Qty { get; set; }
        public decimal DiscountPre { get; set; }  // SR_DEV -- issue 3 ticket no 497
    }
}
