using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class IPPatientOrderView
    {
        public string? OrderPatID { get; set; }
        public bool IsOrderActive { get; set; }
        public decimal Ord_Grandtotal { get; set; }
        public decimal Ord_Granddiscount { get; set; }
        public decimal Ord_GranddistypeID { get; set; }
        public decimal Ord_nettotal { get; set; }
        public string? Finyear { get; set; }
        public decimal RECIEVEDAMT { get; set; }
        public decimal PENDINGTOPAY { get; set; }
        public long HospitalID { get; set; }
        public decimal Currentpendingamount { get; set; }
        public bool IsSentforAuthorise { get; set; }
        public int AuthoriseUserCode { get; set; }
        public decimal OP_RefundAmt { get; set; }
        public decimal OP_Current_Refund { get; set; }

        public decimal CashReceivedAmt { get; set; }
        public decimal CreditCardAmt { get; set; }
        public decimal DebitCardAmt { get; set; }
        public decimal ThroughBankAmt { get; set; }
        public decimal ChequeAmt { get; set; }
        public string? CreditCardNumber { get; set; }
        public string? DebitCardNumber { get; set; }
     
       
        public string? BankTransactionID { get; set; }
        public string? ChequeNo { get; set; }
        public string? ChequeDate { get; set; }
    
        public decimal DueCollected { get; set; }
        public int AdmitID { get; set; }
        public int BedId { get; set; }
        public bool isAutoBed { get; set; }
        public int BillNo { get; set; }
        public decimal AdvanceAdjust { get; set; }
        public int FinalBill { get; set; }
        public bool DetailedReport { get; set; }
        public bool Header { get; set; }
        public bool HIS_DtldReport { get; set; }//485
        public bool HIS_Header { get; set; }//485
        public decimal InsuranceAmt { get; set; }
        public decimal InsuranceApprovedAmt { get; set; }
        public decimal CompanyAmt { get; set; }
        public bool IsInsurance { get; set; }
        public decimal BilledRate { get; set; }
        public int UserId { get; set; }
        public long ClinicID { get; set; }
        public IPFinalBillDeatils[]? IPFinalBillDeatil{ get; set; }
}
}
