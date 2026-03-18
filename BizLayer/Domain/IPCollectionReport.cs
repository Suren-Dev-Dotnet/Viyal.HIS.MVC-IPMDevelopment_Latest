using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
   public  class IPCollectionReport
    {
        public string PatientName { get; set; }
        public string HIS_PatientID { get; set; }
        public decimal Ordertotal { get; set; }
        public decimal AdvanceRecived { get; set; }
        public decimal TotalOrderGrandTotal { get; set; }
        public decimal TotalAdvanceRecvdAmt { get; set; }
        public decimal Total_Due_CollectedAmt { get; set; }
        public decimal Total_Refund_CollectedAmt { get; set; }
        public decimal TotalBillAmount { get; set; }
        public decimal TotalCashAmount { get; set; }
        public decimal TotalCCardAmount { get; set; }
        public decimal TotalDCardAmount { get; set; }
        public decimal TotalBankAmount { get; set; }
        public decimal TotalChequeAmount { get; set; }

    }
}
