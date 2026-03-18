using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class PaymentHistory
    {
        public long SeqID { get; set; }
        public long DoctorSeqID { get; set; }
        public double PaidAmount { get; set; }
        public string CreatedDatetime { get; set; }
        public string CreatedUser { get; set; }
        public bool IsActive { get; set; }
    }
}
