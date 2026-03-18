using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class DueCollectionInfo
    {
        public long SeqID { get; set; }
        public long BillNo { get; set; }
        public decimal DueAmount { get; set; }
        public decimal DueCollectedAmt { get; set; }
        public string CreatedDate { get; set; }
        public long HospitalID { get; set; }
        public string CreatedUser { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal CashReceivedAmt { get; set; }
        public decimal CreditCardAmt { get; set; }
        public decimal DebitCardAmt { get; set; }
        public decimal ThroughBankAmt { get; set; }
        public decimal ChequeAmt { get; set; }
        public string CreditCardNumber { get; set; }
        public string DebitCardNumber { get; set; }
        public string ChequeNo { get; set; }
        public string BankRefNum { get; set; }
    }
}
