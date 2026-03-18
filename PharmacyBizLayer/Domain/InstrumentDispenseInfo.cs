using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class InstrumentDispenseInfo
    {
        public string CustomerName { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public List<InstrumentInfo> DrugInfos { get; set; }
        public decimal Amount { get; set; }
        public decimal Tax { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal Roundoff { get; set; }
        public decimal Consession { get; set; }
        public string DiscountType { get; set; }
        public int DiscountRate { get; set; }
        public decimal PendingtoPay { get; set; }
        public decimal NetTotlaAmount { get; set; }
        public decimal CashReceivedAmt { get; set; }
        public decimal CreditCardAmt { get; set; }
        public decimal DebitCardAmt { get; set; }
        public decimal ThroughBankAmt { get; set; }
        public decimal ChequeAmt { get; set; }
        public string CreditCardNumber { get; set; }
        public string DebitCardNumber { get; set; }
        public string ChequeNo { get; set; }
        public string BankRefNum { get; set; }
        public string StoreName { get; set; }
    }
}
