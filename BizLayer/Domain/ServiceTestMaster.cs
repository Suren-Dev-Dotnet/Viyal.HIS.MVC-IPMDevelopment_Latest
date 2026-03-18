using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class ServiceTestMaster
    {
        public int SNO { get; set; }
        public int TestId { get; set; }
        public string TestOrderId { get; set; }
        public string TestName { get; set; }
        public string TestShortCode { get; set; }
        public string TestAlias { get; set; }
        public string TestAliasNames { get; set; }
        public bool TestActive { get; set; }
        public int ServiceId { get; set; }
        public string ServiceName { get; set; }
        public string HospitalID { get; set; }
        public string HospitalName { get; set; }
        public string Radio_Modality { get; set; }
        public bool QTY_Enable { get; set; }
        public bool RATE_Enable { get; set; }
        public decimal TestRateCommon { get; set; }
        public string CreatedDateTime { get; set; }
    }   
}
