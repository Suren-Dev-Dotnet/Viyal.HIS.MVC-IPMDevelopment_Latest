using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class FreeSummaryInfo
    {
        public string GroupName { get; set; }
        public decimal Amount { get; set; }
        public decimal Tax { get; set; }
        public  decimal ReceivedAmt { get; set; }
        public string BillDate { get; set; }
    }
}
