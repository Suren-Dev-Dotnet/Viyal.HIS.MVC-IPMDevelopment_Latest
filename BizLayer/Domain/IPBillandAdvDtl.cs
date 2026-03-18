using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class IPBillandAdvDtl
    {
        public decimal TotalBillAmount { get; set; }
        public decimal AdvanceAmount { get; set; }
        public decimal RemainingAmount { get; set; }
    }
}
