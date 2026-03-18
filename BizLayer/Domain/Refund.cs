using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class Refund
    {
        public long RefundID { get; set; }
        public string PatientId { get; set; }
        public string PatientName { get; set; }
        public long OrderID { get; set; }
        public decimal HIS_IP_RefundAmt { get; set; }
        public decimal RefundAmt { get; set; }
        public decimal Refund_CollectedAmt { get; set; }
        public decimal Refund_DiscountAmt { get; set; }
        public decimal Refund_NetAmt { get; set; }
        public decimal Refund_PendingAmt { get; set; }
        public decimal CASH_Payed { get; set; }
        public decimal CCARD_Payed { get; set; }
        public decimal DCARD_Payed { get; set; }
        public decimal Bank_Payed { get; set; }
        public decimal Cheque_Payed { get; set; }
        public int CreditCardNo { get; set; }
        public int DebitCardNo { get; set; }
        public int CCardTransactionID { get; set; }
        public int DCardTransactionID { get; set; }
        public string BankName { get; set; }
        public int BankTransanctionID { get; set; }
        public int ChequeNo { get; set; }
        public string ChequeDate { get; set; }
        public long HospitalID { get; set; }
        public long CreatedBy { get; set; }
        public string CreatedDatetime { get; set; }
        public long ModifiedBy { get; set; }
        public string ModifiedDatetime { get; set; }
        public bool IsActive { get; set; }
        public decimal AvailableRefundAmt { get; set; }
        public string UserName { get; set; }
        public decimal Ord_Grandtotal { get; set; }
        public string PatOrderID { get; set; }
        public int PatType { get; set; }
        public string RefundVoucherID { get; set; }
        public string Name { get; set; }
        public int TotalRefund { get; set; }
        public string Age { get; set; }
        public string Gender { get; set; }
        public long MobileNumber { get; set; }
        public string DoctorName { get; set; }
        public long BillNo { get; set; }
        public string BillDate { get; set; }
        public string IPBillNo { get; set; }
        public string HIS_IP_Final_Amount { get; set; } // IP REFUND
        public long OP_RefundAmt { get; set; }
        public string Payment_Mode { get; set; }
        public string Payment_Amounts { get; set; }

        public decimal Cancelledamt { get; set; }

        public decimal Refundamount { get; set; }
    }
}
