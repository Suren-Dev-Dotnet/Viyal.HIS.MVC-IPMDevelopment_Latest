using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class IPCollectionSummary
    {
        public decimal IPCollectionAmt { get; set; }
        public decimal AdvanceAmt { get; set; }
        public decimal CurrentDue  { get; set; }
        public decimal DueCollectedAmt { get; set; }
        public decimal RefundCollected { get; set; }
        public decimal IPBilledAmt { get; set; }
        public decimal IPtotalDiscount { get; set; }
        public decimal IPFinalNetAmt { get; set; }
        public decimal TotalCash { get; set; }
        public decimal TotalDCard { get; set; }
        public decimal TotalCCard { get; set; }
        public decimal TotalBank { get; set; }
        public decimal TotalCheck { get; set; }
    }
}
