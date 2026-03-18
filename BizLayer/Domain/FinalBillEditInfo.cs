using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class FinalBillEditInfo
    {
        public ServiceAmtount[] ServiceAmt { get; set; }
        public decimal MinusAmount { get; set; }
        public decimal ReceviedAmt { get; set; }
        public  decimal BedAmount { get; set; }
    }
    public class ServiceAmtount
    {
        public decimal ServiceAmt { get; set; }
        public bool IsCompany { get; set; }
        public bool IsInsurance { get; set; }

    }
}
