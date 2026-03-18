using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class OrderPayments
    {
        public long SeqID { get; set; }
        public long OrderID { get; set; }
        public decimal CashReceivedAmt { get; set; }
        public decimal CreditCardAmt { get; set; }
        public decimal DebitCardAmt { get; set; }
        public decimal ThroughBankAmt { get; set; }
        public decimal ChequeAmt { get; set; }
        public int CreditCardNumber { get; set; }
        public int DebitCardNumber { get; set; }
        public long CreditCardTransactionID { get; set; }
        public long DebitCardTransactionID { get; set; }
        public string BankName { get; set; }
        public long BankTransactionID { get; set; }
        public long ChequeNo { get; set; }
        public string ChequeDate { get; set; }
        public bool IsActive { get; set; }
    }
}
