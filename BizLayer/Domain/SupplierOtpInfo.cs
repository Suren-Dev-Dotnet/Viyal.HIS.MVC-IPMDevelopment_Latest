using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class SupplierOtpInfo
    {
        public long SeqId { get; set; }
        public int Otp { get; set; }
        public int CreatedBy { get; set; }
        public string? CreatedDateTime { get; set; }
        public long HospitalId { get; set; }
        public bool IsActive { get; set; }
    }
}