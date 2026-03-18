using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
   public class CompanyOtpInfo
    {
        public long SeqId { get; set; }
        public long CompanyId { get; set; }
        public int Otp { get; set; }
        public int CreatedBy { get; set; }
        public string? CreatedDateTime { get; set; }
        public long HospitalId { get; set; }
    }
}
