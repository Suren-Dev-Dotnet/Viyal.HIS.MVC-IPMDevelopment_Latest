using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class IPFinalBillEditView
    {
       
        public decimal Ord_Grandtotal { get; set; }
        public decimal Ord_Granddiscount { get; set; }
        public decimal Ord_nettotal { get; set; }
        public decimal Currentpendingamount { get; set; }
        public decimal OP_Current_Refund { get; set; }
        public int AdmitID { get; set; }
        public int BillNo { get; set; }
        public decimal CashReceivedAmt { get; set; }
        public decimal CreditCardAmt { get; set; }
        public decimal DebitCardAmt { get; set; }
        public decimal ThroughBankAmt { get; set; }
        public decimal ChequeAmt { get; set; }
        public decimal CompanyAmt { get; set; }
        public decimal InsuranceAmt { get; set; }
        public IpFinalBillDtlEditInfo[] ipFinalBillDtlEditInfos { get; set; }
    }
}
