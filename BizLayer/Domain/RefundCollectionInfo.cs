using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class RefundCollectionInfo
    {
        public string RefunDate { get; set; }
        public decimal RefundAmt { get; set; }
        public string RefundVoucherID { get; set; }
        public string PatientId { get; set; }
        public string PatName { get; set; }
        public decimal CASH_Payed { get; set; }
        public decimal CCARD_Payed { get; set; }
        public decimal DCARD_Payed { get; set; }
        public decimal Bank_Payed { get; set; }
        public decimal Cheque_Payed { get; set; }
    }
}
