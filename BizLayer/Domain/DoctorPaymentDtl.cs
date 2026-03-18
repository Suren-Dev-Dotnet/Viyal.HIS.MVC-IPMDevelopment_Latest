using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class DoctorPaymentDtl
    {
        public int SeqId { get; set; }
        public int PaymentHdrId { get; set; }
        public string PatientID { get; set; }
        public string Name { get; set; }
        public string BillNo { get; set; }
        public string BillDate { get; set; }
        public decimal BillAmount { get; set; }
        public int OrderSeqID { get; set; }
        public int DoctorID { get; set; }
    }
}
