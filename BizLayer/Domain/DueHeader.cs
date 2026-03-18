using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class DueHeader
    {
        public long DueID { get; set; }
        public string Due_PatientId { get; set; }
        public long? Due_OrderID { get; set; }
        public decimal Due_CollectedAmt { get; set; }
        public decimal Due_DiscountAmt { get; set; }
        public decimal Due_NetAmt { get; set; }
        public decimal Due_PendingAmt { get; set; }
        public decimal Due_Bycash { get; set; }
        public decimal Due_ByCCard { get; set; }
        public decimal Due_ByDCard { get; set; }
        public decimal Due_ByBank { get; set; }
        public decimal Due_ByCheque { get; set; }
        public int Due_CreditCardNo { get; set; }
        public int Due_DebitCardNo { get; set; }
        public int Due_BankTransactionID { get; set; }
        public int Due_ChequeNo { get; set; }
        public string Due_ChequeDate { get; set; }
        public long Due_CollectedBy { get; set; }
        public string Due_CollectedDatetime { get; set; }
        public long Due_ModifiedBy { get; set; }
        public long Due_ModifiedDatetime { get; set; }
        public long Due_HospitalID { get; set; }
        public bool Due_IsActive { get; set; }
        public virtual decimal AvailableDueAmt { get; set; }
        public string UserName { get; set; }
        public decimal Ord_Grandtotal { get; set; }
        public int PatType { get; set; }
        public string Due_PatOrderID { get; set; }
        public string Due_VoucherID { get; set; }
        public string Name { get; set; }
        public string PatientID { get; set; }
        public string HIS_IP_Final_Amount { get; set; } // IP DUE ticket no 407
        public string Payment_Mode { get; set; }
        public string Payment_Amounts { get; set; }
        public long OrderID { get; set; }
        public decimal Billafterdiscount { get; set; }
        public decimal pendingamt { get; set; }
        public decimal Billamount { get; set; }
        public decimal Totaldiscount { get; set; }
        public decimal Finalbillamt { get; set; }
        public decimal TotalAdvanceAmt { get; set; }
        public decimal Paidamt { get; set; }
        public decimal Totalpendingamt { get; set; }


    }
}
