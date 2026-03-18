using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class ServiceMaster
    {
        public int ServiceId { get; set; }
        public string ServiceName { get; set; }
        public string ServiceShortCode { get; set; }
        public int ServiceOrder { get; set; }   
        public bool IsActive { get; set; }
        public string ServiceAlias { get; set; }
        public string TestName { get; set; }
        public bool ServiceEditable { get; set; }
        public string HospitalID { get; set; }

    }
}
