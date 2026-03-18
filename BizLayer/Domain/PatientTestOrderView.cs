using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class PatientTestOrderView
    {
        public string OrderPatID { get; set; }
        public string VisitID { get; set; }
        public int OrderType { get; set; }
        public int OrderDocCode { get; set; }
        public bool IsOrderActive { get; set; }
        public decimal Ord_Grandtotal { get; set; }
        public decimal Ord_Granddiscount { get; set; }
        public decimal Ord_GranddistypeID { get; set; }
        public decimal Ord_nettotal { get; set; }
        public string Finyear { get; set; }
        public decimal RECIEVEDAMT { get; set; }
        public decimal PENDINGTOPAY { get; set; }
        public long HospitalID { get; set; }
        public decimal Currentpendingamount { get; set; }
        public bool IsSentforAuthorise { get; set; }
        public int AuthoriseUserCode { get; set; }
        public int OP_RefundAmt { get; set; }
        public decimal OP_Current_Refund { get; set; }
        
        public OrderDetails[] OrderDetails { get; set; }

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
        public long OrderID { get; set; }
        public decimal DueCollected { get; set; }
        public decimal AmountToPay { get; set; }
        public string AdmitID { get; set; }
        public string BedId { get; set; }

        public bool IsCreditBill { get; set; }
        public long CorporateId { get; set; }
        public string PatOrderID { get; set; }
        public string IPPatOrderID { get; set; }
        public long GroupId { get; set; }
        public bool IsCompanyBill { get; set; }
        public bool IsCorporateBill { get; set; }
        public string AgreementDate { get; set; }
        public string AgreementTime { get; set; }
        public string ServiceFromDate { get; set; }
        public string ServiceToDate { get; set; }
        public string RefundVoucherID { get; set; }

        public string? AdmissionID { get; set; } 
        public string? Procedurename { get; set; }
        public int? OTReferenceID { get; set; }
        public int UserID { get; set; } 
        public long ClinicID { get; set; } 


    }
}
