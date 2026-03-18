using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class CompanyInvoiceInfo
    {
        public long TransID { get; set; }
        public string BatchID { get; set; }
        public long CompanyId { get; set; }
        public decimal CollectedAmt { get; set; }
        public decimal TDSAmt { get; set; }
        public decimal WriteOff { get; set; }
        public decimal BalanceAmt { get; set; }
        public string TransDate { get; set; }
        public string TransType { get; set; }
        public string TransRef { get; set; }
        public string HIS_ClaimType { get; set; }
    }
}
