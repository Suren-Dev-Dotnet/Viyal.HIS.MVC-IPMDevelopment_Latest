using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class RoleFeaturesMapping
    {
        public long SeqId { get; set; }
        public long FeatureId { get; set; }
        public long RoleId { get; set; }
        public bool IsActive { get; set; }
    }
}
