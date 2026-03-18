using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class PatientCurrentPayments
    {
        public decimal CurrentDue { get; set; }
        public decimal CurrentRefund { get; set; }
    }
}
