using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class OrderEditHeader
    {
        public string OrderPatID { get; set; }
        public string PatName { get; set; }
        public string PatOrderID { get; set; }
        public decimal Ord_Grandtotal { get; set; }
        public decimal Ord_Granddiscount { get; set; }
        public decimal RECIEVEDAMT { get; set; }
        public string CreateDt { get; set; }
        public long OrderID { get; set; }
        public decimal CashReceivedAmt { get; set; }
        public decimal CreditCardAmt { get; set; }
        public decimal DebitCardAmt { get; set; }
        public decimal ChequeAmt { get; set; }
        public decimal ThroughBankAmt { get; set; }
        public decimal Currentpendingamount { get; set; }
        public decimal OP_Current_Refund { get; set; }
        public decimal Ord_nettotal { get; set; }
        public string ModifyDt { get; set; }
        public int ModifiedBy { get; set; }

    }
}
