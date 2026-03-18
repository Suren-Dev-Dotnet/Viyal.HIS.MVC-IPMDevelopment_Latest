using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class IPStamentHeder
    {
        public string HIS_M_ServiceName { get; set; }
        public string HIS_M_ServiceShortCode { get; set; }
        public int HIS_IP_ADMISSIONID { get; set; }
        public decimal Amount { get; set; }
    }
}
