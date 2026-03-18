using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class OrderReprint
    {
        public int SNO { get; set; }
        public string TestName { get; set; }
        public long TestID { get; set; }
        public decimal Ordqty { get; set; }
        public decimal Ordprice { get; set; }
        public decimal Orddiscount { get; set; }
        public decimal Ordtotal { get; set; }
        public decimal Ord_Grandtotal { get; set; }
        public decimal Ord_Granddiscount { get; set; }
        public decimal Ord_nettotal { get; set; }
        public decimal RECIEVEDAMT { get; set; }
        public decimal Currentpendingamount { get; set; }
        public decimal OP_Current_Refund { get; set; }
        public decimal CashReceivedAmt { get; set; }
        public decimal CreditCardAmt { get; set; }
        public decimal DebitCardAmt { get; set; }
        public decimal ThroughBankAmt { get; set; }
        public decimal ChequeAmt { get; set; }
        public string UserName { get; set; }
        public string ServiceUom { get; set; }
        public bool IsCreditBill { get; set; }
        public bool IsCancelled { get; set; }
        public int CancelStatus { get; set; }
        public string CancelledUserName { get; set; }
        public string CancelReason { get; set; }
        public int PackageID { get; set; }
        public string DoctorName { get; set; }
        public string VisitDt { get; set; }
        public decimal refundamt { get; set; }
    }
}
