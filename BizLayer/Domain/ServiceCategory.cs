using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class ServiceCategory
    {
        public long Category_ID { get; set; }
        public string Category_Name { get; set; }
        public bool IsActive { get; set; }
        public long HospitalID { get; set; }
        public bool ISCommon { get; set; }
    }
}
