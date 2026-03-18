using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class RateSetupInfo
    {
        public int TestId { get; set; }
        public string ServiceName { get; set; }
        public decimal Rate { get; set; }
        public decimal HospitalRate { get; set; }
        public decimal PrefomingRate { get; set; }
        public decimal RefRate { get; set; }
        public string ServiceType { get; set; }
    }
}
