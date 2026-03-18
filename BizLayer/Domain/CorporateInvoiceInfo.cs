using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class CorporateInvoiceInfo
    {
        public long TransID { get; set; }
        public decimal CollectedAmt { get; set; }
        public decimal TDSAmt { get; set; }
        public decimal WriteOff { get; set; }
        public decimal BalanceAmt { get; set; }
        public string TransDate { get; set; }
        public string TransType { get; set; }
        public string TransRef { get; set; }
    }
}
