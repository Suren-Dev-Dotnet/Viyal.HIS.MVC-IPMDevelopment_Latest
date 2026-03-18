using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class DoctorPaymentHeadr
    {
        public int SeqId { get; set; }
        public int DoctorId { get; set; }
        public string FromDate { get; set; }
        public string EndDate { get; set; }
        public decimal DrTotalAmt { get; set; }
        public decimal TDSPre { get; set; }
        public decimal TDSAmt { get; set; }
        public decimal NetTotalAmt { get; set; }
        public decimal DrPaidAmt { get; set; }
        public string PaymentMode { get; set; }
        public string PaymentRef { get; set; }
        public string PaymentDate { get; set; }
        public int CreatedUser { get; set; }
        public string CreatedDate { get; set; }
        public long HospitalID { get; set; }
        public string DoctorName { get; set; }
        public decimal WriteOff { get; set; }
    }
}
